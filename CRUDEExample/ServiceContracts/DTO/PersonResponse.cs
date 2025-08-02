using Entities;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    public class PersonResponse
    {
        public Guid PersonId { get; set; }
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string? CountryID { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public bool? ReceiveNewsLetters { get; set; }
        public string? Age { get; set; }
        /// <summary>
        /// Compares the current object data with the parameter object
        /// </summary>
        /// <param name="obj">The PersonResponse Object to compare</param>
        /// <returns>True or false, indicating wheather all person details are matched with specified parameter object</returns>

        public override bool Equals(object? obj)
        {
            if (obj == null || obj.GetType() != typeof(PersonResponse))
                return false;
            PersonResponse personToCompare = (PersonResponse)obj;

            return PersonId == personToCompare.PersonId &&
         PersonName == personToCompare.PersonName &&
         Email == personToCompare.Email &&
         DateOfBirth == personToCompare.DateOfBirth &&
         Gender == personToCompare.Gender &&
         CountryID == personToCompare.CountryID &&
         Address == personToCompare.Address &&
         ReceiveNewsLetters == personToCompare.ReceiveNewsLetters;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override string ToString()
        {
            return $"Person ID:{PersonId},Person Name:{PersonName}," +
                $"Email:{Email}, Date of Birth:{DateOfBirth?.ToString(
                    "dd MMM yyyy")},Gender:{Gender}, Country ID={CountryID}," +
                    $"Country:{Country},Address={Address}, Receive News " +
                    $"Letters:{ReceiveNewsLetters}";
        }

    }
    public static class PersonExtensions
    {
        /// <summary>
        /// Converts a Person object to a PersonResponse object
        /// </summary>
        /// <param name="person">Returns the converted PersonResponse object</param>
       
        public static PersonResponse ToPersonResponse(this Person person )
        {
            return new PersonResponse()
            {
                PersonId = person.PersonID ?? Guid.Empty,
                PersonName = person.PersonName,
                Email = person.Email,
                DateOfBirth = person.DateOfBirth,
                ReceiveNewsLetters = person.ReceiveNewsLetters,
                Address = person.Address,
                CountryID = Convert.ToString( person.CountryID),
                Gender = person.Gender,
                Age = (person.DateOfBirth!=null) ? Math.Round((DateTime.Now - person.DateOfBirth.Value).TotalDays / 365.25).ToString() : null
            };
        }
    }
}
