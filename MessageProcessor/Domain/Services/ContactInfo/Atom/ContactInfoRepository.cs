using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions; 
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.ContactInfo.Atom
{
    public class ContactInfoRepository : RepositoryBase, IContactInfoRepository
    {
        public ContactInfoRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<CONTACTINFO> All()
        {
            return Connection.Query<CONTACTINFO>("SELECT * FROM [CARDIX].[CONTACTINFO]");
        }

        public CONTACTINFO Find(int id)
        {
            return Connection.Query<CONTACTINFO>(
                "SELECT * FROM [CARDIX].[CONTACTINFO] WHERE CONTACTINFO_ID = @CONTACTINFO_ID",
                param: new { CONTACTINFO_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public CONTACTINFO Find(int objectId, int objectType)
        {
            return Connection.Query<CONTACTINFO>(
                "SELECT * FROM [CARDIX].[CONTACTINFO] WHERE OBJECTTYPE_ID = @OBJECTTYPE_ID and OBJECT_ID=@OBJECT_ID",
                param: new
                {
                    OBJECTTYPE_ID = objectType,
                    OBJECT_ID = objectId
                },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(CONTACTINFO entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM [CARDIX].[CONTACTINFO] WHERE CONTACTINFO_ID = @CONTACTINFO_ID",
                param: new { CONTACTINFO_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(CONTACTINFO entity)
        {

            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.CONTACTINFO_ID);
        }

        public void Update(CONTACTINFO entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}