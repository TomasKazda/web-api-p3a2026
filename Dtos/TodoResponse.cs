namespace WebApi1.Dtos
{
    /// <summary>
    /// Úkol z API
    /// </summary>
    /// <param name="Id">ID úkolu</param>
    /// <param name="Title">Název úkolu</param>
    /// <param name="Description">Popis úkolu</param>
    /// <param name="IsCompleted">Stav dokončení</param>
    /// <param name="CreatedAt">Datum vytvoření</param>
    /// <param name="CompletedAt">Datum dokončení</param>
    public sealed record TodoResponse
    (
        int Id,
        string Title,
        string? Description,
        bool IsCompleted,
        DateTimeOffset CreatedAt,
        DateTimeOffset? CompletedAt
    );
}
