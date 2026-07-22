using System.Text.Json.Serialization;

namespace Start.Api.DTOs;

public record BrasilApiCnpjResponse(
    [property: JsonPropertyName("cnpj")] string Cnpj,
    [property: JsonPropertyName("razao_social")] string RazaoSocial,
    [property: JsonPropertyName("nome_fantasia")] string NomeFantasia,
    [property: JsonPropertyName("situacao_cadastral")] string SituacaoCadastral,
    [property: JsonPropertyName("cdd_municipio_ibge")] int? CodigoMunicipioIbge,
    [property: JsonPropertyName("descricao_situacao_cadastral")] string DescricaoSituacaoCadastral,
    [property: JsonPropertyName("cnae_fiscal_descricao")] string CnaeFiscalDescricao,
    [property: JsonPropertyName("logradouro")] string Logradouro,
    [property: JsonPropertyName("numero")] string Numero,
    [property: JsonPropertyName("bairro")] string Bairro,
    [property: JsonPropertyName("municipio")] string Municipio,
    [property: JsonPropertyName("uf")] string Uf,
    [property: JsonPropertyName("cep")] string Cep,
    [property: JsonPropertyName("ddd_telefone_1")] string Telefone
);