using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Application.Atom
{
    public class ApplicationRepository : RepositoryBase, IApplicationRepository
    {
        public ApplicationRepository(IDbTransaction transaction) : base(transaction)
        {
        }

        public IEnumerable<APPLICATION> All()
        {
            return Connection.Query<APPLICATION>("SELECT * FROM [CARDIX].[APPLICATION]");
        }

      

        public APPLICATION GetLastApplicationByStatus(int status)
        {
            return Connection.Query<APPLICATION>(
                "SELECT * FROM [CARDIX].[APPLICATION] WHERE [STATUS] = @Status ORDER BY [APPLICATION_ID] DESC",
                param: new { Status = status },
                transaction: Transaction
            ).FirstOrDefault();

        }

       
    }
}