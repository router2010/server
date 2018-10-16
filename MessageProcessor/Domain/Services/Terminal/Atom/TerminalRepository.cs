using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.Terminal.Atom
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
            return Connection.Query<TERMINAL>("SELECT * FROM CARDIX.[TERMINAL] WHERE TERMINAL_ID = @TERMINAL_ID",
                param: new { TERMINAL_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public TERMINAL GetTerminalByTerminalCodeAndSerialNo(string terminalCode, string serialNo)
        {
            //return Connection.Query<TERMINAL>(
            //    "SELECT * FROM CARDIX.[TERMINAL] WHERE SERIAL_NO = @SERIAL_NO",
            //    param: new { SERIAL_NO = serialNo },
            //    transaction: Transaction
            //).FirstOrDefault();

            string sql = "SELECT * FROM CARDIX.TERMINAL T INNER JOIN CARDIX.CONTACTINFO C ON C.OBJECT_ID = T.TERMINAL_ID AND C.OBJECTTYPE_ID = 4 INNER JOIN CARDIX.MERCHANT M ON M.MERCHANT_ID = T.MERCHANT_ID WHERE T.TERMINAL_CODE=@TERMINAL_CODE AND T.SERIAL_NO = @SERIAL_NO";

            return Connection.Query<TERMINAL, CONTACTINFO, MERCHANT, TERMINAL>(sql,
                (terminal, contactInfo, merchant) =>
                {
                    terminal.CONTACTINFO = contactInfo;
                    terminal.MERCHANT = merchant;
                    return terminal;
                },
                splitOn: "CONTACTINFO_ID,MERCHANT_ID",
                param: new
                {
                    TERMINAL_CODE = terminalCode,
                    SERIAL_NO = serialNo
                },
                transaction: Transaction).FirstOrDefault();
        }

        public TERMINAL GetTerminalBySerialNo(string serialNo)
        {
            string sql = "SELECT * FROM CARDIX.TERMINAL T INNER JOIN CARDIX.CONTACTINFO C ON C.OBJECT_ID = T.TERMINAL_ID AND C.OBJECTTYPE_ID = 4 INNER JOIN CARDIX.MERCHANT M ON M.MERCHANT_ID = T.MERCHANT_ID WHERE T.SERIAL_NO = @SERIAL_NO";

            return Connection.Query<TERMINAL, CONTACTINFO, MERCHANT, TERMINAL>(sql,
                (terminal, contactInfo, merchant) =>
                {
                    terminal.CONTACTINFO = contactInfo;
                    terminal.MERCHANT = merchant;
                    return terminal;
                },
                splitOn: "CONTACTINFO_ID,MERCHANT_ID",
                param: new
                { 
                    SERIAL_NO = serialNo
                },
                transaction: Transaction).FirstOrDefault();
        }

        public void Add(TERMINAL entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute("DELETE FROM CARDIX.[TERMINAL] WHERE TERMINAL_ID = @TERMINAL_ID",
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