using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions
{
    public class CommonReflection
    {
        public CommonReflection()
        {
            ValidationErrorModel = new ValidationErrorModel();
        }
        public ValidationErrorModel ValidationErrorModel { get; set; }

        public bool TryToFillObject<T, Y>(T requestObject, out Y responseObject)
        {
            if (requestObject == null)
                throw new ArgumentNullException("requestObject");

            MethodBase method = MethodBase.GetCurrentMethod();
            responseObject = (Y)Activator.CreateInstance(typeof(Y));

            List<PropertyInfo> fieldInfos = (from member in requestObject.GetType().GetProperties() select member).ToList();

            foreach (PropertyInfo fieldInfo in fieldInfos)
            {
                PropertyFieldAttribute attribute = fieldInfo.GetCustomAttributes(true).FirstOrDefault(r => r is PropertyFieldAttribute) as PropertyFieldAttribute;
                IgnoreDataMemberAttribute ignore = fieldInfo.GetCustomAttributes(true).FirstOrDefault(r => r is IgnoreDataMemberAttribute) as IgnoreDataMemberAttribute;
                var value = fieldInfo.GetValue(requestObject);
                if (value != null)
                {
                    if (attribute != null && ignore == null)
                    {
                        var propertyResponse = responseObject.GetType().GetProperty(fieldInfo.Name);
                        if (propertyResponse != null)
                        {
                            try
                            {
                                if (fieldInfo.PropertyType == typeof(IccContainer))
                                    propertyResponse.SetValue(responseObject, new IccContainer());
                                else
                                    propertyResponse.SetValue(responseObject, value);
                            }
                            catch (System.Exception ex)
                            {
                                while (ex.InnerException != null)
                                    ex = ex.InnerException;

                                ValidationErrorModel.ErrorMessage += string.Format(PrepareErrorMessage("TryToFillResponseObjectFromRequestObject"), ex.Message, attribute.Seq, propertyResponse.Name, value);
                                if (method.ReflectedType != null)
                                {
                                    ErrorModel errorModel = new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "TryToFillAuthorizationFromRequestObject"),
                                        SourceObjectName = requestObject.GetType().ToString(),
                                        DestinationObjectName = responseObject.GetType().ToString(),
                                        ErrorMessage = ex.Message,
                                        PropertyId = attribute.Seq,
                                        SourcePropertyName = fieldInfo.Name,
                                        DestinationPropertyName = propertyResponse.Name,
                                        PropertyValue = value.ToString()
                                    };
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
            return ValidationErrorModel.IsValid;
        }

        public bool TryToMainFillObject<T, Y>(T requestObject, out Y responseObject)
        {
            if (requestObject == null)
                throw new ArgumentNullException("requestObject");

            MethodBase method = MethodBase.GetCurrentMethod();
            responseObject = (Y)Activator.CreateInstance(typeof(Y));

            List<PropertyInfo> fieldInfos = (from member in requestObject.GetType().GetProperties() select member).ToList();

            foreach (PropertyInfo fieldInfo in fieldInfos)
            {
                PropertyFieldAttribute attribute = fieldInfo.GetCustomAttributes(true).FirstOrDefault() as PropertyFieldAttribute;
                var value = fieldInfo.GetValue(requestObject);
                if (value != null)
                {
                    if (attribute != null)
                    {
                        var propertyResponse = responseObject.GetType().GetProperty(fieldInfo.Name);
                        if (propertyResponse != null)
                        {
                            try
                            {
                                propertyResponse.SetValue(responseObject, value);
                            }
                            catch (System.Exception ex)
                            {
                                while (ex.InnerException != null)
                                    ex = ex.InnerException;

                                ValidationErrorModel.ErrorMessage += string.Format(PrepareErrorMessage("TryToFillResponseObjectFromRequestObject"), ex.Message, attribute.Seq, propertyResponse.Name, value);
                                if (method.ReflectedType != null)
                                {
                                    ErrorModel errorModel = new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "TryToFillAuthorizationFromRequestObject"),
                                        SourceObjectName = requestObject.GetType().ToString(),
                                        DestinationObjectName = responseObject.GetType().ToString(),
                                        ErrorMessage = ex.Message,
                                        PropertyId = attribute.Seq,
                                        SourcePropertyName = fieldInfo.Name,
                                        DestinationPropertyName = propertyResponse.Name,
                                        PropertyValue = value.ToString()
                                    };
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
            return ValidationErrorModel.IsValid;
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
    }
}