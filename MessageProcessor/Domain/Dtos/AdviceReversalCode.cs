namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class AdviceReversalCode
    {
        public AdviceReversalCode()
        {

        }
        public AdviceReversalCode(string fieldValue)
        {
            if (string.IsNullOrEmpty(fieldValue)) return;

            Code = fieldValue;

            switch (fieldValue.Substring(0, 2))
            {
                case "80":
                    ReversalCode = fieldValue.Substring(2, 2);
                    break;
                case "40":
                    AdviceCode = fieldValue.Substring(2, 2);
                    break;
                case "C0":
                    ReversalCode = fieldValue.Substring(2, 2);
                    AdviceCode = fieldValue.Substring(4, 2);
                    break;
                default:
                    break;
            }
        }

        public string ReversalCode { get; set; }
        public string AdviceCode { get; set; }
        public string Code { get; set; }

        public override string ToString()
        {
            return Code;
        }
    }
}