using ServiceContracts.DTO;

namespace ServiceContracts
{
    /// <summary>
    /// Represents business logic for manipulating Country entity
    /// </summary>
    public interface ICountriesService
    {
        /// <summary>
        /// Add country object to list of countries
        /// </summary>
        /// <param name="countryAddRequest">Country object to add</param>
        /// <returns> returns country objects after adding it (including 
        /// newly generated country id</returns>
        CountryResponse AddCountry(CountryAddRequest? countryAddRequest);
       
        /// <summary>
        /// Returns all countries from the list as list of Country response
        /// </summary>
        /// <returns></returns>
        
        List<CountryResponse> GetAllCountries();
        /// <summary>
        /// Returns a country by its given country id
        /// </summary>
        /// <param name="countryID"></param>
        /// <returns></returns>
        CountryResponse? GetCountryByCountryID(Guid countryID);
    }
}
 
