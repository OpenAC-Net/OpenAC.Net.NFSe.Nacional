using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Serializer;
using OpenAC.Net.NFSe.Nacional.Common.Types;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>Representante identificado pela Sefin na emissão da NFS-e.</summary>
public sealed partial class EmitenteRepresentanteNFSe
{
    /// <summary>Tipo de representação, conforme o domínio de indRepresentacao.</summary>
    [DFeElement(TipoCampo.Enum, "indRepresentacao", Ocorrencia = Ocorrencia.Obrigatoria, Ordem = 1)]
    public TipoRepresentacaoNFSe TipoRepresentacao { get; set; }

    /// <summary>CNPJ do representante, quando pessoa jurídica.</summary>
    [DFeElement(TipoCampo.Str, "CNPJ", Min = 14, Max = 14, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 2)]
    public string? CNPJ
    {
        get;
        set
        {
            field = value;
            if (!string.IsNullOrEmpty(value))
                CPF = null;
        }
    }

    /// <summary>CPF do representante, quando pessoa física.</summary>
    [DFeElement(TipoCampo.StrNumber, "CPF", Min = 11, Max = 11, Ocorrencia = Ocorrencia.NaoObrigatoria, Ordem = 2)]
    public string? CPF
    {
        get;
        set
        {
            field = value;
            if (!string.IsNullOrEmpty(value))
                CNPJ = null;
        }
    }
}
