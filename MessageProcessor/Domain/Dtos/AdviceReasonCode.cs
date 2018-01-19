using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class AdviceReasonCode : IDisposable
    {
        public AdviceReasonCodeOwner AdviceCodeOwner;
        public AdviceReasonCodes AdviceCode;

        public override string ToString()
        {
            return string.Format("{0}{1}",
                AdviceCodeOwner.GetHashCode(),
                AdviceCode.GetHashCode()
                );
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public enum AdviceReasonCodeOwner
    {
        NotAnAdvice = 0,
        TerminalAdvice = 1,
        AcquirerAdvice = 2,
        StarSwitchAdvice = 3
    }

    public enum AdviceReasonCodes
    {
        NotAnAdvice = 0,
        TimedOutRequestMessage = 1,
        IssuerNotAvailable = 2,
        IssuerSignedOff = 3,
        WithinBusinessAgreement = 4,
        PosAlternateAuthorization = 5,
        PosMerchantAuthorization = 6,
        PosSwitchAuthorizedUnderFloorLimit = 7,
        EncryptionKeyNotEstablished = 8
    }
}