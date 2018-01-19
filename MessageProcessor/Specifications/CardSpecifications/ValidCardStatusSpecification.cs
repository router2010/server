using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.CardSpecifications
{
    public class ValidCardStatusSpecification : ISpecification<CardDataDto>
    {
        #region Constructor(s)
        public ValidCardStatusSpecification()
        {
        }
        #endregion

        #region Public Method(s)
        public bool IsSatisfiedBy(CardDataDto entity)
        {
            return entity.Card.STATUS == (int)CardStatus.ACTIVE ;
        }
        #endregion  
    }
}
