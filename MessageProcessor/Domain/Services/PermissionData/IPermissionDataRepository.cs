using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.Services.NetworkMessage.Model;

namespace Verisoft.CardixNET.TMS.Domain.Services.PermissionData
{
    public interface IPermissionDataRepository
    {
        IEnumerable<PERMISSION_DATA> All();
        IEnumerable<PermissionDataModel> GetPermissionDataByObjectType(int objectType);
        IEnumerable<PermissionDataModel> GetPermissionDataByObjectTypeAndObjectId(int objectType, int objectId);
        PERMISSION_DATA Find(int id);
        void Add(PERMISSION_DATA entity);
        void Remove(int id);
        void Remove(PERMISSION_DATA entity);
        void Update(PERMISSION_DATA entity);
    }
}