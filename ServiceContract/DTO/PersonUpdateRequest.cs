using Entities1;
using ServiceContract.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContract.DTO
{
    /// <summary>
    /// Represents the DTO Class that contains person details to update
    /// </summary>
public class PersonUpdateRequest
    {
        [Required(ErrorMessage ="PersonID Can't be blank")]
        public Guid PersonID { get; set; }   
        [Required(ErrorMessage = "Person name can't be blank")]
        public string? PersonName { get; set; }
        [Required(ErrorMessage = "Email can't be blank")]
        [EmailAddress(ErrorMessage = "Email shoul be valid email")]

        public string? Email { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public GenderOptions? Gender { get; set; }
         public string? Address { get; set; }

     public bool   ReceiveNewsLetters { get; set; }

    public Guid? CountryID { get; set; }

     

        /// <summary>
        /// Converts the current object of PersonAddRequest into a new object of person type
        /// </summary>
        /// <returns>Returns person object</returns>

        public Person ToPerson()
        {

            return new Person()
            {
                PersonID = PersonID,
                PersonName = PersonName,
                Email = Email,
                DateOfBirth = DateOfBirth,
                Gender = Gender.ToString(),
                CountryID = CountryID,
             
            };
        }

    }
}
