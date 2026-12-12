using PIDJunior.API.DTOs.AuthorDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class AuthorMapper
    {

        public static Author ToAuthor(this AuthorAddFormDTO form)
        {
            return new Author
            {
                Name = form.Name,
            };
        }

        public static AuthorListDTO ToAuthorListDTO(this Author author)
        {
            return new AuthorListDTO
            {
                Id = author.Id,
                Name = author.Name,
            };
        }
    }
}

