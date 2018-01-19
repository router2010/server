using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Cache;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.MerchantCategoryCodes
{
    public class MerchantCategoryCodesRepository : IMerchantCategoryCodesRepository
    {
        public static IDbConnection Connection
        {
            get
            {
                return new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            }
        }

        public ServiceEntityResponse<MERCHANT_CATEGORY_CODE> GetMerchantCategoryCodesByCategoryCode(string merchantCategoryCode)
        {
            var serviceEntityResponse = new ServiceEntityResponse<MERCHANT_CATEGORY_CODE>();
            using (var cn = Connection)
            {
                List<MERCHANT_CATEGORY_CODE> merchantCategoryCodes;
                var valid = CacheManager.TryGet("merchantCategoryCodes", out merchantCategoryCodes);
                if (!valid && merchantCategoryCodes == null)
                {
                    try
                    {
                        var responseCodes = cn.Query<MERCHANT_CATEGORY_CODE>(@"SELECT * FROM [REWARDO].[MERCHANT_CATEGORY_CODE]").ToList();
                        if (responseCodes.Any())
                        {
                            MERCHANT_CATEGORY_CODE categorycode = responseCodes.FirstOrDefault(r => r.CATEGORYCODE == merchantCategoryCode);
                            if (categorycode != null)
                            {
                                serviceEntityResponse.EntityData = categorycode;
                                serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                            }
                            else
                                serviceEntityResponse.ResponseCode = ResponseCodesInternal.MERCHANTCATEGORY_CODES_NOT_FOUND;

                            CacheManager.Set("merchantCategoryCodes", responseCodes);
                        }
                        else
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.MERCHANTCATEGORY_CODES_NOT_FOUND;
                    }
                    catch (System.Exception ex)
                    {
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
                else
                {
                    MERCHANT_CATEGORY_CODE categorycode = merchantCategoryCodes.FirstOrDefault(r => r.CATEGORYCODE == merchantCategoryCode);
                    if (categorycode != null)
                    {
                        serviceEntityResponse.EntityData = categorycode;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.MERCHANTCATEGORY_CODES_NOT_FOUND;
                }
            }
            return serviceEntityResponse;
        }
    }
}