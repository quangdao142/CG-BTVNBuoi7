Console.WriteLine("\nBài 1: In các số từ 1 đến 10:");
for (int i = 1; i <= 10; i++)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 2: In các số từ 10 về 1:");
for (int i = 10; i > 0; i--)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 3: In các số chẵn từ 0 đến 20:");
for (int i = 0; i <= 20; i += 2)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 4: In các số lẻ từ 1 đến 19:");
for (int i = 1; i < 20; i += 2)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 5: In các số từ 5 đến 50, bước nhảy 5:");
for (int i = 5; i <= 50; i += 5)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 6: Đếm số lần lặp từ 1 đến 100:");
int soLanLap = 0;
for (int i = 1; i <= 100; i++)
{
    soLanLap++;
}
Console.WriteLine($"Số lần lặp từ 1 đến 100: {soLanLap}");

Console.WriteLine("\nBài 7: In các số từ 50 về 0:");
for (int i = 50; i >= 0; i--)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 8: In các số chia hết cho 3 từ 1 đến 30:");
for (int i = 3; i <= 30; i += 3)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 9: In các số chia hết cho 5 từ 1 đến 100:");
for (int i = 5; i <= 100; i += 5)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 10: In các số từ 100 về 0, giảm 10 mỗi lần:");
for (int i = 100; i >= 0; i -= 10)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 11: Tính tổng từ 1 đến 10:");
int sum = 0;
for (int i = 1; i <= 10; i++)
{
    sum += i;
}
Console.WriteLine($"Tổng từ 1 đến 10: {sum}");

Console.WriteLine("\nBài 12: Tính tổng từ 1 đến 100:");
sum = 0;
for (int i = 1; i <= 100; i++)
{
    sum += i;
}
Console.WriteLine($"Tổng từ 1 đến 100: {sum}");

Console.WriteLine("\nBài 13: Tính tổng các số chẵn từ 1 đến 100:");
sum = 0;
for (int i = 2; i <= 100; i += 2)
{
    sum += i;
}
Console.WriteLine($"Tổng các số chẵn từ 1 đến 100: {sum}");

Console.WriteLine("\nBài 14: Tính tổng các số lẻ từ 1 đến 100:");
sum = 0;
for (int i = 1; i < 100; i += 2)
{
    sum += i;
}
Console.WriteLine($"Tổng các số lẻ từ 1 đến 100: {sum}");

Console.WriteLine("\nBài 15: Tính tích 1 × 2 × 3 × 4 × 5:");
int mul = 1;
for (int i = 1; i < 6; i++)
{
    mul *= i;
}
Console.WriteLine($"Tích 1 × 2 × 3 × 4 × 5: {mul}");

Console.WriteLine("\nBài 16: Tính tổng từ 1 đến n (n = 20):");
sum = 0;
Console.Write("Nhap n: ");
int n = int.Parse(Console.ReadLine());
for (int i = 1; i <= n; i++)
{
    sum += i;
}
Console.WriteLine($"Tổng từ 1 đến n (n = 20): {sum}");

Console.WriteLine("\nBài 17: Đếm số lượng số chia hết cho 7 từ 1 đến 100:");
soLanLap = 0;
for (int i = 7; i < 100; i += 7)
{
    soLanLap++;
}
Console.WriteLine($"Số lượng số chia hết cho 7 từ 1 đến 100: {soLanLap}");

Console.WriteLine("\nBài 18: Tính tổng các số chia hết cho 3 từ 1 đến 50:");
sum = 0;
for (int i = 3; i < 50; i += 3)
{
    sum += i;
}
Console.WriteLine($"Tổng các số chia hết cho 3 từ 1 đến 50: {sum}");

Console.WriteLine("\nBài 19: Tính tổng 2 + 4 + 6 + ... + 100:");
sum = 0;
for (int i = 2; i <= 100; i += 2)
{
    sum += i;
}
Console.WriteLine($"Tổng 2 + 4 + 6 + ... + 100: {sum}");

Console.WriteLine("\nBài 20: Tính tổng 1 + 3 + 5 + ... + 99:");
sum = 0;
for (int i = 1; i < 100; i += 2)
{
    sum += i;
}
Console.WriteLine($"Tổng 1 + 3 + 5 + ... + 99: {sum}");

Console.WriteLine("\nBài 21: Nhập n, in từ 1 đến n:");
Console.Write("Nhap n: ");
n = int.Parse(Console.ReadLine());
for (int i = 1; i <= n; i++)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 22: Nhập n, in từ n về 1:");
Console.Write("Nhap n: ");
n = int.Parse(Console.ReadLine());
for (int i = n; i >= 1; i--)
{
    Console.Write($"{i} _ ");
}

Console.WriteLine("\nBài 23: Đếm ngược từ 30 về 0:");
int x = 30;
while (x >= 0)
{
    Console.Write($"{x} _ ");
    x--;
}

Console.WriteLine("\nBài 24: Tính giai thừa của 6:");
mul = 1;
for (int i = 1; i < 7; i++)
{
    mul *= i;
}
Console.WriteLine($"Giai thừa của 6: {mul}");

Console.WriteLine("\nBài 25: Tìm số nhỏ nhất sao cho tổng từ 1 đến số đó lớn hơn 100:");
x = 0;
sum = 0;
while (sum <= 100)
{
    sum += x;
    x++;
}
Console.WriteLine($"Số nhỏ nhất sao cho tổng từ 1 đến số đó lớn hơn 100: {x}");

Console.WriteLine("\nBài 26: In tam giác sao tăng dần 5 dòng bằng while lồng nhau:");
int y = 1;
while (y <= 5)
{
    int j = 1;

    while (j <= y)
    {
        Console.Write("*");
        j++;
    }

    Console.WriteLine();
    y++;
}

Console.WriteLine("\nBài 27: In tam giác sao giảm dần 5 dòng bằng while lồng nhau:");
int b = 5;

while (b >= 1)
{
    int j = 1;

    while (j <= b)
    {
        Console.Write("*");
        j++;
    }

    Console.WriteLine();
    b--;
}

Console.WriteLine("\nBài 28: In hình vuông 5x5 dấu * bằng while lồng nhau:");
y = 1;
while (y <= 5)
{
    int j = 1;

    while (j <= 5)
    {
        Console.Write("*");
        j++;
    }

    Console.WriteLine();
    y++;
}

Console.WriteLine("\nBài 29: In bảng cửu chương 2 bằng while:");
x = 1;
while (x <= 10)
{
    Console.WriteLine("2 x " + x + " = " + (2 * x));
    x++;
}

Console.WriteLine("\nBài 30: In toàn bộ bảng cửu chương từ 2 đến 9 bằng while lồng nhau:");
x = 2;
while (x <= 9)
{
    Console.WriteLine("Bang cuu chuong " + x + ":");

    int j = 1;

    while (j <= 10)
    {
        Console.WriteLine(x + " x " + j + " = " + (x * j));
        j++;
    }

    Console.WriteLine();
    x++;
}