using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseData.Atom
{
    public class ResponseDataRepository : RepositoryBase, IResponseDataRepository
    {
        public ResponseDataRepository(IDbTransaction transaction) : base(transaction)
        {
        }

        public IEnumerable<RESPONSE_DATA> All()
        {
            return Connection.Query<RESPONSE_DATA>("SELECT * FROM [RESPONSE].RESPONSE_DATA");
        }

        public RESPONSE_DATA Find(int id)
        {
            return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE RESPONSE_DATA_ID = @RESPONSE_DATA_ID",
                param: new { RESPONSE_DATA_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public IEnumerable<RESPONSE_DATA> GetResponseDataByTerminalId(int terminalId)
        {
            return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE (TERMINAL_ID = @TERMINAL_ID OR TERMINAL_ID IS NULL)",
                param: new { TERMINAL_ID = terminalId },
                transaction: Transaction
            );
        }

        public void Add(RESPONSE_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM [RESPONSE].RESPONSE_DATA WHERE RESPONSE_DATA_ID = @RESPONSE_DATA_ID",
                param: new { RESPONSE_DATA_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(RESPONSE_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.RESPONSE_DATA_ID);
        }

        public void Update(RESPONSE_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}
