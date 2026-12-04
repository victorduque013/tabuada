Console.WriteLine("criando tabuada");
int numero = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= 10; i++)
{

  int resultado = numero * i;
  Console.WriteLine($"{numero} x {i} = {resultado}");

}

Console.WriteLine();


Console.WriteLine("feito com sucesso");