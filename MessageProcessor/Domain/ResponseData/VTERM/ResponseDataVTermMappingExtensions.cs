using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.ResponseData.VTERM.Model;
using Verisoft.CardixNET.TMS.Domain.Services.NetworkMessage.Model;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.ResponseData.VTERM
{
   
    public sealed class ResponseDataVTermMapping
    {

        private ResponseDataVTermMapping()
        {

        }

        private static ResponseDataVTermMapping instance = null;

        public static ResponseDataVTermMapping Extensions
        {
            get
            {
                if (instance == null)
                {
                    instance = new ResponseDataVTermMapping();
                }
                return instance;
            }
        }

        public void AddResponseDataVTERMToResponseDataRepository(IUnitOfWork unitOfWork, int terminalId)
        {
            var parameterTableHeader = GetParameterTableHeader();
            var vTermBase = GetVTermBase(terminalId);
            var vTerms = GetVTermList(terminalId);

            List<byte> dataArray = GetByteList(vTerms);
            if (dataArray != null)
            {
                parameterTableHeader.DataLen = dataArray.Count;
                List<byte> dataArrayVTermBase = GetByteListForVTermBase(parameterTableHeader, vTermBase);
                if (dataArrayVTermBase != null)
                {
                    dataArrayVTermBase.AddRange(dataArray);

                    if (dataArrayVTermBase.Count > 0)
                    {
                        RESPONSE_DATA responseData = new RESPONSE_DATA
                        {
                            TERMINAL_ID = terminalId,
                            TABLE_TYPE_ID = (int)Enums.TableType.VTERM,
                            PART = 0,
                            DATA = dataArrayVTermBase.ToArray(),
                            DATA_LENGHT = dataArrayVTermBase.ToArray().Length,
                            INSERTDATE = DateTime.Now,
                            INSERTUSER_ID = int.Parse(ConfigurationManager.AppSettings["InsertUserId"])
                        };

                        unitOfWork.ResponseDataRepository.Add(responseData);
                    }
                }
            }
        }

        public void DeleteResponseDataToResponseDataRepository(IUnitOfWork unitOfWork, Enums.TableType tableType, int terminalId)
        {
            var responseData = unitOfWork.ResponseDataRepository.Find((int)tableType, terminalId);

            if (responseData != null)
                unitOfWork.ResponseDataRepository.Remove(responseData);
        }

        private List<VTerm> GetVTermList(int terminalId)
        {

            CONTACTINFO contactInfoTerminal;
            using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
            {
                contactInfoTerminal = unitOfWork.ContactInfoRepository.Find(terminalId, (int)Enums.ObjectType.Terminal);
            }

            var vTerms = new List<VTerm>();

            IEnumerable<TERMINAL_ACQUIRER_MAP> terminalAcquirers = new List<TERMINAL_ACQUIRER_MAP>();

            using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
            {
                terminalAcquirers = unitOfWork.TerminalAcquirerMapRepository.GetTerminalAcquirerMapByTerminalIdAndStatus(terminalId, (int)Enums.TerminalAcquirerStatus.Active);
            }

            if (terminalAcquirers.Any())
            {
                IEnumerable<CONSTANT> constantBrandShares = new List<CONSTANT>();
                IEnumerable<ACQUIRER> acquirers = new List<ACQUIRER>();
                using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
                {
                    constantBrandShares = unitOfWork.ConstantRepository.Find(Constant.BrandShare);
                    acquirers = unitOfWork.AcquirerRepository.GetAcquirerInTerminalAcquirerMapByTerminalId(terminalId);
                }

                foreach (var terminalAcquirer in terminalAcquirers)
                {
                    IEnumerable<PermissionDataModel> permissionDatas = new List<PermissionDataModel>();
                    using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
                    {
                        permissionDatas = unitOfWork.PermissionDataRepository.GetPermissionDataByObjectTypeAndObjectId((int)Enums.ObjectType.TerminalAcquirer, terminalAcquirer.TERMINAL_ACQUIRER_MAP_ID);
                    }

                    var vTerm = new VTerm
                    {
                        Permission1 = 0x00,
                        Permission2 = 0x00,
                        Permission3 = 0x00,
                        Permission4 = 0x00,
                        Permission5 = 0x00,
                        Permission6 = 0x00,
                        Permission7 = 0x00,
                        Permission8 = 0x00,
                        Permission9 = 0x00,
                        Permission10 = 0x00
                    };

                    if (permissionDatas.Any())
                    {
                        var permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 1);
                        if (permissionData != null)
                            vTerm.Permission1 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 2);
                        if (permissionData != null)
                            vTerm.Permission2 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 3);
                        if (permissionData != null)
                            vTerm.Permission3 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 4);
                        if (permissionData != null)
                            vTerm.Permission4 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 5);
                        if (permissionData != null)
                            vTerm.Permission5 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 6);
                        if (permissionData != null)
                            vTerm.Permission6 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 7);
                        if (permissionData != null)
                            vTerm.Permission7 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 8);
                        if (permissionData != null)
                            vTerm.Permission8 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 9);
                        if (permissionData != null)
                            vTerm.Permission9 = permissionData.VALUE[0];

                        permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 10);
                        if (permissionData != null)
                            vTerm.Permission10 = permissionData.VALUE[0];
                    }

                    var acquirer = acquirers.FirstOrDefault(r => r.ACQUIRER_ID == terminalAcquirer.ACQUIRER_ID);

                    if (acquirer != null)
                    {
                        vTerm.AcquirerId = acquirer.ACQUIRER_CODE;
                        vTerm.AcquirerNameLen = acquirer.NAME.Length;
                        vTerm.AcquirerName = acquirer.NAME;
                        vTerm.AcquirerShortNameLen = acquirer.SHORT_NAME.Length;
                        vTerm.AcquirerShortName = acquirer.SHORT_NAME;
                    }

                    var constantBrandShare = constantBrandShares.FirstOrDefault(r => r.CONSTANT_ID == terminalAcquirer.BRAND_SHARE);
                    if (constantBrandShare != null)
                    {
                        byte[] tempBrandShare = Encode.Utility.HexStr2ByteArray(constantBrandShare.CONSTANT_VALUE);
                        if (tempBrandShare != null && tempBrandShare.Length > 0)
                            vTerm.BrandShare = tempBrandShare[0];
                    }

                    vTerm.AcquirerTermId = terminalAcquirer.ACQUIRER_TERMINAL_CODE.PadRight(8, ' ').Substring(0, 8);
                    vTerm.AcquirerMerchantNo = terminalAcquirer.ACQUIRER_MERCHANT_NO.PadRight(15, ' ').Substring(0, 15);
                    vTerm.ReceiptCode = terminalAcquirer.RECEIPT_CODE.PadRight(2, ' ').Substring(0, 2);
                    vTerm.MerchantSlipNameLen = terminalAcquirer.MERCHANT_SLIP_NAME.Length;
                    vTerm.MerchantSlipName = terminalAcquirer.MERCHANT_SLIP_NAME;
                    vTerm.MerchantSlipAddressLen = terminalAcquirer.MERCHANT_SLIP_ADDRESS.Length;
                    vTerm.MerchantSlipAddress = terminalAcquirer.MERCHANT_SLIP_ADDRESS;
                    vTerm.MerchantCityLen = terminalAcquirer.MERCHANT_CITY.Length;
                    vTerm.MerchantCity = terminalAcquirer.MERCHANT_CITY;
                    vTerm.MerchantPhone = terminalAcquirer.MERCHANT_PHONE.PadRight(20, ' ').Substring(0, 20);
                    vTerm.MCC = terminalAcquirer.MCC.PadRight(4, ' ').Substring(0, 4);
                    vTerm.TCC = terminalAcquirer.TCC;
                    vTerm.TerminalSupportPhone = terminalAcquirer.TERMINAL_SUPPORT_PHONE.PadRight(20, ' ').Substring(0, 20);
                    vTerm.TerminalAutorisationPhone = terminalAcquirer.TERMINAL_AUTORISATION_PHONE.PadRight(20, ' ').Substring(0, 20);
                    vTerm.SSN = terminalAcquirer.SOCIAL_SECURITY_NUMBER.PadRight(11, ' ').Substring(0, 11).Substring(0, 11);
                    vTerm.TaxNumber = terminalAcquirer.TAXNUMBER.PadRight(10, ' ').Substring(0, 10);
                    vTerm.TaxOfficeLen = terminalAcquirer.TAXOFFICE.Length;
                    vTerm.TaxOffice = terminalAcquirer.TAXOFFICE;
                    vTerm.RFU = Convert.ToInt32(terminalAcquirer.RFU);
                    vTerm.DoktorPosKdvOrani = new byte[] { 0x00, 0x00, 0x00, 0x00 };
                    vTerm.DoktorPosStopajOrani = new byte[] { 0x00, 0x00, 0x00, 0x00 };
                    vTerm.OfflineSurchargeOrani = new byte[] { 0x00, 0x00, 0x00, 0x00 };
                    vTerm.DefaultCurrency = terminalAcquirer.DEFAULT_CURRENCY;
                    vTerm.AcquirerIdTermIdExtendedData = ApplicationSettings.Instance.VtermAcquirerTermIdExtendedDataElements;
                    vTerm.PostCode = (!string.IsNullOrWhiteSpace(contactInfoTerminal.POSTCODE) ? contactInfoTerminal.POSTCODE: " ");
                    // Dökümana eklenecek...
                    vTerm.AcquirerIdTermIdExtendedData += string.Format("0700520301{0}{1}{2}{3}{4}02{5}{6}{7}{8}{9}03{10}{11}{12}{13}{14}",
                        decimal.Round(terminalAcquirer.SALE_MINIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        decimal.Round(terminalAcquirer.SALE_MAXIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        terminalAcquirer.SALE_MAXIMUM_COUNT.GetValueOrDefault().ToString().PadLeft(8, '0'),
                        decimal.Round(terminalAcquirer.SALE_DAILY_MAXIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        terminalAcquirer.SALE_DAILY_MAXIMUM_COUNT.GetValueOrDefault().ToString().PadLeft(8, '0'),
                        decimal.Round(terminalAcquirer.CANCEL_MINIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        decimal.Round(terminalAcquirer.CANCEL_MAXIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        terminalAcquirer.CANCEL_MAXIMUM_COUNT.GetValueOrDefault().ToString().PadLeft(8, '0'),
                        decimal.Round(terminalAcquirer.CANCEL_DAILY_MAXIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        terminalAcquirer.CANCEL_DAILY_MAXIMUM_COUNT.GetValueOrDefault().ToString().PadLeft(8, '0'),
                        decimal.Round(terminalAcquirer.RETURN_MINIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        decimal.Round(terminalAcquirer.RETURN_MAXIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        terminalAcquirer.RETURN_MAXIMUM_COUNT.GetValueOrDefault().ToString().PadLeft(8, '0'),
                        decimal.Round(terminalAcquirer.RETURN_DAILY_MAXIMUM_AMOUNT.GetValueOrDefault(), 2, MidpointRounding.AwayFromZero).ToString().Replace(".", "").Replace(",", "").PadLeft(12, '0'),
                        terminalAcquirer.RETURN_DAILY_MAXIMUM_COUNT.GetValueOrDefault().ToString().PadLeft(8, '0')
                        );

                    vTerm.AcquirerIdTermIdExtendedDataLen = Encode.Utility.Pack(vTerm.AcquirerIdTermIdExtendedData).Count();
                    vTerms.Add(vTerm);
                }

                return vTerms;
            }

            return null;
        }

        private List<byte> GetByteList(List<VTerm> vTerms)
        {
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            if (vTerms == null)
                return null;

            List<byte> dataArray = new List<byte>
            {
                (byte) vTerms.Count
            };

            foreach (var vTerm in vTerms)
            {
                dataArray.AddRange(Encode.Utility.Pack(vTerm.AcquirerId));
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.AcquirerName).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.AcquirerName));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.AcquirerTermId));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.AcquirerMerchantNo));
                dataArray.Add(vTerm.BrandShare);
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.AcquirerShortName).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.AcquirerShortName));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.ReceiptCode));
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.MerchantSlipName).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.MerchantSlipName));
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.MerchantSlipAddress).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.MerchantSlipAddress));
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.MerchantCity).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.MerchantCity));
                dataArray.AddRange(Encode.Utility.Pack(vTerm.MerchantPhone.Replace(" ", "").PadRight(20, 'F'))); //dataArray.AddRange(Encode.GetAsciiBytes(vTerm.MerchantPhone));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.MCC));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.TCC));
                dataArray.AddRange(Encode.Utility.Pack(vTerm.TerminalSupportPhone.Replace(" ", "").PadRight(20, 'F'))); //dataArray.AddRange(Encode.GetAsciiBytes(vTerm.TerminalSupportPhone));
                dataArray.AddRange(Encode.Utility.Pack(vTerm.TerminalAutorisationPhone.Replace(" ", "").PadRight(20, 'F'))); //dataArray.AddRange(Encode.GetAsciiBytes(vTerm.TerminalAutorisationPhone));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.SSN));
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.TaxNumber));
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.TaxOffice).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.TaxOffice));
                dataArray.Add((byte)vTerm.RFU);
                dataArray.AddRange(vTerm.DoktorPosKdvOrani);
                dataArray.AddRange(vTerm.DoktorPosStopajOrani);
                dataArray.AddRange(vTerm.OfflineSurchargeOrani);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.DefaultCurrency));
                dataArray.Add(vTerm.Permission1);
                dataArray.Add(vTerm.Permission2);
                dataArray.Add(vTerm.Permission3);
                dataArray.Add(vTerm.Permission4);
                dataArray.Add(vTerm.Permission5);
                dataArray.Add(vTerm.Permission6);
                dataArray.Add(vTerm.Permission7);
                dataArray.Add(vTerm.Permission8);
                dataArray.Add(vTerm.Permission9);
                dataArray.Add(vTerm.Permission10);
                dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)vTerm.AcquirerIdTermIdExtendedDataLen).Reverse() : BitConverter.GetBytes((byte)vTerm.AcquirerIdTermIdExtendedDataLen));
                dataArray.AddRange(Encode.Utility.Pack(vTerm.AcquirerIdTermIdExtendedData));
                dataArray.Add((byte)Encode.Utility.GetUTF8Bytes(vTerm.PostCode).Length);
                dataArray.AddRange(Encode.Utility.GetUTF8Bytes(vTerm.PostCode));
            }

            return dataArray;
        }

        private VTermBase GetVTermBase(int terminalId)
        {
            var vTermBase = new VTermBase();

            TERMINAL terminal;
            using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
            {
                terminal = unitOfWork.TerminalRepository.Find(terminalId);
            }

            if (terminal != null)
            {
                vTermBase.RFU = "3132333435363738";
                vTermBase.BatchNo = string.IsNullOrEmpty(terminal.BAT) ? "000000" : terminal.BAT.PadLeft(6, '0');
                vTermBase.Stan = string.IsNullOrEmpty(terminal.STAN) ? "000000" : terminal.STAN.PadLeft(6, '0');

                #region TAG 01

                vTermBase.GeneralExtendedData = string.Format("010002{0}{1}", terminal.MAXIMUM_NUMBER_OF_TRIES_SENT.GetValueOrDefault().ToString().PadLeft(2, '0'), terminal.DELIVERY_TRIAL_PERIOD.GetValueOrDefault().ToString().PadLeft(2, '0'));

                #endregion

                #region TAG 02

                vTermBase.GeneralExtendedData += string.Format("020001{0}", terminal.SUBMISSION_PERIOD.GetValueOrDefault().ToString().PadLeft(2, '0'));

                #endregion

                #region TAG 03

                string tempDataForTag03=String.Empty;
                // Options data bozulduğu için kapatıldı. Kullanılmayan bir alan. Kapattık.
                //terminal.CONTACT_STATISTICS_STATUS.GetValueOrDefault().ToString().PadLeft(2, '0') + terminal.MAXIMUM_CONTACT_STATISTICS_INFORMATION_ACCUMULATION.GetValueOrDefault().ToString().PadLeft(4, '0');

                IEnumerable<PermissionDataModel> permissionDatas = new List<PermissionDataModel>();

                using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
                {
                    permissionDatas = unitOfWork.PermissionDataRepository.GetPermissionDataByObjectTypeAndObjectId((int)Enums.ObjectType.Terminal, terminalId);
                }

                if (permissionDatas.Any())
                {
                    var permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 1);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.Utility.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";

                    permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 2);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.Utility.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";

                    permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 3);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.Utility.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";

                    permissionData = permissionDatas.FirstOrDefault(r => r.DISPLAYORDER == 4);
                    if (permissionData != null)
                        tempDataForTag03 += Encode.Utility.ByteArrayToHexString(permissionData.VALUE, false);
                    else
                        tempDataForTag03 += "00";
                }
                else
                    tempDataForTag03 += "00000000";

                if (!string.IsNullOrEmpty(tempDataForTag03))
                {
                    vTermBase.GeneralExtendedData += "03";
                    vTermBase.GeneralExtendedData += Encode.Utility.Pack(tempDataForTag03).Count().ToString().PadLeft(4, '0');
                    vTermBase.GeneralExtendedData += tempDataForTag03;
                }

                #endregion

                #region TAG 04
                //TODO:  Aşağıdaki çözüm geçicidir. 

                CONSTANT constant;

                using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
                {
                    constant = unitOfWork.ConstantRepository.Find(terminal.STATUS);
                }

                if (constant != null)
                {
                    vTermBase.GeneralExtendedData += string.Format("040001{0}", constant.DISPLAYORDER.GetValueOrDefault().ToString("X2"));
                }
                #endregion

                // 5-6 tagları dökümanda kullanılıyor (boş)

                #region  TAG 07

                CONTACTINFO contactInfoTerminal;
                using (IUnitOfWork unitOfWork = new UnitOfWork.UnitOfWork())
                {
                    contactInfoTerminal = unitOfWork.ContactInfoRepository.Find(terminalId, (int)Enums.ObjectType.Terminal);
                }

                if (contactInfoTerminal != null && !string.IsNullOrEmpty(contactInfoTerminal.EMAIL))
                    vTermBase.GeneralExtendedData += string.Format("07{0}{1}", (contactInfoTerminal.EMAIL.Length).ToString("X2").PadLeft(4, '0'), Encode.Utility.ByteArrayToHexString(Encode.Utility.GetUTF8Bytes(contactInfoTerminal.EMAIL), false));

                #endregion

                #region TAG 08
                // TAG 08 will be sent to the terminal if its status is only Setup.
                if (terminal.STATUS == (int)Enums.Flag.SETUP)
                {
                    string tempDataForTag08 = string.Empty;

                    if (!string.IsNullOrEmpty(terminal.ADMIN_PASSWORD))
                        tempDataForTag08 += "01" + Cipher.Utility.Decrypt<TripleDESCryptoServiceProvider>(terminal.ADMIN_PASSWORD, ApplicationSettings.Instance.EncryptionPassword, ApplicationSettings.Instance.EncryptionSalt).PadRight(12, 'F');
                    else
                        tempDataForTag08 += "01FFFFFFFFFFFF";

                    if (!string.IsNullOrEmpty(terminal.PASSWORD_1))
                        tempDataForTag08 += "02" + Cipher.Utility.Decrypt<TripleDESCryptoServiceProvider>(terminal.PASSWORD_1, ApplicationSettings.Instance.EncryptionPassword, ApplicationSettings.Instance.EncryptionSalt).PadRight(12, 'F');
                    else
                        tempDataForTag08 += "02FFFFFFFFFFFF";

                    if (!string.IsNullOrEmpty(terminal.PASSWORD_2))
                        tempDataForTag08 += "03" + Cipher.Utility.Decrypt<TripleDESCryptoServiceProvider>(terminal.PASSWORD_2, ApplicationSettings.Instance.EncryptionPassword, ApplicationSettings.Instance.EncryptionSalt).PadRight(12, 'F');
                    else
                        tempDataForTag08 += "03FFFFFFFFFFFF";

                    if (!string.IsNullOrEmpty(terminal.PASSWORD_3))
                        tempDataForTag08 += "FF" + Cipher.Utility.Decrypt<TripleDESCryptoServiceProvider>(terminal.PASSWORD_3, ApplicationSettings.Instance.EncryptionPassword, ApplicationSettings.Instance.EncryptionSalt).PadRight(12, 'F');
                    else
                        tempDataForTag08 += "FFFFFFFFFFFFFF";

                    if (!string.IsNullOrEmpty(tempDataForTag08))
                    {
                        vTermBase.GeneralExtendedData += "08";
                        vTermBase.GeneralExtendedData += (tempDataForTag08.Count() / 2).ToString("X2").PadLeft(4, '0');
                        vTermBase.GeneralExtendedData += tempDataForTag08;
                    }
                }
                #endregion

                vTermBase.GeneralExtendedDataLen = Encode.Utility.Pack(vTermBase.GeneralExtendedData).Count();
            }

            return vTermBase;
        }

        private List<byte> GetByteListForVTermBase(ParameterTableHeader parameterTableHeader, VTermBase vTermBase)
        {
            int vTermLen = 0;
            // ASCII = Encode.GetAsciiBytes
            // Binary = (byte)
            // BCD  = Encode.Pack

            if (vTermBase == null)
                return null;

            List<byte> dataArray = new List<byte>();

            dataArray.AddRange(Encode.Utility.Pack(parameterTableHeader.ParameterTableType));
            dataArray.Add(parameterTableHeader.Action);
            dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)parameterTableHeader.TableNameLen).Reverse() : BitConverter.GetBytes((byte)parameterTableHeader.TableNameLen));
            dataArray.AddRange(Encode.Utility.GetUTF8Bytes(parameterTableHeader.TableName));
            dataArray.AddRange(Encode.Utility.Pack(parameterTableHeader.Version));
            vTermLen = 8 + 3 + 3 + 2 + vTermBase.GeneralExtendedDataLen + parameterTableHeader.DataLen;
            dataArray.AddRange(Encode.Utility.Pack(vTermLen.ToString("x8")));
            dataArray.AddRange(Encode.Utility.Pack(vTermBase.RFU));
            dataArray.AddRange(Encode.Utility.Pack(vTermBase.BatchNo));
            dataArray.AddRange(Encode.Utility.Pack(vTermBase.Stan));
            dataArray.AddRange(BitConverter.IsLittleEndian ? BitConverter.GetBytes((byte)vTermBase.GeneralExtendedDataLen).Reverse() : BitConverter.GetBytes((byte)vTermBase.GeneralExtendedDataLen));
            dataArray.AddRange(Encode.Utility.Pack(vTermBase.GeneralExtendedData));

            return dataArray;
        }

        private ParameterTableHeader GetParameterTableHeader()
        {
            return new ParameterTableHeader
            {
                ParameterTableType = ParameterTableTypes.VTERM.Value,
                Action = 0x00,
                TableNameLen = ParameterTableTypes.VTERM.Name.Length,
                TableName = ParameterTableTypes.VTERM.Name,
                Version = ParameterTableTypes.VTERM.Version
            };
        }
    }
}