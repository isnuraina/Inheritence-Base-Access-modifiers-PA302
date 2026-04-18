using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    public class Product
    {
       
        public string BrandName { get; set; }
        public string Model { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public decimal Income { get; set; }
        public int Count { get; set; }
        public Product(string brandName, string model, decimal price, decimal cost, int count)
        {
            BrandName = brandName;
            Model = model;
            Price = price;
            Cost = cost;
            Count = count;
            Income = 0;
            Count=count<0 ?0:count; //ternary operator in c#
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Brand Name: {BrandName}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Cost: {Cost}");
            Console.WriteLine($"Income: {Income}");
            Console.WriteLine($"Count: {Count}");
        }   

        public void Sale(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("Yalnis miqdar");
                return;
            }
            if (Count >= quantity)
            {
                decimal profitPerItem = Price - Cost;
                Income += profitPerItem * quantity;
                Count -= quantity; //Count = Count - quantity;
                Console.WriteLine($"{quantity} eded mehsul satildi");
            }
            else
            {
                Console.WriteLine("Kifayet qeder mehsul yoxdur");
            }
        }

        public void Refill(int count)
        {
            if (count > 0)
            {
                Count += count; //Count = Count + count;
                Console.WriteLine($"{count} eded mehsul elave olundu");
            }
            else
            {
                Console.WriteLine("Yalnis miqdar");
            }
        }
    }

}
