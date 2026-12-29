namespace CarRentalApp;

public static class QueryableExtensions
{
    // Works only after OrderBy, because pages without a fixed order can repeat or miss rows.
    public static IQueryable<T> Paginate<T>(this IOrderedQueryable<T> query, int page, int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);

        return query.Skip((page - 1) * size).Take(size);
    }
}
