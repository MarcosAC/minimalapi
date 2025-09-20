using System.Net.Http.Headers;
using System.Text.Json;
using VeiculosAPI.DTOs;
using VeiculosAPI.Models;


namespace VeiculosAPI.Tests
{
    public class VeiculosApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public VeiculosApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private async Task<string> ObterTokenAdminAsync()
        {
            var client = _factory.CreateClient();

            var login = new LoginDTO { Username = "admin", Password = "1234" };
            var response = await client.PostAsJsonAsync("/login", login);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var obj = JsonSerializer.Deserialize<JsonElement>(json);

            return obj.GetProperty("Token").GetString()!;
        }

        [Fact]
        public async Task Login_Admin_Deve_Retornar_Token()
        {
            var token = await ObterTokenAdminAsync();
            token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Criar_E_Obter_Veiculo_Deve_Funcionar()
        {
            var client = _factory.CreateClient();
            var token = await ObterTokenAdminAsync();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            
            var veiculoDto = new VeiculoDTO
            {
                Marca = "Toyota",
                Modelo = "Corolla",
                Ano = 2022,
                Placa = "XYZ1234"
            };

            var postResponse = await client.PostAsJsonAsync("/veiculos", veiculoDto);
            postResponse.EnsureSuccessStatusCode();

            var veiculoCriado = await postResponse.Content.ReadFromJsonAsync<Veiculo>();
            veiculoCriado.Should().NotBeNull();
            veiculoCriado!.Placa.Should().Be("XYZ1234");

        
            var getResponse = await client.GetAsync("/veiculos");
            getResponse.EnsureSuccessStatusCode();

            var lista = await getResponse.Content.ReadFromJsonAsync<List<Veiculo>>();
            lista.Should().ContainSingle(v => v.Placa == "XYZ1234");
        }

        [Fact]
        public async Task Endpoint_Sem_Token_Deve_Retornar_Unauthorized()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/veiculos");
            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Delete_Veiculo_Deve_Funcionar()
        {
            var client = _factory.CreateClient();
            var token = await ObterTokenAdminAsync();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            
            var veiculoDto = new VeiculoDTO
            {
                Marca = "Honda",
                Modelo = "Civic",
                Ano = 2021,
                Placa = "DEL1234"
            };

            var postResponse = await client.PostAsJsonAsync("/veiculos", veiculoDto);
            postResponse.EnsureSuccessStatusCode();
            var veiculoCriado = await postResponse.Content.ReadFromJsonAsync<Veiculo>();

            
            var deleteResponse = await client.DeleteAsync($"/veiculos/{veiculoCriado!.Id}");
            deleteResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NoContent);

            
            var getResponse = await client.GetAsync($"/veiculos/{veiculoCriado.Id}");
            getResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }
    }
}
