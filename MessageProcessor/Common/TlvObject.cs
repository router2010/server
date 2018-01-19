using System;
using System.Collections.Generic;
using System.Text;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public class TlvObject : IDisposable
    {
        private string tagStr;

        private int tagWidth;

        private int mLen;

        private int lenWidth;

        private byte[] lenBytes;

        private byte[] mValue;

        private TlvObject parent = null;

        private List<TlvObject> childList;

        public TlvObject()
        {
            childList = new List<TlvObject>();
        }

        public TlvObject Parent
        {
            get { return parent; }
            set { parent = value; }
        }

        public List<TlvObject> ChildList
        {
            get { return childList; }
            set { childList = value; }
        }

        public string TagStr
        {
            get { return tagStr; }
        }

        public string LengthStr
        {
            get { return TlvHelper.ToHexStr(lenBytes, 0, lenBytes.Length); }
        }

        public string ValueStr
        {
            get { return TlvHelper.ToHexStr(mValue, 0, mValue.Length); }
        }

        public byte[] Tag
        {
            get { return TlvHelper.HexToByteArray(tagStr); }
        }

        public byte[] Length
        {
            get { return lenBytes; }
        }

        public byte[] Value
        {
            get { return mValue; }
        }

        public int LengthInt
        {
            get { return mLen; }
        }

        public TlvObject(string tag)
        {
            if ((tag.Length % 2) != 0)
                throw new MessageParsingException(string.Format("Error in Tag (length) Tag:{0} MinLength:{1}", tag, tag.Length));

            tagWidth = tag.Length / 2;
            tagStr = tag;
            mLen = 0;
            mValue = new byte[0];
            SetLengthBytes();

            this.parent = null;
        }

        public TlvObject(string tag, byte[] value)
        {
            if ((tag.Length % 2) != 0)
                throw new MessageParsingException(string.Format("Error in Tag (length) Tag:{0} MinLength:{1}", tag, tag.Length));

            tagWidth = tag.Length / 2;

            tagStr = tag;
            mLen = value.Length;
            mValue = value;
            SetLengthBytes();

            this.parent = null;
        }

        public TlvObject(string tag, string strVal)
        {
            if ((tag.Length % 2) != 0)
                throw new MessageParsingException(string.Format("Error in Tag (length) Tag:{0} MinLength:{1}", tag,
                    tag.Length));

            if ((strVal.Length % 2) != 0)
                throw new MessageParsingException(string.Format("Error in Value (length) Tag:{0} MinLength:{1}", tag,
                    tag.Length));

            tagWidth = tag.Length / 2;

            tagStr = tag;
            mLen = strVal.Length / 2;
            mValue = TlvHelper.HexToByteArray(strVal);

            SetLengthBytes();

            this.parent = null;
        }

        public void SetValue(byte[] value)
        {
            mLen = value.Length;
            mValue = new byte[mLen];
            Array.Copy(value, 0, mValue, 0, mLen);

            SetLengthBytes();
        }

        public void SetValue(string value)
        {
            mLen = value.Length / 2;
            mValue = TlvHelper.HexToByteArray(value);
            SetLengthBytes();
        }

        public void AddChildObject(TlvObject obj)
        {
            mValue = TlvHelper.BufferConcat(mValue, obj.ToByteArray());
            mLen = mValue.Length;
            SetLengthBytes();
            obj.parent = this;
            this.childList.Add(obj);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(string.Format("TAG:{0}  LEN:{1} {2}", tagStr, mLen,
                TlvHelper.ToHexStr(" DATA:", mValue, mValue.Length)));
            if (this.parent != null)
                sb.Append(string.Format(" Parent:{0}", this.parent.TagStr));
            else
                sb.Append(" Parent: ROOT");
            sb.Append(" Children:");

            if (this.childList.Count == 0)
                sb.Append("N/A");

            foreach (TlvObject obj in this.childList)
                sb.Append(string.Format("{0} ", obj.tagStr));

            return sb.ToString();
        }

        public byte[] ToByteArray()
        {

            byte[] length;

            if (mLen < 128)
            {
                length = new byte[1];
                length[0] = (byte)mLen;
                lenWidth = 1;
            }
            else if (mLen < 256)
            {
                length = new byte[2];
                length[0] = 0x81;
                length[1] = (byte)mLen;
                lenWidth = 2;
            }
            else
            {
                length = new byte[3];
                length[0] = 0x82;
                length[1] = (byte)(mLen / 256);
                length[2] = (byte)(mLen % 256);
                lenWidth = 3;
            }

            byte[] ret = new byte[tagWidth + mValue.Length + lenWidth];

            Array.Copy(TlvHelper.HexToByteArray(tagStr), 0, ret, 0, tagWidth);
            Array.Copy(length, 0, ret, tagWidth, lenWidth);

            if (this.mValue != null)
                Array.Copy(mValue, 0, ret, tagWidth + lenWidth, mValue.Length);

            return ret;
        }

        private void SetLengthBytes()
        {
            if (mLen < 128)
            {
                lenBytes = new byte[1];
                lenBytes[0] = (byte)mLen;
                lenWidth = 1;
            }
            else if (mLen < 256)
            {
                lenBytes = new byte[2];
                lenBytes[0] = 0x81;
                lenBytes[0] = (byte)mLen;
                lenWidth = 2;
            }
            else
            {
                lenBytes = new byte[3];
                lenBytes[0] = 0x82;
                lenBytes[1] = (byte)(mLen / 256);
                lenBytes[2] = (byte)(mLen % 256);
                lenWidth = 3;
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}