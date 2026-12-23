using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Candeeiro.TestesIntegracao;

public class ApiTests(WebApplicationFactory<Program> fabrica) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Api_inicia_e_responde_404_para_rota_desconhecida()
    {
        using var cliente = fabrica.CreateClient();

        using var resposta = await cliente.GetAsync("/rota-que-nao-existe", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
