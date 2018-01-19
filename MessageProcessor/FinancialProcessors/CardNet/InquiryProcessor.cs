using System;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.MessageModel;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class InquiryProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private InquiryResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;

        public InquiryProcessor()
        {
            _processorModel = new ProcessorModel();
            _response = new InquiryResponse();
            _validationErrorModel = new ValidationErrorModel();

            _commonReflection = new CommonReflection();
            _validateRequestMessage = new ValidateRequestMessage();
        }

        public ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION authorization, CardDataDto cardData)
        {
            if (baseRequestModel == null)
                throw new NullReferenceException("baseRequestModel");

            if (authorization == null)
                throw new NullReferenceException("authorization");

            if (cardData == null)
                throw new NullReferenceException("cardData");

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new InquiryRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    authorization.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

            authorization.REDEEM_BONUS = 0;
            authorization.CARD_PRODUCT_BONUS = 0;
            authorization.MERCHANT_BONUS = 0;
            authorization.AWARD_BONUS = 0;
            authorization.CARDPRODUCT_MERCHANT_CONTRIBUTION = 0;
            authorization.CARDTYPE_PERMISSION_MERCHANT_CONTRIBUTION = 0;
            authorization.TOTAL_MERCHANT_CONTRIBUTION = 0;
            authorization.BONUS_BALANCE = cardData.Financialinfo.NETBONUS;
            authorization.CARDTYPE_BONUS_TYPE = cardData.Cardproduct.BONUSRATE_TYPE;
            authorization.CARDTYPE_BONUS_RATE = cardData.Cardproduct.BONUSRATE;
            authorization.MERCHANT_BONUS_TYPE = cardData.MerchantCardtypePermission.BONUSRATE_TYPE;
            authorization.MERCHANT_BONUS_RATE = cardData.MerchantCardtypePermission.ADDITIONALBONUSRATE;

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            return _processorModel;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}