using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesContract
{
    public interface IAddressService
    {

        Address? GetAddress(string userId);
        void SaveAddress(Address address, string userId);

    }
}
