using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.Genre
{
    public class GenreListDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }
}
