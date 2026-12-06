using Domain.Entities; 
using System; 
using System.Collections.Generic; 
using System.Text; 
 using System.Threading.Tasks; 
using Domain.Interface;
using ConsoleApplication9;
namespace Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}

