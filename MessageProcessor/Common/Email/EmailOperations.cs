using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using Verisoft.CardixNET.TMS.Common.Email.Model;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Model;

namespace Verisoft.CardixNET.TMS.Common.Email
{
    public class EmailOperations
    {
        private readonly string dateTimeFormat;

        public EmailOperations()
        {
            dateTimeFormat = ConfigurationManager.AppSettings["DefaultDateTimeFormat"];
        }

        public void PrepareEmail(RequestModel requestModel, TERMINAL terminal)
        {
            if (requestModel == null || terminal == null)
                return;

            var tag15 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "15"); // LOCAL SUMMARY / HOST SUMMARY
            var tag16 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "16"); // LOCAL SUMMARY 
            if (tag15 == null && tag16 == null)
                return;

            var model = PrepareEmailTemplateModel(requestModel, terminal);
            if (model == null)
                return;

            string template = string.Empty;
            if (model.TxType == 1) // EOD
                template = PrepareEmailTemplateForEOD(model);
            else
                template = PrepareEmailTemplateForSummary(model);

            string emailSubject = string.Empty;

            //if (model.Language.Equals("EN", StringComparison.OrdinalIgnoreCase))

            if (model.Language.Equals("EN", StringComparison.OrdinalIgnoreCase) && model.TxType == 1) // EOD in English
                emailSubject = "MPOS: EOD Details";
            else if (model.Language.ToUpper() != "EN" && model.TxType == 1)
                emailSubject = "MPOS: Uzávierka";
            else if (model.Language.Equals("EN", StringComparison.OrdinalIgnoreCase) && model.TxType == 0) // Summary in English
                emailSubject = "MPOS: Summary";
            else if (model.Language.ToUpper() != "EN" && model.TxType == 0)
                emailSubject = "MPOS: Medzisúčet";

            if (!string.IsNullOrEmpty(template))
                SendToEmailTable(template: template,
                    receiverEmailAddress: model.ReceiverEmailAddress,
                    subject: emailSubject,
                    terminalId: terminal.TERMINAL_ID);
        }

        private EmailTemplateModel PrepareEmailTemplateModel(RequestModel requestModel, TERMINAL terminal)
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

            var model = new EmailTemplateModel
            {
                MerchantName = terminal.MERCHANT.NAME,
                TerminalId = terminal.TERMINAL_CODE,
                ReceiverEmailAddress = terminal.CONTACTINFO.EMAIL,
            };

            if (!string.IsNullOrEmpty(requestModel.CurrencyCode))
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    var currency = unitOfWork.CurrencyRepository.Find(requestModel.CurrencyCode);
                    if (currency != null)
                        model.Currency = currency.ALPHABETICCODE;
                }
            }
            else
                model.Currency = ConfigurationManager.AppSettings["DefaultCurrencySymbol"];

            var tag00 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "00");
            if (tag00 != null)
                model.Language = MessageParserHelper.HexStringToString(tag00.ValueStr).Trim();

            var tag01 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "01");
            if (tag01 != null)
                model.Title = Encoding.UTF8.GetString(MessageParserHelper.HexStringToByteArray(tag01.ValueStr, false)).Trim();

            var tag06 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "06");
            if (tag06 != null)
                model.ResponseMessageHost = Encoding.UTF8.GetString(MessageParserHelper.HexStringToByteArray(tag06.ValueStr, false)).Trim();

            var tag08 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "08");
            if (tag08 != null)
                model.ResponseMessageDisplay = Encoding.UTF8.GetString(MessageParserHelper.HexStringToByteArray(tag08.ValueStr, false));

            string date = null;
            var tag11 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "11");
            if (tag11 != null)
                date = MessageParserHelper.HexStringToString(tag11.ValueStr).Trim();

            string time = null;
            var tag12 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "12");
            if (tag12 != null)
                time = MessageParserHelper.HexStringToString(tag12.ValueStr).Trim();

            if (!string.IsNullOrEmpty(date) && !string.IsNullOrEmpty(time))
            {
                int year, month, day, hour, min, sec;
                if (date.Length == 8 && time.Length == 6)
                {
                    year = int.Parse(date.Substring(0, 4));
                    month = int.Parse(date.Substring(4, 2));
                    day = int.Parse(date.Substring(6, 2));

                    hour = int.Parse(time.Substring(0, 2));
                    min = int.Parse(time.Substring(2, 2));
                    sec = int.Parse(time.Substring(4, 2));

                    model.TransactionDateTime = new DateTime(year, month, day, hour, min, sec).ToString(dateTimeFormat);
                }
            }

            var tag14 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "14");
            if (tag14 != null)
                model.ResponseMessagePrint = Encoding.UTF8.GetString(MessageParserHelper.HexStringToByteArray(tag14.ValueStr, false)).Trim();

            var tag15 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "15"); // LOCAL SUMMARY / HOST SUMMARY
            if (tag15 != null)
            {
                var tempValue = MessageParserHelper.HexStringToString(tag15.ValueStr).Trim();
                if (tempValue.Length == 150)
                {
                    model.Batch = tempValue.Substring(0, 3);
                    model.Stan = tempValue.Substring(3, 3);

                    model.TerminalTotal.SaleCount = int.Parse(tempValue.Substring(6, 4));
                    //+7 RFU
                    model.TerminalTotal.SaleAmount = (decimal.Parse(tempValue.Substring(17, 12)) / 100).ToString("#,##0.00");

                    model.TerminalTotal.RefundCount = int.Parse(tempValue.Substring(29, 4));
                    //+7 RFU
                    model.TerminalTotal.RefundAmount = (decimal.Parse(tempValue.Substring(40, 12)) / 100).ToString("#,##0.00");

                    model.TerminalTotal.VoidCount = int.Parse(tempValue.Substring(52, 4));
                    //+7 RFU
                    model.TerminalTotal.VoidAmount = (decimal.Parse(tempValue.Substring(63, 12)) / 100).ToString("#,##0.00");

                    //+6 Batch & Stan

                    model.HostTotal.SaleCount = int.Parse(tempValue.Substring(81, 4));
                    //+7 RFU
                    model.HostTotal.SaleAmount = (decimal.Parse(tempValue.Substring(92, 12)) / 100).ToString("#,##0.00");

                    model.HostTotal.RefundCount = int.Parse(tempValue.Substring(104, 4));
                    //+7 RFU
                    model.HostTotal.RefundAmount = (decimal.Parse(tempValue.Substring(115, 12)) / 100).ToString("#,##0.00");

                    model.HostTotal.VoidCount = int.Parse(tempValue.Substring(127, 4));
                    //+7 RFU
                    model.HostTotal.VoidAmount = (decimal.Parse(tempValue.Substring(138, 12)) / 100).ToString("#,##0.00");
                }

                model.TxType = 1; // EOD
            }

            var tag16 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "16"); // LOCAL SUMMARY
            if (tag16 != null)
            {
                var tempValue = MessageParserHelper.HexStringToString(tag16.ValueStr).Trim();
                if (tempValue.Length == 75)
                {
                    model.Batch = tempValue.Substring(0, 3);
                    model.Stan = tempValue.Substring(3, 3);

                    model.TerminalTotal.SaleCount = int.Parse(tempValue.Substring(6, 4));
                    //+7 RFU
                    model.TerminalTotal.SaleAmount = (decimal.Parse(tempValue.Substring(17, 12)) / 100).ToString("#,##0.00");

                    model.TerminalTotal.RefundCount = int.Parse(tempValue.Substring(29, 4));
                    //+7 RFU
                    model.TerminalTotal.RefundAmount = (decimal.Parse(tempValue.Substring(40, 12)) / 100).ToString("#,##0.00");

                    model.TerminalTotal.VoidCount = int.Parse(tempValue.Substring(52, 4));
                    //+7 RFU
                    model.TerminalTotal.VoidAmount = (decimal.Parse(tempValue.Substring(63, 12)) / 100).ToString("#,##0.00");
                }

                model.TxType = 0;
            }

            var tag17 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "17"); // Card Totals
            if (tag17 != null)
            {
                var cardTypeList = Split(tag17.ValueStr, 54);

                if (cardTypeList != null)
                {
                    foreach (var cardType in cardTypeList)
                    {
                        int cardTypeId = int.Parse(cardType.Substring(4, 2));

                        if (cardTypeId == 0)
                            continue;

                        model.EodDatas.Add(new EODDetailModel
                        {
                            TotalCount = int.Parse(cardType.Substring(0, 4)),
                            CardTypeName = cardTypeId == 1 ? "VISA" : "MASTERCARD",

                            SaleCount = int.Parse(cardType.Substring(6, 4)),
                            SaleAmount = (decimal.Parse(cardType.Substring(10, 12)) / 100).ToString("#,##0.00"),

                            VoidCount = int.Parse(cardType.Substring(22, 4)),
                            VoidAmount = (decimal.Parse(cardType.Substring(26, 12)) / 100).ToString("#,##0.00"),

                            RefundCount = int.Parse(cardType.Substring(38, 4)),
                            RefundAmount = (decimal.Parse(cardType.Substring(42, 12)) / 100).ToString("#,##0.00")
                        });
                    }
                }
            }

            return model;
        }

        private string PrepareEmailTemplateForEOD(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "EOD", model.Language);

            var template = System.IO.File.ReadAllText(filePath);

            template = template.Replace("{MerchantName}", model.MerchantName)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{BatchNumber}", model.Batch)
                .Replace("{ReportNumber}", model.Stan)
                .Replace("{TerminalCode}", model.TerminalId)
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{HostReceivedCount}", model.HostTotal.SaleCount.ToString())
                .Replace("{HostReceivedAmount}", model.HostTotal.SaleAmount)
                .Replace("{HostReturnedCount}", model.HostTotal.RefundCount.ToString())
                .Replace("{HostReturnedAmount}", model.HostTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{TrackNumber}", Guid.NewGuid().ToString())
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat));

            template = template.Replace("{CardTypesModel}", PrepareCardTypeForEOD(model));

            return template;
        }

        private string PrepareCardTypeForEOD(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            if (!model.EodDatas.Any())
                return null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "EOD-CardType", model.Language);

            var template = System.IO.File.ReadAllText(filePath);

            string cardTypeHtmlStringModel = null;
            foreach (var eodDetailModel in model.EodDatas)
            {
                cardTypeHtmlStringModel += template.Replace("{CardTypeName}", eodDetailModel.CardTypeName)
                    .Replace("{CardTypeReceivedCount}", eodDetailModel.SaleCount.ToString())
                    .Replace("{CardTypeReceivedAmount}", eodDetailModel.SaleAmount)
                    .Replace("{CardTypeReturnedCount}", eodDetailModel.RefundCount.ToString())
                    .Replace("{CardTypeReturnedAmount}", eodDetailModel.RefundAmount)
                    .Replace("{Currency}", model.Currency);
            }

            return cardTypeHtmlStringModel;
        }

        private string PrepareEmailTemplateForSummary(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "Summary", model.Language);

            var template = System.IO.File.ReadAllText(filePath);

            template = template.Replace("{MerchantName}", model.MerchantName)
                .Replace("{TransactionDateTime}", model.TransactionDateTime)
                .Replace("{TerminalCode}", model.TerminalId)
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{TrackNumber}", Guid.NewGuid().ToString())
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat));

            template = template.Replace("{CardTypesModel}", PrepareCardTypeForSummary(model));

            return template;
        }

        private string PrepareCardTypeForSummary(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            if (!model.EodDatas.Any())
                return null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "Summary-CardType", model.Language);

            var template = System.IO.File.ReadAllText(filePath);

            string cardTypeHtmlStringModel = null;
            foreach (var eodDetailModel in model.EodDatas)
            {
                cardTypeHtmlStringModel += template.Replace("{CardTypeName}", eodDetailModel.CardTypeName)
                    .Replace("{CardTypeReceivedCount}", eodDetailModel.SaleCount.ToString())
                    .Replace("{CardTypeReceivedAmount}", eodDetailModel.SaleAmount)
                    .Replace("{CardTypeReturnedCount}", eodDetailModel.RefundCount.ToString())
                    .Replace("{CardTypeReturnedAmount}", eodDetailModel.RefundAmount)
                    .Replace("{Currency}", model.Currency);
            }

            return cardTypeHtmlStringModel;
        }

        private void SendToEmailTable(string template, string receiverEmailAddress, string subject, int terminalId)
        {
            var email = new EMAIL
            {
                EMAILSENDER_ID = int.Parse(ConfigurationManager.AppSettings["EMAILSENDER"]),
                DEVICE_TYPE = (int)Enums.DeviceType.Flypos,
                TERMINAL_ID = terminalId,
                PRIORITY = 1,
                RECEIVER = receiverEmailAddress,
                SUBJECT = subject,
                CONTENT = template,
                STATUS = 0,
                INSERTDATE = DateTime.Now,
            };

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                unitOfWork.EmailRepository.Add(email);
                unitOfWork.Commit();
            }
        }

        private IEnumerable<string> Split(string str, int chunkSize)
        {
            return Enumerable.Range(0, str.Length / chunkSize).Select(i => str.Substring(i * chunkSize, chunkSize));
        }
    }
}