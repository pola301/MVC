using MVC.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC.BLL.Services.Implementation
{
    public interface IEmailService
    {
        Task SendEmailConfirmationAsync(Employee user);
    }
}
