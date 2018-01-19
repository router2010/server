using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class PosEntryMode : IDisposable
    {
        public string PosEntryModeFirst;
        public PinEntryMode PinEntryModeSecond;

        public override string ToString()
        {
            return string.Format("{0}{1}", PosEntryModeFirst, PinEntryModeSecond.GetHashCode());
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public enum PinEntryMode
    {
        Unspecified = 0,
        PinEntryCapability = 1,
        NoPinEntryCapability = 2,
        PinPadInoperative = 6,
        TerminalHasPinEntryCapabilityPinPadOutOfService = 8,
        PinVerifiedByTerminalDevice = 9
    }
}