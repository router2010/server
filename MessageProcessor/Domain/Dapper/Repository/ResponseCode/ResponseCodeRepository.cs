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

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.ResponseCode
{
    public class ResponseCodeRepository : IResponseCodeRepository
    {
        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            }
        }

        public ServiceEntityResponse<RESPONSE_CODES> GetResponseCodeList(int? responseCodeId = null, string responseCode = "", string internalResponseCode = "", string internalResponseMessage = "")
        {
            var serviceEntityResponse = new ServiceEntityResponse<RESPONSE_CODES>();
            using (var cn = Connection)
            {
                List<RESPONSE_CODES> responseCodeList;
                var valid = CacheManager.TryGet("responseCodeList", out responseCodeList);
                if (!valid && responseCodeList == null)
                {
                    try
                    {
                        var responseCodes = cn.Query<RESPONSE_CODES>(@"SELECT * FROM [REWARDO].[RESPONSE_CODES] RC 
                                                                 WHERE (ISNULL(@responseCodeId,'')='' OR RC.RESPONSE_CODE_ID=@responseCodeId) AND
                                                                       (ISNULL(@responseCode,'')='' OR  RC.RESPONSE_CODE=@responseCode)  AND
                                                                       (ISNULL(@internalResponseCode,'')='' OR  RC.INTERNAL_RESPONSE_CODE=@internalResponseCode)  AND
                                                                       (ISNULL(@internalResponseMessage,'')='' OR  RC.INTERNAL_ERROR_MESSAGE=@internalResponseMessage)",
                            new
                            {
                                responseCodeId,
                                responseCode,
                                internalResponseCode,
                                internalResponseMessage
                            }).ToList();

                        if (responseCodes.Any())
                        {
                            serviceEntityResponse.EntityDataList = responseCodes;
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                            CacheManager.Set("responseCodeList", responseCodes);
                        }
                        else
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.RESPONSE_CODES_NOT_FOUND;
                    }
                    catch (System.Exception ex)
                    {
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
                else
                {
                    serviceEntityResponse.EntityDataList = responseCodeList;
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
            }

            return serviceEntityResponse;
        }

        public ServiceEntityResponse<RESPONSE_CODES> GetResponseCodeByInternalResponseCode(string internalResponseCode)
        {
            var serviceEntityResponse = new ServiceEntityResponse<RESPONSE_CODES>();
            using (var cn = Connection)
            {
                List<RESPONSE_CODES> responseCodeList;
                var valid = CacheManager.TryGet("responseCodeList", out responseCodeList);
                if (!valid && responseCodeList == null)
                {
                    try
                    {
                        var responseCodes = cn.Query<RESPONSE_CODES>(@"SELECT * FROM [REWARDO].[RESPONSE_CODES]").ToList();
                        if (responseCodes.Any())
                        {
                            var responseCode = responseCodes.FirstOrDefault(r => r.INTERNAL_RESPONSE_CODE == internalResponseCode);
                            if (responseCode != null)
                            {
                                serviceEntityResponse.EntityData = responseCode;
                                serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                            }
                            else
                                serviceEntityResponse.ResponseCode = ResponseCodesInternal.RESPONSE_CODES_NOT_FOUND;

                            CacheManager.Set("responseCodeList", responseCodes);
                        }
                        else
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.RESPONSE_CODES_NOT_FOUND;
                    }
                    catch (System.Exception ex)
                    {
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
                else
                {
                    var responseCode = responseCodeList.FirstOrDefault(r => r.INTERNAL_RESPONSE_CODE == internalResponseCode);
                    if (responseCode != null)
                    {
                        serviceEntityResponse.EntityData = responseCode;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.RESPONSE_CODES_NOT_FOUND;
                }
            }
            return serviceEntityResponse;
        }
    }
}