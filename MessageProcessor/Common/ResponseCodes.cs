namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common
{
    public static class ResponseCodesInternal
    {
        public const string SUCCESSFUL = "0000";
        public const string SYSTEM_ERROR = "0001";
        public const string DB_ERROR = "0002";
        public const string EXPECTED_DATA_TYPE_MISMATCH = "0003";
        public const string DB_AND_CARD_EXPIRYDATE_MISMATCH = "0004";
        public const string CARD_VALIDATION_FAILURE_CVC_CVV_iCVV = "0005";
        public const string EXPIRED_CARD_STATUS = "0006";
        public const string LOST_CARD_STATUS = "0007";
        public const string READY_FOR_ISSUING_STATUS = "0009";
        public const string STOLEN_CARD_STATUS = "0010";
        public const string CANCELLED_CARD_STATUS = "0011";
        public const string MISSING_DATA_FIELD52 = "0012";
        public const string MISSING_DATA_FIELD55 = "0013";
        public const string BLOCKED_CARD_STATUS = "0014";
        public const string INACTIVE_CARD_PRODUCT_STATUS = "0015";
        public const string DUPLICATE_REVARSAL_TRANSACTION = "0016";
        public const string DUPLICATE_RETURN_TRANSACTION = "0017";
        public const string UNACCEPTABLE_TRANSACTION_FEE = "0018";
        public const string UNACCEPTABLE_SETTLEMENT_FEE = "0019";
        public const string UNEXPECTED_DATE = "0020";
        public const string MERCHANTCATEGORY_CODES_NOT_FOUND = "0021";
        public const string UNSUPPORTED_TRANSACTION = "0022";
        public const string EXCEEDS_WITHDRAWAL_AMOUNT_LIMIT = "0023"; //Müşterinin günlük atm para çekme limit hatası
        public const string EXCEEDS_WITHDRAWAL_FREQUENCY_LIMIT = "0024"; // Atm'nin bir seferde verebileceği para limit hatası
        public const string NO_TRANSACTION_FOUND = "0025";
        public const string INVALID_PREAUT_RELEASE_DATE = "0026";
        public const string UNSUPPORTED_PAN_ENTRY_MODE_IN_POS_ENTRY_MODE = "0029";
        public const string HSM_CONNECTION_ERROR = "0034";
        public const string DCVV_UNSUPPORTED_VERSION = "0035";
        public const string UNKNOWN_SCHEME_ID = "0036";
        public const string DECRYPTE_INVALID_INPUT_DATA = "0037";
        public const string UNKNOWN_OPERATION_MODE = "0038";
        public const string UNSUPPORTED_DESTINATION_PIN_BLOCK_FORMAT_CODE = "0039";
        public const string ALLOWABLE_PIN_TRIES_EXCEEDED = "0040";
        public const string NO_CARD_FOUND = "0041";
        public const string CARDNO_IN_FIELD2_TRACK2_EMPTY = "0042";
        public const string INACTIVE_CARD = "0043";
        public const string TRANSACTION_NOT_PERMITTED_TO_TERMINAL = "0044";
        public const string INACTIVE_ORGANIZATION_STATUS = "0045";
        public const string CARD_ONLY_ALLOWED_NATIONAL_USE = "0046";
        public const string DB_AND_CARD_SERVICECODE_MISMATCH = "0047";
        public const string MISSING_DATA_CVV = "0048";
        public const string CVVS_MISSMATCH_IN_TRACKS = "0049";
        public const string CARD_VALIDATION_CVC2_CVV2_FAILURE_OR_3DSECURE_MCSECURE_CODE_AAV_VISA_CAVV_FAILURE = "0050";
        public const string NULL_DATA = "0051";
        public const string DATA_LENGTH_NOT_VALID_RANGE = "0052";
        public const string INVALID_AMOUNT = "0053";
        public const string NOT_SUFFICIENT_FUNDS = "0054";
        public const string INVALID_TRANSACTION = "0055";
        public const string PIN_ENCRYPTION_KEY_NOT_FOUND = "0056";
        public const string PVK_KEYS_NOT_FOUND = "0057";
        public const string CVKA_B_KEY_NOT_FOUND = "0058";
        public const string MK_AC_KEY_NOT_FOUND = "0059";
        public const string CARD_STATUS_CANNOT_CHANGED = "0060";
        public const string MK_SMI_KEY_NOT_FOUND = "0061";
        public const string MK_SMC_KEY_NOT_FOUND = "0062";
        public const string DATA_ENC_DEC__KEY_NOT_FOUND = "0063";
        public const string ACTIVE_HSM_NOT_FOUND = "0064";
        public const string ENIGMA_KEY_NOT_FOUND = "0065";
        public const string HSM_NOT_FOUND = "0066";
        public const string DB_NOT_FOUND = "0067";
        public const string AUTHORIZATION_PARAM_NOT_FOUND = "0068";
        public const string AUTHORIZATION_NOT_FOUND = "0069";
        public const string AUTHORIZATION_EXTRA_NOT_FOUND = "0070";
        public const string RESPONSE_CODES_NOT_FOUND = "0071";
        public const string CARD_VALIDATION_FAILURE_DCVV_CVV3 = "0072";
        public const string DB_AND_REQUESTDATA_SEQNO_MISMATCH = "0073";
        public const string NO_SAVINGS_ACCOUNT = "0074";
        public const string NO_CHECKING_ACCOUNT = "0075";
        public const string NO_CREDIT_ACCOUNT = "0076";
        public const string NO_CORPORATE_ACCOUNT = "0077";
        public const string NO_UNIVERSAL_ACCOUNT = "0078";
        public const string NO_MONEY_MARKET_INVESTMENT_ACCOUNT = "0079";
        public const string NO_STORED_VALUE_ACCOUNT = "0080";
        public const string NO_REVOLVING_LOAN_ACCOUNT = "0081";
        public const string INELIGABLE_ACCOUNT = "0082";
        public const string DB_AND_REQUESTDATA_ATC_MISMATCH = "0083";
        public const string BLOCKED_PIN_TRY_LIMIT_EXCEEDED_STATUS = "0084";
        public const string TRANSFERED_CARD_STATUS = "0085";
        public const string MISSING_ICC_TAG_5F34 = "0086";
        public const string MISSING_DATA_FIELD45 = "0087";
        public const string MISSING_DATA_FIELD35 = "0088";
        public const string MISSING_DATA_FIELD123 = "0089";
        public const string APPROVED_PARTIAL_AMOUNT = "0090";
        public const string MISSING_ICC_TAG_9F03 = "0091";
        public const string MISSING_ICC_TAG_9F02 = "0092";
        public const string MISSING_ICC_TAG_95 = "0093";
        public const string MISSING_ICC_TAG_9F1A = "0094";
        public const string MISSING_ICC_TAG_5F2A = "0095";
        public const string MISSING_ICC_TAG_9A = "0096";
        public const string MISSING_ICC_TAG_9C = "0097";
        public const string MISSING_ICC_TAG_9F37 = "0098";
        public const string MISSING_ICC_TAG_82 = "0099";
        public const string MISSING_ICC_TAG_9F36 = "0100";
        public const string MISSING_ICC_TAG_9F10 = "0101";
        public const string MISSING_ICC_TAG_9F26 = "0102";
        public const string MISSING_ICC_TAG_84 = "0103";
        public const string MISSING_ICC_TAG_C0 = "0104";
        public const string MISSING_FIELD_14 = "0105";
        public const string CVV1_VERIFICATION_FAILED = "0106";
        public const string CVV2_VERIFICATION_FAILED = "0107";
        public const string iCVV_VERIFICATION_FAILED = "0108";
        public const string MISSING_CVV2_DATA_IN_FIELD123 = "0109";
        public const string NO_KEY_FOUND = "0110";
        public const string PRE_PERSONALIZED = "0111";
        public const string PERSONALIZED = "0112";
        public const string DELIVERED = "0113";
        public const string TRANSFER = "0114";
        public const string TO_BE_PRINTED = "0115";
        public const string SENT_TO_PERSONALIZATION = "0116";
        public const string THIS_CARD_ALREADY_TRANSFER = "0117";
        public const string INVALID_CARD_TYPE = "0118";
        public const string BATCH_SETTLEMENT_FAILED = "0119";
        public const string ACTIVATION_IS_NOT_ALLOWED_FOR_THIS_CARD = "0120";
        public const string INVALID_CARD_STATUS = "0123";
        public const string EXCEEDS_PER_TRANSACTION_AMOUNT_MAX_LIMIT = "0124";
        public const string EXCEEDS_DAILY_TRANSACTION_TOTAL_AMOUNT_LIMIT = "0125";
        public const string MISMATCH_DESFIRE_UNIQUE_ID = "0137";
        public const string CARD_IS_ALREADY_ACTIVE = "0138";

        #region HSM RESPONSE CODES
        public const string HSM_GENERIC_ERROR = "H099";
        public const string PIN_VERIFICATION_FAILURE = "H001";
        public const string ARQC_TC_AAC_VERIFICATION_FAILED = "H101";
        public const string CVV_CVC_VERIFICATION_FAILURE = "H201";
        public const string DCVV_VERIFICATION_FAILURE = "H301";
        public const string INVALID_MODE_FLAG_FIELD = "H002";
        public const string INVALID_INPUT_FORMAT_FLAG_FIELD = "H003";
        public const string MODE_FLAG_ERROR = "H004";
        public const string INVALID_OUTPUT_FORMAT_FLAG_FIELD = "H104";
        public const string INVALID_KEY_TYPE_FIELD = "H005";
        public const string UNRECOGNISED_SCHEME_VERSION_ID_OR_KEY_DERIVATION_METHOD = "H105";
        public const string UNRECOGNIZED_SCHEME_ID = "H205";
        public const string INVALID_MESSAGE_LENGTH_FIELD = "H006";
        public const string INVALID_OFFSET = "H106";
        public const string INVALID_CIPHER_TEXT_MESSAGE_LENGTH_PARAMETER = "H007";
        public const string CIPHER_TEXT_MESSAGE_LENGTH_ERROR = "H008";
        public const string TK_ZPK_OR_TPK_PARITY_ERROR = "H009";
        public const string ZPK_PARITY_ERROR = "H010";
        public const string TPK_PARITY_ERROR = "H110";
        public const string PINBLOCK_KEY_PARITY_ERROR = "H210";
        public const string MK_PARITY_ERROR = "H310";
        public const string CVKA_OR_B_PARITY_ERROR = "H410";
        public const string ENCRYPTION_KEY_PARITY_ERROR = "H510";
        public const string MK_AC_PARITY_ERROR = "H610";
        public const string MK_SMI_PARITY_ERROR = "H710";
        public const string PVK_PARITY_ERROR = "H011";
        public const string MK_SMC_PARITY_ERROR = "H111";
        public const string PVK_NOT_DOUBLE_LENGTH = "H027";
        public const string CVK_NOT_DOUBLE_LENGTH = "H127";
        public const string ILLEGAL_MESSAGE_FORMAT = "H035";
        public const string SOURCE_PIN_ENCRYPTION_KEY_TYPE_NOT_SET_IN_VALID_RANGE = "H050";
        public const string INVALID_MESSAGE_HEADER = "H051";
        public const string COMMAND_NOT_LICENSED = "H067";
        public const string COMMAND_DISABLED = "H068";
        public const string PINBLOCK_FORMAT_HAS_BEEN_DISALED = "H069";
        public const string PIN_LENGTH_MISMATCH = "H081";
        public const string PIN_EXISTS_IN_EITHER_GLOBAL_OR_LOCAL_EXCLUDED_PIN_TABLE = "H086";
        public const string ZMK_PARITY_ERROR = "H087";
        public const string KEY_PARITY_ERROR = "H088";
        #endregion HSM RESPONSE CODES
    }
    public static class HsmResponseCodes
    {
        public static class VerifyAnInterchangePin
        {
            public const string NoError = "00";
            public const string PinVerificationFailure = "01";
            public const string ZPKParityError = "10";
            public const string PVKParityError = "11";
            public const string PVKNotDoubleLength = "27";
            public const string CommandDisabled = "68";
            public const string PinBlockFormatHasBeenDisaled = "69";
        }

        public static class TranslatePinzpklmk
        {
            public const string NoError = "00";
            public const string ZPKParityError = "10";
            public const string CommandDisabled = "68";
            public const string PinBlockFormatHasBeenDisaled = "69";
        }

        public static class TranslatePinlmkzpk
        {
            public const string NoError = "00";
            public const string ZPKParityError = "11";
            public const string CommandDisabled = "68";
            public const string PinBlockFormatHasBeenDisaled = "69";
        }

        public static class TranslatePintpklmk
        {
            public const string NoError = "00";
            public const string TPKParityError = "10";
            public const string CommandDisabled = "68";
            public const string PinBlockFormatHasBeenDisaled = "69";
        }

        public static class GenerateAvisapvv
        {
            public const string NoError = "00";
            public const string PinBlockKeyParityError = "10";
            public const string PVKNotDoubleLength = "27";
            public const string CommandDisabled = "68";
            public const string PinLengthMismatch = "81";
            public const string PiNexistsineitherglobalorlocalExcludedPinTable = "86";
        }

        public static class VerifyAndGenerateAvisapvv
        {
            public const string NoError = "00";
            public const string PinVerificationFailure = "01";
            public const string PinBlockKeyParityError = "10";
            public const string PVKParityError = "11";
            public const string PVKNotDoubleLength = "27";
            public const string CommandDisabled = "68";
            public const string PinBlockFormatHasBeenDisaled = "69";
            public const string PinLengthMismatch = "81";
            public const string PiNexistsineitherglobalorlocalExcludedPinTable = "86";
        }

        public static class VisaArqcVerifyAndArpcGenerate
        {
            public const string NoError = "00";
            public const string ArqcTcAacVerificationFailed = "01";
            public const string ModeFlagError = "04";
            public const string UnrecognizedSchemeId = "05";
            public const string MkParityError = "10";
            public const string CommandDisabled = "68";
        }

        public static class Cvv_CvcVerify
        {
            public const string NoError = "00";
            public const string CvvCvcVerificationfailure = "01";
            public const string CvkAorBparityError = "10";
            public const string CvkNotDoubleLength = "27";
            public const string CommandDisabled = "68";
        }

        public static class Cvv_CvcGenerate
        {
            public const string NoError = "00";
            public const string CvkAorBparityError = "10";
            public const string CvkNotDoubleLength = "27";
            public const string CommandDisabled = "68";
        }

        public static class EncrypteDecrypteData
        {
            public const string NoError = "00";
            public const string InvalidModeFlagField = "02";
            public const string InvalidInputFormatFlagField = "03";
            public const string InvalidOutputFormatFlagField = "04";
            public const string InvalidKeyTypeField = "05";
            public const string InvalidMessageLengthField = "06";
            public const string EncryptionKeyParityError = "10";
            public const string IllegalMessageFormat = "35";
            public const string CommandNotLicensed = "67";
            public const string CommandDisabled = "68";
        }

        public static class VerifyADynamicCVV_CVC
        {
            public const string NoError = "00";
            public const string dCVVverificationFailure = "01";
            public const string UnrecognisedSchemeVersion_IDorKeyDerivationMethod = "05";
            public const string MkAcParityError = "10";
            public const string CommandDisabled = "68";
        }

        public static class GenerateSecureMessage
        {
            public const string NoError = "00";
            public const string ModeFlagError = "04";
            public const string UnrecognizedSchemeId = "05";
            public const string InvalidOffset = "06";
            public const string InvalidCiphertextMessageLengthParameter = "07";
            public const string CiphertextMessageLengthError = "08";
            public const string TKorZPK_TPKParityError = "09";
            public const string MK_SMIParityError = "10";
            public const string MK_SMCParityError = "11";
            public const string SourcePINEncryptionKeyTypeNotSetinValidRange = "50";
            public const string InvalidMessageHeader = "51";
            public const string CommandDisabled = "68";
            public const string PinBlockFormatHasBeenDisaled = "69";
        }

        public static class GenerateRandomPin
        {
            public const string NoError = "00";
            public const string CommandDisabled = "68";
            public const string PinLengthMismatch = "81";
        }

        public static class ImportKey
        {
            public const string NoError = "00";
            public const string KeyParityError = "01";
            public const string ZMKParityError = "10";
            public const string CommandDisabled = "68";
        }
    }
}