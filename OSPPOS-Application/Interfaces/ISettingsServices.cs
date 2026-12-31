using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


using AspNetCoreHero.ToastNotification.Abstractions;
using AspNetCoreHero.ToastNotification.Notyf;
using DMX.Models;
using Microsoft.AspNetCore.Identity;
using DMX.ViewComponents;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


using DMX.Services;
using Microsoft.AspNetCore.Components.Web;
using OSPPOS.Models;
using OSPPOS.Data;
using OSPPOS.Services;


namespace OSPPOS_Application.Interfaces
{
   
    public interface ISettingServices
    {

        public Task<int> GetSettingAsync(int settingId);
    }

}







