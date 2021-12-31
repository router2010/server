using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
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

            if (model.Language.ToUpper() == "EN" && model.TxType == 1) // EOD in English
                emailSubject = "MPOS: EOD Details";
            else if (model.Language.ToUpper() != "EN" && model.TxType == 1)
                emailSubject = "MPOS: Uzávierka";
            else if (model.Language.ToUpper() == "EN" && model.TxType == 0) // Summary in English
                emailSubject = "MPOS: Summary";
            else if (model.Language.ToUpper() != "EN" && model.TxType == 0)
                emailSubject = "MPOS: Priebežná";

            if (!string.IsNullOrEmpty(template))
                SendToEmailTable(template: template,
                    receiverEmailAddress: model.ReceiverEmailAddress,
                    subject: emailSubject,
                    terminalId: terminal.TERMINAL_ID,
                    TraceNo : model.TrackNo,
                    securityCode: model.SecurityCode);
        }

        private EmailTemplateModel PrepareEmailTemplateModel(RequestModel requestModel, TERMINAL terminal)
        {
            #region TAGS
            /*PDS 00 - LANGUAGE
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
             PDS 18 – Batch
             PDS 19 – Stan
             PDS 26 - TIP Amount   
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
                model.Language = MessageParse.Helper.HexStringToString(tag00.ValueStr).Trim();

            var tag01 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "01");
            if (tag01 != null)
                model.Title = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag01.ValueStr, false)).Trim();

            var tag06 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "06");
            if (tag06 != null)
                model.ResponseMessageHost = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag06.ValueStr, false)).Trim();

            var tag08 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "08");
            if (tag08 != null)
                model.ResponseMessageDisplay = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag08.ValueStr, false));

            if (tag06 == null && tag08 != null)
                model.ResponseMessageHost = model.ResponseMessageDisplay;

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
            {
                model.ResponseMessagePrint = Encoding.UTF8.GetString(MessageParse.Helper.HexStringToByteArray(tag14.ValueStr, false)).Trim();
            }
           

            var tag15 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "15"); // LOCAL SUMMARY / HOST SUMMARY
            if (tag15 != null)
            {
                var tempValue = MessageParse.Helper.HexStringToString(tag15.ValueStr).Trim();
                if (tempValue.Length == 150)
                {
                    model.Batch = tempValue.Substring(0, 3);
                    model.Stan = tempValue.Substring(3, 3);

                    model.TerminalTotal.SaleCount = int.Parse(tempValue.Substring(6, 4));
                    //+7 RFU
                    model.TerminalTotal.SaleAmount = (decimal.Parse(tempValue.Substring(17, 12)) / 100).ToString("#,##0.00");

                    var tag26 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "26"); // TIP Amount
                    if (tag26 != null)
                    {
                        model.TerminalTotal.TIPAmount = (decimal.Parse(MessageParse.Helper.HexStringToString(tag26.ValueStr).Trim()) / 100).ToString("#,##0.00");
                    }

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
                var tempValue = MessageParse.Helper.HexStringToString(tag16.ValueStr).Trim();
                if (tempValue.Length == 75)
                {
                    model.Batch = tempValue.Substring(0, 3); // tag 18 'den tekrar doluyor.
                    model.Stan = tempValue.Substring(3, 3);  // tag 19'dan tekrar doluyor.

                    model.TerminalTotal.SaleCount = int.Parse(tempValue.Substring(6, 4));
                    //+7 RFU
                    model.TerminalTotal.SaleAmount = (decimal.Parse(tempValue.Substring(17, 12)) / 100).ToString("#,##0.00");

                    var tag26 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "26"); // TIP Amount
                    if (tag26 != null)
                    {
                        model.TerminalTotal.TIPAmount = (decimal.Parse(MessageParse.Helper.HexStringToString(tag26.ValueStr).Trim()) / 100).ToString("#,##0.00");
                    }
                    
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
                            RefundAmount = (decimal.Parse(cardType.Substring(42, 12)) / 100).ToString("#,##0.00"),
                        });
                    }
                }
            }
            var tag18 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "18"); 
            if (tag18 != null)
            {
                model.Batch = MessageParse.Helper.HexStringToString(tag18.ValueStr).Trim();
            }
            var tag19 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "19"); 
            if (tag19 != null)
            {
                model.Stan = MessageParse.Helper.HexStringToString(tag19.ValueStr).Trim(); 
            }
        
            var tag24 = requestModel.AdditionalPrivateData.ObjectList.FirstOrDefault(r => r.TagStr == "24"); // Batch Track Id
            if (tag24 != null)
            {
                model.BatchTrackId = MessageParse.Helper.HexStringToString(tag24.ValueStr).Trim();
            }

            

            if (!string.IsNullOrEmpty(requestModel.DeviceDetail.SerialNo))
            {
                model.DeviceSerialNo = requestModel.DeviceDetail.SerialNo;
            }
            model.TrackNo = Guid.NewGuid().ToString();
            model.SecurityCode = CalculateSecurityCode(model);

            return model;
        }

        private string ReplaceTurkishCharacters(string value)
        {
            return value.ToLower().Replace("ı", "i").Replace("ö", "o").Replace("ü", "u").Replace("ç", "c").Replace("ş", "s").Replace("ğ", "g");
        }
        private string CalculateSecurityCode(EmailTemplateModel model)
        {
            var txDate = DateTime.Parse(model.TransactionDateTime).ToString("yyyy-MM-dd");
            var trackNumber = model.TrackNo;
            var batch = model.Batch.PadLeft(4, '0');
            var stan = model.Stan.PadLeft(6, '0');
            var terminalId = model.TerminalId;
            var terminalSaleCount = model.TerminalTotal.SaleCount.ToString().PadLeft(6, '0');
            var terminalSaleAmount = model.TerminalTotal.SaleAmount.ToString().Replace(",","").Replace(".","").PadLeft(12, '0');
            var terminalRefundCount = model.TerminalTotal.RefundCount.ToString().PadLeft(6, '0');
            var terminalRefundAmount = model.TerminalTotal.RefundAmount.ToString().Replace(",", "").Replace(".", "").PadLeft(12, '0');
       
            string input =  batch +   terminalRefundAmount + txDate + terminalRefundCount + stan +  terminalId + terminalSaleCount + trackNumber + terminalSaleAmount;
            string value = ReplaceTurkishCharacters(input);

            var hash = new SHA1Managed().ComputeHash(Encoding.UTF8.GetBytes(value));

            return string.Concat(hash.Select(b => b.ToString("X2")));
        }
     
        private string PrepareTransactionDetails(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            List<Domain.Services.IsoMesssage.Model.TransactionDetailModel> transactionList=null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "EOD-Detail", model.Language);

            var template = System.IO.File.ReadAllText(filePath);

            using (UnitOfWork _unitofWork = new UnitOfWork())
            {
                var txn = _unitofWork.IsoMessageRepository.TransactionDetails(model.DeviceSerialNo, model.BatchTrackId);
                if(txn != null)
                {
                    if(txn.Any())
                    {
                        transactionList = txn;
                    }
                
                }
            }

            if (transactionList == null)
                return null;

            string details = null;

            foreach(var txn in transactionList)
            {
          
                string templateRaw = template.ToString();

                templateRaw = templateRaw.Replace("{Transaction_Name}", string.IsNullOrEmpty(txn.TXN_TYPE) ? "" : txn.TXN_TYPE.Trim())
                .Replace("{CardNumber}", string.IsNullOrEmpty(txn.CONVERTED_CARD_NO) ? "" : txn.CONVERTED_CARD_NO.Trim())
                .Replace("{Transaction_Date}", string.IsNullOrEmpty(txn.CONVERTED_DATETIME) ? "" : txn.CONVERTED_DATETIME.Trim())
                .Replace("{Invoice_Number}", string.IsNullOrEmpty(txn.INVOICE) ? "" : "VS " + txn.INVOICE.Trim())
                .Replace("{TIP_Amount}", string.IsNullOrEmpty(txn.TIP_AMOUNT) || decimal.Parse(txn.TIP_AMOUNT.Trim()) <= 0 ? "" : "TIP " + (decimal.Parse(txn.TIP_AMOUNT.Trim()) / 100).ToString("#,##0.00") + " " + txn.CURRENCY.Trim())
                .Replace("{Amount}", string.IsNullOrEmpty(txn.CONVERTED_AMOUNT) ? "" : txn.CONVERTED_AMOUNT.Trim())
                .Replace("{Currency}", string.IsNullOrEmpty(txn.CURRENCY) ? "" : txn.CURRENCY.Trim())
                .Replace("{Authorisation_Code}", string.IsNullOrEmpty(txn.AUTH_NO) ? "" : txn.AUTH_NO.Trim());

                 details += templateRaw;
            }

            return details;
        }
       private string PrepareEmailTemplateForEOD(EmailTemplateModel model)
        {
            if (model == null)
                return null;

            string filePath = string.Format("{0}{1}\\{2}-{3}.txt", AppDomain.CurrentDomain.BaseDirectory, "Templates", "EOD", model.Language);

            var template = System.IO.File.ReadAllText(filePath);


            var transactionDetails = PrepareTransactionDetails(model);

            if (transactionDetails == null)
            {
                transactionDetails = "";
            }
            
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
                .Replace("{ResponseMessagePrint}", string.IsNullOrEmpty(model.ResponseMessagePrint) ? "" : "<br/>" + model.ResponseMessagePrint)
                .Replace("{TrackNumber}",model.TrackNo)
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat))
                .Replace("{SecurityCode}", CalculateSecurityCode(model))
                .Replace("{Transaction_Details}", transactionDetails);

            string tipAmountHtmlTemplate = $"TIP:<span style='float: right; padding - right: 10px; '> {model.TerminalTotal.TIPAmount} {model.Currency}</span><br />";

            if (!string.IsNullOrEmpty(model.TerminalTotal.TIPAmount))
                template = template.Replace("{TerminalReceivedTIP}", tipAmountHtmlTemplate);
            else
                template = template.Replace("{TerminalReceivedTIP}", string.Empty);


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
                .Replace("{BatchNumber}", model.Batch)
                .Replace("{ReportNumber}", model.Stan)
                .Replace("{TerminalCode}", model.TerminalId)
                .Replace("{TerminalReceivedCount}", model.TerminalTotal.SaleCount.ToString())
                .Replace("{TerminalReceivedAmount}", model.TerminalTotal.SaleAmount)
                .Replace("{TerminalReturnedCount}", model.TerminalTotal.RefundCount.ToString())
                .Replace("{TerminalReturnedAmount}", model.TerminalTotal.RefundAmount)
                .Replace("{Currency}", model.Currency)
                .Replace("{HostResponseMessage}", model.ResponseMessageHost)
                .Replace("{ResponseMessagePrint}", string.IsNullOrEmpty(model.ResponseMessagePrint) ? "" : "<br/>"+ model.ResponseMessagePrint )
                .Replace("{TrackNumber}", Guid.NewGuid().ToString())
                .Replace("{SendingDate}", DateTime.Now.ToString(dateTimeFormat))
                .Replace("{SecurityCode}", CalculateSecurityCode(model));
        
            template = template.Replace("{CardTypesModel}", PrepareCardTypeForSummary(model));

            string tipAmountHtmlTemplate = $"TIP:<span style='float: right; padding - right: 10px; '> {model.TerminalTotal.TIPAmount} {model.Currency}</span><br />";

            if (!string.IsNullOrEmpty(model.TerminalTotal.TIPAmount))
                template = template.Replace("{TerminalReceivedTIP}", tipAmountHtmlTemplate);
            else
                template = template.Replace("{TerminalReceivedTIP}", string.Empty);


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

        private void SendToEmailTable(string template, string receiverEmailAddress, string subject, int terminalId , string TraceNo, string securityCode)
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
                TRACE_NO = TraceNo,
                SECURITY_CODE = securityCode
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