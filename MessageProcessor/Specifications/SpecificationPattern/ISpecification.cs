namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Specifications.SpecificationPattern
{
    /// <summary>
    /// Defines a interface for implementing a Specification Pattern 
    /// </summary>
    public interface ISpecification<TEntity>
    {
        #region Method Declarations
        /// <summary>
        /// Is the specification satisified by the entity?
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool IsSatisfiedBy(TEntity entity);
        #endregion
    }
}