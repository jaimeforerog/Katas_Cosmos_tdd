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

    private int CalcularMaximo(string numero)
    {
        string[] partes = numero.Split(',');
        int maximo = int.Parse(partes[0]);

        for (int i = 1; i < partes.Length; i++)
        {
            int numeroActual = int.Parse(partes[i]);
            if (numeroActual > maximo)
                maximo = numeroActual;
        }
        return maximo;
    }

    private int CalcularMinimo(string numero)
    {
        
       string[] partes = numero.Split(',');
       int minimo = int.Parse(partes[0]);

        for (int i = 1; i < partes.Length; i++)
        {
           int numeroActual = int.Parse(partes[i]);
           if (numeroActual < minimo)
               minimo = numeroActual;
        }
        return minimo;
    }

    private string Calculadora( string numero)
    {
        if (numero == "")
           return "la secuencia está vacía";
 
        return numero;
        
    }
}