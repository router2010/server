using System;
using System.Collections.Generic;
using System.Globalization;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.FinancialProcessors.CardNet
{
    public class CardTransferProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;

        public CardTransferProcessor()
        {
            _processorModel = new ProcessorModel();
        }

        public ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION transaction, CardDataDto cardData)
        {
            if (baseRequestModel == null)
                throw new NullReferenceException("baseRequestModel");

            if (transaction == null)
                throw new NullReferenceException("transaction");

            if (cardData == null)
                throw new NullReferenceException("cardData");

            using (UnitOfWork unitOfWork = new UnitOfWork())
            {
                ServiceEntityResponse<Domain.Dapper.Repository.Transaction.Model.CardTransferModel> serviceEntityResponse = unitOfWork.TransactionRepository.GetCardTransfer(cardData.Card.CARDNO);
                if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                {
                    var oldcard = serviceEntityResponse.EntityData.Card;
                    var oldCardFinancialInfo = serviceEntityResponse.EntityData.Financialinfo;
                    var cardTransfer = serviceEntityResponse.EntityData.CardTransfer;
                    if (cardTransfer.TRANSFER_TIMING == (int)TRANSFERTIMING.AUTO)
                    {
                        cardTransfer.TRANSFERDATE = DateTime.Now;
                        cardTransfer.TRANSFER_STATUS = (int)TRANSFER_STATUS.COMPLETED;

                        CARD_STATUS_LOG cardStatusLog = new CARD_STATUS_LOG
                        {
                            CARD_ID = oldcard.CARD_ID,
                            SOURCE = "AUTHORIZATION SERVER CLOSED LOOP",
                            INSERTDATE = DateTime.Now,
                            OLD_STATUS = oldcard.STATUS,
                            NEW_STATUS = (int)CardStatus.TRANSFERRED
                        };

                        oldcard.STATUS = (int)CardStatus.TRANSFERRED;
                        _processorModel.CardTransferModel.CardTransfer = cardTransfer;
                        _processorModel.CardTransferModel.Card = oldcard;
                        _processorModel.CardTransferModel.AuthorizationList = new List<AUTHORIZATION>
                        {
                            PrepareAuthorizationForOldCard(cardData.Card.CARDNO, oldcard, oldCardFinancialInfo,transaction, baseRequestModel, cardTransfer.BALANCE_TRANSFER,cardTransfer.BONUS_TRANSFER),
                            PrepareAuthorizationForNewCard(cardData.Card, cardData.Financialinfo, oldCardFinancialInfo,transaction, oldcard.CARDNO, baseRequestModel, cardTransfer.BALANCE_TRANSFER,cardTransfer.BONUS_TRANSFER)
                        };
                        if (cardTransfer.BALANCE_TRANSFER == (int)YES_NO.YES)
                            oldCardFinancialInfo.NETBALANCE = 0;

                        _processorModel.CardTransferModel.Financialinfo = oldCardFinancialInfo;
                        _processorModel.CardStatusLog = cardStatusLog;
                    }
                }
            }
            return _processorModel;
        }

        private AUTHORIZATION PrepareAuthorizationForOldCard(string newCardNo, CARD oldcard, FINANCIALINFO oldCardFinancialinfo, AUTHORIZATION transaction, RequestModel baseRequestModel, int balanceTransfer, int bonusTransfer)
        {
            AUTHORIZATION authorization = new AUTHORIZATION
            {
                MTI = "0200",
                PROCESSING_CODE = "400000",
                AUTHCODE = transaction.AUTHCODE,
                RET_REFNO = transaction.RET_REFNO,
                STAN = transaction.STAN,
                RECINDEX = 0,
                NETWORK_IDENTIFIER = transaction.NETWORK_IDENTIFIER,
                POS_ENTRY_MODE = "012",
                ISSUER_BANK_ID = 1,
                ACQUIRER_BANK_ID = 2,
                MATCHED = "W",
                ORGANIZATION_ID = oldcard.ORGANIZATION_ID,
                CARDPRODUCT_ID = oldcard.CARDPRODUCT_ID,
                CUSTOMER_ID = oldcard.CUSTOMER_ID,
                CARD_ID = oldcard.CARD_ID,
                CARDNO_HASH = oldcard.CARDNO_HASH,
                EXPIRATION_DATE = oldcard.EXPIRYDATE.ToString("MM/yy", CultureInfo.InvariantCulture),
                TRANSACTION_DATE = DateTime.Now,
                TRANSACTION_HOST_DATE = DateTime.Now,
                TRANSACTION_UTC_DATE = DateTime.UtcNow,
                OPERATION_CODE = (int)OperationsCode.TRANSFER,
                CURRENCY_CODE = baseRequestModel.CurrencyCode,
                MERCHANT_ID = baseRequestModel.MerchantId,
                TERMINAL_ID = baseRequestModel.TerminalId,
                RESPONSE_CODE = "00",
                INTERNAL_RESPONSE_CODE = "0000"
            };
            if (balanceTransfer == (int)YES_NO.YES)
            {
                authorization.TRANSACTION_AMOUNT = oldCardFinancialinfo.NETBALANCE;
                authorization.CURRENT_BALANCE = 0;
                authorization.INTERNAL_ERROR_MESSAGE = string.Format("Transfer to all balance to new Card : {0}", newCardNo);
            }
            else
            {
                authorization.TRANSACTION_AMOUNT = 0;
                authorization.CURRENT_BALANCE = oldCardFinancialinfo.NETBALANCE;
                authorization.INTERNAL_ERROR_MESSAGE = string.Format("Transfer to new Card : {0}", newCardNo);
            }
            return authorization;
        }

        private AUTHORIZATION PrepareAuthorizationForNewCard(CARD newCard, FINANCIALINFO newFinancialinfo, FINANCIALINFO oldFinancialinfo, AUTHORIZATION transaction, string oldCardNo, RequestModel baseRequestModel, int balanceTransfer, int bonusTransfer)
        {
            AUTHORIZATION authorization = new AUTHORIZATION
            {
                MTI = "0200",
                PROCESSING_CODE = "400000",
                AUTHCODE = transaction.AUTHCODE,
                RET_REFNO = transaction.RET_REFNO,
                STAN = transaction.STAN,
                RECINDEX = 0,
                NETWORK_IDENTIFIER = "C",
                POS_ENTRY_MODE = "012",
                ISSUER_BANK_ID = 1,
                ACQUIRER_BANK_ID = 2,
                MATCHED = "W",
                ORGANIZATION_ID = newCard.ORGANIZATION_ID,
                CARDPRODUCT_ID = newCard.CARDPRODUCT_ID,
                CUSTOMER_ID = newCard.CUSTOMER_ID,
                CARD_ID = newCard.CARD_ID,
                CARDNO_HASH = newCard.CARDNO_HASH,
                EXPIRATION_DATE = newCard.EXPIRYDATE.ToString("MM/yy", CultureInfo.InvariantCulture),
                TRANSACTION_DATE = DateTime.Now,
                TRANSACTION_HOST_DATE = DateTime.Now,
                TRANSACTION_UTC_DATE = DateTime.UtcNow,
                OPERATION_CODE = (int)OperationsCode.TRANSFER,
                CURRENCY_CODE = baseRequestModel.CurrencyCode,
                MERCHANT_ID = baseRequestModel.MerchantId,
                TERMINAL_ID = baseRequestModel.TerminalId,
                RESPONSE_CODE = "00",
                INTERNAL_RESPONSE_CODE = "0000"
            };
            if (balanceTransfer == (int)YES_NO.YES)
            {
                authorization.TRANSACTION_AMOUNT = oldFinancialinfo.NETBALANCE;
                authorization.CURRENT_BALANCE = oldFinancialinfo.NETBALANCE;
                authorization.INTERNAL_ERROR_MESSAGE = string.Format("Transfer to all balance from old Card : {0}", oldCardNo);
            }
            else
            {
                authorization.TRANSACTION_AMOUNT = 0;
                authorization.CURRENT_BALANCE = newFinancialinfo.NETBALANCE;
                authorization.INTERNAL_ERROR_MESSAGE = string.Format("Transfer from new Card : {0}", oldCardNo);
            }
            return authorization;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}