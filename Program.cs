// See https://aka.ms/new-console-template for more information
using CBAInterviewPrep;
using CBAInterviewPrep.DesignPatterns.Behavioural;
using CBAInterviewPrep.DesignPatterns.Structural;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

//Console.WriteLine("Hello, World!");

//ClassSample cs = new ClassSample("Sample Class");
//cs.PrintHello("Calling Sample Class");
////cs.age = -10; // This will throw exception as age cannot be negative
////cs.Name = "New Name"; // This will give error as Name property has private set accessor
//cs.Id = 101; // This is allowed as Id property has internal set accessor
//cs.Secret = "My Secret"; // This is allowed as Secret property has private get accessor
////Console.Write(cs.Secret); // This will give error as Secret property has private get accessor
////cs.Dept = "IT"; // This is not allowed as Dept property has init accessor

//ConstructorClassSample ccs = new ConstructorClassSample();
//var s1 = Singleton.Instance;

// String Reversal
//string? input = "Balaji";

//for (int i = input.Length - 1; i >= 0; i--)
//{
//    Console.WriteLine(input[i]);
//}

//StringBuilder sb = new StringBuilder();
//for (int i = input.Length - 1; i >= 0; i--)
//{
//    sb.Append(input[i]);
//}
//Console.WriteLine(sb.ToString());

//Console.WriteLine(string.Concat(input.Reverse()));

//Console.WriteLine(input.Reverse().ToArray());

// Reversing Words in  a sentence



// Check Palindrome

//string input = "Madamud";

//string reversed = string.Concat(input.ToLower().Reverse());

//if (input.ToLower().Equals(reversed))
//{
//    Console.WriteLine($"{input} is a Palindrome");
//}
//else
//{
//    Console.WriteLine($"{input} is not a Palindrome");
//}

// Count Vowels and Consonants

//string input = "Welcome to CBA Interview Prep";
//string lowerInput = input.ToLower();
//int vowelCount = 0;
//int consonsntaCount = 0;

//foreach (char c in lowerInput)
//{
//    if ("aeiou".Contains(c))
//    {
//        vowelCount++;
//    }
//    else if (char.IsLetter(c))
//    {
//        consonsntaCount++;
//    }
//}
//Console.WriteLine($"Vowels: {vowelCount}, Consonants: {consonsntaCount}");

// Find max and min in an array

//int[] numbers = { 45, 23, 67, 12, 89, 5, 90, 33 };
//int max = numbers[0];
//int min = numbers[0];

//for(int i =1; i < numbers.Length; i++)
//{
//    if (numbers[i] > max)
//    {
//        max= numbers[i];
//    } 
//    if (numbers[i]< min)
//    {
//        min = numbers[i];
//    }
//}
//Console.WriteLine($"MAx: {max}, Min = {min}");

//int[] numbers = { 45, 23, 67, 12, 89, 5, 90, 33 };
//Console.WriteLine($"Max: {numbers.Max()}, Min: {numbers.Min()}");

// Sum of digits in a number
//int number = 12345;
//int sum = 0;
//while(number !=0 )
//{
//    sum += number % 10;
//    number /= 10;
//}
//Console.WriteLine($"Sum of digits: {sum}");

// Swap two variables
//int a = 10, b = 20;
//a += b;
//b = a - b;
//a -= b;
//Console.WriteLine($"a: {a}, b: {b}");

// Swap two variables Xor

//int a = 10, b = 20;
//a ^=  b; // Step 1: a now holds the XOR of a and b
//b = a ^ b; // Step 2: b is now original a
//a ^= b; // Step 3: a is now original b
//Console.WriteLine($"a: {a}, b: {b}");

// Fibonacci Series
//int n = 10;
//int a = 0, b = 1;

//for(int i = 0; i <10; i++)
//{
//    Console.WriteLine(a + " ");
//    int next = a + b;
//    a = b;
//    b = next;
//}

// Fibonacci Series Recursion
//void PrintFibonacci(int a, int b, int count)
//{
//    if(count == 0)
//    { 
//        return;
//    }
//    Console.WriteLine(a + " ");
//    PrintFibonacci(b, a + b, count - 1);
//}

//PrintFibonacci(0, 1, 20);

// Factorial of a number
//int num = 5;
//int factorial = 1;

//for(int i = 1; i <= num; i++)
//{
//    factorial *= i;
//}

//Console.WriteLine($"Factorial of {num} is {factorial}");

// Factorial using Recursion
//void Factorial(int num, int factorial)
//{
//    if(num == 0)
//    {
//        Console.WriteLine($"Factorial is {factorial}");
//        return;
//    }
//    else
//    {
//        Factorial(num - 1, factorial * num);
//    }
//}

//Factorial(5, 1);

// Check Prime number
//int number = 2;
//bool isPrime = true;

//if (number <= 1)
//{
//    isPrime = false;
//}
//else
//{
//    for(int i=2; i<=Math.Sqrt(number); i++)
//    {
//        if(number%i == 0)
//        {
//            isPrime = false;
//            break;
//        }
//    }
//}
//if (isPrime)
//{
//    Console.WriteLine($"{number} is a Prime Number");
//}
//else
//{
//    Console.WriteLine($"{number} is not a Prime Number");
//}

// Delegates, Func, Action, Predicate
//Action<int> print = (a) =>  Console.WriteLine(a);
//Func<int, int> func = (a) => a ^ 2;
//Predicate<int> isEven = (num) => num % 2 == 0;
//print(10);
//Console.WriteLine(func(5));
//Console.WriteLine(isEven(5));

// Count Number of words in a sentence
//string input = "Welcome to CBA Interview Prep";
//string[] words = input.Split(' ').ToArray();
//Console.WriteLine($"Number of Words in Given String: {words.Length}");

// Remove Duplicates from an array
//int[] numbers = { 1, 2, 3, 2, 4, 5, 1, 6, 3 };
//int[] distinctNumbers = numbers.Distinct().ToArray();
//Console.WriteLine(string.Join(", ", distinctNumbers));

// Remove Duplicates from an array without using in built methods
//int[] numbers = { 1, 2, 3, 2, 4, 5, 1, 6, 3 };
//List<int> distinctNumbers = new List<int>();
//foreach(int num in numbers)
//{
//    if(!distinctNumbers.Contains(num))
//    {
//        distinctNumbers.Add(num);
//    }
//}   
//Console.WriteLine(string.Join(", ", distinctNumbers));

// Remove Duplicates from an array using hashset
//int[] numbers = { 1, 2, 3, 2, 4, 5, 1, 6, 3 };    
//HashSet<int> distinctNumbers = new HashSet<int>(numbers);
//Console.WriteLine(string.Join(", ", distinctNumbers));

// Check Armstrong number
//int number = 153; // 1^3 + 5^3 + 3^3 = 153    
//int sum = 0;  
//int temp = number;
//int digits = number.ToString().Length;
//while(temp != 0)
//{
//    int remainder = temp % 10;
//    sum += (int)Math.Pow(remainder, digits);
//    temp /= 10;
//}
//if (sum == number)
//{
//    Console.WriteLine($"{number} is an Armstrong Number");
//}

// GCD of two numbers
//int a = 56, b = 98;
//while(b != 0)
//{
//    int temp = b;
//    b = a % b;
//    a = temp;
//}
//Console.WriteLine($"GCD is {a}");

// Find Second Largest Element in an array
//int[] numbers = { 45, 23, 67, 12, 89, 5, 90, 33 };
//Array.Sort(numbers);
//Console.WriteLine($"Second Largest Element is: {numbers[numbers.Length - 2]}");

// Find Second Largest Element in an array without array methods
//int[] numbers = { 45, 23, 67, 12, 89, 5, 90, 33 };
//int largest = int.MinValue;
//int secondLargest = int.MinValue;
//foreach (int num in numbers)
//{
//    if (num > largest)
//    { 
//        secondLargest = largest;
//        largest = num;
//    }
//    else if (num > secondLargest && num != largest)
//    {
//        secondLargest = num;
//    }
//}
//Console.WriteLine($"Second Largest Element is: {secondLargest}");

// Generic method to swap two variables
//static void Swap<T>(ref T a, ref T b)
//{
//    T temp = a;
//    a = b;
//    b = temp;
//} 
//var x = 10;
//var y = 30;
//Console.WriteLine($"Before Swap: x = {x}, y = {y}");
//Swap<int>(ref x, ref y);
//Console.WriteLine($"After Swap: x = {x}, y = {y}");

//var str1 = "Hello";
//var str2 = "World";
//Console.WriteLine($"Before Swap: str1 = {str1}, str2 = {str2}");
//Swap<string>(ref str1, ref str2);
//Console.WriteLine($"After Swap: str1 = {str1}, str2 = {str2}");

// Linq Exercises

// Find Duplicates in a list
//List<int> numbers = new List<int> { 1, 2, 3
//, 2, 4, 5, 1, 6, 3 };

//var duplicates = numbers.GroupBy(x => x).Where(g => g.Count() > 1).Select(numbers => numbers.Key).ToList();

//foreach(int i in duplicates)
//{
//    Console.WriteLine(i);
//}

// Find frequency of elements in list
//List<int> numbers = new List<int> { 1, 2, 3
//, 2, 4, 5, 1, 6, 3 };
//var frequency = numbers.GroupBy(x => x).Select(y => new { Number = y.Key, Count = y.Count() }).ToList();

//foreach(var item in frequency)
//{
//    Console.WriteLine($"Number: {item.Number}, Count: {item.Count}");
//}

// Find Common elements between two list
//List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };
//List<int> list2 = new List<int> { 3, 4, 5 };
//var commonElements = list1.Intersect(list2).ToList();
//Console.WriteLine(string.Join(',', commonElements));

// Find Distinct elements in a list
//List<int> num = new List<int> { 1, 2, 1, 2, 3,4,5,3,6};
//var distinctElements = num.Distinct().ToList();
//Console.WriteLine(string.Join(", ", distinctElements));

// Filter employees based on salary greater than a certain amount
//List<Employee> employees = new List<Employee>
//{
//    new Employee { Id = 1, Name = "Balaji", Salary = 60000 },
//    new Employee { Id = 2, Name = "Mahin", Salary = 45000 },
//    new Employee { Id = 3, Name = "Sashvik", Salary = 75000 },
//    new Employee { Id = 4, Name = "John", Salary = 30000 },
//    new Employee { Id = 5, Name = "Doe", Salary = 90000 },
//};

//var highSalariedEmployees = employees.Where(e => e.Salary > 35000);
//foreach(var emp in highSalariedEmployees)
//{
//    Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
//}

// Find All Even Numbers
//List<int> numbers = new List<int>() { 1,2,3,4,5,6,7,8,9,10};
//var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
//foreach(int i in evenNumbers)
//{
//    Console.WriteLine(i);
//}

// Find Top N salaries
//List<int> Salaries = new List<int>() { 1000, 2000, 5000, 3000, 4000, 10000 };
//int n = 2;
//var topSalaries = Salaries.OrderByDescending(s => s).Take(n).ToList();
//var average = Salaries.Average();
//Console.WriteLine($"Average Salary: {average}");
//foreach (int salary in topSalaries)
//    {
//    Console.WriteLine(salary);
//}

// Find Employees Grouped by Department
//List<Employee> employees = new List<Employee>
//{
//    new Employee { Id = 1, Name = "Balaji", Dept = "IT" },
//    new Employee { Id = 2, Name = "Mahin", Dept = "HR" },
//    new Employee { Id = 3, Name = "Sashvik", Dept = "IT" },
//    new Employee { Id = 4, Name = "John", Dept = "Finance" },
//    new Employee { Id = 5, Name = "Doe", Dept = "HR" },
//};

//// Find Count of employees in each department
//var Department = employees.GroupBy(e => e.Dept).Select(g => new { DeptNAme = g.Key, Count = g.Count()});

//foreach(var dept in Department)
//{
//    Console.WriteLine($"Department: {dept.DeptNAme}, Count: {dept.Count}");
//}

// Find Duplicate Elements
//List<int> numbers = [1,2,1,3,2,4,3,4,5,6,7,5];
//var duplicatedElements = numbers.GroupBy(n => n).Where(g => g.Count() > 1).Select (g=>g.Key).ToList();
//Console.WriteLine("Duplicate Elements: " + string.Join(", ", duplicatedElements));

// Flatten List of Lists
//List<List<int>> listOfLists = new List<List<int>>
//{
//    new List<int> {1,2,3},
//    new List<int> {4,5,6},
//    new List<int> {7,8,9}
//};
//var flattenedLists = listOfLists.SelectMany(l => l).ToList();
//Console.WriteLine("Flattened List: " + string.Join(", ", flattenedLists));

// Join two collections
//List<int> list1 = [1, 2, 3, 4, 5];
//List<int> list2 = [6, 7, 8, 9, 10];
//var joinedList = list1.Concat(list2).ToList();
//var intersection = list1.Intersect(list2).ToList();
//Console.WriteLine("Intersection: " + string.Join(", ", intersection));  
//Console.WriteLine("Joined List: " + string.Join(", ", joinedList));

// Find Union of two lists
//List<int> list1 = [1, 2, 3, 4, 5];
//List<int> list2 = [4, 5, 6, 7, 8];
//var unionList = list1.Union(list2).ToList();

// Convert List to Dictionary
//List<Employee> employees = new List<Employee>
//{
//    new Employee { Id = 1, Name = "Balaji", Dept = "IT" },
//    new Employee { Id = 2, Name = "Mahin", Dept = "HR" },

//    new Employee { Id = 3, Name = "Sashvik", Dept = "IT" },
//    new Employee { Id = 4, Name = "John", Dept = "Finance" },
//    new Employee { Id = 5, Name = "Doe", Dept = "HR" },
//};
//var employeeDictionary = employees.ToDictionary(e => e.Id, e => e.Name);

//List<int> numbers = [1,2,1,3,2,4,3,4,5,6,7,5];
//var num = numbers.Where(n => n % 2 == 0).ToList();

//Console.WriteLine("Even Numbers: " + string.Join(", ", num));







// BAsic Syntax related Code

//BankAccount ba = new BankAccount("12345", 1000, "Balaji");

//ba.DisplayBalance();
//ba.Credit(500);
//ba.Debit(250);
//ba.DisplayBalance();
//Console.ReadLine();

// Polymorphism
//abClass obj = new Polymorphism();
//obj.PrintMessage();

// Asynchronous Programming
// Create a Task That run asynchronously

//Console.WriteLine("MAin Method Starts");
//Task<int> task =Task.Run(() => 
//{
//    Console.WriteLine("Task Started");
//    // Simulate a long-running operation
//    Task.Delay(10000).Wait();
//    Console.WriteLine("Task Completed");
//    return 42;
//});
//Console.WriteLine("Main Method Continues...");

//int result = await task;
//Console.WriteLine($"Result from Task: {result}");
//Console.WriteLine("Main Method Ends...");

// Demonstrate async/await

////Step - 1 Main Thread starts the execution
//Console.WriteLine("Main Started");
////Step - 2 Main Threads calls ths aync method
//var result = await DoWorkAsync();
//Console.WriteLine("Main Ended");
//static async Task<int> DoWorkAsync()
//{
//    // Step - 3 Main Thread starts executing the moethod
//    Console.WriteLine("MEthod Started");
//    // Step - 4 Main Thread awaits here and releases the thread to do other work
//    await Task.Delay(10000);
//    Console.WriteLine("Method Ended");
//    return 50;
//}

// MAke multiple api calls concurrently

//List<string> routes = ["api/products", "api/orders", "api/invoice"];
//List<Task> tasks = [];

//foreach(string route in routes)
//{
//    tasks.Add(DownloadDataAsync(route));
//}
//await Task.WhenAll(tasks);
//Console.WriteLine("All Tasks Completed");

//static async Task DownloadDataAsync(string route)
//{
//    var baseURL = "https://example.com/";
//    HttpClient client = new HttpClient();
//    await client.GetAsync(baseURL + "route");
//}

// Parallel Processing Sample
//List<int> numbers = [1, 2, 3, 4, 5];
//var options = new ParallelOptions() { MaxDegreeOfParallelism = 3 };

//Parallel.ForEach(numbers,options, number =>
//{
//    Console.WriteLine($"Processing {number} on thread {Thread.CurrentThread.ManagedThreadId}");
//});

//Parallel.For(1, 6, i =>
//{
//    Console.WriteLine($"Processing {i} on thread {Thread.CurrentThread.ManagedThreadId}");
//});

// Thread Synchronization
//ThreadSynchronization.ExecuteTS();
//.SynchronizedExecuteTS();

// Task Cancellation
//using CancellationTokenSource cts = new();
//var task = CancellationTokenSample.LongRunningOperation(cts.Token);
//await Task.Delay(2000);
//cts.Cancel();
//Console.WriteLine("Cancellation Requested. Waiting for task to end...");

//try
//{
//    await task;
//}
//catch(OperationCanceledException)
//{
//    Console.WriteLine("Task was Cancelled!");
//}

// Semaphore Demo
//await SemaphoreDemo.executeSP();

// Consurrency Vs Parallelism
//await ConcurrencyVSParallelism.ConcurrentExecution();
//ConcurrencyVSParallelism.ParallelTaskExecution();

// Logical Coding Exercises
// 1. Check if two string are anagrams

//string str1 = "balaji";
//string str2 = "swapna";
//var charArray1 = str1.ToLower().ToCharArray();
//var charArray2 = str2.ToLower().ToCharArray();
//Array.Sort(charArray1);
//Array.Sort(charArray2);
//if(new string(charArray1) == new string(charArray2))
//{
//    Console.WriteLine("Anagram");
//}
//else
//{
//    Console.WriteLine("Not Anagram");
//}

// Longest Word in a sentence
//string? input = "Welcome to VJ Sidhu vlogs!";
//List<string?> wordList = [.. input.Split(' ')];
//string? longestWord = wordList.OrderByDescending(w => w.Length).FirstOrDefault();
//Console.WriteLine($"Longest Word is: {longestWord}");

//Remove Duplicates from a string using HAsh Set
//string input = "programming";
//List<char> chars = [];
//foreach(char c in input)
//{
//    if(!chars.Contains(c))
//    {
//        chars.Add(c);
//    }
//}

//Console.WriteLine("String after removing duplicates: " + string.Join("", chars));

// Find First Non Repeating Character in a string
//string input = "balaji";
//Dictionary<char, int> charCount = [];
//foreach(char c in input)
//{
//    if (charCount.ContainsKey(c))
//    {
//        charCount[c]++;
//    }
//    else
//    {
//        charCount[c] = 1;
//    }
//}
//foreach(var kvp in charCount)
//{
//    if(kvp.Value == 1)
//    {
//        Console.WriteLine($"First Non Repeating Character is: {kvp.Key}");
//        break;
//    }
//}

// Check if string contains digits only digits
//string input = "Check if string contains digits only digits 9";
//bool isDigitsonly = input.Any(char.IsDigit);
//Console.WriteLine($"String contains digits only: {isDigitsonly}");

// Find Sum of all Digits in a string
//string input = "abc123xyz";
//int sum = 0;

//foreach(char c in input)
//{
//    if(char.IsDigit(c))
//    {
//        sum += (int)char.GetNumericValue(c);
//    }
//}
//Console.WriteLine($"Sum of all digits in the string: {sum}");
//int sum = input.Where(char.IsDigit).Sum(c => (int)char.(c));
//Console.WriteLine($"Sum of all digits in the string: {sum}");

// Find Occurence of each character in a string
//string input = "programming";
//var characterCounts = input.GroupBy(c=> c).ToDictionary(g => g.Key, g => g.Count());
//var charCountSelect = input.GroupBy(c => c).Select(g => new { Character = g.Key, Count = g.Count() });
//Dictionary<char, int> charCount = [];
//foreach ( char c in int)
//{
//    if(!charCount.ContainsKey(c)) 
//    {
//        charCount.Add(c, 1);
//    }
//    else
//    {
//        charCount[c]++;
//    }
//}
//foreach (var kvp in charCount)
//{
//    Console.WriteLine($"Character: {kvp.Key}, Count: {kvp.Value}");
//}
//foreach (var kvp in characterCounts)
//{
//    Console.WriteLine($"Character: {kvp.Key}, Count: {kvp.Value}");
//}

// Check Balanced Parantheses

//string input = "{[()]}";
//Stack<char> stack = [];
//Dictionary<char, char> paranthesisPairs =  new Dictionary<char, char>()
//{
//    { '}', '{' },
//    { ')', '(' },
//    { ']', '[' }
//};
//bool isBalanced = true;
//foreach(char c in input)
//{
//    if(paranthesisPairs.Values.Contains(c))
//    {
//        stack.Push(c);
//    }
//    else if (stack.Count == 0 || stack.Pop() != paranthesisPairs[c])
//    {
//        isBalanced = false;
//        break;
//    }    
//}
//if(stack.Count ==0  && isBalanced)
//{
//    Console.WriteLine("Balanced");
//}
//else
//{
//    Console.WriteLine("Not Balanced");
//}

// Find Missing Number in an array
//List<int> input = [1, 2, 3, 5, 6];
//int n = input.Count + 1; // Since one number is missing
//int expectedSum = n * (n + 1) / 2;
//int actualSum = input.Sum();
//int missingnumber = expectedSum - actualSum;
//Console.WriteLine($"Missing Number is: {missingnumber}");

// Find Pairs in array that sum to target (Target Sum)
//int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
//int targetSum = 10;
//HashSet<int> complements = [];
//List<(int, int)> result = [];
//foreach (int n in numbers)
//{
//    int complement = targetSum - n;
//    if (complements.Contains(complement))
//    {
//        result.Add((n, complement));
//    }
//    complements.Add(n);
//}

//foreach (var pair in result)
//{
//    Console.WriteLine($"Pair: ({pair.Item1}, {pair.Item2})");
//}

// Rotate array by k positions
// Merge two sorted arrays - Two Pointer approach
// Remove Duplicates from sorted array - Two-pointer logic
// Reverse Array in Place - Swap Logic
// Find all substrings of string - Nested Loops
// Longest common prefix - String Reversal
// Longest substring without repeating chars - Sliding window
// Longest Palindromic substring - Two pointer expansion
// Find repeated words in paragraphs
// Count occurences of each word
//string paragraph = @"This is a test. This test is only a test. 
//                             In case of an actual event, this message would be repeated.";
//var words = Regex.Matches(paragraph.ToLower(), @"\b[a-z]+\b")
//    .Cast<Match>()
//    .Select(m => m.Value);

//var orderedEnumerable = words.GroupBy(w => w).Select(g => new { Word = g.Key, Count = g.Count() })
//    .OrderByDescending(x => x.Count);


//foreach(var item in orderedEnumerable)
//{
//    Console.WriteLine($"Word: {item.Word}, Count: {item.Count}");
//}

//Factory Pattern
//var smsNotification = NotificationFactory.CreateNotifcation("SMS");
//var emailNotification = NotificationFactory.CreateNotifcation("Email");
//smsNotification.Notify("Message sent");
//emailNotification.Notify("MessageSent");

// Builder Pattern
//var builderObj = new ReportBuilder()
//    .setName("Asset Report")
//    .setTitle("Dindigul")
//    .setDescription("Asset Details in Dindigul")
//    .Build();

//builderObj.printReport();

// Decorator
//ICoffee coffee = new SimpleCoffee();
//coffee = new MilkDecorator(coffee);
//coffee = new SugarDecorator(coffee);

//Console.WriteLine($"{coffee.getDescription} costs {coffee.getCoffeeCost}");

// Facade Pattern
//StartComputer sc = new();
//sc.startComputer();

// Proxy Pattern
//IServer admin = new ProxyServer("Admin");
//admin.Access();
//IServer user = new ProxyServer("User");
//user.Access();

// Adapter Pattern

//IPaymentGateway paymentBhimGW = new BhimAdapter();
//paymentBhimGW.pay();
//IPaymentGateway paymentPaytmGW = new PaytmAdapter();
//paymentPaytmGW.pay();

// Observer Pattern
//var publisher = new Publisher();

//var subsBalaji = new Subscriber("Balaji");
//var subsMahin = new Subscriber("Mahin");

//publisher.AttachSubscriber(subsBalaji);
//publisher.AttachSubscriber(subsMahin);

//publisher.PublishNews("New .NET 9 Preview Released!");
//publisher.PublishNews("Microsoft introduces new AI tools.");

//publisher.DetachObserver(subsBalaji);

//publisher.PublishNews("C# 13 to introduce pattern matching improvements!");


//Console.WriteLine(System.Threading.Thread.CurrentThread.ManagedThreadId);
//await GetString();
//Console.WriteLine("Waiting for the program to complete");
//Console.WriteLine(System.Threading.Thread.CurrentThread.ManagedThreadId);

//async Task GetString()
//{
//    await Task.Delay(1000);
//    Console.WriteLine(System.Threading.Thread.CurrentThread.ManagedThreadId);
//}










