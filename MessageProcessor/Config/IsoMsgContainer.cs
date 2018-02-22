using System;
using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Config
{
    [Serializable]
    public struct Iso8583Field
    {
        public byte Number;
        public Enums.FieldFormat Format;
        public Enums.PropertyType PropertyType;
        public uint Length;
        public uint MaxLength;
        public object Value;
        public string Description;
        public bool IsUsable;
        public bool IsSupported;
    }

    [Serializable]
    public struct TpduStruct
    {
        public byte Id;
        public ushort Destination;
        public ushort Originator;
    }

    [Serializable]
    public struct MtiStruct
    {
        public Enums.IsoVersion Version;
        public Enums.IsoClass Class;
        public Enums.IsoFunction Function;
        public Enums.IsoOrigin Origin;

        public override string ToString()
        {
            string mtiStr;
            try
            {
                mtiStr = ((byte)Version).ToString("D1") + ((byte)Class).ToString("D1") + ((byte)Function).ToString("D1") + ((byte)Origin).ToString("D1");
            }
            catch (System.Exception ex)
            {
                throw new System.Exception("MTI parsing error in MtiStruct", ex);
            }
            return (mtiStr);
        }
    }

    [Serializable]
    public struct SubHeaderStruct
    {
        public byte EncryptionIndicator;
        public byte VendorID;
        public string SerialNumber;
        public string RFU;
        public string MTI;
        public string ProcessingCode;
    }

    [Serializable]
    public struct IsoMsgContainer
    {
        public TpduStruct Tpdu;
        public MtiStruct Mti;
        public SubHeaderStruct Subheader;
        public List<Iso8583Field> Fields;
        public byte HostID;
        //public string _MTI;
        public string TerminalIp;

        public string RequestHexMessage { get; set; }

        public string ResponseHexMessage { get; set; }

        public Iso8583Field? this[byte index]
        {
            get
            {
                foreach (Iso8583Field tempField in Fields)
                {
                    if (tempField.Number == index)
                    {
                        return tempField;
                    }
                }
                return null;
            }
            set
            {
                byte i;

                for (i = 0; i < Fields.Count; i++)
                {
                    if (Fields[i].Number == index)
                    {
                        if (value != null) Fields[i] = (Iso8583Field)value;
                        break;
                    }
                }
            }
        }

        public void Sort()
        {
            for (byte j = 0; j < Fields.Count - 1; j++)
            {
                byte smallField = Fields[j].Number;
                byte fieldIndex = j;
                for (byte i = (byte)(j + 1); i < Fields.Count; i++)
                {
                    if (Fields[i].Number < smallField)
                    {
                        smallField = Fields[i].Number;
                        fieldIndex = i;
                    }
                }
                if (fieldIndex != j)
                {
                    Iso8583Field tempField = Fields[j];
                    Fields[j] = Fields[fieldIndex];
                    Fields[fieldIndex] = tempField;
                }
            }
        }
    }
}