using System;
using System.Collections.Generic;
using System.Text;
using EntityToolbox;
using Microsoft.EntityFrameworkCore;
using PIDJunior.DAL.Database;
using PIDJunior.DL.Entities;

namespace PIDJunior.DAL.Repositories
{
    public class AddressRepository : BaseRepository<Address>
    {
        public AddressRepository(PIDJuniorContext context) : base(context) { }

        public Address? AddOrGetAddress (Address address)
        {
            Address? existingAddress = _set.FirstOrDefault(a =>
                a.Street == address.Street &&
                a.Number == address.Number &&
                a.City == address.City &&
                a.PostalCode == address.PostalCode &&
                a.IsPickupPoint == address.IsPickupPoint
                );
            if (existingAddress != null)
                return existingAddress;

            if (address.IsPickupPoint)
                return null;

            _set.Add(address);
            return address;
        }
    }
}
