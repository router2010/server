using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseCode.Atom
{
    public class ResponseCodesRepository : RepositoryBase, IResponseCodesRepository
    {
        public ResponseCodesRepository(IDbTransaction transaction) : base(transaction)
        {
        }

        public IEnumerable<RESPONSE_CODES> All()
        {
            return Connection.Query<RESPONSE_CODES>("SELECT * FROM CARDIX.[RESPONSE_CODES]");
        }

        public RESPONSE_CODES Find(int id)
        {
            return Connection.Query<RESPONSE_CODES>(
                "SELECT * FROM CARDIX.[RESPONSE_CODES] WHERE RESPONSE_CODE_ID = @RESPONSE_CODE_ID",
                param: new { RESPONSE_CODE_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public RESPONSE_CODES GetResponseCodeByInternalResponseCode(string internalResponseCode)
        {
            return Connection.Query<RESPONSE_CODES>(
                "SELECT * FROM CARDIX.[RESPONSE_CODES] WHERE INTERNAL_RESPONSE_CODE = @INTERNAL_RESPONSE_CODE",
                param: new {INTERNAL_RESPONSE_CODE = internalResponseCode},
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(RESPONSE_CODES entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM CARDIX.[RESPONSE_CODES] WHERE RESPONSE_CODE_ID = @RESPONSE_CODE_ID",
                param: new { RESPONSE_CODE_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(RESPONSE_CODES entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.RESPONSE_CODE_ID);
        }

        public void Update(RESPONSE_CODES entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}