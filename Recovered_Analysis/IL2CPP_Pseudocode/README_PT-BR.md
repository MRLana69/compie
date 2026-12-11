# Pseudocódigo nativo IL2CPP — `ChallengeManager`

## Resultado da auditoria

Esta pasta contém uma tentativa de recuperar parte da lógica nativa a partir do APK Unity. Foram analisados 133 alvos da classe `SYBO.Subway.Meta.ChallengeManager`, usando os RVAs do manifesto do Il2CppDumper e o binário `android_decoded/lib/arm64-v8a/libil2cpp.so` no Ghidra 12.2.

Na passagem final, feita em ordem reversa para reduzir a absorção de métodos adjacentes pelo mesmo corpo de função, **129 de 133** inícios de método coincidiram exatamente com o RVA do manifesto e foram decompilados. Não houve falhas reportadas pelo decompilador para esses corpos. **Quatro alvos continuam sem limite de função confiável**; eles estão explicitamente marcados como `BOUNDARY UNRESOLVED` no arquivo C-like e listados em `ChallengeManager_unresolved.tsv`.

Os métodos importantes de progresso, pontuação, recompensa e construção de desafios — incluindo `UpdateLocalChallengeProgress`, `UpdateChallengeInstanceProgress`, `ScoreForRun`, `ClampStageChallenge`, `UpdateChallengeInstance`, `ClaimReward`, `BuildChallengeFromGameData` e `SetCurrentChallengeFinish` — aparecem na saída com entrada no RVA esperado. Isso valida o alinhamento de endereço desses corpos, não a equivalência funcional com o código-fonte original.

## Arquivos

- `ChallengeManager_decompiled_validated.c`: saída C-like da passagem auditada; inclui 129 corpos decompilados e quatro marcadores explícitos de limite não resolvido.
- `ChallengeManager_targets.tsv`: manifesto dos 133 métodos, RVAs e assinaturas extraídos dos metadados.
- `ChallengeManager_unresolved.tsv`: os quatro alvos que o Ghidra ainda não separou com segurança.
- `ForceAndDecompileIl2Cpp.java`: script usado para tentar forçar limites pelos RVAs e produzir a saída.
- `ghidra_reverse_analysis.log`: log da passagem final, incluindo as quatro divergências remanescentes.

## Como interpretar e limitações

A saída é **pseudocódigo aproximado de instruções ARM64**, não o código C# original. O Ghidra pode inferir incorretamente tipos, parâmetros, retornos, nomes e fluxo; os nomes de métodos e assinaturas C# foram anexados a partir do manifesto, enquanto o corpo foi reconstruído do binário. Chamadas auxiliares podem aparecer como endereços ou símbolos sem nome. A validação por RVA apenas confirma a associação da entrada do corpo com o alvo, não que cada operação ou comportamento esteja totalmente compreendido.

O escopo é uma classe e 133 alvos selecionados, não todos os aproximadamente 71.878 métodos mapeados nem todos os arquivos do APK. A biblioteca é uma build IL2CPP sem símbolos completos; referências externas permanecem sem resolução. Os stubs C# do AssetRipper/Cpp2IL não são implementação original. Nada aqui demonstra que o projeto Unity reconstruído compile ou reproduza o jogo, e esta saída não deve ser tratada como fonte compilável para Unity Build Automation.

O objetivo foi recuperar evidência adicional de lógica para inspeção e pesquisa, não prometer uma reconstrução integral do código-fonte ou um build funcional.
