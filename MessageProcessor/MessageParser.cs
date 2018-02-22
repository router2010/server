using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service
{
    public static class MessageParser
    {
        public static IsoMsgContainer ParseReceiveMessage(byte[] reqMessageBytes)
        {
            IsoMsgContainer isoMsgContainer = new IsoMsgContainer { Fields = new List<Iso8583Field>() };
           

            int offset = 0;
            byte[] tempArray = new byte[12];

            if (reqMessageBytes == null)
            {
                throw new System.Exception("Empty message");
            }

            if (reqMessageBytes.Length == 0)
            {
                throw new System.Exception("Empty message");
            }

            if (reqMessageBytes.Length < 25) //  header  +  sub header len = 25
            {
                throw new System.Exception("Incomplete message");
            }

            isoMsgContainer.HostID = reqMessageBytes[offset];

            offset++;

            int SubheaderLen = reqMessageBytes[offset];

            offset++;

            isoMsgContainer.Subheader.EncryptionIndicator = reqMessageBytes[offset];

            offset++;

            isoMsgContainer.Subheader.VendorID = reqMessageBytes[offset];

            offset++;

            Array.Copy(reqMessageBytes, offset, tempArray, 0, 12);
            isoMsgContainer.Subheader.SerialNumber = Encoding.ASCII.GetString(tempArray);

            offset += 12 + 4;  // Serial Number Length + 4 byte RFU


            Array.Resize(ref tempArray, 2);
            Array.Copy(reqMessageBytes, offset, tempArray, 0, 2);
            //isoMsgContainer._MTI = MessageParserHelper.ByteArrayToHexString(tempArray, false);

            long tempLong;
            byte tempByte = (byte)Math.DivRem(tempArray[0], 16, out tempLong);
            isoMsgContainer.Mti.Version = (Enums.IsoVersion)tempByte;
            isoMsgContainer.Mti.Class = (Enums.IsoClass)tempLong;

            //Only Authorization, Financial and Reversal Operations are accepted
            if (isoMsgContainer.Mti.Class != Enums.IsoClass.Network)
            {
                throw new System.Exception(string.Format("Invalid MTI Class: {0}", isoMsgContainer.Mti.Class));
            }

            tempByte = (byte)Math.DivRem(tempArray[1], 16, out tempLong);
            isoMsgContainer.Mti.Function = (Enums.IsoFunction)tempByte;

            isoMsgContainer.Subheader.MTI = MessageParserHelper.ByteArrayToHexString(tempArray, false);  // Şimdilik hem subheader, hem diğer MTI bilgisini aynı şekilde dolduruyoruz. Birini sileceğiz

            offset += 2;

            Array.Resize(ref tempArray, 3);
            Array.Copy(reqMessageBytes, offset, tempArray, 0, 3);
            isoMsgContainer.Subheader.ProcessingCode = MessageParserHelper.ByteArrayToHexString(tempArray, false);

            if (isoMsgContainer.Subheader.ProcessingCode != "900000" && isoMsgContainer.Subheader.ProcessingCode != "900001")
            {
                throw new System.Exception(string.Format("Invalid Processing Code : {0}", isoMsgContainer.Subheader.ProcessingCode));
            }

            offset += 3 + 2;  // +2 byte MTI




            byte[] bitmapBytes = new byte[8];
            Array.Copy(reqMessageBytes, offset, bitmapBytes, 0, 8);
            BitArray tempBitArray = new BitArray(bitmapBytes);
            BitArray bitmap = MessageParserHelper.ReverseBitArray(ref tempBitArray);
            List<int> fieldList = new List<int>();
            offset += 8;
            if (bitmap[0]) //second bitmap is added to message, Caution: only primary and secondary bitmaps are supported!
            {
                if (reqMessageBytes.Length < offset)
                {
                    throw new System.Exception("Incomplete message (Bitmap 2)");
                }
                Array.Resize(ref bitmapBytes, 16);
                Array.Copy(reqMessageBytes, 2, bitmapBytes, 0, 16);
                tempBitArray = new BitArray(bitmapBytes);
                bitmap = MessageParserHelper.ReverseBitArray(ref tempBitArray);

                offset += 8;
            }
            ushort i = 1;
            foreach (bool bitmapField in bitmap)
            {
                if (bitmapField)
                {
                    if (IsoMessageHelper.Iso8583StaticFields.All(t => t.Number != i))
                    {
                        //TODO: Add Log Message {not supported field ignore it and continue}
                        //throw new MessageParsingException(string.Format("Unsupported Field:{0}", i));
                        i++;
                        continue;
                    }
                    fieldList.Add(i);
                }
                i++;
            }

            foreach (var fieldNumber in fieldList)
            {
                Iso8583Field tempField = IsoMessageHelper.Iso8583StaticFields.First(t => t.Number == fieldNumber);

                tempField.Value = GetFieldValue(tempField.PropertyType, tempField.Format, ref offset, tempField.MaxLength, reqMessageBytes);

                isoMsgContainer.Fields.Add(tempField);
            }
            isoMsgContainer.RequestHexMessage = MessageParserHelper.ByteArrayToHexString(reqMessageBytes, false);

            return isoMsgContainer;
        }

        public static byte[] ParseSendMessage(Object response, ref IsoMsgContainer isoMsgContainer)
        {
            List<PropertyInfo> fieldInfos = (from member in response.GetType().GetProperties() select member).ToList();
            List<byte> HeaderAndData = new List<byte>();
            List<int> sortedFieldList;
            object propertyFieldValue;
            isoMsgContainer.Sort();

            byte[] resMessageBytes = new byte[5120];


            // Prepare Header

            string RFU = "0000";

            HeaderAndData.Add(isoMsgContainer.HostID);
            HeaderAndData.Add((byte)0x17); // Subheader Length  Default Length : decimal 23
            HeaderAndData.Add(isoMsgContainer.Subheader.EncryptionIndicator); // Encryption Indicator - 0 = Clear Msg
            HeaderAndData.Add(isoMsgContainer.Subheader.VendorID);
            HeaderAndData.AddRange(Encoding.ASCII.GetBytes(isoMsgContainer.Subheader.SerialNumber));
            HeaderAndData.AddRange(Encoding.ASCII.GetBytes(RFU));
            HeaderAndData.Add((byte)((byte)isoMsgContainer.Mti.Version * 16 + (byte)isoMsgContainer.Mti.Class));
            HeaderAndData.Add((byte)((byte)(isoMsgContainer.Mti.Function + 1) * 16 + (byte)isoMsgContainer.Mti.Origin));
            HeaderAndData.AddRange(Encode.Pack("900001"));  // Dinamik olacak ? 

            //Prepare MTI
            resMessageBytes[0] = (byte)((byte)isoMsgContainer.Mti.Version * 16 + (byte)isoMsgContainer.Mti.Class);
            resMessageBytes[1] = (byte)((byte)(isoMsgContainer.Mti.Function + 1) * 16 + (byte)isoMsgContainer.Mti.Origin);

            int offset = 2;

            //Prepare Message Fields
            Dictionary<int, object> fieldValues = new Dictionary<int, object>();
            foreach (PropertyInfo fieldInfo in fieldInfos)
            {
                PropertyInfo property = response.GetType().GetProperty(fieldInfo.Name);
                PropertyFieldAttribute attribute = fieldInfo.GetCustomAttributes(true).FirstOrDefault() as PropertyFieldAttribute;
                if (property != null && attribute != null)
                {
                    propertyFieldValue = fieldInfo.GetValue(response);
                    if (attribute.Condition == Enums.PropertyCondition.Mandatory && (propertyFieldValue != null && !object.Equals(propertyFieldValue, GetDefaultValue(property.PropertyType))))
                    {
                        fieldValues.Add(attribute.Seq, Converter.GetObjectValue(property.PropertyType, propertyFieldValue, attribute));
                    }
                    if ((attribute.Condition == Enums.PropertyCondition.Conditional || attribute.Condition == Enums.PropertyCondition.Optional) && (propertyFieldValue != null && !object.Equals(propertyFieldValue, GetDefaultValue(property.PropertyType))))
                    {
                        var value = Converter.GetObjectValue(property.PropertyType, propertyFieldValue, attribute);
                        if (value != null)
                            fieldValues.Add(attribute.Seq, value);
                    }
                }
            }

            //Prepare Bitmap
            byte[] bitmap = GetBitMap(fieldValues, out sortedFieldList);
            Array.Copy(bitmap, 0, resMessageBytes, offset, bitmap.Length);

            offset += bitmap.Length;

            foreach (var item in sortedFieldList)
            {
                //add to message
                propertyFieldValue = fieldValues[item];

                byte[] propertyFieldByteValue = GetFieldValue(propertyFieldValue, IsoMessageHelper.Iso8583StaticFields.Single(r => r.Number == item));

                Array.Copy(propertyFieldByteValue, 0, resMessageBytes, offset, propertyFieldByteValue.Length);

                offset += propertyFieldByteValue.Length;
            }

            Array.Resize(ref resMessageBytes, offset);
            HeaderAndData.AddRange(resMessageBytes);
            isoMsgContainer.ResponseHexMessage = MessageParserHelper.ByteArrayToHexString(HeaderAndData.ToArray(), false);

            return HeaderAndData.ToArray();
        }
        private static object GetDefaultValue(Type t)
        {
            if (t.IsValueType)
                return Activator.CreateInstance(t);

            return null;
        }
        private static byte[] GetFieldValue(object value, Iso8583Field baseIso8583Field)
        {
            byte[] fieldValue = null;
            int fieldByteLength = (int)Math.Round((decimal)baseIso8583Field.MaxLength / 2, MidpointRounding.AwayFromZero);
            byte[] variableFieldMsgLength = new byte[1];
            int fieldLength;
            byte[] _fieldValue;

            if (baseIso8583Field.PropertyType == Enums.PropertyType.LLLV && baseIso8583Field.MaxLength <= 255)
                baseIso8583Field.PropertyType = Enums.PropertyType.LLV;

            switch (baseIso8583Field.PropertyType)
            {
                case Enums.PropertyType.AN:
                case Enums.PropertyType.ANS:
                case Enums.PropertyType.NS:

                    value = value.ToString().PadLeft((int)(baseIso8583Field.MaxLength - value.ToString().Length), ' ');
                    Array.Resize(ref fieldValue, value.ToString().Length);
                    fieldValue = Encoding.Default.GetBytes(value.ToString());
                    break;
                case Enums.PropertyType.Byte:
                    //Array.Resize(ref fieldValue, fieldByteLength);
                    //fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, (int)isoField.MaxLength));
                    Array.Resize(ref fieldValue, fieldByteLength);
                    byte[] t = (byte[])value;
                    fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ByteArrayToHexString(t, false));
                    break;

                case Enums.PropertyType.NP:
                    Array.Resize(ref fieldValue, fieldByteLength);
                    fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, (int)baseIso8583Field.MaxLength));
                    break;

                case Enums.PropertyType.X:
                    fieldByteLength = (int)baseIso8583Field.MaxLength + 1;
                    Array.Resize(ref fieldValue, fieldByteLength);
                    if (int.Parse(value.ToString()) < 0)
                    {
                        value = value.ToString().Substring(1, value.ToString().Length - 1);
                        byte[] currencySign = { 0x44 };
                        Array.Copy(currencySign, 0, fieldValue, 0, 1);
                        byte[] val = Encoding.Default.GetBytes(MessageParserHelper.ArrangeOddValue(value, (int)baseIso8583Field.MaxLength)); //MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, (int)baseIso8583Field.MaxLength));
                        Array.Copy(val, 0, fieldValue, 1, val.Length);
                    }
                    else
                    {
                        value = value.ToString().Substring(1, value.ToString().Length - 1);
                        byte[] currencySign = { 0x43 };
                        Array.Copy(currencySign, 0, fieldValue, 0, 1);
                        byte[] val = Encoding.Default.GetBytes(MessageParserHelper.ArrangeOddValue(value, (int)baseIso8583Field.MaxLength)); //MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, (int)baseIso8583Field.MaxLength));
                        Array.Copy(val, 0, fieldValue, 1, val.Length);
                    }

                    break;

                case Enums.PropertyType.LLV:
                    fieldLength = value.ToString().Length;

                    if (baseIso8583Field.Format == Enums.FieldFormat.Numeric)
                    {
                        fieldByteLength = (int)Math.Round((decimal)fieldLength / 2, MidpointRounding.AwayFromZero);
                        variableFieldMsgLength[0] = (byte)fieldLength;
                        Array.Resize(ref fieldValue, fieldByteLength + 1);
                        Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 1);
                        _fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, 1));
                        Array.Copy(_fieldValue, 0, fieldValue, 1, fieldByteLength);
                    }
                    else if (baseIso8583Field.Format == Enums.FieldFormat.Byte)
                    {
                        _fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, 1));
                        fieldByteLength = _fieldValue.Length;
                        variableFieldMsgLength[0] = (byte)fieldByteLength; //MessageParserHelper.HexStr2ByteArray((fieldLength.ToString("X2")))[0];
                        Array.Resize(ref fieldValue, fieldByteLength + 1);
                        Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 1);
                        Array.Copy(_fieldValue, 0, fieldValue, 1, fieldByteLength);
                    }
                    else
                    {
                        variableFieldMsgLength[0] = (byte)fieldLength;
                        Array.Resize(ref fieldValue, fieldLength + 1);
                        Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 1);
                        _fieldValue = Encoding.Default.GetBytes(value.ToString());
                        Array.Copy(_fieldValue, 0, fieldValue, 1, fieldLength);
                    }
                    break;

                case Enums.PropertyType.LLLV:

                    Array.Resize(ref variableFieldMsgLength, 2);
                    fieldLength = value.ToString().Length;
                    //variableFieldMsgLength = MessageParserHelper.HexStr2ByteArray(fieldLength.ToString().PadLeft(4, '0'));
                    variableFieldMsgLength = MessageParserHelper.HexStringToByteArray(fieldLength.ToString("X4"), false);
                    //MessageParserHelper.HexStringToByteArray(fieldLength.ToString().PadLeft(4, '0'),false);

                    if (baseIso8583Field.Format == Enums.FieldFormat.Numeric)
                    {
                        fieldByteLength = (int)Math.Round((decimal)fieldLength / 2, MidpointRounding.AwayFromZero);
                        Array.Resize(ref fieldValue, fieldByteLength + 2);
                        Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 2);

                        _fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, 0));
                        Array.Copy(_fieldValue, 0, fieldValue, 2, fieldByteLength);
                        //Array.Resize(ref fieldValue, fieldByteLength + 2);
                        //Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 2);

                        //fieldByteLength = (int)Math.Round((decimal)fieldLength / 2, MidpointRounding.AwayFromZero);
                        //_fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, 0));
                        //Array.Copy(_fieldValue, 0, fieldValue, 2, fieldByteLength);
                    }
                    else if (baseIso8583Field.Format == Enums.FieldFormat.Byte)
                    {
                        _fieldValue = MessageParserHelper.HexStr2ByteArray(MessageParserHelper.ArrangeOddValue(value, 0));
                        fieldByteLength = _fieldValue.Length;
                        Array.Resize(ref fieldValue, fieldByteLength + 2);
                        Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 2);
                        Array.Copy(_fieldValue, 0, fieldValue, 2, fieldByteLength);
                    }
                    else
                    {
                        Array.Resize(ref fieldValue, fieldLength + 2);
                        _fieldValue = Encoding.Default.GetBytes(value.ToString());
                        //variableFieldMsgLength = MessageParserHelper.HexStr2ByteArray(_fieldValue.Length.ToString().PadLeft(4, '0'));
                        variableFieldMsgLength = MessageParserHelper.HexStringToByteArray(_fieldValue.Length.ToString("X4"), false);
                        Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 2);
                        Array.Copy(_fieldValue, 0, fieldValue, 2, fieldLength);
                        //Array.Resize(ref fieldValue, fieldLength + 2);
                        //Array.Copy(variableFieldMsgLength, 0, fieldValue, 0, 2);

                        //_fieldValue = Encoding.Default.GetBytes(value.ToString());
                        //Array.Copy(_fieldValue, 0, fieldValue, 2, fieldLength);
                    }
                    break;
            }

            return fieldValue;
        }
        private static byte[] GetBitMap(Dictionary<int, object> fieldValues, out List<int> sortedFieldList)
        {
            int maxFieldNumber = 0;
            byte[] bitmap = new byte[8];
            bool hasSecondaryBitMap = false;
            BitArray primaryBitArray = new BitArray(64);
            BitArray secondaryBitArray = new BitArray(64);
            sortedFieldList = new List<int>();

            foreach (var item in fieldValues)
            {
                var fieldId = item.Key;
                sortedFieldList.Add(fieldId);

                if (fieldId > maxFieldNumber)
                    maxFieldNumber = fieldId;
            }
            sortedFieldList.Sort();

            int i = 0;
            primaryBitArray[0] = false;
            for (int j = 1; j <= 127; j++)
            {
                if (j <= 63)
                {
                    if (sortedFieldList.Contains(j + 1))
                    {
                        primaryBitArray[j] = true;
                    }
                    else
                    {
                        primaryBitArray[j] = false;
                    }
                }
                else
                {
                    if (sortedFieldList.Contains(j + 1))
                    {
                        hasSecondaryBitMap = true;
                        primaryBitArray[0] = true;

                        secondaryBitArray[i] = true;
                    }
                    else
                    {
                        secondaryBitArray[i] = false;
                    }
                    i++;
                }
            }

            if (hasSecondaryBitMap)
                Array.Resize(ref bitmap, 16);

            BitArray tempPrimaryBitmap = MessageParserHelper.ReverseBitArray(ref primaryBitArray);
            tempPrimaryBitmap.CopyTo(bitmap, 0);

            if (hasSecondaryBitMap)
            {
                tempPrimaryBitmap = MessageParserHelper.ReverseBitArray(ref secondaryBitArray);
                tempPrimaryBitmap.CopyTo(bitmap, 8);
            }

            return bitmap;
        }
        private static object GetFieldValue(Enums.PropertyType propertyType, Enums.FieldFormat fieldFormat, ref int offset, uint fieldMaxLength, byte[] message)
        {
            object fieldValue = null;
            ushort fieldByteLength = (ushort)Math.Round((decimal)fieldMaxLength / 2, MidpointRounding.AwayFromZero);
            byte[] fieldByte = new byte[fieldByteLength];
            byte[] variableFieldMsgLength = new byte[1];
            byte[] variableFieldMsgLength2 = new byte[2];
            byte[] currencySign = new byte[1];
            int dataLenght;

            if (propertyType == Enums.PropertyType.LLLV && fieldMaxLength <= 255)
                propertyType = Enums.PropertyType.LLV;

            switch (propertyType)
            {
                case Enums.PropertyType.AN:
                case Enums.PropertyType.ANS:
                case Enums.PropertyType.NS:
                    fieldByteLength = (ushort)fieldMaxLength;
                    fieldValue = Encoding.Default.GetString(message, offset, fieldByteLength);
                    offset += fieldByteLength;
                    break;
                case Enums.PropertyType.Byte:
                    Array.Resize(ref fieldByte, (int)fieldMaxLength);
                    Array.Copy(message, offset, fieldByte, 0, fieldMaxLength);
                    fieldValue = fieldByte;
                    offset += (int)fieldMaxLength;
                    break;

                case Enums.PropertyType.NP:
                    Array.Copy(message, offset, fieldByte, 0, fieldByteLength);
                    fieldValue = MessageParserHelper.HexToString(ref fieldByte, 0, fieldByteLength, false);

                    if ((fieldMaxLength % 2) != 0)
                        fieldValue = fieldValue.ToString().Substring(1, fieldValue.ToString().Length - 1);

                    offset += fieldByteLength;
                    break;

                case Enums.PropertyType.X:
                    Array.Copy(message, offset, currencySign, 0, 1);
                    offset += 1;
                    fieldByteLength = (ushort)fieldMaxLength;
                    //Array.Copy(message, offset, fieldByte, 0, fieldByteLength);
                    //fieldValue = MessageParserHelper.HexToString(ref fieldByte, 0, fieldByteLength, false);
                    fieldValue = Encoding.Default.GetString(message, offset, fieldByteLength);
                    if (Encoding.Default.GetString(currencySign) == "D")
                        fieldValue = string.Format("-{0}", fieldValue);

                    offset += fieldByteLength;

                    break;

                case Enums.PropertyType.LLV:
                    Array.Copy(message, offset, variableFieldMsgLength, 0, 1);
                    dataLenght = int.Parse(variableFieldMsgLength[0].ToString());
                    //dataLenght = int.Parse((variableFieldMsgLength[0] >> 4 & 0x0F).ToString() + (variableFieldMsgLength[0] & 0x0F).ToString());

                    if (fieldFormat == Enums.FieldFormat.Numeric)
                    {
                        fieldByteLength = (ushort)Math.Round((decimal)dataLenght / 2, MidpointRounding.AwayFromZero);
                        Array.Resize(ref fieldByte, fieldByteLength);
                        Array.Copy(message, offset + 1, fieldByte, 0, fieldByteLength);

                        fieldValue = MessageParserHelper.ByteArrayToHexString(fieldByte, false);

                        offset += fieldByteLength + 1;
                    }
                    else if (fieldFormat == Enums.FieldFormat.Byte)
                    {
                        Array.Resize(ref fieldByte, dataLenght);
                        Array.Copy(message, offset + 1, fieldByte, 0, dataLenght);

                        fieldValue = fieldByte;

                        offset += dataLenght + 1;
                    }
                    else if (fieldFormat == Enums.FieldFormat.NumericSpecial || fieldFormat == Enums.FieldFormat.AlphaNumeric || fieldFormat == Enums.FieldFormat.AlphaNumericSpecial)
                    {
                        Array.Resize(ref fieldByte, dataLenght);
                        Array.Copy(message, offset + 1, fieldByte, 0, dataLenght);

                        fieldValue = Encoding.Default.GetString(message, offset + 1, dataLenght);

                        offset += dataLenght + 1;
                    }

                    break;

                case Enums.PropertyType.LLLV:
                    Array.Resize(ref variableFieldMsgLength, 2);
                    Array.Copy(message, offset, variableFieldMsgLength, 0, 2);
                    /*     if (BitConverter.IsLittleEndian)
                             Array.Reverse(variableFieldMsgLength);

                         dataLenght = BitConverter.ToInt16(variableFieldMsgLength, 0);
                         */
                    dataLenght = Int32.Parse(MessageParserHelper.ByteArrayToHexString(variableFieldMsgLength, false));
                    Array.Resize(ref fieldByte, dataLenght);
                    Array.Copy(message, offset + 2, fieldByte, 0, dataLenght);

                    if (fieldFormat == Enums.FieldFormat.Numeric)
                    {
                        fieldValue = MessageParserHelper.HexToString(ref fieldByte, 0, (ushort)(dataLenght * 2), false);
                    }
                    else if (fieldFormat == Enums.FieldFormat.NumericSpecial || fieldFormat == Enums.FieldFormat.AlphaNumericSpecial || fieldFormat == Enums.FieldFormat.AlphaNumeric)
                    {
                        fieldValue = Encoding.Default.GetString(message, offset + 2, dataLenght);
                    }
                    else if (fieldFormat == Enums.FieldFormat.Byte)
                    {
                        fieldValue = fieldByte;
                    }

                    offset += dataLenght + 2;

                    break;
            }

            return fieldValue;
        }

        #region TEST

        public static byte[] ParseSendMessageTEST(ref IsoMsgContainer isoMsgContainer)
        {
            object propertyFieldValue;
            isoMsgContainer.Sort();

            byte[] resMessageBytes = new byte[5120];

            //Prepare MTI
            resMessageBytes[0] = (byte)(((byte)isoMsgContainer.Mti.Version * 16) + (byte)isoMsgContainer.Mti.Class);
            resMessageBytes[1] = (byte)(((byte)isoMsgContainer.Mti.Function * 16) + (byte)isoMsgContainer.Mti.Origin);
            int offset = 2;

            //Prepare Bitmap
            byte[] bitmap = GetBitMapTEST(isoMsgContainer);
            Array.Copy(bitmap, 0, resMessageBytes, offset, bitmap.Length);

            offset += bitmap.Length;

            //Prepare Message Fields
            foreach (var isoField in isoMsgContainer.Fields)
            {
                if (isoField.Value != null)
                {
                    //add to message
                    propertyFieldValue = isoField.Value;

                    byte[] _propertyFieldByteValue = GetFieldValue(propertyFieldValue, IsoMessageHelper.Iso8583StaticFields.Single(r => r.Number == isoField.Number));

                    Array.Copy(_propertyFieldByteValue, 0, resMessageBytes, offset, _propertyFieldByteValue.Length);

                    offset += _propertyFieldByteValue.Length;
                }
            }

            Array.Resize(ref resMessageBytes, offset);

            isoMsgContainer.RequestHexMessage = MessageParserHelper.ByteArrayToHexString(resMessageBytes, false);

            return resMessageBytes;
        }

        private static byte[] GetBitMapTEST(IsoMsgContainer isoMsgContainer)
        {
            byte[] bitmap = new byte[8];
            bool hasSecondaryBitMap = false;
            BitArray primaryBitArray = new BitArray(64);
            BitArray secondaryBitArray = new BitArray(64);

            isoMsgContainer.Sort();

            int i = 0;
            primaryBitArray[0] = false;
            for (int j = 1; j <= 127; j++)
            {
                if (j <= 63)
                {
                    if (isoMsgContainer.Fields.Any(t => t.Number == j + 1))
                    {
                        primaryBitArray[j] = true;
                    }
                    else
                    {
                        primaryBitArray[j] = false;
                    }
                }
                else
                {
                    hasSecondaryBitMap = true;
                    primaryBitArray[0] = true;

                    if (isoMsgContainer.Fields.Any(t => t.Number == j + 1))
                    {
                        secondaryBitArray[i] = true;
                    }
                    else
                    {
                        secondaryBitArray[i] = false;
                    }
                    i++;
                }
            }

            if (hasSecondaryBitMap)
                Array.Resize(ref bitmap, 16);

            BitArray tempPrimaryBitmap = MessageParserHelper.ReverseBitArray(ref primaryBitArray);
            tempPrimaryBitmap.CopyTo(bitmap, 0);

            if (hasSecondaryBitMap)
            {
                tempPrimaryBitmap = MessageParserHelper.ReverseBitArray(ref secondaryBitArray);
                tempPrimaryBitmap.CopyTo(bitmap, 8);
            }

            return bitmap;
        }

        #endregion
    }
}