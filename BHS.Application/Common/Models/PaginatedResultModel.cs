namespace BHS.Application.History.Models;

public sealed class PaginatedResultModel<TModel> where TModel : class
{
    public long TotalCount { get; set; }
    public long PageNumber { get; set; }
    public long PagesCount { get; set; }
    public IEnumerable<TModel> Result { get; init; } = [];
}