using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Hsm.HsmProcessors
{
    public interface IHsmProcessor
    {
        ServiceEntityResponse<HsmResponses> PinVerify(string pinBlock, string pan, string pvv);
        ServiceEntityResponse<HsmResponses> GenerateRandomPin(string pan);

        ServiceEntityResponse<HsmResponses> TranslatePinZpktoLmk(byte[] pinBlock, string pan);

        ServiceEntityResponse<HsmResponses> TranslatePinTpktoLmk(byte[] pinBlock, string pan);

        ServiceEntityResponse<HsmResponses> TranslatePinLmktoZpk(string pan, string epinLmk);

        ServiceEntityResponse<HsmResponses> PinChangeWithCurrentPinBlock(byte[] currentPinBlock, string pan, string currentPvv, byte[] newPinblock);

        ServiceEntityResponse<HsmResponses> PinChangeWithoutCurrentPinBlock(string pan, string pvki, string newPinblock);

        ServiceEntityResponse<HsmResponses> GenerateCVVorCVC(string pan, string expDate, string serviceCode);

        ServiceEntityResponse<HsmResponses> VerifyCVVorCVC(string cvv, string pan, string expDate, string serviceCode);

        ServicePrimitiveResponse VerifyDynamicCVVorCVC(int schemeId, int version, string pan, string panSeqNo, string expDate, string serviceCode, string atc, string dCvv, string ivcvc3, string trackData, string unpredictableNo, string cvc3);

        ServiceEntityResponse<HsmResponses> ArqcVerifyAndArpcGenerateForEmv311(int operationMode, int schemeId, string panAndPanSeqNo, string atc, string unpredictableNo, string tranData, string arqcOrTcOrAac, string arc, string discretionaryDataMac, string discretionaryData);

        ServiceEntityResponse<HsmResponses> ArqcVerifyAndArpcGenerateForEmv4x(int operationMode, int schemeId, string panAndPanSeqNo, string atc, string unpredictableNo, string tranData, string arqcOrTcOrAac, string arc, string discretionaryDataMac, string discretionaryData);

        ServiceEntityResponse<HsmResponses> GenerateSecureMessageForEmv311(int operationMode, int schemeId, string panAndPanSeqNo, string integritySessionDataOrAtc, string plainTextMessage, string transportKey, string confidentialitySessionDataOrAtc, string cipherTextMessageData, int? destinationPinBlockFormatCode, string pan);

        ServiceEntityResponse<HsmResponses> EncrypteDataWithBinaryInputBinaryOutput(string dataForEncrypte);

        ServiceEntityResponse<HsmResponses> DecrypteDataWithBinaryInputBinaryOutput(string dataForDecrypte);
    }
}