
using System.Runtime.CompilerServices;

namespace CBAInterviewPrep
{
    internal class ImmutableEmployee
    {
        private readonly int _id;
        private readonly DateTime _dateOfJoining;
        private readonly string _name;
        private readonly Address _address; 

        public ImmutableEmployee(int id, DateTime dateOfJoining, string name, Address address)
        {
            _id = 0;
            _dateOfJoining = DateTime.MinValue;
            _name = string.Empty;
            _address = new Address(string.Empty, string.Empty);
        }

        public int Id => _id;
        public DateTime DateOfJoining => _dateOfJoining;
        public string Name => _name;
        public Address Address => new Address(_address?.Street, _address?.City);
    }

    internal class Address
    {
        public string? Street { get; init; }
        public string? City { get; init; }

        public Address(string street, string city)
        {
            Street = street;
            City = city;
        }
    }
}
