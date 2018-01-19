using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.CardSpecifications
{
    public class ValidCardExpiryDateSpecification : ISpecification<CardDataDto>
    {
        #region Constructor(s)
        public ValidCardExpiryDateSpecification()
        {
        }
        #endregion

        #region Public Method(s)
        public bool IsSatisfiedBy(CardDataDto entity)
        {
            return entity.Card.EXPIRYDATE.Date >= DateTime.Now.Date;
        }
        #endregion  
    }
}
