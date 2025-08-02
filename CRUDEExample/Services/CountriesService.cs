using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using System.Runtime.CompilerServices;

namespace Services
{
    public class CountriesService : ICountriesService
    {
        private readonly List<Country> _countries;
        public CountriesService()
        {
            _countries = new List<Country>();
        }
        
        public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
        {
            if (countryAddRequest == null)
            {
                throw new ArgumentNullException(nameof(countryAddRequest));
            }
            //Validation:Country name cannot be null
            if (countryAddRequest.CountryName == null)
            {
                throw new ArgumentException(nameof(countryAddRequest.CountryName));
            }
            //Validation:Country name cannot be repeated
            if (_countries.Where(c => c.CountryName == countryAddRequest.CountryName).Count() > 0)
            {
                throw new ArgumentException($"Country with name {countryAddRequest.CountryName} already exists.");
            }


            Country country = countryAddRequest.ToCountry();
            country.CountryId = Guid.NewGuid();

            _countries.Add(country);
            return country.ToCountryResponse();
        }

        public List<CountryResponse> GetAllCountries()
        {
            return _countries.Select(c => c.ToCountryResponse()).ToList();
        }

        public CountryResponse? GetCountryByCountryID(Guid countryID)
        {
            if (countryID == Guid.Empty)
            {
                return null;
            }
            Country? country_respose_from_list = _countries.FirstOrDefault(temp => temp.CountryId == countryID);
           if (country_respose_from_list == null)
            {
                return null;
            }
           
            return country_respose_from_list?.ToCountryResponse();

        }


    }
}
