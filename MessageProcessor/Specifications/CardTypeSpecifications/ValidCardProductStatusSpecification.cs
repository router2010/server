using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.CardTypeSpecifications
{
    public class ValidCardProductStatusSpecification : ISpecification<CardDataDto>
    {
        #region Constructor(s)
        public ValidCardProductStatusSpecification()
        {
        }
        #endregion

        #region Public Method(s)
        public bool IsSatisfiedBy(CardDataDto entity)
        {
            return entity.Cardproduct.STATUS == (int)CARDTYPESTATUS.ACTIVE;
        }
        #endregion  
    }
}