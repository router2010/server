using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Helper;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public class Tlv : IDisposable
    {
        private List<TlvObject> _elementPool;

        private readonly TlvObject parent = null;

        private List<string> _knownTags;

        public Tlv()
        {
            _elementPool = new List<TlvObject>();
        }

        public int NbOfObjects
        {
            get { return _elementPool.Count; }
        }

        public List<TlvObject> ObjectList
        {
            get { return _elementPool; }
            set { _elementPool = value; }
        }

        public List<string> KnownTags
        {
            set { _knownTags = value; }
        }

        public void ParseTlv(byte[] encodedTlv)
        {
            _ParseTlv(encodedTlv);
        }

        private int _ParseTlv(byte[] encodedTlv)
        {
            string tlvTag;
            int tlvLen;
            byte[] tlvData;

            byte[] tlvTagBytes;
            int TagSize = 1;
            int LenSize = 2; //int LenSize;

            
            tlvTagBytes = new byte[TagSize];
            Array.Copy(encodedTlv, 0, tlvTagBytes, 0, TagSize);
            tlvTag = TlvHelper.ToHexStr(tlvTagBytes, 0, TagSize);
            int tlvLenOffset = TagSize;

            byte[] bLen = encodedTlv.Skip(TagSize).Take(LenSize).Reverse().ToArray();
            tlvLen = BitConverter.ToInt16(bLen, 0);

            tlvData = new byte[tlvLen];
            Array.Copy(encodedTlv, TagSize + LenSize, tlvData, 0, tlvLen);
            TlvObject newObj = new TlvObject(tlvTag, tlvData);
            newObj.Parent = parent;
            if (newObj.Parent != null)
                newObj.Parent.ChildList.Add(newObj);
            _elementPool.Add(newObj);

            while (encodedTlv.Length > (TagSize + LenSize + tlvLen))
            {
                _ParseTlv(encodedTlv.Skip(TagSize + LenSize + tlvLen).ToArray());
                break;
            }
            
            return TagSize + LenSize + tlvData.Length;
        }

        public void ParseEmv(byte[] encodedTlv)
        {
            _ParseEmv(encodedTlv);
        }

        private int _ParseEmv(byte[] encodedTlv)
        {
            string tlvTag;
            int tlvLen;
            byte[] tlvData;

            byte[] tlvTagBytes;
            int TagSize = 1;
            int LenSize;

            if ((encodedTlv[0] & 0x1F) == 0x1F)
            {
                TagSize++;
                for (int idx = 1; idx < encodedTlv.Length; ++idx)
                {
                    if ((encodedTlv[idx] & 0x80) == 0x80)
                        TagSize++;
                    else break;
                }
            }

            tlvTagBytes = new byte[TagSize];
            Array.Copy(encodedTlv, 0, tlvTagBytes, 0, TagSize);
            tlvTag = TlvHelper.ToHexStr(tlvTagBytes, 0, TagSize);
            int tlvLenOffset = TagSize;

            if (encodedTlv[TagSize] < 128)
            {
                LenSize = 1;
                tlvLen = encodedTlv[TagSize];
            }
            else
            {
                LenSize = 1 + (0x7F & encodedTlv[tlvLenOffset]);
                byte[] lenTmp = new byte[4];

                int ofsetLenBytes = TagSize + 1;
                int nbLenBytes = LenSize - 1;

                if (nbLenBytes > 4) // 4 bytes is quite enaugh
                    throw new MessageParsingException("MinLength error in TLV package");

                for (int j = 0; j < nbLenBytes; ++j)
                    lenTmp[nbLenBytes - j - 1] = encodedTlv[ofsetLenBytes + j];

                tlvLen = BitConverter.ToInt32(lenTmp, 0);
            }

            tlvData = new byte[tlvLen];
            Array.Copy(encodedTlv, TagSize + LenSize, tlvData, 0, tlvLen);
            TlvObject newObj = new TlvObject(tlvTag, tlvData);
            newObj.Parent = parent;
            if (newObj.Parent != null)
                newObj.Parent.ChildList.Add(newObj);
            _elementPool.Add(newObj);

            while (encodedTlv.Length > TagSize + LenSize + tlvLen)
            {
                _ParseEmv(encodedTlv.Skip(TagSize + LenSize + tlvLen).ToArray());
                break;
            } 

            return TagSize + LenSize + tlvData.Length;
        }

        public void AddTlvObject(TlvObject tlvObj)
        {
            if (tlvObj == null)
                return;

            _elementPool.Add(tlvObj);
        }

        public TlvObject GetFirstObject(string tag)
        {
            return ObjectList.FirstOrDefault(obj => obj.TagStr.Equals(tag));
        }

        public TlvObject GetObjectAt(int index)
        {
            if (index >= _elementPool.Count)
                return null;

            return _elementPool.ElementAt(index);
        }

        public List<TlvObject> GetObjectList(string tag)
        {
            return _elementPool.Where(tlvItem => tlvItem.TagStr.Equals(tag)).ToList();
        }

        private bool IsTagKnown(string tag)
        {
            if (_knownTags == null)
                return true;

            if (_knownTags.Contains(tag))
                return true;

            return false;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}