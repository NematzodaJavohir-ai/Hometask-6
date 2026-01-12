//Hometask-1
/*
int a=12043;
int Even=0;
int Odd=0 ;
int Zeros=0;
int Digits=0;
int Min =9;
int Max=0;
int SumDigits=0;
int t=Math.Abs(a);
for(int i = t; i > 0; i /= 10)
{
    int oxiron=i%10;
    SumDigits+=oxiron;
    Digits++;
    if (oxiron == 0)  Zeros++;
    else if(oxiron%2==0)Even++;
    else Odd++;
    if(oxiron<Min)Min=oxiron;
    if(oxiron>Max)Max=oxiron;
    
}
Console.WriteLine($"Even : {Even}");
        Console.WriteLine($"Odd : {Odd}");
        Console.WriteLine($"Zeros : {Zeros}");
        Console.WriteLine($"Digits : {Digits}");
        Console.WriteLine($"Min : {Min}");
        Console.WriteLine($"Max : {Max}");
        Console.WriteLine($"Sum of Digits: {SumDigits}");
*/

//Hometask-2
/*
char CheckGrade(int grade)
{
    if(grade>=90  )
    {
        return 'A';
    }
    else if(grade>=80 )
    {
        return 'B';
    }
    else if(grade>=70 )
    {
        return 'C';
    }
    else if(grade>=60)
    {
        return 'D';
    }
    else
    {
        return 'F';
    }
}

Console.Write(CheckGrade(87));
*/
//Home task3
/*
int a=Convert.ToInt32(Console.ReadLine());
int [] arr=new int[a];
int Even=0;
int Odd=0 ;
int Zeros=0;
int pos=0;
int neg=0;
int Min =9;
int Max=0;
int SumDigits=0;

for(int i = 0; i < a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
     SumDigits+=arr[i];
     if (arr[i]==0)Zeros++;
     if(arr[i]>=0)pos++;
     else neg++;
     if(arr[i]%2==0)Even++;
     else Odd++;
     if(arr[i]<Min)Min=arr[i];
     if(arr[i]>Max)Max=arr[i];

}
Console.WriteLine($"Even : {Even}");
        Console.WriteLine($"Odd : {Odd}");
        Console.WriteLine($"Zeros : {Zeros}");
        Console.WriteLine($"Positive: {pos}");
        Console.WriteLine($"Negative: {neg}");
        Console.WriteLine($"Min : {Min}");
        Console.WriteLine($"Max : {Max}");
        Console.WriteLine($"Sum of Digits: {SumDigits}");
 */
//Home Task4
/*
int a=Convert.ToInt32(Console.ReadLine());
int [] arr=new int[a];
for(int i = 0; i < a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for(int i = 0; i < a; i+=2)
{
    Console.Write(arr[i]+" ");
}
*/
//HomeTask5
/*
int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for (int i = 0; i < a; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}
int cnt=0;
for (int i = 1; i < a; i++)
{
    if (arr[i] > arr[i - 1])
    {
        cnt++;
    }
   
}
Console.Write(cnt);
*/

//Hometask6
/*
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];

for (int i = 0; i < n; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < n; i++)//3 24 22 3 55 3
{
    bool isDublicate=false;
    for(int j = 0; j < n; j++)
    {
        if(i!=j && arr[i] == arr[j])
        {
            isDublicate=true;
            break;
        }
    }
    if (isDublicate)
    {
        Console.Write(arr[i]+" ");//333
    }
}
*/
/*
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
for(int i = a; i <= b; i++)
{
    for(int j = 1; j < 10; j++)
    {
        int res=i*j;
        Console.WriteLine($"{i} x {j}={res} ");

    }
}
*/
//Hometask 8
/*
Console.Write("Введите первое число: ");
int a=Convert.ToInt32(Console.ReadLine());
Console.Write("the operation (+, -, *, /): ");
string op=Console.ReadLine()??"";
Console.Write("Введите второе число: ");
int b=Convert.ToInt32(Console.ReadLine());


int Sum(int a,int b)
{
    return a+b;
}
int Subtract(int a,int b)
{
    return a-b;
}
int Multiplication(int a,int b)
{
    return a*b;
}
int  Division(int a,int b)
{
    return a/b;
}
if (op == "+")
{
    Console.WriteLine($"{a} {op} {b} = "+Sum(a,b));
}
else if (op == "-")
{
    Console.WriteLine($"{a} {op} {b} = "+Subtract(a,b));
}
else if (op == "*")
{
    Console.WriteLine($"{a} {op} {b} = "+Multiplication(a,b));
}
else if (op == "/")
{
    Console.WriteLine($"{a} {op} {b} = "+Division(a,b));
}
*/
//Hometask9
/*
Console.Write("Input the base value : ");
int a=Convert.ToInt32(Console.ReadLine());
Console.Write("Input the exponent : ");
int b=Convert.ToInt32(Console.ReadLine());
Console.Write($"The value of {a} to the power of {b} is : "+Power(a,b));
int Power(int a,int b)
{
    if (b == 0)
    {
        return 1;
    }
    return a*Power(a,b-1);
}
*/
//HomeTAsk10
/*
Console.Write("Input number of terms for the Fibonacci series :");
int a=Convert.ToInt32(Console.ReadLine());
Fibonacci(10);
Console.Write($"The Fibonacci series of {a} is : ");
for(int i = 0; i < a; i++)
{
    Console.Write(Fibonacci(i)+" ");
}

int Fibonacci(int n)
{
    if(n==0)return 0;
    if(n==1)return 1;

    return Fibonacci(n-1)+Fibonacci(n-2);
}
*/





