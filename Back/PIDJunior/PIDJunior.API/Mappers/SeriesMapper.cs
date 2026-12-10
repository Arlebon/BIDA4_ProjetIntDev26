using PIDJunior.API.DTOs.Genre;
using PIDJunior.API.DTOs.Series;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class SeriesMapper
    {

        public static Series ToSeries(this SeriesAddFormDTO form)
        {
            return new Series
            {
                Name = form.Name,
            };
        }

        public static SeriesListDTO ToSeriesListDTO(this Series series)
        {
            return new SeriesListDTO
            {
                Id = series.Id,
                Name = series.Name,
            };
        }
    }
}
