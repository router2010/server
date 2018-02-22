using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Entities;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.Terminal.Atom
{
    public class TerminalRepository : RepositoryBase, ITerminalRepository
    {
        public TerminalRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<TERMINAL> All()
        {
            return Connection.Query<TERMINAL>("SELECT * FROM CARDIX.[TERMINAL]");
        }

        public TERMINAL Find(int id)
        {
            return Connection.Query<TERMINAL>(
                "SELECT * FROM CARDIX.[TERMINAL] WHERE TERMINAL_ID = @TERMINAL_ID",
                param: new { TERMINAL_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public TERMINAL GetTerminalBySerialNo(string serialNo)
        {
            return Connection.Query<TERMINAL>(
                "SELECT * FROM CARDIX.[TERMINAL] WHERE SERIAL_NO = @SERIAL_NO",
                param: new { SERIAL_NO = serialNo },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public void Add(TERMINAL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM CARDIX.[TERMINAL] WHERE TERMINAL_ID = @TERMINAL_ID",
                param: new { TERMINAL_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(TERMINAL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.TERMINAL_ID);
        }

        public void Update(TERMINAL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}