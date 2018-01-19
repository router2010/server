using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection
{
    public class AuthorizationCardNetReflection
    {
        public AuthorizationCardNetReflection()
        {
            ValidationErrorModel = new ValidationErrorModel();
        }
        public ValidationErrorModel ValidationErrorModel { get; set; }

        public AUTHORIZATION_MONET TryToFillAuthorizationMonetFromObject<T>(T requestModel, AUTHORIZATION_MONET authorizationMonet)
        {
            if (requestModel == null)
                throw new NullReferenceException("requestModel");

            MethodBase method = MethodBase.GetCurrentMethod();
            List<PropertyInfo> propertyInfoList = (from member in requestModel.GetType().GetProperties() select member).ToList();

            foreach (PropertyInfo requestPropertyInfo in propertyInfoList)
            {
                PropertyFieldAttribute attribute = requestPropertyInfo.GetCustomAttributes(true).FirstOrDefault() as PropertyFieldAttribute;
                if (attribute != null && attribute.DatabaseColumnName != null)
                {
                    var authorizationProperty = authorizationMonet.GetType().GetProperty(attribute.DatabaseColumnName);
                    if (authorizationProperty != null)
                    {
                        var defaultValue = GetDefaultValue(requestPropertyInfo.PropertyType);
                        var value = requestPropertyInfo.GetValue(requestModel);
                        if (value != null && !object.Equals(value, defaultValue))
                        {
                            try
                            {
                                if (value.GetType() == typeof(PosEntryMode))
                                    authorizationProperty.SetValue(authorizationMonet, value.ToString());
                                else if (value.GetType() == typeof(AdviceReversalCode))
                                    authorizationProperty.SetValue(authorizationMonet, value.ToString());
                                else
                                    authorizationProperty.SetValue(authorizationMonet, value);
                            }
                            catch (System.Exception ex)
                            {
                                while (ex.InnerException != null)
                                    ex = ex.InnerException;

                                ValidationErrorModel.ErrorMessage += string.Format(PrepareErrorMessage("TryToFillAuthorizationMonetFromObject"), ex.Message, attribute.Seq, authorizationProperty.Name, value);
                                if (method.ReflectedType != null)
                                {
                                    ErrorModel errorModel = new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "TryToFillAuthorizationFromRequestObject"),
                                        SourceObjectName = requestModel.GetType().ToString(),
                                        DestinationObjectName = authorizationMonet.GetType().ToString(),
                                        ErrorMessage = ex.Message,
                                        PropertyId = attribute.Seq,
                                        SourcePropertyName = requestPropertyInfo.Name,
                                        DestinationPropertyName = authorizationProperty.Name,
                                        PropertyValue = value.ToString()
                                    };
                                    ValidationErrorModel.ErrorList.Add(errorModel);
                                }
                                ValidationErrorModel.JsonErrorMessage = JsonConvert.SerializeObject(ValidationErrorModel.ErrorList, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                                authorizationMonet.RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                                authorizationMonet.ERROR_MESSAGE = ValidationErrorModel.JsonErrorMessage;
                                Program.LogClass.AddLog(new LogMessage
                                {
                                    Level = LogLevel.Exception,
                                    Type = LogType.Task,
                                    Message = string.Format("Processor Exception:{0}", ex)
                                });
                                Program.TraceClass.AddTraceIf(Program.TraceEnabled, string.Format("Processor Exception:{0}", ex));
                            }
                        }
                    }
                }
            }
            return authorizationMonet;
        }

        public AUTHORIZATION_MONET FillAuthorizationMonetRequest(AUTHORIZATION_MONET authorizationMonetRequest, AUTHORIZATION authorization, IsoMsgContainer isoMessageContainer, RequestModel requestModel)
        {
            #region AUTHORIZATION MONET REQUEST
            authorizationMonetRequest.MTI = isoMessageContainer.Mti.ToString();
            authorizationMonetRequest.TERMINAL_IP = isoMessageContainer.TerminalIp;

            if (authorization != null)
            {
                authorizationMonetRequest.RET_REFNO = authorization.RET_REFNO;
                authorizationMonetRequest.AUTHCODE = authorization.AUTHCODE;
                authorizationMonetRequest.TRANSACTION_HOST_DATE = authorization.TRANSACTION_HOST_DATE;
                authorizationMonetRequest.TRANSACTION_UTC_DATE = authorization.TRANSACTION_UTC_DATE;
                authorizationMonetRequest.CARD_ID = authorization.CARD_ID;
                authorizationMonetRequest.CARDNO_HASH = authorization.CARDNO_HASH;
                authorizationMonetRequest.INTERNAL_RESPONSE_CODE = authorization.INTERNAL_RESPONSE_CODE;
            }
            #endregion

            #region Track2
            if (requestModel.Track2 != null)
                authorizationMonetRequest.SERVICE_CODE = requestModel.Track2.ServiceCode.ToString();
            #endregion

            #region PosEntryMode
            if (requestModel.PosEntryMode != null)
            {
                authorizationMonetRequest.PAN_ENTRY_MODE = requestModel.PosEntryMode.PosEntryModeFirst;
                authorizationMonetRequest.PIN_CAPABILITY = ((int)requestModel.PosEntryMode.PinEntryModeSecond).ToString();
            }
            #endregion

            #region NationalPointOfService
            if (requestModel.NationalPointOfService != null)
            {
                authorizationMonetRequest.TERMINAL_OPERATION = ((int)requestModel.NationalPointOfService.TerminalOperation).ToString();
                authorizationMonetRequest.ON_PREMISE = ((int)requestModel.NationalPointOfService.OnOffPremise).ToString();
                authorizationMonetRequest.CARDHOLDER_PRESENCE = ((int)requestModel.NationalPointOfService.CardholderPresence).ToString();
                authorizationMonetRequest.CARD_PRESENCE = ((int)requestModel.NationalPointOfService.CardPresence).ToString();
                authorizationMonetRequest.SECURITY_CONDITION = ((int)requestModel.NationalPointOfService.SecurityCondition).ToString();
                authorizationMonetRequest.TERMINAL_TYPE = requestModel.NationalPointOfService.TerminalType;
                authorizationMonetRequest.TERMINAL_INPUT_CAPABILITY = requestModel.NationalPointOfService.TerminalInputCapability;
            }
            #endregion

            #region IccData
            if (requestModel.IccData != null)
            {
                authorizationMonetRequest.ICC_ARQC = requestModel.IccData.ApplicationCryptogram;
                authorizationMonetRequest.ICC_ARPC = requestModel.IccData.IssuerAuthenticationData;
                authorizationMonetRequest.ICC_ATC = requestModel.IccData.ApplicationTransactionCounter;
                authorizationMonetRequest.ICC_TVR = requestModel.IccData.TvrOrg;
                authorizationMonetRequest.ICC_CVR = requestModel.IccData.CvmOrg;
                if (requestModel.IccData.TerminalVerificationResult != null)
                {
                    authorizationMonetRequest.ICC_SDAFAIL = requestModel.IccData.TerminalVerificationResult.SdaFailed;
                    authorizationMonetRequest.ICC_DDAFAIL = requestModel.IccData.TerminalVerificationResult.DdaFailed;
                    authorizationMonetRequest.ICC_CDAFAIL = requestModel.IccData.TerminalVerificationResult.CdaFailed;
                    authorizationMonetRequest.ICC_EXPIREDAPP = requestModel.IccData.TerminalVerificationResult.ExpiredApplication;
                    authorizationMonetRequest.ICC_VERFAIL = requestModel.IccData.TerminalVerificationResult.IccAndTerminalHaveDifferentApplicationVersions;
                    authorizationMonetRequest.ICC_PTLEXCEED = requestModel.IccData.TerminalVerificationResult.PinTryLimitExceeded;
                    authorizationMonetRequest.ICC_PINBYPASS = requestModel.IccData.TerminalVerificationResult.PinEntryRequiredPiNpadPresentButPinWasNotEntered;
                    authorizationMonetRequest.ICC_OFFLINEPINPERFORMED = !requestModel.IccData.TerminalVerificationResult.OfflineDataAuthenticationWasNotPerformed;
                    authorizationMonetRequest.ICC_OFFLINEPINFAIL = requestModel.IccData.TerminalVerificationResult.CardholderVerificationWasNotSuccessful;
                    authorizationMonetRequest.ICC_MFORCEDONLINE = requestModel.IccData.TerminalVerificationResult.MerchantForcedTransactionOnline;
                }

                if (requestModel.IccData.CvmResult != null)
                    authorizationMonetRequest.ICC_CVRFAILED = requestModel.IccData.CvmResult.CvmSuccessful;

                authorizationMonetRequest.ICC_DATA = requestModel.IccData.IccData;
            }
            #endregion

            authorizationMonetRequest.ISO_MESSAGE = isoMessageContainer.RequestHexMessage;

            return authorizationMonetRequest;
        }

        public AUTHORIZATION_MONET FillAuthorizationMonetResponse(AUTHORIZATION_MONET authorizationMonetResponse, AUTHORIZATION authorization, IsoMsgContainer isoMessageContainer, /* RequestModel requestModel, */ ResponseModel responseModel, out byte[] responseBytes)
        {
            MtiStruct mtiStruct = isoMessageContainer.Mti;
            mtiStruct.Function = mtiStruct.Function + 1;

            authorizationMonetResponse.MTI = mtiStruct.ToString();
            authorizationMonetResponse.TERMINAL_IP = isoMessageContainer.TerminalIp;

            #region Authorizatio
            if (authorization != null)
            {
                authorizationMonetResponse.RET_REFNO = authorization.RET_REFNO;
                authorizationMonetResponse.AUTHCODE = authorization.AUTHCODE;
                authorizationMonetResponse.TRANSACTION_HOST_DATE = authorization.TRANSACTION_HOST_DATE;
                authorizationMonetResponse.TRANSACTION_UTC_DATE = authorization.TRANSACTION_UTC_DATE;
                authorizationMonetResponse.TRANSACTION_DATE = authorization.TRANSACTION_DATE;
                authorizationMonetResponse.CARD_ID = authorization.CARD_ID;
                authorizationMonetResponse.CARDNO_HASH = authorization.CARDNO_HASH;
                authorizationMonetResponse.INTERNAL_RESPONSE_CODE = authorization.INTERNAL_RESPONSE_CODE;
            }
            #endregion
            
            #region NationalPointOfService
            if (responseModel.NationalPointOfService != null)
            {
                authorizationMonetResponse.TERMINAL_OPERATION = ((int)responseModel.NationalPointOfService.TerminalOperation).ToString();
                authorizationMonetResponse.ON_PREMISE = ((int)responseModel.NationalPointOfService.OnOffPremise).ToString();
                authorizationMonetResponse.CARDHOLDER_PRESENCE = ((int)responseModel.NationalPointOfService.CardholderPresence).ToString();
                authorizationMonetResponse.CARD_PRESENCE = ((int)responseModel.NationalPointOfService.CardPresence).ToString();
                authorizationMonetResponse.SECURITY_CONDITION = ((int)responseModel.NationalPointOfService.SecurityCondition).ToString();
                authorizationMonetResponse.TERMINAL_TYPE = responseModel.NationalPointOfService.TerminalType;
                authorizationMonetResponse.TERMINAL_INPUT_CAPABILITY = responseModel.NationalPointOfService.TerminalInputCapability;
            }
            #endregion

            #region PosEntryMode
            if (responseModel.PosEntryMode != null)
            {
                authorizationMonetResponse.PAN_ENTRY_MODE = responseModel.PosEntryMode.PosEntryModeFirst;
                authorizationMonetResponse.PIN_CAPABILITY = ((int)responseModel.PosEntryMode.PinEntryModeSecond).ToString();
            }
            #endregion

            #region IccData
            if (responseModel.IccData != null)
            {
                authorizationMonetResponse.ICC_ARQC = responseModel.IccData.ApplicationCryptogram;
                authorizationMonetResponse.ICC_ARPC = responseModel.IccData.IssuerAuthenticationData;
                authorizationMonetResponse.ICC_ATC = responseModel.IccData.ApplicationTransactionCounter;
                authorizationMonetResponse.ICC_TVR = responseModel.IccData.TvrOrg;
                authorizationMonetResponse.ICC_CVR = responseModel.IccData.CvmOrg;
                authorizationMonetResponse.ICC_DATA = responseModel.IccData.IccData;
                if (responseModel.IccData.TerminalVerificationResult != null)
                {
                    authorizationMonetResponse.ICC_SDAFAIL = responseModel.IccData.TerminalVerificationResult.SdaFailed;
                    authorizationMonetResponse.ICC_DDAFAIL = responseModel.IccData.TerminalVerificationResult.DdaFailed;
                    authorizationMonetResponse.ICC_CDAFAIL = responseModel.IccData.TerminalVerificationResult.CdaFailed;
                    authorizationMonetResponse.ICC_EXPIREDAPP = responseModel.IccData.TerminalVerificationResult.ExpiredApplication;
                    authorizationMonetResponse.ICC_VERFAIL = responseModel.IccData.TerminalVerificationResult.IccAndTerminalHaveDifferentApplicationVersions;
                    authorizationMonetResponse.ICC_PTLEXCEED = responseModel.IccData.TerminalVerificationResult.PinTryLimitExceeded;
                    authorizationMonetResponse.ICC_PINBYPASS = responseModel.IccData.TerminalVerificationResult.PinEntryRequiredPiNpadPresentButPinWasNotEntered;
                    authorizationMonetResponse.ICC_OFFLINEPINPERFORMED = !responseModel.IccData.TerminalVerificationResult.OfflineDataAuthenticationWasNotPerformed;
                    authorizationMonetResponse.ICC_OFFLINEPINFAIL = responseModel.IccData.TerminalVerificationResult.CardholderVerificationWasNotSuccessful;
                    authorizationMonetResponse.ICC_MFORCEDONLINE = responseModel.IccData.TerminalVerificationResult.MerchantForcedTransactionOnline;
                }
                if (responseModel.IccData.CvmResult != null)
                    authorizationMonetResponse.ICC_CVRFAILED = responseModel.IccData.CvmResult.CvmSuccessful;
            }
            #endregion

            responseBytes = MessageParser.ParseSendMessage(responseModel, ref isoMessageContainer);

            authorizationMonetResponse.ISO_MESSAGE = isoMessageContainer.ResponseHexMessage;

            return authorizationMonetResponse;
        }

        private string PrepareErrorMessage(string methodName)
        {
            MethodBase method = MethodBase.GetCurrentMethod();
            if (method.ReflectedType != null)
            {
                string className = method.ReflectedType.FullName;
                string objectFullname = string.Format("{0}.{1}", className, methodName);
                string message = "Assembly Name : \"{0}\", ";
                message = string.Format(message, objectFullname);
                message += "Error Message :\"{0}\", Property Id : \"{1}\", Property Name :\"{2}\", Property Value :\"{3}\"";
                return message;
            }
            return string.Empty;
        }

        private object GetDefaultValue(Type t)
        {
            if (t.IsValueType)
                return Activator.CreateInstance(t);

            return null;
        }
    }
}