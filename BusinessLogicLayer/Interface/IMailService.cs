using ModelLayer.DTOs.Register;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BusinessLogicLayer.Interface
{
    public interface IMailService
    {
        void Send(EmailEntity model);
    }
}
