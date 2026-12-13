using System;
using System.Collections.Generic;
using System.Text;
using PIDJunior.DAL.Repositories;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Database.Seeders
{
    public class AddressSeeder
    {
        private readonly AddressRepository _addressRepository;

        public AddressSeeder (AddressRepository addressRepository)
        {
            _addressRepository = addressRepository;
        }

        public void Seed()
        {
            if (_addressRepository.GetAll().Any())
                return;
            List<Address> address = new List<Address>
            {
                            
                CreateAddress("Rue de Bruxelles", "12", "Namur", "5000", true),
                CreateAddress("Rue Saint-Gilles", "102", "Liège", "4000", true),
                CreateAddress("Boulevard Tirou", "65", "Charleroi", "6000", false),
                CreateAddress("Rue de la Chaussée", "18", "Mons", "7000", true),
                CreateAddress("Rue de la Station", "7", "Gembloux", "5030", true),

                // Bruxelles
                CreateAddress("Avenue Louise", "210", "Bruxelles", "1050", true),
                CreateAddress("Rue de la Loi", "50", "Bruxelles", "1000", true),

                // Flandre
                CreateAddress("Nationalestraat", "120", "Anvers", "2000", true),
                CreateAddress("Brusselsestraat", "15", "Louvain", "3000", true),
                CreateAddress("Kapellestraat", "30", "Ostende", "8400", true),
                CreateAddress("Demerstraat", "14", "Hasselt", "3500", true)
            };
            _addressRepository.Add(address);

        }
        private Address CreateAddress(string street , string number , string city , string postalCode , bool isPickupPoint)
        {
            return new Address()
            {
                Street = street,
                Number = number,
                City = city,
                PostalCode = postalCode,
                IsPickupPoint = isPickupPoint
            };
        }
    }
}
