using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OSPPOS_Domain.Models;
using OSPPOS_Infrastructure.Data;

namespace OSPPOS.Controllers
{
    public class MessageController( UserManager<AppUser> userManager, XContext context) : Controller
    {
     
        List<Message> oMessages = [];
        readonly UserManager<AppUser> usm = userManager;
        readonly XContext ctx = context;

        public IActionResult AllMessages()
        {
            return View();
        }
        public async Task<JsonResult> GetMessages(bool bIsGetOnlyRead = false)
        {

            var Receiver =  usm.FindByIdAsync(HttpContext.User.Claims.FirstOrDefault(x => x.Type.Equals("Name")).Value);
            string ReceiverId =  Receiver.Result.UserName;
            oMessages = new List<Message>();
       


            return Json(oMessages);
        }
        [HttpGet]
        public IActionResult UserMessages()
        {
            return ViewComponent(nameof(UserMessages));
        }

        //[HttpPost]
        //public JsonResult UpdateMessage(string Id)
        //{

        //    var msg = ctx.Messages.Where(m => m.MessageId == Id).FirstOrDefault();
        //    if (msg != null)
        //    {
        //        msg.MessageId = Id;
        //        msg.IsRead = 1;
        //        ctx.SaveChanges();
        //    }
        //    return Json(msg);
        //}
        [HttpPost]
        public async Task<IActionResult> UpdateMessage(string Id)
        {

            var msg = await ctx.Messages.Where(m => m.MessageId == Id).FirstOrDefaultAsync();
            if (msg != null)
            {
                msg.MessageId = Id;
                msg.IsRead = 1;
                 ctx.Entry(msg).State = EntityState.Modified;
              ctx.SaveChanges();
            }
            return RedirectToAction("UserMessages");
        }
    }
}
