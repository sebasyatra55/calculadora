using System;
class pROGRAM
{
    static void main()
    {
        Console.Write(¨Primer numero:¨);
        double a =
            double.Parse(Console.ReadLine());
        Console.Write(¨oPERACION(+, -,*,/);
        Console.Write("Segundo número: ");
        double b = double.Parse(Console.ReadLine());

        double r = 0;

        if (op == '+') r = a + b;
        if (op == '-') r = a - b;
        if (op == '*') r = a * b;
        if (op == '/') r = a / b;

        Console.WriteLine("Resultado: " + r);
    }
}
    }
}