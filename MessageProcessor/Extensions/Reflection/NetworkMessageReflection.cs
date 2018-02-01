using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.NetworkModel;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection
{
    public class NetworkMessageReflection
    {
        public NetworkMessageReflection()
        {
            ValidationErrorModel = new ValidationErrorModel();
        }
        public ValidationErrorModel ValidationErrorModel { get; set; }

        public NETWORK_MESSAGES TryToFillNetworkMessageFromObject<T>(T requestModel, NETWORK_MESSAGES networkMessages)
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
                    var networkMessageProperty = networkMessages.GetType().GetProperty(attribute.DatabaseColumnName);
                    if (networkMessageProperty != null)
                    {
                        var defaultValue = GetDefaultValue(requestPropertyInfo.PropertyType);
                        var value = requestPropertyInfo.GetValue(requestModel);
                        if (value != null && !object.Equals(value, defaultValue))
                        {
                            try
                            {
                                networkMessageProperty.SetValue(networkMessages, value);
                            }
                            catch (System.Exception ex)
                            {
                                while (ex.InnerException != null)
                                    ex = ex.InnerException;

                                ValidationErrorModel.ErrorMessage += string.Format(PrepareErrorMessage("TryToFillNetworkMessageFromObject"), ex.Message, attribute.Seq, networkMessageProperty.Name, value);
                                if (method.ReflectedType != null)
                                {
                                    ErrorModel errorModel = new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "TryToFillNetworkMessageFromObject"),
                                        SourceObjectName = requestModel.GetType().ToString(),
                                        DestinationObjectName = networkMessages.GetType().ToString(),
                                        ErrorMessage = ex.Message,
                                        PropertyId = attribute.Seq,
                                        SourcePropertyName = requestPropertyInfo.Name,
                                        DestinationPropertyName = networkMessageProperty.Name,
                                        PropertyValue = value.ToString()
                                    };
                                    ValidationErrorModel.ErrorList.Add(errorModel);
                                }
                                ValidationErrorModel.JsonErrorMessage = JsonConvert.SerializeObject(ValidationErrorModel.ErrorList, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                                networkMessages.RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                                networkMessages.ERROR_MESSAGE = ValidationErrorModel.JsonErrorMessage;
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
            return networkMessages;
        }
         

        public NETWORK_MESSAGES FillNetworkMessageResponse(NETWORK_MESSAGES networkMessages, IsoMsgContainer isoMessageContainer, NetworkMessageResponse responseModel, out byte[] responseBytes)
        {
            MtiStruct mtiStruct = isoMessageContainer.Mti;
            mtiStruct.Function = mtiStruct.Function + 1;
            //networkMessages.RESPONSE_MTI = mtiStruct.ToString();
            responseBytes = MessageParser.ParseSendMessage(responseModel, ref isoMessageContainer);
            //networkMessages.RESPONSE_ISO_MESSAGE = isoMessageContainer.ResponseHexMessage;
            return networkMessages;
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