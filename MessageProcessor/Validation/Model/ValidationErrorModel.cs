using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Exception.Model;

namespace Verisoft.CardixNET.TMS.Validation.Model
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