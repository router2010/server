using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions.Reflection
{
    public class IsoMsgContainerReflection
    {
        public IsoMsgContainerReflection()
        {
            ValidationErrorModel = new ValidationErrorModel();
        }

        public ValidationErrorModel ValidationErrorModel { get; set; }

        public bool TryToFillRequestObjectFromIsoContainer(IsoMsgContainer _isoMessageContainer, out RequestModel requestObject)
        {
            requestObject = (RequestModel)Activator.CreateInstance(typeof(RequestModel));

            MethodBase method = MethodBase.GetCurrentMethod();
            foreach (Iso8583Field iso8583Field in _isoMessageContainer.Fields.OrderBy(r => r.Number))
            {
                PropertyInfo propertyInfo = (from member in requestObject.GetType().GetProperties()
                                             from attribute in (PropertyFieldAttribute[])member.GetCustomAttributes(typeof(PropertyFieldAttribute), false)
                                             where attribute.Seq == iso8583Field.Number
                                             select member).FirstOrDefault();
                if (propertyInfo != null)
                {
                    PropertyFieldAttribute attribute = propertyInfo.GetCustomAttributes(true).FirstOrDefault() as PropertyFieldAttribute;
                    IgnoreDataMemberAttribute ignore = propertyInfo.GetCustomAttributes(true).FirstOrDefault(r => r is IgnoreDataMemberAttribute) as IgnoreDataMemberAttribute;
                    if (attribute != null && ignore == null)
                    {
                        var property = requestObject.GetType().GetProperty(propertyInfo.Name);
                        if (property == null)
                            throw new System.Exception(string.Format("Property reference not set to an instance of an object. Field Number  :{0}", iso8583Field.Number));
                        if (!property.CanWrite)
                            throw new System.Exception(string.Format("You can't write anything this property :{0}", property.Name));
                        try
                        {
                            object value = Converter.SetObjectValue(property.PropertyType, iso8583Field.Value, attribute);
                            property.SetValue(requestObject, value);
                        }
                        catch (System.Exception ex)
                        {
                            while (ex.InnerException != null)
                                ex = ex.InnerException;

                            ValidationErrorModel.ErrorMessage += string.Format(PrepareErrorMessage("TryToFillRequestObjectFromIsoContainer"), ex.Message, iso8583Field.Number, property.Name, iso8583Field.Value);
                            if (method.ReflectedType != null)
                            {
                                ErrorModel errorModel = new ErrorModel
                                {
                                    AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "TryToFillAuthorizationFromRequestObject"),
                                    SourceObjectName = iso8583Field.GetType().ToString(),
                                    DestinationObjectName = requestObject.GetType().ToString(),
                                    ErrorMessage = ex.Message,
                                    PropertyId = attribute.Seq,
                                    SourcePropertyName = iso8583Field.Number.ToString(),
                                    DestinationPropertyName = propertyInfo.Name,
                                    PropertyValue = iso8583Field.Value.ToString()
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