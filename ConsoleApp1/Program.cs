using System;

class Employee
{
    public string Name { get; set; }
    public double Salary { get; set; }

    public static Employee operator +(Employee a, double b)
    {
        a.Salary += b;
        return a;
    }

    public static Employee operator -(Employee a, double b)
    {
        a.Salary -= b;
        return a;
    }

    public static bool operator ==(Employee a, Employee b)
    {
        return a.Salary == b.Salary;
    }

    public static bool operator !=(Employee a, Employee b)
    {
        return !(a == b);
    }

    public static bool operator >(Employee a, Employee b)
    {
        return a.Salary > b.Salary;
    }

    public static bool operator <(Employee a, Employee b)
    {
        return a.Salary < b.Salary;
    }

    public override bool Equals(object obj)
    {
        return obj is Employee e && Salary == e.Salary;
    }

    public override int GetHashCode()
    {
        return Salary.GetHashCode();
    }
}

class Matrix
{
    public int[,] Data { get; set; }

    public Matrix(int[,] data)
    {
        Data = data;
    }

    public int this[int i, int j]
    {
        get { return Data[i, j]; }
        set { Data[i, j] = value; }
    }

    public static Matrix operator +(Matrix a, Matrix b)
    {
        int[,] c = new int[a.Data.GetLength(0), a.Data.GetLength(1)];

        for (int i = 0; i < c.GetLength(0); i++)
            for (int j = 0; j < c.GetLength(1); j++)
                c[i, j] = a[i, j] + b[i, j];

        return new Matrix(c);
    }

    public static Matrix operator -(Matrix a, Matrix b)
    {
        int[,] c = new int[a.Data.GetLength(0), a.Data.GetLength(1)];

        for (int i = 0; i < c.GetLength(0); i++)
            for (int j = 0; j < c.GetLength(1); j++)
                c[i, j] = a[i, j] - b[i, j];

        return new Matrix(c);
    }

    public static Matrix operator *(Matrix a, int n)
    {
        int[,] c = new int[a.Data.GetLength(0), a.Data.GetLength(1)];

        for (int i = 0; i < c.GetLength(0); i++)
            for (int j = 0; j < c.GetLength(1); j++)
                c[i, j] = a[i, j] * n;

        return new Matrix(c);
    }

    public static Matrix operator *(Matrix a, Matrix b)
    {
        int rows = a.Data.GetLength(0);
        int cols = b.Data.GetLength(1);
        int[,] c = new int[rows, cols];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                for (int k = 0; k < a.Data.GetLength(1); k++)
                    c[i, j] += a[i, k] * b[k, j];

        return new Matrix(c);
    }

    public static bool operator ==(Matrix a, Matrix b)
    {
        if (a.Data.GetLength(0) != b.Data.GetLength(0) ||
            a.Data.GetLength(1) != b.Data.GetLength(1))
            return false;

        for (int i = 0; i < a.Data.GetLength(0); i++)
            for (int j = 0; j < a.Data.GetLength(1); j++)
                if (a[i, j] != b[i, j])
                    return false;

        return true;
    }

    public static bool operator !=(Matrix a, Matrix b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is Matrix m && this == m;
    }

    public override int GetHashCode()
    {
        return Data.GetHashCode();
    }

    public void Print()
    {
        for (int i = 0; i < Data.GetLength(0); i++)
        {
            for (int j = 0; j < Data.GetLength(1); j++)
                Console.Write(this[i, j] + " ");

            Console.WriteLine();
        }
    }
}

class City
{
    public string Name { get; set; }
    public int Population { get; set; }

    public static City operator +(City a, int n)
    {
        a.Population += n;
        return a;
    }

    public static City operator -(City a, int n)
    {
        a.Population -= n;
        return a;
    }

    public static bool operator ==(City a, City b)
    {
        return a.Population == b.Population;
    }

    public static bool operator !=(City a, City b)
    {
        return !(a == b);
    }

    public static bool operator >(City a, City b)
    {
        return a.Population > b.Population;
    }

    public static bool operator <(City a, City b)
    {
        return a.Population < b.Population;
    }

    public override bool Equals(object obj)
    {
        return obj is City c && Population == c.Population;
    }

    public override int GetHashCode()
    {
        return Population.GetHashCode();
    }
}

class CreditCard
{
    public string Number { get; set; }
    public int CVC { get; set; }
    public double Money { get; set; }

    public static CreditCard operator +(CreditCard a, double n)
    {
        a.Money += n;
        return a;
    }

    public static CreditCard operator -(CreditCard a, double n)
    {
        a.Money -= n;
        return a;
    }

    public static bool operator ==(CreditCard a, CreditCard b)
    {
        return a.CVC == b.CVC;
    }

    public static bool operator !=(CreditCard a, CreditCard b)
    {
        return !(a == b);
    }

    public static bool operator >(CreditCard a, CreditCard b)
    {
        return a.Money > b.Money;
    }

    public static bool operator <(CreditCard a, CreditCard b)
    {
        return a.Money < b.Money;
    }

    public override bool Equals(object obj)
    {
        return obj is CreditCard c && CVC == c.CVC;
    }

    public override int GetHashCode()
    {
        return CVC.GetHashCode();
    }
}

class Player
{
    public string Name { get; set; }

    private int score;

    public int Score
    {
        get { return score; }
        set
        {
            score = value;
            if (score >= 100)
                Level = score / 100 + 1;
        }
    }

    public int Level { get; set; } = 1;
}

class Program
{
    static void Main()
    {
        Employee e1 = new Employee { Name = "John", Salary = 1000 };
        Employee e2 = new Employee { Name = "Bob", Salary = 1500 };

        e1 = e1 + 500;
        e2 = e2 - 200;

        Console.WriteLine(e1.Salary);
        Console.WriteLine(e2.Salary);
        Console.WriteLine(e1 == e2);

        Matrix m1 = new Matrix(new int[,] { { 1, 2 }, { 3, 4 } });
        Matrix m2 = new Matrix(new int[,] { { 5, 6 }, { 7, 8 } });

        Matrix m3 = m1 + m2;
        m3.Print();

        Matrix m4 = m1 - m2;
        m4.Print();

        Matrix m5 = m1 * m2;
        m5.Print();

        Matrix m6 = m1 * 2;
        m6.Print();

        Console.WriteLine(m1 == m2);

        City c1 = new City { Name = "Odesa", Population = 1000000 };
        City c2 = new City { Name = "Kyiv", Population = 3000000 };

        c1 = c1 + 1000;
        c2 = c2 - 500;

        Console.WriteLine(c1.Population);
        Console.WriteLine(c1 > c2);
        Console.WriteLine(c1 == c2);

        CreditCard card1 = new CreditCard { Number = "1234", CVC = 123, Money = 1000 };
        CreditCard card2 = new CreditCard { Number = "5678", CVC = 456, Money = 2000 };

        card1 = card1 + 500;
        card2 = card2 - 200;

        Console.WriteLine(card1.Money);
        Console.WriteLine(card1 == card2);
        Console.WriteLine(card1 < card2);

        Player player = new Player();
        player.Name = "Alex";
        player.Score = 250;

        Console.WriteLine(player.Name);
        Console.WriteLine(player.Score);
        Console.WriteLine(player.Level);
    }
}