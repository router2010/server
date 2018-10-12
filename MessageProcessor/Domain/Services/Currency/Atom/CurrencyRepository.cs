using Dapper;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Currency.Atom
{
    public class CurrencyRepository : RepositoryBase, ICurrencyRepository
    {
        public CurrencyRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<CURRENCY> All()
        {
            return Connection.Query<CURRENCY>("SELECT * FROM CARDIX.[CURRENCY]");
        }

        public CURRENCY Find(string currencyCode)
        {
            return Connection.Query<CURRENCY>("SELECT * FROM CARDIX.[CURRENCY] WHERE NUMERICCODE = @NUMERICCODE",
                param: new { NUMERICCODE = currencyCode },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public CURRENCY Find(int id)
        {
            return Connection.Query<CURRENCY>("SELECT * FROM CARDIX.[CURRENCY] WHERE CURRENCY_ID = @CURRENCY_ID",
                param: new { CURRENCY_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(CURRENCY entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute("DELETE FROM CARDIX.[CURRENCY] WHERE CURRENCY_ID = @CURRENCY_ID",
                param: new { CURRENCY_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(CURRENCY entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.CURRENCY_ID);
        }

        public void Update(CURRENCY entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}