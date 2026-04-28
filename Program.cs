using System;
public class Program
{
	public static void Main()
	{
		Console.Write("INGRESE LA CANTIDAD DE * QUE DESEA IMPRIMIR: ");
		int filas = int.Parse(Console.ReadLine());
		
		for (int i=0; i <= filas; i++)
		{
            Console.WriteLine(new string('*', i));
		} 
	}
}