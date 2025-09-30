using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;

namespace Verisoft.CardixNET.TMS.Domain.Services.ResponseData
{
    public interface IResponseDataRepository
    {
        IEnumerable<RESPONSE_DATA> All();
        RESPONSE_DATA Find(int id);
        RESPONSE_DATA Find(int tableType, int terminalId);
        IEnumerable<RESPONSE_DATA> GetResponseDataByTerminalId(int terminalId, string versionNo);
        IEnumerable<RESPONSE_DATA> GetAllCertificatesResponseData(string versionNo);
        IEnumerable<RESPONSE_DATA> GetApplicationsResponseDate();
        void Add(RESPONSE_DATA entity);
        void Remove(int id);
        void Remove(RESPONSE_DATA entity);
        void Update(RESPONSE_DATA entity);
    }
}