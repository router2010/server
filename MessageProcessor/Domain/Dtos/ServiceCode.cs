namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class ServiceCode
    {
        public ServiceCode1 ServiceCodePosition1;
        public ServiceCode2 ServiceCodePosition2;
        public ServiceCode3 ServiceCodePosition3;

        public override string ToString()
        {
            return string.Concat((int)ServiceCodePosition1, (int)ServiceCodePosition2, (int)ServiceCodePosition3);
        }
    }

    public enum ServiceCode1
    {
        InternationalCard = 1,
        InternationalCardIntegratedCircuitCard = 2,
        NationalUseOnly = 5,
        NationalUseOnlyIntegratedCircuitCard = 6,
        PrivateLabelorProprietaryCard = 7
    }

    public enum ServiceCode2
    {
        NormalAuthorization = 0,
        PositiveOnlineAuthorizationRequired = 2
        //ContactIssuerViaOnlineMeansExceptUnderBilateralAgreement = 4
    }

    public enum ServiceCode3
    {
        PinRequired = 0,
        NormalCardholderVerificationNoRestrictions = 1,
        NormalCardholderVerificationGoodsandServicesOnlyatPointofSaleNoCashback = 2,
        AtmOnlyPinrequired = 3,
        //PINRequiredGoodsandServicesOnlyatPointofSale_NoCashback = 4,
        PinRequiredGoodsandServicesOnlyatPointofSaleNoCashback = 5,
        PromptforPinIfPinPadPresent = 6,
        PromptforPinIfPinPadPresentGoodsandServicesOnlyatPointofSaleNoCashback = 7
    }
}