using System;

class Example
{
    static void Main(string[] args)
    {
        Console.WriteLine("-----------------------------------------------------------------------");
        Console.WriteLine("|                      SALARY INFORMATION SYSTEM                      |");
        Console.WriteLine("-----------------------------------------------------------------------");
        Console.WriteLine();
        Console.WriteLine("\t[1] Calculate Income Tax");
        Console.WriteLine("\t[2] Calculate Annual Bonus");
        Console.WriteLine("\t[3] Calculate Loan Amount");
        Console.WriteLine();

        Console.Write("Enter an option to continue > ");
        int salInfOption = Convert.ToInt32(Console.ReadLine());

        if (salInfOption == 1)
        {
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine("|                         CALCULATE INCOME TAX                        |");
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine();

            Console.Write("Input Employee name - ");
            string name = Console.ReadLine();

            Console.Write("Input Employee salary - ");
            double salary = Convert.ToDouble(Console.ReadLine());

            double tax = 0;

            if (salary > 308333)
            {
                tax += (salary - 308333) * 0.36;
                salary = 308333;
            }

            if (salary > 266667)
            {
                tax += (salary - 266667) * 0.30;
                salary = 266667;
            }

            if (salary > 225000)
            {
                tax += (salary - 225000) * 0.24;
                salary = 225000;
            }

            if (salary > 183333)
            {
                tax += (salary - 183333) * 0.18;
                salary = 183333;
            }

            if (salary > 141667)
            {
                tax += (salary - 141667) * 0.12;
                salary = 141667;
            }

            if (salary > 100000)
            {
                tax += (salary - 100000) * 0.06;
            }
            else
            {
                tax = 0;
            }

            Console.WriteLine("You have to pay Income Tax per month: " + tax);
        }

        if (salInfOption == 2)
        {
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine("|                       CALCULATE ANNUAL BONUS                        |");
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine();

            Console.Write("Input Employee name - ");
            string name = Console.ReadLine();

            Console.Write("Input Employee salary - ");
            double salary = Convert.ToDouble(Console.ReadLine());

            double bonus;
            if (salary > 400000)
            {
                bonus = salary * 0.35;
            }
            else if (salary >= 300000)
            {
                bonus = salary * 0.20;
            }
            else if (salary >= 200000)
            {
                bonus = salary * 0.15;
            }
            else if (salary >= 100000)
            {
                bonus = salary * 0.10;
            }
            else
            {
                bonus = salary + 5000;
            }

            Console.WriteLine("Annual bonus: " + bonus);
        }

        if (salInfOption == 3)
        {
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine("|                      CALCULATE LOAN AMOUNT                          |");
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine();

            Console.Write("Input Employee name - ");
            string name = Console.ReadLine();

            Console.Write("Input Employee salary - ");
            double salary = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter number of years : ");
            int years = Convert.ToInt32(Console.ReadLine());

            if (!(years <= 5))
            {
                Console.WriteLine("\tThe maximum number of the year is 5");
            }
            else if (salary < 50000)
            {
                Console.WriteLine("\tYou can not get a loan because your salary less than Rs.50 000...");
            }
            else
            {
                int months = years * 12;
                double r = 0.15 / 12; // annual interest rate / 12 months

                double loanAmount = (salary * 0.60) * (1 - (1 / Math.Pow(1 + r, months))) / r;

                loanAmount = Math.Round(loanAmount / 1000) * 1000;
                Console.WriteLine("Loan Amount: " + loanAmount);
            }
        }
    }
}
