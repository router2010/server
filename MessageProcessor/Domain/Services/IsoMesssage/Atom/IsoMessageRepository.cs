using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage.Model;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;

namespace Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage.Atom
{
    public class IsoMessageRepository : RepositoryBase, IIsoMessageRepository
    {
        public IsoMessageRepository(IDbTransaction transaction) : base(transaction)
        {

        }

        public IEnumerable<ISO_MESSAGE> All()
        {
            return Connection.Query<ISO_MESSAGE>("SELECT * FROM CARDIX.[ISO_MESSAGE]");
        }

        public ISO_MESSAGE Find(long id)
        {
            return Connection.Query<ISO_MESSAGE>("SELECT * FROM CARDIX.[ISO_MESSAGE] WHERE ISO_MESSAGE_ID = @ISO_MESSAGE_ID",
                param: new { ISO_MESSAGE_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public long Add(ISO_MESSAGE entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
            return entity.ISO_MESSAGE_ID;
        }

        public void Remove(long id)
        {
            Connection.Execute("DELETE FROM CARDIX.[ISO_MESSAGE] WHERE ISO_MESSAGE_ID = @ISO_MESSAGE_ID",
                param: new { ISO_MESSAGE_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(ISO_MESSAGE entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.ISO_MESSAGE_ID);
        }

        public void Update(ISO_MESSAGE entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }

        public void Insert(string query)
        {
            Connection.Execute(query, transaction: Transaction);
        }
        
        public List<TransactionDetailModel> TransactionDetails(string serialNo, string BatchTrackId)
        {
            if (string.IsNullOrEmpty(serialNo) || string.IsNullOrEmpty(BatchTrackId))
                return null;

            var result = Connection.Query<TransactionDetailModel>(@"SELECT DISTINCT CASE WHEN ID.MTI != '0400' THEN '0200'  ELSE ID.MTI END AS MTI, 
                           SUBSTRING(ID.F_03, 1, 4) + '00' as PROC_CODE, 
						   ISNULL( REPLACE( REPLACE(ID63_01.VALUE, '*KÓPIA*', ''), '*COPY*', ''), ISNULL(CST.CONSTANT_DISPLAY, '') ) as TXN_TYPE,
                           ID.F_02 as CARD_NO, ID.F_04 as AMOUNT,
                           ISNULL( ID63_26.VALUE, '' ) as TIP_AMOUNT,
                           ID.F_22 as ENTRY_MODE, ID.F_41 as TERMINAL_ID, 
                           CURR.ALPHABETICCODE as CURRENCY,
                           ID63_02.VALUE as AUTH_NO, ID63_04.VALUE as INVOICE, 
                           --ID63_05.VALUE as RESP_CODE_HOST, 
						   --ID63_06.VALUE as RESP_MSG_HOST, 
                           --ID63_07.VALUE as RESP_CODE_DEV, 
						   ID.F_39 as RESP_CODE, 
                           ID63_11.VALUE as TRAN_DATE, ID63_12.VALUE as TRAN_TIME, 
                           ID63_18.VALUE as BATCH, ID63_19.VALUE as TRACE
                                    FROM [CARDIX].[ISO_MESSAGE_DETAIL] ID
	                                      LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_01
                                           ON ID.ISO_MESSAGE_ID = ID63_01.ISO_MESSAGE_ID
                                           AND ID63_01.TAG = '01'
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_02
                                           ON ID.ISO_MESSAGE_ID = ID63_02.ISO_MESSAGE_ID
                                           AND ID63_02.TAG = '02'
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_04
                                           ON ID.ISO_MESSAGE_ID = ID63_04.ISO_MESSAGE_ID
                                           AND ID63_04.TAG = '04'
                                           --LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_05
                                           --ON ID.ISO_MESSAGE_ID = ID63_05.ISO_MESSAGE_ID
                                           --AND ID63_05.TAG = '05'
                                           --LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_06
                                           --ON ID.ISO_MESSAGE_ID = ID63_06.ISO_MESSAGE_ID
                                           --AND ID63_06.TAG = '06'
                                           --LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_07
                                           --ON ID.ISO_MESSAGE_ID = ID63_07.ISO_MESSAGE_ID
                                           --AND ID63_07.TAG = '07'
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_11
                                           ON ID.ISO_MESSAGE_ID = ID63_11.ISO_MESSAGE_ID
                                           AND ID63_11.TAG = '11'
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_12
                                           ON ID.ISO_MESSAGE_ID = ID63_12.ISO_MESSAGE_ID
                                           AND ID63_12.TAG = '12'
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_18
                                           ON ID.ISO_MESSAGE_ID = ID63_18.ISO_MESSAGE_ID
                                           AND ID63_18.TAG = '18'
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_19
                                           ON ID.ISO_MESSAGE_ID = ID63_19.ISO_MESSAGE_ID
                                           AND ID63_19.TAG = '19'
                                           LEFT OUTER JOIN [CARDIX].[CONSTANT] CST
                                           ON CST.[CONSTANT_NAME] = 'PROC_CODE' AND CST.[CONSTANT_VALUE] = SUBSTRING(ID.F_03, 1, 4) + '00'
                                           LEFT OUTER JOIN [CARDIX].[CURRENCY] CURR
                                           ON CURR.[NUMERICCODE] = ID.F_49 
                                           LEFT OUTER  JOIN [CARDIX].[ISO_MESSAGE_F63_DETAIL] ID63_26
                                           ON ID.ISO_MESSAGE_ID = ID63_26.ISO_MESSAGE_ID
                                           AND ID63_26.TAG = '26'
                                    WHERE ID.F_60 = @BATCH_TRACK_ID
                                    AND ID.F_39 = '00'
                                    AND ID.MTI != '0400'
                                    AND ID.F_42 = @SERIAL_NO
                                    ORDER BY BATCH asc, TRACE asc, PROC_CODE asc",
             param: new { BATCH_TRACK_ID = BatchTrackId,
                          SERIAL_NO=serialNo
             },
             transaction: Transaction );

            if (result == null)
                return null;

            return result.ToList();
        }
    }
}