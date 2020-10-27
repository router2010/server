using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Verisoft.CardixNET.TMS.Common.Sms.Model;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Model;

namespace Verisoft.CardixNET.TMS.Common.Sms
{
    public class SmsOperations
    {
        public void PrepareSMS(RequestModel requestModel, TERMINAL terminal)
        {
            if (requestModel == null || terminal == null)
                return;

            var tag10 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "10");
            if (tag10 == null)
                return;

            string cardholderGsmNumber = MessageParse.Helper.HexStringToString(tag10.ValueStr).Trim();
            if (!string.IsNullOrEmpty(cardholderGsmNumber))
                cardholderGsmNumber = cardholderGsmNumber.Replace("+", string.Empty).Replace(" ", "");

            if (cardholderGsmNumber.Substring(0, 2) == "00")
                cardholderGsmNumber = cardholderGsmNumber.Substring(2, cardholderGsmNumber.Length - 2);

            var model = PrepareSMSTemplateModel(requestModel, terminal);
            if (model == null)
                return;

            string template = PrepareSmsTemplate(model);
            if (!string.IsNullOrEmpty(template))
                SendToSMSTable(template, cardholderGsmNumber, terminal.TERMINAL_ID, requestModel.Stan, model.TransactionDateTime, model.TransactionAmount);
        }

        private SmsTemplateModel PrepareSMSTemplateModel(RequestModel requestModel, TERMINAL terminal)
        {
            #region TAGS
            /*
          PDS 00 - LANGUAGE
          PDS 01 – TRANS TYPE
          PDS 02 - AUTH NO
          PDS 03 - MAC SIA – (Authentication Code)
          PDS 04 - INVOICE NO
          PDS 05 – RespCode Host
          PDS 06 – RespMessage Host
          PDS 07 – RespCode
          PDS 08 – RespMessage D
          PDS 09 – Pin Entry Info
          PDS 10 – Card Holder Phone
          PDS 11 – TXN DATE YYYYMMDD
          PDS 12 – TXN TIME HHmmSS
          PDS 13 – Card Type Name
          PDS 14 – RespMessage P
          PDS 15 – LOCAL SUMMARY / HOST SUMMARY
          PDS 16 – LOCAL SUMMARY
          PDS 17 – Card Totals
       */
            #endregion

            var model = new SmsTemplateModel
            {
                MerchantName = terminal.SLIP_NAME,
                TownOfMerchant = terminal.CONTACTINFO.STATE,
                TransactionAmount = requestModel.TransactionAmount.ToString(),
                CardNumber = string.Format("**** **** **** {0}", requestModel.Pan.Substring(requestModel.Pan.Length - 4)),
            };

            if (!string.IsNullOrEmpty(requestModel.CurrencyCode))
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    var currency = unitOfWork.CurrencyRepository.Find(requestModel.CurrencyCode);
                    if (currency != null)
                        model.Currency = currency.ALPHABETICCODE;
                    else
                        model.Currency = ConfigurationManager.AppSettings["DefaultCurrencySymbol"];
                }
            }
            else
                model.Currency = ConfigurationManager.AppSettings["DefaultCurrencySymbol"];

            if (requestModel.PosEntryMode.PosEntryModeFirst == "01")
                model.CardReaderType = "M";

            else if (requestModel.PosEntryMode.PosEntryModeFirst == "02" || requestModel.PosEntryMode.PosEntryModeFirst == "90")
                model.CardReaderType = "MS";

            else if (requestModel.PosEntryMode.PosEntryModeFirst == "05" || requestModel.PosEntryMode.PosEntryModeFirst == "95")
                model.CardReaderType = "C";

            else if (requestModel.PosEntryMode.PosEntryModeFirst == "07" || requestModel.PosEntryMode.PosEntryModeFirst == "91")
                model.CardReaderType = "L";
            else
                model.CardReaderType = "O";

            var tag00 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "00");
            if (tag00 != null)
                model.Language = MessageParse.Helper.HexStringToString(tag00.ValueStr).Trim();

            var tag01 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "01");
            if (tag01 != null)
                model.TransactionType = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag01.ValueStr, false)).Trim();

            var tag02 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "02");
            if (tag02 != null)
                model.AuthCode = MessageParse.Helper.HexStringToString(tag02.ValueStr).Trim();

            var tag04 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "04");
            if (tag04 != null)
                model.InvoiceNumber = MessageParse.Helper.HexStringToString(tag04.ValueStr).Trim();

            var tag05 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "05");
            if (tag05 != null)
                model.ResponseCode = MessageParse.Helper.HexStringToString(tag05.ValueStr).Trim();

            var tag06 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "06");
            if (tag06 != null)
                model.ResponseResult = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag06.ValueStr, false)).Trim();

            var tag07 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "07");

            var tag08 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "08");

            if ((tag07 != null && tag08 != null) && (tag05 == null || (tag05 != null && tag05.ValueStr != tag07.ValueStr)))
            {
                model.ResponseCode = MessageParse.Helper.HexStringToString(tag07.ValueStr).Trim();
                model.ResponseResult = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag08.ValueStr, false)).Trim();
            }

            string date = null;
            var tag11 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "11");
            if (tag11 != null)
                date = MessageParse.Helper.HexStringToString(tag11.ValueStr).Trim();

            string time = null;
            var tag12 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "12");
            if (tag12 != null)
                time = MessageParse.Helper.HexStringToString(tag12.ValueStr).Trim();

            if (!string.IsNullOrEmpty(date) && !string.IsNullOrEmpty(time))
            {
                if (date.Length == 8 && time.Length == 6)
                {
                    var year = int.Parse(date.Substring(0, 4));
                    var month = int.Parse(date.Substring(4, 2));
                    var day = int.Parse(date.Substring(6, 2));

                    var hour = int.Parse(time.Substring(0, 2));
                    var min = int.Parse(time.Substring(2, 2));
                    var sec = int.Parse(time.Substring(4, 2));

                    model.TransactionDateTime = new DateTime(year, month, day, hour, min, sec).ToString("yyyy-MM-dd HH:mm:ss");
                }
            }

            var tag13 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "13");
            if (tag13 != null)
                model.CardType = MessageParse.Helper.HexStringToString(tag13.ValueStr).Trim();
       
            return model;
        }

        private void SendToSMSTable(string template, string cardholderGsmNumber, int terminalId, string stan, string txDate, string txAmount)
        {
            var sms = new SMS
            {
                SMSSENDER_ID = int.Parse(ConfigurationManager.AppSettings["SMSSENDER"]),
                DEVICE_TYPE = (int)Enums.DeviceType.Flypos,
                TERMINAL_ID = terminalId,
                PRIORITY = 1,
                RECEIVER_GSM = cardholderGsmNumber,
                TEXT = template,
                STATUS = 0,
                INSERTDATE = DateTime.Now,
                STAN = stan,
                TX_DATE = txDate,
                TX_AMOUNT = txAmount
            };

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.SmsRepository.Add(sms);
                unitOfWork.Commit();
            }
        }

        private string PrepareSmsTemplate(SmsTemplateModel model)
        {
            if (model == null)
                return null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "Sms", model.Language);
            
            string CardNumber = String.Empty;
            
            var template = System.IO.File.ReadAllText(filePath);
            
            var tempCardNumber = model.CardNumber.Replace(" ", "");
          
            if (tempCardNumber.Length > 5)
            {
                CardNumber = tempCardNumber.Substring(tempCardNumber.Length - 5, 5);
            }
            else
            {
                CardNumber = tempCardNumber;
            }
          
            template = template.Replace("{TransactionType}", model.TransactionType)
                .Replace("{TransactionAmount}", model.TransactionAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{MerchantName}", model.MerchantName)
                .Replace("{TownOfMerchant}", model.TownOfMerchant)
                .Replace("{ResponseResult}", model.ResponseResult)
                .Replace("{CardType}", model.CardType)
                .Replace("{CardReaderType}", model.CardReaderType)
                .Replace("{CardNumber}", CardNumber)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{AuthCode}", model.AuthCode)
                .Replace("{ResponseCode}", model.ResponseCode)
                .Replace("{InvoiceNumber}", model.InvoiceNumber);

            if (string.IsNullOrEmpty(model.AuthCode))
                template = RemoveLineFromTemplate(template, 7);

            if (string.IsNullOrEmpty(model.InvoiceNumber))
                template = template.Remove(template.LastIndexOf(Environment.NewLine, StringComparison.Ordinal));

            if (model.Language.ToUpper() != "EN")
                template = Utility.RemoveDiacritics(template);

            return template;
        }

        private static string RemoveLineFromTemplate(string template, int linesCount)
        {
            List<string> lines = Regex.Split(template, "\r\n|\r|\n").ToList();
            lines.RemoveAt(linesCount);
            return string.Join(Environment.NewLine, lines.ToArray());
        }
    }
}