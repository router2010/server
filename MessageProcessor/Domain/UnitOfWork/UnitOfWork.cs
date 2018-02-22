using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.NetworkMessage;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.NetworkMessage.Atom;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseCode;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseCode.Atom;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseData;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.ResponseData.Atom;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.Terminal;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Services.Terminal.Atom;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private IDbConnection _connection;
        private IDbTransaction _transaction;
        private IResponseCodesRepository _responseCodesRepository;
        private INetworkMessageRepository _networkMessageRepository;
        private ITerminalRepository _terminalRepository;
        private IResponseDataRepository _responseDataRepository;
        private bool _disposed;

        public UnitOfWork()
        {
            _connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();
        }

        public IResponseCodesRepository ResponseCodesRepository
        {
            get { return _responseCodesRepository ?? (_responseCodesRepository = new ResponseCodesRepository(_transaction)); }
        }

        public INetworkMessageRepository NetworkMessageRepository
        {
            get { return _networkMessageRepository ?? (_networkMessageRepository = new NetworkMessageRepository(_transaction)); }
        }

        public ITerminalRepository TerminalRepository { get { return _terminalRepository ?? (_terminalRepository = new TerminalRepository(_transaction)); } }
        public IResponseDataRepository ResponseDataRepository { get { return _responseDataRepository ?? (_responseDataRepository = new ResponseDataRepository(_transaction)); } }

        public void Commit()
        {
            try
            {
                _transaction.Commit();
            }
            catch
            {
                _transaction.Rollback();
                throw;
            }
            finally
            {
                _transaction.Dispose();
                _transaction = _connection.BeginTransaction();
                resetRepositories();
            }
        }

        private void resetRepositories()
        {
            _responseCodesRepository = null;
        }

        public void Dispose()
        {
            dispose(true);
            GC.SuppressFinalize(this);
        }

        private void dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    if (_transaction != null)
                    {
                        _transaction.Dispose();
                        _transaction = null;
                    }
                    if (_connection != null)
                    {
                        _connection.Dispose();
                        _connection = null;
                    }
                }
                _disposed = true;
            }
        }

        ~UnitOfWork()
        {
            dispose(false);
        }
    }
}