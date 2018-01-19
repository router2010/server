using System;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.HsmEnigma;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.MerchantCategoryCodes;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.ResponseCode;
using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dapper.Repository.Transaction;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.UnitOfWork
{
    /// <summary>
    /// The Entity Framework implementation of IUnitOfWork
    /// </summary>
    public sealed class UnitOfWork : IUnitOfWork
    {
        /// <summary>
        /// Initializes a new instance of the UnitOfWork class.
        /// </summary>
        public UnitOfWork()
        {
            TransactionRepository = new TransactionRepository();
            HsmEnigmaRepository = new HsmEnigmaRepository();
            ResponseCodeRepository = new ResponseCodeRepository();
            MerchantCategoryCodesRepository = new MerchantCategoryCodesRepository();
        }

        public ITransactionRepository TransactionRepository { get; set; }
        public IHsmEnigmaRepository HsmEnigmaRepository { get; set; }
        public IResponseCodeRepository ResponseCodeRepository { get; set; }
        public IMerchantCategoryCodesRepository MerchantCategoryCodesRepository { get; set; }

        ///// <summary>
        ///// Saves all pending changes
        ///// </summary>
        ///// <returns>The number of objects in an Added, Modified, or Deleted state</returns>
        //public int Commit()
        //{
        //    // Save changes with the default options
        //    //return _dbContext.SaveChanges();
        //    return -1;
        //}

        /// <summary>
        /// Disposes the current object
        /// </summary>
        public void Dispose()
        { 
            GC.SuppressFinalize(this);
        }

        ///// <summary>
        ///// Disposes all external resources.
        ///// </summary>
        ///// <param name="disposing">The dispose indicator.</param>
        //private void Dispose(bool disposing)
        //{
        //    if (disposing)
        //    {
        //        if (TransactionRepository != null)
        //        {
        //            TransactionRepository.Dispose();
        //            TransactionRepository = null;
        //        }
        //    }
        //}
    }
}
