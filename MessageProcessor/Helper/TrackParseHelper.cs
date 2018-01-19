using System;
using System.Text.RegularExpressions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper
{
    public class Track1 : IDisposable
    {
        private readonly string _Pan = string.Empty;
        private readonly string _NameOnCard = string.Empty;
        private readonly DateTime _ExpirationDate;
        private readonly ServiceCode _ServiceCode = new ServiceCode();
        private readonly string _Pvki;
        private readonly string _Pvv;
        //private readonly string _Cvv;
        private readonly string _ResponseMessage = string.Empty;
        private readonly string _RawTrack1;

        public string Pan
        {
            get { return _Pan; }
        }

        public string NameOnCard
        {
            get { return _NameOnCard; }
        }

        public DateTime ExpirationDate
        {
            get { return _ExpirationDate; }
        }

        public ServiceCode ServiceCode
        {
            get { return _ServiceCode; }
        }

        public string PVKI
        {
            get { return _Pvki; }
        }

        public string PVV
        {
            get { return _Pvv; }
        }

        public string Cvv { get; set; }

        public string ResponseMessage
        {
            get { return _ResponseMessage; }
        }

        public string RawTrack1
        {
            get { return _RawTrack1; }
        }
        public string[] ArrayOfTrack1 { get; set; }

        public Track1(string track1Data)
        {
            _RawTrack1 = track1Data;
            const string regex = @"^%([A-Z])([0-9]{1,19})\^([^\^]{2,26})\^([0-9]{4}|\^)([0-9]{3}|\^)([^\?]+)\?$";
            try
            {
                Regex rex = new Regex(regex);
                if (!rex.IsMatch(_RawTrack1))
                {
                    _ResponseMessage = "Invalid Track1 Data";
                    return;
                }

                var caretPresent = _RawTrack1.Contains("^");
                if (caretPresent)
                {
                     ArrayOfTrack1 = _RawTrack1.Split('^');
                    if (ArrayOfTrack1.Length >= 2 && ArrayOfTrack1[2].Length >= 7)
                    {
                        _Pan = FormatCardNumber(ArrayOfTrack1[0]);
                        _NameOnCard = FormatName(ArrayOfTrack1[1]);
                        int year = int.Parse(string.Format("{0}{1}", DateTime.Now.Year.ToString().Substring(0, 2), ArrayOfTrack1[2].Substring(0, 2)));
                        int month = int.Parse(ArrayOfTrack1[2].Substring(2, 2));
                        int endOfMonthDay = month == 12 ? new DateTime(year + 1, 1, 1).AddDays(-1).Day : new DateTime(year, month + 1, 1).AddDays(-1).Day;
                        _ExpirationDate = new DateTime(year, month, endOfMonthDay);
                        _ServiceCode.ServiceCodePosition1 = (ServiceCode1)Enum.Parse(typeof(ServiceCode1), ArrayOfTrack1[2].Substring(4, 1));
                        _ServiceCode.ServiceCodePosition2 = (ServiceCode2)Enum.Parse(typeof(ServiceCode2), ArrayOfTrack1[2].Substring(5, 1));
                        _ServiceCode.ServiceCodePosition3 = (ServiceCode3)Enum.Parse(typeof(ServiceCode3), ArrayOfTrack1[2].Substring(6, 1));
                        _Pvki = ArrayOfTrack1[2].Substring(7, 1);
                        _Pvv = ArrayOfTrack1[2].Substring(8, 4);
                        //_Cvv = cardData[2].Substring(14, 3);
                    }
                    else
                    {
                        _ResponseMessage = "Missing Track1 Data";
                    }
                }
                else
                {
                    _ResponseMessage = "Invalid Track1 Data";
                }
            }
            catch (System.Exception ex)
            {
                _ResponseMessage = "Invalid Track1 Data";
                throw ex;
            }
        }

        private string FormatCardNumber(string o)
        {
            return Regex.Replace(o, "[^0-9]", string.Empty);
        }

        private string FormatName(string o)
        {
            string result;

            if (o.Contains("/"))
            {
                string[] nameSplit = o.Split('/');

                result = nameSplit[1].TrimEnd() + " " + nameSplit[0];
            }
            else
            {
                result = o;
            }

            return result;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public override string ToString()
        {
            //return "%B6035789400000067^SELLI MC/RECEP^20121201341300952000000?";
            return _RawTrack1;
        }
    }

    public class Track2 : IDisposable
    {
        private readonly string _Pan = string.Empty;
        private readonly DateTime _ExpirationDate;
        private readonly ServiceCode _ServiceCode = new ServiceCode();
        private readonly string _Pvki;
        private readonly string _Pvv;
        //private readonly string _CVVoriCVV;
        private readonly string _ResponseMessage = string.Empty;
        private readonly string _RawTrack2;

        public string Pan
        {
            get { return _Pan; }
        }

        public DateTime ExpirationDate
        {
            get { return _ExpirationDate; }
        }

        public ServiceCode ServiceCode
        {
            get { return _ServiceCode; }
        }

        public string PVKI
        {
            get { return _Pvki; }
        }

        public string PVV
        {
            get { return _Pvv; }
        }

        public string CvvOriCvv { get; set; }

        public string ResponseMessage
        {
            get { return _ResponseMessage; }
        }

        public string RawTrack2
        {
            get { return _RawTrack2; }
        }

        public string[] ArrayOfTrack2 { get; set; }

        public Track2(string track2Data)
        {
            _RawTrack2 = track2Data;
            bool caretPresent = false;
            char splitchar = '\0';
            try
            {
                if (_RawTrack2.Contains("D"))
                {
                    caretPresent = true;
                    splitchar = 'D';
                }
                else if (_RawTrack2.Contains("d"))
                {
                    caretPresent = true;
                    splitchar = 'd';
                }
                if (caretPresent)
                {
                    ArrayOfTrack2 = _RawTrack2.Split(splitchar);
                    if (ArrayOfTrack2.Length >= 2 && ArrayOfTrack2[1].Length >= 7)
                    {
                        //cardData[0].Length >= 16 ? cardData[0].Substring(0, cardData[0].Length) : 
                        _Pan = FormatCardNumber(ArrayOfTrack2[0]);
                        int year = int.Parse(string.Format("{0}{1}", DateTime.Now.Year.ToString().Substring(0, 2), ArrayOfTrack2[1].Substring(0, 2)));
                        int month = int.Parse(ArrayOfTrack2[1].Substring(2, 2));
                        int endOfMonthDay = month == 12 ? new DateTime(year + 1, 1, 1).AddDays(-1).Day : new DateTime(year, month + 1, 1).AddDays(-1).Day;
                        _ExpirationDate = new DateTime(year, month, endOfMonthDay);
                        _ServiceCode.ServiceCodePosition1 = (ServiceCode1)Enum.Parse(typeof(ServiceCode1), ArrayOfTrack2[1].Substring(4, 1));
                        _ServiceCode.ServiceCodePosition2 = (ServiceCode2)Enum.Parse(typeof(ServiceCode2), ArrayOfTrack2[1].Substring(5, 1));
                        _ServiceCode.ServiceCodePosition3 = (ServiceCode3)Enum.Parse(typeof(ServiceCode3), ArrayOfTrack2[1].Substring(6, 1));
                        _Pvki = ArrayOfTrack2[1].Substring(7, 1);
                        _Pvv = ArrayOfTrack2[1].Substring(8, 4);
                        // _CVVoriCVV = cardData[1].Substring(12, 3);
                    }
                    else
                    {
                        _ResponseMessage = "Missing Track2 Data";
                    }
                }
                else
                {
                    _ResponseMessage = "Invalid Track2 Data";
                }
            }
            catch (System.Exception)
            {
                _ResponseMessage = "Invalid Track2 Data";
            }
        }

        private string FormatCardNumber(string cardNumber)
        {
            return Regex.Replace(cardNumber, "[^0-9]", string.Empty);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public override string ToString()
        {
            // 6035789400000067D201212013413952
            return _RawTrack2;
        }
    }
}