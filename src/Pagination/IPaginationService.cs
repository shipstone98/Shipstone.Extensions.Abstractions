using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Shipstone.Utilities.Collections;

namespace Shipstone.Extensions.Pagination;

/// <summary>
/// Defines a method to handle pagination.
/// </summary>
public interface IPaginationService
{
    /// <summary>
    /// Asynchronously gets the requested page in the specified sequence, or the first page if the requested page does not exist.
    /// </summary>
    /// <typeparam name="T">The type of elements of the source sequence.</typeparam>
    /// <param name="query">The <see cref="IQueryable{T}" /> to return a page from.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A <see cref="Task{TResult}" /> that represents the asynchronous get operation. The value of <see cref="Task{TResult}.Result" /> contains an <see cref="IReadOnlyPaginatedList{T}" /> representing the requested or first page.</returns>
    /// <exception cref="ArgumentNullException"><c><paramref name="query" /></c> is <c>null</c>.</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was canceled.</exception>
    Task<IReadOnlyPaginatedList<T>> GetPageOrFirstAsync<T>(
        IQueryable<T> query,
        CancellationToken cancellationToken
    );
}
