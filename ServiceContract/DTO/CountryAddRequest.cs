using System;
using System.Collections.Generic;
using Entities1;
namespace ServiceContract.DTO
{
    /// <summary>
    /// DTO Class for add new Country
    /// </summary>
    public class CountryAddRequest
    {
        public string? CountryName {  get; set; }


        public Country TCountry()
        {
            return new Country()
            {
                CountryName = CountryName,
            };
        }
    }
}
