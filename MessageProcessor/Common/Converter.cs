using System;
using System.Globalization;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper.TLV;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public static class Converter
    {
        public static object SetObjectValue(Type propertyType, object value, PropertyFieldAttribute attribute)
        {
            if (value == null)
                return null;

            if (propertyType == typeof(string))
            {
                return value.ToString();
            }
            else if (propertyType == typeof(int) || propertyType == typeof(int?))
            {
                return int.Parse(value.ToString());
            }
            else if (propertyType == typeof(long) || propertyType == typeof(long?))
            {
                return long.Parse(value.ToString());
            }
            else if (propertyType == typeof(decimal) || propertyType == typeof(decimal?))
            {
                if (attribute.Format != Enums.FieldStringFormat.Null)
                    return SetDecimalValue(decimal.Parse(value.ToString()), attribute.Format);
                else
                    return decimal.Parse(value.ToString()) / 100;
            }
            else if (propertyType == typeof(byte) || propertyType == typeof(byte?))
            {
                if (propertyType == typeof(byte))
                {
                    byte bytes = (byte)value;
                    return bytes;
                }
                else
                {
                    byte? bytes = (byte?)value;
                    return bytes;
                }
            }
            else if (propertyType == typeof(byte[]) || propertyType == typeof(byte?[]))
            {
                if (propertyType == typeof(byte[]))
                {
                    byte[] bytes = value as byte[];
                    return bytes;
                }
                else
                {
                    byte?[] bytes = (byte?[])value;
                    return bytes;
                }
            }
            else if (propertyType == typeof(DateTime) || propertyType == typeof(DateTime?))
            {
                if (attribute.Format != Enums.FieldStringFormat.Null)
                    return SetDateTimeValue(value.ToString(), attribute.Format);
                else
                    return Convert.ToDateTime(value.ToString());
            }
            else if (propertyType == typeof(DeviceDetail))
            {
                Type type = value.GetType();
                DeviceDetail deviceDetail = new DeviceDetail();
                if (type == typeof(string))
                {
                    string val = value.ToString();
                    if (!string.IsNullOrEmpty(val) && val.Length == 40)
                    {
                        deviceDetail.SerialNo = val.Substring(0, 12);
                        deviceDetail.RFU = val.Substring(12, 4);
                        deviceDetail.VendorCode = val.Substring(16, 3);
                        deviceDetail.TermType = val.Substring(19, 3);
                        deviceDetail.ApplicationVersion = val.Substring(22, 4);
                        deviceDetail.OSVersion = val.Substring(26, 4);
                        deviceDetail.DefaultAcquirerId = val.Substring(30, 4);
                        deviceDetail.RFU_2 = val.Substring(34, 6);
                    }
                }
                else if (type == typeof(DeviceDetail))
                    deviceDetail = value as DeviceDetail;

                return deviceDetail;
            }
            else if (propertyType == typeof(TLV))
            {
                Type type = value.GetType();
                TLV additionalPrivateData = new TLV();
                if (type == typeof(byte[]))
                {
                    additionalPrivateData.ParseTlv((byte[])value);
                }
                else if (type == typeof(TLV))
                    additionalPrivateData = value as TLV;

                return additionalPrivateData;
            }
            return value;
        }

        private static DateTime SetDateTimeValue(string value, Enums.FieldStringFormat format)
        {
            DateTime dt = new DateTime();
            switch (format)
            {
                //Format: MMDDhhmmss
                //Mevcut yıla göre ayarlanmıştır.
                case Enums.FieldStringFormat.TransactionDateTime:
                    {
                        if (value == new DateTime().ToString(CultureInfo.InvariantCulture))
                            return dt;
                        dt = new DateTime(DateTime.Now.Year, Convert.ToInt32(value.Substring(0, 2)), Convert.ToInt32(value.Substring(2, 2)), Convert.ToInt32(value.Substring(4, 2)), Convert.ToInt32(value.Substring(6, 2)), Convert.ToInt32(value.Substring(8, 2)));
                        return dt;
                    }
                //Format: MMDD
                //Mevcut yıla göre ayarlanmıştır.
                case Enums.FieldStringFormat.MMDD:
                    {
                        if (value == new DateTime().ToString(CultureInfo.InvariantCulture))
                            return dt;
                        dt = new DateTime(DateTime.Now.Year, Convert.ToInt32(value.Substring(0, 2)), Convert.ToInt32(value.Substring(2, 2)));
                        return dt;
                    }
                //Format: YYMM
                //İlgili ayın son güne göre ayarlanmıştır.
                case Enums.FieldStringFormat.YYMM:
                    {
                        if (value == new DateTime().ToString(CultureInfo.InvariantCulture))
                            return dt;
                        int year = Convert.ToInt32(string.Format("{0}{1}", DateTime.Now.Year.ToString().Substring(0, 2), value.Substring(0, 2)));
                        int month = Convert.ToInt32(value.Substring(2, 2));
                        int lastDayOfTheMonth;

                        if (month < 12)
                            lastDayOfTheMonth = new DateTime(year, month + 1, 1).AddDays(-1).Day;
                        else
                            lastDayOfTheMonth = new DateTime(year + 1, 1, 1).AddDays(-1).Day;

                        dt = new DateTime(year, month, lastDayOfTheMonth);
                        return dt;
                    }
            }
            return dt;
        }

        private static decimal SetDecimalValue(decimal value, Enums.FieldStringFormat format)
        {
            switch (format)
            {
                //Format: aBBBBBBB 
                case Enums.FieldStringFormat.aBBBBBBB:
                    {
                        string[] valueArray = value.ToString(CultureInfo.InvariantCulture).Split(',');
                        if (valueArray.Length == 2)
                            return Convert.ToDecimal(string.Format("{0}{1}{2}", valueArray[1].Length, valueArray[0], valueArray[1]));
                        else
                            return 0;
                        //return Convert.ToDecimal(string.Format("{0}{1}{2}", valueArray[0].Length, valueArray[0], valueArray[0]));
                    }
            }
            return value;
        }

        public static object GetObjectValue(Type propertyType, object value, PropertyFieldAttribute attribute)
        {
            if (value == null)
                return null;

            if (propertyType == typeof(decimal) || propertyType == typeof(decimal?))
            {
                value = (int)(decimal.Parse(value.ToString()) * 100);
                if (attribute.Format != Enums.FieldStringFormat.Null)
                    return GetDecimalValue(decimal.Parse(value.ToString()), attribute);
            }
            if (propertyType == typeof(string) || propertyType == typeof(int) || propertyType == typeof(int?) || propertyType == typeof(long) ||
                propertyType == typeof(long?) || propertyType == typeof(decimal) || propertyType == typeof(decimal?))
            {
                return value.ToString();
                #region PAD LEFT
                //string val = value.ToString();
                //if (attribute.MinLength == val.Length || attribute.MaxLength == val.Length)
                //    return value.ToString();
                //else if (val.Length < attribute.MinLength)
                //{
                //    val = val.PadLeft(attribute.MinLength, '0');
                //    return val;
                //}
                #endregion
            }
            else if (propertyType == typeof(byte[]))
            {
                return value as byte[];
            }
            else if (propertyType == typeof(DateTime) || propertyType == typeof(DateTime?))
            {
                if (attribute.Format != Enums.FieldStringFormat.Null)
                    return GetDateTimeValue(Convert.ToDateTime(value), attribute);
                else
                    return value.ToString();
            }
            else if (propertyType == typeof(DeviceDetail))
            {
                return value.ToString();
            }
            else if (propertyType == typeof(TLV))
            {
                var obj = (TLV)value;
                return obj.getTLVBytes();
                //if (obj.rawByteTLVData == null)
                //    return null;
                //else
                //    return (obj.rawByteTLVData);
            }
            return value;
        }

        private static string GetDecimalValue(decimal value, PropertyFieldAttribute attribute)
        {
            switch (attribute.Format)
            {
                //Format: aBBBBBBB 
                case Enums.FieldStringFormat.aBBBBBBB:
                    {
                        string[] valueArray = value.ToString(CultureInfo.InvariantCulture).Split(',');
                        if (valueArray.Length == 2)
                            return string.Format("{0}{1}{2}", valueArray[1].Length, valueArray[0], valueArray[1]);
                        else
                            return "0";
                        #region PAD RIGHT

                        // string val = string.Format("{0}{1}{2}", valueArray[1].Length, valueArray[0], valueArray[1]);
                        //if (attribute.MinLength == val.Length || attribute.MaxLength == val.Length)
                        //    return value.ToString();
                        //else if (val.Length < attribute.MinLength)
                        //    return val.PadRight(attribute.MinLength - val.Length);
                        //return val;

                        #endregion
                    }
            }
            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static string GetDateTimeValue(DateTime value, PropertyFieldAttribute attribute)
        {
            switch (attribute.Format)
            {
                //Format: MMDDhhmmss
                case Enums.FieldStringFormat.TransactionDateTime:
                    return string.Format("{0}{1}{2}{3}{4}", value.Month.ToString().PadLeft(2, '0'), value.Day.ToString().PadLeft(2, '0'), value.Hour.ToString().PadLeft(2, '0'), value.Minute.ToString().PadLeft(2, '0'), value.Second.ToString().PadLeft(2, '0'));
                //Format: MMDD
                case Enums.FieldStringFormat.MMDD:
                    return string.Format("{0}{1}", value.Month.ToString().PadLeft(2, '0'), value.Day.ToString().PadLeft(2, '0'));
                //Format: YYMM
                case Enums.FieldStringFormat.YYMM:
                    return string.Format("{0}{1}", value.Year.ToString().Substring(2, 2).PadLeft(2, '0'), value.Month.ToString("").PadLeft(2, '0'));
            }
            return String.Empty;
        }
    }
}