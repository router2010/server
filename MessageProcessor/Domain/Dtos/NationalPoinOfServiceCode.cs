using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class NationalPointOfService 
    {
        /// <summary>
        /// Position 1
        /// </summary>
        public TerminalOperation TerminalOperation;

        /// <summary>
        /// Position 2
        /// </summary>
        public CustomerOperation CustomerOperation;

        /// <summary>
        /// Position 3
        /// </summary>
        public OnOffPremise OnOffPremise;

        /// <summary>
        /// Position 4
        /// </summary>
        public CardholderPresence CardholderPresence;

        /// <summary>
        /// Position 5
        /// </summary>
        public CardPresence CardPresence;

        /// <summary>
        /// Position 6
        /// </summary>
        public DeviceCardRetention DeviceCardRetention;

        /// <summary>
        /// Position 7
        /// </summary>
        public TransactionDisposition TransactionDisposition;

        /// <summary>
        /// Position 8
        /// </summary>
        public SecurityCondition SecurityCondition;

        /// <summary>
        /// Position 9-10
        /// </summary>
        public string TerminalType;

        /// <summary>
        /// Position 11
        /// </summary>
        public string TerminalInputCapability;

        //public string OriginalMessage { get; set; }

        public override string ToString()
        {
            return string.Concat((int)TerminalOperation, (int)CustomerOperation, (int)OnOffPremise, (int)CardholderPresence, (int)CardPresence, (int)DeviceCardRetention, (int)TransactionDisposition, (int)SecurityCondition, TerminalType, TerminalInputCapability);
        } 
    }
}