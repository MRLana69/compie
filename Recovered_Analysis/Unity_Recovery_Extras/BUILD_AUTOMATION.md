# Unity Build Automation: estado e uso da reconstrução

## Pasta candidata

O AssetRipper 2.0.0 exportou um projeto Unity com estrutura de projeto em:

`assetripper_unity_project/ExportedProject/`

Essa pasta contém `ProjectSettings/ProjectVersion.txt` com Unity `2020.3.30f1`, `Packages/manifest.json`, `Assets/`, arquivos `.meta`, duas cenas em `EditorBuildSettings.asset` (`Assets/Scenes/Bootstrap.unity` e `Assets/Scenes/Main.unity`), 2.084 prefabs exportados, 6.060 assets `.asset` e 2.584 arquivos `.cs`. É a raiz que deve ser testada/fornecida ao Unity Editor ou a um pipeline de build; não a pasta pai que contém os resultados da recuperação.

## Limitação determinante: os scripts são stubs

Os arquivos C# gerados não preservam a lógica original do jogo. O código nativo IL2CPP e os metadados foram analisados pelo Il2CppDumper e pelo Cpp2IL integrado ao AssetRipper; 71.878 definições de métodos foram mapeadas. Ainda assim, no código exportado, métodos de gameplay aparecem com corpo vazio ou retorno constante/default. A exportação separada `assetripper_primary_content/` também foi inspecionada e apresenta a mesma limitação.

Por exemplo, em `ChallengeManager.cs`, métodos de consulta retornam `null`/`false` e métodos de atualização ficam vazios. Isso permite inspecionar nomes, tipos e estrutura, mas não recria o comportamento do jogo. Se Unity conseguir compilar o projeto exportado após resolver dependências, o resultado ainda não será equivalente nem funcional como o APK original.

## O build foi validado?

Não. O ambiente não tem Unity Editor nem acesso configurado a um job do Unity Build Automation, então não foi executado um build real. A árvore contém os arquivos de projeto mais importantes, mas compilação pode exigir correções de dependências, plugins nativos, pacotes/licenças e configuração Android. Não posso afirmar que o UBA aceitará o projeto sem ajustes.

## Caminho para testar no Build Automation

1. Extraia a pasta `ExportedProject/` e mantenha-a como raiz do repositório/projeto Unity.
2. Abra-a primeiro no Unity `2020.3.30f1` e verifique o Package Manager, importação de assets, plugins Android e erros de compilação.
3. Corrija dependências faltantes e configurações Android, então envie essa raiz para o pipeline UBA.
4. Trate qualquer build gerado como uma reconstrução técnica incompleta; a lógica de gameplay original ainda precisará do projeto-fonte original ou de uma reimplementação.

Para recuperar o jogo exatamente como publicado, a única fonte confiável é um backup do projeto original (código C#, Assets-fonte, cenas, prefabs, `.meta`, pacotes, configurações e integrações). O APK, mesmo com ferramentas de decompilação, não contém esses arquivos-fonte completos.