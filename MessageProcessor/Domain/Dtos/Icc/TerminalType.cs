using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc
{
    public class TerminalType :IDisposable
    {
        public TerminalTypeIcc TerminalTypeValue { get; set; }

        public string OrgTerminalType { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public override string ToString()
        {
            return OrgTerminalType;
        }
    }

    public enum TerminalTypeIcc : byte
    {
        OnlineOnly_Attended_FinancialInstitution = 0x11,
        OfflineWithOnlineCapability_Attended_FinancialInstitution = 0x12,
        OfflineOnly_Attended_FinancialInstitution = 0x13,
        OnlineOnly_Attended_Merchant = 0x21,
        OfflineWithOnlineCapability_Attended_Merchant = 0x22,
        OfflineOnly_Attended_Merchant = 0x23,
        OnlineOnly_Unattended_FinancialInstitution = 0x14,
        OfflineWithOnlineCapability_Unattended_FinancialInstitution = 0x15,
        OfflineOnly_Unattended_FinancialInstitution = 0x16,
        OnlineOnly_Unattended_Merchant = 0x24,
        OfflineWithOnlineCapability_Unattended_Merchant = 0x25,
        OfflineOnly_Unattended_Merchant = 0x26,
        OnlineOnly_Unattended_Cardholder = 0x34,
        OfflineWithOnlineCapability_Unattended_Cardholder = 0x35,
        OfflineOnly_Unattended_Cardholder = 0x36
    }
}