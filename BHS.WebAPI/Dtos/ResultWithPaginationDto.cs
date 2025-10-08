namespace BHS.WebAPI.Dtos;

internal sealed class ResultWithPaginationDto<T> where T : class
{
    public long TotalCount { get; set; }
    public long PageNumber { get; set; }
    public long PagesCount { get; set; }
    public IEnumerable<T> Result { get; init; } = [];
}