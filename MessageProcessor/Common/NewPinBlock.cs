using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public class NewPinBlockRequest : IDisposable
    {
        public NewPinBlockRequest(string request)
        {
            if (string.IsNullOrEmpty(request))
            {
                ErrorMessage = "Field 123 can not be null or empty for PIN change";
                return;
            }

            if (request.Substring(0, 4) != _formatType + _subType || request.Length != 22)
            {
                ErrorMessage = "Invalid values in Field 123 for PIN change";
                return;
            }
            var pinBockdataLength = Convert.ToInt32(request.Substring(4, 2));
            NewPinBlock = request.Substring(6, pinBockdataLength);
        }

        private string _formatType = "TD";
        private string _subType = "NP";

        public string ErrorMessage { get; set; }

        public bool IsValid
        {
            get { return string.IsNullOrEmpty(ErrorMessage); }
        }

        public string NewPinBlock { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}