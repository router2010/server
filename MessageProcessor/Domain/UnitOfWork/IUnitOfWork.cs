using System;
using Verisoft.CardixNET.TMS.Domain.Services.Currency;
using Verisoft.CardixNET.TMS.Domain.Services.Email;
using Verisoft.CardixNET.TMS.Domain.Services.IsoMesssage;
using Verisoft.CardixNET.TMS.Domain.Services.NetworkMessage;
using Verisoft.CardixNET.TMS.Domain.Services.ResponseCode;
using Verisoft.CardixNET.TMS.Domain.Services.ResponseData;
using Verisoft.CardixNET.TMS.Domain.Services.Sms;
using Verisoft.CardixNET.TMS.Domain.Services.Terminal;
using Verisoft.CardixNET.TMS.Domain.Services.TableVersions;
using Verisoft.CardixNET.TMS.Domain.Services.Application;

namespace Verisoft.CardixNET.TMS.Domain.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IResponseCodesRepository ResponseCodesRepository { get; }

        INetworkMessageRepository NetworkMessageRepository { get; }

        ITerminalRepository TerminalRepository { get; }

        IResponseDataRepository ResponseDataRepository { get; }

        IIsoMessageRepository IsoMessageRepository { get; }

        ISmsRepository SmsRepository { get; }

        ICurrencyRepository CurrencyRepository { get; }

        IEmailRepository EmailRepository { get; }
 
        ITableVersionsRepository TableVersionsRepository { get; }

        IApplicationRepository ApplicationRepository { get; }

        void Commit();
    }
}