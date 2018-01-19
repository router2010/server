using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc
{
    public class TerminalCapability : IDisposable
    {
        //Byte 1
        public bool IcWithContacts { get; set; }
        public bool MagneticStripe { get; set; }
        public bool ManualKeyEntry { get; set; }


        //Byte 2
        public bool NoCvmRequired { get; set; }
        public bool EncipheredPiNforOfflineVerification { get; set; }
        public bool SignaturePaper { get; set; }
        public bool EncipheredPiNforOnlineVerification { get; set; }
        public bool PlaintextPiNforIccVerification { get; set; }


        //Byte 3
        public bool CardCapture { get; set; }


        public string OrgTerminalCapabilities { get; set; }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public override string ToString()
        {
            return OrgTerminalCapabilities;
        }
    }
}