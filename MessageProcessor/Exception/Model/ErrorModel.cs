namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Exception.Model
{
    public class ErrorModel
    {
        public string AssemblyName { get; set; }
        public string SourceObjectName { get; set; }
        public string DestinationObjectName { get; set; }
        public string SourcePropertyName { get; set; }
        public string DestinationPropertyName { get; set; }
        public string ErrorMessage { get; set; }
        public int? PropertyId { get; set; }
        public string PropertyValue { get; set; }
        public string ResponseCode { get; set; }
    }
}