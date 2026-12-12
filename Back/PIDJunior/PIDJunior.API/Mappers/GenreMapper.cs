using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using PIDJunior.API.DTOs.GenreDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class GenreMapper
    {

        public static Genre ToGenre (this GenreAddFormDTO form)
        {
            return new Genre
            {
                Name = form.Name,
            };
        }

        public static GenreListDTO ToGenreListDTO(this Genre genre)
        {
            return new GenreListDTO
            {
                Id = genre.Id,
                Name = genre.Name,
            };
        }
    }

}
