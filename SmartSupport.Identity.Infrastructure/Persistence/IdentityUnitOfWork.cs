using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartSupport.BuildingBlocks.Exceptions;
using SmartSupport.BuildingBlocks.Results;
using SmartSupport.Identity.Application.Interfaces;

namespace SmartSupport.Identity.Infrastructure.Persistence
{
	public class IdentityUnitOfWork : IUnitOfWork
	{
		private readonly IdentityDbContext _context;

		public IdentityUnitOfWork(IdentityDbContext context)
		{
			_context = context;
		}

		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			try
			{
				return await _context.SaveChangesAsync(cancellationToken);
			}
			catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
			{
				throw new UniqueConstraintViolationException(
					"A unique constraint was violated.",
					ex);
			}
		}

		public Task<Result<T>> ExecuteInTransactionAsync<T>(
			Func<CancellationToken, Task<Result<T>>> operation,
			CancellationToken cancellationToken = default)
		{
			var strategy = _context.Database.CreateExecutionStrategy();

			return strategy.ExecuteAsync(async ct =>
			{
				await using var transaction =
					await _context.Database.BeginTransactionAsync(ct);

				var result = await operation(ct);

				if (result.IsSuccess)
				{
					await transaction.CommitAsync(ct);
				}
				else
				{
					await transaction.RollbackAsync(ct);
					_context.ChangeTracker.Clear();
				}

				return result;
			}, cancellationToken);
		}
	}
}
