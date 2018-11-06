using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.TerminalAcquirerMap.Atom
{
    public class TerminalAcquirerMapRepository : RepositoryBase, ITerminalAcquirerMapRepository
    {
        public TerminalAcquirerMapRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<TERMINAL_ACQUIRER_MAP> All()
        {
            return Connection.Query<TERMINAL_ACQUIRER_MAP>("SELECT * FROM [CARDIX].[TERMINAL_ACQUIRER_MAP]");
        }

        public TERMINAL_ACQUIRER_MAP Find(int id)
        {
            return Connection.Query<TERMINAL_ACQUIRER_MAP>(
                "SELECT * FROM [CARDIX].[TERMINAL_ACQUIRER_MAP] WHERE TERMINAL_ACQUIRER_MAP_ID = @TERMINAL_ACQUIRER_MAP_ID",
                param: new { TERMINAL_ACQUIRER_MAP_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public IEnumerable<TERMINAL_ACQUIRER_MAP> GetTerminalAcquirerMapByTerminalIdAndStatus(
            int terminalId, 
            int status)
        {
            return Connection.Query<TERMINAL_ACQUIRER_MAP>(
                "SELECT * FROM [CARDIX].[TERMINAL_ACQUIRER_MAP] " +
                "WHERE TERMINAL_ID = @TERMINAL_ID AND [STATUS] = @STATUS",
                param: new
                {
                    TERMINAL_ID = terminalId,
                    STATUS = status
                },
                transaction: Transaction
            ).ToList();
        }

        public void Add(TERMINAL_ACQUIRER_MAP entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM [CARDIX].[TERMINAL_ACQUIRER_MAP] WHERE TERMINAL_ACQUIRER_MAP_ID = @TERMINAL_ACQUIRER_MAP_ID",
                param: new { TERMINAL_ACQUIRER_MAP_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(TERMINAL_ACQUIRER_MAP entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.TERMINAL_ACQUIRER_MAP_ID);
        }

        public void Update(TERMINAL_ACQUIRER_MAP entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}