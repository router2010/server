using Dapper;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Email.Atom
{
    public class EmailRepository : RepositoryBase, IEmailRepository
    {
        public EmailRepository(IDbTransaction transaction) : base(transaction)
        {
        }

        public IEnumerable<EMAIL> All()
        {
            return Connection.Query<EMAIL>("SELECT * FROM [NOTIFICATION].[EMAIL]");
        }

        public EMAIL Find(long id)
        {
            return Connection.Query<EMAIL>(
                "SELECT * FROM [NOTIFICATION].[EMAIL] WHERE EMAIL_ID = @EMAIL_ID",
                param: new { EMAIL_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(EMAIL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(long id)
        {
            Connection.Execute(
                "DELETE FROM [NOTIFICATION].[EMAIL] WHERE EMAIL_ID = @EMAIL_ID",
                param: new { EMAIL_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(EMAIL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.EMAIL_ID);
        }

        public void Update(EMAIL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}