// See https://aka.ms/new-console-template for more in
// HOC CODe

using System;
//ví dụ về tham chiếu và giá trị

//int[] a = new int[] { 1, 2, 3, 4 };
//int[] b = a;
//b[1] = 10;
//Console.WriteLine(a[1]);

//int[] a = new int[] { 1, 2, 3, 4 };
//int[] b = new int[] { 18, 19 };
//b = a;
//a = new int[] { 3, 6, 8, 9, 10 };
//Console.WriteLine(b[1]);


// vi du ve mang 
string[] students = { "Christian", "Michael", "Camila", "Sienna", "Tanya", "Connor", "Zachariah", "Mallory", "Zoe", "Emily" };
Console.WriteLine("enter a name's student:");
string input_name = Console.ReadLine();
bool isExist = false;
for (int i = 0; i < students.Length; i++)
{
    if (students[i].Equals(input_name))
    {
        Console.WriteLine("Position of the students in the list " + input_name + " is: " + (i + 1));
        isExist = true;
        break;
    }
}
if (!isExist)
{
    Console.WriteLine("Not found" + input_name + " in the list.");
}








