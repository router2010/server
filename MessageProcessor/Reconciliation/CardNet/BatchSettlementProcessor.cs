using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Model.Reconciliation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.FactoryPattern;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.FactoryPattern.Model;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Validation.Model;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Reconciliation.CardNet
{
    public class BatchSettlementProcessor : IGenerateProcessor
    {
        private readonly ProcessorModel _processorModel;
        private ReconciliationResponse _response;
        private ValidationErrorModel _validationErrorModel;


        private readonly CommonReflection _commonReflection;
        private readonly ValidateRequestMessage _validateRequestMessage;
        public BatchSettlementProcessor()
        {
            _processorModel = new ProcessorModel();
            _validationErrorModel = new ValidationErrorModel();

            _commonReflection = new CommonReflection();
            _validateRequestMessage = new ValidateRequestMessage();
        }

        public ProcessorModel Processor(RequestModel baseRequestModel, AUTHORIZATION_MONET authorizationMonet)
        {
            if (baseRequestModel == null)
                throw new NullReferenceException("baseRequestModel");

            if (authorizationMonet == null)
                throw new NullReferenceException("authorizationMonet");

            if (!_validateRequestMessage.ValidateMessage(baseRequestModel, new ReconciliationRequest()))
            {
                _validationErrorModel = _validateRequestMessage.ValidationErrorModel;
                var errorModel = _validateRequestMessage.ValidationErrorModel.ErrorList.First();
                if (errorModel != null)
                    authorizationMonet.INTERNAL_RESPONSE_CODE = errorModel.ResponseCode;
            }

            var reconciliationSum = CalculateReconciliationSum(baseRequestModel);

            if (reconciliationSum == null)
                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED;

            if (authorizationMonet.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
            {
                using (UnitOfWork unitOfWork = new UnitOfWork())
                {
                    ServiceEntityResponse<BatchSettlementModel> serviceEntityResponse = unitOfWork.TransactionRepository.GetAuthorizationByBatchNoAndTerminalId(baseRequestModel.BatchDetail.BatchNo, baseRequestModel.TerminalId);
                    if (serviceEntityResponse.ResponseCode == ResponseCodesInternal.SUCCESSFUL)
                    {
                        BatchSettlementModel Purchase = serviceEntityResponse.EntityDataList.FirstOrDefault(r => r.OPERATION_CODE == (int)OperationsCode.PP_PURCHASE && r.CANCEL_TYPE == null);
                        BatchSettlementModel Refund = serviceEntityResponse.EntityDataList.FirstOrDefault(r => r.OPERATION_CODE == (int)OperationsCode.PP_RETURN && r.CANCEL_TYPE == null);
                        List<BatchSettlementModel> LoadBalanceAndActivationList = serviceEntityResponse.EntityDataList.Where(r => (r.OPERATION_CODE == (int)OperationsCode.PP_CARD_LOAD || r.OPERATION_CODE == (int)OperationsCode.PP_ACTIVATION) && r.CANCEL_TYPE == null).ToList();
                        BatchSettlementModel PurchaseReversal = serviceEntityResponse.EntityDataList.FirstOrDefault(r => r.OPERATION_CODE == (int)OperationsCode.PP_REVERSAL && r.ORG_OPERATION_CODE == (int)OperationsCode.PP_PURCHASE);
                        BatchSettlementModel RefundReversal = serviceEntityResponse.EntityDataList.FirstOrDefault(r => r.OPERATION_CODE == (int)OperationsCode.PP_REVERSAL && r.ORG_OPERATION_CODE == (int)OperationsCode.PP_RETURN);

                        BatchSettlementModel LoadBalanceAndActivation = new BatchSettlementModel();

                        if (Purchase != null &&
                            Purchase.TRANSACTION_COUNT != reconciliationSum.Purchase.Count &&
                            Purchase.TOTAL_AMOUNT != reconciliationSum.Purchase.TotalAmount)
                            authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                       //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        else if (Purchase == null && reconciliationSum.Purchase.Count > 0)
                            authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                       //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        else
                            authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;


                        if (authorizationMonet.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            if (Refund != null &&
                                Refund.TRANSACTION_COUNT != reconciliationSum.Refund.Count &&
                                Refund.TOTAL_AMOUNT != reconciliationSum.Refund.TotalAmount)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            else if (Refund == null && reconciliationSum.Refund.Count > 0)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            else
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        }


                        if (authorizationMonet.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            if (LoadBalanceAndActivationList.Any())
                            {
                                foreach (BatchSettlementModel item in LoadBalanceAndActivationList)
                                {
                                    LoadBalanceAndActivation.TRANSACTION_COUNT += 1;
                                    LoadBalanceAndActivation.TOTAL_AMOUNT += item.TOTAL_AMOUNT;
                                    LoadBalanceAndActivation.OPERATION_CODE = item.OPERATION_CODE;
                                }
                            }

                            if (LoadBalanceAndActivation.TRANSACTION_COUNT != reconciliationSum.LoadBalanceAndActivation.Count &&
                                LoadBalanceAndActivation.TOTAL_AMOUNT != reconciliationSum.LoadBalanceAndActivation.TotalAmount)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                                                                                                                           //else if (LoadBalanceAndActivation.OPERATON_COUNT != baseRequestModel.AdditionalPrivateData.LoadBalanceAndActivation.Count)
                                                                                                                           //    authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED;
                            else
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        }


                        if (authorizationMonet.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            if (PurchaseReversal != null &&
                                PurchaseReversal.TRANSACTION_COUNT != reconciliationSum.PurchaseReversal.Count &&
                                PurchaseReversal.TOTAL_AMOUNT != reconciliationSum.PurchaseReversal.TotalAmount)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            else if (PurchaseReversal == null && reconciliationSum.PurchaseReversal.Count > 0)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            else
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        }

                        if (authorizationMonet.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL)
                        {
                            if (RefundReversal != null &&
                                RefundReversal.TRANSACTION_COUNT != reconciliationSum.RefundReversal.Count &&
                                RefundReversal.TOTAL_AMOUNT != reconciliationSum.RefundReversal.TotalAmount)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            else if (RefundReversal == null && reconciliationSum.RefundReversal.Count > 0)
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                                                                                                                           //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                            else
                                authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        }

                        _processorModel.ReconciliationMaster = prepareReconciliationMaster(authorizationMonet, baseRequestModel, reconciliationSum, Purchase, Refund, PurchaseReversal, RefundReversal, LoadBalanceAndActivation);
                    }
                    else
                    {
                        if (reconciliationSum != null && reconciliationSum.Purchase.Count > 0 && reconciliationSum.Refund.Count > 0 && reconciliationSum.PurchaseReversal.Count > 0 && reconciliationSum.RefundReversal.Count > 0 &&
                            reconciliationSum.LoadBalanceAndActivation.Count > 0)
                        {
                            authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.BATCH_SETTLEMENT_FAILED; // TODO: 95 şimdilik kapalı Batch Upload yapılacak
                            //authorizationMonet.INTERNAL_RESPONSE_CODE = ResponseCodesInternal.SUCCESSFUL;
                        }
                    }
                }
            }

            _commonReflection.TryToFillObject(baseRequestModel, out _response);

            _processorModel.ResponseObject = _response;
            _processorModel.ValidationErrorModel = _validationErrorModel;

            return _processorModel;
        }

        private ReconciliationSum CalculateReconciliationSum(RequestModel baseRequestModel)
        {
            AdditionalPrivateData reconciliatiomSum = null;
            AdditionalPrivateData batchNo = null;
            if (baseRequestModel.AdditionalPrivateData != null)
            {
                reconciliatiomSum = baseRequestModel.AdditionalPrivateData.Ltvs.FirstOrDefault(r => r.Tag == LtvTags.RECONCILIATIONSUM);
                batchNo = baseRequestModel.AdditionalPrivateData.Ltvs.FirstOrDefault(r => r.Tag == LtvTags.BATCHNO);
            }

            if (reconciliatiomSum == null || batchNo == null)
                return null;

            return new ReconciliationSum
            {
                BatchNo = Convert.ToInt32(batchNo.Value),
                Purchase = new TransactionSum
                {
                    Count = Convert.ToInt32(reconciliatiomSum.Value.Substring(0, 3)),
                    TotalAmount = Convert.ToDecimal(reconciliatiomSum.Value.Substring(3, 12)) / 100
                },
                Refund = new TransactionSum
                {
                    Count = Convert.ToInt32(reconciliatiomSum.Value.Substring(15, 3)),
                    TotalAmount = Convert.ToDecimal(reconciliatiomSum.Value.Substring(18, 12)) / 100
                },
                LoadBalanceAndActivation = new TransactionSum
                {
                    Count = Convert.ToInt32(reconciliatiomSum.Value.Substring(30, 3)),
                    TotalAmount = Convert.ToDecimal(reconciliatiomSum.Value.Substring(33, 12)) / 100
                },
                PurchaseReversal = new TransactionSum
                {
                    Count = Convert.ToInt32(reconciliatiomSum.Value.Substring(45, 3)),
                    TotalAmount = Convert.ToDecimal(reconciliatiomSum.Value.Substring(48, 12)) / 100
                },
                RefundReversal = new TransactionSum
                {
                    Count = Convert.ToInt32(reconciliatiomSum.Value.Substring(60, 3)),
                    TotalAmount = Convert.ToDecimal(reconciliatiomSum.Value.Substring(63, 12)) / 100
                }
            };
        }

        private RECONCILIATION_MASTER prepareReconciliationMaster(AUTHORIZATION_MONET authorizationMonet, RequestModel baseRequestModel, ReconciliationSum reconciliationSum, BatchSettlementModel purchase, BatchSettlementModel refund,
            BatchSettlementModel purchaseReversal, BatchSettlementModel refundReversal, BatchSettlementModel loadBalanceAndActivation)
        {
            if (authorizationMonet == null || baseRequestModel == null || reconciliationSum == null)
                return null;

            RECONCILIATION_MASTER reconciliationMaster = new RECONCILIATION_MASTER
            {
                TRANSACTION_DATE = authorizationMonet.TRANSACTION_DATE,
                RECONCILIATION_DATE = DateTime.Now,
                TERMINAL_ID = baseRequestModel.TerminalId,
                BATCHNO = reconciliationSum.BatchNo,
                RECONCILIATION_STATUS_ID = authorizationMonet.INTERNAL_RESPONSE_CODE == ResponseCodesInternal.SUCCESSFUL ? (int)RECONCILIATIONSTATUS.FINISHED : (int)RECONCILIATIONSTATUS.FINISHED_BY_DIFFERENCES,

                POS_PURCHASE_COUNT = reconciliationSum.Purchase.Count,
                POS_PURCHASE_AMOUNT = reconciliationSum.Purchase.TotalAmount,

                REWARDO_PURCHASE_COUNT = purchase != null ? purchase.TRANSACTION_COUNT : 0,
                REWARDO_PURCHASE_AMOUNT = purchase != null ? purchase.TOTAL_AMOUNT : 0,

                POS_REFUND_COUNT = reconciliationSum.Refund.Count,
                POS_REFUND_AMOUNT = reconciliationSum.Refund.TotalAmount,

                REWARDO_REFUND_COUNT = refund != null ? refund.TRANSACTION_COUNT : 0,
                REWARDO_REFUND_AMOUNT = refund != null ? refund.TOTAL_AMOUNT : 0,

                POS_LOADBALANCE_COUNT = reconciliationSum.LoadBalanceAndActivation.Count,
                POS_LOADBALANCE_AMOUNT = reconciliationSum.LoadBalanceAndActivation.TotalAmount,

                REWARDO_LOADBALANCE_COUNT = loadBalanceAndActivation != null ? loadBalanceAndActivation.TRANSACTION_COUNT : 0,
                REWARDO_LOADBALANCE_AMOUNT = loadBalanceAndActivation != null ? loadBalanceAndActivation.TOTAL_AMOUNT : 0,

                POS_PURCHASE_CANCEL_COUNT = reconciliationSum.PurchaseReversal.Count,
                POS_PURCHASE_CANCEL_AMOUNT = reconciliationSum.PurchaseReversal.TotalAmount,

                REWARDO_PURCHASE_CANCEL_COUNT = purchaseReversal != null ? purchaseReversal.TRANSACTION_COUNT : 0,
                REWARDO_PURCHASE_CANCEL_AMOUNT = purchaseReversal != null ? purchaseReversal.TOTAL_AMOUNT : 0,

                POS_REFUND_CANCEL_COUNT = reconciliationSum.RefundReversal.Count,
                POS_REFUND_CANCEL_AMOUNT = reconciliationSum.RefundReversal.TotalAmount,

                REWARDO_REFUND_CANCEL_COUNT = refundReversal != null ? refundReversal.TRANSACTION_COUNT : 0,
                REWARDO_REFUND_CANCEL_AMOUNT = refundReversal != null ? refundReversal.TOTAL_AMOUNT : 0
            };

            return reconciliationMaster;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}