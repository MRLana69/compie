# Recuperação técnica de `unitygame.apk`

## Resumo

Foram extraídas todas as **3.361 entradas** do APK e decodificados o manifesto/recursos Android e os dois DEX. A aplicação usa Unity **2020.3.30f1** com IL2CPP. Também rodei Apktool, JADX, Il2CppDumper, UnityPy e AssetRipper. O AssetRipper reconheceu 5.999 objetos e gerou um projeto Unity extenso com cenas, prefabs, assets e configurações.

A lógica original C# **não foi restaurada**. O IL2CPP incorporou o código de gameplay em `libil2cpp.so`; os `.cs` gerados preservam nomes, tipos e assinaturas, mas os métodos de gameplay aparecem vazios ou com retornos padrão. Inspecionei `ChallengeManager.cs` tanto no projeto quanto na saída Primary Content. O projeto exportado é útil para inspeção e reconstrução, mas não é uma cópia funcional do jogo.

## Conteúdo

| Caminho | Conteúdo |
|---|---|
| `apk_raw/` | Todas as 3.361 entradas originais, sem conversão: os dois DEX, 26 bibliotecas nativas nas ABIs arm64-v8a/armeabi-v7a, Addressables, dados Unity, recursos e demais arquivos. |
| `android_decoded/` | Manifesto Android XML, recursos, smali e saída do Apktool. |
| `jadx_sources/` | Fontes Java/Kotlin aproximadas e recursos decompilados; alguns métodos Android não foram reconstruídos. |
| `il2cpp_dump/` | `dump.cs`, `il2cpp.h`, JSONs, scripts e assemblies dummy para análise estática. |
| `assetripper_unity_project/ExportedProject/` | Projeto Unity reconstruído com `Assets/`, `ProjectSettings/`, `Packages/manifest.json`, `.meta`, cenas Bootstrap/Main, prefabs e assets. É a pasta candidata para abrir/importar no Unity. |
| `assetripper_primary_content/` | Exportação adicional: 8.139 arquivos `.cs`, 106 DLLs, 3.769 modelos GLB, 1.311 PNGs e 76 OGGs. Inclui bibliotecas/fontes auxiliares; não substitui o código original. |
| `unity_assets_export/` | Conversões adicionais por UnityPy das 2.315 bundles Addressables, com texturas/sprites/TextAssets legíveis e um relatório de avisos/falhas. Os bundles originais estão preservados em `apk_raw/`. |
| `tools/` | Script para repetir a conversão UnityPy. |
| `BUILD_AUTOMATION.md` | Pasta candidata a build e limitações verificadas. |
| `APK_INVENTORY.csv`, `RECOVERED_OUTPUT_INVENTORY.csv`, `SHA256SUMS.txt` | Inventário das entradas do APK, inventário dos artefatos recuperados e hashes de verificação. |

## Identificação técnica

Identificador Android: `com.kiloo.subwaysurfers239`. O Unity é `2020.3.30f1`, o metadata IL2CPP é versão 27 e o APK contém 13 bibliotecas nativas por ABI, além de `classes.dex` e `classes2.dex`. Os dois DEX foram processados pelo JADX. O projeto AssetRipper contém 2.584 arquivos `.cs`, 2 cenas, 2.084 prefabs e 6.060 assets `.asset`; a saída adicional Primary Content contém 8.139 fontes `.cs` somando gameplay e bibliotecas.

## Limites da descompilação

O conteúdo original está preservado integralmente em `apk_raw/` e listado em `APK_INVENTORY.csv`. O AssetRipper/Cpp2IL mapeou 71.878 definições de métodos, mas não conseguiu recuperar a lógica C# original do gameplay; as fontes geradas são stubs. A conversão adicional UnityPy também tem avisos de parsing, documentados em `unity_assets_export/export_report.json`; isso não altera os bundles originais preservados.

O projeto reconstruído não foi compilado em Unity: o Unity Editor/Unity Build Automation não estava disponível neste ambiente. Consulte `BUILD_AUTOMATION.md` antes de submeter ao pipeline. Respeite as licenças e direitos dos componentes e ativos de terceiros do APK.