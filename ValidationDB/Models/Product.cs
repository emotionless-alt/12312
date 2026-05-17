using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ValidationDB.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public double Price { get; set; }
        public string Discription { get; set; } = "";
    }
}
