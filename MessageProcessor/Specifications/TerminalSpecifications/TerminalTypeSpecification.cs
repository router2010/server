using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.TerminalSpecifications
{
    public class TerminalTypeSpecification : ISpecification<NationalPointOfService>
    {
        #region Constructor(s)
        public TerminalTypeSpecification()
        {
        }
        #endregion

        #region Public Method(s)
        public bool IsSatisfiedBy(NationalPointOfService nationalPointOfService)
        {
            if (nationalPointOfService == null)
                return false;

            if (nationalPointOfService.TerminalType == null)
                return false;

            switch (nationalPointOfService.TerminalType)
            {
                case TerminalType.PosTerminal:
                case TerminalType.AtmTerminal:
                case TerminalType.InternetTerminal:
                case TerminalType.FuelMachine:
                case TerminalType.Vending:
                    return true;
                default:
                    return false;
            }
        }
        #endregion  
    }
}
