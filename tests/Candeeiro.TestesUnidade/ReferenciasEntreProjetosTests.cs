using System.Xml.Linq;

namespace Candeeiro.TestesUnidade;

/// <summary>
/// Compara as referências dos projetos de <c>src/</c> com o diagrama de módulos de <c>docs/arquitetura.md</c>.
/// </summary>
public class ReferenciasEntreProjetosTests
{
    private static readonly Dictionary<string, string[]> Permitidas = new()
    {
        ["Candeeiro.Api"] = ["Candeeiro.Despacho", "Candeeiro.Ingestao", "Candeeiro.Painel"],
        ["Candeeiro.Contratos"] = [],
        ["Candeeiro.Despacho"] = ["Candeeiro.Contratos", "Candeeiro.Ingestao"],
        ["Candeeiro.Ingestao"] = ["Candeeiro.Contratos"],
        ["Candeeiro.Painel"] = ["Candeeiro.Despacho", "Candeeiro.Ingestao"],
        ["Candeeiro.Simulador"] = ["Candeeiro.Contratos"],
    };

    [Fact]
    public void Referencias_seguem_o_diagrama_de_modulos()
    {
        var encontradas = Directory
            .GetFiles(Path.Combine(RaizDoRepositorio(), "src"), "*.csproj", SearchOption.AllDirectories)
            .ToDictionary(caminho => Path.GetFileNameWithoutExtension(caminho), LerReferencias);

        Assert.Equal(Permitidas.Keys.Order(), encontradas.Keys.Order());
        Assert.All(Permitidas, projeto => Assert.Equal(projeto.Value, encontradas[projeto.Key]));
    }

    private static string[] LerReferencias(string caminhoDoProjeto) =>
        [.. XDocument.Load(caminhoDoProjeto)
            .Descendants("ProjectReference")
            .Select(referencia => referencia.Attribute("Include")?.Value
                ?? throw new InvalidOperationException($"ProjectReference sem Include em {caminhoDoProjeto}."))
            .Select(caminho => Path.GetFileNameWithoutExtension(caminho.Replace('\\', '/')))
            .Order()];

    private static string RaizDoRepositorio()
    {
        DirectoryInfo? pasta = new(AppContext.BaseDirectory);

        while (pasta is not null && !File.Exists(Path.Combine(pasta.FullName, "Candeeiro.slnx")))
        {
            pasta = pasta.Parent;
        }

        return pasta?.FullName
            ?? throw new InvalidOperationException("Candeeiro.slnx não foi encontrado acima da pasta dos testes.");
    }
}
