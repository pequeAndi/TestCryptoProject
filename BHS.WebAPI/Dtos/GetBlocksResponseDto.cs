namespace BHS.WebAPI.Dtos;

public sealed class GetBlocksResponseDto
{
    public long TotalCount { get; set; }
    public long PageNumber { get; set; }
    public long PagesCount { get; set; }
    public IEnumerable<BlockDto> Result { get; init; } = [];
}
