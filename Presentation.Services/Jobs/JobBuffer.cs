using System.Threading.Channels;
using Presentation.Common.Jobs;

namespace Presentation.Services.Jobs;

public sealed class JobBuffer
{
    private readonly System.Threading.Channels.Channel<JobItem> _channel;

    public JobBuffer()
    {
        var options = new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleWriter = false,
            SingleReader = false
        };

        _channel = System.Threading.Channels.Channel.CreateBounded<JobItem>(options);
    }

    public ChannelWriter<JobItem> Writer => _channel.Writer;

    public ChannelReader<JobItem> Reader => _channel.Reader;
}
