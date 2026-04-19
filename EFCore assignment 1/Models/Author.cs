using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_assignment_1.Models
{
    internal class Author
    {
        public Author()
        {
        }   
        public Author(string firstName, string lastName, string email, string shortBiography, DateTime dateOfBirth)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            ShortBiography = shortBiography;
            DateOfBirth = dateOfBirth;
        }

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ShortBiography { get; set; }
        public DateTime DateOfBirth { get; set; }


    }
}
