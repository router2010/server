using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.NetworkMessage.Atom
{
   public class NetworkMessageRepository: RepositoryBase, INetworkMessageRepository
    {
        public NetworkMessageRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<NETWORK_MESSAGES> All()
        {
            return Connection.Query<NETWORK_MESSAGES>("SELECT * FROM LOG.[NETWORK_MESSAGES]");
        }

        public NETWORK_MESSAGES Find(int id)
        {
            return Connection.Query<NETWORK_MESSAGES>(
                "SELECT * FROM LOG.[NETWORK_MESSAGES] WHERE NETWORK_MESSAGES_ID = @NETWORK_MESSAGES_ID",
                param: new { NETWORK_MESSAGES_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(NETWORK_MESSAGES entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM LOG.[NETWORK_MESSAGES] WHERE NETWORK_MESSAGES_ID = @NETWORK_MESSAGES_ID",
                param: new { NETWORK_MESSAGES_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(NETWORK_MESSAGES entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.NETWORK_MESSAGES_ID);
        }

        public void Update(NETWORK_MESSAGES entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}
