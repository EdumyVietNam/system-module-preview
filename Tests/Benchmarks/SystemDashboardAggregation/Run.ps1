param([string]$BaselineCommit = '696e8be456293b5ae1ea35ceb9b80b591a8a2b48')

$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$servicePath = 'Presentation.Services/Services/SystemDashboardService.cs'
$current = [IO.File]::ReadAllText((Join-Path $repoRoot $servicePath))
$baselineLines = & git -C $repoRoot show ('{0}:{1}' -f $BaselineCommit, $servicePath)
if ($LASTEXITCODE -ne 0) { throw 'Cannot read the baseline service from Git.' }
$baseline = $baselineLines -join "`n"

function Get-Projection([string]$source) {
    $start = $source.IndexOf('        var enrollmentCounts =')
    if ($start -lt 0) { $start = $source.IndexOf('        var topContent = content.Select') }
    if ($start -lt 0) { throw 'Projection start changed; review the harness.' }
    $end = $source.IndexOf('        var recentEnrollments =', $start)
    if ($start -lt 0 -or $end -le $start) { throw 'Projection boundaries changed; review the harness.' }
    return $source.Substring($start, $end - $start)
}

$rowsStart = $current.IndexOf('    private sealed class InstructorContentRow')
if ($rowsStart -lt 0) { throw 'Row start changed; review the harness.' }
$rowsEnd = $current.IndexOf('    private sealed record DashboardRange', $rowsStart)
if ($rowsStart -lt 0 -or $rowsEnd -le $rowsStart) { throw 'Row boundaries changed; review the harness.' }
$rows = $current.Substring($rowsStart, $rowsEnd - $rowsStart)
$before = Get-Projection $baseline
$after = Get-Projection $current
if ($after -eq $before) { throw 'The working tree does not contain an optimized projection.' }

# Compile the actual old/new projection blocks, without DbContext, EF, application
# startup, or any database connection. Generated files stay under ignored obj/.
$generated = @"
#nullable enable
using Presentation.Common.Constants;
using Presentation.Context.ViewModels;
internal static partial class Program
{
$rows
    private static List<InstructorDashboardContentVM> Before(
        List<InstructorContentRow> content, List<InstructorEnrollmentRow> currentEnrollments,
        List<InstructorRevenueRow> currentRevenueRows, List<InstructorRatingRow> ratings)
    {
$before
        return topContent;
    }
    private static List<InstructorDashboardContentVM> After(
        List<InstructorContentRow> content, List<InstructorEnrollmentRow> currentEnrollments,
        List<InstructorRevenueRow> currentRevenueRows, List<InstructorRatingRow> ratings)
    {
$after
        return topContent;
    }
}
"@
$outputDirectory = Join-Path $PSScriptRoot 'obj'
[IO.Directory]::CreateDirectory($outputDirectory) | Out-Null
[IO.File]::WriteAllText((Join-Path $outputDirectory 'Projections.g.cs'), $generated)
$project = Join-Path $PSScriptRoot 'SystemDashboardAggregation.csproj'
& dotnet restore $project --verbosity quiet
if ($LASTEXITCODE -ne 0) { throw 'Benchmark restore failed.' }
& dotnet run --project $project --configuration Release --no-restore --verbosity quiet
if ($LASTEXITCODE -ne 0) { throw 'Benchmark failed.' }
