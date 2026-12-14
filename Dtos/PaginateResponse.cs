namespace WebApi1.Dtos
{
    public sealed record PaginateResponse(IReadOnlyList<TodoResponse> Items, PaginateMetadata Metadata);

    public sealed record PaginateMetadata(int Page, int Limit, int TotalCount);

}
