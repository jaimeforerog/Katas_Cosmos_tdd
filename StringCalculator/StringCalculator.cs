using System.Runtime.InteropServices.JavaScript;
using FluentAssertions;
using Microsoft.VisualBasic.CompilerServices;

namespace StringCalculator;

public class StringCalculator
{
    [Fact]
    public void Si_envio_Vacio_debe_retornar_la_secuencia_está_vacía()
    {
        //arrenge
        string numero = "";
        //Act
        string resultado = Calculadora( numero);
        //Assert
        resultado.Should().Be("la secuencia está vacía");
        
    }  
    [Fact]
    public void Si_envio_un_numero_debe_retornar_el_numero()
    {
        //arrenge
        string numero = "2";
        //Act
        string resultado = Calculadora( numero);
        //Assert
        resultado.Should().Be(numero);
        
    }
    [Fact]
    public void Si_envio_Varios_numero_debe_devolver_el_minimo()
    {
        //arrenge
        string numero = "2,5,45,6";
        //Act
         int resultado = CalcularMinimo( numero);
        //Assert
        resultado.Should().Be(2);
        
    }
    [Fact]
    public void Si_envio_Varios_numero_debe_devolver_el_Maximo()
    {
        //arrenge
        string numero = "2,5,45,6";
        //Act
        int resultado = CalcularMaximo( numero);
        //Assert
        resultado.Should().Be(45);
        
    }
    [Fact]
    public void Si_envio_Varios_numero_debe_devolver_la_Cantidad_de_numeros()
    {
        //arrenge
        string numero = "2,5,45,6";
        //Act
        int resultado = CalcularLongitud( numero);
        //Assert
        resultado.Should().Be(4);
        
    }
    [Fact]
    public void Si_envio_Varios_numero_debe_devolver_el_Promedio()
    {
        //arrenge
        string numero = "2,3";
        //Act
        double resultado = CalcularPromedio( numero);
        //Assert
        resultado.Should().Be(2.5);
        
    }
    [Fact]
    public void Si_envio_Varios_numero_debe_sacarPromedio_Maximo_minimo_Longitud()
    {
        //arrenge
        string numero = "10,15,4,5";
        //Act
        double promedio = CalcularPromedio( numero);
        int longitud = CalcularLongitud( numero);
        int maximo = CalcularMaximo( numero);
        int minimo = CalcularMinimo( numero);
        
        //Assert
        promedio.Should().Be(8.5);
        maximo.Should().Be(15);
        minimo.Should().Be(4);
        longitud.Should().Be(4);
        
        
    }

     private double CalcularPromedio(string numero)
     {
         string[] partes = numero.Split(',');
         return partes.Select(int.Parse).Average();
     }
    private int CalcularLongitud(string numero)
    {
        string[] partes = numero.Split(',');
        return partes.Length;
    }

    private int CalcularMaximo(string numero)
    {
       string[] partes = numero.Split(',');

       int[] numeros = partes.Select(int.Parse).ToArray();

       return numeros.Max();
    }

    private int CalcularMinimo(string numero)
    {
        
       string[] partes = numero.Split(',');

       int[] numeros = partes.Select(int.Parse).ToArray();

       return numeros.Min();
    }

    private string Calculadora( string numero)
    {
        if (numero == "")
           return "la secuencia está vacía";
 
        return numero;
        
    }
}