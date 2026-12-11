# Ferramentas e métodos usados

| Ferramenta | Uso | Versão/resultado |
|---|---|---|
| Python `zipfile` | Inventário, CRC e extração integral para `apk_raw/` | 3.361 entradas, todas extraídas; sem falhas de CRC |
| Apktool | Manifesto e recursos Android | 2.7.0, saída em `android_decoded/` |
| JADX | Decompilação dos dois DEX | 1.5.7; 14.789 fontes e 3.490 recursos na saída; alguns métodos Android não foram reconstruídos |
| Il2CppDumper | Tipos, assinaturas, strings, JSON e assemblies dummy de `libil2cpp.so` arm64 + metadata | 6.7.46; avisou sobre possível proteção, mas gerou os arquivos |
| UnityPy | Conversão legível de 2.315 bundles Addressables | 1.25.4; detalhes e erros em `unity_assets_export/export_report.json` |
| AssetRipper | Importação Unity/IL2CPP, exportação de projeto e Primary Content | 2.0.0; Unity 2020.3.30f1, metadata 27.1, 5.999 objetos reconhecidos e 71.878 definições de métodos mapeadas |

A árvore `assetripper_unity_project/ExportedProject/` tem cerca de 28.768 arquivos: cenas, prefabs, assets serializados, configurações e 2.584 `.cs`. A saída `assetripper_primary_content/` tem 18.275 arquivos: 8.139 `.cs`, 106 `.dll`, 3.769 `.glb`, 1.311 `.png` e 76 `.ogg`. Os scripts de gameplay foram inspecionados; as assinaturas estão presentes, mas os métodos são stubs vazios ou retornos padrão, não implementações originais.

`APK_INVENTORY.csv` cataloga cada entrada do APK. `RECOVERED_OUTPUT_INVENTORY.csv` cataloga todos os artefatos gerados com tamanhos. `SHA256SUMS.txt` registra hashes do APK de entrada, DEX, bibliotecas nativas, `dump.cs` e manifesto. O UnityPy registrou erros/avisos de parsing de objetos específicos; os bundles binários originais foram preservados.