using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreSystem.DAL.Context.Models
{
    public partial class tCustomerAddress : IEquatable<tCustomerAddress>
    {
        public override bool Equals(object obj) => Equals(obj as tCustomerAddress);

        public bool Equals(tCustomerAddress other)
        {
            if (other is null) return false;

            return kCustomerAddressId == other.kCustomerAddressId &&
                   AddressType == other.AddressType &&
                   kCustomerId == other.kCustomerId &&
                   sCompanyName == other.sCompanyName &&
                   sCompanyAddition == other.sCompanyAddition &&
                   sSalutation == other.sSalutation &&
                   sTitle == other.sTitle &&
                   sForename == other.sForename &&
                   sSurname == other.sSurname &&
                   sStreetAndHousenumber == other.sStreetAndHousenumber &&
                   sAddressAddition == other.sAddressAddition &&
                   sZipCode == other.sZipCode &&
                   sCity == other.sCity &&
                   sCountry == other.sCountry &&
                   sState == other.sState &&
                   sEmailAddress == other.sEmailAddress &&
                   sPhoneNumber == other.sPhoneNumber &&
                   sMobilePhoneNumber == other.sMobilePhoneNumber &&
                   sFaxNumber == other.sFaxNumber &&
                   sWebsite == other.sWebsite;
        }
    }
}
