using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    public class Phone : Product
    {
        public int RAM { get; set; }
        public string Color { get; set; }
        public decimal Balance { get; set; }


        public Phone(string brandName, string model, decimal price, decimal cost, int count,
                int ram, string color = "Black")
       : base(brandName, model, price, cost, count)
        {
            RAM = ram;
            Color = string.IsNullOrEmpty(color) ? "Black" : color;
            Balance = 0;
        }
        public void Call(int seconds)
        {
            if (seconds <= 0)
            {
                Console.WriteLine("Yalnis saniye");
                return;
            }
            decimal cost = seconds * 0.1m;
            if (Balance >= cost)
            {
                Balance -= cost;
                Console.WriteLine("Zeng edildi");
            }
            else
            {
                Console.WriteLine("Balans kifayet qeder deyil");
            }

        }


        public void Pay(decimal money)
        {
            if (money > 0)
            {
                Balance += money;
                Console.WriteLine($"{money} manat balansınıza əlavə edildi.");
            }
            else
            {
                Console.WriteLine("Yalnis mebleg");
            }
        }

        public void Show()
        {
            Console.WriteLine($"Brand Name: {BrandName}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Cost: {Cost}");
            Console.WriteLine($"Income: {Income}");
            Console.WriteLine($"Count: {Count}");
            Console.WriteLine($"RAM: {RAM} GB");
            Console.WriteLine($"Color: {Color}");
            Console.WriteLine($"Balance: {Balance} manat");
        }

    }
}
