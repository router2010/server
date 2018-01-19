using System.Collections.Generic;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Tables;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction.Model
{
    public class AuthorizationReversalModel
    {
        public AuthorizationReversalModel()
        {
            Transaction = new AUTHORIZATION();
            SubTransactionList = new List<AUTHORIZATION>();
        }

        public AUTHORIZATION Transaction { get; set; }

        public List<AUTHORIZATION> SubTransactionList { get; set; }
    }
}