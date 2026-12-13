# Contratos a conferir nos fontes do Core

## Base das observações

Referência inicial: checkout `OpenAC.Net.DFe.Core`, revisão `1f4b809`, consultado em 2026-10-30, e exemplos executados com `OpenAC.Net.DFe.Core` **1.8.0-beta.5**, referenciado pela NF-e. O `.csproj` local do Core declarava outro sufixo de pacote; a versão da assembly era `1.8.0.0`. Esses identificadores não são intercambiáveis.

Reconfirmar ao mudar a dependência. Os caminhos abaixo são relativos ao `src` do checkout do Core; localizar esse checkout, sem depender do caminho absoluto desta máquina.

| Decisão | Fonte principal | Testes úteis |
| --- | --- | --- |
| Atributos combinados, classificação e metadados | `OpenAC.Net.DFe.Generator/Parser/DFeModelParser.cs` | `Serializer/InterfacePolymorphismSerializerTests.cs`, modelos em `Commom/TesteXml.cs` |
| Formatação, ordem e resolução de tipos | `OpenAC.Net.DFe.Generator/Emitter/DFeSerializerEmitter.cs` | `Serializer/ComplexDocumentSerializerTests.cs` |
| Tipos e conversões | `OpenAC.Net.DFe.Core/Serializer/TipoCampo.cs`, `DFeSerializerHelper.cs` | `Serializer/PrimitiveSerializerTests.cs`, `DFeSerializerHelperTests.cs` |
| Vínculos com raiz e coleções | `OpenAC.Net.DFe.Core/Collection/DFeParentItem.cs`, `DFeParentCollection.cs` | `Serializer/ParentCollectionSerializerTests.cs` |
| Leitura, escrita e assinatura | `OpenAC.Net.DFe.Core/Document/DFeDocument.cs`, `DFeSignDocument.cs` | `Document/DFeDocumentValidationTests.cs` e testes de assinatura pertinentes |
| Vazio, zero e tags opcionais | Parser, emissor e helpers acima | `Serializer/OccurrenceAndValidationSerializerTests.cs` |
| Namespace e CDATA | Atributos, emissor e documentos | `Serializer/NamespaceInheritanceSerializerTests.cs`, `CDataSerializerTests.cs` |

Os caminhos dos testes na última coluna estão sob `OpenAC.Net.DFe.Core.Tests`.

## Achados que mudam decisões de implementação

- **O gerador também integra o contrato.** Ler somente os atributos públicos não esclarece como as combinações são emitidas. Conferir parser, emissor e testes. Classes `partial` precisam estar entre os tipos reconhecidos/alcançáveis pelo gerador; atributos em uma classe isolada não garantem a geração de métodos XML.
- **DFeItem identifica tipos.** Na versão examinada, `DFeElement`, `DFeAttribute` e `DFeCollection` têm `Ordem`; `DFeItem` não a declara. Isso não impede o uso combinado de atributos. `DFeCollection` com `DFeItem` foi verificado, incluindo posição do contêiner e tipos na leitura. A combinação singular de `DFeElement` com `DFeItem` em uma interface produziu CS0029 no código gerado do exemplo testado; a reprodução está descrita em [choices.md](choices.md). Revalidar a combinação ao mudar o pacote.
- **ShouldSerialize privado não é reconhecido nesse parser.** `DFeModelParser` procura o nome exato e exclui métodos privados. Um `internal bool ShouldSerializeCampo()` foi respeitado no pacote testado; o equivalente privado não foi. Hooks herdados e overrides devem ser conferidos no caminho específico, sobretudo para assinatura.
- **Hooks Custom antigos não podem ser presumidos.** O gerador examinado não procura `SerializeCampo()`/`DeserializeCampo()`. O helper `FormatValue_Custom` usa `ToString()`. Um método antigo que pretendia gerar `18.0000` não foi chamado no exemplo executado. Preferir `TipoCampo` adequado ou reproduzir e tratar a lacuna da versão em uso.
- **DateTimeOffset preserva o offset na leitura de DatHorTz.** O formatador aceita `DateTimeOffset` e `DateTime`; o gerador usa o tipo CLR para escolher o parser, e `DateTime` segue outro caminho. Aceitar ambos na escrita não comprova preservação do fuso na leitura.
- **Precisão vem do formato fiscal.** Os helpers de `decimal` examinados escrevem exatamente 2, 3, 4, 6 ou 10 casas com cultura invariável. Não introduzir conversões para `double` ou formatação manual de números no modelo sem necessidade comprovada.
- **Código XML do enum é metadado.** O gerador cria mapeamentos de `DFeEnum`; o helper genérico isolado usa `ToString()`. Não concluir o comportamento de enums olhando somente esse helper. Testar códigos como `03` e conferir aliases: o emissor consultado escreve casos de switch sem deduplicar códigos.
- **Min pode modificar a saída.** `FormatValue_Int` e `StrNumberFill` preenchem zeros até o mínimo; `StrNumber` remove caracteres não numéricos. Não aplicar este último a um identificador que passou a permitir letras.
- **Metadados não substituem validação XSD.** No exemplo executado, uma string com `Max = 3` permaneceu com sete caracteres. Campos obrigatórios podem gerar tags vazias e parsers podem retornar valores padrão para entrada inválida. `GetXml`/`Load` bem-sucedidos não validam o documento fiscal.
- **Zero opcional pode ser dado real.** `decimal?` com `NaoObrigatoria` diferencia `null` de `0.00`; `MaiorQueZero` omite o zero. Escolher conforme o contrato, sem recuperar indiscriminadamente o zero como sentinela do legado.
- **Parent não liga automaticamente toda a árvore.** Sempre que `ShouldSerialize*` de uma classe filha depender de estado da raiz ou de um ancestral (versão, ambiente, data de corte etc.), herdar de `DFeParentItem<TFilho, TPai>` (ou usar `DFeParentCollection<TItem, TPai>` para coleções) em vez de criar propriedades `[DFeIgnore]` duplicadas nas classes filhas. `DFeParentCollection` propaga `Parent` nos itens adicionados a ela, mas grupos singulares e subárvores em múltiplos níveis precisam vincular `Parent` no construtor, nos setters e em `OnParentChanged()` para funcionar tanto na leitura XML quanto em object initializers construídos de baixo para cima:

```csharp
public sealed partial class GrupoIntermediario : DFeParentItem<GrupoIntermediario, InfRaiz>
{
    private SubGrupo subGrupo = null!;
    private DFeParentCollection<ItemFilho, InfRaiz> itens = null!;

    public GrupoIntermediario()
    {
        SubGrupo = new SubGrupo();
        Itens = new DFeParentCollection<ItemFilho, InfRaiz>();
    }

    [DFeElement("subGrupo", Ocorrencia = Ocorrencia.Obrigatoria)]
    public SubGrupo SubGrupo
    {
        get => subGrupo;
        set
        {
            if (subGrupo == value) return;
            subGrupo = value;
            if (subGrupo != null && subGrupo.Parent != Parent)
                subGrupo.Parent = Parent;
        }
    }

    [DFeCollection("item")]
    public DFeParentCollection<ItemFilho, InfRaiz> Itens
    {
        get => itens;
        set
        {
            if (itens == value) return;
            itens = value;
            if (itens != null && itens.Parent != Parent)
                itens.Parent = Parent;
        }
    }

    protected override void OnParentChanged()
    {
        if (subGrupo != null && subGrupo.Parent != Parent)
            subGrupo.Parent = Parent;
        if (itens != null && itens.Parent != Parent)
            itens.Parent = Parent;
    }
}

public sealed partial class SubGrupo : DFeParentItem<SubGrupo, InfRaiz>
{
    [DFeElement(TipoCampo.Str, "campoNovo")]
    public string? CampoNovo { get; set; }

    internal bool ShouldSerializeCampoNovo() => Parent?.UsarLayoutNovo ?? false;
}
```

- **Assinatura exige os dados atuais.** O Core fornece `DFeSignDocument`, `DFeSignInfoElement` e XMLDSig. Um `SignatureValue` preenchido não prova validade após mutações. Validar o XML atual e o protocolo correspondente; a propriedade `Xml` armazenada pode anteceder uma alteração ainda não serializada.

## Usar a experiência da NF-e sem congelá-la

Na NF-e, a auditoria de `SchemaCoverageTests`, em `CoreIntegrationTests.cs`, percorre XSDs compilados e o assembly real. Ela verificou nomes, atributos, alternativas, coleções, códigos, ordem e filtros por versão. O teste de IPI com ISSQN revelou um erro que os exemplos básicos não exercitavam.

Reutilizar a abordagem para outro documento, adaptando os schemas, assinaturas e condições de negócio. Não copiar contagens, regras de ICMS ou versões da NF-e para CT-e, MDF-e ou NFS-e. Uma comparação de grupos antigos isolados também não demonstra cobertura de uma versão que o legado não implementou.
