using Entity;
using ServicesContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AddressService:IAddressService
    {

        private readonly OmidOnlineStoreDB _OnlineStoreDb;

        public AddressService(OmidOnlineStoreDB OnlineStoreDb)
        {
            _OnlineStoreDb = OnlineStoreDb;
        }


        public Address? GetAddress(string userId)
        {
            return _OnlineStoreDb.Addresses.FirstOrDefault(x=>x.UserId == userId);
        }

        public void SaveAddress(Address address , string userId)
        {
            
            var user = _OnlineStoreDb.Addresses.FirstOrDefault(x=>x.UserId == userId);

            if(user == null)
            {
                address.UserId = userId;
                _OnlineStoreDb.Addresses.Add(address);
            }
            else
            {
                user.Province = address.Province;
                user.City = address.City;
                user.FullAddress = address.FullAddress;
                user.PhoneNumber = address.PhoneNumber;
                user.LicensePlate = address.LicensePlate;
                user.Unit = address.Unit;
                user.PostalCode = address.PostalCode;
            }

            _OnlineStoreDb.SaveChanges();

        }

    }
}
