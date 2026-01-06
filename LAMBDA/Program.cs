// See https://aka.ms/new-console-template for more information
using LAMBDA;
//initialize list of employees
List<Employee> employees = new List<Employee>
{
    new Employee { Id = 1, FirstName = "John", LastName = "Doe" },
    new Employee { Id = 2, FirstName = "Joe", LastName = "Smith" },
    new Employee { Id =3, FirstName = "Sam", LastName = "Brown" },
    new Employee { Id = 4, FirstName = "Joe", LastName = "Davis" },
    new Employee { Id = 5, FirstName = "Mike", LastName = "Wilson" },
    new Employee { Id = 6, FirstName = "Anna", LastName = "Taylor" },
    new Employee { Id = 7, FirstName = "Joe", LastName = "Anderson" },
    new Employee { Id = 8, FirstName = "Sara", LastName = "Thomas" },
    new Employee { Id = 9, FirstName = "David", LastName = "Jackson" },
    new Employee { Id = 10, FirstName = "Joe", LastName = "White" }
};
//create new list to hold employees with first name "Joe"
List<string> newList = new List<string>();

Console.WriteLine("Using foreach loop:");
//iterate through employees and add those with first name "Joe" to newList
foreach (Employee emp in employees)
{//check if first name is "Joe"
    if (emp.FirstName == "Joe") {
        //if firstName is Joe then add to newList
        newList.Add(emp.FirstName);
        Console.WriteLine(emp.FirstName);
    }
}

Console.WriteLine("\nUsing Lambda expressions:");
//use lambda expression to filter employees objects with first name "Joe", then using ToList() to convert the result to a list
List<Employee> lambdaList = employees.Where(emp => emp.FirstName == "Joe").ToList();
foreach (Employee emp in lambdaList)
{//just console logging to check
    Console.WriteLine(emp.FirstName);
}

//use lambda expression to filter employees objects with Id greater than 5, then using ToList() to convert the result to a list
List<Employee> lambdaListTwo = employees.Where(emp => emp.Id > 5).ToList();
foreach (Employee emp in lambdaListTwo)
{
    Console.WriteLine(emp.Id);
}

