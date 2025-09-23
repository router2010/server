using Dapper;
using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Verisoft.CardixNET.TMS.Common;
using Verisoft.CardixNET.TMS.Domain.Dtos;
using Verisoft.CardixNET.TMS.Domain.Entities;
using Verisoft.CardixNET.TMS.Domain.UnitOfWork;
using Verisoft.CardixNET.TMS.Helper;
using Verisoft.CardixNET.TMS.Model;
using Verisoft.Logger;

namespace Verisoft.CardixNET.TMS.Domain.Services.ResponseData.Atom
{
    public class ResponseDataRepository : RepositoryBase, IResponseDataRepository
    {
        public ResponseDataRepository(IDbTransaction transaction) : base(transaction)
        {
        }

        public IEnumerable<RESPONSE_DATA> All()
        {
            return Connection.Query<RESPONSE_DATA>("SELECT * FROM [RESPONSE].RESPONSE_DATA");
        }

        public RESPONSE_DATA Find(int id)
        {
            return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE RESPONSE_DATA_ID = @RESPONSE_DATA_ID",
                param: new { RESPONSE_DATA_ID = id },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public RESPONSE_DATA Find(int tableType, int terminalId)
        {
            return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE TABLE_TYPE_ID = @TABLE_TYPE_ID and TERMINAL_ID=@TERMINAL_ID",
                param: new
                {
                    TABLE_TYPE_ID = tableType,
                    TERMINAL_ID = terminalId
                },
                transaction: Transaction
            ).FirstOrDefault();
        }

        public IEnumerable<RESPONSE_DATA> GetResponseDataByTerminalId(int terminalId)
        {
            return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE (TERMINAL_ID = @TERMINAL_ID OR TERMINAL_ID IS NULL ) AND (TABLE_TYPE_ID != @CERTROOT AND TABLE_TYPE_ID != @CERTCLIENT AND TABLE_TYPE_ID != @CERTKEY AND TABLE_TYPE_ID != @REMOTEAPP)",
                param: new
                {
                    TERMINAL_ID = terminalId,
                    CERTROOT = Common.Enums.TableType.VCERTROOT,
                    CERTCLIENT = Common.Enums.TableType.VCERTCLIENT,
                    CERTKEY = Common.Enums.TableType.VCERTKEY,
                    REMOTEAPP = Common.Enums.TableType.VAPPLICATION
                },
                transaction: Transaction
            );
        }

        public IEnumerable<RESPONSE_DATA> GetAllCertificatesResponseData(string versionNo)
        {
            try
            {
                int applicationVersionNo = Convert.ToInt16(versionNo.Substring(versionNo.Length - 3));
                if (applicationVersionNo > 122)
                {
                    return Connection.Query<RESPONSE_DATA>(
                    "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE (TABLE_TYPE_ID = @CERTROOT OR TABLE_TYPE_ID = @CERTCLIENT OR TABLE_TYPE_ID = @CERTKEY) AND IS_NEW_CERTIFICATE = @CERTIFICATEVERSION",
                    param: new
                    {
                        CERTROOT = Common.Enums.TableType.VCERTROOT,
                        CERTCLIENT = Common.Enums.TableType.VCERTCLIENT,
                        CERTKEY = Common.Enums.TableType.VCERTKEY,
                        CERTIFICATEVERSION = Common.Enums.CertificateVersion.NewVersion
                    },
                    transaction: Transaction
                );
                }
                else
                {
                return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE (TABLE_TYPE_ID = @CERTROOT OR TABLE_TYPE_ID = @CERTCLIENT OR TABLE_TYPE_ID = @CERTKEY) AND IS_NEW_CERTIFICATE = @CERTIFICATEVERSION",
                param: new
                {
                    CERTROOT = Common.Enums.TableType.VCERTROOT,
                    CERTCLIENT = Common.Enums.TableType.VCERTCLIENT,
                    CERTKEY = Common.Enums.TableType.VCERTKEY,
                    CERTIFICATEVERSION = Common.Enums.CertificateVersion.OldVersion
                },
                transaction: Transaction
                );}
            }
            catch (System.Exception ex)
            {
                int applicationVersionNo = Convert.ToInt16(versionNo.Substring(versionNo.Length - 3));
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = string.Format("GetAllCertificatesResponseData:{0}-{0}-{0}", applicationVersionNo ,versionNo, ex)
                });
                return null;
            }
        }
        public IEnumerable<RESPONSE_DATA> GetApplicationsResponseDate()
        {
            return Connection.Query<RESPONSE_DATA>(
                "SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE (TABLE_TYPE_ID = @REMOTEAPP )",
                param: new
                {
                    REMOTEAPP = Common.Enums.TableType.VAPPLICATION
                },
                transaction: Transaction
            );
        }

        public void Add(RESPONSE_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Insert(entity, Transaction);
        }

        public void Remove(int id)
        {
            Connection.Execute(
                "DELETE FROM [RESPONSE].RESPONSE_DATA WHERE RESPONSE_DATA_ID = @RESPONSE_DATA_ID",
                param: new { RESPONSE_DATA_ID = id },
                transaction: Transaction
            );
        }

        public void Remove(RESPONSE_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Remove(entity.RESPONSE_DATA_ID);
        }

        public void Update(RESPONSE_DATA entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Connection.Update(entity, Transaction);
        }
    }
}