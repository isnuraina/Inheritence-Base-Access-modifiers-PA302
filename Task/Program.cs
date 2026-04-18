//using Task;

//Product product1 = new Product("Apple", "iPhone 14 Pro Max", 1099.99m, 899.99m, 10);
//product1.PrintInfo();

//Console.WriteLine("---------------------------------");
//product1.Sale(3);
//product1.PrintInfo();
//Console.WriteLine("---------------------------------");
//product1.Refill(5);
//product1.PrintInfo();


using Task;

Phone phone1=new Phone("Apple","iphone 15",2000,1500,10,8);   
//phone1.PrintInfo();
//Console.WriteLine("---------------------------");
//phone1.Sale(2);
//phone1.PrintInfo();
//phone1.Refill(5);
//Console.WriteLine("---------------------------");
//phone1.PrintInfo();

phone1.Show();
Console.WriteLine("----------------------------------");
phone1.Pay(50);
phone1.Show();
Console.WriteLine("----------------------------------");
Console.WriteLine("Nuraneye zeng edirem");
phone1.Call(300);
phone1.Show();
