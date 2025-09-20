using System.Net.Http.Headers;
using System.Text.Json;
using VeiculosAPI.DTOs;
using VeiculosAPI.Models;


namespace VeiculosAPI.Tests
{
    public class VeiculosApiRoleTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public VeiculosApiRoleTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private async Task<string> ObterTokenAsync(string username, string password)
        {
            var client = _factory.CreateClient();
            var login = new LoginDTO { Username = username, Password = password };
            var response = await client.PostAsJsonAsync("/login", login);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var obj = JsonSerializer.Deserialize<JsonElement>(json);

            return obj.GetProperty("Token").GetString()!;
        }

        [Fact]
        public async Task Usuario_Normal_Nao_Pode_Criar_Veiculo()
        {
            var client = _factory.CreateClient();
            var token = await ObterTokenAsync("user", "1234");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var veiculoDto = new VeiculoDTO
            {
                Marca = "Fiat",
                Modelo = "Uno",
                Ano = 2020,
                Placa = "USR1234"
            };

            var postResponse = await client.PostAsJsonAsync("/veiculos", veiculoDto);
            postResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Usuario_Normal_Nao_Pode_Deletar_Veiculo()
        {
            var adminToken = await ObterTokenAsync("admin", "1234");
            var clientAdmin = _factory.CreateClient();
            clientAdmin.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

            
            var veiculoDto = new VeiculoDTO
            {
                Marca = "VW",
                Modelo = "Gol",
                Ano = 2019,
                Placa = "DELUSR1"
            };
            var postResponse = await clientAdmin.PostAsJsonAsync("/veiculos", veiculoDto);
            postResponse.EnsureSuccessStatusCode();
            var veiculoCriado = await postResponse.Content.ReadFromJsonAsync<Veiculo>();

            
            var userToken = await ObterTokenAsync("user", "1234");
            var clientUser = _factory.CreateClient();
            clientUser.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);

            var deleteResponse = await clientUser.DeleteAsync($"/veiculos/{veiculoCriado!.Id}");
            deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Usuario_Normal_Pode_Listar_Veiculos()
        {
            var token = await ObterTokenAsync("user", "1234");
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var getResponse = await client.GetAsync("/veiculos");
            getResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Fact]
        public async Task Admin_Pode_Criar_E_Deletar_Veiculo()
        {
            var token = await ObterTokenAsync("admin", "1234");
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

           
            var veiculoDto = new VeiculoDTO
            {
                Marca = "Chevrolet",
                Modelo = "Onix",
                Ano = 2022,
                Placa = "ADM1234"
            };
            var postResponse = await client.PostAsJsonAsync("/veiculos", veiculoDto);
            postResponse.EnsureSuccessStatusCode();
            var veiculoCriado = await postResponse.Content.ReadFromJsonAsync<Veiculo>();
            veiculoCriado!.Placa.Should().Be("ADM1234");

            
            var deleteResponse = await client.DeleteAsync($"/veiculos/{veiculoCriado.Id}");
            deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);

            
            var getResponse = await client.GetAsync($"/veiculos/{veiculoCriado.Id}");
            getResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }
    }
}
