using VeiculosAPI.Models;

namespace VeiculosAPI.Repositories
{
    public interface IVeiculoRepository
    {
        IEnumerable<Veiculo> GetAll();
        Veiculo? GetById(int id);
        Veiculo Add(Veiculo veiculo);
        void Delete(int id);
    }
}