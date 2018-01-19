using System;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Exception.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Helper;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Hsm.HsmOperations;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Model.MessageModel;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Star.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class PinChangeProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private PinChangeResponse _response;
        private ValidationErrorModel _validationErrorModel;

        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;
        public decimal TotalFeeAmount { get; set; }

        public PinChangeProcessor()
        {
            _response = new PinChangeResponse();
            _processorModel = new ProcessorModel();
            _validationErrorModel = new ValidationErrorModel();

            _commonReflection = new CommonReflection();
            _validateRequestMessage = new ValidateRequestMessage();
        }

        public ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION transaction, CardDataDto cardData)
        {
            string pinScript = string.Empty;
            if (baseRequestModel == null)
                throw new NullReferenceException("baseRequestModel");

            if (transaction == null)
                throw new NullReferenceException("transaction");

            if (cardData == null)
                throw new NullReferenceException("cardData");

            _processorModel.AuthorizationStarne = CheckAuthorization(baseRequestModel, cardData);

            if (_processorModel.AuthorizationStarne != null) // TODO: If transaction is repeated return previous ISO Message to Main Processor.
                return _processorModel;

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new PinChangeRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                ErrorModel errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    transaction.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    ServiceEntityResponse<MERCHANT_CATEGORY_CODE> serviceEntityResponse = unitOfWork.MerchantCategoryCodesRepository.GetMerchantCategoryCodesByCategoryCode(baseRequestModel.MerchantType);
                    if (serviceEntityResponse.ResponseCode != ResponseCodesInternal.SUCCESSFUL)
                        transaction.INTERNAL_RESPONSE_CODE = serviceEntityResponse.ResponseCode;
                }
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (baseRequestModel.TransactionAmount > 0)
                    transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.INVALID_AMOUNT;
            }

            if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                if (baseRequestModel.PosEntryMode.PosEntryModeFirst == PosServiceEntryMode.EmvChipTransaction)
                {
                    var hsmOperations = new HsmOperations();
                    // var serviceEntityResponseForArqcGenerationAndGenerateSecureMessage = hsmOperations.ArqcVerificationAndGenerateSecureMessage(_request.IccData, CardData, newPinBlock.NewPinBlock/*new pin block*/); /*Eğer arpc dönülmeyecek sadece arqc kontrolu yapılacaksa bu kullanılacak*/
                    var serviceEntityResponseGenerateSecureMessage = hsmOperations.GenerateSecureMessage(baseRequestModel.IccData, cardData);
                    if (serviceEntityResponseGenerateSecureMessage.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    {
                        using (var unitOfWork = new UnitOfWork())
                        {
                            //var servicePrimitiveResponseForPinChange = unitOfWork.TransactionRepository.PinChange(CardData, newPinBlock.NewPinBlock.GetBytesArrayinUtf8());
                            var serviceEntityResponseForPinChange = unitOfWork.TransactionRepository.PinChangeWithCurrentPinBlock(MessageParserHelper.ByteArrayToHexString(baseRequestModel.PinData, false).GetBytesArrayinUtf8(), cardData, baseRequestModel.IccData.SecondaryPinBlock.GetBytesArrayinUtf8() /*new pin block*/);

                            if (serviceEntityResponseForPinChange.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                            {
                                _processorModel.Card = serviceEntityResponseForPinChange.EntityData;
                            }
                            else
                            {
                                transaction.INTERNAL_RESPONSE_CODE = serviceEntityResponseForPinChange.ResponseCode;
                            }
                        }
                        if (transaction.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            pinScript = serviceEntityResponseGenerateSecureMessage.EntityData.PinScript;
                        }
                    }
                    else
                    {
                        transaction.INTERNAL_RESPONSE_CODE = serviceEntityResponseGenerateSecureMessage.ResponseCode;
                    }
                }
                else
                {
                    // NewPinBlockRequest newPinBlock = new NewPinBlockRequest(MessageParserHelper.GetParsedFieldValue(123, base._isoMessageContainer).ToString());
                    NewPinBlockRequest newPinBlock = new NewPinBlockRequest(baseRequestModel.Field123);

                    if (newPinBlock.IsValid)
                    {
                        using (var unitOfWork = new UnitOfWork())
                        {
                            //var servicePrimitiveResponseForPinChange = unitOfWork.TransactionRepository.PinChange(CardData, newPinBlock.NewPinBlock.GetBytesArrayinUtf8() /*new pin block*/);
                            var serviceEntityResponseForPinChange = unitOfWork.TransactionRepository.PinChangeWithCurrentPinBlock(MessageParserHelper.ByteArrayToHexString(baseRequestModel.PinData, false).GetBytesArrayinUtf8(), cardData, newPinBlock.NewPinBlock.GetBytesArrayinUtf8() /*new pin block*/);
                            if (serviceEntityResponseForPinChange.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                            {
                                _processorModel.Card = serviceEntityResponseForPinChange.EntityData;
                            }
                            else
                            {
                                transaction.INTERNAL_RESPONSE_CODE = serviceEntityResponseForPinChange.ResponseCode;
                            }
                        }
                    }
                    else
                    {
                        transaction.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SYSTEM_ERROR;
                    }
                }
            }

            _commonReflection.TryToFillObject(baseRequestModel, out _response);
            _response.IccData.AddTag(IccTag.IssuerScriptTemplate2, pinScript);

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            transaction.TRANSACTION_AMOUNT = baseRequestModel.TransactionAmount;

            return _processorModel;
        }

        public AUTHORIZATION_MONET CheckAuthorization(RequestModel baseRequestModel, CardDataDto cardDataDto)
        {
            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<AuthorizationModel> serviceEntityResponse = unitOfWork.TransactionRepository.CheckAuthorization(cardDataDto.Card.CARDNO_HASH, baseRequestModel.TransactionAmount.Value, baseRequestModel.TerminalId, baseRequestModel.Stan, "0110", baseRequestModel.TransactionDate.Value);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    return serviceEntityResponse.EntityData.AuthorizationStarne;
            }
            return null;
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}