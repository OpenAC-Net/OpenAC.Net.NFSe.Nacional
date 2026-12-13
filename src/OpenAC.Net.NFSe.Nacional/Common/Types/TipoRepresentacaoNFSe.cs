using OpenAC.Net.DFe.Core.Attributes;

namespace OpenAC.Net.NFSe.Nacional.Common.Types;

/// <summary>Forma de representação do emitente da NFS-e.</summary>
public enum TipoRepresentacaoNFSe
{
    /// <summary>Representante legal.</summary>
    [DFeEnum("1")]
    RepresentanteLegal = 1,

    /// <summary>Representação por CNPJ com a mesma raiz.</summary>
    [DFeEnum("2")]
    CnpjRaiz = 2,

    /// <summary>Representação por procurador.</summary>
    [DFeEnum("3")]
    Procurador = 3
}
