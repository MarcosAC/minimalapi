using VeiculosAPI.Models;
using VeiculosAPI.Repositories;
using Xunit;

public class VeiculoRepositoryTests
{
    [Fact]
    public void Deve_Adicionar_Veiculo()
    {
        var repo = new VeiculoRepository();
        var veiculo = new Veiculo { Marca = "Ford", Modelo = "Ka", Ano = 2020, Placa = "ABC1234" };
        repo.Add(veiculo);

        var result = repo.GetAll();
        Assert.Contains(result, v => v.Placa == "ABC1234");
    }
}
