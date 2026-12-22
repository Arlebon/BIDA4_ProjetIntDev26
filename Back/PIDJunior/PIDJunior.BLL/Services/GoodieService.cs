using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using PIDJunior.BLL.Exceptions.Goodie;
using PIDJunior.BLL.Exceptions.GoodieType;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;
using PIDJunior.BLL.Exceptions.Common;

namespace PIDJunior.BLL.Services
{
    public class GoodieService
    {
        private readonly GoodieRepository _goodieRepository;
        private readonly GoodieTypeRepository _goodieTypeRepository;
        private readonly ImageService _imageService;

        public GoodieService(GoodieRepository goodieRepository, GoodieTypeRepository goodieTypeRepository, ImageService imageService)
        {
            _goodieRepository = goodieRepository;
            _goodieTypeRepository = goodieTypeRepository;
            _imageService = imageService;
        }

        public void Add(Goodie goodie, int idType, IFormFile? image)
        {
            GoodieType? type = _goodieTypeRepository.GetOne(idType);

            if (type == null)
                throw new GoodieTypeNotFoundException();

            if (!Regex.IsMatch(goodie.EAN, @"^\d{13}$"))
                throw new RegexBadRequestException();

            goodie.Type = type;

            if(image != null)
            {
                goodie.ImagePath = _imageService.Save(image, "goodies", goodie.EAN);
            }

            _goodieRepository.Add(goodie);
        }

        public Goodie GetOneForAdmin(int id)
        {
            Goodie? goodie = _goodieRepository.GetOneForAdmin(id);

            if (goodie == null)
                throw new GoodieNotFoundException();

            return goodie;
        }

        public Goodie GetOne(int id)
        {
            Goodie? goodie = _goodieRepository.GetOne(id);

            if (goodie == null)
                throw new GoodieNotFoundException();

            return goodie;
        }

        public List<Goodie> GetAllForAdmin()
        {
            return _goodieRepository.GetAllForAdmin();
        }

        public List<Goodie> GetAll(int page, int limit, string? name, string? ean , bool active)
        {
            return _goodieRepository.GetAll(page, limit, name, ean , active);
        }

        public int GetCount(string? filter, string? ean,bool active)
        {
            return _goodieRepository.GetCount(filter, ean, active);
        }

        public void ChangeActiveStatus(int id)
        {
            Goodie? goodie = _goodieRepository.GetOne(id);

            if (goodie == null)
                throw new GoodieNotFoundException();

            goodie.Active = !goodie.Active;

            _goodieRepository.Update(goodie);
        }

        public void Update(Goodie goodie, int idType, IFormFile? image)
        {
            if (goodie.Type.Id != idType)
            {
                GoodieType? type = _goodieTypeRepository.GetOne(idType);

                if (type == null)
                    throw new GoodieTypeNotFoundException();


                goodie.Type = type;
            }

            if (image != null)
            {
                _imageService.Delete(goodie.ImagePath, "goodies");

                goodie.ImagePath = _imageService.Save(image, "goodies", goodie.EAN);
            }

            _goodieRepository.Update(goodie);
        }

        public List<Goodie> GetGoodieCarrousel()
        {
            return _goodieRepository.GetGoodieCarrousel();
        }
    }
}
