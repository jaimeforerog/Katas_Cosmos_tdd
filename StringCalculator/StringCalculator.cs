using FluentAssertions;

namespace StringCalculator;

public class StringCalculator
{
    [Fact]
    public void Si_envio_Vacio_debe_retornar_vacio()
    {
        //arrenge
        string numero = "";
        
        //Act
        int resultado = Calculador();
        //Assert
        resultado.Should().Be(0);
        
    }

    private int Calculador()
    {
        throw new NotImplementedException();
    }
}