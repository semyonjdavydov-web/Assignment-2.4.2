// Write a C# Sharp program to find the largest of three numbers.

int first = 25;
int second = 63;
int third = 10;

// Compare the numbers using conditional statements and print results

if (first > second && first > third)
{
    Console.WriteLine("The first number is the greatest among three.");
}
else if (second > first && second > third)
{
    Console.WriteLine("The second number is the greatest among three.");
}
else
{
    Console.WriteLine("The third number is the greatest among three.");
}