// See https://aka.ms/new-console-template for more information
//Código com utilização de métodos  
double numero1 = LerNumero("Digite o primeiro número:");
double numero2 = LerNumero("Digite o segundo número:");

ExibirMenu();

int opcao = int.Parse(Console.ReadLine());

double resultado = Calcular(opcao, numero1, numero2);

Console.WriteLine($"Resultado: {resultado}");

//Métodos
static double LerNumero(string mensagem)
{
    Console.WriteLine(mensagem);
    return double.Parse(Console.ReadLine());
}

static void ExibirMenu()
{
    Console.WriteLine("Escolha a operação:");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("5 - Média");
    Console.WriteLine("6 - Dobro");
    Console.WriteLine("7 - Resto da divisão");
    Console.WriteLine("8 - Potência");
    Console.WriteLine("9 - Par ou ímpar");
    Console.WriteLine("10 - Raiz quadrada");

}

static double Calcular(int opcao, double numero1, double numero2)
{
    switch (opcao)
    {
        case 1:
            return Somar(numero1, numero2);
        case 2:
            return Subtrair(numero1, numero2);
        case 3:
            return Multiplicar(numero1, numero2);
        case 4:
            return Dividir(numero1, numero2);
        case 5:
            return Media(numero1, numero2);
        case 6:
            return Dobro(numero1, numero2);
        case 7:
            return Resto(numero1, numero2);
        case 8:
            return Potencia(numero1, numero2);
        case 9:
            ParImpar(numero1, numero2);
            return 0;
        case 10:
            RaizQuadrada(numero1, numero2);
            return 0;
        default:
            Console.WriteLine("Opção inválida.");
            return 0;
    }
}

static double Somar(double numero1, double numero2)
{
    return numero1 + numero2;
}

static double Subtrair(double numero1, double numero2)
{
    return numero1 - numero2;
}

static double Multiplicar(double numero1, double numero2)
{
    return numero1 * numero2;
}

static double Dividir(double numero1, double numero2)
    {
        return numero1 / numero2;
    }

static double Media(double numero1, double numero2)
    {
        return (numero1 + numero2) / 2;
    }

static double Dobro(double numero1, double numero2)
{
        return (numero1 + numero2) * 2;
}

static double Resto(double numero1, double numero2)
{
        return numero1 % numero2;
}

static double Potencia(double numero1, double numero2)
{
    return Math.Pow(numero1, numero2);
}

static void ParImpar(double numero1, double numero2)
{
    if (numero1 % 2 == 0)
{
    Console.WriteLine("Número par");
}
else
{
    Console.WriteLine("Número ímpar");
}
if (numero2 % 2 == 0)
{
    Console.WriteLine("Número par");
}
else
{
    Console.WriteLine("Número ímpar");
}

}
static void RaizQuadrada(double numero1, double numero2)
{
    Console.WriteLine($"Raiz de {numero1}: {Math.Sqrt(numero1)}");
    Console.WriteLine($"Raiz de {numero2}: {Math.Sqrt(numero2)}");
}