using VeiculosAPI.Models;

namespace VeiculosAPI.Repositories
{
    public class VeiculoRepository : IVeiculoRepository
    {
        private readonly List<Veiculo> _veiculos = new();

        public IEnumerable<Veiculo> GetAll() => _veiculos;

        public Veiculo? GetById(int id) => _veiculos.FirstOrDefault(v => v.Id == id);

        public Veiculo Add(Veiculo veiculo)
        {
            veiculo.Id = _veiculos.Count + 1;
            _veiculos.Add(veiculo);
            return veiculo;
        }

        public void Delete(int id)
        {
            var veiculo = GetById(id);
            if (veiculo != null)
                _veiculos.Remove(veiculo);
        }
    }
}