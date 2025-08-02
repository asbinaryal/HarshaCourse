using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace CRUDTests
{
    public class PersonsServiceTest
    {
        private readonly IPersonsService _personsService;
        private readonly ICountriesService _countriesService;
        private readonly ITestOutputHelper _testOutputHelper;
        public PersonsServiceTest(ITestOutputHelper testOutputHelper)
        {
            _personsService = new PersonsService(); // Assuming PersonsService is implemented
            _countriesService = new CountriesService(); // Assuming CountriesService is implemented
            _testOutputHelper = testOutputHelper;
        }
        #region AddPerson Tests
        //When we supply null value as PersonAddRequest, it should throw ArgumentNullException

        [Fact]
        public void AddPerson_nullPerson()
        {
            //arrange
            PersonAddRequest? personAddRequest = null;
            //act
            // _personsService.AddPerson(personAddRequest);
            //assert
            Assert.Throws<ArgumentNullException>(() =>
            {
                _personsService.AddPerson(personAddRequest);
            });
        }
        [Fact]
        public void AddPerson_nullPersonName()
        {
            //arrange

            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = null
            };
            //assert
            Assert.Throws<ArgumentException>(() =>
            {
                _personsService.AddPerson(personAddRequest);
            });
        }
        //When we supply proper person details, it should return the same person details
        //with newly generated PersonID
        [Fact]
        public void ProperPerson()
        {
            PersonAddRequest? personAddRequest = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "asdf@mail.com",
                Address = "123 Main St",
                DateOfBirth = DateTime.Parse("2022-12-12"),
                Gender = GenderOptions.Female,
                CountryID = Guid.NewGuid(),
                ReceiveNewsLetters = true

            };
            //Act
            PersonResponse person_response_from_add = _personsService.AddPerson(personAddRequest);
            List<PersonResponse> person_response_list = _personsService.GetAllPersons();
            //Assert
            Assert.True(person_response_from_add.PersonId != Guid.Empty);
            Assert.Contains(person_response_from_add, person_response_list);
        }

        #endregion

        #region GetPersonByPersonID 
        //If we supply null as PersonID, it should return null as PersonResponse
        [Fact]
        public void GetPersonByPersonID_NullPersonID()
        {
            //Arrange
            Guid? personID = null;
            //Act
            PersonResponse? person_response_from_get = _personsService.GetPersonByPersonID(personID);
            //Assert
            Assert.Null(person_response_from_get);

        }
        //If we supply a valid person id, it should return the valid Person details as PersonResponse object
        [Fact]
        public void GetPersonByPersonID_WithPersonID()
        {
            //Arrange
            CountryAddRequest country_request = new CountryAddRequest()
            {
                CountryName = "Canada"
            };
            CountryResponse countryResponse = _countriesService.AddCountry(country_request);
            //Act

            PersonAddRequest person_request = new PersonAddRequest()
            {
                PersonName = "Jane Doe",
                Email = "email@mail.com",
                Address = "456 Elm St",
                CountryID = countryResponse.CountryId,
                DateOfBirth = DateTime.Parse("2011-12-12"),
                Gender = GenderOptions.Male,
                ReceiveNewsLetters = false
            };
            PersonResponse person_response_from_add = _personsService.AddPerson(person_request);

            PersonResponse person_response_from_get =
                 _personsService.GetPersonByPersonID(person_response_from_add.PersonId);

            //assert
            Assert.Equal(person_response_from_add, person_response_from_get);
        }
        #endregion


        #region GetAllPersons
        //The getallpersons() should return empty list by default
        [Fact]
        public void GetAllCountries_EmptyListByDefault()
        {
            //act
            List<CountryResponse> persons_from_get = _countriesService.GetAllCountries();
            //assert
            Assert.Empty(persons_from_get);
        }
        //first, we will add few persons, and then we call GetAllPersons()
        // it should return the same persons that were added
        [Fact]
        public void GetAllPersons_AddFewPersons()
        {
            //Arrange
            CountryAddRequest country_req1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest country_req2 = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse countryResponse1 = _countriesService.AddCountry(country_req1);
            CountryResponse countryResponse2 = _countriesService.AddCountry(country_req2);
            PersonAddRequest personAddRequest1 = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "asdf@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            }; PersonAddRequest personAddRequest2 = new PersonAddRequest()
            {
                PersonName = "smith Doe1",
                Email = "smith@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse2.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = false
            }; PersonAddRequest personAddRequest3 = new PersonAddRequest()
            {
                PersonName = "mary Doe2",
                Email = "mary@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            };
            List<PersonAddRequest> person_requests = new List<PersonAddRequest>()
            {
                personAddRequest1, personAddRequest2, personAddRequest3
            };
            List<PersonResponse> person_response_list_from_add =
                new List<PersonResponse>();

            foreach (PersonAddRequest person_request in person_requests)
            {
                PersonResponse personResponse = _personsService.AddPerson(person_request);
                person_response_list_from_add.Add(personResponse);
            }
            //print person_response_list_from_addd
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }

            //Act
            List<PersonResponse> person_list_from_get =
                _personsService.GetAllPersons();

            //print person_response_list_from_getall

            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in person_list_from_get)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }
            //Assert
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                Assert.Contains(person_response_from_add, person_list_from_get);
            }
        }
        #endregion

        #region GetFilteredPersons
        //If the search text is empty and search by is "PersonName" , it should return all persons

        [Fact]
        public void GetFilteredPersons_EmptySearchText()
        {
            //Arrange
            CountryAddRequest country_req1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest country_req2 = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse countryResponse1 = _countriesService.AddCountry(country_req1);
            CountryResponse countryResponse2 = _countriesService.AddCountry(country_req2);
            PersonAddRequest personAddRequest1 = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "asdf@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            }; PersonAddRequest personAddRequest2 = new PersonAddRequest()
            {
                PersonName = "smith Doe1",
                Email = "smith@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse2.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = false
            }; PersonAddRequest personAddRequest3 = new PersonAddRequest()
            {
                PersonName = "mary Doe2",
                Email = "mary@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            };
            List<PersonAddRequest> person_requests = new List<PersonAddRequest>()
            {
                personAddRequest1, personAddRequest2, personAddRequest3
            };
            List<PersonResponse> person_response_list_from_add =
                new List<PersonResponse>();

            foreach (PersonAddRequest person_request in person_requests)
            {
                PersonResponse personResponse = _personsService.AddPerson(person_request);
                person_response_list_from_add.Add(personResponse);
            }
            //print person_response_list_from_addd
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }

            //Act
            List<PersonResponse> person_list_from_search =
                _personsService.GetFilteredPersons(nameof(Person.PersonName), "");

            //print person_response_list_from_getall

            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in person_list_from_search)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }
            //Assert
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                Assert.Contains(person_response_from_add, person_list_from_search);
            }
        }
        // First er will add few persons, and we will search based on person name with some search string
        //it should return the matching persons
        [Fact]
        public void GetFilteredPersons_SearchByPersonName()
        {
            //Arrange
            CountryAddRequest country_req1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest country_req2 = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse countryResponse1 = _countriesService.AddCountry(country_req1);
            CountryResponse countryResponse2 = _countriesService.AddCountry(country_req2);
            PersonAddRequest personAddRequest1 = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "asdf@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            }; PersonAddRequest personAddRequest2 = new PersonAddRequest()
            {
                PersonName = "smith Doe1",
                Email = "smith@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse2.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = false
            }; PersonAddRequest personAddRequest3 = new PersonAddRequest()
            {
                PersonName = "mary Doe2",
                Email = "mary@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            };
            List<PersonAddRequest> person_requests = new List<PersonAddRequest>()
            {
                personAddRequest1, personAddRequest2, personAddRequest3
            };
            List<PersonResponse> person_response_list_from_add =
                new List<PersonResponse>();

            foreach (PersonAddRequest person_request in person_requests)
            {
                PersonResponse personResponse = _personsService.AddPerson(person_request);
                person_response_list_from_add.Add(personResponse);
            }
            //print person_response_list_from_addd
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }

            //Act
            List<PersonResponse> person_list_from_search =
                _personsService.GetFilteredPersons(nameof(Person.PersonName), "ma");

            //print person_response_list_from_getall

            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in person_list_from_search)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }
            //Assert
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                if (person_response_from_add.PersonName != null)
                {
                    if (person_response_from_add.PersonName.Contains("ma", StringComparison.OrdinalIgnoreCase))
                    {
                        Assert.Contains(person_response_from_add, person_list_from_search);
                    }
                }
            }
        }
        #endregion

        #region GetSortedPersons
        // When we sort based on PersonName in descending order, it should return person list in descending
        // on Person Name
        [Fact]
        public void GetSortedPersons()
        {
            //Arrange
            CountryAddRequest country_req1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest country_req2 = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse countryResponse1 = _countriesService.AddCountry(country_req1);
            CountryResponse countryResponse2 = _countriesService.AddCountry(country_req2);
            PersonAddRequest personAddRequest1 = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "asdf@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            }; PersonAddRequest personAddRequest2 = new PersonAddRequest()
            {
                PersonName = "smith Doe1",
                Email = "smith@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse2.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = false
            }; PersonAddRequest personAddRequest3 = new PersonAddRequest()
            {
                PersonName = "mary Doe2",
                Email = "mary@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            };
            List<PersonAddRequest> person_requests = new List<PersonAddRequest>()
            {
                personAddRequest1, personAddRequest2, personAddRequest3
            };
            List<PersonResponse> person_response_list_from_add =
                new List<PersonResponse>();

            foreach (PersonAddRequest person_request in person_requests)
            {
                PersonResponse personResponse = _personsService.AddPerson(person_request);
                person_response_list_from_add.Add(personResponse);
            }
            //print person_response_list_from_addd
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }
            List<PersonResponse> allPersons = _personsService.GetAllPersons();

            //Act
            List<PersonResponse> person_list_from_sort =
                _personsService.GetSortedPerson(allPersons, nameof(Person.PersonName), SortOrderOptions.DESC);

            //print person_response_list_from_getall

            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in person_list_from_sort)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }
            person_response_list_from_add = person_response_list_from_add.OrderByDescending(p => p.PersonName).ToList();

            //Assert
            for (int i = 0; i < person_response_list_from_add.Count; i++)
            {
                Assert.Equal(person_response_list_from_add[i], person_list_from_sort[i]);
            }

        }
        // First er will add few persons, and we will search based on person name with some search string
        //it should return the matching persons


        [Fact]
        public void GetSortedPersons_SearchByPersonName()
        {
            //Arrange
            CountryAddRequest country_req1 = new CountryAddRequest() { CountryName = "USA" };
            CountryAddRequest country_req2 = new CountryAddRequest() { CountryName = "UK" };
            CountryResponse countryResponse1 = _countriesService.AddCountry(country_req1);
            CountryResponse countryResponse2 = _countriesService.AddCountry(country_req2);
            PersonAddRequest personAddRequest1 = new PersonAddRequest()
            {
                PersonName = "John Doe",
                Email = "asdf@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            }; PersonAddRequest personAddRequest2 = new PersonAddRequest()
            {
                PersonName = "smith Doe1",
                Email = "smith@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse2.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = false
            }; PersonAddRequest personAddRequest3 = new PersonAddRequest()
            {
                PersonName = "mary Doe2",
                Email = "mary@mail.com",
                Gender = GenderOptions.Female,
                Address = "123 Main St",
                CountryID = countryResponse1.CountryId,
                DateOfBirth = DateTime.Parse("2022-12-12"),
                ReceiveNewsLetters = true
            };
            List<PersonAddRequest> person_requests = new List<PersonAddRequest>()
            {
                personAddRequest1, personAddRequest2, personAddRequest3
            };
            List<PersonResponse> person_response_list_from_add =
                new List<PersonResponse>();

            foreach (PersonAddRequest person_request in person_requests)
            {
                PersonResponse personResponse = _personsService.AddPerson(person_request);
                person_response_list_from_add.Add(personResponse);
            }
            //print person_response_list_from_addd
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }
            List<PersonResponse> allPersons = _personsService.GetAllPersons();

            //Act
            List<PersonResponse> person_list_from_sort =
                _personsService.GetSortedPerson(allPersons, nameof(Person.PersonName), SortOrderOptions.DESC);

            //print person_response_list_from_getall

            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_get in person_list_from_sort)
            {
                _testOutputHelper.WriteLine(person_response_from_get.ToString());
            }
            person_response_list_from_add = person_response_list_from_add.OrderByDescending(p => p.PersonName).ToList();

            //Assert
            for(int i=0; i<person_response_list_from_add.Count; i++)
            {
                Assert.Equal(person_response_list_from_add[i], person_list_from_sort[i]);
            }

        }
        #endregion

    }

}

