using SmartSupport.BuildingBlocks.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartSupport.Identity.Application.Interfaces
{
    public interface IUnitOfWork
    {
        /// <summary>
        /// Persists tracked changes. Throws UniqueConstraintViolationException on unique index violations.
        /// </summary>
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Executes the operation inside a database transaction. The transaction is committed
        /// only when the returned result is successful; otherwise it is rolled back.
        /// </summary>
        Task<Result<T>> ExecuteInTransactionAsync<T>(
            Func<CancellationToken, Task<Result<T>>> operation,
            CancellationToken cancellationToken = default);
    }
}
