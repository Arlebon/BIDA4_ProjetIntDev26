
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class GoodieSeeder
    {
        private readonly GoodieRepository _goodieRepository;
        private readonly GoodieTypeRepository _goodieTypeRepository;

        public GoodieSeeder(
            GoodieRepository goodieRepository,
            GoodieTypeRepository goodieTypeRepository)
        {
            _goodieRepository = goodieRepository;
            _goodieTypeRepository = goodieTypeRepository;
        }

        public void Seed()
        {
            if (_goodieRepository.GetAll().Any())
                return;

            // On récupère les types déjà présents en base.
            var types = _goodieTypeRepository.GetAll()
                .ToDictionary(t => t.Id);

            List<Goodie> goodies = new List<Goodie>()
            {
                CreateGoodie("Figurine Luffy Gear 5", "Figurine de Luffy en Gear 5.", "3760000000001", 1, 39.90m, 12, types, new DateOnly(2024, 3, 15)),
                CreateGoodie("Figurine Zoro", "Figurine de Roronoa Zoro avec ses sabres.", "3760000000002", 1, 29.90m, 8, types, new DateOnly(2024, 4, 22)),
                CreateGoodie("Figurine Naruto", "Figurine de Naruto Uzumaki.", "3760000000003", 1, 24.90m, 15, types, new DateOnly(2024, 5, 10)),
                CreateGoodie("Figurine Sasuke", "Figurine de Sasuke Uchiha.", "3760000000004", 1, 24.90m, 10, types, new DateOnly(2024, 6, 18)),
                CreateGoodie("Figurine Goku", "Figurine de Son Goku.", "3760000000005", 1, 34.90m, 7, types, new DateOnly(2024, 7, 5)),
                CreateGoodie("Porte-clés Chopper", "Porte-clés représentant Tony Tony Chopper.", "3760000000006", 2, 7.90m, 30, types, new DateOnly(2024, 7, 20)),
                CreateGoodie("Porte-clés Akatsuki", "Porte-clés avec le symbole de l'Akatsuki.", "3760000000007", 2, 5.90m, 25, types, new DateOnly(2024, 8, 12)),
                CreateGoodie("Porte-clés Konoha", "Porte-clés représentant le symbole de Konoha.", "3760000000008", 2, 5.90m, 20, types, new DateOnly(2024, 8, 25)),
                CreateGoodie("Poster One Piece", "Poster de l'équipage du Chapeau de paille.", "3760000000009", 3, 9.90m, 40, types, new DateOnly(2024, 9, 3)),
                CreateGoodie("Poster Naruto", "Poster représentant Naruto et ses amis.", "3760000000010", 3, 9.90m, 35, types, new DateOnly(2024, 9, 17)),
                CreateGoodie("Poster Dragon Ball", "Poster de l'univers Dragon Ball.", "3760000000011", 3, 8.90m, 28, types, new DateOnly(2024, 10, 2)),
                CreateGoodie("T-shirt Luffy", "T-shirt imprimé à l'effigie de Luffy.", "3760000000012", 4, 19.90m, 20, types, new DateOnly(2024, 10, 15)),
                CreateGoodie("T-shirt Akatsuki", "T-shirt avec le nuage rouge de l'Akatsuki.", "3760000000013", 4, 21.90m, 18, types, new DateOnly(2024, 11, 5)),
                CreateGoodie("T-shirt Dragon Ball", "T-shirt avec le logo Capsule Corp.", "3760000000014", 4, 19.90m, 15, types, new DateOnly(2024, 11, 19)),
                CreateGoodie("Sweat-shirt One Piece", "Sweat-shirt aux couleurs de One Piece.", "3760000000015", 5, 39.90m, 10, types, new DateOnly(2024, 12, 1)),
                CreateGoodie("Sweat-shirt Naruto", "Sweat-shirt avec un motif Naruto.", "3760000000016", 5, 42.90m, 8, types, new DateOnly(2024, 12, 15)),
                CreateGoodie("Mug Luffy", "Mug illustré avec Luffy.", "3760000000017", 6, 12.90m, 25, types, new DateOnly(2025, 1, 10)),
                CreateGoodie("Mug Totoro", "Mug inspiré de Mon voisin Totoro.", "3760000000018", 6, 11.90m, 20, types, new DateOnly(2025, 1, 25)),
                CreateGoodie("Mug Dragon Ball", "Mug avec le logo Dragon Ball.", "3760000000019", 6, 12.90m, 18, types, new DateOnly(2025, 2, 8)),
                CreateGoodie("Tapis de souris Sharingan", "Tapis de souris avec un motif Sharingan.", "3760000000020", 7, 14.90m, 15, types, new DateOnly(2025, 2, 20)),
                CreateGoodie("Tapis de souris One Piece", "Tapis de souris illustré One Piece.", "3760000000021", 7, 13.90m, 12, types, new DateOnly(2025, 3, 5)),
                CreateGoodie("Peluche Pikachu", "Peluche douce représentant Pikachu.", "3760000000022", 8, 19.90m, 20, types, new DateOnly(2025, 3, 18)),
                CreateGoodie("Peluche Totoro", "Peluche représentant Totoro.", "3760000000023", 8, 24.90m, 12, types, new DateOnly(2025, 4, 2)),
                CreateGoodie("Peluche Chopper", "Peluche de Tony Tony Chopper.", "3760000000024", 8, 22.90m, 14, types, new DateOnly(2025, 4, 16)),
                CreateGoodie("Badge Luffy", "Badge illustré de Monkey D. Luffy.", "3760000000025", 9, 3.90m, 50, types, new DateOnly(2025, 5, 1)),
                CreateGoodie("Badge Naruto", "Badge illustré de Naruto.", "3760000000026", 9, 3.90m, 45, types, new DateOnly(2025, 5, 14)),
                CreateGoodie("Badge Demon Slayer", "Badge représentant Tanjiro.", "3760000000027", 9, 4.50m, 40, types, new DateOnly(2025, 5, 28)),
                CreateGoodie("Pack stickers One Piece", "Lot de stickers One Piece.", "3760000000028", 10, 5.90m, 40, types, new DateOnly(2025, 6, 10)),
                CreateGoodie("Pack stickers Naruto", "Lot de stickers Naruto.", "3760000000029", 10, 5.90m, 35, types, new DateOnly(2025, 6, 24)),
                CreateGoodie("Pack stickers Pokémon", "Lot de stickers Pokémon.", "3760000000030", 10, 4.90m, 30, types, new DateOnly(2025, 7, 8)),
                CreateGoodie("Sac One Piece", "Sac en tissu aux couleurs de One Piece.", "3760000000031", 11, 16.90m, 15, types, new DateOnly(2025, 7, 22)),
                CreateGoodie("Sac Totoro", "Sac en tissu illustré Totoro.", "3760000000032", 11, 18.90m, 12, types, new DateOnly(2025, 8, 5)),
                CreateGoodie("Casquette Luffy", "Casquette avec le symbole du Chapeau de paille.", "3760000000033", 12, 19.90m, 10, types, new DateOnly(2025, 8, 19)),
                CreateGoodie("Casquette Konoha", "Casquette avec le symbole de Konoha.", "3760000000034", 12, 17.90m, 8, types, new DateOnly(2025, 9, 2)),
                CreateGoodie("Artbook One Piece", "Artbook consacré à l'univers One Piece.", "3760000000035", 13, 34.90m, 8, types, new DateOnly(2025, 9, 16)),
                CreateGoodie("Artbook Demon Slayer", "Artbook avec illustrations de Demon Slayer.", "3760000000036", 13, 29.90m, 6, types, new DateOnly(2025, 9, 30)),
                CreateGoodie("Réplique sabre de Zoro", "Réplique décorative du sabre de Zoro.", "3760000000037", 14, 49.90m, 5, types, new DateOnly(2025, 10, 14)),
                CreateGoodie("Réplique katana Demon Slayer", "Réplique décorative inspirée de Demon Slayer.", "3760000000038", 14, 44.90m, 4, types, new DateOnly(2025, 10, 28)),
                CreateGoodie("Figurine articulée Goku", "Figurine articulée de Son Goku.", "3760000000039", 15, 54.90m, 7, types, new DateOnly(2025, 11, 11)),
                CreateGoodie("Figurine articulée Tanjiro", "Figurine articulée de Tanjiro Kamado.", "3760000000040", 15, 49.90m, 6, types, new DateOnly(2025, 11, 25)),
                CreateGoodie("Miniature Thousand Sunny", "Miniature du bateau Thousand Sunny.", "3760000000041", 16, 29.90m, 8, types, new DateOnly(2025, 12, 9)),
                CreateGoodie("Miniature Dragon Ball", "Miniature de la maison de Tortue Géniale.", "3760000000042", 16, 24.90m, 5, types, new DateOnly(2025, 12, 23)),
                CreateGoodie("Puzzle One Piece", "Puzzle de 500 pièces One Piece.", "3760000000043", 17, 16.90m, 10, types, new DateOnly(2026, 1, 6)),
                CreateGoodie("Puzzle Studio Ghibli", "Puzzle illustré inspiré du Studio Ghibli.", "3760000000044", 17, 19.90m, 8, types, new DateOnly(2026, 1, 20)),
                CreateGoodie("Carnet Death Note", "Carnet inspiré du célèbre Death Note.", "3760000000045", 18, 12.90m, 15, types, new DateOnly(2026, 2, 3)),
                CreateGoodie("Carnet Naruto", "Carnet avec une couverture Naruto.", "3760000000046", 18, 9.90m, 20, types, new DateOnly(2026, 2, 17)),
                CreateGoodie("Deck de cartes Pokémon", "Deck de cartes Pokémon.", "3760000000047", 19, 19.90m, 12, types, new DateOnly(2026, 3, 3)),
                CreateGoodie("Deck de cartes One Piece", "Deck de cartes à collectionner One Piece.", "3760000000048", 19, 24.90m, 10, types, new DateOnly(2026, 3, 17)),
                CreateGoodie("Porte-monnaie Pikachu", "Porte-monnaie à l'effigie de Pikachu.", "3760000000049", 20, 9.90m, 18, types, new DateOnly(2026, 4, 1)),
                CreateGoodie("Porte-monnaie Totoro", "Porte-monnaie illustré Totoro.", "3760000000050", 20, 11.90m, 12, types, new DateOnly(2026, 4, 15))
            };

            _goodieRepository.Add(goodies);
        }

        private Goodie CreateGoodie(
            string name,
            string description,
            string ean,
            int typeId,
            decimal priceExVAT,
            int quantity,
            Dictionary<int, GoodieType> types,
            DateOnly releaseDate)
        {
            return new Goodie()
            {
                Name = name,
                Description = description,
                EAN = ean,
                PriceExVAT = priceExVAT,
                PriceVAT = Math.Round(priceExVAT * 1.21m, 2),
                Quantity = quantity,
                StockAlert = 5,
                DiscountValue = null,
                Active = true,
                ImagePath = "",
                Type = types[typeId],
                ReleaseDate = releaseDate
            };
        }
    }
}
