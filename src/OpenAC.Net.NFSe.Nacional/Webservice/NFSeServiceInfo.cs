using OpenAC.Net.DFe.Core.Attributes;
using OpenAC.Net.DFe.Core.Collection;
using OpenAC.Net.DFe.Core.Common;
using OpenAC.Net.DFe.Core.Serializer;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using System;
using System.Linq;

namespace OpenAC.Net.NFSe.Nacional.Webservice;

/// <summary>
/// Representa informações do serviço de NFSe de um município:
/// código IBGE, provedor(es), nome e UF.
/// </summary>
public sealed partial class NFSeServiceInfo
{
    /// <summary>
    /// Retorna o cadastro do ambiente para a versão solicitada. As versões legadas aceitam
    /// cadastros sem versão.
    /// </summary>
    /// <param name="ambiente">Tipo de ambiente desejado.</param>
    /// <param name="versao">Versão do leiaute desejada.</param>
    [DFeIgnore]
    public NFSeEnvironment this[DFeTipoAmbiente ambiente, VersaoNFSe versao]
    {
        get
        {
            var cadastro = Ambientes?.SingleOrDefault(x => x.Ambiente == ambiente && x.Versao == versao);
            if (cadastro != null)
                return cadastro;

            if (versao is VersaoNFSe.Ve100 or VersaoNFSe.Ve101)
                cadastro = Ambientes?.SingleOrDefault(x => x.Ambiente == ambiente && x.Versao == null);

            return cadastro ??
                   throw new InvalidOperationException($"Ambiente {ambiente} não cadastrado para a versão {versao}.");
        }
    }

    /// <summary>
    /// Define ou retorna o codigo IBGE do municipio
    /// </summary>
    /// <value>The codigo.</value>
    [DFeAttribute(TipoCampo.Int, "Id")]
    public int Codigo { get; set; }

    /// <summary>
    /// Define ou retorna o provedor de NFSe.
    /// </summary>
    /// <value>The provedor.</value>
    [DFeElement(TipoCampo.Enum, "Tipo")]
    public NFSeProvider Provider { get; set; }

    /// <summary>
    /// Define ou retorna o nome do municipio
    /// </summary>
    /// <value>The nome.</value>
    [DFeElement(TipoCampo.Str, "Nome")]
    public string Nome { get; set; } = "";

    /// <summary>
    /// Define ou retorna a UF do municipio.
    /// </summary>
    /// <value>The uf.</value>
    [DFeElement(TipoCampo.Enum, "UF")]
    public DFeSiglaUF UF { get; set; }

    /// <summary>
    /// Define ou retorna a coleção de ambientes do serviço.
    /// </summary>
    [DFeCollection("Ambientes")]
    [DFeItem(typeof(NFSeEnvironment), "Ambiente")]
    public DFeCollection<NFSeEnvironment> Ambientes { get; set; } = new();
}
