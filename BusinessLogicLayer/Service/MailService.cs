using ModelLayer.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using BusinessLogicLayer.Interface;
using ModelLayer.DTOs.Register;

namespace BusinessLogicLayer.Service
{
    public class MailService : IMailService
    {

        private readonly IConfiguration config;

        public MailService(IConfiguration config)
        {
            this.config = config;
        }

        public void Send(EmailEntity model)
        {
            var smtpServer = config["Email:SmtpServer"];
            var smtpPort = int.Parse(config["Email:SmtpPort"]);
            var username = config["Email:Username"];
            var password = config["Email:Password"];
            var senderName = config["Email:SenderName"];
            var senderEmail = config["Email:SenderEmail"];
            var enableSsl = bool.Parse(config["Email:EnableSsl"]);


            using var smtpClient = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 30000  // 30 seconds
            };


            using var message = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = model.Subject, // FIX: Added .Subject
                Body = model.Body,       // FIX: Added model.Body
                IsBodyHtml = true
            };
            message.To.Add(model.To);    // FIX: Added .To

            smtpClient.Send(message);



        }
    }
}
