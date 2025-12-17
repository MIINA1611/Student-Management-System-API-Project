using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using myProject.Domain.Model;
using myProject.Infurastructure.Data;

using myShop.Infurastructure.Initialize;

namespace SMS_Project_V1.Infurastructure.Initialize
{
    public class DBInitializer : IDBInitializer
    {
        private readonly SMS_ProjectAppDpContext _context; // تم تغيير الاسم هنا
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DBInitializer(SMS_ProjectAppDpContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task InitializeAsync()
        {
            try
            {
                // عمل Migrations أوتوماتيك لو فيه تحديثات
                if (_context.Database.GetPendingMigrations().Any())
                {
                    await _context.Database.MigrateAsync();
                }
            }
            catch (Exception)
            {
                // ممكن هنا تعمل Log للخطأ لو حابب
                throw;
            }

            // التأكد من وجود الرولز وإضافتها
            if (!await _roleManager.RoleExistsAsync(Helper.Admin))
            {
                await _roleManager.CreateAsync(new IdentityRole(Helper.Admin));
                // تأكد إن Helper.Customer موجود عندك، لو مش موجود امسح السطر ده
                // await _roleManager.CreateAsync(new IdentityRole(Helper.Customer)); 

                // إنشاء الأدمن الافتراضي
                var adminEmail = "minaaymn3748@gmail.com";
                var adminPassword = "Admin123*"; // باسوورد قوي عشان يعدي الـ Validation

                var user = new ApplicationUser()
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    Firstname = "Mina",
                    Lastname = "Ayman",
                    PhoneNumber = "01287002879",
                    CurrentStatus = 1// تأكد إن الـ Properties دي موجودة في كلاس User
                };

                // إنشاء اليوزر
                var result = await _userManager.CreateAsync(user, adminPassword);

                // لو الإنشاء نجح، نديله رول الأدمن
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, Helper.Admin);
                }
            }
        }
    }
}