
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class GoodieTypeSeeder
    {
        private readonly GoodieTypeRepository _goodieTypeRepository;

        public GoodieTypeSeeder(GoodieTypeRepository goodieTypeRepository)
        {
            _goodieTypeRepository = goodieTypeRepository;
        }

        public void Seed()
        {
            if (_goodieTypeRepository.GetAll().Any())
                return;

            List<GoodieType> types = new List<GoodieType>()
            {
                CreateGoodieType("Figurine"),
                CreateGoodieType("Porte-clés"),
                CreateGoodieType("Poster"),
                CreateGoodieType("T-shirt"),
                CreateGoodieType("Sweat-shirt"),
                CreateGoodieType("Mug"),
                CreateGoodieType("Tapis de souris"),
                CreateGoodieType("Peluche"),
                CreateGoodieType("Badge"),
                CreateGoodieType("Stickers"),
                CreateGoodieType("Sac"),
                CreateGoodieType("Casquette"),
                CreateGoodieType("Artbook"),
                CreateGoodieType("Réplique d'arme"),
                CreateGoodieType("Figurine articulée"),
                CreateGoodieType("Miniature"),
                CreateGoodieType("Puzzle"),
                CreateGoodieType("Carnet"),
                CreateGoodieType("Deck de cartes"),
                CreateGoodieType("Porte-monnaie"),
            };

            _goodieTypeRepository.Add(types);
        }

        private GoodieType CreateGoodieType(string name)
        {
            return new GoodieType()
            {
                Name = name,
            };
        }
    }
}
