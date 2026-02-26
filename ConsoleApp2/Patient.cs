using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Patient
    {
        //fields
        private bool empty;
        private static int _nextId = 1;
        private int _id = 0;
        public int Id { get { return _id; } }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int age { get; set; }
        public string phone { get; set; }

        // properties
        public Patient(string first_name , string last_name , int Age , string Phone, bool Empty = false)
        {
            if (Empty)
            {
                _id = 0;
            }
            else
            {
            _id = _nextId++;
            }
            firstName = first_name;
            lastName = last_name;
            age = Age;
            phone = Phone;
        }
        public string GetFullName()
        {
            return firstName + " " + lastName;
        }
    }
}
