using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper
{
    public class IsoMessageHelper
    {
        private static readonly List<Iso8583Field> _iso8583FieldsStatic = new List<Iso8583Field>();

        public IsoMessageHelper()
        {
            InitIsoMessage();
        }

        public static List<Iso8583Field> Iso8583StaticFields
        {
            get { return _iso8583FieldsStatic; }
        }

        private void InitIsoMessage()
        {
            AddIsoField(0, FieldFormat.BitMap, PropertyType.BitMap, "Dummy Field", 8, 8, true);
            AddIsoField(1, FieldFormat.BitMap, PropertyType.BitMap, "Secondary Bitmap", 8, 8, true);
            AddIsoField(2, FieldFormat.Numeric, PropertyType.LLV, "Primary account number (PAN)", 16, 20, true);
            AddIsoField(3, FieldFormat.Numeric, PropertyType.NP, "Processing code", 6, 6, true);
            AddIsoField(4, FieldFormat.Numeric, PropertyType.NP, "Amount, transaction", 12, 12, true);
            AddIsoField(5, FieldFormat.Numeric, PropertyType.NP, "Amount, settlement", 12, 12, true);
            AddIsoField(6, FieldFormat.Numeric, PropertyType.NP, "Amount, cardholder billing", 12, 12, true);
            AddIsoField(7, FieldFormat.Numeric, PropertyType.NP, "Transmission date & time", 10, 10, true);
            AddIsoField(8, FieldFormat.Numeric, PropertyType.NP, "Amount Cardholder Billing Fee", 8, 8, false);
            AddIsoField(9, FieldFormat.Numeric, PropertyType.NP, "Conversion rate, settlement", 8, 8, true);
            AddIsoField(10, FieldFormat.Numeric, PropertyType.NP, "Conversion rate, cardholder billing", 8, 8, true);
            AddIsoField(11, FieldFormat.Numeric, PropertyType.NP, "Systems trace audit number", 6, 6, true);
            AddIsoField(12, FieldFormat.Numeric, PropertyType.NP, "Time, local transaction (hhmmss)", 6, 6, true);
            AddIsoField(13, FieldFormat.Numeric, PropertyType.NP, "Date, local transaction (MMDD)", 4, 4, true);
            AddIsoField(14, FieldFormat.Numeric, PropertyType.NP, "Date, expiration", 4, 4, true);
            AddIsoField(15, FieldFormat.Numeric, PropertyType.NP, "Date, settlement", 4, 4, true);
            AddIsoField(16, FieldFormat.Numeric, PropertyType.NP, "Date, conversion", 4, 4, true);
            AddIsoField(17, FieldFormat.Numeric, PropertyType.NP, "Date, Capture", 4, 4, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(18, FieldFormat.Numeric, PropertyType.NP, "Merchant type code", 4, 4, true);
            AddIsoField(19, FieldFormat.Numeric, PropertyType.NP, "Acquiring institution country code", 3, 3, true); //Paragon:4 The Acquirer Institution Country Code would be valuable to business/ marketing areas to determine where their customers are traveling to outside of the US.
            AddIsoField(22, FieldFormat.Numeric, PropertyType.NP, "Point of service entry mode", 3, 3, true); //paragon:4 //DE 022 must be present for all POS transactions, and is optional (but recommended) for ATM transactions.
            AddIsoField(23, FieldFormat.Numeric, PropertyType.NP, "Card Sequence Number", 3, 3, true); //Cardseq:4
            AddIsoField(25, FieldFormat.Numeric, PropertyType.NP, "Point of service condition code", 2, 2, true);
            AddIsoField(26, FieldFormat.Numeric, PropertyType.NP, "Point of service capture code", 2, 2, true);
            AddIsoField(27, FieldFormat.Numeric, PropertyType.NP, "Authorizing identification response length", 1, 1, true);
            AddIsoField(28, FieldFormat.AlphaNumeric, PropertyType.X, "Amount, transaction fee", 8, 8, true);
            AddIsoField(29, FieldFormat.AlphaNumeric, PropertyType.X, "Amount, settlement fee", 8, 8, true);
            AddIsoField(32, FieldFormat.Numeric, PropertyType.LLV, "Acquiring institution identification code", 0, 11, true);
            AddIsoField(33, FieldFormat.Numeric, PropertyType.LLV, "Forwarding institution identification code -Sponsor ID", 0, 11, true);
            AddIsoField(35, FieldFormat.Numeric, PropertyType.LLV, "Track 2 data", 0, 37, true);
            AddIsoField(37, FieldFormat.AlphaNumeric, PropertyType.AN, "Retrieval reference number", 12, 12, true); //POS refno
            AddIsoField(38, FieldFormat.AlphaNumeric, PropertyType.AN, "Authorization identification response", 6, 6, true);
            AddIsoField(39, FieldFormat.AlphaNumeric, PropertyType.AN, "Response code", 2, 2, true);
            AddIsoField(41, FieldFormat.AlphaNumericSpecial, PropertyType.AN, "Card acceptor terminal identification", 8, 8, true);
            AddIsoField(42, FieldFormat.AlphaNumericSpecial, PropertyType.AN, "Card acceptor identification code", 15, 15, true);
            AddIsoField(43, FieldFormat.AlphaNumericSpecial, PropertyType.ANS, "Card acceptor name / location", 40, 40, true);
            AddIsoField(44, FieldFormat.AlphaNumeric, PropertyType.LLV, "Additional response data", 0, 25, true);
            AddIsoField(45, FieldFormat.AlphaNumericSpecial, PropertyType.LLV, "Track 1 data", 0, 76, true);
            AddIsoField(46, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Interchange Fee", 0, 88, true);
            AddIsoField(47, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Additional data - national", 0, 999, true); //Visa or Mastercard 3D eCommerce Transaction
            AddIsoField(48, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Member Institution/Merchant Name", 0, 025, true);
            AddIsoField(49, FieldFormat.Numeric, PropertyType.NP, "Currency code, transaction", 3, 3, true);
            AddIsoField(50, FieldFormat.Numeric, PropertyType.NP, "Currency code, settlement", 3, 3, true);
            AddIsoField(51, FieldFormat.Numeric, PropertyType.NP, "Currency code, cardholder billing", 3, 3, true);
            AddIsoField(52, FieldFormat.Byte, PropertyType.Byte, "Personal identification number data", 8, 8, true);
            AddIsoField(54, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Additional amounts", 0, 120, true);
            AddIsoField(55, FieldFormat.Byte, PropertyType.LLLV, "ICC", 0, 255, true);
            //AddIsoField(55, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Additional Fees", 0, 88, false); // Field 55 taşındı.
            AddIsoField(56, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Replacement, Additional Fees", 0, 88, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(57, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Authorization Life Cycle", 0, 3, true);
            AddIsoField(58, FieldFormat.AlphaNumeric, PropertyType.LLLV, "National Point of Service Condition Code", 0, 30, true);
            AddIsoField(59, FieldFormat.AlphaNumeric, PropertyType.LLLV, "National Point-Of-Service Geographic Data", 0, 17, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(60, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Advice / reason code", 0, 999, true);
            AddIsoField(61, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Acquirer Transport Data", 0, 999, true);
            AddIsoField(62, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Issuer Transport Data", 0, 999, true); //used update Visa or Mastercard Negative File.
            AddIsoField(63, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "MONET Identification Data", 0, 999, true);
            AddIsoField(70, FieldFormat.Numeric, PropertyType.NP, "Network Management Information Code", 0, 3, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(90, FieldFormat.Numeric, PropertyType.NP, "Original data elements", 42, 42, true); // for reversals
            AddIsoField(91, FieldFormat.AlphaNumeric, PropertyType.AN, "File Update Code", 0, 1, false); //Caution:Not used in IRIS, Just in Container
            AddIsoField(95, FieldFormat.AlphaNumeric, PropertyType.AN, "Replacement Amounts", 0, 42, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(96, FieldFormat.AlphaNumeric, PropertyType.AN, "Message Security Code", 0, 8, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(100, FieldFormat.Numeric, PropertyType.NP, "Receiving Institution Identification Code", 0, 9, false); //Caution:Not used in IRIS, Just in Container
            AddIsoField(101, FieldFormat.AlphaNumericSpecial, PropertyType.LLV, "File Name", 0, 17, false); //Caution:Not used in IRIS, Just in Container
            AddIsoField(102, FieldFormat.AlphaNumericSpecial, PropertyType.LLV, "Account Identification 1", 0, 28, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(103, FieldFormat.AlphaNumericSpecial, PropertyType.LLV, "Account Identification 2", 0, 28, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(104, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Transaction description", 0, 100, true);
            AddIsoField(105, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Large Private Data -Enhanced Balance on Receipt", 0, 999, true); //Defines up to four balances on ATM receipt
            AddIsoField(106, FieldFormat.Byte, PropertyType.LLLV, "ICC", 0, 255, true);
            AddIsoField(107, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Additional Tagged Data", 0, 999, false); //Caution:Not used in IRIS, Just in Container
            AddIsoField(109, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Sender Data", 0, 999, false); //Caution:Not used in IRIS, Just in Container
            AddIsoField(110, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Additional Data", 0, 999, true);
            AddIsoField(111, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Additional Data, Private Acquirer", 0, 255, true);
            AddIsoField(113, FieldFormat.AlphaNumeric, PropertyType.LLLV, "CardIssuerIdCode", 0, 11, true);
            AddIsoField(114, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Country Code, Authorizing Agent", 0, 3, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(120, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Account Qualifiers 1 and 2", 0, 6, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(121, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Additional Data, Private Issuer", 0, 999, true);
            AddIsoField(122, FieldFormat.AlphaNumeric, PropertyType.LLLV, "Sponsor Bank ID", 0, 11, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(123, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "AVS/CVI-2/3-D/Check Auth/ATM Overdraft/Cash-Check Deposits/Settlement Date-Time/PIN Change", 0, 255, true);
            AddIsoField(124, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Additional Data, Private/Tagged Data", 0, 255, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(125, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Additional Data, Private/Tagged Data", 0, 255, true); //Caution:Not used in IRIS, Just in Container
            AddIsoField(126, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Issuer trace data", 0, 100, true);
            AddIsoField(127, FieldFormat.AlphaNumericSpecial, PropertyType.LLLV, "Acquirer Trace Data", 0, 100, true); //data elements used to convey information from Visa and MasterCard acquiring networks to Issuers.variable length field
        }

        private void AddIsoField(byte number, FieldFormat format, PropertyType propertyType, string description, uint length, uint maxLength, bool isUsable)
        {
            _iso8583FieldsStatic.Add(new Iso8583Field
            {
                Number = number,
                Format = format,
                PropertyType = propertyType,
                Description = description,
                Length = length,
                MaxLength = maxLength,
                IsUsable = isUsable
            });
        }
    }
}