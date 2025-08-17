using System;

namespace CSLP
{
    internal class Exercise
    {
        static void Main(string[] args)
        {
            Ex01();
            Ex02();
            Ex03();
            Ex04();
            Ex05();
            Ex06();
            Ex07();
            Ex08();
            Ex09();
            Ex10();
        }
        // 1. To Add / Sum Two Numbers
        static void Ex01()
        {
            int So_dau_tien = 4;
            int So_thu_hai = 8;
            int Ket_qua = So_dau_tien + So_thu_hai;
            Console.WriteLine($"{So_dau_tien} + {So_thu_hai} = {Ket_qua}");
        }
        // 2. To Swap Values of Two Variables
        static void Ex02()
        {
            int a = 4;
            int b = 8;
            Console.WriteLine($"Truoc_khi_doi: a = {a}, b = {b}");
            int c = a;
            a = b;
            Console.WriteLine($"Sau_khi_doi: a = {b}, b = {c}");
        }
        // 3. To Multiply two Floating Point Numbers
        static void Ex03()
        {
            float a = 3.6f;
            float b = 2.8f;
            float c = a * b;
            Console.WriteLine($"{a} * {b}]] = {c}");
        }
        // 4. To convert feet to meter
        static void Ex04()
        {
            double a = 5.6;
            Console.WriteLine("$ Truoc_khi_doi: {a}" + "feet");
            double b = a * 0.3048;
            Console.WriteLine("$ Sau_khi_doi: {b}" + "meter");
        }
        // 5. To convert Celsius to Fahrenheit and vice versa
        static void Ex05()
        {
            double a = 20;
            double b = a * 33.8;
            Console.WriteLine("$ {a} do C bang {b} do F");
        }
        // 6. To find the Size of data types
        static void Ex06()
        {
            Console.WriteLine("Size of byte: " + sizeof(byte) + "byte");
            Console.WriteLine("Size of sbyte: " + sizeof(sbyte) + "byte");
            Console.WriteLine("Size of ushort: " + sizeof(ushort) + "byte");
            Console.WriteLine("Size of short: " + sizeof(short) + "byte");
            Console.WriteLine("Size of uint: " + sizeof(uint) + "byte");
            Console.WriteLine("Size of int: " + sizeof(int) + "byte");
            Console.WriteLine("Size of ulong: " + sizeof(ulong) + "byte");
            Console.WriteLine("Size of long: " + sizeof(long) + "byte");
            Console.WriteLine("Size of float: " + sizeof(float) + "byte");
            Console.WriteLine("Size of double: " + sizeof(double) + "byte");
            Console.WriteLine("Size of decimal: " + sizeof(decimal) + "byte");
            Console.WriteLine("Size of char: " + sizeof(char) + "byte");
            Console.WriteLine("Size of bool: " + sizeof(bool) + "byte");
        }
        // 7. To Print ASCII Value 
        static void Ex07()
        {
            Console.WriteLine("Nhap:");
            char input = Console.ReadKey().KeyChar;
            Console.WriteLine();
            int asciivalue = (int)input;
            Console.WriteLine("The ASCII value of '{0}' is: {1}", input, asciivalue);
            Console.ReadKey();
        }
        // 8. To Calculate Area of Circle
        static void Ex08()
        {
            Console.WriteLine("Area of Circle:");
            Console.Write("Enter radius(r):");
            double radius = Convert.ToDouble(Console.ReadLine());
            double A = radius * radius * 3.14;
            Console.WriteLine($"Area of Circle = {A}");
        }
        // 9.  To Calculate Area of Square
        static void Ex09()
        {
            Console.WriteLine("Area of Square:");
            Console.Write("Enter side(a):");
            double side = Convert.ToDouble(Console.ReadLine());
            double A = side * side;
            Console.WriteLine($"Area of Square = {A}");
        }
        // 10. To convert days to years, weeks and days
        static void Ex10()
        {
            Console.WriteLine("Enter number of days:");
            int totaldays = Convert.ToInt32(Console.ReadLine());
            int year = totaldays / 365;
            int week = (totaldays - 365 * year) / 7;
            int day = totaldays - 365 * year - 7 * week;
            Console.WriteLine($"Convert into {year} year(s), {week} week(s), {day} day(s)");
            Console.ReadKey();
        }
    }
}