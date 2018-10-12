using Dapper;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Sms.Atom
{
    public class SmsRepository : RepositoryBase, ISmsRepository
    {
        public SmsRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<SMS> All()
        {
            return Connection.Query<SMS>("SELECT * FROM [NOTIFICATION].[SMS]");
        }

        public SMS Find(int id)
        {
            return Connection.Query<SMS>(
                "SELECT * FROM [NOTIFICATION].[SMS] WHERE SMS_ID = @SMS_ID",
                param: new { SMS_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(SMS entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM [NOTIFICATION].[SMS] WHERE SMS_ID = @SMS_ID",
                param: new { SMS_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(SMS entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.SMS_ID);
        }

        public void Update(SMS entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}