using Microsoft.EntityFrameworkCore;

namespace Task.Data.Entites
{
    [Owned]
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }          
        public int BuildingNumber  { get; set; }
    }
}
