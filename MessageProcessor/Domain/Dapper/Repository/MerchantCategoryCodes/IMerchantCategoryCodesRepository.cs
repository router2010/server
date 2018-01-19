using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.MerchantCategoryCodes
{
    public interface IMerchantCategoryCodesRepository : IRepository
    {
        ServiceEntityResponse<MERCHANT_CATEGORY_CODE> GetMerchantCategoryCodesByCategoryCode(string merchantCategoryCode);
    }
}