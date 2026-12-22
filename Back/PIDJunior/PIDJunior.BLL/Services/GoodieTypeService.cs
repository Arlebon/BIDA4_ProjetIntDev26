using PIDJunior.BLL.Exceptions.GoodieType;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIDJunior.BLL.Services
{
    public class GoodieTypeService
    {
        private readonly GoodieTypeRepository _goodieTypeRepository;

        public GoodieTypeService(GoodieTypeRepository goodieTypeRepository)
        {
            _goodieTypeRepository = goodieTypeRepository;
        }

        public void Add(GoodieType type)
        {
            if (_goodieTypeRepository.ExistByName(type.Name))
                throw new GoodieTypeAlreadyExistsException();

            _goodieTypeRepository.Add(type);
        }

        public List<GoodieType> GetAll(string? filter)
        {
            return _goodieTypeRepository.GetAll(filter).ToList();
        }
    }
}
