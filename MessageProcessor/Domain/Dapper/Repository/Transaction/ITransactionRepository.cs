using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction
{
    public interface ITransactionRepository : IRepository
    {

        ServiceEntityResponse<CardRestrictionsModel> GetCardholderDailyTransactionCountAndTotalTransactionAmout(string cardnoHash);

        ServiceEntityResponse<CardDataDto> GetCardholderData(string cardnoHash, string merchantCode);

        ServiceEntityResponse<ENIGMA_DEFAULT_KEYS> GetDefaultEnigmaKeyByKeyType(int KeyType);

        ServiceEntityResponse<AUTHORIZATION_PARAM> GetAuthorizationParamList(short organizationId);

        ServiceEntityResponse<AUTHORIZATION_PARAM> GetAuthorizationParamByOrganizationIdAndParamName(short organizationId, string paramName);

        ServiceEntityResponse<AuthorizationModel> GetAuthorizationModelByCardNoHashAndRetRefNo(string cardnoHash, string retRefNo);

        ServiceEntityResponse<AuthorizationReversalModel> GetAuthorizationByCardNoHashAndAuth(string cardnoHash, string authCode);

        ServiceEntityResponse<BatchSettlementModel> GetAuthorizationByBatchNoAndTerminalId(int batchNo, string terminalId);

        ServiceEntityResponse<Model.CardTransferModel> GetCardTransfer(string newCardNo);

        ServiceEntityResponse<AuthorizationReversalModel> GetAuthorizationByCardNoHashAndStanAndTerminalIdAndProcessingCode(string cardnoHash, string stan, string terminalId, string processingCode);

        ServiceEntityResponse<AuthorizationReversalModel> GetAuthorizationByCardNoHashAndRRNAndAutCodeAndTerminalId(string cardnoHash, string retRefNo, string autCode, string terminalId);

        ServicePrimitiveResponse FullAuthorization(AUTHORIZATION_MONET authorizationMonetResponse, AUTHORIZATION transaction, ProcessorModel processorModel);

        ServicePrimitiveResponse FullAuthorization(AUTHORIZATION_MONET authorizationMonetResponse, Reconciliation.FactoryPattern.Model.ProcessorModel processorModel);

        ServicePrimitiveResponse InsertAuthorizationMonet(AUTHORIZATION_MONET authorizationMonet);

        ServicePrimitiveResponse UpdateCard(CARD card, CARD_STATUS_LOG cardStatusLog);

        ServicePrimitiveResponse InsertCardPinStat(CARD_PIN_STATUS cardPinStat);

        ServicePrimitiveResponse UpdateEnigmaDefaultKey(ENIGMA_DEFAULT_KEYS enigmaDefaultKey);

        ServicePrimitiveResponse LogEnigmaPreviousDefaultKey(ENIGMA_DEFAULT_KEYS_LOG enigmaDefaultKey);

        ServicePrimitiveResponse UpdateAuthorization(AUTHORIZATION authorization);
    }
}