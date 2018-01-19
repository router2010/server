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

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.HsmEnigma
{
    public class HsmEnigmaRepository : IHsmEnigmaRepository
    {
        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            }
        }

        public ServiceEntityResponse<ENIGMA> GetEnigmaKeyList(int enigmaMainKeyId,int? enigmaKeyNo, string keylmk, string keycv, string doublekeylmk, string doublekeycv)
        {
            var serviceEntityResponse = new ServiceEntityResponse<ENIGMA>();
            using (var cn = Connection)
            {
                List<ENIGMA> enigmaList;
                var valid = CacheManager.TryGet("enigmaList", out enigmaList);
                if (!valid && enigmaList == null)
                {
                    try
                    {
                        var enigma = cn.Query<ENIGMA>(@"SELECT * FROM HSM.[ENIGMA] E 
                                                                 WHERE
                                                                       E.ENIGMA_MAIN_KEY_ID=@enigmaMainKeyId AND
                                                                       (ISNULL(@keylmk,'')='' OR E.KEYLMK=@keylmk) AND
                                                                       (ISNULL(@keycv,'')='' OR  E.KEYCV=@keycv)  AND
                                                                       (ISNULL(@doublekeylmk,'')='' OR  E.DOUBLEKEYLMK=@doublekeylmk )  AND
                                                                       (ISNULL(@doublekeycv,'')='' OR  E.DOUBLEKEYCV=@doublekeycv )  AND
                                                                       (ISNULL(@enigmaKeyNo,'')='' OR  E.ENIGMA_KEY_ID=@enigmaKeyNo )",
                            new
                            {
                                keylmk,
                                keycv,
                                doublekeylmk,
                                doublekeycv,
                                enigmaKeyNo,
                                enigmaMainKeyId
                            }).ToList();

                        if (enigma.Any())
                        {
                            serviceEntityResponse.EntityDataList = enigma;
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                            CacheManager.Set("enigmaList", enigma);
                        }
                        else
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.ENIGMA_KEY_NOT_FOUND;
                    }
                    catch (System.Exception ex)
                    {
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
                else
                {
                    serviceEntityResponse.EntityDataList = enigmaList;
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
            }

            return serviceEntityResponse;
        }

        public ServiceEntityResponse<ENIGMA_DEFAULT_KEYS> GetEnigmaDefaultKeyList()
        {
            var serviceEntityResponse = new ServiceEntityResponse<ENIGMA_DEFAULT_KEYS>();
            using (var cn = Connection)
            {
                List<ENIGMA_DEFAULT_KEYS> enigmaDefaultKeyList;
                var valid = CacheManager.TryGet("enigmaDefaultKeyList", out enigmaDefaultKeyList);
                if (!valid && enigmaDefaultKeyList == null)
                {
                    try
                    {
                        enigmaDefaultKeyList = cn.Query<ENIGMA_DEFAULT_KEYS>("SELECT * FROM [HSM].[ENIGMA_DEFAULT_KEYS]").ToList();

                        if (enigmaDefaultKeyList.Any())
                        {
                            serviceEntityResponse.EntityDataList = enigmaDefaultKeyList;
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                            CacheManager.Set("enigmaDefaultKeyList", enigmaDefaultKeyList);
                        }
                        else
                        {
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.NO_KEY_FOUND;
                        }
                    }
                    catch (System.Exception ex)
                    {
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
                else
                {
                    serviceEntityResponse.EntityDataList = enigmaDefaultKeyList;
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
            }

            return serviceEntityResponse;
        }

        public ServiceEntityResponse<HSMPARAM> GetActiveHsmParam()
        {
            var serviceEntityResponse = new ServiceEntityResponse<HSMPARAM>();
            using (var cn = Connection)
            {
                HSMPARAM hsmParam;
                var valid = CacheManager.TryGet("hsmParam", out hsmParam);
                if (!valid && hsmParam == null)
                {
                    try
                    {
                        hsmParam = cn.Query<HSMPARAM>("SELECT * FROM [HSM].[HSMPARAM] H WHERE H.STATUS = 735").FirstOrDefault();

                        if (hsmParam != null)
                        {
                            serviceEntityResponse.EntityData = hsmParam;
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                            CacheManager.Set("hsmParam", hsmParam);
                        }
                        else
                        {
                            serviceEntityResponse.ResponseCode = ResponseCodesInternal.ACTIVE_HSM_NOT_FOUND;
                        }
                    }
                    catch (System.Exception ex)
                    {
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
                else
                {
                    serviceEntityResponse.EntityData = hsmParam;
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
            }

            return serviceEntityResponse;
        }
    }
}