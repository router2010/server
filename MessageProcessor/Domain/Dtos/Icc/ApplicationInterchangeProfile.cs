using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc
{
    public class ApplicationInterchangeProfile : IDisposable
    {

        //Byte 1
        public bool CdaSupported { get; set; }
        public bool IssuerAuthenticationIsSupported { get; set; }
        public bool TerminalRiskManagementIsToBePerformed { get; set; }
        public bool CardholderVerificationIsSupported { get; set; }
        public bool DdaSupported { get; set; }
        public bool SdaSupported { get; set; }
        //Byte 2
        public bool RfuByTheEmvContactlessSpecifications { get; set; }

        public string OrgAppInterchangeProfile { get; set; }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public override string ToString()
        {
            return OrgAppInterchangeProfile;
        }
    }
}