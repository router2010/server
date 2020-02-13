using System.Collections.Generic;
using Verisoft.CardixNET.TMS.Domain.Entities; 

namespace Verisoft.CardixNET.TMS.Domain.Services.FlyLibActivation
{
    public interface IFlyLibActivationRepository
    {
        IEnumerable<FLYLIB_ACTIVATION> All();
        FLYLIB_ACTIVATION Find(int id);
        void Add(FLYLIB_ACTIVATION entity);
        void Remove(int id);
        void Remove(FLYLIB_ACTIVATION entity);
        void Update(FLYLIB_ACTIVATION entity);
    }
}