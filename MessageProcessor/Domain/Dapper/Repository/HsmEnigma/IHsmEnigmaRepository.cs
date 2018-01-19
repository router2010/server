using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.HsmEnigma
{
    public interface IHsmEnigmaRepository : IRepository
    {
        ServiceEntityResponse<ENIGMA> GetEnigmaKeyList(int enigmaMainKeyId, int? enigmaKeyNo = null, string keylmk = "", string keycv = "", string doublekeylmk = "", string doublekeycv = "");
        ServiceEntityResponse<ENIGMA_DEFAULT_KEYS> GetEnigmaDefaultKeyList();
        ServiceEntityResponse<HSMPARAM> GetActiveHsmParam();
    }
}