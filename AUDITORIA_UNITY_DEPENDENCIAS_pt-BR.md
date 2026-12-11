# Auditoria de dependências e assets — SubwaySurfMiami

**Versão-alvo configurada:** Unity `2022.3.62f3` (release oficial de 28/10/2025; [notas oficiais](https://unity.com/releases/editor/whats-new/2022.3.62f3)).  
**Escopo:** saída Unity reconstruída pelo AssetRipper a partir do APK anexado. A análise é estática; não foi executada uma abertura/compilação no Unity Editor.

## Conclusão executiva

Não encontrei referências `m_Script` quebradas nem GUIDs não resolvidos dentro das duas cenas ou dos 939 prefabs exportados. Isso é um bom sinal para a integridade de referências entre os objetos exportados. Entretanto, a pasta **não está pronta para reproduzir/construir o jogo como APK**: faltam configurações de projeto e build, o AssetRipper não conseguiu reconstruir o objeto BuildSettings, as integrações Android de anúncios e cobrança não estão entregues como dependências Unity, e o código IL2CPP recuperado não contém a lógica original completa.

## Achados e severidade

### Alto — configuração de build e do Player ausente

Não foram exportados `ProjectSettings/EditorBuildSettings.asset` nem `ProjectSettings/ProjectSettings.asset`; o AssetRipper registrou falha ao ler o objeto `BuildSettings`. As cenas reconstruídas são `Assets/Scenes/level0.unity` e `Assets/Scenes/level1.unity`, mas não há lista confirmada de cenas de build nem configuração de Player/Android. O projeto pode abrir, porém o build pode não incluir nenhuma cena e as configurações do APK original não são garantidas. Será necessário configurar Player Settings e incluir a(s) cena(s) correta(s) em Build Settings, verificando a ordem e o fluxo de inicialização.

### Alto — SDKs Android de anúncios e cobrança não estão reintegrados

O APK original declara Google Play Billing `5.1.0`, `ProxyBillingActivity` e atividades de Unity Ads. Já o projeto reconstruído não contém `.aar`, `.jar` ou `.so` de plugins de terceiros em `Assets/Plugins`; só foram encontrados `UnityEngine.UI.dll` e `System.Runtime.CompilerServices.Unsafe.dll`. `Packages/manifest.json` contém módulos Unity integrados, sem pacote explícito de Unity Ads ou In-App Purchasing. Assim, anúncios e compras provavelmente não funcionarão num APK recompilado sem recuperar/reinstalar as integrações compatíveis. Os arquivos Android/DEX originais continuam preservados na árvore `apktool_decoded/` e na decompilação JADX, mas isso não os conecta automaticamente ao projeto Unity.

### Alto — lógica original do jogo não foi recuperada integralmente

O jogo é IL2CPP. Os `.cs` exportados contêm sobretudo tipos, campos e assinaturas; muitos corpos de métodos são vazios ou valores padrão. A reconstrução de cenas/assets não equivale a recuperar o comportamento executável do jogo. Portanto, não se deve tratar este pacote como fonte suficiente para reconstruir um APK funcional idêntico.

### Médio — Cubemaps/reflexos faltando

A auditoria encontrou cinco referências ao GUID placeholder `0000000deadbeef15deadf00d0000000`, todas no slot `_Cube` de materiais: `1.105_Miami_environment_glass.mat`, `1.105_Miami_environment_metal.mat`, `1.105_Miami_train.mat`, `1.105_Miami_train_glass.mat` e `board_zurich_tex_mat_metal.mat`. A pasta `Assets/Cubemap` não foi exportada; o log do AssetRipper registra falhas de leitura em três objetos Cubemap. O impacto provável é visual — reflexos ausentes ou materiais diferentes —, não scripts faltando nas cenas. A referência placeholder não permite provar qual fonte/cubemap original deveria ocupar cada slot.

### Baixo a médio — 318 arquivos C# sem `.meta`

Há 4.845 arquivos de asset e 4.527 `.meta`; os 318 companions ausentes correspondem todos a arquivos `.cs`. Nenhum GUID de script das cenas/prefabs ficou não resolvido e não há GUIDs `.meta` duplicados. O Unity pode gerar os `.meta` faltantes na importação, mas atribuirá GUIDs novos; isso reduz a preservação de identidade e merece inspeção se alguma referência de script aparecer como `Missing` no Editor.

### Baixo — `packages-lock.json` não incluído

Existe `Packages/manifest.json`, com módulos Unity integrados, mas não `Packages/packages-lock.json`. Em geral, o Package Manager regenera o lock file ao resolver o manifest. Confirme a resolução de pacotes ao abrir o projeto; a ausência do lock file não foi identificada como referência de asset quebrada.

## Verificações quantitativas

- 2 cenas e 939 prefabs exportados.
- 18.146 referências `m_Script` analisadas e resolvidas; zero referências de script não resolvidas.
- 28.689 GUIDs associados a `.meta` locais e 107 referências a GUIDs built-in Unity; 5 referências não resolvidas, todas concentradas no único placeholder de Cubemap acima.
- Zero GUIDs `.meta` duplicados.
- 318 arquivos sem `.meta`, todos `.cs`.
- `Assets/Plugins` tem duas DLLs; nenhuma AAR/JAR/SO de plugin foi exportada.

Os índices auditáveis estão em `unity_assets/audit/audit.json`, `missing_guid_references.csv` e `assets_missing_meta.csv`. O script reproduzível está em `tools/audit_unity_project.py`. Os logs do AssetRipper e do Apktool permanecem no pacote.

## Próximos passos recomendados

1. Abrir uma cópia do projeto com exatamente Unity `2022.3.62f3`, deixar o Editor migrar assets e revisar todos os erros/avisos do Console.
2. Definir `ProjectSettings.asset` e Build Settings e confirmar quais cenas fazem parte do fluxo correto — não presuma a ordem apenas pelos nomes.
3. Recuperar ou substituir os Cubemaps dos cinco materiais, ou aceitar/refazer os reflexos.
4. Recuperar versões compatíveis dos SDKs Google Play Billing e Unity Ads, validando manifestos e dependências Android.
5. Não gerar/republicar APK de produção até validar scripts, integrações e comportamento; os métodos originais IL2CPP não estão integralmente presentes nesta reconstrução.
