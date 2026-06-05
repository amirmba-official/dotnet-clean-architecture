using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Origin.Application.Utils;

public static class Pagination
{
    public static async Task<PaginationResult<List<TResult>>> ToPagedList<TSource, TResult, TKey>(
        this IQueryable<TSource> query,
        int page,
        int perPage,
        Expression<Func<TSource, TResult>> selector,
        Expression<Func<TSource, TKey>>? orderBy = null,
        PagingCoreOrderType order = PagingCoreOrderType.None,
        bool all = false)
    {
        // get total count first
        long total = await query.LongCountAsync();

        // apply ordering if requested
        if (orderBy != null && order != PagingCoreOrderType.None)
        {
            query = order == PagingCoreOrderType.ASC
                ? query.OrderBy(orderBy)
                : query.OrderByDescending(orderBy);
        }

        // apply paging if 'all' is false
        if (!all)
        {
            int skip = (page - 1) * perPage;
            query = query.Skip(skip).Take(perPage);
        }

        // apply projection and execute query
        var result = await query.Select(selector).ToListAsync();

        return new PaginationResult<List<TResult>>
        {
            Result = result,
            Total = total
        };
    }

}

public class PaginationResult<TResult>
{
    public TResult? Result { get; set; }
    public long Total { get; set; }
}

public enum PagingCoreOrderType
{
    None,
    ASC,
    DESC
}