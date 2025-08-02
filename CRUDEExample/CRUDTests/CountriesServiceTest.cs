using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDTests
{
    public class CountriesServiceTest
    {
        public readonly ICountriesService _countriesService;
        //constructor
        public CountriesServiceTest()
        {
            _countriesService = new CountriesService(); // Assuming CountriesService implements ICountriesService

        }
        #region AddCountry

        //When CountryAddRequest is null,it should throw ArgumentNullException
        [Fact]
        public void AddCountry_NullCountry()
        {
            //arrange
            CountryAddRequest? request = null;
            //act
            //_countriesService.AddCountry(request);
            //assert
            Assert.Throws<ArgumentNullException>(() =>
            {
                _countriesService.AddCountry(request);
            });
        }

        //When CountryName is null,it should throw ArgumentException
        [Fact]
        public void AddCountry_NullCountryName()
        {
            //arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = null };
            //assert
            Assert.Throws<ArgumentException>(() =>
            {
                //act

                _countriesService.AddCountry(request);
            });
        }
        //When Country Name is duplicate , it should throw AugmentedExpection
        [Fact]
        public void AddCountry_DuplicateCountryName()
        {
            //arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest? request1 = new CountryAddRequest() { CountryName = "USA" };

            //act
            //assert
            Assert.Throws<ArgumentException>(() =>
            {
                _countriesService.AddCountry(request);
                _countriesService.AddCountry(request1);

            });

        }
        //When you supply proper countryname,it should insert country to existing list of countries
        [Fact]
        public void AddCountry_ProperCountryName()
        {
            //arrange
            CountryAddRequest? request = new CountryAddRequest() { CountryName = "USA" };
            //act
            CountryResponse response = _countriesService.AddCountry(request);
            List<CountryResponse> countries_from_GetAllCountries =
                _countriesService.GetAllCountries();
            //assert
            //Assert.NotNull(response);
            //Assert.Equal("USA", response.CountryName);
            Assert.True(response.CountryId != Guid.Empty); // Assuming CountryId is generated and greater than 0
            Assert.Contains(response, countries_from_GetAllCountries);
        }
        //objA.Equals(objB)
        #endregion

        #region GetAllCountries

        [Fact]
        //the list of countriew should be  empty by default(before adding any countries) 
        public void GetAllCountries_EmptyList()
        {
            List<CountryResponse> actual_country_response_list = _countriesService.GetAllCountries();
            //assert
            Assert.Empty(actual_country_response_list);
            //Assert.NotNull(actual_country_response_list);
        }
        [Fact]
        public void GetAllCountries_AddFewCountries()
        {
            List<CountryAddRequest> country_request_list = new List<CountryAddRequest>()
            {
                //Arrange
                new CountryAddRequest() { CountryName = "USA" },
                new CountryAddRequest() { CountryName = "Canada" },
                new CountryAddRequest() { CountryName = "Mexico" }
            };
            //Act
            List<CountryResponse> countries_list_from_add_country =
                new List<CountryResponse>();
            foreach (CountryAddRequest country_Request in country_request_list)
            {
                countries_list_from_add_country.Add(
                 _countriesService.AddCountry(country_Request));
            }
            List<CountryResponse> actualCountryResponseList =
                   _countriesService.GetAllCountries();
            //read each element from the countries_list_from_add_country
            foreach (CountryResponse expected_country in countries_list_from_add_country)
            {
                //Assert
                Assert.Contains(expected_country, actualCountryResponseList);
            }
        }
        #endregion

        #region GetCountryByCountryID

        [Fact]
        //If we supply null as countryID, it should return null as CountryResponse
        public void GetCountryByCountryId_NullCountryID()
        {
            //arrange
            Guid? countryID = Guid.Empty;
            //act
            CountryResponse? country_response_fromgetmethod =
                 _countriesService.GetCountryByCountryID((Guid)countryID);
            //assert
            Assert.Null(country_response_fromgetmethod);
        }

        [Fact]
        //If we supply valid countryID, it should return details as  CountryResponse object
        public void GetCountryByCountryID_ValidCountryID()
        {
            //Arrange
            CountryAddRequest? country_add_request = new CountryAddRequest() { CountryName = "USA" };
            CountryResponse country_response_from_add = _countriesService.AddCountry(country_add_request);
            //act
            CountryResponse? country_response_from_get = _countriesService.GetCountryByCountryID(country_response_from_add.CountryId);
            //assert
            Assert.Equal(country_response_from_add, country_response_from_get);


        }

        #endregion

       
    }
}

