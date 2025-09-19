namespace boolean_mathclass
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1
            Console.Write("Enter score in exam 1: ");
            int exscore1 = Convert.ToInt32(Console.ReadLine());
           


            Console.Write("Enter score in exam 2: ");
            int exscore2 = Convert.ToInt32(Console.ReadLine());
            


            // boolean
            string ques1 = ("Does the student passed?");

            bool cond = exscore1 >= 50 && exscore2 >= 50 || ((exscore1 + exscore2)/ 2.0 >= 60);

            Console.WriteLine(ques1 + cond);


            Console.WriteLine(); // for space only haha

            //2 

           

            Console.Write($"Enter radius: ");  
            double rds = Convert.ToDouble(Console.ReadLine());

            double pi = 3.14159;
            double area = pi * rds * rds;
            double circum = 2 * pi * rds;
            double diam = 2 * rds;

            Console.WriteLine($"Area of a circle: {area:F2}");
            Console.WriteLine($"Circumference of a circle: {circum:F2}");
            Console.WriteLine($"Diameter of a circle: {diam:F2}");



        }
    }
}
   