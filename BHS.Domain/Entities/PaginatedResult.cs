namespace BHS.Domain.Entities;

public class PaginatedResult<TEntity> where TEntity : BaseEntity
{
    public long TotalCount { get; set; }
    public long PageNumber { get; set; }
    public long PagesCount { get; set; }
    public IEnumerable<TEntity> Result { get; init; } = [];
}