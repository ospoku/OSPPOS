
using DMX.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS_Application.Interfaces
{
    public class MessageController(IMessageService messageService, UserManager<AppUser> userManager, XContext context) 
    {
        readonly IMessageService ms = messageService;
        List<Message> oMessages = [];
        readonly UserManager<AppUser> usm = userManager;
        readonly XContext ctx = context;


    }
}
