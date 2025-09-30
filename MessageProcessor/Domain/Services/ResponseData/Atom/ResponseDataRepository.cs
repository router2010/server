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
        internal static Logger.Logger LogClass = new Logger.Logger();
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

        public IEnumerable<RESPONSE_DATA> GetResponseDataByTerminalId(int terminalId, string versionNo)
        {
            try
            {
                // Parse version number
                int applicationVersionNo = Convert.ToInt16(versionNo.Substring(versionNo.Length - 3));
                int certVersion = applicationVersionNo > 125
                    ? (int)Common.Enums.CertificateVersion.NewVersion
                    : (int)Common.Enums.CertificateVersion.OldVersion;

                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Info,
                    Type = LogType.Task,
                    Message = $"GetResponseDataByTerminalId: Terminal={terminalId}, Version={versionNo}, ParsedVersion={applicationVersionNo}, CertVersion={certVersion}"
                });

                // Query certificates
                var certificates = Connection.Query<RESPONSE_DATA>(
                    @"SELECT * FROM [RESPONSE].RESPONSE_DATA WHERE (TERMINAL_ID = @TERMINAL_ID OR TERMINAL_ID IS NULL) AND TABLE_TYPE_ID NOT IN (@CERTROOT, @CERTCLIENT, @CERTKEY, @REMOTEAPP) AND IS_NEW_CERTIFICATE = @CERTIFICATEVERSION ORDER BY TABLE_TYPE_ID",
                    param: new
                    {
                        TERMINAL_ID = terminalId,
                        CERTROOT = Common.Enums.TableType.VCERTROOT,
                        CERTCLIENT = Common.Enums.TableType.VCERTCLIENT,
                        CERTKEY = Common.Enums.TableType.VCERTKEY,
                        REMOTEAPP = Common.Enums.TableType.VAPPLICATION,
                        CERTIFICATEVERSION = certVersion
                    },
                    transaction: Transaction
                ).ToList();

                return certificates;
            }
            catch (System.Exception ex)
            {
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = $"Exception in GetResponseDataByTerminalId: Terminal={terminalId}, Version={versionNo}, Exception={ex}"
                });

                return Enumerable.Empty<RESPONSE_DATA>();
            }
        }

        public IEnumerable<RESPONSE_DATA> GetAllCertificatesResponseData(string versionNo)
        {
            try
            {
                int applicationVersionNo = Convert.ToInt16(versionNo.Substring(versionNo.Length - 3));

                // Log version info
                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Info,
                    Type = LogType.Task,
                    Message = $"Version: {versionNo}, Parsed Version No: {applicationVersionNo}"
                });

                int certVersion = applicationVersionNo > 125
                    ? (int)Common.Enums.CertificateVersion.NewVersion
                    : (int)Common.Enums.CertificateVersion.OldVersion;

                // Query all matching certificates
                var certificates = Connection.Query<RESPONSE_DATA>(
                    "SELECT * FROM [RESPONSE].RESPONSE_DATA " +
                    "WHERE (TABLE_TYPE_ID = @CERTROOT OR TABLE_TYPE_ID = @CERTCLIENT OR TABLE_TYPE_ID = @CERTKEY) " +
                    "AND IS_NEW_CERTIFICATE = @CERTIFICATEVERSION " +
                    "ORDER BY TABLE_TYPE_ID",
                    param: new
                    {
                        CERTROOT = Common.Enums.TableType.VCERTROOT,
                        CERTCLIENT = Common.Enums.TableType.VCERTCLIENT,
                        CERTKEY = Common.Enums.TableType.VCERTKEY,
                        CERTIFICATEVERSION = certVersion
                    },
                    transaction: Transaction
                ).ToList(); // Convert to list to iterate multiple times

                return certificates;
            }
            catch (System.Exception ex)
            {
                int applicationVersionNo = Convert.ToInt16(versionNo.Substring(versionNo.Length - 3));

                Program.LogClass.AddLog(new LogMessage
                {
                    Level = LogLevel.Exception,
                    Type = LogType.Task,
                    Message = $"GetAllCertificatesResponseData: applicationVersionNo={applicationVersionNo}, versionNo={versionNo}, exception={ex}"
                });

                return Enumerable.Empty<RESPONSE_DATA>();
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