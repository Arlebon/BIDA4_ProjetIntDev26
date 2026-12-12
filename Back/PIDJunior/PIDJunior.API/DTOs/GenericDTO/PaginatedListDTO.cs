namespace PIDJunior.API.DTOs.GenericDTO
{
    public class PaginatedListDTO<T> where T : class
    {
        public List<T> Items { get; set; } = null!;

        public int CurrentPage { get; set; }

        public int TotalItems { get; set; }

        public int TotalPages { get; set; }
    }
}
