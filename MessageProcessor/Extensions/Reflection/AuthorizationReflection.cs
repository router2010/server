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
    public class AuthorizationReflection
    {
        public AuthorizationReflection()
        {
            ValidationErrorModel = new ValidationErrorModel();
        }
        public ValidationErrorModel ValidationErrorModel { get; set; }

        public AUTHORIZATION TryToFillAuthorizationFromRequestObject(AUTHORIZATION transaction, RequestModel requestModel)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");

            if (requestModel == null)
                throw new ArgumentNullException("requestModel");

            MethodBase method = MethodBase.GetCurrentMethod();
            List<PropertyInfo> propertyInfoList = (from member in requestModel.GetType().GetProperties() select member).ToList();

            foreach (PropertyInfo requestPropertyInfo in propertyInfoList)
            {
                PropertyFieldAttribute attribute = requestPropertyInfo.GetCustomAttributes(true).FirstOrDefault() as PropertyFieldAttribute;
                if (attribute != null && attribute.DatabaseColumnName != null)
                {
                    var authorizationProperty = transaction.GetType().GetProperty(attribute.DatabaseColumnName);
                    if (authorizationProperty != null)
                    {
                        var defaultValue = GetDefaultValue(requestPropertyInfo.PropertyType);
                        var value = requestPropertyInfo.GetValue(requestModel);
                        if (value != null && !object.Equals(value, defaultValue))
                        {
                            try
                            {
                                if (value.GetType() == typeof(PosEntryMode))
                                    authorizationProperty.SetValue(transaction, value.ToString());
                                else if (value.GetType() == typeof(AdviceReversalCode))
                                    authorizationProperty.SetValue(transaction, value.ToString());
                                else
                                    authorizationProperty.SetValue(transaction, value);
                            }
                            catch (System.Exception ex)
                            {
                                while (ex.InnerException != null)
                                    ex = ex.InnerException;

                                ValidationErrorModel.ErrorMessage += string.Format(PrepareErrorMessage("TryToFillAuthorizationFromRequestObject"), ex.Message, attribute.Seq, authorizationProperty.Name, value);
                                if (method.ReflectedType != null)
                                {
                                    ErrorModel errorModel = new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "TryToFillAuthorizationFromRequestObject"),
                                        SourceObjectName = requestModel.GetType().ToString(),
                                        DestinationObjectName = transaction.GetType().ToString(),
                                        ErrorMessage = ex.Message,
                                        PropertyId = attribute.Seq,
                                        SourcePropertyName = requestPropertyInfo.Name,
                                        DestinationPropertyName = authorizationProperty.Name,
                                        PropertyValue = value.ToString()
                                    };
                                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                                    ValidationErrorModel.ErrorList.Add(errorModel);
                                }
                                ValidationErrorModel.JsonErrorMessage = JsonConvert.SerializeObject(ValidationErrorModel.ErrorList, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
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
            return transaction;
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