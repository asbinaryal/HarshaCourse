using Entities;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts
{
    /// <summary>
    /// Defines the contract for the Persons service, which includes methods
    /// for adding and retrieving persons i.e. business logic here.
    /// </summary>
    public interface IPersonsService
    {
        /// <summary>
        /// Adds a new person.
        /// </summary>
        /// <param name="personAddRequest"></param>
        /// <returns>Returns the same person details, along with newly generated PersonID</returns>
        PersonResponse AddPerson (PersonAddRequest? personAddRequest);
        /// <summary>
        /// Retrieves all persons.
        /// </summary>
        /// <returns></returns>
        List<PersonResponse> GetAllPersons();

        /// <summary>
        /// Retrieves a person by their unique identifier (PersonID).
        /// </summary>
        /// <param name="personID"></param>
        /// <returns>Matching Person Object</returns>
        PersonResponse? GetPersonByPersonID(Guid? personID);
        /// <summary>
        /// Retrieves a list of persons filtered by a specific search criteria.
        /// </summary>
        /// <typeparam name="GetFilteredPersons"></typeparam>
        /// <param name="searchBy">Search field to search</param>
        /// <param name="searchString"> Search string to search</param>
        /// <returns>Returns all matching persons based om the given search field and search string</returns>
         List<PersonResponse> GetFilteredPersons(string searchBy, string? searchString);
        /// <summary>
        /// Returns sorted list of persons
        /// </summary>
        /// <param name="allPersons"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortOrder"></param>
        /// <returns>Returns sorted persons as PersonResponse List</returns>
        List<PersonResponse> GetSortedPerson(List<PersonResponse> allPersons, string sortBy, SortOrderOptions
            sortOrder);
    }
}
