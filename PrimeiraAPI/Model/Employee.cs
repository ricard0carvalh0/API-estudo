using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PrimeiraAPI.Model
{
    [Table("employee")]
    public class Employee
    {
        [Key]
        public int id { get; private set; }

        public string name { get; private set; }

        public int age { get; private set; }

        public byte[] photo { get; private set; }

        public Employee(string name, int age, byte[] photo) 
        {
            this.name = name;
            this.age = age;
            this.photo = photo;
        }
    }
}
