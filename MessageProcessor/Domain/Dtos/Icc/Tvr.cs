using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos.Icc
{
    public class Tvr : IDisposable
    {
        //Byte 1
        /// <summary>
        /// ICC CDAFAIL
        /// </summary>
        public bool CdaFailed { get; set; }

        /// <summary>
        /// ICC DDAFAIL
        /// </summary>
        public bool DdaFailed { get; set; }
        public bool CardAppearsOnTerminalExceptionFile { get; set; }
        public bool IccDataMissing { get; set; }

        /// <summary>
        /// ICC SDAFAIL
        /// </summary>
        public bool SdaFailed { get; set; }

        /// <summary>
        /// ICC OFFLINEPINPERFORMED
        /// </summary>
        public bool OfflineDataAuthenticationWasNotPerformed { get; set; }


        //Byte 2
        public bool RequestedServiceNotAllowedForCardProduct { get; set; }
        public bool ApplicationNotYetEffective { get; set; }

        /// <summary>
        /// ICC EXPIREDAPP
        /// </summary>
        public bool ExpiredApplication { get; set; }

        /// <summary>
        /// ICC VERFAIL
        /// </summary>
        public bool IccAndTerminalHaveDifferentApplicationVersions { get; set; }


        //Byte 3
        public bool OnlinePinEntered { get; set; }

        /// <summary>
        /// ICC PINBAYPASS
        /// </summary>
        public bool PinEntryRequiredPiNpadPresentButPinWasNotEntered { get; set; }
        public bool PinEntryRequiredAndPiNpadNotPresentOrNotWorking { get; set; }


        /// <summary>
        /// ICC PTLEXCEED
        /// </summary>
        public bool PinTryLimitExceeded { get; set; }
        public bool UnrecognisedCvm { get; set; }
        public bool CardholderVerificationWasNotSuccessful { get; set; }


        //Byte 4
        /// <summary>
        /// ICC_MFORCEDONLINE
        /// </summary>
        public bool MerchantForcedTransactionOnline { get; set; }
        public bool TransactionSelectedRandomlyForOnlineProcessing { get; set; }
        public bool UpperConsecutiveOfflineLimitExceeded { get; set; }
        public bool LowerConsecutiveOfflineLimitExceeded { get; set; }

        /// <summary>
        /// ICC FLEXCEED
        /// </summary>
        public bool TransactionExceedsFloorLimit { get; set; }


        //Byte 5
        public bool ScriptProcessingFailedAfterFinalGenerateAc { get; set; }
        public bool ScriptProcessingFailedBeforeFinalGenerateAc { get; set; }
        public bool IssuerAuthenticationFailed { get; set; }
        public bool DefaultTdolUsed { get; set; }

        public string OrgTvr { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public override string ToString()
        {
            return OrgTvr;
        }
    }
}