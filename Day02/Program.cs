using System.Diagnostics.Metrics;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /////////////////////////1
            //int number;
            //bool x;
            //do
            //{
            //    Console.WriteLine("Enter the  number");
            //    x = int.TryParse(Console.ReadLine(), out number);
            //}
            //while (!x);
            //if(number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("yes");
            //}
            //else
            //{
            //    Console.WriteLine("no");
            //}



            ///////////////////////2
            //Console.WriteLine(" please enter integer");
            //int.TryParse(Console.ReadLine(), out int number);
            //if(number >0)
            //{
            //    Console.WriteLine("postivie");
            //}
            //else if (number==0)
            //{
            //    Console.WriteLine("the number is 0");
            //}
            //else
            //{
            //    Console.WriteLine("negaitve");
            //}



            ///////////////////////3
            //int num1, num2, num3;
            //Console.WriteLine("please enter three numbers ");
            //num1=int.Parse(Console.ReadLine());
            //num2 = int.Parse(Console.ReadLine());
            //num3 = int.Parse(Console.ReadLine());
            //if(num1 >num2 &&  num1> num3)   
            //{
            //    if(num2 > num3 )     
            //    {
            //        Console.WriteLine($"the max is {num1},  the min is {num3}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"the max is {num1},  the min is {num2}");
            //    }
            //}
            //else if(num2 >num1 && num2 > num3)
            //{
            //    if(num1 > num3)
            //    {
            //        Console.WriteLine($"the max is {num2}, the min is {num3}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"the max is {num2}, the min is {num1}");
            //    }
            //}
            //else if (num3 > num1 && num3 > num2)
            //{
            //    if (num1 > num2)
            //    {
            //        Console.WriteLine($"the max is {num3}, the min is {num2}");
            //    }
            //}

            ////////////////////////4

            //Console.WriteLine("please enter a number");
            //int.TryParse(Console.ReadLine(), out int number);
            //if(number % 2 == 0)
            //{
            //    Console.WriteLine("the number is even");
            //}
            //else
            //{
            //    Console.WriteLine(" the number is Odd");
            //}


            ////////////////////////5
            //Console.WriteLine("enter the character");
            //if(char.TryParse(Console.ReadLine(),out char word))
            //{
            //    word = char.ToLower(word);
            //    if(word=='a' || word == 'e' || word == 'i' || word == 'o' || word == 'u')          
            //    {
            //        Console.WriteLine("vowel");
            //    }
            //    else
            //    {
            //        Console.WriteLine("consonant");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine(" enter a single character");
            //}


            ////////////////////6
            //Console.WriteLine("please enter Start intger");
            //int Startnumber=int.Parse(Console.ReadLine());
            //Console.WriteLine("please enter end intger");
            //int endnumber = int.Parse(Console.ReadLine());
            //for (int i=Startnumber;i<=endnumber; i++)
            //{
            //    Console.WriteLine(i);
            //}



            ////////////////////7
            // Console.WriteLine("enter the number");
            //int.TryParse(Console.ReadLine(), out int number);
            //for(int i=1;i<=12; i++)
            //{
            //    Console.WriteLine($"{number} * {i} = {number * i}");
            //}



            ////////////////////8
            //bool x; 
            //int number;
            //    Console.WriteLine("enter number");
            //x=int.TryParse(Console.ReadLine(), out number);
            //if(x)
            //{
            //    for(int i=1;i<number; i++)
            //    {
            //        if(i % 2 == 0)
            //        {
            //            Console.WriteLine(i);
            //        }
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("error");
            //}

            ////////////////////////////////////////9

            //Console.WriteLine("enter the  number");
            //int number = int.Parse(Console.ReadLine());
            //Console.WriteLine("enter the power ");
            //int power = int.Parse(Console.ReadLine());
            //int result = number;
            //for(int i=1;i<power;i++)
            //{
            //result= result * number;
            //}
            //Console.WriteLine($"The result is {result}");



            //////////////////////////10
            //int number = 0;
            //int counter = 0; 
            //Console.WriteLine("enter  marks ");
            //for(int i=1;i<=5;i++)
            //{
            //    number=int.Parse(Console.ReadLine());
            //    counter++;
            //}
            //int sum = 0;
            //for(int i=1;i<=5;i++)
            //{
            //    sum += number;
            //}
            //int total = 0;
            //double avg = 0;
            //double percentage = 0;
            //total = sum;
            //avg = total / counter;
            //percentage = total * 100 / 500;
            //Console.WriteLine($"total marks ={total}");
            //Console.WriteLine($"Average marks ={avg}");
            //Console.WriteLine($"Percentage marks ={percentage}");


            ////////////////////////////////////////////11

            // Console.WriteLine("please enter the monthe number");
            //int monthNumber = int.Parse(Console.ReadLine());
            //int days=DateTime.DaysInMonth(DateTime.Now.Year, monthNumber);
            //Console.WriteLine($"days in this month : {days}");


            ////////////////////12
            //Console.WriteLine("please enter first number");
            //int num1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("please enter the socand number ");
            //int num2 = int.Parse(Console.ReadLine());
            //Console.WriteLine("Enter Operator (+, -, *, /)");
            //char op = char.Parse(Console.ReadLine());
            //switch(op)
            //{
            //    case '+':
            //        Console.WriteLine($"Result: {num1 + num2}");
            //        break;
            //    case '-':
            //        Console.WriteLine($"Result: {num1 - num2}");
            //        break;
            //    case '*':
            //        Console.WriteLine($"Result: {num1 * num2}");
            //        break;
            //    case '/':
            //        Console.WriteLine($"Result: {num1 / num2}");
            //        break;
            //    default:
            //        Console.WriteLine("erroe Please use +, -, *, or /.");
            //        break;
            //}


            //////////////////////13
            //Console.WriteLine("enter string"); 
            //string input = Console.ReadLine();
            //for(int i=input.Length-1;i>=0;i--)
            //{
            //    Console.Write(input[i]);
            //}





            ///////////////////////14
            //Console.WriteLine("Enter integer number");
            //int number=int.Parse(Console.ReadLine()); 
            //int reversedNumber = 0; 
            //int result = 0;
            //while (number>0)
            //{
            //    int digit = number % 10;                 
            //    result=(result*10)+digit;
            //   number /= 10;
            //}
            //Console.WriteLine(result);


            //////////////////////////////////15

            //bool x, y, z = true;
            //int StartNumber;
            //int EndNumber;
            //do
            //{
            //    Console.WriteLine("enter start number");
            //    x = int.TryParse(Console.ReadLine(), out StartNumber);
            //    Console.WriteLine("enter the end number");
            //    y = int.TryParse(Console.ReadLine(), out EndNumber);
            //}
            //while (!(x && y && StartNumber > 1));
            //for(int i=StartNumber;i<=EndNumber; i++)
            //{
            //    for(int j=2;j<i;j++) 
            //    {
            //        if(i % j == 0) 
            //        {
            //            z = false; 
            //            break;
            //        }
            //    }
            //    if(z==true)
            //    {
            //        Console.WriteLine(i);
            //    }
            //    z = true;
            //}

            ///////////////////////16
            //bool x;
            //int number;
            //do
            //{
            //    Console.WriteLine("enter the number");
            //    x= int.TryParse(Console.ReadLine(), out number);
            //} while (!x);
            //string result = "";
            //for (int i = 0; number > 0; i++)
            //{
            //    result += number % 2;   
            //    number /= 2;
            //}
            //Console.WriteLine(result);


            ///////////////////////17
            ///




            /////////////////////////////18
            //Console.WriteLine("enter number");
            //double number=double.Parse(Console.ReadLine());
            //if (number >= 2 && number <= 3)
            //{
            //    Console.WriteLine("highly efficient");
            //}
            //else if (number>=3 && number<=4)
            //{
            //    Console.WriteLine("increase their speed");
            //}
            //else if (number >= 4 && number <= 5)
            //{
            //    Console.WriteLine("provided with training to enhance their speed");
            //}
            //else if (number>5)
            //{
            //    Console.WriteLine("required to leave the company");
            //}


            /////////////////////////////////////////////////20
            //bool x;
            //Console.WriteLine("please enter the size of  array");
            //int size=int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //int sum = 0;
            //for(int i=0;i<size; i++)
            //{
            //    Console.WriteLine($"enter the element of array{i+1}");
            //    x=int.TryParse(Console.ReadLine(), out arr[i]);
            //    sum += arr[i];
            //}
            //Console.WriteLine($"sum = {sum}");


            ///////////////////////////////////////////////22
            //int[] numbers = { 1, 3, 5, 7, 1, 3, 5, 1, 4, 8, 9, 10};

            //Dictionary<int, int> frequency = new Dictionary<int, int>();
            //foreach(var num in numbers)
            //{
            //    if(frequency.ContainsKey(num))
            //    {
            //        frequency[num]++;
            //    }
            //    else
            //    {
            //        frequency[num] = 1;
            //    }

            //    Console.WriteLine("elements\tfrequency");
            //    foreach(var item in frequency)
            //    {
            //        Console.WriteLine($"{item.Key}\t\t{item.Value}");
            //    }
            //}

            ///////////////////////////////////////////////23
            //bool x;
            //Console.WriteLine("enter the size of array");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //for (int i = 0; i < size; i++)
            //{
            //    Console.WriteLine($"enter the element of {i + 1}");
            //    x = int.TryParse(Console.ReadLine(), out arr[i]);

            //}
            //int max = arr[0], min = arr[0];   
            //for (int i = 0; i < size; i++)
            //{
            //    if (arr[i] > max)
            //    {
            //        max = arr[i];
            //    }
            //    if (arr[i] < min)
            //    {
            //        min = arr[i];
            //    }
            //}
            //Console.WriteLine($"max = {max}");
            //Console.WriteLine($"Min = {min}");

            /////////////////////////////////////////////24
            //bool x;
            //Console.WriteLine("enter the size of the array");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //for(int i=0;i<size;i++)
            //{
            //    Console.WriteLine($"enter the elemnt of {i+1}");
            //    x = int.TryParse(Console.ReadLine(), out arr[i]);
            //}
            //int max = arr[0], secondMax = arr[0];
            //for(int i=0;i<arr.Length;i++)
            //{
            //    for(int j=i;j<arr.Length; j++)
            //    {
            //        if (arr[i] < arr[j])
            //        {
            //            secondMax = arr[i];
            //        }
            //    }
            //}

            //Console.WriteLine($"the second max element = {secondMax}" );




            ////////////////////////////////////////////26
            //Console.WriteLine("entet the words");
            //string word= Console.ReadLine();
            //string result = string.Empty;
            //string[] words = word.Split(" ");
            //for(int i= words.Length-1;i>=0;i--)
            //{
            //    result += words[i] + " ";
            //}
            //Console.WriteLine(result);





            ///////////////////////27
            //int[] arr = { 5, 4, 3, 2, 1 };
            //for(int i = arr.Length - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}









        }
    }
}
