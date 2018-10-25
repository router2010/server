using Dapper;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.TableVersions.Atom
{
    public class TableVersionsRepository : RepositoryBase, ITableVersionsRepository
    {
        public TableVersionsRepository(IDbTransaction transaction) : base(transaction)
        {
        }

        public IEnumerable<TABLE_VERSIONS> All()
        {
            return Connection.Query<TABLE_VERSIONS>("SELECT * FROM [CARDIX].[TABLE_VERSIONS]");
        }

        public TABLE_VERSIONS Find(int id)
        {
            return Connection.Query<TABLE_VERSIONS>(
                "SELECT * FROM [CARDIX].[TABLE_VERSIONS] WHERE VERSION_ID = @VERSIONID",
                param: new { VERSIONID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public TABLE_VERSIONS FindByTableType(int tableType)
        {
            return Connection.Query<TABLE_VERSIONS>(
                "SELECT * FROM [CARDIX].[TABLE_VERSIONS] WHERE [TABLE_ID] = @TableID",
                param: new { TableID = tableType },
                transaction: Transaction
            ).FirstOrDefault();
        }

       
    }
}