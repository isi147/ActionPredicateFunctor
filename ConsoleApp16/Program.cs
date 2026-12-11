//Delegate - funksiyalarin referensini saxliya bilen eyni anda 1 den cox funksiyaya cagirmga serait yradan ve run time vaxti her hansi bir funksiyanin cagrilib cagrilmayacgini teyin eden eyni zaman funksiyanin basqa bir funksiyaya parametr kimi oturulmesini temin eden elementdir
//Delegate yeriden -anonim funksiya yazila biler cunki anonim funsyada delagate vasitesi ile yradilir
//Lambda expression - lambda expressionlar yerinde funksiyalari qisa ve sade sekilde yazmaq ucun istifade olunur. Lambda expressionlar delegate ve anonim funksiyalardan daha qisa ve oxunaqli olur. Lambda expressionlar yerinde "=>" operatoru istifade olunur. Lambda expressionlar yerinde parametrlere gore funksiyanin icini yazmaq olar.


//class Program
//{
//    delegate void MyDelegate(string message);
//    static void PrintMessage(string message)
//    {
//        Console.WriteLine(message);
//    }
//    static void Main(string[] args)
//    {
//        // Delegate instance
//        MyDelegate del = new MyDelegate(PrintMessage);
//        //del = PrintMessage; yuxaridaki setirle eyni isleyir
//        del("Hello from delegate!");
//        //del.Invoke("Hello from delegate using Invoke!"); yuxaridaki setirle eyni isleyir
//        // Anonymous function
//        MyDelegate anonDel = delegate (string message)
//        {
//            Console.WriteLine("Anonymous function says: " + message);
//        };
//        anonDel += PrintMessage;
//        anonDel("Hello from anonymous function!");
//        // Lambda expression
//        MyDelegate lambdaDel = (message) => Console.WriteLine("Lambda expression says: " + message);
//        lambdaDel("Hello from lambda expression!");
//    }

//}


//Hazir delegateler
//Action - geri deyer dondurmeyen ve parametr qebul eden funksiyalari saxlayir
//Predicate - geri deyer donduren(dondurelen deyer bool tipindedir) ve parametr qebul eden funksiyalari saxlayir
//Func - geri deyer donduren ve parametr qebul eden funksiyalari saxlayir



//class Program
//{
//    public class Test
//    {
//        public int a { get; set; }
//        public int b { get; set; }

//        public override string ToString()
//        {
//            return $"{a},{b}";
//        }
//    }
//    //static void PrintMessage(string text)
//    //{
//    //    Console.WriteLine(text);
//    //}

//    static void PrintTest(Test test)
//    {
//        Console.WriteLine(test);
//    }
//    static void PrintNumber(int number)
//    {
//        Console.WriteLine(number);
//    }
//    static void PrintNumber2(int number)
//    {
//        Console.WriteLine($"number:{number}");
//    }
//    //static void PrintNumber2(int number)
//    //{
//    //    Console.WriteLine(number+2);
//    //}
//    //static void PrintText()
//    //{
//    //    Console.WriteLine("Text");
//    //}

//    static bool IsEven(int number)
//    {
//        return number % 2 == 0;
//    }
//    static bool IsOdd(int number)
//    {
//        return number % 2 != 0;
//    }


//    static void Main(string[] args)
//    {
//        //Action<string> action1 = PrintMessage;
//        Action<int> action2 = PrintNumber;
//        ////Action<int> action2 = delegate (int number) { Console.WriteLine(number); };//anonim funksiya
//        Action<Test> action3 = PrintTest;

//        //Action action3 = PrintText;

//        //List<int> ints = new List<int> { 1, 2, 3, 4, 5 };

//        //ints.ForEach(action2);
//        ////action2 += PrintNumber2;
//        //action2 = PrintNumber2;
//        //Console.WriteLine();
//        //ints.ForEach(action2);
//        //ints.ForEach(delegate (int number) { Console.WriteLine(number); });//anonim funksiya
//        //ints.ForEach((number) => Console.WriteLine(number));//lambda expression



//        //Predicate<int> predicate = IsEven;

//        ////Console.WriteLine(predicate(2));

//        //List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

//        //list.Where((n) => predicate(n)).ToList().ForEach(action2);
//        //predicate = IsOdd;
//        //list.Where((n) => predicate(n)).ToList().ForEach(action2);


//        //list.Where((n)=>n%2==0).ToList().ForEach((n)=> Console.WriteLine(n));

//        //action2 = PrintNumber2;
//        //list.Where((n) => n % 2 == 0).ToList().ForEach(action2);



//    }


//}



//class Student
//{
//    public string Name { get; set; }
//    public int Score { get; set; }

//    public override string ToString()
//    {
//        return $"Name:{Name},Score:{Score}";
//    }
//}

//class Program
//{

//    //static List<Student> GetAllByScore(List<Student> students)
//    //{
//    //    List<Student> students2 = new List<Student>();
//    //    foreach (var student in students)
//    //    {
//    //        if (student.Score > 20)
//    //        {
//    //            students2.Add(student);
//    //        }
//    //    }
//    //    return students2;
//    //}
//    //static List<Student> GetAllByName(List<Student> students)
//    //{
//    //    List<Student> students2 = new List<Student>();
//    //    foreach (var student in students)
//    //    {
//    //        if (student.Name.StartsWith("A"))
//    //        {
//    //            students2.Add(student);
//    //        }
//    //    }
//    //    return students2;
//    //}


//    static List<Student> Filtr(List<Student> students, Predicate<Student> predicate)
//    {
//        List<Student> result = new List<Student>();
//        foreach (Student student in students)
//        {
//            if (predicate(student))
//            {
//                result.Add(student);
//            }
//        }
//        return result;
//    }



//    static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>()
//        {
//        new Student() { Name = "Əli" ,Score = 40},
//        new Student() { Name = "Vəli" ,Score = 45},
//        new Student() { Name = "Aysel" ,Score = 18},
//        new Student() { Name = "Nigar" ,Score = 55},
//        new Student() { Name = "Murad",Score = 60 },
//        new Student() { Name = "Orxan",Score = 5 },
//        new Student() { Name = "Leyla" ,Score = 100},
//        new Student() { Name = "Tural" ,Score = 96},
//        new Student() { Name = "Günel" ,Score = 12},
//        new Student() { Name = "Elvin",Score = 78  }

//        };


//        //var list = Filtr(students, GetByScore);
//        //var list = Filtr(students, GetByNameStartA);
//        //foreach (var item in list)
//        //{
//        //    Console.WriteLine(item);
//        //}


//        var list = Filtr(students, (n) => n.Score == 100);
//        foreach (var student in list) Console.WriteLine(student);
//    }
//    static bool GetByScore(Student student) => student.Score > 40;
//    static bool GetByNameStartA(Student student)=> student.Name.StartsWith("A");



//}


//class Program
//{

//    //static double Sum()
//    //{
//    //    return 9;
//    //}

//    //static double Sum(float num1,float num2)
//    //{
//    //    return num1 + num2;
//    //}

//    static double Sum(int num1,float num2)
//    {
//        return num1 + num2;
//    }
//    static void Main(string[] args)
//    {
//        //Func<double> foo = Sum;

//        //Func<float, float, double> foo = Sum;

//        Func<int, float, double> foo = Sum;


//        Console.WriteLine(foo(5,4));
//    }




//}



class Program
{
    class Student
    {
        public string Name { get; set; }
        public int Score { get; set; }

        public override string ToString()
        {
            return $"Name:{Name},Score:{Score}";
        }
    }

    static List<Student> Filtr(List<Student> students, int limit, Func<Student, int, bool> func)
    {
        var list = new List<Student>();
        foreach (var student in students)
        {
            if (func(student, limit))
            {
                list.Add(student);
            }
        }
        return list;
    }

    static void Main(string[] args)
    {
        List<Student> students = new List<Student>()
        {
                new Student() { Name = "Əli" ,Score = 40},
                new Student() { Name = "Vəli" ,Score = 45},
                new Student() { Name = "Aysel" ,Score = 18},
                new Student() { Name = "Nigar" ,Score = 55},
                new Student() { Name = "Murad",Score = 60 },
                new Student() { Name = "Orxan",Score = 5 },
                new Student() { Name = "Leyla" ,Score = 100},
                new Student() { Name = "Tural" ,Score = 96},
                new Student() { Name = "Günel" ,Score = 12},
                new Student() { Name = "Elvin",Score = 78  }

        };


        var list = Filtr(students, 50, IsOverLimit);
        foreach (var student in list)
        {
            Console.WriteLine(student);
        }
    }

    static bool IsOverLimit(Student student, int limit) => student.Score > limit;

    //Functor yazasiz - cagrildiqda hem sinifin ortalmasinin qaytarsin,hem de ortalamasi en yuxari olan hemde ortalasmsi en asagi olani
}