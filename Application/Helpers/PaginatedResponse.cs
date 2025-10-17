namespace Application.Helpers
{
    public class PaginatedResponse<T>
    {
        public IEnumerable<T> items { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }
}
