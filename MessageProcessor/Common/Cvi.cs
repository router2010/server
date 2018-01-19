using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public class Cvi2Request : IDisposable
    {
        public Cvi2Request(string request)
        {
            if (string.IsNullOrEmpty(request) || request.Substring(0, 4) != _formatType + _subType || request.Length != 12)
            {
                ResponseCode = false;
                return;
            }

            CviPresence = (CVI2Presence)int.Parse(request.Substring(4, 2));
            CviPresentIndicator = request.Substring(6, 1);
            Cvi2ResponseType = request.Substring(7, 1);
            CviData = request.Substring(9, 3);
            Cvi2Result = request.Substring(11, 1);

            ResponseCode = true;
        }

        private string _formatType = "TD";
        private string _subType = "CV";

        public bool ResponseCode { get; set; }

        /// <summary>
        /// Position 1-2
        /// </summary>
        public string FormatType
        {
            get { return _formatType; }
        }

        /// <summary>
        /// Position 3-4
        /// </summary>
        public string SubType
        {
            get { return _subType; }
        }

        /// <summary>
        /// Position 5-6
        /// </summary>
        public CVI2Presence CviPresence { get; set; }

        /// <summary>
        /// Position 7
        /// </summary>
        public string CviPresentIndicator { get; set; }

        /// <summary>
        /// Position 8
        /// </summary>
        public string Cvi2ResponseType { get; set;}

        /// <summary>
        /// Position 9-12
        /// </summary>
        public object CviData { get; set; }

        /// <summary>
        /// Position 13
        /// </summary>
        public string Cvi2Result { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public class Cvi2Response : IDisposable
    {
        public Cvi2Response()
        {

        }

        private string _formatType = "TD";
        private string _subType = "CV";

        public bool ResponseCode { get; set; }

        /// <summary>
        /// Position 1-2
        /// </summary>
        public string FormatType
        {
            get { return _formatType; }
        }

        /// <summary>
        /// Position 3-4
        /// </summary>
        public string SubType
        {
            get { return _subType; }
        }

        /// <summary>
        /// Position 5-6
        /// </summary>
        public CVI2Presence CviPresence { get; set; }

        /// <summary>
        /// Position 7
        /// </summary>
        public CVI2ResponseType Cvi2ResponseType { get; set; }

        public override string ToString()
        {
            return string.Format("{0}{1}{2}{3}", _formatType, _subType, CviPresence, Cvi2ResponseType);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }


    public class CVIPresentIndicator : IDisposable
    {
        public const string CVI2NotProvidedByMerchant = "0";
        public const string CVI2Present = "1";
        public const string CVI2NotLegible = "2";
        public const string CVI2NotImprintedForCardholder = "9";
        public const string BlankValue = " ";

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public enum CVI2Presence : byte
    {
        Present = 0x01,
        ResponseTypePresent = 0x02,
        ResponseTypeAndCVI2Present = 0x05,
        ResponseTypeAndCVI2RightJustifiedPresent = 0x06,
        ResponseTypeAndCVI2RightLeftPresent = 0x07,
    }

    public class CVI2ResponseType : IDisposable
    {
        public const string ResponseCodeOnly = "0";
        public const string ResponseCodeAndResult = "1";
        public const string BlankValue = " ";

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// Position 13
    /// </summary>
    public class CVI2Result : IDisposable
    {
        public const string Match = "M";
        public const string NotMatch = "N";
        public const string NotProcessed = "P";
        public const string CardholderStatesExpectedCVV2IsNotOnCard = "S";
        public const string IssuerNotCertificatedOrProvidedEncryptionKey = "U";

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}