namespace CrudApi.Helpers;




public class PaginatedResponse<T>
{
    public List<T>? Data { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }





    public static PaginatedResponse<T> Create(
        List<T> data,
        int total,
        int skip,
        int limit
    )
    {
        var page = (skip / limit) + 1;
        var totalPages = (int)Math.Ceiling((double)total / limit);

        return new PaginatedResponse<T>
        {
            Data = data,
            Total = total,
            Page = page > 0 ? page : 1,
            PageSize = limit > 0 ? limit : 1,
            TotalPages = totalPages,
            HasNextPage = page < totalPages,
            HasPreviousPage = page > 1
        };
    }
}


