using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model
{
    public class ValidationErrorModel
    {
        public ValidationErrorModel()
        {
            ErrorList = new List<ErrorModel>();
        }

        public List<ErrorModel> ErrorList;
        public string ErrorMessage { get; set; }
        public string JsonErrorMessage { get; set; }

        public bool IsValid
        {
            get { return ErrorList.Count == 0; }
        }
    }
}