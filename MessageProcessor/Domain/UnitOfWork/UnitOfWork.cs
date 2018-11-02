using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Verisoft.CardixNET.TMS.Domain.Services.Currency;
using Verisoft.CardixNET.TMS.Domain.Services.Currency.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.Email;
using Verisoft.CardixNET.TMS.Domain.Services.Email.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage;
using Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.NetworkMessage;
using Verisoft.CardixNET.TMS.Domain.Services.NetworkMessage.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.ResponseCode;
using Verisoft.CardixNET.TMS.Domain.Services.ResponseCode.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.ResponseData;
using Verisoft.CardixNET.TMS.Domain.Services.ResponseData.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.Sms;
using Verisoft.CardixNET.TMS.Domain.Services.Sms.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.Terminal;
using Verisoft.CardixNET.TMS.Domain.Services.Terminal.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.TableVersions;
using Verisoft.CardixNET.TMS.Domain.Services.TableVersions.Atom;
using Verisoft.CardixNET.TMS.Domain.Services.Application;
using Verisoft.CardixNET.TMS.Domain.Services.Application.Atom;

namespace Verisoft.CardixNET.TMS.Domain.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private IDbConnection _connection;
        private IDbTransaction _transaction;
        private IResponseCodesRepository _responseCodesRepository;
        private INetworkMessageRepository _networkMessageRepository;
        private ITerminalRepository _terminalRepository;
        private IResponseDataRepository _responseDataRepository;
        private IIsoMessageRepository _isoMessageRepository;
        private ISmsRepository _smsRepository;
        private ICurrencyRepository _currencyRepository;
        private IEmailRepository _emailRepository;
        private ITableVersionsRepository _tableversionsRepository;
        private IApplicationRepository _applicationRepository;
        private bool _disposed;

        public UnitOfWork()
        {
            _connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();
        }

        public IApplicationRepository ApplicationRepository
        {
            get { return _applicationRepository ?? (_applicationRepository = new ApplicationRepository(_transaction)); }
        }

        public IResponseCodesRepository ResponseCodesRepository
        {
            get { return _responseCodesRepository ?? (_responseCodesRepository = new ResponseCodesRepository(_transaction)); }
        }
        public INetworkMessageRepository NetworkMessageRepository
        {
            get { return _networkMessageRepository ?? (_networkMessageRepository = new NetworkMessageRepository(_transaction)); }
        }

        public ITerminalRepository TerminalRepository
        {
            get { return _terminalRepository ?? (_terminalRepository = new TerminalRepository(_transaction)); }
        }

        public IResponseDataRepository ResponseDataRepository
        {
            get { return _responseDataRepository ?? (_responseDataRepository = new ResponseDataRepository(_transaction)); }
        }

        public IIsoMessageRepository IsoMessageRepository
        {
            get { return _isoMessageRepository ?? (_isoMessageRepository = new IsoMessageRepository(_transaction)); }
        }

        public ISmsRepository SmsRepository
        {
            get { return _smsRepository ?? (_smsRepository = new SmsRepository(_transaction)); }
        }

        public ICurrencyRepository CurrencyRepository
        {
            get { return _currencyRepository ?? (_currencyRepository = new CurrencyRepository(_transaction)); }
        }

        public IEmailRepository EmailRepository
        {
            get { return _emailRepository ?? (_emailRepository = new EmailRepository(_transaction)); }
        }

        public ITableVersionsRepository TableVersionsRepository
        {
            get { return _tableversionsRepository ?? (_tableversionsRepository = new TableVersionsRepository(_transaction)); }
        }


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
            _networkMessageRepository = null;
            _terminalRepository = null;
            _responseDataRepository = null;
            _isoMessageRepository = null;
            _smsRepository = null;
            _currencyRepository = null;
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