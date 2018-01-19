using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model
{
    public class AuthorizationModel
    {
        public AuthorizationModel()
        {
            Authorization = new AUTHORIZATION();
            AuthorizationMonet = new AUTHORIZATION_MONET();
            AuthorizationExtra = new AUTHORIZATION_EXTRA();
        }
        public AUTHORIZATION Authorization { get; set; }

        public AUTHORIZATION_MONET AuthorizationMonet { get; set; }

        public AUTHORIZATION_EXTRA AuthorizationExtra { get; set; }
    }
}