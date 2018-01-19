namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class HsmResponses
    {
        public string Arpc { get; set; }
        public string ArqcOrTcOrAac { get; set; }
        public string Mac { get; set; }
        public string CipherText { get; set; }
        public string PinScript { get; set; }
        public string EPinLmk { get; set; }
        public string Pvv { get; set; }
        public string CvvOrCvc { get; set; }
        public string EncryptedData { get; set; }
        public string DecryptedData { get; set; }
        public string PinBlock { get; set; }
        public string KeyUnderLmk { get; set; }
        public string KCV { get; set; }
    }
}