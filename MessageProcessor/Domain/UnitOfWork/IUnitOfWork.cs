using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.HsmEnigma;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ITransactionRepository TransactionRepository { get; set; }

        IHsmEnigmaRepository HsmEnigmaRepository { get; set; }

        ///// <summary>
        ///// Saves all pending changes
        ///// </summary>
        ///// <returns>The number of objects in an Added, Modified, or Deleted state</returns>
        //int Commit();
    }
}