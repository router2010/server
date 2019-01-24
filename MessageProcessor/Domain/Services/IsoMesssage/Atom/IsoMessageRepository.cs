using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage.Atom
{
    public class IsoMessageRepository : RepositoryBase, IIsoMessageRepository
    {
        public IsoMessageRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<ISO_MESSAGE> All()
        {
            return Connection.Query<ISO_MESSAGE>("SELECT * FROM CARDIX.[ISO_MESSAGE]");
        }

        public ISO_MESSAGE Find(long id)
        {
            return Connection.Query<ISO_MESSAGE>("SELECT * FROM CARDIX.[ISO_MESSAGE] WHERE ISO_MESSAGE_ID = @ISO_MESSAGE_ID",
                param: new { ISO_MESSAGE_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public long Add(ISO_MESSAGE entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
            return entity.ISO_MESSAGE_ID;
        }

        public void Remove(long id)
        {
            Connection.Execute("DELETE FROM CARDIX.[ISO_MESSAGE] WHERE ISO_MESSAGE_ID = @ISO_MESSAGE_ID",
                param: new { ISO_MESSAGE_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(ISO_MESSAGE entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.ISO_MESSAGE_ID);
        }

        public void Update(ISO_MESSAGE entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }

        public void Insert(string query)
        {
            Connection.Execute(query, transaction: Transaction);
        }
    }
}