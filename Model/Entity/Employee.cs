using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CrudApi.Model.Entity
{
    public class Employee
    {
        public Guid Id {get; set;}= Guid.NewGuid();
        public required string Name {get; set;}
        public required string Email {get; set;}
        public string? Phone {get; set;}
        public  decimal Salary {get; set;} = 0.0m;

    }
}


