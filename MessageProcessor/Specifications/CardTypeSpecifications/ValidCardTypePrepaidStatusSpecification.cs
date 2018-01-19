using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.CardTypeSpecifications
{
    public class ValidCardTypePrepaidStatusSpecification : ISpecification<CardDataDto>
    {
        #region Constructor(s)
        public ValidCardTypePrepaidStatusSpecification()
        {
        }
        #endregion

        #region Public Method(s)
        public bool IsSatisfiedBy(CardDataDto entity)
        {
            return entity.Cardproduct.PREPAIDACTIVE == (int)CARDTYPEPREPAID.ACTIVE;
        }
        #endregion  
    }
}