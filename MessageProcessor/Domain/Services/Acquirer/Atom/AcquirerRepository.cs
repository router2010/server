using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Acquirer.Atom
{
    public class AcquirerRepository : RepositoryBase, IAcquirerRepository
    {
        public AcquirerRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<ACQUIRER> All()
        {
            return Connection.Query<ACQUIRER>("SELECT * FROM [CARDIX].[ACQUIRER]");
        }

        public ACQUIRER Find(int id)
        {
            return Connection.Query<ACQUIRER>("SELECT * FROM [CARDIX].[ACQUIRER] WHERE ACQUIRER_ID = @ACQUIRER_ID",
                param: new { ACQUIRER_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public IEnumerable<ACQUIRER> GetAcquirerInTerminalAcquirerMapByTerminalId(int terminalId)
        {
            return Connection.Query<ACQUIRER>(
                "SELECT A.ACQUIRER_ID,A.NAME,A.DISPLAY_NAME,A.SHORT_NAME,A.ACQUIRER_CODE,A.[STATUS] " +
                "FROM [CARDIX].[TERMINAL_ACQUIRER_MAP] AS T " +
                "INNER JOIN [CARDIX].[ACQUIRER] AS A ON T.ACQUIRER_ID = A.ACQUIRER_ID " +
                "WHERE T.TERMINAL_ID = @TERMINAL_ID " +
                "GROUP BY A.ACQUIRER_ID,A.NAME,A.DISPLAY_NAME,A.SHORT_NAME,A.ACQUIRER_CODE,A.[STATUS]",
                param: new { TERMINAL_ID = terminalId },
                transaction: Transaction
            ).ToList();
        }

        public void Add(ACQUIRER entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute("DELETE FROM [CARDIX].ACQUIRER WHERE ACQUIRER_ID = @ACQUIRER_ID",
                param: new { ACQUIRER_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(ACQUIRER entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.ACQUIRER_ID);
        }

        public void Update(ACQUIRER entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}