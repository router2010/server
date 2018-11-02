using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.Application
{
    public interface IApplicationRepository
    {
        IEnumerable<APPLICATION> All();
        APPLICATION GetLastApplicationByStatus(int status);


    }
}