namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public static class HsmCommand
    {
        #region GENERATE RANDOM PIN

        public const string GenerateRandomPinRequestCommand = "JA";
        public const string GenerateRandomPinResponseCommand = "JB";

        #endregion GENERATE RANDOM PIN

        #region PIN VERIFY

        public const string VerifyAnInterchangeRequestCommand = "EC";
        public const string VerifyAnInterchangeResponseCommand = "ED";

        #endregion PIN VERIFY

        #region PIN CHANGE WITH CURRENT PINBLOCK

        public const string VerifyAndGenerateAvisapvvRequestCommand = "CU";
        public const string VerifyAndGenerateAvisapvvResponseCommand = "CV";

        #endregion PIN CHANGE WITH CURRENT PINBLOCK

        #region PIN CHANGE WITHOUT CURRENT PINBLOCK

        public const string GenerateAvisapvvRequestCommand = "DG";
        public const string GenerateAvisapvvResponseCommand = "DH";

        #endregion PIN CHANGE WITHOUT CURRENT PINBLOCK

        #region ARQC VERIFICATION AND ARPC GENERATION(EMV 3.1.1)

        public const string VerifyArqcAndGenerateArpcEmv311RequestCommand = "KQ";
        public const string VerifyArqcAndGenerateArpcEmv311ResponseCommand = "KR";

        #endregion ARQC VERIFICATION AND ARPC GENERATION(EMV 3.1.1)

        #region TRANSLATE PIN ZPK TO LMK

        public const string TranslatePiNfromZpKtoLmkRequestCommand = "JE";
        public const string TranslatePiNfromZpKtoLmkResponseCommand = "JF";

        #endregion TRANSLATE PIN ZPK TO LMK

        #region TRANSLATE PIN TPK TO LMK

        public const string TranslatePiNfromTpKtoLmkRequestCommand = "JC";
        public const string TranslatePiNfromTpKtoLmkResponseCommand = "JD";

        #endregion TRANSLATE PIN TPK TO LMK

        #region TRANSLATE PIN LMK TO ZPK

        public const string TranslatePiNfromLmktoZpkRequestCommand = "JG";
        public const string TranslatePiNfromLmktoZpkResponseCommand = "JH";

        #endregion TRANSLATE PIN LMK TO ZPK

        #region ARQC VERIFICATION AND ARPC GENERATION(EMV 4.x)

        public const string VerifyArqcAndGenerateArpcEmv4XRequestCommand = "KW";
        public const string VerifyArqcAndGenerateArpcEmv4XResponseCommand = "KX";

        #endregion ARQC VERIFICATION AND ARPC GENERATION(EMV 4.x)

        #region GENERATE SECURE MESSAGE

        public const string GenerateSecureMessageEmv311RequestCommand = "KU";
        public const string GenerateSecureMessageEmv311ResponseCommand = "KV";

        #endregion GENERATE SECURE MESSAGE

        #region CVV/CVC VERIFICATION

        public const string VerifyCvcCvvRequestCommand = "CY";
        public const string VerifyCvcCvvResponseCommand = "CZ";

        #endregion CVV/CVC VERIFICATION

        #region CVV/CVC GENERATION

        public const string GenerateCvcCvvRequestCommand = "CW";
        public const string GenerateCvcCvvResponseCommand = "CX";

        #endregion CVV/CVC GENERATION

        #region VERIFY DYNAMIC CVV/CVC

        public const string VerifyDynamicCVVorCVCRequestCommand = "PM";
        public const string VerifyDynamicCVVorCVCResponseCommand = "PN";

        #endregion VERIFY DYNAMIC CVV/CVC

        #region IMPORT KEY

        public const string ImportKeyA6RequestCommand = "A6";
        public const string ImportKeyA6ResponseCommand = "A7";

        #endregion IMPORT KEY

        #region ENCRYPTE DATA BLOCK

        public const string EncryptDataBlockRequestCommand = "M0";
        public const string EncryptDataBlockResponseCommand = "M1";

        #endregion ENCRYPTE DATA BLOCK

        #region DECRYPTE DATA BLOCK

        public const string DecryptDataBlockRequestCommand = "M2";
        public const string DecryptDataBlockResponseCommand = "M3";

        #endregion DECRYPTE DATA BLOCK
    }
}