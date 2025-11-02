namespace Struct__Indexer__Enum;

class Program
{
    static void Main(string[] args)
    {
        #region Struct Examples
        // Shape shape = new Shape("10", "20");
        // Shape shape1 = new Shape("30", "40");
        // shape = shape1;

        // Shape shape2 = new Shape();
        // System.Console.WriteLine(shape2.X);


        // Shape rectangle = new Shape(10.5, 20.5);

        // rectangle.GetArea();

        // if (shape.Equals(shape1))
        // {
        //     System.Console.WriteLine("Equal");
        // }
        // else
        // {
        //     System.Console.WriteLine("Not Equal");
        // }
        // shape.ShowInfo();
        // shape1.ShowInfo();

        // Circle circle = new Circle(5.5);
        // circle.GetArea();
        #endregion

        #region Indexer Examples
        // StudentGroup studentGroup = new StudentGroup();
        // studentGroup.Name = "Group A";
        // studentGroup.Surname = "Students";

        // StudentGroup student = new StudentGroup();
        // student[0] = "Rashad";
        // student[1] = "Aysel";
        // student[2] = "Kamran";
        // student[3] = "Leyla";
        // student[40] = "Nicat";
        // System.Console.WriteLine(student[0]);
        // System.Console.WriteLine(student[1]);
        // System.Console.WriteLine(student[2]);
        // System.Console.WriteLine(student[3]);
        // System.Console.WriteLine(student[4]);
        #endregion

        #region Enum Examples
        // WeekDays today = WeekDays.Sunday;
        // System.Console.WriteLine(today);
        // System.Console.WriteLine((int)today);

        // StatusCode status = StatusCode.ServerError;
        // System.Console.WriteLine(status);
        // System.Console.WriteLine((int)status);

        // System.Console.WriteLine(StatusCode.NotFound == StatusCode.NoneFound);

        // WeekDays day = WeekDays.Wednesday;
        // System.Console.WriteLine(day.ToString().Length);
        // System.Console.WriteLine();
        // WeekDays.Friday.ToString();
        // System.Console.WriteLine(WeekDays.Friday);

        // Weather weather = Weather.Sunny;

        // switch (weather)
        // {
        //     case Weather.Rainy:
        //         System.Console.WriteLine("It's a rainy day!");
        //         break;
        //     case Weather.Sunny:
        //         System.Console.WriteLine("It's a sunny day!");
        //         break;
        //     default:
        //         System.Console.WriteLine("Unknown weather");
        //         break;
        // }
        // System.Console.WriteLine((int)weather);
        // if (weather == Weather.Rainy)
        // {
        //     System.Console.WriteLine("It's a rainy day!");
        // }
        // else
        // {
        //     System.Console.WriteLine("It's not a rainy day!");
        // }
        #endregion
    }

    // enum Weather : byte
    // {
    //     Sunny = 1,
    //     Rainy,
    //     Cloudy,
    //     Windy,
    //     Snowy
    // }
}