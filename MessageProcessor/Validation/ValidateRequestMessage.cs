using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation
{
    public class ValidateRequestMessage
    {
        public ValidateRequestMessage()
        {
            ValidationErrorModel = new ValidationErrorModel();
        }
        public ValidationErrorModel ValidationErrorModel { get; set; }

        public bool ValidateMessage<T>(RequestModel baseRequestModel, T requestModel)
        {
            List<PropertyInfo> propertyInfoList = (from properties in requestModel.GetType().GetProperties() select properties).ToList();

            foreach (PropertyInfo propertyInfo in propertyInfoList)
            {
                PropertyFieldAttribute attribute = propertyInfo.GetCustomAttributes(typeof(PropertyFieldAttribute), false).FirstOrDefault() as PropertyFieldAttribute;
                if (attribute != null)
                {
                    //var value = propertyInfo.GetValue(requestModel);
                    var baseRequestModelProperty = baseRequestModel.GetType().GetProperty(propertyInfo.Name);
                    var value = baseRequestModelProperty.GetValue(baseRequestModel);
                    List<ErrorModel> isoValidationErrors = ValidateField(baseRequestModel, requestModel, propertyInfo.Name, propertyInfo.PropertyType, attribute, value);
                    if (isoValidationErrors.Any())
                    {
                        ValidationErrorModel.ErrorList.AddRange(isoValidationErrors);
                        foreach (ErrorModel isoValidationError in ValidationErrorModel.ErrorList.ToList())
                        {
                            if (isoValidationError.ResponseCode == ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE)
                                baseRequestModelProperty.SetValue(baseRequestModel, null);

                            if (attribute.Condition == PropertyCondition.Optional)
                            {
                                baseRequestModelProperty.SetValue(baseRequestModel, null);
                                ValidationErrorModel.ErrorList.Remove(isoValidationError);
                            }
                        }
                    }
                }
            }
            ValidationErrorModel.ErrorList = ValidationErrorModel.ErrorList.OrderBy(r => r.PropertyId).ToList();
            if (ValidationErrorModel.ErrorList.Count > 0)
                ValidationErrorModel.JsonErrorMessage = JsonConvert.SerializeObject(ValidationErrorModel.ErrorList, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            return ValidationErrorModel.IsValid;
        }

        private static List<ErrorModel> ValidateField<T>(RequestModel requestModel, T destinationObject, string propertyName, Type propertyType, PropertyFieldAttribute propertyFieldAttribute, object fieldValue)
        {
            List<ErrorModel> isoValidationErrors = new List<ErrorModel>();
            MethodBase method = MethodBase.GetCurrentMethod();
            var defaultValue = GetDefaultValue(propertyType);
            switch (propertyFieldAttribute.Condition)
            {
                case PropertyCondition.Mandatory:
                    if (fieldValue == null)
                    {
                        string fieldError = GetErrorMessage(ResponseCodesInternal.NULL_DATA);
                        isoValidationErrors.Add(new ErrorModel
                        {
                            AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                            SourceObjectName = requestModel.GetType().ToString(),
                            DestinationObjectName = destinationObject.GetType().ToString(),
                            SourcePropertyName = propertyName,
                            DestinationPropertyName = propertyName,
                            ErrorMessage = fieldError,
                            PropertyId = propertyFieldAttribute.Seq,
                            ResponseCode = ResponseCodesInternal.NULL_DATA
                        });
                        return isoValidationErrors;
                    }
                    if (defaultValue != null)
                    {
                        if (defaultValue.ToString() == fieldValue.ToString())
                        {
                            string fieldError = GetErrorMessage(ResponseCodesInternal.NULL_DATA);
                            isoValidationErrors.Add(new ErrorModel
                            {
                                AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                SourceObjectName = requestModel.GetType().ToString(),
                                DestinationObjectName = destinationObject.GetType().ToString(),
                                SourcePropertyName = propertyName,
                                DestinationPropertyName = propertyName,
                                ErrorMessage = fieldError,
                                PropertyId = propertyFieldAttribute.Seq,
                                ResponseCode = ResponseCodesInternal.NULL_DATA
                            });
                            return isoValidationErrors;
                        }
                    }
                    if (propertyType == typeof(string))
                    {
                        if (fieldValue.ToString().Length < propertyFieldAttribute.MinLength)
                        {
                            string fieldError = GetErrorMessage(ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE);
                            isoValidationErrors.Add(new ErrorModel
                            {
                                AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                SourceObjectName = requestModel.GetType().ToString(),
                                DestinationObjectName = destinationObject.GetType().ToString(),
                                SourcePropertyName = propertyName,
                                DestinationPropertyName = propertyName,
                                ErrorMessage = fieldError,
                                PropertyId = propertyFieldAttribute.Seq,
                                ResponseCode = ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE,
                                PropertyValue = fieldValue.ToString()
                            });
                            //return isoValidationErrors;
                        }
                        if (fieldValue.ToString().Length > propertyFieldAttribute.MaxLength)
                        {
                            string fieldError = GetErrorMessage(ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE);
                            isoValidationErrors.Add(new ErrorModel
                            {
                                AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                SourceObjectName = requestModel.GetType().ToString(),
                                DestinationObjectName = destinationObject.GetType().ToString(),
                                SourcePropertyName = propertyName,
                                DestinationPropertyName = propertyName,
                                ErrorMessage = fieldError,
                                PropertyId = propertyFieldAttribute.Seq,
                                ResponseCode = ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE,
                                PropertyValue = fieldValue.ToString()
                            });
                            //return isoValidationErrors;
                        }
                        if (propertyFieldAttribute.FieldType == FieldFormat.Numeric)
                        {
                            if (!Regex.IsMatch(fieldValue.ToString(), @"^\d+$")) //regex olabilir
                            {
                                string fieldError = GetErrorMessage(ResponseCodesInternal.EXPECTED_DATA_TYPE_MISMATCH);
                                isoValidationErrors.Add(new ErrorModel
                                {
                                    AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                    SourceObjectName = requestModel.GetType().ToString(),
                                    DestinationObjectName = destinationObject.GetType().ToString(),
                                    SourcePropertyName = propertyName,
                                    DestinationPropertyName = propertyName,
                                    ErrorMessage = fieldError,
                                    PropertyId = propertyFieldAttribute.Seq,
                                    ResponseCode = ResponseCodesInternal.EXPECTED_DATA_TYPE_MISMATCH,
                                    PropertyValue = fieldValue.ToString()
                                });
                            }
                        }
                    }
                    break;
                case PropertyCondition.Conditional:
                    if (fieldValue != null)
                    {
                        if (propertyType == typeof(string))
                        {
                            if (fieldValue.ToString().Length < propertyFieldAttribute.MinLength)
                            {
                                string fieldError = GetErrorMessage(ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE);
                                isoValidationErrors.Add(new ErrorModel
                                {
                                    AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                    SourceObjectName = requestModel.GetType().ToString(),
                                    DestinationObjectName = destinationObject.GetType().ToString(),
                                    SourcePropertyName = propertyName,
                                    DestinationPropertyName = propertyName,
                                    ErrorMessage = fieldError,
                                    PropertyId = propertyFieldAttribute.Seq,
                                    ResponseCode = ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE,
                                    PropertyValue = fieldValue.ToString()
                                });
                                //return isoValidationErrors;
                            }
                            if (fieldValue.ToString().Length > propertyFieldAttribute.MaxLength)
                            {
                                string fieldError = GetErrorMessage(ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE);
                                isoValidationErrors.Add(new ErrorModel
                                {
                                    AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                    SourceObjectName = requestModel.GetType().ToString(),
                                    DestinationObjectName = destinationObject.GetType().ToString(),
                                    SourcePropertyName = propertyName,
                                    DestinationPropertyName = propertyName,
                                    ErrorMessage = fieldError,
                                    PropertyId = propertyFieldAttribute.Seq,
                                    ResponseCode = ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE,
                                    PropertyValue = fieldValue.ToString()
                                });
                                //return isoValidationErrors;
                            }
                            if (propertyFieldAttribute.FieldType == FieldFormat.Numeric)
                            {
                                if (!Regex.IsMatch(fieldValue.ToString(), @"^\d+$")) //regex olabilir
                                {
                                    string fieldError = GetErrorMessage(ResponseCodesInternal.EXPECTED_DATA_TYPE_MISMATCH);
                                    isoValidationErrors.Add(new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                        SourceObjectName = requestModel.GetType().ToString(),
                                        DestinationObjectName = destinationObject.GetType().ToString(),
                                        SourcePropertyName = propertyName,
                                        DestinationPropertyName = propertyName,
                                        ErrorMessage = fieldError,
                                        PropertyId = propertyFieldAttribute.Seq,
                                        ResponseCode = ResponseCodesInternal.EXPECTED_DATA_TYPE_MISMATCH,
                                        PropertyValue = fieldValue.ToString()
                                    });
                                }
                            }
                        }
                    }
                    break;
                case PropertyCondition.Optional:
                    if (fieldValue != null)
                    {
                        if (propertyType == typeof(string))
                        {
                            if (fieldValue.ToString().Length < propertyFieldAttribute.MinLength)
                            {
                                string fieldError = GetErrorMessage(ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE);
                                isoValidationErrors.Add(new ErrorModel
                                {
                                    AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                    SourceObjectName = requestModel.GetType().ToString(),
                                    DestinationObjectName = destinationObject.GetType().ToString(),
                                    SourcePropertyName = propertyName,
                                    DestinationPropertyName = propertyName,
                                    ErrorMessage = fieldError,
                                    PropertyId = propertyFieldAttribute.Seq,
                                    ResponseCode = ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE,
                                    PropertyValue = fieldValue.ToString()
                                });
                                //return isoValidationErrors;
                            }
                            if (fieldValue.ToString().Length > propertyFieldAttribute.MaxLength)
                            {
                                string fieldError = GetErrorMessage(ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE);
                                isoValidationErrors.Add(new ErrorModel
                                {
                                    AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                    SourceObjectName = requestModel.GetType().ToString(),
                                    DestinationObjectName = destinationObject.GetType().ToString(),
                                    SourcePropertyName = propertyName,
                                    DestinationPropertyName = propertyName,
                                    ErrorMessage = fieldError,
                                    PropertyId = propertyFieldAttribute.Seq,
                                    ResponseCode = ResponseCodesInternal.DATA_LENGTH_NOT_VALID_RANGE,
                                    PropertyValue = fieldValue.ToString()
                                });
                                //return isoValidationErrors;
                            }
                            if (propertyFieldAttribute.FieldType == FieldFormat.Numeric)
                            {
                                if (!Regex.IsMatch(fieldValue.ToString(), @"^\d+$")) //regex olabilir
                                {
                                    string fieldError = GetErrorMessage(ResponseCodesInternal.EXPECTED_DATA_TYPE_MISMATCH);
                                    isoValidationErrors.Add(new ErrorModel
                                    {
                                        AssemblyName = string.Format("{0}.{1}", method.ReflectedType.FullName, "ValidateField"),
                                        SourceObjectName = requestModel.GetType().ToString(),
                                        DestinationObjectName = destinationObject.GetType().ToString(),
                                        SourcePropertyName = propertyName,
                                        DestinationPropertyName = propertyName,
                                        ErrorMessage = fieldError,
                                        PropertyId = propertyFieldAttribute.Seq,
                                        ResponseCode = ResponseCodesInternal.EXPECTED_DATA_TYPE_MISMATCH,
                                        PropertyValue = fieldValue.ToString()
                                    });
                                }
                            }
                        }
                    }
                    break;
            }
            return isoValidationErrors;
        }

        private static object GetDefaultValue(Type t)
        {
            if (t.IsValueType)
                return Activator.CreateInstance(t);

            return null;
        }

        private static string GetErrorMessage(string internalResponseCode)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<RESPONSE_CODES> serviceEntityResponse = unitOfWork.ResponseCodeRepository.GetResponseCodeByInternalResponseCode(internalResponseCode);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    return serviceEntityResponse.EntityData.INTERNAL_ERROR_MESSAGE;
                }
            }
            throw new NullReferenceException("Error message not found in database");
        }
    }
}