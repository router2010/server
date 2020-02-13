using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.FlyLibActivation.Atom
{
    public class FlyLibActivationRepository : RepositoryBase, IFlyLibActivationRepository
    {
        public FlyLibActivationRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<FLYLIB_ACTIVATION> All()
        {
            return Connection.Query<FLYLIB_ACTIVATION>("SELECT * FROM CARDIX.[FLYLIB_ACTIVATION]");
        }

        public FLYLIB_ACTIVATION Find(int id)
        {
            return Connection.Query<FLYLIB_ACTIVATION>("SELECT * FROM CARDIX.[FLYLIB_ACTIVATION] WHERE FLYLIB_ACTIVATION_ID = @FLYLIB_ACTIVATION_ID",
                param: new { FLYLIB_ACTIVATION_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

       
        public void Add(FLYLIB_ACTIVATION entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            entity.INSERTDATE = DateTime.Now;

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute("DELETE FROM CARDIX.[FLYLIB_ACTIVATION] WHERE FLYLIB_ACTIVATION_ID = @FLYLIB_ACTIVATION_ID",
                param: new { FLYLIB_ACTIVATION_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(FLYLIB_ACTIVATION entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.FLYLIB_ACTIVATION_ID);
        }

        public void Update(FLYLIB_ACTIVATION entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}