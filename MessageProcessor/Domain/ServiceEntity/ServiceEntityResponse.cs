using System.Collections.Generic;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.ServiceEntity
{
    public class ServiceEntityResponse<TRequestType> where TRequestType : class
    {
        private List<TRequestType> _entityDataList = new List<TRequestType>();

        public string ResponseCode
        {
            get;
            set;
        }
        public string ResponseMessage
        {
            get;
            set;
        }
        public List<TRequestType> EntityDataList
        {
            get { return _entityDataList; }

            set { _entityDataList = value; }
        }
        public TRequestType EntityData
        {
            get;
            set;
        }
        public int? MissingField { get; set; }
        public bool IsProcessed { get; set; }
        public bool IsSucceded { get; set; }
    }
}
