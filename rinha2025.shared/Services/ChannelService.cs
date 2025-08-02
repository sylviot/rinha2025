using rinha2025.shared.Dtos;
using System.Threading.Channels;

namespace rinha2025.shared.Services
{
    public class ChannelService
    {
        public readonly Channel<PaymentPayload> channel;

        public ChannelService()
        {
            channel = Channel.CreateUnbounded<PaymentPayload>(new UnboundedChannelOptions()
            {
                SingleWriter = true,
                SingleReader = false,
            });
        }
    }
}
