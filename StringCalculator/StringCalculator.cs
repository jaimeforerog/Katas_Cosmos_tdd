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

    private string Calculadora( string numero)
    {
        if (numero == "")
           return "la secuencia está vacía";
 
        return numero;
        
    }
}