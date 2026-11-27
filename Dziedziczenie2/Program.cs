
using Dziedziczenie2.Models;
using Dziedziczenie2.Models.Task;

//var t = new Ticket("Diuna",25.99m);
//var studentt = new StudentTicket(t);
//var v = new VipTicket("Diuna", 25.99m, 15m);

////Console.WriteLine($"{t.Name} w cenie {t.GetPrice()} zł");
//Console.WriteLine(t);
//Console.WriteLine(studentt);
//Console.WriteLine(v);

Product product3 = new Product("test", 15.1m,12);
Console.WriteLine(product3);
Product product1 = new Product("test2", 15m);
Console.WriteLine(product1);
Product product2 = new Product(product1);
Console.WriteLine(product2);


Console.WriteLine(product3.TotalValue);
Console.WriteLine(product3.ChangePrice());
Console.WriteLine(product3);
Console.WriteLine(product1);
Console.WriteLine(product2);