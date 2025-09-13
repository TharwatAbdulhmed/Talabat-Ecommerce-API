namespace Talabat_Core.Identitiy
{
    public class Address
    {
        public int id {  get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        //forgin key 
        public string AppUserId { get; set; }
        //Navigation Property
        public AppUser user { get; set; }
    }
}