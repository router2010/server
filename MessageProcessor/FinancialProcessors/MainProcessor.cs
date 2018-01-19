using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Hsm.HsmOperations;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Processors;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.CardTypeSpecifications;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors
{
    public class MainProcessor : IProcessor
    {
        private RequestModel RequestModel;
        private ResponseModel ResponseModel;

        private AUTHORIZATION Authorization;
        private AUTHORIZATION_MONET AuthorizationMonetRequest;
        private AUTHORIZATION_MONET AuthorizationMonetResponse;

        private string CardNo = string.Empty;
        private string CardNoHash = string.Empty;
        private bool _pinflag = false;
        private bool _addArpc;
        private string Arpc;
        private bool unitTest = false;

        private CardDataDto CardData;
        private ProcessorModel ProcessorModel;

        private readonly IsoMsgContainerReflection _isoMsgContainerReflection;
        private readonly AuthorizationCardNetReflection _authorizationMonetReflection;
        private readonly AuthorizationReflection _authorizationReflection;
        private readonly CommonReflection _commonReflection;

        private List<int> GlobalMissingFieldList { get; set; }

        public MainProcessor()
        {
            AuthorizationMonetRequest = new AUTHORIZATION_MONET();
            AuthorizationMonetResponse = new AUTHORIZATION_MONET();

            _isoMsgContainerReflection = new IsoMsgContainerReflection();
            _authorizationMonetReflection = new AuthorizationCardNetReflection();
            _authorizationReflection = new AuthorizationReflection();
            _commonReflection = new CommonReflection();

            GlobalMissingFieldList = new List<int>();
        }

        public byte[] Process(IsoMsgContainer isoMessageContainer)
        {
            byte[] resMsg;
            try
            {
                FillAuthorizationForBeginning(isoMessageContainer);

                GlobalMissingFieldList = FillRequestObjectFromIsoContainer(isoMessageContainer);

                InsertAuthorizationMonetRequest(isoMessageContainer);

                FillCardNoFromField2OrTrack2();

                GetCardDataFromDatabase();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    SetCVVOriCVV();

                SetOperationCode(isoMessageContainer);

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CheckCardProductStatus();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CheckCardStatus();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CheckCardExpiryDate();

                //if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                //    CheckTerminalType();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CheckTrack2FromCardData();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    ParsePosServiceEntryMode();

                //if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL) // TODO : Sertifikasyondan sonra cardproduct tablosuna ekle ve hata kodunu TG yap aç.....
                //    CheckAtc();

                //if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                //    SetPinRequiredForAtm();

                //if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                //    CheckPin();

                //if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                //    CheckCVI2(); 

                //dCVV method hazır contacless işlem için geliştirme daha sonra yapılacak
                //if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                //    CheckdCVV();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CheckCardRestrictions();

                if (Authorization.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.NO_CARD_FOUND)
                    FillAuthorazationFromCardData();

                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                    CallProcessor();
                else
                    _commonReflection.TryToFillObject(RequestModel, out ResponseModel);

                FillAuthorization();

                if (GlobalMissingFieldList.Count > 0)
                    SetAdditionalResponseData(GlobalMissingFieldList);

                AuthorizationMonetResponse = _authorizationMonetReflection.TryToFillAuthorizationMonetFromObject(ResponseModel, AuthorizationMonetResponse);

                if (!_authorizationMonetReflection.ValidationErrorModel.IsValid)
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;

                SetResponseMessage();
                SetField63();

                if (_addArpc)
                {
                    if (ResponseModel.IccData == null)
                        ResponseModel.IccData = new IccContainer();

                    ResponseModel.IccData.AddTag(IccTag.IssuerAuthenticationData, Arpc);
                }

                AuthorizationMonetResponse = _authorizationMonetReflection.FillAuthorizationMonetResponse(AuthorizationMonetResponse, Authorization, isoMessageContainer, ResponseModel, out resMsg);
                AuthorizationMonetResponse.NETWORK_IDENTIFIER = "C";

                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    unitOfWork.TransactionRepository.FullAuthorization(AuthorizationMonetResponse, Authorization, ProcessorModel);
                }
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("Processor Exception:{0}", ex)
                });

                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                resMsg = MessageParserHelper.GetParserSimpleResponseMessage(isoMessageContainer.Mti, "SH", "Parser Error", false);
            }
            return resMsg;
        }

        private void FillAuthorizationForBeginning(IsoMsgContainer isoMessageContainer)
        {
            Authorization = new AUTHORIZATION
            {
                RET_REFNO = Randomize.GetRandomRRN(),
                TRANSACTION_HOST_DATE = DateTime.Now,
                TRANSACTION_UTC_DATE = DateTime.UtcNow,
                MTI = isoMessageContainer.Mti.ToString(),
                MATCHED = "W",
                INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL
            };
        }

        private List<int> FillRequestObjectFromIsoContainer(IsoMsgContainer isoMessageContainer)
        {
            List<int> missingFieldList = new List<int>();
            if (!_isoMsgContainerReflection.TryToFillRequestObjectFromIsoContainer(isoMessageContainer, out RequestModel))
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                AuthorizationMonetRequest.ERROR_MESSAGE = _isoMsgContainerReflection.ValidationErrorModel.JsonErrorMessage;
                foreach (ErrorModel errorModel in _isoMsgContainerReflection.ValidationErrorModel.ErrorList)
                {
                    missingFieldList.Add(errorModel.PropertyId.GetValueOrDefault());
                }
            }
            return missingFieldList;
        }

        private void InsertAuthorizationMonetRequest(IsoMsgContainer isoMessageContainer)
        {
            AuthorizationMonetRequest = _authorizationMonetReflection.TryToFillAuthorizationMonetFromObject(RequestModel, AuthorizationMonetRequest);
            if (!_authorizationMonetReflection.ValidationErrorModel.IsValid)
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
            else
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;

            AuthorizationMonetRequest = _authorizationMonetReflection.FillAuthorizationMonetRequest(AuthorizationMonetRequest, Authorization, isoMessageContainer, RequestModel);
            AuthorizationMonetRequest.NETWORK_IDENTIFIER = "C";

            var response = GetResponseCode(AuthorizationMonetRequest.INTERNAL_RESPONSE_CODE);
            if (response != null)
            {
                AuthorizationMonetRequest.RESPONSE_CODE = response.RESPONSE_CODE;
                AuthorizationMonetRequest.INTERNAL_ERROR_MESSAGE = response.INTERNAL_ERROR_MESSAGE;
            }

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.TransactionRepository.InsertAuthorizationMonet(AuthorizationMonetRequest);
            }
        }

        private RESPONSE_CODES GetResponseCode(string internalResponseCode)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<RESPONSE_CODES> serviceEntityResponse = unitOfWork.ResponseCodeRepository.GetResponseCodeByInternalResponseCode(internalResponseCode);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    return serviceEntityResponse.EntityData;
                }
            }
            return null;
        }

        private void FillCardNoFromField2OrTrack2()
        {
            if (!string.IsNullOrEmpty(RequestModel.Pan))
                CardNo = RequestModel.Pan;
            else if (RequestModel.Track2 != null)
                CardNo = RequestModel.Track2.Pan;
            else
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.CARDNO_IN_FIELD2_TRACK2_EMPTY;
                GlobalMissingFieldList.Add(35);
                GlobalMissingFieldList.Add(2);
                if (!unitTest)
                {
                    Program.LogClass.AddLog(new LogMessage
                    {
                        Level = LogLevel.Error,
                        Type = LogType.Task,
                        Message = "Iso Message does not have Cardno"
                    });
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, "Iso Message does not have Cardno");
                }
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                CardNoHash = CryptographyHelper.CreateMd5(CardNo);
                if (!unitTest)
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Message CardnoHash:{0}", CardNoHash));
            }
        }

        private void GetCardDataFromDatabase()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<CardDataDto> serviceEntityResponse = unitOfWork.TransactionRepository.GetCardholderData(CardNoHash, RequestModel.MerchantId.Trim());
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    CardData = serviceEntityResponse.EntityData;
                    CardData.CURRENCY_CODE = RequestModel.CurrencyCode; // TODO : Saçma ama napıcan..
                    if (!unitTest)
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Card data found:{0}", CardNoHash));
                }
                else
                {
                    Authorization.CARDNO_HASH = CardNoHash;
                    Authorization.INTERNAL_RESPONSE_CODE = serviceEntityResponse.ResponseCode;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Global,
                            Message = string.Format("Cardno not found:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Cardno not found:{0}", CardNoHash));
                    }
                }
            }
        }

        private void SetCVVOriCVV()
        {
            if (RequestModel.Track1 != null && RequestModel.Track1.ArrayOfTrack1 != null && RequestModel.Track1.ArrayOfTrack1.Length >= 2 && RequestModel.Track1.ArrayOfTrack1[2].Length >= 7)
            {
                int offset = 14;
                RequestModel.Track1.Cvv = RequestModel.Track1.ArrayOfTrack1[2].Substring(offset, 3);
            }
            if (RequestModel.Track2 != null && RequestModel.Track2.ArrayOfTrack2 != null && RequestModel.Track2.ArrayOfTrack2.Length == 2)
            {
                int offset = 12;
                RequestModel.Track2.CvvOriCvv = RequestModel.Track2.ArrayOfTrack2[1].Substring(offset, 3);
            }
        }

        private void SetOperationCode(IsoMsgContainer isoMessageContainer)
        {
            switch (isoMessageContainer.Mti.Class)
            {
                case IsoClass.Authorization:
                    switch (RequestModel.ProcessingCode)
                    {
                        case ProcessingCode.PURCHASE:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_PURCHASE;
                            break;
                        case ProcessingCode.RETURN:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_RETURN;
                            break;
                        case ProcessingCode.REVERSAL:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_REVERSAL;
                            break;
                        case ProcessingCode.CARDLOAD:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_CARD_LOAD;
                            break;
                        case ProcessingCode.MINISTATEMENTENQUIRY:
                            //Authorization.OPERATION_CODE = (short)OperationsCode.;
                            break;
                        case ProcessingCode.BALANCEENQUIRY:
                        case ProcessingCode.BONUSBALANCEENQUIRY:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_INQUIRY;
                            break;
                        case ProcessingCode.TRANSFER:
                            //Authorization.OPERATION_CODE = (short)OperationsCode.;
                            break;
                        case ProcessingCode.ENDOFDAY:
                            //Authorization.OPERATION_CODE = (short)OperationsCode.;
                            break;
                        default:
                            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.UNSUPPORTED_TRANSACTION;
                            break;
                    }
                    break;
                case IsoClass.Financial:
                    switch (RequestModel.ProcessingCode)
                    {
                        case ProcessingCode.PURCHASE:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_PURCHASE;
                            break;
                        case ProcessingCode.RETURN:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_RETURN;
                            break;
                        case ProcessingCode.REVERSAL:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_REVERSAL;
                            break;
                        case ProcessingCode.CARDLOAD:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_CARD_LOAD;
                            break;
                        case ProcessingCode.MINISTATEMENTENQUIRY:
                            //Authorization.OPERATION_CODE = (short)OperationsCode.;
                            break;
                        case ProcessingCode.BALANCEENQUIRY:
                        case ProcessingCode.BONUSBALANCEENQUIRY:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_INQUIRY;
                            break;
                        case ProcessingCode.CARDACTIVATION:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_ACTIVATION;
                            break;
                        case ProcessingCode.TRANSFER:
                            //Authorization.OPERATION_CODE = (short)OperationsCode.;
                            break;
                        case ProcessingCode.ENDOFDAY:
                            //Authorization.OPERATION_CODE = (short)OperationsCode.;
                            break;
                        default:
                            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.UNSUPPORTED_TRANSACTION;
                            break;
                    }
                    break;
                case IsoClass.Reversal:
                    switch (RequestModel.ProcessingCode)
                    {
                        case ProcessingCode.PURCHASE:
                        case ProcessingCode.CARDLOAD:
                        case ProcessingCode.TRANSFER:
                        case ProcessingCode.CARDACTIVATION:
                            Authorization.OPERATION_CODE = (short)OperationsCode.PP_REVERSAL;
                            break;
                        default:
                            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.UNSUPPORTED_TRANSACTION;
                            break;
                    }
                    break;
                default:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.UNSUPPORTED_TRANSACTION;
                    break;
            }
        }

        private void CheckCardProductStatus()
        {
            ISpecification<CardDataDto> validSpecification = new ValidCardProductStatusSpecification();
            if (!validSpecification.IsSatisfiedBy(CardData))
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INACTIVE_CARD_PRODUCT_STATUS;
                if (!unitTest)
                {
                    Program.LogClass.AddLog(new LogMessage
                    {
                        Level = LogLevel.Error,
                        Type = LogType.Task,
                        Message = string.Format("Invalid Card Product Status For Cardno:{0}", CardNoHash)
                    });
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid Card Product Status For Cardno:{0}", CardNoHash));
                }
            }
        }

        private void CheckCardStatus()
        {
            if ((/*RequestModel.ProcessingCode == ProcessingCode.CARDLOAD ||*/ RequestModel.ProcessingCode == ProcessingCode.CARDACTIVATION)
                && CardData.Card.STATUS == (int)CardStatus.PERSONALIZED)
                return;

            switch (CardData.Card.STATUS)
            {
                case (int)CardStatus.PERSONALIZED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.PERSONALIZED;
                    break;
                case (int)CardStatus.DELIVERED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.PERSONALIZED;
                    break;
                case (int)CardStatus.EXPIRED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXPIRED_CARD_STATUS;
                    break;
                case (int)CardStatus.CANCELLED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.CANCELLED_CARD_STATUS;
                    break;
                case (int)CardStatus.TRANSFERRED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSFER;
                    break;
                case (int)CardStatus.BLOCKED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BLOCKED_CARD_STATUS;
                    break;
                case (int)CardStatus.TO_BE_PRINTED:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TO_BE_PRINTED;
                    break;
                case (int)CardStatus.SENT_TO_PERSONALIZATION:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SENT_TO_PERSONALIZATION;
                    break;
                case (int)CardStatus.ACTIVE:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL; // Bu durumda activation işlemini birden fazla yapabiliyor.    
                    break;
                default:
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INACTIVE_CARD;
                    break;
            }
        }

        private void CheckCardExpiryDate()
        {
            if (RequestModel.ExpirationDate.HasValue)
            {
                if (RequestModel.ExpirationDate != CardData.Card.EXPIRYDATE)
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_CARD_EXPIRYDATE_MISMATCH;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Task,
                            Message = string.Format("Database and Card Expiry Date mismatch CardNo:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Database and Card Expiry Date mismatch CardNo:{0}", CardNoHash));
                    }
                }

                if (DateTime.Now.Date >= RequestModel.ExpirationDate)
                {
                    CARD_STATUS_LOG cardStatusLog = new CARD_STATUS_LOG
                    {
                        CARD_ID = CardData.Card.CARD_ID,
                        SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                        INSERTDATE = DateTime.Now,
                        OLD_STATUS = CardData.Card.STATUS,
                        NEW_STATUS = (int)CardStatus.EXPIRED
                    };
                    CardData.Card.STATUS = (int)CardStatus.EXPIRED;
                    using (UnitOfWork unitOfWork = new UnitOfWork())
                    {
                        unitOfWork.TransactionRepository.UpdateCard(CardData.Card, cardStatusLog);
                    }
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXPIRED_CARD_STATUS;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Task,
                            Message = string.Format("Card Expired CardNo:{0} ExpiryDate Check Date {1}", CardNoHash, DateTime.Now.Date)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Card Expired CardNo:{0} ExpiryDate Check Date {1}", CardNoHash, DateTime.Now.Date));
                    }
                }
            }
            else if (CardData.Card.EXPIRYDATE.Date < DateTime.Now.Date)
            {
                CARD_STATUS_LOG cardStatusLog = new CARD_STATUS_LOG
                {
                    CARD_ID = CardData.Card.CARD_ID,
                    SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                    INSERTDATE = DateTime.Now,
                    OLD_STATUS = CardData.Card.STATUS,
                    NEW_STATUS = (int)CardStatus.EXPIRED
                };
                CardData.Card.STATUS = (int)CardStatus.EXPIRED;
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    unitOfWork.TransactionRepository.UpdateCard(CardData.Card, cardStatusLog);
                }
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXPIRED_CARD_STATUS;
                if (!unitTest)
                {
                    Program.LogClass.AddLog(new LogMessage
                    {
                        Level = LogLevel.Error,
                        Type = LogType.Task,
                        Message = string.Format("Card Expired CardNo:{0} ExpiryDate Check Date {1}", CardNoHash, DateTime.Now.Date)
                    });
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Card Expired CardNo:{0} ExpiryDate Check Date {1}", CardNoHash, DateTime.Now.Date));
                }
            }
        }

        //private void CheckTerminalType()
        //{
        //    ISpecification<NationalPointOfService> validSpecification = new TerminalTypeSpecification();
        //    if (!validSpecification.IsSatisfiedBy(RequestModel.NationalPointOfService))
        //    {
        //        Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.TRANSACTION_NOT_PERMITTED_TO_TERMINAL;
        //        if (!unitTest)
        //        {
        //            Program.LogClass.AddLog(new LogMessage
        //            {
        //                Level = LogLevel.Error,
        //                Type = LogType.Task,
        //                Message = string.Format("Invalid NationalPointOfPos Data:{0}", RequestModel.NationalPointOfService)
        //            });
        //            Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid NationalPointOfPos Data:{0}", RequestModel.NationalPointOfService));
        //        }
        //    }
        //}

        private void CheckTrack2FromCardData()
        {
            if (RequestModel.Track2 != null)
            {
                if (RequestModel.Track2.ExpirationDate.Date != CardData.Card.EXPIRYDATE.Date)
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_CARD_EXPIRYDATE_MISMATCH;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Task,
                            Message = string.Format("Database and Card Expiry Date mismatch CardNo:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Database and Card Expiry Date mismatch CardNo:{0}", CardNoHash));
                    }
                    return;
                }

                if (CardData.Cardproduct.SERVICE_CODE == RequestModel.Track2.ServiceCode.ToString())
                    ServiceCodeCheck();
                else
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_CARD_SERVICECODE_MISMATCH;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Task,
                            Message = string.Format("Database and Card Service Code mismatch CardNo:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Database and Card Service Code mismatch CardNo:{0}", CardNoHash));
                    }
                }
            }
        }

        private void ServiceCodeCheck()
        {
            if (RequestModel.Track2.ServiceCode == null)
                return;

            switch (RequestModel.Track2.ServiceCode.ServiceCodePosition1)
            {
                case ServiceCode1.InternationalCard:
                case ServiceCode1.InternationalCardIntegratedCircuitCard:
                case ServiceCode1.NationalUseOnly:
                case ServiceCode1.NationalUseOnlyIntegratedCircuitCard:
                case ServiceCode1.PrivateLabelorProprietaryCard:
                    break;
            }

            switch (RequestModel.Track2.ServiceCode.ServiceCodePosition2)
            {
                case ServiceCode2.NormalAuthorization:
                case ServiceCode2.PositiveOnlineAuthorizationRequired:
                    break;
            }

            switch (RequestModel.Track2.ServiceCode.ServiceCodePosition3)
            {
                case ServiceCode3.PinRequired:
                case ServiceCode3.NormalCardholderVerificationNoRestrictions:
                case ServiceCode3.AtmOnlyPinrequired:
                case ServiceCode3.PinRequiredGoodsandServicesOnlyatPointofSaleNoCashback:
                case ServiceCode3.PromptforPinIfPinPadPresent:
                case ServiceCode3.PromptforPinIfPinPadPresentGoodsandServicesOnlyatPointofSaleNoCashback:
                    break;
            }
        }

        private void ParsePosServiceEntryMode()
        {
            if (RequestModel.PosEntryMode == null)
                return;

            if (RequestModel.PosEntryMode.PosEntryModeFirst != PosServiceEntryMode.MagneticStripe &&
                RequestModel.PosEntryMode.PosEntryModeFirst != PosServiceEntryMode.EmvChipTransaction &&
                RequestModel.PosEntryMode.PosEntryModeFirst != PosServiceEntryMode.EmvContactlessChipTransaction &&
                RequestModel.PosEntryMode.PosEntryModeFirst != PosServiceEntryMode.FallBack &&
                RequestModel.PosEntryMode.PosEntryModeFirst != PosServiceEntryMode.FullMagneticStripe &&
                RequestModel.PosEntryMode.PosEntryModeFirst != PosServiceEntryMode.ContactlessChipTransaction)
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.UNSUPPORTED_PAN_ENTRY_MODE_IN_POS_ENTRY_MODE;
                return;
            }

            if (Authorization.OPERATION_CODE == (short)OperationsCode.PP_ACTIVATION || Authorization.OPERATION_CODE == (short)OperationsCode.PP_INQUIRY
                || Authorization.OPERATION_CODE == (short)OperationsCode.PP_REVERSAL || Authorization.OPERATION_CODE == (short)OperationsCode.PP_RETURN) // REFUND
                return;

            switch (RequestModel.PosEntryMode.PosEntryModeFirst)
            {
                case PosServiceEntryMode.MagneticStripe:
                case PosServiceEntryMode.FullMagneticStripe:
                case PosServiceEntryMode.FallBack:
                    {
                        if (RequestModel.AdditionalPrivateData != null)
                        {
                            var b3 = RequestModel.AdditionalPrivateData.Ltvs.FirstOrDefault(r => r.Tag == LtvTags.CARD_SERIAL);
                            if (b3 == null || string.IsNullOrEmpty(b3.Value))
                                CheckCVI1();
                            else
                                CheckCardMifareSerialNo(b3.Value);
                        }
                        else
                            CheckCVI1();
                    }
                    break;
                case PosServiceEntryMode.EmvChipTransaction:
                case PosServiceEntryMode.EmvContactlessChipTransaction:
                    if (RequestModel.IccData == null)
                    {
                        Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_DATA_FIELD55;
                        GlobalMissingFieldList.Add(55);
                    }
                    else
                    {
                        CheckArqcGenerateArpc();
                        CheckiCVV();
                        CheckPanSeqNo();
                        //_atcCheckStatus = true;
                    }
                    break;
                case PosServiceEntryMode.PanEntryViaElectronicCommerce:
                    //_cvi2CheckStatus = true;
                    break;
            }
        }

        private void CheckPanSeqNo()
        {
            if (Authorization.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.SUCCESSFUL)
                return;

            if (!string.IsNullOrEmpty(RequestModel.IccData.PanSequnceNumber) || !string.IsNullOrEmpty(RequestModel.CardSeqNo))
            {
                string RequestPanSeqNo = !string.IsNullOrEmpty(RequestModel.IccData.PanSequnceNumber) ? RequestModel.IccData.PanSequnceNumber : RequestModel.CardSeqNo;

                if (string.IsNullOrEmpty(RequestPanSeqNo))
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_REQUESTDATA_SEQNO_MISMATCH;
                    return;
                }

                string DbPanSeqNo = CardData.Card.CARDSEQNO;

                if (string.IsNullOrEmpty(DbPanSeqNo))
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_REQUESTDATA_SEQNO_MISMATCH;
                    return;
                }

                if (int.Parse(RequestPanSeqNo) != int.Parse(DbPanSeqNo))
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_REQUESTDATA_SEQNO_MISMATCH;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Task,
                            Message = string.Format("Invalid Pan Seq No Data CardNo:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled,
                            string.Format("Invalid Pan Seq No Data CardNo:{0}", CardNoHash));
                    }
                }
            }
        }

        //private void CheckAtc()
        //{
        //    if (_atcCheckStatus)
        //    {
        //        using (UnitOfWork unitOfWork = new UnitOfWork())
        //        {
        //            ServiceEntityResponse<CARD_EXTRA> serviceEntityResponse = unitOfWork.TransactionRepository.CheckCardExtra(CardData.Card.CARD_ID, RequestModel.IccData.DedicatedFileName);
        //            if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.DB_NOT_FOUND
        //                || RequestModel.IccData.DedicatedFileName.All(c => c != '0'))
        //            {
        //                CARD_EXTRA cardExtra = new CARD_EXTRA
        //                {
        //                    CARD_ID = CardData.Card.CARD_ID,
        //                    APPLICATION = RequestModel.IccData.DedicatedFileName,
        //                    ATC = RequestModel.IccData.ApplicationTransactionCounter
        //                };
        //                unitOfWork.TransactionRepository.InsertCardExtra(cardExtra);
        //            }
        //            else
        //            {
        //                var RequestAtc = int.Parse(RequestModel.IccData.ApplicationTransactionCounter, NumberStyles.HexNumber);
        //                var DbAtc = int.Parse(serviceEntityResponse.EntityData.ATC, NumberStyles.HexNumber);
        //                var diffAtc = RequestAtc - DbAtc;

        //                if (RequestAtc < DbAtc || diffAtc > CardData.Cardproductprofile.ALLOWABLE_ATC_DIFFERENCE_LIMIT)
        //                {
        //                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.DB_AND_REQUESTDATA_ATC_MISMATCH;
        //                    if (!unitTest)
        //                    {
        //                        Program.LogClass.AddLog(new LogMessage
        //                        {
        //                            Level = LogLevel.Error,
        //                            Type = LogType.Task,
        //                            Message = string.Format("Invalid Pan Seq No Data CardNo:{0}", CardNoHash)
        //                        });
        //                        Program.TraceClass.AddTraceIf(Program.TraceEnabled,
        //                            string.Format("Invalid Pan Seq No Data CardNo:{0}", CardNoHash));
        //                    }
        //                }
        //                else
        //                {
        //                    var updatedAtc = RequestAtc;
        //                    serviceEntityResponse.EntityData.ATC = updatedAtc.ToString("X4");
        //                    unitOfWork.TransactionRepository.UpdateCardExtra(serviceEntityResponse.EntityData);
        //                }
        //            }
        //        }
        //    }
        //}

        //private void SetPinRequiredForAtm()
        //{
        //    if (RequestModel.NationalPointOfService != null && RequestModel.NationalPointOfService.TerminalType == Common.TerminalType.AtmTerminal)
        //    {
        //        if ((RequestModel.PinData == null) && ((Authorization.MTI != MTI.AcquirerReversalRequest) && (Authorization.MTI != MTI.AcquirerReversalRequest420)))
        //        {
        //            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_DATA_FIELD52;
        //            GlobalMissingFieldList.Add(52);
        //        }
        //        else
        //        {
        //            _pinCheckStatus = true;
        //        }
        //    }
        //}

        //private void CheckPin()
        //{
        //    if ((_pinCheckStatus || RequestModel.PinData != null) && (Authorization.MTI != MTI.AcquirerReversalRequest && Authorization.MTI != MTI.AcquirerReversalRequest420))
        //    {
        //        _pinflag = true;
        //        string pinHexString = MessageParserHelper.ByteArrayToHexString(RequestModel.PinData, false);
        //        var serviceEntityResponseForPinInquary = new HsmOperations().PinInquiry(CardData, pinHexString);
        //        if (serviceEntityResponseForPinInquary.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
        //        {
        //            Authorization.INTERNAL_RESPONSE_CODE = serviceEntityResponseForPinInquary.ResponseCode;

        //            if (serviceEntityResponseForPinInquary.MissingField.HasValue)
        //            {
        //                GlobalMissingFieldList.Add(serviceEntityResponseForPinInquary.MissingField.Value);
        //            }
        //            if (!unitTest)
        //            {
        //                Program.LogClass.AddLog(new LogMessage
        //                {
        //                    Level = LogLevel.Error,
        //                    Type = LogType.Task,
        //                    Message = string.Format("Invalid PIN Data CardNo:{0} Internal Error: {1}", CardNoHash, serviceEntityResponseForPinInquary.ResponseCode)
        //                });
        //                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid PIN Data CardNo:{0}", CardNoHash));
        //            }
        //        }
        //    }
        //}

        private void CheckCVI1()
        {
            if (Authorization.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.SUCCESSFUL)
                return;

            if (Authorization.MTI != MTI.AcquirerReversalRequest && Authorization.MTI != MTI.AcquirerReversalRequest420)
            {
                string cvv = GetCvv1();
                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                {
                    var serviceEntityRespnseForCvi = new HsmOperations().VerifyCvi1(CardData, cvv);
                    if (serviceEntityRespnseForCvi.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                    {
                        Authorization.INTERNAL_RESPONSE_CODE = serviceEntityRespnseForCvi.ResponseCode;
                        if (serviceEntityRespnseForCvi.MissingField.HasValue)
                        {
                            GlobalMissingFieldList.Add(serviceEntityRespnseForCvi.MissingField.Value);
                        }
                        if (!unitTest)
                        {
                            Program.LogClass.AddLog(new LogMessage
                            {
                                Level = LogLevel.Error,
                                Type = LogType.Task,
                                Message = string.Format("Invalid CVI2 Data CardNo:{0} Internal Error: {1}", CardNoHash, serviceEntityRespnseForCvi.ResponseCode)
                            });
                            Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid CVI2 Data CardNo:{0} Internal Error: {1}", CardNoHash, serviceEntityRespnseForCvi.ResponseCode));
                        }
                    }
                }
            }
        }
        private string GetCvv1()
        {
            string cvv = string.Empty;

            //if (RequestModel.Track1 == null)
            //{
            //    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_DATA_FIELD45;
            //    GlobalMissingFieldList.Add(45);
            //}
            //else 
            if (RequestModel.Track2 == null)
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_DATA_FIELD35;
                GlobalMissingFieldList.Add(35);
            }

            // Track 1 datası hatalı geldiği için kapatıldı.
            //else if ((RequestModel.Track1 != null && RequestModel.Track2 != null) &&
            //         (RequestModel.Track1.Cvv != RequestModel.Track2.CvvOriCvv))
            //    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.CVVS_MISSMATCH_IN_TRACKS;

            //else if (RequestModel.Track1 != null && !string.IsNullOrEmpty(RequestModel.Track1.Cvv))
            //    cvv = RequestModel.Track1.Cvv;

            else if (RequestModel.Track2 != null && !string.IsNullOrEmpty(RequestModel.Track2.CvvOriCvv))
                cvv = RequestModel.Track2.CvvOriCvv;
            else
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_DATA_CVV;
                if (!unitTest)
                {
                    Program.LogClass.AddLog(new LogMessage
                    {
                        Level = LogLevel.Error,
                        Type = LogType.Task,
                        Message = string.Format("Missing CVV Data CardNo:{0}", CardNoHash)
                    });
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Missing CVV Data CardNo:{0}", CardNoHash));
                }
            }
            return cvv;
        }

        //private void CheckCVI2()
        //{
        //    if (_cvi2CheckStatus && (Authorization.MTI != MTI.AcquirerReversalRequest && Authorization.MTI != MTI.AcquirerReversalRequest420))
        //    {
        //        Cvi2Request cvi2Request = new Cvi2Request(RequestModel.Field123);
        //        if (cvi2Request.ResponseCode == false)
        //        {
        //            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_CVV2_DATA_IN_FIELD123;
        //            GlobalMissingFieldList.Add(123);
        //            return;
        //        }

        //        if (cvi2Request.CviData == null)
        //        {
        //            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_CVV2_DATA_IN_FIELD123;
        //            GlobalMissingFieldList.Add(123);

        //        }
        //        else
        //        {
        //            var serviceEntityRespnseForCvi2 = new HsmOperations().VerifyCvi2(CardData, cvi2Request.CviData.ToString());
        //            if (serviceEntityRespnseForCvi2.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
        //            {
        //                Authorization.INTERNAL_RESPONSE_CODE = serviceEntityRespnseForCvi2.ResponseCode;
        //                if (serviceEntityRespnseForCvi2.MissingField.HasValue)
        //                {
        //                    GlobalMissingFieldList.Add(serviceEntityRespnseForCvi2.MissingField.Value);
        //                }
        //                if (!unitTest)
        //                {
        //                    Program.LogClass.AddLog(new LogMessage
        //                    {
        //                        Level = LogLevel.Error,
        //                        Type = LogType.Task,
        //                        Message = string.Format("Invalid CVI2 Data CardNo:{0} Internal Error: {1}", CardNoHash, serviceEntityRespnseForCvi2.ResponseCode)
        //                    });
        //                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid CVI2 Data CardNo:{0} Internal Error: {1}", CardNoHash, serviceEntityRespnseForCvi2.ResponseCode));
        //                }
        //            }
        //        }
        //    }
        //}

        private void CheckiCVV()
        {
            if (Authorization.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.SUCCESSFUL)
                return;

            if (Authorization.MTI != MTI.AcquirerReversalRequest && Authorization.MTI != MTI.AcquirerReversalRequest420)
            {
                string cvv = GetiCVV();
                if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                {
                    var serviceEntityRespnseForiCVV = new HsmOperations().VerifyiCvv(CardData, cvv);
                    if (serviceEntityRespnseForiCVV.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                    {
                        Authorization.INTERNAL_RESPONSE_CODE = serviceEntityRespnseForiCVV.ResponseCode;
                        if (serviceEntityRespnseForiCVV.MissingField.HasValue)
                        {
                            GlobalMissingFieldList.Add(serviceEntityRespnseForiCVV.MissingField.Value);
                        }
                        if (!unitTest)
                        {
                            Program.LogClass.AddLog(new LogMessage
                            {
                                Level = LogLevel.Error,
                                Type = LogType.Task,
                                Message = string.Format("Invalid iCVV Data CardNo:{0} Internal Error: {1}", CardNoHash, serviceEntityRespnseForiCVV.ResponseCode)
                            });
                            Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid iCVV Data CardNo:{0}", CardNoHash));
                        }
                    }
                }
            }
        }
        private string GetiCVV()
        {
            string icvv = string.Empty;

            if (RequestModel.Track2 != null && !string.IsNullOrEmpty(RequestModel.Track2.CvvOriCvv))
            {
                icvv = RequestModel.Track2.CvvOriCvv;
            }
            else
            {
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISSING_DATA_CVV;
                if (!unitTest)
                {
                    Program.LogClass.AddLog(new LogMessage
                    {
                        Level = LogLevel.Error,
                        Type = LogType.Task,
                        Message = string.Format("Missing iCVV Data CardNo:{0}", CardNoHash)
                    });
                    Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Missing iCVV Data CardNo:{0}", CardNoHash));
                }
            }
            return icvv;
        }

        private void CheckArqcGenerateArpc()
        {
            if (Authorization.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.SUCCESSFUL)
                return;

            if (Authorization.MTI != MTI.AcquirerReversalRequest && Authorization.MTI != MTI.AcquirerReversalRequest420)
            {
                var serviceEntityResponseForArqc = new HsmOperations().VerifyArqcAndGenerateArpc(RequestModel.IccData, CardData);

                if (serviceEntityResponseForArqc.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    _addArpc = true;
                    Arpc = serviceEntityResponseForArqc.EntityData.Arpc;
                }
                else
                {
                    if (serviceEntityResponseForArqc.MissingField.HasValue)
                    {
                        GlobalMissingFieldList.Add(serviceEntityResponseForArqc.MissingField.Value);
                    }
                    Authorization.INTERNAL_RESPONSE_CODE = serviceEntityResponseForArqc.ResponseCode;  // ResponseCodesInternal.ARQC_TC_AAC_VERIFICATION_FAILED;
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Task,
                            Message = string.Format("Invalid Arqc Data CardNo:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Invalid Arqc Data CardNo:{0}", CardNoHash));
                    }
                }
            }
        }

        //private void CheckdCVV()
        //{
        //    if (_dCVVCheckStatus)
        //    {
        //        string dCVV = string.Empty;
        //        string ivCvc3 = string.Empty;
        //        string cvc3 = string.Empty;
        //        string trackData = string.Concat(RequestModel.Track1.ToString(), RequestModel.Track2.ToString());
        //        var servicePrimitiveRespnseFordCVV = new HsmOperations().VerifydCVV(RequestModel.IccData, CardData, dCVV, ivCvc3, trackData, cvc3);
        //        if (servicePrimitiveRespnseFordCVV.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
        //        {
        //            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.CARD_VALIDATION_FAILURE_DCVV_CVV3;
        //            if (!unitTest)
        //            {
        //                Program.LogClass.AddLog(new LogMessage
        //                {
        //                    Level = LogLevel.Error,
        //                    Type = LogType.Task,
        //                    Message = string.Format("Invalid dCVV Data CardNo:{0}", CardNoHash)
        //                });
        //                Program.TraceClass.AddTraceIf(Program.TraceEnabled,
        //                    string.Format("Invalid dCVV Data CardNo:{0}", CardNoHash));
        //            }
        //        }
        //    }
        //}

        private void CheckCardRestrictions()
        {
            if (Authorization.OPERATION_CODE != (int)OperationsCode.PP_PURCHASE)
                return;

            if (CardData.Card.TRANSACTION_LIMIT.HasValue && CardData.Card.TRANSACTION_LIMIT != 0)
            {
                if (RequestModel.TransactionAmount > CardData.Card.TRANSACTION_LIMIT)
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXCEEDS_PER_TRANSACTION_AMOUNT_MAX_LIMIT;
                    return;
                }
            }
            else if (!CardData.Card.TRANSACTION_LIMIT.HasValue)
            {
                if (CardData.Cardproduct.TRANSACTION_LIMIT != 0 && RequestModel.TransactionAmount > CardData.Cardproduct.TRANSACTION_LIMIT)
                {
                    Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXCEEDS_PER_TRANSACTION_AMOUNT_MAX_LIMIT;
                    return;
                }
            }

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<CardRestrictionsModel> serviceEntityResponse = unitOfWork.TransactionRepository.GetCardholderDailyTransactionCountAndTotalTransactionAmout(CardNoHash);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    CardRestrictionsModel cardRestrictionsModel = serviceEntityResponse.EntityData;

                    if (CardData.Card.DAILY_LIMIT.HasValue && CardData.Card.DAILY_LIMIT != 0)
                    {
                        if ((cardRestrictionsModel.CARD_DAILY_TOTAL_TRANSACTION_AMOUNT + RequestModel.TransactionAmount) > CardData.Card.DAILY_LIMIT)
                            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXCEEDS_DAILY_TRANSACTION_TOTAL_AMOUNT_LIMIT;
                    }
                    else if (!CardData.Card.TRANSACTION_LIMIT.HasValue)
                    {
                        if (CardData.Cardproduct.DAILY_LIMIT != 0 &&
                            (cardRestrictionsModel.CARD_DAILY_TOTAL_TRANSACTION_AMOUNT + RequestModel.TransactionAmount) >
                             CardData.Cardproduct.DAILY_LIMIT)
                            Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.EXCEEDS_DAILY_TRANSACTION_TOTAL_AMOUNT_LIMIT;
                    }
                }
                else
                {
                    if (!unitTest)
                    {
                        Program.LogClass.AddLog(new LogMessage
                        {
                            Level = LogLevel.Error,
                            Type = LogType.Global,
                            Message = string.Format("Cardno not found:{0}", CardNoHash)
                        });
                        Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Cardno not found:{0}", CardNoHash));
                    }
                }
            }
        }

        private void CheckCardMifareSerialNo(string mifareSerialNo)
        {
            if (string.IsNullOrEmpty(mifareSerialNo))
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISMATCH_DESFIRE_UNIQUE_ID;

            if (CardData.Card.MIFARESERIALNO != mifareSerialNo)
                Authorization.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.MISMATCH_DESFIRE_UNIQUE_ID;
        }

        private void FillAuthorazationFromCardData()
        {
            if (CardData != null)
            {
                Authorization.CARDNO_HASH = CardData.Card.CARDNO_HASH;
                Authorization.CARD_ID = CardData.Card.CARD_ID;
                Authorization.EXPIRATION_DATE = CardData.Card.EXPIRYDATE.ToString("MM/yy");
                Authorization.CUSTOMER_ID = CardData.Card.CUSTOMER_ID;
                Authorization.ORGANIZATION_ID = CardData.Card.ORGANIZATION_ID;
                Authorization.CARDPRODUCT_ID = CardData.Card.CARDPRODUCT_ID;
                Authorization.TRANSACTION_LIMIT = CardData.Card.TRANSACTION_LIMIT;
                Authorization.DAILY_LIMIT = CardData.Card.DAILY_LIMIT;
                Authorization.TRANSACTION_AMOUNT = RequestModel.TransactionAmount;

                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Expiry Date of Card:{0}", Authorization.EXPIRATION_DATE));
            }

            if (RequestModel.BatchDetail != null)
            {
                Authorization.SEQNO = RequestModel.BatchDetail.SeqNo;
                Authorization.BATCHNO = RequestModel.BatchDetail.BatchNo;
            }
            Authorization.ISSUER_BANK_ID = Convert.ToByte(ConfigurationManager.AppSettings["MonetIssuerBankId"]);
            Authorization.ACQUIRER_BANK_ID = Convert.ToByte(ConfigurationManager.AppSettings["MonetAcquirerBankId"]);
        }

        private void CallProcessor()
        {
            using (IGenerateProcessor processorDecider = FactoryPattern.ProcessorGenerator.GetProcessor(Authorization.OPERATION_CODE))
            {
                if (processorDecider == null)
                    return;

                ProcessorModel = processorDecider.Processor(RequestModel, Authorization, CardData);
                _commonReflection.TryToMainFillObject(ProcessorModel.ResponseObject, out ResponseModel);
                if (ProcessorModel.ValidationErrorModel != null && ProcessorModel.ValidationErrorModel.ErrorList.Count > 0)
                {
                    AuthorizationMonetResponse.ERROR_MESSAGE = ProcessorModel.ValidationErrorModel.JsonErrorMessage;
                    foreach (ErrorModel errorModel in ProcessorModel.ValidationErrorModel.ErrorList)
                    {
                        if (GlobalMissingFieldList.All(r => r != errorModel.PropertyId.GetValueOrDefault()))
                        {
                            GlobalMissingFieldList.Add(errorModel.PropertyId.GetValueOrDefault());
                        }
                    }
                }
            }
        }

        private void FillAuthorization()
        {
            Authorization = _authorizationReflection.TryToFillAuthorizationFromRequestObject(Authorization, RequestModel);

            if (!_authorizationReflection.ValidationErrorModel.IsValid)
            {
                AuthorizationMonetResponse.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                AuthorizationMonetResponse.ERROR_MESSAGE = _authorizationReflection.ValidationErrorModel.JsonErrorMessage;
            }

            if (RequestModel.MerchantLocation != null)
            {
                Authorization.MERCHANT_ADDRESS = RequestModel.MerchantLocation.MERCHANT_ADDRESS;
                Authorization.MERCHANT_CITY = RequestModel.MerchantLocation.MERCHANT_CITY;
                Authorization.MERCHANT_COUNTRY = RequestModel.MerchantLocation.MERCHANT_COUNTRY;
                Authorization.MERCHANT_STATE = RequestModel.MerchantLocation.MERCHANT_STATE;
            }

            if (RequestModel.NationalPointOfService != null)
                Authorization.TXSOURCE_ID = RequestModel.NationalPointOfService.TerminalType;

            if (RequestModel.AdviceReversalCode != null)
                Authorization.ADVICE_REVERSAL_CODE = RequestModel.AdviceReversalCode.Code;

            if (RequestModel.PosEntryMode != null)
                Authorization.POS_ENTRY_MODE = RequestModel.PosEntryMode.ToString();

            if (CardData != null)
            {
                Authorization.CURRENT_BALANCE = CardData.Financialinfo.NETBALANCE;
                Authorization.BONUS_BALANCE = CardData.Financialinfo.NETBONUS;
            }

            Authorization.PIN_FLAG = _pinflag;
            Authorization.NETWORK_IDENTIFIER = "C";
        }

        private void SetAdditionalResponseData(List<int> errorList)
        {
            foreach (int missingField in errorList)
            {
                ResponseModel.AdditionalResponseData += string.Format("{0},", missingField);
            }
            ResponseModel.AdditionalResponseData = ResponseModel.AdditionalResponseData.Substring(0, ResponseModel.AdditionalResponseData.Length - 1);
        }

        private void SetResponseMessage()
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<RESPONSE_CODES> serviceEntityResponse = unitOfWork.ResponseCodeRepository.GetResponseCodeByInternalResponseCode(Authorization.INTERNAL_RESPONSE_CODE);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    Authorization.RESPONSE_CODE = serviceEntityResponse.EntityData.RESPONSE_CODE;
                    Authorization.INTERNAL_ERROR_MESSAGE = serviceEntityResponse.EntityData.INTERNAL_ERROR_MESSAGE;
                    AuthorizationMonetResponse.RESPONSE_CODE = serviceEntityResponse.EntityData.RESPONSE_CODE;
                    AuthorizationMonetResponse.INTERNAL_ERROR_MESSAGE = serviceEntityResponse.EntityData.INTERNAL_ERROR_MESSAGE;
                }
            }

            decimal netBalance = 0;
            if (ProcessorModel != null && ProcessorModel.Financialinfo != null)
                netBalance = ProcessorModel.Financialinfo.NETBALANCE;
            else
            {
                if (CardData != null)
                    netBalance = CardData.Financialinfo.NETBALANCE;
            }

            if (Authorization.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL && Authorization.OPERATION_CODE != 0 && CardData != null)
            {
                Authorization.AUTHCODE = CommonExtensions.GetRandomAuthCode();
                ResponseModel.AuthCode = Authorization.AUTHCODE;
                ResponseModel.PosRefno = Authorization.RET_REFNO;
                string amountSing = ConfigurationManager.AppSettings["AmountSignForAdditionalAmount"];
                if (CardData.Cardproduct.PREPAIDACTIVE != (int)CARDTYPEPREPAID.ACTIVE)
                    amountSing = "R";

                ResponseModel.AdditionalAmount = new AdditionalAmount
                {
                    AccountType = OperationCodeAccountType.DefaultAccount,
                    AmountType = AmountType.AccountAvailableBalance,
                    AmountSign = amountSing,
                    CurrencyCode = CardData.CURRENCY_CODE,
                    Amount = netBalance
                };
            }
            else
            {
                Authorization.AUTHCODE = RequestModel.AuthCode;
                string amountSing = ConfigurationManager.AppSettings["AmountSignForAdditionalAmount"];
                string currencyCode = ConfigurationManager.AppSettings["DefaultCurrencyCode"];
                if (CardData != null && CardData.Cardproduct.PREPAIDACTIVE != (int)CARDTYPEPREPAID.ACTIVE)
                {
                    currencyCode = CardData.CURRENCY_CODE;
                    amountSing = "R";
                }

                ResponseModel.AdditionalAmount = new AdditionalAmount
                {
                    AccountType = OperationCodeAccountType.DefaultAccount,
                    AmountType = AmountType.AccountAvailableBalance,
                    AmountSign = amountSing,
                    CurrencyCode = currencyCode,
                    Amount = netBalance
                };
            }
            ResponseModel.ResponseCode = Authorization.RESPONSE_CODE;
        }

        private void SetField63()
        {
            ResponseModel.AdditionalPrivateData = new AdditionalPrivateData(); // Her processore özel additional data olabilir o yüzden burada instance alınmayacak.
            int tagLength = 2;
            if (CardData.Cardproduct.BONUSACTIVE == (int)CARDTYPEBONUS.ACTIVE)
            {
                ResponseModel.AdditionalPrivateData.Ltvs.Add(new AdditionalPrivateData
                {
                    Tag = LtvTags.TOTAL_BONUS,
                    Length = 12,
                    Value = ((int)(CardData.Financialinfo.NETBONUS * 100)).ToString().PadLeft(10, '0')
                });
            }

            if (Authorization.INTERNAL_RESPONSE_CODE != ResponseCodesInternal.SUCCESSFUL)
            {
                ResponseModel.AdditionalPrivateData.Ltvs.Add(new AdditionalPrivateData
                {
                    Tag = LtvTags.RECEIPT_MESSAGE,
                    Length = Authorization.INTERNAL_ERROR_MESSAGE.Length + tagLength,
                    Value = Authorization.INTERNAL_ERROR_MESSAGE
                });
                ResponseModel.AdditionalPrivateData.Ltvs.Add(new AdditionalPrivateData
                {
                    Tag = LtvTags.DISPLAY_MESSAGE,
                    Length = Authorization.INTERNAL_ERROR_MESSAGE.Length + tagLength,
                    Value = Authorization.INTERNAL_ERROR_MESSAGE
                });
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}