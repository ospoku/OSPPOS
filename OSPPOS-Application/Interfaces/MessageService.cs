using DMX.Services;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.Services
{
    public class MessageService(XContext context) : IMessageService
    {

        public readonly XContext xct = context;
        private List<Message> userMessages = new();

        public List<Message> GetMessages(string Receiver, bool bIsGetOnlyUnread, XContext xct)
        {

            userMessages = (from m in xct.Messages where m.Reciever == Receiver & m.IsRead == 0 select m).ToList();


            return userMessages;
        }

        public List<Message> GetMessages(string Receiver, bool bIsGetOnlyUnread)
        {
            throw new NotImplementedException();
        }
    }
}
