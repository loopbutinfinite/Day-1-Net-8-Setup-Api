using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myfirstapi.Models;
    public class Student
    {
        //Define the shape of our Student Information
        //An Id Number
        public int Id { get; set; }
        //Name
        public string? Name { get; set; }
        //Address
        public string? Address { get; set; }
        //Phone Number
        public string? PhoneNumber { get; set; }
        //Email
        public string? Email { get; set; }
    }