using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_assignment_1.Models
{
    internal class Category
    {
        public Category() { }
        public Category(string name, string description, bool? isActive)
        {
            Name = name;
            Description = description;
            IsActive = isActive ?? IsActive;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

    }
}
