
using Domain.Cls;


//var persons = new List<Person>
//{
//    new Person { Name = "Ali", Age = 25 },
//    new Person { Name = "Madina", Age = 34 },
//    new Person { Name = "Omar", Age = 41 },
//    new Person { Name = "Zarina", Age = 29 },
//    new Person { Name = "Rustam", Age = 55 },
//    new Person { Name = "Laylo", Age = 38 },
//    new Person { Name = "Jamshed", Age = 19 },
//    new Person { Name = "Farid", Age = 60 },
//    new Person { Name = "Nilufar", Age = 45 },
//    new Person { Name = "Akmal", Age = 31 }
//};
//
//var cars = new List<Cars>
//{
//    new Cars { Model = "Toyota Camry", Year = 2015 },
//    new Cars { Model = "BMW X5", Year = 2020 },
//    new Cars { Model = "Mercedes C200", Year = 2018 },
//    new Cars { Model = "Honda Civic", Year = 2015 },
//    new Cars { Model = "Audi A6", Year = 2020 },
//    new Cars { Model = "Hyundai Elantra", Year = 2017 },
//    new Cars { Model = "Kia K5", Year = 2018 },
//    new Cars { Model = "Lexus RX", Year = 2021 },
//    new Cars { Model = "Nissan Altima", Year = 2017 },
//    new Cars { Model = "Ford Focus", Year = 2015 }
//};

//task1
//var filtr = persons
//    .AsParallel()
//    .Where(p => p.Age > 30)
//    .Select(p => p.Name);
//
//foreach (var name in filtr)
//{
//    Console.WriteLine(name);
//}

//query
//var result = from p in persons.AsParallel()
// where p.Age > 30
// select p.Name;
//
//foreach (var name in result)
//{
//    Console.WriteLine(name);
//}

//task2 
//var AvaergeCount = persons
//.AsParallel()
//.GroupBy(p => p.Age)
//    .Select(g => new
//    {
//        Age = g.Key,
//        Count = g.Count()
//    });
//    foreach (var item in AvaergeCount)
//{
//    Console.WriteLine($"Age: {item.Age}, Count: {item.Count}");
//}

//query syntax
//var AvaergeCount1 = from p in persons.AsParallel()
//    group p by p.Age into g
//    select new
//    {
//        Age = g.Key,
//        Count = g.Count()
//    };
//    foreach (var item in AvaergeCount1)
//{
//    Console.WriteLine($"Age: {item.Age}, Count: {item.Count}");
//}

//task 3
//var FiveTopPeople = persons
//.AsParallel()
//.AsOrdered()
//.OrderByDescending(x => x.Age)
//.Take(5);
//
//    foreach (var item in FiveTopPeople)
//{
//    Console.WriteLine($"Age: {item.Age}");
//}


//query 
//var FiveTopPeople1 =(from p in persons.AsParallel().AsOrdered()
//    orderby p.Age descending
//    select p)
//    .Take(5);
//
//        foreach (var item in FiveTopPeople1)
//{
//    Console.WriteLine($"Age: {item.Age}");
//}



//  var carGroups = cars
// .AsParallel()
// .GroupBy(c => c.Year)
// .Select(g => new
// {
//     Year = g.Key,
//     Count = g.Count()
// });
//
//    foreach (var item in carGroups)
//    {
//        Console.WriteLine($"Year: {item.Year}, Count: {item.Count}");
//    }
//    


//query
// var carGroups =
//from c in cars.AsParallel()
//group c by c.Year into g
//select new
//{
//    Year = g.Key,
//    Count = g.Count()
//};
//
//    foreach (var item in carGroups)
//    {
//        Console.WriteLine($"Year: {item.Year}, Count: {item.Count}");
//    }


var cars = new List<Car>
{
    new Car { Model = "Toyota Camry", Price = 25000, Color = "White", Year = 2018 },
    new Car { Model = "BMW X5", Price = 55000, Color = "Black", Year = 2020 },
    new Car { Model = "Mercedes C200", Price = 48000, Color = "Silver", Year = 2019 },
    new Car { Model = "Audi A6", Price = 52000, Color = "Black", Year = 2021 },
    new Car { Model = "Honda Civic", Price = 22000, Color = "White", Year = 2017 },
    new Car { Model = "Lexus RX", Price = 60000, Color = "Gray", Year = 2022 },
    new Car { Model = "Kia K5", Price = 28000, Color = "Blue", Year = 2020 },
    new Car { Model = "Hyundai Elantra", Price = 23000, Color = "Red", Year = 2018 },
    new Car { Model = "Ford Focus", Price = 21000, Color = "Blue", Year = 2016 },
    new Car { Model = "Nissan Altima", Price = 26000, Color = "Gray", Year = 2019 }
};

var orders = new List<Order>
{
    new Order { Customer = "Ali", Value = 1000 },
    new Order { Customer = "Ali", Value = 1500 },
    new Order { Customer = "Madina", Value = 2000 },
    new Order { Customer = "Madina", Value = 2500 },
    new Order { Customer = "Omar", Value = 3000 },
    new Order { Customer = "Omar", Value = 1200 },
    new Order { Customer = "Zarina", Value = 1800 },
    new Order { Customer = "Rustam", Value = 2200 },
    new Order { Customer = "Rustam", Value = 1700 },
    new Order { Customer = "Laylo", Value = 900 }
};

var employees = new List<Employee>
{
    new Employee { Name = "Ali", Department = "IT", Position = "Developer" },
    new Employee { Name = "Madina", Department = "HR", Position = "Manager" },
    new Employee { Name = "Omar", Department = "IT", Position = "Tester" },
    new Employee { Name = "Zarina", Department = "Finance", Position = "Accountant" },
    new Employee { Name = "Rustam", Department = "IT", Position = "Developer" },
    new Employee { Name = "Laylo", Department = "HR", Position = "Recruiter" },
    new Employee { Name = "Farid", Department = "Finance", Position = "Manager" },
    new Employee { Name = "Nilufar", Department = "IT", Position = "Analyst" },
    new Employee { Name = "Akmal", Department = "Finance", Position = "Accountant" },
    new Employee { Name = "Jamshed", Department = "HR", Position = "Assistant" }
};


//task
//  var averagePrice = cars
//        .AsParallel()
//        .Average(c => c.Price);
//
//    var expensiveCars = cars
//        .AsParallel()
//        .Where(c => c.Price > averagePrice);
//
//    var totalPrice = expensiveCars
//        .Sum(c => c.Price);
//
//       foreach (var car in expensiveCars)
//    {
//        Console.WriteLine($"{car.Model} - {car.Price}");
//       totalPrice = totalPrice + car.Price;
//    }
//    
    //qeure

//    var averagePrice = cars
//        .AsParallel()
//        .Average(c => c.Price);
//
//    var expensiveCars =
//        from c in cars.AsParallel()
//        where c.Price > averagePrice
//        select c;
//
//    var totalPrice = expensiveCars.Sum(c => c.Price);
//
//      foreach (var car in expensiveCars)
//    {
//        Console.WriteLine($"{car.Model} - {car.Price}");
//       totalPrice = totalPrice + car.Price;
//    }


//task 2

//var group = orders
//    .GroupBy(o => o.Customer)
//    .Select(g => new
//    {
//        Customer = g.Key,
//        Total = g.Sum(x => x.Value),
//        Count = g.Count(),
//        Average = g.Average(x => x.Value)
//    });
//
//foreach (var item in group)
//{
//    Console.WriteLine($"Customer: {item.Customer}");
//    Console.WriteLine($"Total: {item.Total}");
//    Console.WriteLine($"Count: {item.Count}");
//    Console.WriteLine($"Average: {item.Average}");
//}

//qyery
//var group =
//    from o in orders
//    group o by o.Customer into g
//    select new
//    {
//        Customer = g.Key,
//        Total = g.Sum(x => x.Value),
//        Count = g.Count(),
//        Average = g.Average(x => x.Value)
//    };
//
//foreach (var item in group)
//{
//    Console.WriteLine($"Customer: {item.Customer}");
//    Console.WriteLine($"Total: {item.Total}");
//    Console.WriteLine($"Count: {item.Count}");
//    Console.WriteLine($"Average: {item.Average}");
//}


//task 3
// var top10Cars = cars
// .AsParallel()
// .OrderByDescending(c => c.Price)
// .Take(10);
//
//  foreach (var car in top10Cars)
//  {
//      Console.WriteLine($"{car.Model} - {car.Price}");
//  }

//qery
// var top10Cars =
// (from c in cars.AsParallel()
//  orderby c.Price descending
//  select c)
// .Take(10);
//
//    foreach (var car in top10Cars)
//    {
//        Console.WriteLine($"{car.Model} - {car.Price}");
//    }


//task 4
// var Colors = cars
//.AsParallel()
//.Select(c => c.Color)
//.Distinct();
//
//    foreach (var color in Colors)
//    {
//        Console.WriteLine(color);
//    }

//task 5
//var sortedEmployees = employees
//.OrderBy(e => e.Department)
//.ThenBy(e => e.Position)
//.ThenBy(e => e.Name);
//
//foreach (var e in sortedEmployees)
//{
//    Console.WriteLine($"{e.Department} - {e.Position} - {e.Name}");
//}


//qeuure
//var sortedEmployees =
// from e in employees
// orderby e.Department, e.Position, e.Name
// select e;
//
//foreach (var e in sortedEmployees)
//{
//    Console.WriteLine($"{e.Department} - {e.Position} - {e.Name}");
//}