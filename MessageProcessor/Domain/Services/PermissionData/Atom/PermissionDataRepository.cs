using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.Services.NetworkMessage.Model;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.PermissionData.Atom
{
    public class PermissionDataRepository : RepositoryBase, IPermissionDataRepository
    {
        public PermissionDataRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<PERMISSION_DATA> All()
        {
            return Connection.Query<PERMISSION_DATA>("SELECT * FROM CARDIX.[PERMISSION_DATA]");
        }

        public IEnumerable<PermissionDataModel> GetPermissionDataByObjectType(int objectType)
        {
            return Connection.Query<PermissionDataModel>(
                "SELECT * FROM CARDIX.[PERMISSION_DATA] PD" +
                "INNER JOIN CARDIX.PERMISSION P ON PD.PERMISSION_ID = P.PERMISSION_ID" +
                "ORDER BY P.DISPLAYORDER WHERE PD.OBJECTTYPE_ID = @OBJECTTYPE_ID",
                param: new
                {
                    OBJECTTYPE_ID = objectType
                },
                transaction: Transaction
            ).ToList();
        }

        public IEnumerable<PermissionDataModel> GetPermissionDataByObjectTypeAndObjectId(
            int objectType,
            int objectId)
        {
            return Connection.Query<PermissionDataModel>(
                "SELECT PD.*,P.DISPLAYORDER FROM CARDIX.[PERMISSION_DATA] PD " +
                "INNER JOIN CARDIX.PERMISSION P ON PD.PERMISSION_ID = P.PERMISSION_ID " +
                "WHERE PD.OBJECTTYPE_ID = @OBJECTTYPE_ID AND PD.OBJECT_ID = @OBJECT_ID " +
                "ORDER BY P.DISPLAYORDER",
                param: new
                {
                    OBJECTTYPE_ID = objectType,
                    OBJECT_ID = objectId
                },
                transaction: Transaction
            ).ToList();
        }

        public PERMISSION_DATA Find(int id)
        {
            return Connection.Query<PERMISSION_DATA>(
                "SELECT * FROM CARDIX.[PERMISSION_DATA] WHERE PERMISSION_DATA_ID = @PERMISSION_DATA_ID",
                param: new { PERMISSION_DATA_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(PERMISSION_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute("DELETE FROM CARDIX.[PERMISSION_DATA] WHERE PERMISSION_DATA_ID = @PERMISSION_DATA_ID",
                param: new { PERMISSION_DATA_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(PERMISSION_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.PERMISSION_DATA_ID);
        }

        public void Update(PERMISSION_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}