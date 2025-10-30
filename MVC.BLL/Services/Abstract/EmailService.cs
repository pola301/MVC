using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using MVC.BLL.Services.Implementation;
using MVC.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC.BLL.Services.Abstract
{
    public class EmailService : IEmailService
    {
        private readonly UserManager<Employee> _userManager;
        private readonly IEmailSender _emailSender; // e.g., SMTP, SendGrid, etc.
        private readonly IConfiguration _config;

        public EmailService(UserManager<Employee> userManager, IEmailSender emailSender, IConfiguration config)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _config = config;
        }

        public async Task SendEmailConfirmationAsync(Employee user)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = $"{_config["AppSettings:BaseUrl"]}/Account/ConfirmEmail?userId={user.Id}&token={Uri.EscapeDataString(token)}";
            await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
                $"Click <a href='{confirmationLink}'>here</a> to confirm your email.");
        }
    }
}
