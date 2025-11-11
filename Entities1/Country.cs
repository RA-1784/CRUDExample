using System.ComponentModel.DataAnnotations;

namespace Entities1
{
    public class Country
    {

        /// <summary>
        /// Domain Model for storing Country Details
        /// </summary>
        [Key]
        public Guid CountryID { get; set; }

        public string ? CountryName { get; set; }
    }
}
