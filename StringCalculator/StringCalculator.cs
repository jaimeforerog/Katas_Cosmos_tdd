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

    private string Calculadora( string numero)
    {
        if (numero == "")
           return "la secuencia está vacía";
 
        return numero;
        
    }
}