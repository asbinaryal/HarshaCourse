using System;
using Entities;


namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class used as return type for most of countryService method
    /// </summary>
    public class CountryResponse
    {
        public Guid CountryId { get; set; }
        public string? CountryName { get; set; }

        //It compares the current object to andother object of CountryResponse type and returns true,
        //    if both values are same;otherwise returns false

        public override bool Equals(object? obj)
        {
            if (obj == null)
            {
                return false;
            }
            if (obj.GetType() != typeof(CountryResponse))
            {
                return false;
            }
            CountryResponse country_to_compare = (CountryResponse)obj;
            return CountryId == country_to_compare.CountryId &&
            CountryName == country_to_compare.CountryName;

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(CountryId, CountryName);
        }

    }
    public static class CountryExtensions
    {
        //Converts from Counry object to CountryResponse object
        public static CountryResponse ToCountryResponse(this Country country)
        {
            return new CountryResponse
            {
                CountryId = country.CountryId,
                CountryName = country.CountryName
            };
        }
    }
}
