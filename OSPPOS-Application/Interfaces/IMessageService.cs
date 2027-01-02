using OSPPOS.Models;
using OSPPOS_Domain.Models;

namespace DMX.Services
{
    public interface IMessageService
    {
        List<Message> GetMessages(string Receiver, bool bIsGetOnlyUnread);
    }
}
