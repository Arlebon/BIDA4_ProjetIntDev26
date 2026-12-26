using System;
using System.Collections.Generic;
using System.Text;
using PIDJunior.BLL.Exceptions.Series;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.BLL.Services
{
    public class SeriesService
    {
        private readonly SeriesRepository _seriesRepository;

        public SeriesService(SeriesRepository seriesRepository)
        {
            _seriesRepository = seriesRepository;
        }

        public void Add(Series series)
        {
            if (_seriesRepository.ExistByName(series))
                throw new SeriesAlreadyExistException();
            _seriesRepository.Add(series);
        }

        public List<Series> GetAll(string? filter)
        {
            return _seriesRepository.GetAll(filter).ToList();
        }
    }
}

