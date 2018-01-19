using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.ResponseCode
{
    public interface IResponseCodeRepository : IRepository
    {
        ServiceEntityResponse<RESPONSE_CODES> GetResponseCodeList(int? responseCodeId = null, string responseCode = "", string internalResponseCode = "", string internalResponseMessage = "");

        ServiceEntityResponse<RESPONSE_CODES> GetResponseCodeByInternalResponseCode(string internalResponseCode);
    }
}