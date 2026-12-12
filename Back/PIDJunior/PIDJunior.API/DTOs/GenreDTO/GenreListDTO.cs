using System.ComponentModel.DataAnnotations;

namespace PIDJunior.API.DTOs.GenreDTO
{
    public class GenreListDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
    }
}
