// Task 1
// Person person = new Person();

// person.FirstName = "Shahrom";
// person.LastName = "Sharipov";
// person.Age = 26;
// person.Address = "Dushanbe";

// Console.WriteLine("My name is " + person.GetFullName());
// Console.WriteLine("My birth year is " + person.GetBirthYear());

// class Person
// {
//     public string FirstName;
//     public string LastName;
//     public int Age;
//     public string Address;

//     public string GetFullName()
//     {
//         return FirstName + " " + LastName;
//     }

//     public int GetBirthYear()
//     {
//         return DateTime.Now.Year - Age;
//     }
// }




// Task 2
// Rectangle rectangle = new Rectangle();

// rectangle.Width = 7;
// rectangle.Height = 5;

// Console.WriteLine("Area = " + rectangle.GetArea());

// rectangle.Width = 10;
// rectangle.Height = 8;

// Console.WriteLine("Area = " + rectangle.GetArea());

// class Rectangle
// {
//     public double Width;
//     public double Height;

//     public double GetArea()
//     {
//         return Width * Height;
//     }
// }




// // task 3
// Student[] students =
// {
//     new Student
//     {
//         Name = "Shahrom Sharipov",
//         GradeLevel = 9,
//         Scores = new int[] { 80, 85, 75 }
//     },

//     new Student
//     {
//         Name = "Abdulloh Abdulloev",
//         GradeLevel = 10,
//         Scores = new int[] { 70, 75, 80 }
//     },

//     new Student
//     {
//         Name = "Nurullo Sulaymonov",
//         GradeLevel = 11,
//         Scores = new int[] { 95, 95, 95 }
//     },

//     new Student
//     {
//         Name = "Alijoni Zabiri",
//         GradeLevel = 12,
//         Scores = new int[] { 90, 90, 90 }
//     },

//     new Student
//     {
//         Name = "Olimjon Tojiev",
//         GradeLevel = 9,
//         Scores = new int[] { 85, 85, 85 }
//     }
// };

// for (int i = 0; i < students.Length; i++)
// {
//     double average = students[i].GetAverage();

//     if (average > 85)
//     {
//         Console.WriteLine($"Congratulations {students[i].Name} on achieving above average scores ({average:F1}) in grade {students[i].GradeLevel}!");
//         Console.WriteLine("Keep up the good work!");
//     }
//     else if (average < 70)
//     {
//         Console.WriteLine($"{students[i].Name}, if you're having difficulties with your studies, don't hesitate to seek help. Your current average score is {average:F1} in grade {students[i].GradeLevel}.");
//     }
//     else
//     {
//         Console.WriteLine($"Congratulations {students[i].Name} on achieving an average score of {average:F1} in grade {students[i].GradeLevel}!");
//         Console.WriteLine("Keep working hard for even better results!");
//     }

//     Console.WriteLine("--------------------------------------------");
// }

// class Student
// {
//     public string Name;
//     public int GradeLevel;
//     public int[] Scores;

//     public double GetAverage()
//     {
//         int sum = 0;

//         for (int i = 0; i < Scores.Length; i++)
//         {
//             sum += Scores[i];
//         }

//         return (double)sum / Scores.Length;
//     }
// }



// Task 4
// Car myCar = new Car("Toyota", "Camry", 2022);

// Console.WriteLine($"Make: {myCar.Make}");
// Console.WriteLine($"Model: {myCar.Model}");
// Console.WriteLine($"Year: {myCar.Year}");
// Console.WriteLine($"Mileage: {myCar.Mileage} miles");
// Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");

// myCar.Drive(100);
// myCar.AddFuel(10);

// Console.WriteLine("\nAfter the trip and refueling:");
// Console.WriteLine($"Mileage: {myCar.Mileage} miles");
// Console.WriteLine($"Fuel level: {myCar.Fuel} gallons");

// class Car
// {
//     public string Make;
//     public string Model;
//     public int Year;
//     public double Mileage;
//     public double Fuel;

//     public Car(string make, string model, int year)
//     {
//         Make = make;
//         Model = model;
//         Year = year;
//         Mileage = 0;
//         Fuel = 0;
//     }

//     public void Drive(double miles)
//     {
//         if (Fuel < miles / 10)
//         {
//             Console.WriteLine("Not enough fuel. Please refuel.");
//         }
//         else
//         {
//             Mileage += miles;
//             Fuel -= miles / 10;
//             Console.WriteLine($"You drove {miles} miles.");
//         }
//     }

//     public void AddFuel(double gallons)
//     {
//         Fuel += gallons;
//         Console.WriteLine($"Added {gallons} gallons of fuel.");
//     }
// }