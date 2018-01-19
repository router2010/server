using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Cache;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction
{
    public class TransactionRepository : ITransactionRepository
    {
        public static IDbConnection Connection
        {
            get
            {
                return new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            }
        }

        public ServiceEntityResponse<CardDataDto> GetCardholderData(string cardnoHash, string merchantCode)
        {
            ServiceEntityResponse<CardDataDto> serviceEntityResponse = new ServiceEntityResponse<CardDataDto>();

            string sql = @"SELECT C.CARD_ID,F.CARD_ID,CT.CARDPRODUCT_ID,MCTP.MERCHANT_CARDTYPE_PERMISSION_ID, C.*, F.*, CT.*,MCTP.*
                           FROM [REWARDO].[CARD] C WITH (NOLOCK)
                           INNER JOIN [REWARDO].[FINANCIALINFO] F ON C.CARD_ID = F.CARD_ID
                           INNER JOIN [REWARDO].[CARDPRODUCT] CT ON C.CARDPRODUCT_ID = CT.CARDPRODUCT_ID
                           INNER JOIN REWARDO.MERCHANT_CARDTYPE_PERMISSION MCTP ON CT.CARDPRODUCT_ID = MCTP.CARDPRODUCT_ID
						   INNER JOIN REWARDO.MERCHANT M ON MCTP.MERCHANT_ID = M.MERCHANT_ID
                           WHERE C.CARDNO_HASH = @CARDNO_HASH AND LTRIM(RTRIM(M.MERCHANTCODE)) = LTRIM(RTRIM(@MERCHANTCODE))";

            using (IDbConnection cn = Connection)
            {
                try
                {
                    CardDataDto cardData = cn.Query<CardDataDto, CARD, FINANCIALINFO, CARDPRODUCT, MERCHANT_CARDTYPE_PERMISSION, CardDataDto>(sql,
                        (cardDatadto, card, financialInfo, cardType, merchantCardTypePermission) =>
                        {
                            cardDatadto.Card = card;
                            cardDatadto.Financialinfo = financialInfo;
                            cardDatadto.Cardproduct = cardType;
                            cardDatadto.MerchantCardtypePermission = merchantCardTypePermission;
                            return cardDatadto;
                        },
                        new { CARDNO_HASH = cardnoHash, MERCHANTCODE = merchantCode }, splitOn: "CARD_ID,CARD_ID,CARDPRODUCT_ID,MERCHANT_CARDTYPE_PERMISSION_ID").FirstOrDefault();

                    if (cardData != null)
                    {
                        serviceEntityResponse.EntityData = cardData;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.NO_CARD_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<CardRestrictionsModel> GetCardholderDailyTransactionCountAndTotalTransactionAmout(string cardnoHash)
        {
            ServiceEntityResponse<CardRestrictionsModel> serviceEntityResponse = new ServiceEntityResponse<CardRestrictionsModel>();

            string sql = @"SELECT SUM(T.TRANSACTION_AMOUNT) AS CARD_DAILY_TOTAL_TRANSACTION_AMOUNT
                           FROM TRANSACTIONS.[AUTHORIZATION] T WITH (NOLOCK)
                           WHERE CARDNO_HASH =@CARDNO_HASH
						   AND RESPONSE_CODE = '00'  
						   AND T.OPERATION_CODE = 5 
						   AND T.CANCEL_TYPE IS NULL 
						   AND  CONVERT(DATE, T.TRANSACTION_DATE) >= CONVERT(DATE, GETDATE())";

            using (IDbConnection cn = Connection)
            {
                try
                {
                    CardRestrictionsModel cardRestrictionsModel = cn.Query<CardRestrictionsModel>(sql, new
                    {
                        CARDNO_HASH = cardnoHash
                    }).FirstOrDefault();

                    if (cardRestrictionsModel != null)
                    {
                        serviceEntityResponse.EntityData = cardRestrictionsModel;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.NULL_DATA;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<ENIGMA_DEFAULT_KEYS> GetDefaultEnigmaKeyByKeyType(int KeyType)
        {
            ServiceEntityResponse<ENIGMA_DEFAULT_KEYS> serviceEntityResponse = new ServiceEntityResponse<ENIGMA_DEFAULT_KEYS>();

            string sql = @"SELECT E.* FROM [HSM].[ENIGMA_DEFAULT_KEYS] E WITH (NOLOCK) WHERE E.KEY_TYPE = @KEY_TYPE";

            using (IDbConnection cn = Connection)
            {
                try
                {
                    ENIGMA_DEFAULT_KEYS defaultEnigmaKey = cn.Query<ENIGMA_DEFAULT_KEYS>(sql, new
                    {
                        KEY_TYPE = KeyType
                    }).FirstOrDefault();

                    if (defaultEnigmaKey != null)
                    {
                        serviceEntityResponse.EntityData = defaultEnigmaKey;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.NO_KEY_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<AUTHORIZATION_PARAM> GetAuthorizationParamList(short organizationId)
        {
            ServiceEntityResponse<AUTHORIZATION_PARAM> serviceEntityResponse = new ServiceEntityResponse<AUTHORIZATION_PARAM>();
            string sql = @"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION_PARAM] A WITH (NOLOCK) WHERE A.ORGANIZATION_ID =@ORGANIZATION_ID";
            using (IDbConnection cn = Connection)
            {
                try
                {
                    List<AUTHORIZATION_PARAM> authorizationParamList;
                    var valid = CacheManager.TryGet("authorizationParamList", out authorizationParamList);
                    if (!valid && authorizationParamList == null)
                    {
                        authorizationParamList = cn.Query<AUTHORIZATION_PARAM>(sql, new { ORGANIZATION_ID = organizationId }).ToList();
                    }
                    if (authorizationParamList.Any())
                    {
                        serviceEntityResponse.EntityDataList = authorizationParamList;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        CacheManager.Set("authorizationParamList", authorizationParamList);
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_PARAM_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<AUTHORIZATION_PARAM> GetAuthorizationParamByOrganizationIdAndParamName(short organizationId, string paramName)
        {
            ServiceEntityResponse<AUTHORIZATION_PARAM> serviceEntityResponse = new ServiceEntityResponse<AUTHORIZATION_PARAM>();
            string sql = @"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION_PARAM] A WITH (NOLOCK) WHERE A.ORGANIZATION_ID =@ORGANIZATION_ID";
            using (IDbConnection cn = Connection)
            {
                try
                {
                    List<AUTHORIZATION_PARAM> authorizationParamList;
                    var valid = CacheManager.TryGet("authorizationParamList", out authorizationParamList);
                    if (!valid && authorizationParamList == null)
                    {
                        authorizationParamList = cn.Query<AUTHORIZATION_PARAM>(sql, new { ORGANIZATION_ID = organizationId }).ToList();
                    }
                    if (authorizationParamList.Any())
                    {
                        serviceEntityResponse.EntityData = authorizationParamList.FirstOrDefault(r => r.PARAM_NAME == paramName);
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                        CacheManager.Set("authorizationParamList", authorizationParamList);
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_PARAM_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<AuthorizationModel> GetAuthorizationModelByCardNoHashAndRetRefNo(string cardnoHash, string retRefNo)
        {
            ServiceEntityResponse<AuthorizationModel> serviceEntityResponse = new ServiceEntityResponse<AuthorizationModel>();

            string sql = @"SELECT A.AUTHORIZATION_ID,AE.AUTHORIZATION_EXTRA_ID,A.*,AE.* 
                           FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK) 
                           INNER JOIN [TRANSACTIONS].[AUTHORIZATION_EXTRA] AE ON A.AUTHORIZATION_ID = AE.AUTHORIZATION_ID
                           INNER JOIN [REWARDO].[CARD] C ON A.CARD_ID = C.CARD_ID
                           WHERE C.CARDNO_HASH=@CARDNO_HASH AND A.RET_REFNO=@RET_REFNO";

            using (IDbConnection cn = Connection)
            {
                try
                {
                    AuthorizationModel authorizationModel = cn.Query<AuthorizationModel, AUTHORIZATION, AUTHORIZATION_EXTRA, AuthorizationModel>(sql,
                            (authorizationmodel, authorization, authorizationExtra) =>
                            {
                                authorizationmodel.Authorization = authorization;
                                authorizationmodel.AuthorizationExtra = authorizationExtra;
                                return authorizationmodel;
                            },
                            new
                            {
                                CARDNO_HASH = cardnoHash,
                                RET_REFNO = retRefNo
                            },
                            splitOn: "AUTHORIZATION_ID,AUTHORIZATION_EXTRA_ID").FirstOrDefault();

                    if (authorizationModel != null)
                    {
                        serviceEntityResponse.EntityData = authorizationModel;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<AuthorizationReversalModel> GetAuthorizationByCardNoHashAndAuth(string cardnoHash, string authCode)
        {
            ServiceEntityResponse<AuthorizationReversalModel> serviceEntityResponse = new ServiceEntityResponse<AuthorizationReversalModel>();

            using (IDbConnection cn = Connection)
            {
                try
                {
                    AUTHORIZATION authorization = cn.Query<AUTHORIZATION>(@"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK)
                                                                            WHERE A.CARDNO_HASH = @CARDNO_HASH AND A.AUTHCODE = @AUTHCODE", new
                    {
                        CARDNO_HASH = cardnoHash,
                        AUTHCODE = authCode
                    }).FirstOrDefault();

                    if (authorization != null)
                    {
                        List<AUTHORIZATION> subTransactionList = cn.Query<AUTHORIZATION>(@"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK) 
                                                                                           WHERE A.ORG_STAN=@STAN AND A.ORG_REQUEST_MTI=@MTI AND A.ORG_TRANSACTION_DATE=@TRANSACTION_DATE AND A.CARD_ID=@CARD_ID AND RESPONSE_CODE='00'",
                                                                                           new
                                                                                           {
                                                                                               authorization.STAN,
                                                                                               authorization.MTI,
                                                                                               authorization.TRANSACTION_DATE,
                                                                                               authorization.CARD_ID
                                                                                           }).ToList();
                        serviceEntityResponse.EntityData = new AuthorizationReversalModel
                        {
                            Transaction = authorization,
                            SubTransactionList = subTransactionList
                        };
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<BatchSettlementModel> GetAuthorizationByBatchNoAndTerminalId(int batchNo, string terminalId)
        {
            ServiceEntityResponse<BatchSettlementModel> serviceEntityResponse = new ServiceEntityResponse<BatchSettlementModel>();

            string sql = @"SELECT A.OPERATION_CODE,A.ORG_OPERATION_CODE,A.CANCEL_TYPE, COUNT(A.AUTHORIZATION_ID) AS TRANSACTION_COUNT, SUM(A.TRANSACTION_AMOUNT) AS TOTAL_AMOUNT
                           FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK) WHERE A.BATCHNO=@BATCHNO and A.TERMINAL_ID=@TERMINAL_ID AND A.RESPONSE_CODE ='00' GROUP BY A.OPERATION_CODE,A.ORG_OPERATION_CODE,A.CANCEL_TYPE";

            using (IDbConnection cn = Connection)
            {
                try
                {
                    List<BatchSettlementModel> batchSettlementModelList = cn.Query<BatchSettlementModel>(sql, new
                    {
                        BATCHNO = batchNo,
                        TERMINAL_ID = terminalId
                    }).ToList();

                    if (batchSettlementModelList.Any())
                    {
                        serviceEntityResponse.EntityDataList = batchSettlementModelList;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_EXTRA_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<Model.CardTransferModel> GetCardTransfer(string newCardNo)
        {
            ServiceEntityResponse<Model.CardTransferModel> serviceEntityResponse = new ServiceEntityResponse<Model.CardTransferModel>();
            string sql = "SELECT CT.CARD_TRANSFER_ID,OCARD.CARD_ID,F.CARD_ID,CT.*,OCARD.*,F.* FROM REWARDO.CARD_TRANSFER CT WITH (NOLOCK) INNER JOIN REWARDO.CARD OCARD ON CT.OLD_CARDNO = OCARD.CARDNO " +
                         "INNER JOIN REWARDO.FINANCIALINFO F ON OCARD.CARD_ID = F.CARD_ID WHERE CT.NEW_CARDNO=@NEW_CARDNO AND CT.TRANSFER_STATUS=@TRANSFER_STATUS AND OCARD.[STATUS]=@STATUS";
            using (IDbConnection cn = Connection)
            {
                try
                {
                    Model.CardTransferModel cardTransfer = cn.Query<Model.CardTransferModel, CARD_TRANSFER, CARD, FINANCIALINFO, Model.CardTransferModel>(sql,
                    (cTransfer, cardT, card, financialInfo) =>
                    {
                        cTransfer.CardTransfer = cardT;
                        cTransfer.Card = card;
                        cTransfer.Financialinfo = financialInfo;
                        return cTransfer;
                    },
                          new
                          {
                              NEW_CARDNO = newCardNo,
                              TRANSFER_STATUS = (int)TRANSFER_STATUS.WAITING_FOR_TRANSFER,
                              STATUS = (int)CardStatus.ACTIVE
                          }, splitOn: "CARD_TRANSFER_ID,CARD_ID,CARD_ID").FirstOrDefault();

                    if (cardTransfer != null)
                    {
                        serviceEntityResponse.EntityData = cardTransfer;
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    serviceEntityResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    serviceEntityResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<AuthorizationReversalModel> GetAuthorizationByCardNoHashAndStanAndTerminalIdAndProcessingCode(string cardnoHash, string stan, string terminalId, string processingCode)
        {
            ServiceEntityResponse<AuthorizationReversalModel> serviceEntityResponse = new ServiceEntityResponse<AuthorizationReversalModel>();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    AUTHORIZATION authorization = cn.Query<AUTHORIZATION>(@"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK)
                                                                          WHERE A.CARDNO_HASH = @CARDNO_HASH AND A.STAN = @STAN AND A.TERMINAL_ID=@TERMINAL_ID
                                                                          AND A.PROCESSING_CODE = @PROCESSING_CODE",
                                                                          new
                                                                          {
                                                                              CARDNO_HASH = cardnoHash,
                                                                              STAN = stan,
                                                                              TERMINAL_ID = terminalId,
                                                                              PROCESSING_CODE = processingCode
                                                                          }).FirstOrDefault();
                    if (authorization != null)
                    {

                        List<AUTHORIZATION> subTransactionList = cn.Query<AUTHORIZATION>(@"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK)
                                                                                           WHERE A.ORG_STAN=@STAN AND A.ORG_REQUEST_MTI=@MTI AND A.ORG_TRANSACTION_DATE=@TRANSACTION_DATE AND A.CARD_ID = @CARD_ID AND RESPONSE_CODE='00' AND A.MTI='0420'",
                                                                                           new
                                                                                           {
                                                                                               authorization.STAN,
                                                                                               authorization.MTI,
                                                                                               authorization.TRANSACTION_DATE,
                                                                                               authorization.CARD_ID
                                                                                           }).ToList();

                        serviceEntityResponse.EntityData = new AuthorizationReversalModel
                        {
                            Transaction = authorization,
                            SubTransactionList = subTransactionList
                        };
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServiceEntityResponse<AuthorizationReversalModel> GetAuthorizationByCardNoHashAndRRNAndAutCodeAndTerminalId(string cardnoHash, string retRefNo, string autCode, string terminalId)
        {
            ServiceEntityResponse<AuthorizationReversalModel> serviceEntityResponse = new ServiceEntityResponse<AuthorizationReversalModel>();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    AUTHORIZATION authorization = cn.Query<AUTHORIZATION>(@"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK)
                                                                          WHERE A.CARDNO_HASH = @CARDNO_HASH AND A.RET_REFNO = @RET_REFNO AND A.AUTHCODE=@AUTHCODE AND A.TERMINAL_ID=@TERMINAL_ID",
                                                                          new
                                                                          {
                                                                              CARDNO_HASH = cardnoHash,
                                                                              RET_REFNO = retRefNo,
                                                                              AUTHCODE = autCode,
                                                                              TERMINAL_ID = terminalId,
                                                                          }).FirstOrDefault();
                    if (authorization != null)
                    {
                        List<AUTHORIZATION> subTransactionList = cn.Query<AUTHORIZATION>(@"SELECT * FROM [TRANSACTIONS].[AUTHORIZATION] A WITH (NOLOCK)
                                                                                           WHERE A.ORG_STAN=@STAN AND A.ORG_REQUEST_MTI=@MTI AND A.ORG_TRANSACTION_DATE=@TRANSACTION_DATE AND A.CARD_ID = @CARD_ID AND RESPONSE_CODE='00' AND A.MTI='0200'",
                                                                                           new
                                                                                           {
                                                                                               authorization.STAN,
                                                                                               authorization.MTI,
                                                                                               authorization.TRANSACTION_DATE,
                                                                                               authorization.CARD_ID
                                                                                           }).ToList();

                        serviceEntityResponse.EntityData = new AuthorizationReversalModel
                        {
                            Transaction = authorization,
                            SubTransactionList = subTransactionList
                        };
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    else
                        serviceEntityResponse.ResponseCode = ResponseCodesInternal.AUTHORIZATION_NOT_FOUND;
                }
                catch (System.Exception ex)
                {
                    throw new System.Exception(ex.Message);
                }
            }
            return serviceEntityResponse;
        }

        public ServicePrimitiveResponse FullAuthorization(AUTHORIZATION_MONET authorizationMonetResponse, AUTHORIZATION authorization, ProcessorModel processorModel)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        if (authorization != null)
                        {
                            authorization.CHECKSUM = authorization.GetHashCode();
                            cn.Insert(authorization, tran);
                            if (processorModel != null)
                            {
                                if (processorModel.Card != null)
                                    cn.Update(processorModel.Card, tran);

                                if (processorModel.Financialinfo != null)
                                    cn.Update(processorModel.Financialinfo, tran);

                                if (processorModel.CardStatusLog != null)
                                    cn.Insert(processorModel.CardStatusLog, tran);

                                // For Card Transfer process
                                //if (authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                                //{
                                //    cn.Update(processorModel.CardTransferModel.Card);
                                //    cn.Update(processorModel.CardTransferModel.Financialinfo);
                                //    cn.Update(processorModel.CardTransferModel.CardTransfer);

                                //    foreach (AUTHORIZATION auth in processorModel.CardTransferModel.AuthorizationList)
                                //    {
                                //        cn.Insert(auth);
                                //    }
                                //}
                            }
                        }

                        authorizationMonetResponse.CHECKSUM = authorizationMonetResponse.GetHashCode();
                        cn.Insert(authorizationMonetResponse, tran);

                        tran.Commit();
                        servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    catch (System.Exception ex)
                    {
                        tran.Rollback();
                        servicePrimitiveResponse.ResponseMessage = ex.Message;
                        servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
            }
            return servicePrimitiveResponse;
        }

        public ServicePrimitiveResponse FullAuthorization(AUTHORIZATION_MONET authorizationMonetResponse, Reconciliation.FactoryPattern.Model.ProcessorModel processorModel)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        if (processorModel != null)
                        {
                            if (processorModel.ReconciliationMaster != null)
                            {
                                cn.Insert(processorModel.ReconciliationMaster, tran);
                                cn.Execute("UPDATE TRANSACTIONS.[AUTHORIZATION] SET MATCHED='M',MATCHED_DATE=GETDATE() WHERE BATCHNO=@BATCHNO AND TERMINAL_ID=@TERMINAL_ID", new
                                {
                                    BATCHNO = processorModel.ReconciliationMaster.BATCHNO,
                                    TERMINAL_ID = processorModel.ReconciliationMaster.TERMINAL_ID
                                }, tran);
                            }
                        }

                        authorizationMonetResponse.CHECKSUM = authorizationMonetResponse.GetHashCode();
                        cn.Insert(authorizationMonetResponse, tran);


                        tran.Commit();
                        servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    catch (System.Exception ex)
                    {
                        tran.Rollback();
                        servicePrimitiveResponse.ResponseMessage = ex.Message;
                        servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
            }
            return servicePrimitiveResponse;
        }

        public ServicePrimitiveResponse InsertAuthorizationMonet(AUTHORIZATION_MONET authorizationMonet)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    cn.Insert(authorizationMonet);
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
                catch (System.Exception ex)
                {
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    servicePrimitiveResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return servicePrimitiveResponse;
        }

        public ServicePrimitiveResponse UpdateCard(CARD card, CARD_STATUS_LOG cardStatusLog)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                cn.Open();
                using (var tran = cn.BeginTransaction())
                {
                    try
                    {
                        cn.Update(card, tran);

                        if (cardStatusLog != null)
                            cn.Insert(cardStatusLog, tran);

                        tran.Commit();
                        servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                    }
                    catch (System.Exception ex)
                    {
                        tran.Rollback();
                        servicePrimitiveResponse.ResponseMessage = ex.Message;
                        servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                        throw new System.Exception(ex.Message);
                    }
                }
            }
            return servicePrimitiveResponse;

        }

        public ServicePrimitiveResponse InsertCardPinStat(CARD_PIN_STATUS cardPinStat)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    cn.Insert(cardPinStat);
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
                catch (System.Exception ex)
                {
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    servicePrimitiveResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return servicePrimitiveResponse;
        }

        public ServicePrimitiveResponse UpdateEnigmaDefaultKey(ENIGMA_DEFAULT_KEYS enigmaDefaultKey)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    cn.Update(enigmaDefaultKey);
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;

                    CacheManager.Remove<List<ENIGMA_DEFAULT_KEYS>>("enigmaDefaultKeyList");
                }
                catch (System.Exception ex)
                {
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    servicePrimitiveResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return servicePrimitiveResponse;
        }

        public ServicePrimitiveResponse LogEnigmaPreviousDefaultKey(ENIGMA_DEFAULT_KEYS_LOG enigmaDefaultKey)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    enigmaDefaultKey.INSERTDATE = DateTime.Now;
                    enigmaDefaultKey.INSERTUSER_ID = 1;
                    cn.Insert(enigmaDefaultKey);
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
                catch (System.Exception ex)
                {
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    servicePrimitiveResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return servicePrimitiveResponse;
        }

        public ServicePrimitiveResponse UpdateAuthorization(AUTHORIZATION authorization)
        {
            ServicePrimitiveResponse servicePrimitiveResponse = new ServicePrimitiveResponse();
            using (IDbConnection cn = Connection)
            {
                try
                {
                    cn.Update(authorization);
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.SUCCESSFUL;
                }
                catch (System.Exception ex)
                {
                    servicePrimitiveResponse.ResponseCode = ResponseCodesInternal.DB_ERROR;
                    servicePrimitiveResponse.ResponseMessage = ex.Message;
                    throw new System.Exception(ex.Message);
                }
            }
            return servicePrimitiveResponse;
        }
    }
}