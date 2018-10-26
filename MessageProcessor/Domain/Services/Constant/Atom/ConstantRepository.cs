using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Constant.Atom
{
    public class ConstantRepository : RepositoryBase, IConstantRepository
    {
        public ConstantRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<CONSTANT> All()
        {
            return Connection.Query<CONSTANT>("SELECT * FROM [CARDIX].[CONSTANT]");
        }

        public CONSTANT Find(int id)
        {
            return Connection.Query<CONSTANT>(
                "SELECT * FROM [CARDIX].[CONSTANT] WHERE CONSTANT_ID = @CONSTANT_ID",
                param: new { CONSTANT_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public IEnumerable<CONSTANT> Find(string constantName)
        {
            return Connection.Query<CONSTANT>(
                "SELECT * FROM [CARDIX].[CONSTANT] WHERE CONSTANT_NAME = @CONSTANT_NAME",
                param: new { CONSTANT_NAME = constantName },
                transaction: Transaction
            ).ToList();
        }

        public void Add(CONSTANT entity)
        {
            if(entity == null)
            throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM [CARDIX].[CONSTANT] WHERE CONSTANT_ID = @CONSTANT_ID",
                param: new { CONSTANT_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(CONSTANT entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.CONSTANT_ID);
        }

        public void Update(CONSTANT entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}