using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;

internal static partial class Program
{
    private static object? _sink;

    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.WriteLine($"Runtime={RuntimeInformation.FrameworkDescription}; OS={RuntimeInformation.OSDescription}; Arch={RuntimeInformation.ProcessArchitecture}");
        Console.WriteLine("Release; tiered compilation disabled; 5 alternating samples; median per operation; setup/equality/warm-up excluded; dictionaries and ranking included.");
        Console.WriteLine("shape,C,E=R=V,before_ms,after_ms,before_cpu_ms,after_cpu_ms,before_bytes,after_bytes");
        foreach (var (count, rowCount) in new[] { (10, 100), (100, 10_000), (1000, 100_000) })
        foreach (var skewed in new[] { false, true })
        {
            var content = Enumerable.Range(0, count).Select(index => new InstructorContentRow
            {
                ContentType = index % 2 == 0 ? "course" : "exam", ContentId = index / 2,
                Title = $"Content {index:D5}"
            }).ToList();
            var enrollments = new List<InstructorEnrollmentRow>(rowCount);
            var revenue = new List<InstructorRevenueRow>(rowCount);
            var ratings = new List<InstructorRatingRow>(rowCount);
            for (var index = 0; index < rowCount; index++)
            {
                // Leave 20% of content empty, collide Course/Exam IDs, and use a fixed distribution.
                var item = content[skewed && index % 10 != 0 ? 0 : index % (count * 4 / 5)];
                enrollments.Add(new() { ContentType = item.ContentType, ContentId = item.ContentId });
                revenue.Add(new() { ContentType = item.ContentType, ContentId = item.ContentId, Amount = index % 101 / 100m });
                ratings.Add(new() { ContentType = item.ContentType, ContentId = item.ContentId, Rating = index % 5 + 1 });
            }
            object Baseline() => Before(content, enrollments, revenue, ratings);
            object Optimized() => After(content, enrollments, revenue, ratings);
            if (JsonSerializer.Serialize(Baseline()) != JsonSerializer.Serialize(Optimized()))
                throw new InvalidOperationException("Baseline equality failed before measuring.");
            for (var warmup = 0; warmup < 5; warmup++) { _sink = Baseline(); _sink = Optimized(); }
            var beforeIterations = Calibrate(Baseline);
            var afterIterations = Calibrate(Optimized);
            var before = new Measurement[5];
            var after = new Measurement[5];
            for (var sample = 0; sample < 5; sample++)
            {
                if (sample % 2 == 0)
                {
                    before[sample] = Measure(Baseline, beforeIterations);
                    after[sample] = Measure(Optimized, afterIterations);
                }
                else
                {
                    after[sample] = Measure(Optimized, afterIterations);
                    before[sample] = Measure(Baseline, beforeIterations);
                }
            }
            Console.WriteLine($"{(skewed ? "skewed" : "uniform")},{count},{rowCount}," +
                $"{Median(before.Select(x => x.Milliseconds)):F4},{Median(after.Select(x => x.Milliseconds)):F4}," +
                $"{Median(before.Select(x => x.CpuMilliseconds)):F4},{Median(after.Select(x => x.CpuMilliseconds)):F4}," +
                $"{Median(before.Select(x => x.Bytes)):F0},{Median(after.Select(x => x.Bytes)):F0}");
        }
        GC.KeepAlive(_sink);
    }

    private static int Calibrate(Func<object> action)
    {
        var timer = Stopwatch.StartNew();
        for (var index = 0; index < 3; index++) _sink = action();
        return Math.Clamp((int)(100 / Math.Max(timer.Elapsed.TotalMilliseconds / 3, 0.001)), 1, 20_000);
    }

    private static Measurement Measure(Func<object> action, int iterations)
    {
        using var process = Process.GetCurrentProcess();
        var cpu = process.TotalProcessorTime;
        var timer = Stopwatch.StartNew();
        var bytes = GC.GetAllocatedBytesForCurrentThread();
        for (var index = 0; index < iterations; index++) _sink = action();
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        timer.Stop();
        process.Refresh();
        return new(timer.Elapsed.TotalMilliseconds / iterations,
            (process.TotalProcessorTime - cpu).TotalMilliseconds / iterations, (double)bytes / iterations);
    }

    private static double Median(IEnumerable<double> values) => values.OrderBy(x => x).ElementAt(2);
    private readonly record struct Measurement(double Milliseconds, double CpuMilliseconds, double Bytes);
}
