/* Ghidra 12.2 native IL2CPP pseudocode: 129 of 133 target entries validated by RVA. */
/* Not original C# source. Four unresolved boundaries are explicitly marked. Android arm64-v8a libil2cpp.so; RVAs from Il2CppDumper metadata. */

/* .cctor @ 00d506dc */
/* C# metadata: private static void .cctor() { } */

void IL2CPP__cctor_00d506dc(undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *in_x9;
  long unaff_x20;
  
  FUN_0114af3c(param_2,param_3,*param_1,*in_x9);
  if (unaff_x20 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_00c15060();
  return;
}



/* GetChallengeFromLastSeenPopup @ 00d50670 */
/* C# metadata: private ChallengeInstanceData GetChallengeFromLastSeenPopup() { } */

void IL2CPP_GetChallengeFromLastSeenPopup_00d50670(undefined8 param_1)

{
  long lVar1;
  undefined8 uVar2;
  long unaff_x20;
  
  if ((*(byte *)(unaff_x20 + 0xeb9) & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ceec08);
    thunk_FUN_00a52b84(PTR_DAT_02ca58e8);
    thunk_FUN_00a52b84(PTR_DAT_02cd2e48);
    *(undefined1 *)(unaff_x20 + 0xeb9) = 1;
  }
  lVar1 = FUN_00c77728(0);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca58e8);
  FUN_0114af3c(uVar2,param_1,*(undefined8 *)PTR_DAT_02cd2e48,*(undefined8 *)PTR_DAT_02ceec08);
  if (lVar1 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_00c15060(lVar1,uVar2,0);
  return;
}



/* GetNextChallengeToShow @ 00d501b8 */
/* C# metadata: public ChallengeInstanceData GetNextChallengeToShow() { } */

void IL2CPP_GetNextChallengeToShow_00d501b8(void)

{
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* FindBoardReward @ 00d4fce0 */
/* C# metadata: public RewardItemData FindBoardReward(BoardUpgradeIdentifier boardUpgrade, out ChallengeInstanceData rewardChallenge) { } */

void IL2CPP_FindBoardReward_00d4fce0(long param_1)

{
  uint uVar1;
  undefined *puVar2;
  undefined *puVar3;
  long lVar4;
  long *plVar5;
  long lVar6;
  ulong uVar7;
  undefined8 uVar8;
  long lVar9;
  undefined8 uVar10;
  uint uVar11;
  
  if ((DAT_02eb3eb2 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ce5d60);
    thunk_FUN_00a52b84(PTR_DAT_02ce2328);
    DAT_02eb3eb2 = 1;
  }
  FUN_00c43900(param_1,0);
  lVar4 = FUN_00c7a7f0(0);
  if (lVar4 != 0) {
    uVar8 = *(undefined8 *)(lVar4 + 0x78);
    plVar5 = *(long **)(param_1 + 0xa8);
    *(undefined8 *)(param_1 + 0xd0) = uVar8;
    if (plVar5 != (long *)0x0) {
      (**(code **)(*plVar5 + 0x178))(plVar5,uVar8,*(undefined8 *)(*plVar5 + 0x180));
      if (*(long *)(param_1 + 0xa8) != 0) {
        FUN_00e445f0(*(long *)(param_1 + 0xa8),1,0);
        if (*(long *)(param_1 + 0xc0) != 0) {
          lVar4 = *(long *)(*(long *)(param_1 + 0xc0) + 0x48);
          uVar8 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ce2328);
          FUN_013e6d24(uVar8,param_1,*(undefined8 *)PTR_DAT_02ce5d60,0);
          if (lVar4 != 0) {
            FUN_013e701c(lVar4,uVar8,0);
            if ((DAT_02eb3eb3 & 1) == 0) {
              thunk_FUN_00a52b84(PTR_DAT_02ce7528);
              thunk_FUN_00a52b84(PTR_DAT_02cda770);
              DAT_02eb3eb3 = 1;
            }
            puVar3 = PTR_DAT_02ce7528;
            puVar2 = PTR_DAT_02cda770;
            if (*(long *)(param_1 + 0xd0) != 0) {
              lVar4 = *(long *)(param_1 + 0xb8);
              if (lVar4 == 0) {
LAB_00d4ff1c:
                    /* WARNING: Subroutine does not return */
                FUN_00ab05f0();
              }
              uVar1 = *(uint *)(lVar4 + 0x18);
              if (0 < (int)uVar1) {
                uVar11 = 0;
                do {
                  if (uVar1 <= uVar11) {
                    uVar8 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
                    FUN_00ab05bc(uVar8,0);
                  }
                  lVar9 = *(long *)(lVar4 + (long)(int)uVar11 * 8 + 0x20);
                  if ((lVar9 == 0) || (*(long *)(param_1 + 0xd0) == 0)) goto LAB_00d4ff1c;
                  if (*(int *)(lVar9 + 0x10) == *(int *)(*(long *)(param_1 + 0xd0) + 0x78)) {
                    lVar6 = FUN_00c7a7f0(0);
                    if ((*(long *)(param_1 + 0xd0) == 0) || (lVar6 == 0)) goto LAB_00d4ff1c;
                    lVar6 = FUN_00e4403c(lVar6,*(undefined8 *)(*(long *)(param_1 + 0xd0) + 0x10),0);
                    if (*(char *)(lVar9 + 0x14) != '\0') {
                      if (lVar6 == 0) goto LAB_00d4ff1c;
                      uVar7 = FUN_01c2135c(*(undefined8 *)(lVar6 + 0x90),0);
                      if ((uVar7 & 1) != 0) {
                        return;
                      }
                    }
                    uVar8 = *(undefined8 *)(lVar9 + 0x18);
                    uVar10 = *(undefined8 *)(param_1 + 0xb0);
                    if (((*(byte *)(*(long *)puVar2 + 0x133) >> 2 & 1) != 0) &&
                       (*(int *)(*(long *)puVar2 + 0xe0) == 0)) {
                      thunk_FUN_00a4b314();
                    }
                    plVar5 = (long *)FUN_0132e44c(uVar8,uVar10,*(undefined8 *)puVar3);
                    if (plVar5 == (long *)0x0) goto LAB_00d4ff1c;
                    (**(code **)(*plVar5 + 0x178))(plVar5,lVar6,*(undefined8 *)(*plVar5 + 0x180));
                  }
                  uVar1 = *(uint *)(lVar4 + 0x18);
                  uVar11 = uVar11 + 1;
                } while ((int)uVar11 < (int)uVar1);
              }
            }
            return;
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* IsChallengeRewardBoard @ 00d4fc4c */
/* C# metadata: public bool IsChallengeRewardBoard(string boardId, string upgradeId, out ChallengeInstanceData challengeInstance) { } */

void IL2CPP_IsChallengeRewardBoard_00d4fc4c(void)

{
  long unaff_x20;
  
  FUN_0170af50();
  if (unaff_x20 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01f7e93c();
  return;
}



/* FindCharacterReward @ 00d4f774 */
/* C# metadata: private RewardItemData FindCharacterReward(CharacterOutfitIdentifier characterOutfit, out ChallengeInstanceData rewardChallenge) { } */

void IL2CPP_FindCharacterReward_00d4f774(long param_1)

{
  undefined *puVar1;
  undefined8 uVar2;
  long *plVar3;
  long unaff_x19;
  undefined8 uVar4;
  
  (**(code **)(param_1 + 0x1b8))();
  puVar1 = PTR_DAT_02cc7808;
  uVar4 = *(undefined8 *)(unaff_x19 + 0x38);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cc7808);
  FUN_0114af3c();
  plVar3 = (long *)FUN_017978d8(uVar4,uVar2,0);
  if (plVar3 != (long *)0x0) {
    if (*plVar3 != *(long *)puVar1) goto LAB_00d4f848;
  }
  *(long **)(unaff_x19 + 0x38) = plVar3;
  puVar1 = PTR_DAT_02ca4020;
  uVar4 = *(undefined8 *)(unaff_x19 + 0x40);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50();
  plVar3 = (long *)FUN_017978d8(uVar4,uVar2,0);
  if (plVar3 != (long *)0x0) {
    if (*plVar3 != *(long *)puVar1) {
LAB_00d4f848:
                    /* WARNING: Subroutine does not return */
      FUN_00ab08e0();
    }
  }
  *(long **)(unaff_x19 + 0x40) = plVar3;
  return;
}



/* IsChallengeRewardCharacter @ 00d4f6e0 */
/* C# metadata: public bool IsChallengeRewardCharacter(string characterId, string outfit, out ChallengeInstanceData challengeInstance) { } */

void IL2CPP_IsChallengeRewardCharacter_00d4f6e0(long param_1)

{
  undefined *puVar1;
  long lVar2;
  undefined8 uVar3;
  long *plVar4;
  long lVar5;
  long *unaff_x19;
  long unaff_x20;
  
  thunk_FUN_00a52b84(*(undefined8 *)(param_1 + 0x20));
  thunk_FUN_00a52b84(PTR_DAT_02c98b30);
  thunk_FUN_00a52b84(PTR_DAT_02cd4be8);
  thunk_FUN_00a52b84(PTR_DAT_02cf27e0);
  *(undefined1 *)(unaff_x20 + 0xea9) = 1;
  if (unaff_x19[0xb] == 0) {
    lVar2 = FUN_00c8da64(0);
    puVar1 = PTR_DAT_02c98b30;
    lVar5 = *(long *)PTR_DAT_02c98b30;
    if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
      thunk_FUN_00a4b314(lVar5);
    }
    if (lVar2 == 0) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    lVar2 = FUN_00e33d48(lVar2,**(undefined8 **)(*(long *)puVar1 + 0xb8),0);
    unaff_x19[0xb] = lVar2;
  }
  (**(code **)(*unaff_x19 + 0x1b8))();
  puVar1 = PTR_DAT_02cc7808;
  lVar2 = unaff_x19[7];
  uVar3 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cc7808);
  FUN_0114af3c();
  plVar4 = (long *)FUN_017978d8(lVar2,uVar3,0);
  if (plVar4 != (long *)0x0) {
    if (*plVar4 != *(long *)puVar1) goto LAB_00d4f848;
  }
  unaff_x19[7] = (long)plVar4;
  puVar1 = PTR_DAT_02ca4020;
  lVar2 = unaff_x19[8];
  uVar3 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50();
  plVar4 = (long *)FUN_017978d8(lVar2,uVar3,0);
  if (plVar4 != (long *)0x0) {
    if (*plVar4 != *(long *)puVar1) {
LAB_00d4f848:
                    /* WARNING: Subroutine does not return */
      FUN_00ab08e0();
    }
  }
  unaff_x19[8] = (long)plVar4;
  return;
}



/* IncreaseChallengeGroup @ 00d4f3e8 */
/* C# metadata: public bool IncreaseChallengeGroup(ChallengeInstanceData instanceData) { } */

void IL2CPP_IncreaseChallengeGroup_00d4f3e8(void)

{
  long lVar1;
  long unaff_x19;
  double dVar2;
  float fVar3;
  double dVar4;
  undefined8 uStack0000000000000018;
  
  uStack0000000000000018 = FUN_01bad03c();
  dVar2 = (double)FUN_0173b0d0(&uStack0000000000000018,0);
  lVar1 = FUN_00b5b184(0);
  if (((lVar1 != 0) && (lVar1 = FUN_00b5b1f4(lVar1,0), lVar1 != 0)) &&
     (*(long *)(unaff_x19 + 0x98) != 0)) {
    fVar3 = *(float *)(lVar1 + 0x28);
    lVar1 = FUN_013f84a8(*(long *)(unaff_x19 + 0x98),0);
    if (lVar1 != 0) {
      dVar4 = (double)fVar3;
      FUN_013fdf10(lVar1,dVar2 <= dVar4,0);
      if (*(long *)(unaff_x19 + 0xa0) != 0) {
        FUN_013fdf10(*(long *)(unaff_x19 + 0xa0),dVar2 <= dVar4,0);
        if (dVar2 <= dVar4) {
          if (*(long *)(unaff_x19 + 0x98) == 0) goto LAB_00d4f4b0;
          FUN_00de9fa0();
        }
        return;
      }
    }
  }
LAB_00d4f4b0:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* MarkAdTierAsSeen @ 00d4f33c */
/* C# metadata: public void MarkAdTierAsSeen(ChallengeInstanceData instanceData) { } */

void IL2CPP_MarkAdTierAsSeen_00d4f33c(long param_1)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  long lVar5;
  undefined8 uVar6;
  long unaff_x19;
  long unaff_x29;
  double dVar7;
  float fVar8;
  double dVar9;
  undefined8 uStack0000000000000008;
  undefined8 uStack0000000000000010;
  undefined8 uStack0000000000000018;
  
  if (param_1 != 0) {
    *(undefined8 *)(unaff_x29 + -0x18) = *(undefined8 *)(param_1 + 0x18);
    uVar1 = FUN_01bac348(unaff_x29 + -0x18,0);
    uVar2 = FUN_01bac0ec(unaff_x29 + -0x18,0);
    uVar3 = FUN_01babf84(unaff_x29 + -0x18,0);
    uStack0000000000000008 = 0;
    FUN_01baa1f4(&uStack0000000000000008,uVar1,uVar2,uVar3,0);
    uStack0000000000000010 = uStack0000000000000008;
    uVar4 = FUN_01bab138(0x3ff0000000000000,&uStack0000000000000010,0);
    lVar5 = FUN_00c8a03c(0);
    if (lVar5 != 0) {
      uVar6 = FUN_00c37754(lVar5,0);
      lVar5 = *(long *)PTR_DAT_02c94b60;
      if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
        thunk_FUN_00a4b314(lVar5);
      }
      uStack0000000000000018 = FUN_01bad03c(uVar4,uVar6,0);
      dVar7 = (double)FUN_0173b0d0(&uStack0000000000000018,0);
      lVar5 = FUN_00b5b184(0);
      if (((lVar5 != 0) && (lVar5 = FUN_00b5b1f4(lVar5,0), lVar5 != 0)) &&
         (*(long *)(unaff_x19 + 0x98) != 0)) {
        fVar8 = *(float *)(lVar5 + 0x28);
        lVar5 = FUN_013f84a8(*(long *)(unaff_x19 + 0x98),0);
        if (lVar5 != 0) {
          dVar9 = (double)fVar8;
          FUN_013fdf10(lVar5,dVar7 <= dVar9,0);
          if (*(long *)(unaff_x19 + 0xa0) != 0) {
            FUN_013fdf10(*(long *)(unaff_x19 + 0xa0),dVar7 <= dVar9,0);
            if (dVar7 <= dVar9) {
              if (*(long *)(unaff_x19 + 0x98) == 0) goto LAB_00d4f4b0;
              FUN_00de9fa0(*(long *)(unaff_x19 + 0x98),uVar4,1,0,1,0,0);
            }
            return;
          }
        }
      }
    }
  }
LAB_00d4f4b0:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* IsProductValidForBundle @ 00d4f280 */
/* C# metadata: private bool IsProductValidForBundle(string value) { } */

void IL2CPP_IsProductValidForBundle_00d4f280(long param_1)

{
  int iVar1;
  int iVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  long lVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  double dVar9;
  float fVar10;
  double dVar11;
  undefined8 uStack0000000000000008;
  undefined8 uStack0000000000000010;
  undefined8 uStack0000000000000018;
  undefined8 uStack0000000000000038;
  
  if ((DAT_02eb3ea7 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02c94b60);
    DAT_02eb3ea7 = 1;
  }
  uStack0000000000000038 = 0;
  uStack0000000000000010 = 0;
  uStack0000000000000018 = 0;
  lVar6 = FUN_00c77728(0);
  if (((lVar6 != 0) && (*(long *)(lVar6 + 0x88) != 0)) &&
     (lVar6 = *(long *)(*(long *)(lVar6 + 0x88) + 0xa0), lVar6 != 0)) {
    iVar1 = *(int *)(lVar6 + 0x48);
    lVar6 = FUN_00c8da64(0);
    if (lVar6 != 0) {
      iVar2 = FUN_00e36c84(lVar6,0);
      if (*(long *)(param_1 + 0xa8) != 0) {
        FUN_013fdf10(*(long *)(param_1 + 0xa8),iVar1 < iVar2,0);
        if (iVar2 <= iVar1) {
          return;
        }
        lVar6 = FUN_00c77728(0);
        if (((lVar6 != 0) && (*(long *)(lVar6 + 0x88) != 0)) &&
           ((lVar6 = *(long *)(*(long *)(lVar6 + 0x88) + 0xa0), lVar6 != 0 &&
            (lVar6 = *(long *)(lVar6 + 0x38), lVar6 != 0)))) {
          uStack0000000000000038 = *(undefined8 *)(lVar6 + 0x18);
          uVar3 = FUN_01bac348(&uStack0000000000000038,0);
          uVar4 = FUN_01bac0ec(&uStack0000000000000038,0);
          uVar5 = FUN_01babf84(&uStack0000000000000038,0);
          uStack0000000000000008 = 0;
          FUN_01baa1f4(&uStack0000000000000008,uVar3,uVar4,uVar5,0);
          uStack0000000000000010 = uStack0000000000000008;
          uVar7 = FUN_01bab138(0x3ff0000000000000,&uStack0000000000000010,0);
          lVar6 = FUN_00c8a03c(0);
          if (lVar6 != 0) {
            uVar8 = FUN_00c37754(lVar6,0);
            lVar6 = *(long *)PTR_DAT_02c94b60;
            if (((*(byte *)(lVar6 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar6 + 0xe0) == 0)) {
              thunk_FUN_00a4b314(lVar6);
            }
            uStack0000000000000018 = FUN_01bad03c(uVar7,uVar8,0);
            dVar9 = (double)FUN_0173b0d0(&uStack0000000000000018,0);
            lVar6 = FUN_00b5b184(0);
            if (((lVar6 != 0) && (lVar6 = FUN_00b5b1f4(lVar6,0), lVar6 != 0)) &&
               (*(long *)(param_1 + 0x98) != 0)) {
              fVar10 = *(float *)(lVar6 + 0x28);
              lVar6 = FUN_013f84a8(*(long *)(param_1 + 0x98),0);
              if (lVar6 != 0) {
                dVar11 = (double)fVar10;
                FUN_013fdf10(lVar6,dVar9 <= dVar11,0);
                if (*(long *)(param_1 + 0xa0) != 0) {
                  FUN_013fdf10(*(long *)(param_1 + 0xa0),dVar9 <= dVar11,0);
                  if (dVar9 <= dVar11) {
                    if (*(long *)(param_1 + 0x98) == 0) goto LAB_00d4f4b0;
                    FUN_00de9fa0(*(long *)(param_1 + 0x98),uVar7,1,0,1,0,0);
                  }
                  return;
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00d4f4b0:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetActiveBundleId @ 00d4f1b8 */
/* C# metadata: public string GetActiveBundleId() { } */

void IL2CPP_GetActiveBundleId_00d4f1b8(undefined8 param_1,undefined8 param_2)

{
  long lVar1;
  
  FUN_00d71a70(param_1,param_2,0);
  if ((DAT_02eb3ead & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02c924c8);
    DAT_02eb3ead = 1;
  }
  lVar1 = FUN_00c77728(0);
  if (((lVar1 == 0) || (*(long *)(lVar1 + 0x88) == 0)) ||
     (lVar1 = *(long *)(*(long *)(lVar1 + 0x88) + 0xb0), lVar1 == 0)) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  if (*(char *)(lVar1 + 0x40) == '\0') {
    return;
  }
  FUN_00d4f9d4(param_1,*(undefined8 *)PTR_DAT_02c924c8);
  return;
}



/* GetRequiredEliteScore @ 00d4f190 */
/* C# metadata: public int GetRequiredEliteScore(ChallengeInstanceData instanceData) { } */

void IL2CPP_GetRequiredEliteScore_00d4f190(void)

{
  undefined1 in_w8;
  long unaff_x19;
  
  *(undefined1 *)(unaff_x19 + 0xb0) = in_w8;
  return;
}



/* GetEliteChallengeEligibility @ 00d4f16c */
/* C# metadata: private EliteChallengeStatus GetEliteChallengeEligibility(ChallengeInstanceData instanceData) { } */

undefined1  [16] IL2CPP_GetEliteChallengeEligibility_00d4f16c(ulong param_1)

{
  byte bVar1;
  long lVar2;
  undefined1 auVar3 [16];
  
  lVar2 = FUN_00c8da64(0);
  if (lVar2 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  bVar1 = FUN_00e36d40(lVar2,0);
  *(byte *)(param_1 + 0xb0) = bVar1 & 1;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = param_1;
  return auVar3;
}



/* GetEliteChallengeStatus @ 00d4f134 */
/* C# metadata: public EliteChallengeStatus GetEliteChallengeStatus(ChallengeInstanceData instanceData) { } */

void IL2CPP_GetEliteChallengeStatus_00d4f134(void)

{
  long unaff_x20;
  
  FUN_0170af50();
  if (unaff_x20 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_00d6fdec();
  FUN_00c33750();
  return;
}



/* TryUnlockEliteReward @ 00d4efe8 */
/* C# metadata: public void TryUnlockEliteReward(ChallengeInstanceData instanceData) { } */

void IL2CPP_TryUnlockEliteReward_00d4efe8(void)

{
  long lVar1;
  undefined8 uVar2;
  long unaff_x20;
  
  thunk_FUN_00a52b84(PTR_DAT_02ccce00);
  thunk_FUN_00a52b84(PTR_DAT_02c9cbd8);
  *(undefined1 *)(unaff_x20 + 0xea5) = 1;
  lVar1 = FUN_015e590c(*(undefined8 *)PTR_DAT_02c9cbd8);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50();
  if (lVar1 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01f7de24(lVar1,uVar2,0);
  return;
}



/* JoinEliteChallenges @ 00d4ef14 */
/* C# metadata: public void JoinEliteChallenges(ChallengeInstanceData instanceData) { } */

undefined8 IL2CPP_JoinEliteChallenges_00d4ef14(ulong param_1)

{
  undefined *puVar1;
  ulong uVar2;
  long unaff_x19;
  long unaff_x20;
  undefined8 uVar3;
  
  if ((param_1 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ccb448);
    thunk_FUN_00a52b84(PTR_DAT_02cda770);
    *(undefined1 *)(unaff_x20 + 0xea4) = 1;
  }
  puVar1 = PTR_DAT_02cda770;
  uVar3 = *(undefined8 *)(unaff_x19 + 0x28);
  if (((*(byte *)(*(long *)PTR_DAT_02cda770 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02cda770 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  uVar2 = FUN_01691f48(uVar3,0,0);
  if ((uVar2 & 1) == 0) {
    uVar3 = *(undefined8 *)(unaff_x19 + 0x28);
  }
  else {
    if (((*(byte *)(*(long *)puVar1 + 0x133) >> 2 & 1) != 0) &&
       (*(int *)(*(long *)puVar1 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
    }
    uVar3 = FUN_0132df90(*(undefined8 *)PTR_DAT_02ccb448);
    *(undefined8 *)(unaff_x19 + 0x28) = uVar3;
  }
  return uVar3;
}



/* IsChallengeItem @ 00d4ed58 */
/* C# metadata: public bool IsChallengeItem(IItemData itemData, out ChallengeInstanceData instanceData) { } */

void IL2CPP_IsChallengeItem_00d4ed58(undefined8 param_1)

{
  undefined8 uVar1;
  long unaff_x19;
  long *unaff_x22;
  undefined4 uVar2;
  undefined4 uVar3;
  
  FUN_0193be98();
  *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 8) = param_1;
  uVar1 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb4a78);
  FUN_0193e858();
  uVar2 = *(undefined4 *)(unaff_x19 + 0x18);
  uVar3 = *(undefined4 *)(unaff_x19 + 0x1c);
  if (((*(byte *)(*(long *)PTR_DAT_02caec28 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02caec28 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  FUN_01c05400(uVar3,uVar2,DAT_0223e0f0,param_1,uVar1,10,1,1,0);
  return;
}



/* IsChallengeItem @ 00d4ed30 */
/* C# metadata: public bool IsChallengeItem(IItemData itemData) { } */

void IL2CPP_IsChallengeItem_00d4ed30(undefined8 *param_1,long param_2)

{
  undefined8 uVar1;
  long unaff_x19;
  undefined8 uVar2;
  long *unaff_x22;
  undefined4 uVar3;
  undefined4 uVar4;
  
  if (*(int *)(param_2 + 0xe0) == 0) {
    thunk_FUN_00a4b314();
    param_1 = *(undefined8 **)(*unaff_x22 + 0xb8);
  }
  uVar2 = *param_1;
  uVar1 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cd4438);
  FUN_0193be98(uVar1,uVar2,*(undefined8 *)PTR_DAT_02cce370,*(undefined8 *)PTR_DAT_02cafb00);
  *(undefined8 *)(*(long *)(*unaff_x22 + 0xb8) + 8) = uVar1;
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb4a78);
  FUN_0193e858();
  uVar3 = *(undefined4 *)(unaff_x19 + 0x18);
  uVar4 = *(undefined4 *)(unaff_x19 + 0x1c);
  if (((*(byte *)(*(long *)PTR_DAT_02caec28 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02caec28 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  FUN_01c05400(uVar4,uVar3,DAT_0223e0f0,uVar1,uVar2,10,1,1,0);
  return;
}



/* TakeProgressSnapshot @ 00d4ec7c */
/* C# metadata: public void TakeProgressSnapshot() { } */

void IL2CPP_TakeProgressSnapshot_00d4ec7c(long param_1)

{
  undefined *puVar1;
  long lVar2;
  undefined8 *puVar3;
  long lVar4;
  undefined8 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  
  if ((DAT_02eb3ea1 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cafb00);
    thunk_FUN_00a52b84(PTR_DAT_02cd4438);
    thunk_FUN_00a52b84(PTR_DAT_02ce1b50);
    thunk_FUN_00a52b84(PTR_DAT_02cb4a78);
    thunk_FUN_00a52b84(PTR_DAT_02caec28);
    thunk_FUN_00a52b84(PTR_DAT_02cae5d0);
    thunk_FUN_00a52b84(PTR_DAT_02cce370);
    thunk_FUN_00a52b84(PTR_DAT_02cc5570);
    DAT_02eb3ea1 = 1;
  }
  puVar1 = PTR_DAT_02cc5570;
  lVar2 = *(long *)PTR_DAT_02cc5570;
  if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
    lVar2 = *(long *)puVar1;
  }
  puVar3 = *(undefined8 **)(lVar2 + 0xb8);
  lVar4 = puVar3[1];
  if (lVar4 == 0) {
    if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      puVar3 = *(undefined8 **)(*(long *)puVar1 + 0xb8);
    }
    uVar5 = *puVar3;
    lVar4 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cd4438);
    FUN_0193be98(lVar4,uVar5,*(undefined8 *)PTR_DAT_02cce370,*(undefined8 *)PTR_DAT_02cafb00);
    *(long *)(*(long *)(*(long *)puVar1 + 0xb8) + 8) = lVar4;
  }
  uVar5 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb4a78);
  FUN_0193e858(uVar5,param_1,*(undefined8 *)PTR_DAT_02cae5d0,*(undefined8 *)PTR_DAT_02ce1b50);
  uVar6 = *(undefined4 *)(param_1 + 0x18);
  uVar7 = *(undefined4 *)(param_1 + 0x1c);
  if (((*(byte *)(*(long *)PTR_DAT_02caec28 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02caec28 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  FUN_01c05400(uVar7,uVar6,DAT_0223e0f0,lVar4,uVar5,10,1,1,0);
  return;
}



/* TestForOptionalMultiplier @ 00d4ec28 */
/* C# metadata: public void TestForOptionalMultiplier(RewardTierData tier) { } */

void IL2CPP_TestForOptionalMultiplier_00d4ec28(void)

{
  long lVar1;
  long unaff_x19;
  
  lVar1 = FUN_013f8468();
  if ((*(long *)(unaff_x19 + 0x30) == 0) ||
     (FUN_013e47a0(*(long *)(unaff_x19 + 0x30),0), lVar1 == 0)) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_013e4824(lVar1,0);
  return;
}



/* IsRelatedChallenge @ 00d4eab8 */
/* C# metadata: public bool IsRelatedChallenge(string challengeID, out ChallengeInstanceData parentChallenge) { } */

void IL2CPP_IsRelatedChallenge_00d4eab8(long param_1)

{
  long lVar1;
  undefined8 uVar2;
  
  if ((DAT_02eb3e9e & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ca4020);
    thunk_FUN_00a52b84(PTR_DAT_02cd7ca8);
    DAT_02eb3e9e = 1;
  }
  lVar1 = FUN_00c8db04(0);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50(uVar2,param_1,*(undefined8 *)PTR_DAT_02cd7ca8,0);
  if (lVar1 != 0) {
    func_0x00d4bcf4(lVar1,uVar2);
    if ((*(long *)(param_1 + 0x28) != 0) &&
       (lVar1 = *(long *)(*(long *)(param_1 + 0x28) + 0x48), lVar1 != 0)) {
      FUN_013e7b6c(lVar1,0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* ShowNotificationsByChallenge @ 00d4ea08 */
/* C# metadata: public bool ShowNotificationsByChallenge(ChallengeInstanceData instance) { } */

void IL2CPP_ShowNotificationsByChallenge_00d4ea08(long param_1)

{
  int iVar1;
  long lVar2;
  long unaff_x19;
  long unaff_x20;
  undefined8 uVar3;
  
  thunk_FUN_00a52b84(*(undefined8 *)(param_1 + 0x880));
  thunk_FUN_00a52b84(PTR_DAT_02c9f0e8);
  *(undefined1 *)(unaff_x20 + 0xe9f) = 1;
  lVar2 = FUN_00c8db04(0);
  if (lVar2 != 0) {
    iVar1 = func_0x00d4c2c8();
    lVar2 = *(long *)(unaff_x19 + 0x18);
    if (lVar2 != 0) {
      uVar3 = *(undefined8 *)PTR_DAT_02c9f0e8;
      if (iVar1 < 1) {
        FUN_00dc6fec(lVar2,0,iVar1);
      }
      else {
        FUN_00dc70b8(lVar2,1,iVar1,0);
        lVar2 = FUN_00c8db04(0);
        if (lVar2 == 0) goto LAB_00d4eab0;
        lVar2 = FUN_00d4c608();
        if (lVar2 != 0) {
          uVar3 = *(undefined8 *)(lVar2 + 0x78);
        }
      }
      if (*(long *)(unaff_x19 + 0x20) != 0) {
        FUN_01140bbc(*(long *)(unaff_x19 + 0x20),uVar3,*(undefined8 *)PTR_DAT_02cc5880);
        return;
      }
    }
  }
LAB_00d4eab0:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetChallengeKindActiveSetMapping @ 00d4e774 */
/* C# metadata: public List<ChallengeKindSetsMapping> GetChallengeKindActiveSetMapping(string targetCity) { } */

void IL2CPP_GetChallengeKindActiveSetMapping_00d4e774(ulong param_1,undefined8 param_2)

{
  long lVar1;
  undefined8 uVar2;
  long unaff_x20;
  
  if ((param_1 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ca4020);
    thunk_FUN_00a52b84(PTR_DAT_02ca81c0);
    *(undefined1 *)(unaff_x20 + 0xe9b) = 1;
  }
  lVar1 = FUN_00c8db04(0);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50(uVar2,param_2,*(undefined8 *)PTR_DAT_02ca81c0,0);
  if (lVar1 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  func_0x00d4bcf4(lVar1,uVar2);
  return;
}



/* RefundAccessTransaction @ 00d4e6ac */
/* C# metadata: public void RefundAccessTransaction(ChallengeInstanceData challengeInstance, Currency payout) { } */

void IL2CPP_RefundAccessTransaction_00d4e6ac(undefined8 param_1)

{
  FUN_00e5f054(param_1,0);
  FUN_00d4e1f0(param_1);
  return;
}



/* PurchaseChallengeAccess @ 00d4e4fc */
/* C# metadata: public void PurchaseChallengeAccess(ChallengeInstanceData challengeInstance, Currency payout, float durationHours) { } */

void IL2CPP_PurchaseChallengeAccess_00d4e4fc
               (undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  int iVar2;
  ulong uVar3;
  long lVar4;
  undefined8 uVar5;
  long *plVar6;
  long unaff_x19;
  undefined8 unaff_x21;
  undefined8 uVar7;
  long *unaff_x23;
  undefined8 *unaff_x24;
  undefined8 *unaff_x25;
  long *unaff_x26;
  undefined4 uStack0000000000000020;
  int in_stack_00000028;
  undefined1 uStack0000000000000030;
  undefined8 in_stack_00000040;
  
  while( true ) {
    lVar4 = FUN_0132e4d0(param_1,param_2,param_3,param_4);
    if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4e5f4 to 00d4e5f7 has its CatchHandler @ 00d4e60c */
      FUN_00ab05f0();
    }
                    /* try { // try from 00d4e508 to 00d4e513 has its CatchHandler @ 00d4e628 */
    func_0x00d4b68c(lVar4,unaff_x21);
    uVar7 = *(undefined8 *)(lVar4 + 0x28);
                    /* try { // try from 00d4e51c to 00d4e533 has its CatchHandler @ 00d4e63c */
    uVar5 = thunk_FUN_00a53c50(*unaff_x26);
    FUN_0114af3c();
                    /* try { // try from 00d4e534 to 00d4e543 has its CatchHandler @ 00d4e620 */
    plVar6 = (long *)FUN_017978d8(uVar7,uVar5,0);
    if ((plVar6 != (long *)0x0) && (*plVar6 != *unaff_x26)) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4e5fc to 00d4e5ff has its CatchHandler @ 00d4e604 */
      FUN_00ab08e0();
    }
    *(long **)(lVar4 + 0x28) = plVar6;
    if (*(long *)(unaff_x19 + 0xb0) == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4e5f8 to 00d4e5fb has its CatchHandler @ 00d4e608 */
      FUN_00ab05f0();
    }
                    /* try { // try from 00d4e568 to 00d4e56f has its CatchHandler @ 00d4e624 */
    FUN_01ff50b0(*(long *)(unaff_x19 + 0xb0),lVar4,*unaff_x25);
    uVar3 = FUN_01193fc4(&uStack0000000000000030,*unaff_x24);
    unaff_x21 = in_stack_00000040;
    iVar2 = in_stack_00000028;
    if ((uVar3 & 1) == 0) break;
    param_1 = *(undefined8 *)(unaff_x19 + 0x98);
    param_2 = *(undefined8 *)(unaff_x19 + 0xa0);
    if (((*(byte *)(*unaff_x23 + 0x133) >> 2 & 1) != 0) && (*(int *)(*unaff_x23 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
    }
    param_4 = *(undefined8 *)PTR_DAT_02cbfe90;
    param_3 = 0;
  }
  uStack0000000000000020 = 0x109;
  iVar1 = in_stack_00000028 + 1;
  in_stack_00000028 = iVar1;
  FUN_01193fc0(&uStack0000000000000030,*(undefined8 *)PTR_DAT_02cf2658);
  if ((iVar1 == 0) || ((&uStack0000000000000020)[iVar2] != 0x109)) {
    if (*(long *)(unaff_x19 + 0xa8) == 0) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),1,0);
  }
  return;
}



/* GetTimeLeftInChallenge @ 00d4e458 */
/* C# metadata: public double GetTimeLeftInChallenge(ChallengeInstanceData instanceData) { } */

void IL2CPP_GetTimeLeftInChallenge_00d4e458(undefined8 param_1)

{
  int iVar1;
  undefined8 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  int iVar6;
  ulong uVar7;
  long lVar8;
  undefined8 uVar9;
  long *plVar10;
  long unaff_x19;
  undefined8 uVar11;
  long *unaff_x23;
  undefined8 uStack0000000000000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined4 uStack0000000000000020;
  int in_stack_00000028;
  undefined8 uStack0000000000000030;
  undefined8 in_stack_00000038;
  undefined8 in_stack_00000040;
  
  FUN_013fdf10(param_1,0,0);
  FUN_01ff5f28(&uStack0000000000000008);
  puVar5 = PTR_DAT_02cdb880;
  puVar4 = PTR_DAT_02cc5378;
  puVar3 = PTR_DAT_02cbff28;
  in_stack_00000040 = in_stack_00000018;
  in_stack_00000038 = in_stack_00000010;
  uStack0000000000000030 = uStack0000000000000008;
  while( true ) {
                    /* try { // try from 00d4e4b8 to 00d4e4bf has its CatchHandler @ 00d4e62c */
    uVar7 = FUN_01193fc4(&uStack0000000000000030,*(undefined8 *)puVar4);
    uVar9 = in_stack_00000040;
    iVar6 = in_stack_00000028;
    if ((uVar7 & 1) == 0) {
      uStack0000000000000020 = 0x109;
      iVar1 = in_stack_00000028 + 1;
      in_stack_00000028 = iVar1;
      FUN_01193fc0(&uStack0000000000000030,*(undefined8 *)PTR_DAT_02cf2658);
      if ((iVar1 == 0) || ((&uStack0000000000000020)[iVar6] != 0x109)) {
        if (*(long *)(unaff_x19 + 0xa8) == 0) {
                    /* WARNING: Subroutine does not return */
          FUN_00ab05f0();
        }
        FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),1,0);
      }
      return;
    }
    uVar11 = *(undefined8 *)(unaff_x19 + 0x98);
    uVar2 = *(undefined8 *)(unaff_x19 + 0xa0);
    if (((*(byte *)(*unaff_x23 + 0x133) >> 2 & 1) != 0) && (*(int *)(*unaff_x23 + 0xe0) == 0)) {
                    /* try { // try from 00d4e4e0 to 00d4e4e3 has its CatchHandler @ 00d4e614 */
      thunk_FUN_00a4b314();
    }
                    /* try { // try from 00d4e4f0 to 00d4e4ff has its CatchHandler @ 00d4e61c */
    lVar8 = FUN_0132e4d0(uVar11,uVar2,0,*(undefined8 *)PTR_DAT_02cbfe90);
    if (lVar8 == 0) break;
    func_0x00d4b68c(lVar8,uVar9);
    uVar11 = *(undefined8 *)(lVar8 + 0x28);
    uVar9 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
    FUN_0114af3c();
    plVar10 = (long *)FUN_017978d8(uVar11,uVar9,0);
    if ((plVar10 != (long *)0x0) && (*plVar10 != *(long *)puVar3)) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab08e0();
    }
    *(long **)(lVar8 + 0x28) = plVar10;
    if (*(long *)(unaff_x19 + 0xb0) == 0) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    FUN_01ff50b0(*(long *)(unaff_x19 + 0xb0),lVar8,*(undefined8 *)puVar5);
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetAccessToTargetCityTimeLeft @ 00d4e414 */
/* C# metadata: public double GetAccessToTargetCityTimeLeft(string targetCity) { } */

void IL2CPP_GetAccessToTargetCityTimeLeft_00d4e414(void)

{
  int iVar1;
  undefined8 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  int iVar6;
  long lVar7;
  ulong uVar8;
  undefined8 uVar9;
  long *plVar10;
  long unaff_x19;
  undefined8 uVar11;
  long *unaff_x23;
  undefined8 uStack0000000000000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined4 uStack0000000000000020;
  int iStack0000000000000028;
  undefined8 uStack0000000000000030;
  undefined8 in_stack_00000038;
  undefined8 in_stack_00000040;
  
  iStack0000000000000028 = 0;
  if (*(long *)(unaff_x19 + 0xb0) != 0) {
    FUN_01ff54b4(*(long *)(unaff_x19 + 0xb0),*(undefined8 *)PTR_DAT_02cc4ff8);
    lVar7 = FUN_00c8db04(0);
    if (lVar7 != 0) {
      lVar7 = *(long *)(lVar7 + 0x18);
      if ((lVar7 != 0) && (0 < *(int *)(lVar7 + 0x18))) {
        if (*(long *)(unaff_x19 + 0xa8) == 0) goto LAB_00d4e600;
        FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),0,0);
        FUN_01ff5f28(&uStack0000000000000008,lVar7,*(undefined8 *)PTR_DAT_02cb9b10);
        puVar5 = PTR_DAT_02cdb880;
        puVar4 = PTR_DAT_02cc5378;
        puVar3 = PTR_DAT_02cbff28;
        in_stack_00000040 = in_stack_00000018;
        in_stack_00000038 = in_stack_00000010;
        uStack0000000000000030 = uStack0000000000000008;
        while (uVar8 = FUN_01193fc4(&uStack0000000000000030,*(undefined8 *)puVar4),
              uVar9 = in_stack_00000040, iVar6 = iStack0000000000000028, (uVar8 & 1) != 0) {
          uVar11 = *(undefined8 *)(unaff_x19 + 0x98);
          uVar2 = *(undefined8 *)(unaff_x19 + 0xa0);
          if (((*(byte *)(*unaff_x23 + 0x133) >> 2 & 1) != 0) && (*(int *)(*unaff_x23 + 0xe0) == 0))
          {
            thunk_FUN_00a4b314();
          }
          lVar7 = FUN_0132e4d0(uVar11,uVar2,0,*(undefined8 *)PTR_DAT_02cbfe90);
          if (lVar7 == 0) {
                    /* WARNING: Subroutine does not return */
            FUN_00ab05f0();
          }
          func_0x00d4b68c(lVar7,uVar9);
          uVar11 = *(undefined8 *)(lVar7 + 0x28);
          uVar9 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
          FUN_0114af3c();
          plVar10 = (long *)FUN_017978d8(uVar11,uVar9,0);
          if ((plVar10 != (long *)0x0) && (*plVar10 != *(long *)puVar3)) {
                    /* WARNING: Subroutine does not return */
            FUN_00ab08e0();
          }
          *(long **)(lVar7 + 0x28) = plVar10;
          if (*(long *)(unaff_x19 + 0xb0) == 0) {
                    /* WARNING: Subroutine does not return */
            FUN_00ab05f0();
          }
          FUN_01ff50b0(*(long *)(unaff_x19 + 0xb0),lVar7,*(undefined8 *)puVar5);
        }
        uStack0000000000000020 = 0x109;
        iVar1 = iStack0000000000000028 + 1;
        iStack0000000000000028 = iVar1;
        FUN_01193fc0(&uStack0000000000000030,*(undefined8 *)PTR_DAT_02cf2658);
        if ((iVar1 != 0) && ((&uStack0000000000000020)[iVar6] == 0x109)) {
          return;
        }
      }
      if (*(long *)(unaff_x19 + 0xa8) != 0) {
        FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),1,0);
        return;
      }
    }
  }
LAB_00d4e600:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetAccessState @ 00d4e3d0 */
/* C# metadata: public AccessState GetAccessState(ChallengeInstanceData instanceData, string targetCity) { } */

void IL2CPP_GetAccessState_00d4e3d0(long param_1)

{
  int iVar1;
  undefined8 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  int iVar6;
  ulong uVar7;
  undefined8 uVar8;
  long lVar9;
  long *plVar10;
  uint in_w8;
  long unaff_x19;
  undefined8 unaff_x20;
  undefined8 uVar11;
  undefined8 *unaff_x22;
  long *unaff_x23;
  undefined8 uStack0000000000000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined4 uStack0000000000000020;
  int in_stack_00000028;
  undefined8 uStack0000000000000030;
  undefined8 in_stack_00000038;
  undefined8 in_stack_00000040;
  undefined1 uStack0000000000000050;
  long in_stack_00000060;
  
  do {
    if (((in_w8 >> 2 & 1) != 0) && (*(int *)(param_1 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
    }
    FUN_01697490(unaff_x20,0);
    do {
      do {
        uVar7 = FUN_01193fc4(&uStack0000000000000050,*unaff_x22);
        lVar9 = in_stack_00000060;
        if ((uVar7 & 1) == 0) {
          uStack0000000000000020 = 0x51;
          in_stack_00000028 = 1;
          FUN_01193fc0(&uStack0000000000000050,*(undefined8 *)PTR_DAT_02cdb868);
          in_stack_00000028 = 0;
          if (*(long *)(unaff_x19 + 0xb0) == 0) goto LAB_00d4e600;
          FUN_01ff54b4(*(long *)(unaff_x19 + 0xb0),*(undefined8 *)PTR_DAT_02cc4ff8);
          lVar9 = FUN_00c8db04(0);
          if (lVar9 == 0) goto LAB_00d4e600;
          lVar9 = *(long *)(lVar9 + 0x18);
          if ((lVar9 == 0) || (*(int *)(lVar9 + 0x18) < 1)) goto LAB_00d4e5bc;
          if (*(long *)(unaff_x19 + 0xa8) == 0) goto LAB_00d4e600;
          FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),0,0);
          FUN_01ff5f28(&uStack0000000000000008,lVar9,*(undefined8 *)PTR_DAT_02cb9b10);
          puVar5 = PTR_DAT_02cdb880;
          puVar4 = PTR_DAT_02cc5378;
          puVar3 = PTR_DAT_02cbff28;
          in_stack_00000040 = in_stack_00000018;
          in_stack_00000038 = in_stack_00000010;
          uStack0000000000000030 = uStack0000000000000008;
          while (uVar7 = FUN_01193fc4(&uStack0000000000000030,*(undefined8 *)puVar4),
                uVar8 = in_stack_00000040, iVar6 = in_stack_00000028, (uVar7 & 1) != 0) {
            uVar11 = *(undefined8 *)(unaff_x19 + 0x98);
            uVar2 = *(undefined8 *)(unaff_x19 + 0xa0);
            if (((*(byte *)(*unaff_x23 + 0x133) >> 2 & 1) != 0) &&
               (*(int *)(*unaff_x23 + 0xe0) == 0)) {
              thunk_FUN_00a4b314();
            }
            lVar9 = FUN_0132e4d0(uVar11,uVar2,0,*(undefined8 *)PTR_DAT_02cbfe90);
            if (lVar9 == 0) {
                    /* WARNING: Subroutine does not return */
              FUN_00ab05f0();
            }
            func_0x00d4b68c(lVar9,uVar8);
            uVar11 = *(undefined8 *)(lVar9 + 0x28);
            uVar8 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
            FUN_0114af3c();
            plVar10 = (long *)FUN_017978d8(uVar11,uVar8,0);
            if ((plVar10 != (long *)0x0) && (*plVar10 != *(long *)puVar3)) {
                    /* WARNING: Subroutine does not return */
              FUN_00ab08e0();
            }
            *(long **)(lVar9 + 0x28) = plVar10;
            if (*(long *)(unaff_x19 + 0xb0) == 0) {
                    /* WARNING: Subroutine does not return */
              FUN_00ab05f0();
            }
            FUN_01ff50b0(*(long *)(unaff_x19 + 0xb0),lVar9,*(undefined8 *)puVar5);
          }
          uStack0000000000000020 = 0x109;
          iVar1 = in_stack_00000028 + 1;
          in_stack_00000028 = iVar1;
          FUN_01193fc0(&uStack0000000000000030,*(undefined8 *)PTR_DAT_02cf2658);
          if ((iVar1 == 0) || ((&uStack0000000000000020)[iVar6] != 0x109)) {
LAB_00d4e5bc:
            if (*(long *)(unaff_x19 + 0xa8) == 0) {
LAB_00d4e600:
                    /* WARNING: Subroutine does not return */
              FUN_00ab05f0();
            }
            FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),1,0);
          }
          return;
        }
        if (((*(byte *)(*unaff_x23 + 0x133) >> 2 & 1) != 0) && (*(int *)(*unaff_x23 + 0xe0) == 0)) {
          thunk_FUN_00a4b314();
        }
        uVar7 = FUN_01697b5c(lVar9,0,0);
      } while ((uVar7 & 1) == 0);
      if (lVar9 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4e5f0 to 00d4e5f3 has its CatchHandler @ 00d4e610 */
        FUN_00ab05f0();
      }
      uVar8 = FUN_013f84a8(lVar9,0);
      if (((*(byte *)(*unaff_x23 + 0x133) >> 2 & 1) != 0) && (*(int *)(*unaff_x23 + 0xe0) == 0)) {
        thunk_FUN_00a4b314();
      }
      uVar7 = FUN_01697b5c(uVar8,0,0);
    } while ((uVar7 & 1) == 0);
    unaff_x20 = FUN_013f84a8(lVar9,0);
    param_1 = *unaff_x23;
    in_w8 = (uint)*(byte *)(param_1 + 0x133);
  } while( true );
}



/* IsAccessInTargetCityFree @ 00d4e388 */
/* C# metadata: public bool IsAccessInTargetCityFree(string targetCity) { } */
/* BOUNDARY UNRESOLVED: no function */

/* GetChallengeInTargetCity @ 00d4e22c */
/* C# metadata: public ChallengeInstanceData GetChallengeInTargetCity(string targetCity) { } */

void IL2CPP_GetChallengeInTargetCity_00d4e22c(void)

{
  int iVar1;
  undefined *puVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  int iVar6;
  ulong uVar7;
  undefined8 uVar8;
  long lVar9;
  long lVar10;
  long *plVar11;
  long unaff_x19;
  long unaff_x20;
  undefined8 uVar12;
  undefined8 uStack0000000000000008;
  undefined8 in_stack_00000010;
  long in_stack_00000018;
  undefined4 uStack0000000000000020;
  int in_stack_00000028;
  undefined8 uStack0000000000000030;
  undefined8 in_stack_00000038;
  long in_stack_00000040;
  undefined8 uStack0000000000000050;
  undefined8 in_stack_00000058;
  long in_stack_00000060;
  
  thunk_FUN_00a52b84(PTR_DAT_02cbff28);
  thunk_FUN_00a52b84(PTR_DAT_02cf2658);
  thunk_FUN_00a52b84(PTR_DAT_02cdb868);
  thunk_FUN_00a52b84(PTR_DAT_02cc5378);
  thunk_FUN_00a52b84(PTR_DAT_02cf1ee0);
  thunk_FUN_00a52b84(PTR_DAT_02caf268);
  thunk_FUN_00a52b84(PTR_DAT_02ccbbb0);
  thunk_FUN_00a52b84(PTR_DAT_02cdb880);
  thunk_FUN_00a52b84(PTR_DAT_02cc4ff8);
  thunk_FUN_00a52b84(PTR_DAT_02cb9b10);
  thunk_FUN_00a52b84(PTR_DAT_02cc52d0);
  thunk_FUN_00a52b84(PTR_DAT_02cb42c8);
  thunk_FUN_00a52b84(PTR_DAT_02ceba50);
  thunk_FUN_00a52b84(PTR_DAT_02cbfe90);
  thunk_FUN_00a52b84(PTR_DAT_02cda770);
  *(undefined1 *)(unaff_x20 + 0xe99) = 1;
  uStack0000000000000050 = 0;
  in_stack_00000058 = 0;
  in_stack_00000060 = 0;
  uStack0000000000000030 = 0;
  in_stack_00000038 = 0;
  in_stack_00000040 = 0;
  in_stack_00000028 = 0;
  if (*(long *)(unaff_x19 + 0xb0) != 0) {
    FUN_01ff5f28(&uStack0000000000000008,*(long *)(unaff_x19 + 0xb0),*(undefined8 *)PTR_DAT_02cc52d0
                );
    puVar2 = PTR_DAT_02cf1ee0;
    puVar4 = PTR_DAT_02cda770;
    in_stack_00000060 = in_stack_00000018;
    in_stack_00000058 = in_stack_00000010;
    uStack0000000000000050 = uStack0000000000000008;
                    /* try { // try from 00d4e33c to 00d4e343 has its CatchHandler @ 00d4e670 */
    while (uVar7 = FUN_01193fc4(&uStack0000000000000050,*(undefined8 *)puVar2),
          lVar9 = in_stack_00000060, (uVar7 & 1) != 0) {
      if (((*(byte *)(*(long *)puVar4 + 0x133) >> 2 & 1) != 0) &&
         (*(int *)(*(long *)puVar4 + 0xe0) == 0)) {
                    /* try { // try from 00d4e360 to 00d4e363 has its CatchHandler @ 00d4e618 */
        thunk_FUN_00a4b314();
      }
                    /* try { // try from 00d4e364 to 00d4e373 has its CatchHandler @ 00d4e66c */
      uVar7 = FUN_01697b5c(lVar9,0,0);
      if ((uVar7 & 1) != 0) {
        if (lVar9 == 0) {
                    /* WARNING: Subroutine does not return */
          FUN_00ab05f0();
        }
                    /* try { // try from 00d4e37c to 00d4e3a3 has its CatchHandler @ 00d4e638 */
        uVar8 = FUN_013f84a8(lVar9,0);
        if (((*(byte *)(*(long *)puVar4 + 0x133) >> 2 & 1) != 0) &&
           (*(int *)(*(long *)puVar4 + 0xe0) == 0)) {
          thunk_FUN_00a4b314();
        }
                    /* try { // try from 00d4e3a4 to 00d4e3b3 has its CatchHandler @ 00d4e630 */
        uVar7 = FUN_01697b5c(uVar8,0,0);
        if ((uVar7 & 1) != 0) {
                    /* try { // try from 00d4e3b8 to 00d4e3eb has its CatchHandler @ 00d4e634 */
          uVar8 = FUN_013f84a8(lVar9,0);
          if (((*(byte *)(*(long *)puVar4 + 0x133) >> 2 & 1) != 0) &&
             (*(int *)(*(long *)puVar4 + 0xe0) == 0)) {
            thunk_FUN_00a4b314();
          }
          FUN_01697490(uVar8,0);
        }
      }
    }
    uStack0000000000000020 = 0x51;
    in_stack_00000028 = 1;
    FUN_01193fc0(&uStack0000000000000050,*(undefined8 *)PTR_DAT_02cdb868);
    in_stack_00000028 = 0;
    if (*(long *)(unaff_x19 + 0xb0) != 0) {
      FUN_01ff54b4(*(long *)(unaff_x19 + 0xb0),*(undefined8 *)PTR_DAT_02cc4ff8);
      lVar9 = FUN_00c8db04(0);
      if (lVar9 != 0) {
        lVar9 = *(long *)(lVar9 + 0x18);
        if ((lVar9 != 0) && (0 < *(int *)(lVar9 + 0x18))) {
          if (*(long *)(unaff_x19 + 0xa8) == 0) goto LAB_00d4e600;
          FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),0,0);
          FUN_01ff5f28(&uStack0000000000000008,lVar9,*(undefined8 *)PTR_DAT_02cb9b10);
          puVar5 = PTR_DAT_02cdb880;
          puVar3 = PTR_DAT_02cc5378;
          puVar2 = PTR_DAT_02cbff28;
          in_stack_00000040 = in_stack_00000018;
          in_stack_00000038 = in_stack_00000010;
          uStack0000000000000030 = uStack0000000000000008;
          while (uVar7 = FUN_01193fc4(&uStack0000000000000030,*(undefined8 *)puVar3),
                lVar9 = in_stack_00000040, iVar6 = in_stack_00000028, (uVar7 & 1) != 0) {
            uVar8 = *(undefined8 *)(unaff_x19 + 0x98);
            uVar12 = *(undefined8 *)(unaff_x19 + 0xa0);
            if (((*(byte *)(*(long *)puVar4 + 0x133) >> 2 & 1) != 0) &&
               (*(int *)(*(long *)puVar4 + 0xe0) == 0)) {
              thunk_FUN_00a4b314();
            }
            lVar10 = FUN_0132e4d0(uVar8,uVar12,0,*(undefined8 *)PTR_DAT_02cbfe90);
            if (lVar10 == 0) {
                    /* WARNING: Subroutine does not return */
              FUN_00ab05f0();
            }
            func_0x00d4b68c(lVar10,lVar9);
            uVar12 = *(undefined8 *)(lVar10 + 0x28);
            uVar8 = thunk_FUN_00a53c50(*(undefined8 *)puVar2);
            FUN_0114af3c();
            plVar11 = (long *)FUN_017978d8(uVar12,uVar8,0);
            if ((plVar11 != (long *)0x0) && (*plVar11 != *(long *)puVar2)) {
                    /* WARNING: Subroutine does not return */
              FUN_00ab08e0();
            }
            *(long **)(lVar10 + 0x28) = plVar11;
            if (*(long *)(unaff_x19 + 0xb0) == 0) {
                    /* WARNING: Subroutine does not return */
              FUN_00ab05f0();
            }
            FUN_01ff50b0(*(long *)(unaff_x19 + 0xb0),lVar10,*(undefined8 *)puVar5);
          }
          uStack0000000000000020 = 0x109;
          iVar1 = in_stack_00000028 + 1;
          in_stack_00000028 = iVar1;
          FUN_01193fc0(&uStack0000000000000030,*(undefined8 *)PTR_DAT_02cf2658);
          if ((iVar1 != 0) && ((&uStack0000000000000020)[iVar6] == 0x109)) {
            return;
          }
        }
        if (*(long *)(unaff_x19 + 0xa8) != 0) {
          FUN_013fdf10(*(long *)(unaff_x19 + 0xa8),1,0);
          return;
        }
      }
    }
  }
LAB_00d4e600:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetRunHints @ 00d4e144 */
/* C# metadata: public void GetRunHints(List<RunHint> hints) { } */

void IL2CPP_GetRunHints_00d4e144(undefined8 param_1)

{
  long lVar1;
  undefined8 uVar2;
  
  if ((DAT_02eb3e98 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ca4020);
    thunk_FUN_00a52b84(PTR_DAT_02ca81c0);
    DAT_02eb3e98 = 1;
  }
  FUN_00e60670(param_1,0);
  lVar1 = FUN_00c8db04(0);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50(uVar2,param_1,*(undefined8 *)PTR_DAT_02ca81c0,0);
  if (lVar1 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_00d4bc54(lVar1,uVar2);
  return;
}



/* GetChallengeMilestones @ 00d4dd6c */
/* C# metadata: private List<Milestone> GetChallengeMilestones(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_GetChallengeMilestones_00d4dd6c(undefined8 param_1,undefined8 param_2)

{
  FUN_00df05e8(param_1,param_2,0);
  return;
}



/* GetRunMilestones @ 00d4dc08 */
/* C# metadata: public void GetRunMilestones(List<Milestone> milestones) { } */

void IL2CPP_GetRunMilestones_00d4dc08(undefined8 param_1)

{
  long lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  long lVar7;
  
  if ((DAT_02eb3e91 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ccab38);
    thunk_FUN_00a52b84(PTR_DAT_02cd2180);
    thunk_FUN_00a52b84(PTR_DAT_02cf3da0);
    thunk_FUN_00a52b84(PTR_DAT_02cf26d0);
    thunk_FUN_00a52b84(PTR_DAT_02cdb3b8);
    DAT_02eb3e91 = 1;
  }
  if (DAT_02eb2e20 == '\0') {
    thunk_FUN_00a52b84(PTR_DAT_02cac570);
    DAT_02eb2e20 = '\x01';
  }
  if (**(long **)(*(long *)PTR_DAT_02cac570 + 0xb8) != 0) {
    lVar1 = FUN_00f18d84(**(long **)(*(long *)PTR_DAT_02cac570 + 0xb8),
                         *(undefined8 *)PTR_DAT_02cdb3b8);
    lVar7 = *(long *)PTR_DAT_02cf3da0;
    if (((*(byte *)(lVar7 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar7 + 0xe0) == 0)) {
      thunk_FUN_00a4b314(lVar7);
    }
    uVar2 = FUN_00d9a0b0(0);
    uVar3 = FUN_00d9a138(0);
    uVar4 = FUN_00cbaa10(0);
    uVar5 = FUN_00cba9b8(0);
    uVar6 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cd2180);
    FUN_01149268(uVar6,param_1,*(undefined8 *)PTR_DAT_02cf26d0,*(undefined8 *)PTR_DAT_02ccab38);
    uVar2 = FUN_00cbab3c(uVar2,uVar3,uVar4,uVar5,0,0,uVar6,0);
    if (lVar1 != 0) {
      FUN_00df05e8(lVar1,uVar2,0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* HasAnyActiveChallenge @ 00d4dac8 */
/* C# metadata: public bool HasAnyActiveChallenge() { } */

void IL2CPP_HasAnyActiveChallenge_00d4dac8(void)

{
  thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cc7808);
  FUN_0114af3c();
  FUN_01ff5dc4();
  return;
}



/* GetFirstUnclaimedOrReadyChallengeIndex @ 00d4d8f0 */
/* C# metadata: public int GetFirstUnclaimedOrReadyChallengeIndex() { } */

void IL2CPP_GetFirstUnclaimedOrReadyChallengeIndex_00d4d8f0(void)

{
  ulong uVar1;
  long lVar2;
  code *in_x10;
  long unaff_x19;
  long unaff_x20;
  
  (*in_x10)();
  if (*(long *)(unaff_x19 + 0xd8) == 0) {
LAB_00d4d97c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01140dbc(*(long *)(unaff_x19 + 0xd8),*(undefined8 *)PTR_DAT_02ce88d8);
  uVar1 = FUN_01c2135c(*(undefined8 *)(unaff_x20 + 0x10),0);
  lVar2 = *(long *)(unaff_x19 + 0xd8);
  if ((uVar1 & 1) == 0) {
    if ((*(long *)(unaff_x19 + 0x100) == 0) || (lVar2 == 0)) goto LAB_00d4d97c;
    FUN_01140c20(lVar2,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x10),
                 *(undefined8 *)(unaff_x20 + 0x10),*(undefined8 *)PTR_DAT_02ce2910);
  }
  else {
    if (lVar2 == 0) goto LAB_00d4d97c;
    FUN_01140bbc(lVar2,*(undefined8 *)(unaff_x20 + 0x18),*(undefined8 *)PTR_DAT_02caa9e8);
  }
  return;
}



/* IsCompleteAndClaimed @ 00d4d894 */
/* C# metadata: public bool IsCompleteAndClaimed(ChallengeInstanceData instanceData) { } */

void IL2CPP_IsCompleteAndClaimed_00d4d894(void)

{
  int iVar1;
  int iVar2;
  int iVar3;
  long *plVar4;
  ulong uVar5;
  long lVar6;
  long unaff_x19;
  long unaff_x20;
  
  FUN_013fdf10();
  iVar1 = *(int *)(unaff_x20 + 0x20);
  plVar4 = *(long **)(unaff_x19 + 0xe0);
  iVar2 = 0;
  if (iVar1 != 0) {
    iVar2 = 0x400 / iVar1;
  }
  iVar3 = 0;
  if (*(int *)(unaff_x20 + 0x24) != 0) {
    iVar3 = 0x400 / *(int *)(unaff_x20 + 0x24);
  }
  if (iVar3 <= iVar2) {
    iVar2 = iVar3;
  }
  if (plVar4 != (long *)0x0) {
    (**(code **)(*plVar4 + 0x378))((float)(iVar2 * iVar1),plVar4,*(undefined8 *)(*plVar4 + 0x380));
    plVar4 = *(long **)(unaff_x19 + 0xe0);
    if (plVar4 != (long *)0x0) {
      (**(code **)(*plVar4 + 0x398))
                ((float)(*(int *)(unaff_x20 + 0x24) * iVar2),plVar4,*(undefined8 *)(*plVar4 + 0x3a0)
                );
      if (*(long *)(unaff_x19 + 0xd8) != 0) {
        FUN_01140dbc(*(long *)(unaff_x19 + 0xd8),*(undefined8 *)PTR_DAT_02ce88d8);
        uVar5 = FUN_01c2135c(*(undefined8 *)(unaff_x20 + 0x10),0);
        lVar6 = *(long *)(unaff_x19 + 0xd8);
        if ((uVar5 & 1) == 0) {
          if ((*(long *)(unaff_x19 + 0x100) == 0) || (lVar6 == 0)) goto LAB_00d4d97c;
          FUN_01140c20(lVar6,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x10),
                       *(undefined8 *)(unaff_x20 + 0x10),*(undefined8 *)PTR_DAT_02ce2910);
        }
        else {
          if (lVar6 == 0) goto LAB_00d4d97c;
          FUN_01140bbc(lVar6,*(undefined8 *)(unaff_x20 + 0x18),*(undefined8 *)PTR_DAT_02caa9e8);
        }
        return;
      }
    }
  }
LAB_00d4d97c:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* HasUnclaimedExclusiveRewards @ 00d4d828 */
/* C# metadata: public bool HasUnclaimedExclusiveRewards(ChallengeInstanceData instanceData) { } */

void IL2CPP_HasUnclaimedExclusiveRewards_00d4d828(long param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  long lVar4;
  long *plVar5;
  ulong uVar6;
  long unaff_x19;
  long lVar7;
  
  (**(code **)(param_1 + 0x558))();
  if (*(long *)(unaff_x19 + 0x100) != 0) {
    lVar7 = *(long *)(*(long *)(unaff_x19 + 0x100) + 0x68);
    if (lVar7 == 0) {
      return;
    }
    if ((*(long *)(unaff_x19 + 0xe0) != 0) &&
       (lVar4 = FUN_013f84a8(*(long *)(unaff_x19 + 0xe0),0), lVar4 != 0)) {
      FUN_013fdf10(lVar4,1,0);
      iVar1 = *(int *)(lVar7 + 0x20);
      plVar5 = *(long **)(unaff_x19 + 0xe0);
      iVar2 = 0;
      if (iVar1 != 0) {
        iVar2 = 0x400 / iVar1;
      }
      iVar3 = 0;
      if (*(int *)(lVar7 + 0x24) != 0) {
        iVar3 = 0x400 / *(int *)(lVar7 + 0x24);
      }
      if (iVar3 <= iVar2) {
        iVar2 = iVar3;
      }
      if (plVar5 != (long *)0x0) {
        (**(code **)(*plVar5 + 0x378))
                  ((float)(iVar2 * iVar1),plVar5,*(undefined8 *)(*plVar5 + 0x380));
        plVar5 = *(long **)(unaff_x19 + 0xe0);
        if (plVar5 != (long *)0x0) {
          (**(code **)(*plVar5 + 0x398))
                    ((float)(*(int *)(lVar7 + 0x24) * iVar2),plVar5,*(undefined8 *)(*plVar5 + 0x3a0)
                    );
          if (*(long *)(unaff_x19 + 0xd8) != 0) {
            FUN_01140dbc(*(long *)(unaff_x19 + 0xd8),*(undefined8 *)PTR_DAT_02ce88d8);
            uVar6 = FUN_01c2135c(*(undefined8 *)(lVar7 + 0x10),0);
            lVar4 = *(long *)(unaff_x19 + 0xd8);
            if ((uVar6 & 1) == 0) {
              if ((*(long *)(unaff_x19 + 0x100) != 0) && (lVar4 != 0)) {
                FUN_01140c20(lVar4,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x10),
                             *(undefined8 *)(lVar7 + 0x10),*(undefined8 *)PTR_DAT_02ce2910);
                return;
              }
            }
            else if (lVar4 != 0) {
              FUN_01140bbc(lVar4,*(undefined8 *)(lVar7 + 0x18),*(undefined8 *)PTR_DAT_02caa9e8);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* OnProgressSubmitFailed @ 00d4d824 */
/* C# metadata: public void OnProgressSubmitFailed() { } */

void IL2CPP_OnProgressSubmitFailed_00d4d824(void)

{
  int iVar1;
  int iVar2;
  int iVar3;
  long lVar4;
  long *plVar5;
  ulong uVar6;
  long unaff_x19;
  long lVar7;
  long *unaff_x21;
  
  (**(code **)(*unaff_x21 + 0x558))();
  if (*(long *)(unaff_x19 + 0x100) != 0) {
    lVar7 = *(long *)(*(long *)(unaff_x19 + 0x100) + 0x68);
    if (lVar7 == 0) {
      return;
    }
    if ((*(long *)(unaff_x19 + 0xe0) != 0) &&
       (lVar4 = FUN_013f84a8(*(long *)(unaff_x19 + 0xe0),0), lVar4 != 0)) {
      FUN_013fdf10(lVar4,1,0);
      iVar1 = *(int *)(lVar7 + 0x20);
      plVar5 = *(long **)(unaff_x19 + 0xe0);
      iVar2 = 0;
      if (iVar1 != 0) {
        iVar2 = 0x400 / iVar1;
      }
      iVar3 = 0;
      if (*(int *)(lVar7 + 0x24) != 0) {
        iVar3 = 0x400 / *(int *)(lVar7 + 0x24);
      }
      if (iVar3 <= iVar2) {
        iVar2 = iVar3;
      }
      if (plVar5 != (long *)0x0) {
        (**(code **)(*plVar5 + 0x378))
                  ((float)(iVar2 * iVar1),plVar5,*(undefined8 *)(*plVar5 + 0x380));
        plVar5 = *(long **)(unaff_x19 + 0xe0);
        if (plVar5 != (long *)0x0) {
          (**(code **)(*plVar5 + 0x398))
                    ((float)(*(int *)(lVar7 + 0x24) * iVar2),plVar5,*(undefined8 *)(*plVar5 + 0x3a0)
                    );
          if (*(long *)(unaff_x19 + 0xd8) != 0) {
            FUN_01140dbc(*(long *)(unaff_x19 + 0xd8),*(undefined8 *)PTR_DAT_02ce88d8);
            uVar6 = FUN_01c2135c(*(undefined8 *)(lVar7 + 0x10),0);
            lVar4 = *(long *)(unaff_x19 + 0xd8);
            if ((uVar6 & 1) == 0) {
              if ((*(long *)(unaff_x19 + 0x100) != 0) && (lVar4 != 0)) {
                FUN_01140c20(lVar4,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x10),
                             *(undefined8 *)(lVar7 + 0x10),*(undefined8 *)PTR_DAT_02ce2910);
                return;
              }
            }
            else if (lVar4 != 0) {
              FUN_01140bbc(lVar4,*(undefined8 *)(lVar7 + 0x18),*(undefined8 *)PTR_DAT_02caa9e8);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* OnProgressSubmitSuccess @ 00d4d700 */
/* C# metadata: public void OnProgressSubmitSuccess() { } */

void IL2CPP_OnProgressSubmitSuccess_00d4d700(void)

{
  int iVar1;
  int iVar2;
  int iVar3;
  long lVar4;
  ulong uVar5;
  undefined8 uVar6;
  long lVar7;
  long *plVar8;
  ulong uVar9;
  long unaff_x19;
  long unaff_x20;
  
  if ((DAT_02eb3e69 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cd4488);
    DAT_02eb3e69 = 1;
  }
  if ((*(long *)(unaff_x20 + 0x58) == 0) || (*(int *)(*(long *)(unaff_x20 + 0x58) + 0x18) < 1)) {
    if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
    uVar9 = FUN_00d4aba4();
    if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
    uVar5 = FUN_01c2135c(*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50),0);
    if ((uVar9 & 1) == 0) {
      if ((uVar5 & 1) == 0) {
        if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
        uVar6 = *(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50);
      }
      else {
        uVar6 = FUN_00cba858(0);
      }
      if (*(long *)(unaff_x19 + 0xe8) == 0) goto LAB_00d4d97c;
      FUN_013fdf10(*(long *)(unaff_x19 + 0xe8),1,0);
      plVar8 = *(long **)(unaff_x19 + 0xb0);
    }
    else {
      if ((uVar5 & 1) == 0) {
        if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
        uVar6 = *(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50);
      }
      else {
        uVar6 = FUN_00cba858(0);
      }
      if (*(long *)(unaff_x19 + 0xf8) == 0) goto LAB_00d4d97c;
      FUN_013fdf10(*(long *)(unaff_x19 + 0xf8),1,0);
      plVar8 = *(long **)(unaff_x19 + 0xa8);
    }
    lVar4 = FUN_00c8db64(0);
    if (((*(long *)(unaff_x19 + 0x100) == 0) || (lVar4 == 0)) ||
       (uVar6 = FUN_00d43bc8(lVar4,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50),uVar6),
       plVar8 == (long *)0x0)) goto LAB_00d4d97c;
    (**(code **)(*plVar8 + 0x558))(plVar8,uVar6,*(undefined8 *)(*plVar8 + 0x560));
  }
  else {
    if (*(long *)(unaff_x19 + 0xb8) == 0) goto LAB_00d4d97c;
    FUN_013fdf10(*(long *)(unaff_x19 + 0xb8),1,0);
    if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
    if (*(char *)(*(long *)(unaff_x19 + 0x100) + 0x90) == '\0') {
      lVar4 = *(long *)(unaff_x19 + 0xf0);
    }
    else {
      lVar4 = *(long *)(unaff_x19 + 0xe8);
    }
    if ((lVar4 == 0) || (FUN_013fdf10(lVar4,1,0), *(long *)(unaff_x19 + 0x100) == 0))
    goto LAB_00d4d97c;
    func_0x00d4da68();
  }
  if (*(long *)(unaff_x19 + 0x100) != 0) {
    lVar4 = *(long *)(*(long *)(unaff_x19 + 0x100) + 0x68);
    if (lVar4 == 0) {
      return;
    }
    if ((*(long *)(unaff_x19 + 0xe0) != 0) &&
       (lVar7 = FUN_013f84a8(*(long *)(unaff_x19 + 0xe0),0), lVar7 != 0)) {
      FUN_013fdf10(lVar7,1,0);
      iVar1 = *(int *)(lVar4 + 0x20);
      plVar8 = *(long **)(unaff_x19 + 0xe0);
      iVar2 = 0;
      if (iVar1 != 0) {
        iVar2 = 0x400 / iVar1;
      }
      iVar3 = 0;
      if (*(int *)(lVar4 + 0x24) != 0) {
        iVar3 = 0x400 / *(int *)(lVar4 + 0x24);
      }
      if (iVar3 <= iVar2) {
        iVar2 = iVar3;
      }
      if (plVar8 != (long *)0x0) {
        (**(code **)(*plVar8 + 0x378))
                  ((float)(iVar2 * iVar1),plVar8,*(undefined8 *)(*plVar8 + 0x380));
        plVar8 = *(long **)(unaff_x19 + 0xe0);
        if (plVar8 != (long *)0x0) {
          (**(code **)(*plVar8 + 0x398))
                    ((float)(*(int *)(lVar4 + 0x24) * iVar2),plVar8,*(undefined8 *)(*plVar8 + 0x3a0)
                    );
          if (*(long *)(unaff_x19 + 0xd8) != 0) {
            FUN_01140dbc(*(long *)(unaff_x19 + 0xd8),*(undefined8 *)PTR_DAT_02ce88d8);
            uVar9 = FUN_01c2135c(*(undefined8 *)(lVar4 + 0x10),0);
            lVar7 = *(long *)(unaff_x19 + 0xd8);
            if ((uVar9 & 1) == 0) {
              if ((*(long *)(unaff_x19 + 0x100) != 0) && (lVar7 != 0)) {
                FUN_01140c20(lVar7,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x10),
                             *(undefined8 *)(lVar4 + 0x10),*(undefined8 *)PTR_DAT_02ce2910);
                return;
              }
            }
            else if (lVar7 != 0) {
              FUN_01140bbc(lVar7,*(undefined8 *)(lVar4 + 0x18),*(undefined8 *)PTR_DAT_02caa9e8);
              return;
            }
          }
        }
      }
    }
  }
LAB_00d4d97c:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetSubmissionChallengeId @ 00d4d658 */
/* C# metadata: public string GetSubmissionChallengeId(string challengeId) { } */

void IL2CPP_GetSubmissionChallengeId_00d4d658(long param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  long lVar4;
  ulong uVar5;
  long *plVar6;
  ulong uVar7;
  undefined8 uVar8;
  long unaff_x19;
  long lVar9;
  undefined1 uStack0000000000000020;
  
  FUN_01193fc0(&uStack0000000000000020,**(undefined8 **)(param_1 + 0xf00));
  if (*(long *)(unaff_x19 + 0x108) != 0) {
    FUN_01ff54b4(*(long *)(unaff_x19 + 0x108),*(undefined8 *)PTR_DAT_02cc12e0);
    lVar9 = *(long *)(unaff_x19 + 0x98);
    lVar4 = FUN_00c8db64(0);
    if (((*(long *)(unaff_x19 + 0x100) != 0) && (lVar4 != 0)) &&
       (uVar8 = *(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x38),
       uVar8 = FUN_00d43bc8(lVar4,uVar8,uVar8), lVar9 != 0)) {
      FUN_00f7a594(lVar9,uVar8,1,0);
      lVar9 = *(long *)(unaff_x19 + 0xa0);
      lVar4 = FUN_00c8db64(0);
      if (((*(long *)(unaff_x19 + 0x100) != 0) && (lVar4 != 0)) &&
         (uVar8 = *(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x40),
         uVar8 = FUN_00d43bc8(lVar4,uVar8,uVar8), lVar9 != 0)) {
        FUN_00f7a594(lVar9,uVar8,1,0);
        lVar4 = *(long *)(unaff_x19 + 0x100);
        if (lVar4 != 0) {
          if ((DAT_02eb3e69 & 1) == 0) {
            thunk_FUN_00a52b84(PTR_DAT_02cd4488);
            DAT_02eb3e69 = 1;
          }
          lVar4 = *(long *)(lVar4 + 0x58);
          if ((lVar4 == 0) || (*(int *)(lVar4 + 0x18) < 1)) {
            if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
            uVar7 = FUN_00d4aba4();
            if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
            uVar5 = FUN_01c2135c(*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50),0);
            if ((uVar7 & 1) == 0) {
              if ((uVar5 & 1) == 0) {
                if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
                uVar8 = *(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50);
              }
              else {
                uVar8 = FUN_00cba858(0);
              }
              if (*(long *)(unaff_x19 + 0xe8) == 0) goto LAB_00d4d97c;
              FUN_013fdf10(*(long *)(unaff_x19 + 0xe8),1,0);
              plVar6 = *(long **)(unaff_x19 + 0xb0);
            }
            else {
              if ((uVar5 & 1) == 0) {
                if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
                uVar8 = *(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50);
              }
              else {
                uVar8 = FUN_00cba858(0);
              }
              if (*(long *)(unaff_x19 + 0xf8) == 0) goto LAB_00d4d97c;
              FUN_013fdf10(*(long *)(unaff_x19 + 0xf8),1,0);
              plVar6 = *(long **)(unaff_x19 + 0xa8);
            }
            lVar4 = FUN_00c8db64(0);
            if (((*(long *)(unaff_x19 + 0x100) == 0) || (lVar4 == 0)) ||
               (uVar8 = FUN_00d43bc8(lVar4,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x50),
                                     uVar8), plVar6 == (long *)0x0)) goto LAB_00d4d97c;
            (**(code **)(*plVar6 + 0x558))(plVar6,uVar8,*(undefined8 *)(*plVar6 + 0x560));
          }
          else {
            if (*(long *)(unaff_x19 + 0xb8) == 0) goto LAB_00d4d97c;
            FUN_013fdf10(*(long *)(unaff_x19 + 0xb8),1,0);
            if (*(long *)(unaff_x19 + 0x100) == 0) goto LAB_00d4d97c;
            if (*(char *)(*(long *)(unaff_x19 + 0x100) + 0x90) == '\0') {
              lVar4 = *(long *)(unaff_x19 + 0xf0);
            }
            else {
              lVar4 = *(long *)(unaff_x19 + 0xe8);
            }
            if ((lVar4 == 0) || (FUN_013fdf10(lVar4,1,0), *(long *)(unaff_x19 + 0x100) == 0))
            goto LAB_00d4d97c;
            func_0x00d4da68();
          }
          if (*(long *)(unaff_x19 + 0x100) != 0) {
            lVar4 = *(long *)(*(long *)(unaff_x19 + 0x100) + 0x68);
            if (lVar4 == 0) {
              return;
            }
            if ((*(long *)(unaff_x19 + 0xe0) != 0) &&
               (lVar9 = FUN_013f84a8(*(long *)(unaff_x19 + 0xe0),0), lVar9 != 0)) {
              FUN_013fdf10(lVar9,1,0);
              iVar1 = *(int *)(lVar4 + 0x20);
              plVar6 = *(long **)(unaff_x19 + 0xe0);
              iVar2 = 0;
              if (iVar1 != 0) {
                iVar2 = 0x400 / iVar1;
              }
              iVar3 = 0;
              if (*(int *)(lVar4 + 0x24) != 0) {
                iVar3 = 0x400 / *(int *)(lVar4 + 0x24);
              }
              if (iVar3 <= iVar2) {
                iVar2 = iVar3;
              }
              if (plVar6 != (long *)0x0) {
                (**(code **)(*plVar6 + 0x378))
                          ((float)(iVar2 * iVar1),plVar6,*(undefined8 *)(*plVar6 + 0x380));
                plVar6 = *(long **)(unaff_x19 + 0xe0);
                if (plVar6 != (long *)0x0) {
                  (**(code **)(*plVar6 + 0x398))
                            ((float)(*(int *)(lVar4 + 0x24) * iVar2),plVar6,
                             *(undefined8 *)(*plVar6 + 0x3a0));
                  if (*(long *)(unaff_x19 + 0xd8) != 0) {
                    FUN_01140dbc(*(long *)(unaff_x19 + 0xd8),*(undefined8 *)PTR_DAT_02ce88d8);
                    uVar7 = FUN_01c2135c(*(undefined8 *)(lVar4 + 0x10),0);
                    lVar9 = *(long *)(unaff_x19 + 0xd8);
                    if ((uVar7 & 1) == 0) {
                      if ((*(long *)(unaff_x19 + 0x100) != 0) && (lVar9 != 0)) {
                        FUN_01140c20(lVar9,*(undefined8 *)(*(long *)(unaff_x19 + 0x100) + 0x10),
                                     *(undefined8 *)(lVar4 + 0x10),*(undefined8 *)PTR_DAT_02ce2910);
                        return;
                      }
                    }
                    else if (lVar9 != 0) {
                      FUN_01140bbc(lVar9,*(undefined8 *)(lVar4 + 0x18),
                                   *(undefined8 *)PTR_DAT_02caa9e8);
                      return;
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
LAB_00d4d97c:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* PackChallengeProgressForSubmission @ 00d4d37c */
/* C# metadata: public ChallengeScore[] PackChallengeProgressForSubmission() { } */

void IL2CPP_PackChallengeProgressForSubmission_00d4d37c(long param_1)

{
  undefined8 uVar1;
  ulong uVar2;
  long lVar3;
  undefined8 uStack0000000000000008;
  
  if ((DAT_02eb3e8d & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ca95f0);
    thunk_FUN_00a52b84(PTR_DAT_02c99dc0);
    thunk_FUN_00a52b84(PTR_DAT_02ccd4e0);
    thunk_FUN_00a52b84(PTR_DAT_02ce2328);
    DAT_02eb3e8d = 1;
  }
  uStack0000000000000008 = 0;
  FUN_00e5f054(param_1,0);
  if (DAT_02eb2e20 == '\0') {
    thunk_FUN_00a52b84(PTR_DAT_02cac570);
    DAT_02eb2e20 = '\x01';
  }
  if (**(long **)(*(long *)PTR_DAT_02cac570 + 0xb8) != 0) {
    uVar1 = FUN_00f18d84(**(long **)(*(long *)PTR_DAT_02cac570 + 0xb8),
                         *(undefined8 *)PTR_DAT_02ccd4e0);
    *(undefined8 *)(param_1 + 0x118) = uVar1;
    if (*(long *)(param_1 + 0x80) != 0) {
      uVar2 = FUN_0132c5c8(*(long *)(param_1 + 0x80),&uStack0000000000000008,
                           *(undefined8 *)PTR_DAT_02c99dc0);
      if ((uVar2 & 1) != 0) {
        if (uStack0000000000000008 == 0) goto LAB_00d4d4c0;
        if (*(long *)(uStack0000000000000008 + 0x10) != 0) {
          func_0x00d4d4c4(param_1);
        }
      }
      if (*(long *)(param_1 + 0x88) != 0) {
        lVar3 = *(long *)(*(long *)(param_1 + 0x88) + 0xc0);
        uVar1 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ce2328);
        FUN_013e6d24(uVar1,param_1,*(undefined8 *)PTR_DAT_02ca95f0,0);
        if (lVar3 != 0) {
          FUN_00d5a57c(lVar3,uVar1,0);
          return;
        }
      }
    }
  }
LAB_00d4d4c0:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetDummyMePlayer @ 00d4d2e0 */
/* C# metadata: public ChallengeMetaPlayer GetDummyMePlayer(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_GetDummyMePlayer_00d4d2e0(undefined8 param_1)

{
  long unaff_x20;
  
  *(undefined8 *)(unaff_x20 + 0x10) = param_1;
  return;
}



/* HandleGroupReceived @ 00d4cf28 */
/* C# metadata: private ChallengeGroup HandleGroupReceived(string challengeId, ChallengeGroup challengeGroup, ChallengeInstanceData challengeInstance) { } */

void IL2CPP_HandleGroupReceived_00d4cf28(undefined8 param_1,undefined8 param_2)

{
  undefined8 uStack0000000000000038;
  undefined8 in_stack_00000040;
  undefined8 in_stack_00000048;
  undefined8 uStack0000000000000050;
  undefined8 in_stack_00000058;
  undefined8 in_stack_00000060;
  undefined8 uStack0000000000000068;
  undefined8 uStack0000000000000070;
  undefined8 in_stack_00000078;
  undefined8 in_stack_00000080;
  undefined8 in_stack_00000088;
  undefined8 in_stack_00000090;
  undefined8 in_stack_00000098;
  
  if ((DAT_02eb3e87 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02ca2068);
    thunk_FUN_00a52b84(PTR_DAT_02ceb610);
    thunk_FUN_00a52b84(PTR_DAT_02c96e48);
    thunk_FUN_00a52b84(PTR_DAT_02cccaa8);
    DAT_02eb3e87 = 1;
  }
  in_stack_00000098 = 0;
  in_stack_00000058 = 0;
  in_stack_00000060 = 0;
  in_stack_00000080 = 0;
  in_stack_00000078 = 0;
  uStack0000000000000070 = 0;
  uStack0000000000000068 = 0;
  uStack0000000000000050 = 0;
  in_stack_00000088 = param_1;
  in_stack_00000090 = param_2;
  if (((*(byte *)(*(long *)PTR_DAT_02cccaa8 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02cccaa8 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  FUN_017d78ec(&uStack0000000000000038,*(undefined8 *)PTR_DAT_02ca2068);
  uStack0000000000000068 = CONCAT44(uStack0000000000000068._4_4_,0xffffffff);
  in_stack_00000080 = in_stack_00000048;
  in_stack_00000078 = in_stack_00000040;
  uStack0000000000000070 = uStack0000000000000038;
  in_stack_00000060 = in_stack_00000048;
  in_stack_00000058 = in_stack_00000040;
  uStack0000000000000050 = uStack0000000000000038;
  FUN_00d34270(&uStack0000000000000050,&uStack0000000000000068,*(undefined8 *)PTR_DAT_02ceb610);
  FUN_017d7900(&uStack0000000000000070,*(undefined8 *)PTR_DAT_02c96e48);
  return;
}



/* RequestChallengeGroup @ 00d4cde4 */
/* C# metadata: private Task<ChallengeResponse> RequestChallengeGroup(string challengeId) { } */

void IL2CPP_RequestChallengeGroup_00d4cde4(void)

{
  FUN_00c3586c();
  return;
}



/* GetChallengeGroup @ 00d4cd48 */
/* C# metadata: public ChallengeGroup GetChallengeGroup(string challengeId) { } */

void IL2CPP_GetChallengeGroup_00d4cd48(void)

{
  long unaff_x19;
  
  FUN_00eb55a0();
  if (*(long *)(unaff_x19 + 0x10) == 0) {
    return;
  }
  FUN_0170af60(*(long *)(unaff_x19 + 0x10),0);
  return;
}



/* CreateChallengeGroupAsync @ 00d4cc00 */
/* C# metadata: private Task<ChallengeGroup> CreateChallengeGroupAsync(string challengeId, ChallengeInstanceData challengeInstance, CancellationToken token) { } */

void IL2CPP_CreateChallengeGroupAsync_00d4cc00
               (undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined *puVar1;
  long lVar2;
  undefined8 uVar3;
  long lVar4;
  ulong uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  long unaff_x19;
  long unaff_x20;
  undefined8 uVar9;
  undefined8 uVar10;
  
  FUN_01ff716c(param_2,param_3,*param_1);
  uVar6 = *(undefined8 *)(unaff_x20 + 0x18);
  uVar8 = *(undefined8 *)(unaff_x20 + 0x20);
  lVar2 = FUN_00c8a03c(0);
  if (lVar2 == 0) {
LAB_00d4cda4:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar3 = FUN_00c37754(lVar2,0);
  lVar2 = FUN_00c8da24(0);
  lVar4 = FUN_00c77728(0);
  if ((lVar4 == 0) || (lVar2 == 0)) goto LAB_00d4cda4;
  uVar10 = *(undefined8 *)(lVar4 + 0x88);
  uVar5 = thunk_FUN_00eb6500(lVar2,uVar3,uVar6,uVar8,0);
  puVar1 = PTR_DAT_02c94b60;
  lVar4 = *(long *)PTR_DAT_02c94b60;
  if ((uVar5 & 1) == 0) {
    if (((*(ushort *)(lVar4 + 0x132) >> 10 & 1) != 0) && (*(int *)(lVar4 + 0xe0) == 0)) {
      thunk_FUN_00a4b314(lVar4);
    }
    uVar5 = FUN_01bad094(uVar6,uVar3,0);
    if ((uVar5 & 1) == 0) goto LAB_00d4cd68;
    uVar9 = *(undefined8 *)(unaff_x20 + 0x10);
  }
  else {
    if (((*(ushort *)(lVar4 + 0x132) >> 10 & 1) != 0) && (*(int *)(lVar4 + 0xe0) == 0)) {
      thunk_FUN_00a4b314(lVar4);
      lVar4 = *(long *)puVar1;
    }
    uVar5 = FUN_01bad05c(uVar8,*(undefined8 *)(*(long *)(lVar4 + 0xb8) + 0x18),0);
    if ((uVar5 & 1) == 0) goto LAB_00d4cd68;
    uVar9 = *(undefined8 *)(unaff_x20 + 0x10);
    if (((*(byte *)(*(long *)PTR_DAT_02cb6708 + 0x133) >> 2 & 1) != 0) &&
       (*(int *)(*(long *)PTR_DAT_02cb6708 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
    }
    uVar6 = FUN_0173b728(0x4024000000000000,0);
    lVar4 = *(long *)puVar1;
    if (((*(byte *)(lVar4 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar4 + 0xe0) == 0)) {
      thunk_FUN_00a4b314(lVar4);
    }
    uVar7 = FUN_01baceec(uVar8,uVar6,0);
    uVar6 = uVar8;
    uVar8 = uVar7;
  }
  FUN_00eb55a0(lVar2,uVar9,uVar3,uVar6,uVar8,uVar10,1,0);
LAB_00d4cd68:
  if (*(long *)(unaff_x19 + 0x10) == 0) {
    return;
  }
  FUN_0170af60(*(long *)(unaff_x19 + 0x10),0);
  return;
}



/* ShowOrRequestCompetitorsAsync @ 00d4cab8 */
/* C# metadata: private Task<ChallengeGroup> ShowOrRequestCompetitorsAsync(string challengeId, ChallengeInstanceData challengeInstance, CancellationToken token) { } */

void IL2CPP_ShowOrRequestCompetitorsAsync_00d4cab8(void)

{
  long in_x9;
  long unaff_x29;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined1 uStack0000000000000060;
  undefined8 uStack0000000000000068;
  undefined8 uStack0000000000000070;
  
  uStack0000000000000070 = in_stack_00000018;
  uStack0000000000000068 = in_stack_00000010;
  _uStack0000000000000060 = in_stack_00000008;
  FUN_00d34000(&uStack0000000000000060,unaff_x29 + -0x68,**(undefined8 **)(in_x9 + 0xd80));
  FUN_017d7900();
  return;
}



/* RemoveNewChallengeNotifications @ 00d4ca74 */
/* C# metadata: public void RemoveNewChallengeNotifications() { } */

void IL2CPP_RemoveNewChallengeNotifications_00d4ca74(void)

{
  long unaff_x21;
  long unaff_x29;
  undefined1 uStack0000000000000000;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined8 in_stack_00000018;
  undefined8 uStack0000000000000048;
  undefined8 in_stack_00000050;
  undefined8 in_stack_00000058;
  undefined8 uStack0000000000000060;
  undefined8 in_stack_00000068;
  undefined8 in_stack_00000070;
  
  FUN_017d78ec(&uStack0000000000000048,*(undefined8 *)PTR_DAT_02ce19d0);
  *(undefined8 *)(unaff_x29 + -0x50) = in_stack_00000058;
  *(undefined8 *)(unaff_x29 + -0x58) = in_stack_00000050;
  *(undefined8 *)(unaff_x29 + -0x60) = uStack0000000000000048;
  *(undefined4 *)(unaff_x29 + -0x68) = 0xffffffff;
  memcpy(&uStack0000000000000000,(void *)(unaff_x29 + -0x68),0x48);
  in_stack_00000070 = in_stack_00000018;
  in_stack_00000068 = in_stack_00000010;
  uStack0000000000000060 = in_stack_00000008;
  FUN_00d34000(&uStack0000000000000060,unaff_x29 + -0x68,*(undefined8 *)PTR_DAT_02cf3d80);
  FUN_017d7900(unaff_x21 + 8,*(undefined8 *)PTR_DAT_02c91738);
  return;
}



/* FetchChallengeGroup @ 00d4c93c */
/* C# metadata: public Task<ChallengeGroup> FetchChallengeGroup(string challengeId, CancellationToken ctx) { } */

void IL2CPP_FetchChallengeGroup_00d4c93c(void)

{
  int in_w8;
  long unaff_x29;
  undefined8 in_stack_00000000;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined8 uStack0000000000000060;
  undefined8 in_stack_00000068;
  undefined8 in_stack_00000070;
  
  if (in_w8 == 0) {
    thunk_FUN_00a4b314();
  }
  FUN_0171a544(0);
  *(undefined4 *)(unaff_x29 + -0x60) = 0xffffffff;
  *(undefined8 *)(unaff_x29 + -0x48) = in_stack_00000010;
  *(undefined8 *)(unaff_x29 + -0x50) = in_stack_00000008;
  *(undefined8 *)(unaff_x29 + -0x58) = in_stack_00000000;
  uStack0000000000000060 = *(undefined8 *)(unaff_x29 + -0x58);
  in_stack_00000070 = *(undefined8 *)(unaff_x29 + -0x48);
  in_stack_00000068 = *(undefined8 *)(unaff_x29 + -0x50);
  FUN_00b4df94(&uStack0000000000000060,unaff_x29 + -0x60,*(undefined8 *)PTR_DAT_02ce3d58);
  FUN_0171a5ac(unaff_x29 + -0x58,0);
  return;
}



/* ShouldSubmitProgress @ 00d4c7e4 */
/* C# metadata: public bool ShouldSubmitProgress() { } */

void IL2CPP_ShouldSubmitProgress_00d4c7e4(undefined8 param_1)

{
  undefined *puVar1;
  ulong uVar2;
  long lVar3;
  undefined8 uVar4;
  undefined1 in_w9;
  long unaff_x19;
  long unaff_x20;
  undefined8 uVar5;
  
  *(undefined8 *)(unaff_x20 + 0x50) = param_1;
  uVar4 = *(undefined8 *)(unaff_x19 + 0x10);
  *(undefined1 *)(unaff_x20 + 0x90) = in_w9;
  *(undefined8 *)(unaff_x20 + 0x10) = uVar4;
  puVar1 = PTR_DAT_02ca7748;
  *(undefined8 *)(unaff_x20 + 0x20) = *(undefined8 *)(unaff_x19 + 0x28);
  uVar5 = *(undefined8 *)(unaff_x19 + 0x70);
  uVar4 = thunk_FUN_00a53c50(*(undefined8 *)puVar1);
  FUN_01ff463c(uVar4,uVar5,*(undefined8 *)PTR_DAT_02ca0f00);
  *(undefined8 *)(unaff_x20 + 0x58) = uVar4;
  *(undefined4 *)(unaff_x20 + 0x70) = 0;
  *(undefined4 *)(unaff_x20 + 0x80) = *(undefined4 *)(unaff_x19 + 0x78);
  *(undefined8 *)(unaff_x20 + 0x18) = *(undefined8 *)(unaff_x19 + 0x20);
  *(undefined8 *)(unaff_x20 + 0x78) = *(undefined8 *)(unaff_x19 + 0x50);
  uVar2 = FUN_01c2135c(*(undefined8 *)(unaff_x19 + 0x60),0);
  if (((uVar2 & 1) == 0) ||
     (uVar2 = FUN_01c2135c(*(undefined8 *)(unaff_x19 + 0x58),0), (uVar2 & 1) == 0)) {
    lVar3 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cdb030);
    FUN_00e12a5c(lVar3,0);
    if (lVar3 == 0) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    *(undefined8 *)(lVar3 + 0x10) = *(undefined8 *)(unaff_x19 + 0x58);
    *(undefined8 *)(lVar3 + 0x18) = *(undefined8 *)(unaff_x19 + 0x60);
    *(undefined4 *)(lVar3 + 0x20) = *(undefined4 *)(unaff_x19 + 0x68);
    *(undefined4 *)(lVar3 + 0x24) = *(undefined4 *)(unaff_x19 + 0x6c);
    *(long *)(unaff_x20 + 0x68) = lVar3;
  }
  return;
}



/* UpdateRewardStates @ 00d4c5fc */
/* C# metadata: public void UpdateRewardStates(ChallengeInstanceData challengeInstance, string challengeId, long score) { } */

void IL2CPP_UpdateRewardStates_00d4c5fc(void)

{
  return;
}



/* UpdateChallengeInstance @ 00d4c4bc */
/* C# metadata: private bool UpdateChallengeInstance(ChallengeInstanceData challengeInstance, string challengeId, long newScore) { } */

void IL2CPP_UpdateChallengeInstance_00d4c4bc
               (undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *in_x9;
  long unaff_x29;
  undefined8 uStack0000000000000060;
  undefined8 uStack0000000000000070;
  
  uStack0000000000000060 = param_2;
  uStack0000000000000070 = param_1;
  FUN_00b4dec4(param_3,unaff_x29 + -0x60,*in_x9);
  FUN_0171a5ac(unaff_x29 + -0x58,0);
  return;
}



/* ClampStageChallenge @ 00d4c438 */
/* C# metadata: private long ClampStageChallenge(ChallengeInstanceData challengeInstance, long newScore) { } */

void IL2CPP_ClampStageChallenge_00d4c438(long param_1)

{
  long lVar1;
  long *plVar2;
  undefined8 unaff_x19;
  undefined8 unaff_x20;
  long unaff_x29;
  undefined8 in_stack_00000000;
  undefined8 in_stack_00000008;
  undefined8 in_stack_00000010;
  undefined1 uStack0000000000000060;
  undefined8 in_stack_00000068;
  undefined8 in_stack_00000070;
  
  plVar2 = *(long **)(param_1 + 0xb98);
  *(undefined8 *)(unaff_x29 + -0x38) = 0;
  *(undefined8 *)(unaff_x29 + -0x40) = 0;
  *(undefined8 *)(unaff_x29 + -0x28) = 0;
  *(undefined8 *)(unaff_x29 + -0x30) = 0;
  *(undefined8 *)(unaff_x29 + -0x58) = 0;
  *(undefined8 *)(unaff_x29 + -0x60) = 0;
  *(undefined8 *)(unaff_x29 + -0x48) = 0;
  *(undefined8 *)(unaff_x29 + -0x50) = 0;
  lVar1 = *plVar2;
  _uStack0000000000000060 = 0;
  *(undefined8 *)(unaff_x29 + -0x40) = unaff_x20;
  *(undefined8 *)(unaff_x29 + -0x38) = unaff_x19;
  if (((*(byte *)(lVar1 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar1 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  FUN_0171a544(0);
  *(undefined4 *)(unaff_x29 + -0x60) = 0xffffffff;
  *(undefined8 *)(unaff_x29 + -0x48) = in_stack_00000010;
  *(undefined8 *)(unaff_x29 + -0x50) = in_stack_00000008;
  *(undefined8 *)(unaff_x29 + -0x58) = in_stack_00000000;
  _uStack0000000000000060 = *(undefined8 *)(unaff_x29 + -0x58);
  in_stack_00000070 = *(undefined8 *)(unaff_x29 + -0x48);
  in_stack_00000068 = *(undefined8 *)(unaff_x29 + -0x50);
  FUN_00b4dec4(&uStack0000000000000060,unaff_x29 + -0x60,*(undefined8 *)PTR_DAT_02ce3b10);
  FUN_0171a5ac(unaff_x29 + -0x58,0);
  return;
}



/* ScoreForRun @ 00d4c37c */
/* C# metadata: private long ScoreForRun(ChallengeSuccessParameter successParameter, RunSessionData runSessionData) { } */

undefined4 IL2CPP_ScoreForRun_00d4c37c(long param_1)

{
  undefined4 unaff_w19;
  undefined1 uStack0000000000000008;
  
  FUN_01193fc0(&uStack0000000000000008,**(undefined8 **)(param_1 + 0x658));
  return unaff_w19;
}



/* IsChallengeActive @ 00d4c30c */
/* C# metadata: private bool IsChallengeActive(ChallengeInstanceData challengeInstance) { } */

int IL2CPP_IsChallengeActive_00d4c30c(void)

{
  undefined *puVar1;
  ulong uVar2;
  int iVar3;
  long unaff_x19;
  long unaff_x20;
  undefined8 uStack0000000000000008;
  undefined8 in_stack_00000010;
  long in_stack_00000018;
  
  thunk_FUN_00a52b84(PTR_DAT_02cb9b10);
  *(undefined1 *)(unaff_x20 + 0xe7c) = 1;
  in_stack_00000010 = 0;
  in_stack_00000018 = 0;
  uStack0000000000000008 = 0;
  if (*(long *)(unaff_x19 + 0x18) == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01ff5f28(&uStack0000000000000008,*(long *)(unaff_x19 + 0x18),*(undefined8 *)PTR_DAT_02cb9b10);
  puVar1 = PTR_DAT_02cc5378;
  iVar3 = 0;
  while( true ) {
                    /* try { // try from 00d4c36c to 00d4c373 has its CatchHandler @ 00d4c3ac */
    uVar2 = FUN_01193fc4(&uStack0000000000000008,*(undefined8 *)puVar1);
    if ((uVar2 & 1) == 0) {
      FUN_01193fc0(&uStack0000000000000008,*(undefined8 *)PTR_DAT_02cf2658);
      return iVar3;
    }
    if (in_stack_00000018 == 0) break;
    iVar3 = iVar3 + (*(byte *)(in_stack_00000018 + 0x90) ^ 1);
  }
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4c3a0 to 00d4c3a3 has its CatchHandler @ 00d4c3a8 */
  FUN_00ab05f0();
}



/* UpdateChallengeInstanceProgress @ 00d4c258 */
/* C# metadata: private bool UpdateChallengeInstanceProgress(string challengeId, ChallengeInstanceData challengeInstance, RunSessionData runSessionData) { } */

void IL2CPP_UpdateChallengeInstanceProgress_00d4c258(long param_1)

{
  undefined *puVar1;
  long lVar2;
  undefined8 uVar3;
  
  if ((DAT_02eb3e7b & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02c94b60);
    DAT_02eb3e7b = 1;
  }
  puVar1 = PTR_DAT_02c94b60;
  lVar2 = *(long *)PTR_DAT_02c94b60;
  if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
    lVar2 = *(long *)puVar1;
  }
  uVar3 = *(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x10);
  *(undefined1 *)(param_1 + 0x30) = 1;
  *(undefined8 *)(param_1 + 0x28) = uVar3;
  FUN_00d4c18c(param_1);
  return;
}



/* UpdateLocalChallengeProgress @ 00d4c110 */
/* C# metadata: public bool UpdateLocalChallengeProgress(RunSessionData runSessionData) { } */

void IL2CPP_UpdateLocalChallengeProgress_00d4c110(void)

{
                    /* WARNING: Subroutine does not return */
  FUN_00ab08e0();
}



/* UpdateLastSeenScore @ 00d4c09c */
/* C# metadata: public void UpdateLastSeenScore(ChallengeInstanceData challenge, long score) { } */

void IL2CPP_UpdateLastSeenScore_00d4c09c(long param_1)

{
  undefined *puVar1;
  undefined8 uVar2;
  long *plVar3;
  undefined8 uVar4;
  
  puVar1 = PTR_DAT_02ca4020;
  uVar4 = *(undefined8 *)(param_1 + 0x10);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
  FUN_0170af50();
  plVar3 = (long *)FUN_017978d8(uVar4,uVar2,0);
  if (plVar3 != (long *)0x0) {
    if (*plVar3 != *(long *)puVar1) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab08e0();
    }
  }
  *(long **)(param_1 + 0x10) = plVar3;
  return;
}



/* ClaimReward @ 00d4beac */
/* C# metadata: public List<RewardItemData> ClaimReward(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, int tierIndex, bool eliteTiers, int groupId = -1) { } */

void IL2CPP_ClaimReward_00d4beac(long param_1)

{
  undefined8 uVar1;
  undefined8 uVar2;
  long unaff_x19;
  
  *(undefined8 *)(unaff_x19 + 0x28) = *(undefined8 *)(*(long *)(param_1 + 0xb8) + 0x10);
  uVar1 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ceb050);
  FUN_00d4bf54();
  *(undefined8 *)(unaff_x19 + 0x40) = uVar1;
  FUN_019de16c();
  if (((*(byte *)(*(long *)PTR_DAT_02cadb78 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02cadb78 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  uVar1 = FUN_021c20f4(*(undefined8 *)PTR_DAT_02cd7440,1,0);
  uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ce8c18);
  FUN_021c1048(uVar2,uVar1,0);
  *(undefined8 *)(unaff_x19 + 0x38) = uVar2;
  return;
}



/* GetFinalStageReward @ 00d4bd60 */
/* C# metadata: public RewardItemData GetFinalStageReward(ChallengeInstanceData challengeInstance, out bool wasAvailable) { } */

void IL2CPP_GetFinalStageReward_00d4bd60(void)

{
  long *plVar1;
  long lVar2;
  long unaff_x21;
  long *unaff_x22;
  
  do {
    lVar2 = FUN_00aa520c();
    if (unaff_x21 == lVar2) {
      return;
    }
    plVar1 = (long *)FUN_01797b98(lVar2);
    unaff_x21 = lVar2;
  } while ((plVar1 == (long *)0x0) || (*plVar1 == *unaff_x22));
                    /* WARNING: Subroutine does not return */
  FUN_00ab08e0(plVar1);
}



/* GetTierFromInstance @ 00d4bc0c */
/* C# metadata: public RewardTierData GetTierFromInstance(ChallengeInstanceData challengeInstance, RewardTierData tierData) { } */

void IL2CPP_GetTierFromInstance_00d4bc0c(void)

{
  FUN_0170af50();
  FUN_00d4aaac();
  return;
}



/* GetFreeClaimableRewards @ 00d4bb18 */
/* C# metadata: private List<RewardItemData> GetFreeClaimableRewards(ChallengeInstanceData challengeInstance, bool eliteTiers) { } */

undefined8 IL2CPP_GetFreeClaimableRewards_00d4bb18(void)

{
  long unaff_x20;
  
  return *(undefined8 *)(unaff_x20 + 0x78);
}



/* RemoveIfNeeded @ 00d4b958 */
/* C# metadata: public void RemoveIfNeeded(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_RemoveIfNeeded_00d4b958(void)

{
  FUN_00d4b974();
  return;
}



/* GetFreeClaimableRewards @ 00d4b830 */
/* C# metadata: private List<RewardItemData> GetFreeClaimableRewards(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_GetFreeClaimableRewards_00d4b830(void)

{
  undefined8 uVar1;
  long unaff_x19;
  long lVar2;
  undefined8 in_stack_00000008;
  
  if (*(long *)(unaff_x19 + 0x40) != 0) {
    FUN_00f7a594(*(long *)(unaff_x19 + 0x40),in_stack_00000008,1,0);
    lVar2 = *(long *)(unaff_x19 + 0x60);
    uVar1 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
    FUN_0170af50();
    if (lVar2 != 0) {
      FUN_00d4aa0c(lVar2,uVar1);
      FUN_00d4b974();
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetClaimAllRewards @ 00d4b71c */
/* C# metadata: public List<RewardItemData> GetClaimAllRewards(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_GetClaimAllRewards_00d4b71c(void)

{
  undefined *puVar1;
  long lVar2;
  ulong uVar3;
  undefined8 uVar4;
  long unaff_x19;
  undefined8 uVar5;
  undefined8 uStack0000000000000008;
  
  FUN_00f7a594();
  if ((*(long *)(unaff_x19 + 0x38) != 0) &&
     (lVar2 = FUN_013f84a8(*(long *)(unaff_x19 + 0x38),0), lVar2 != 0)) {
    FUN_013fdf10(lVar2,0,0);
    if ((*(long *)(unaff_x19 + 0x48) != 0) &&
       ((lVar2 = FUN_013fe7bc(*(long *)(unaff_x19 + 0x48),0), lVar2 != 0 &&
        (FUN_013fdf10(lVar2,0,0), *(long *)(unaff_x19 + 0x60) != 0)))) {
      uVar3 = FUN_00d4ac0c();
      if ((uVar3 & 1) == 0) {
        if ((*(long *)(unaff_x19 + 0x38) == 0) ||
           (lVar2 = FUN_013f84a8(*(long *)(unaff_x19 + 0x38),0), lVar2 == 0)) goto LAB_00d4b970;
        FUN_013fdf10(lVar2,1,0);
        lVar2 = FUN_00c8a03c(0);
        if (lVar2 == 0) goto LAB_00d4b970;
        uVar5 = FUN_00c37754(lVar2,0);
        if (*(long *)(unaff_x19 + 0x60) == 0) goto LAB_00d4b970;
        uVar4 = *(undefined8 *)(*(long *)(unaff_x19 + 0x60) + 0x18);
        if (((*(byte *)(*(long *)PTR_DAT_02c94b60 + 0x133) >> 2 & 1) != 0) &&
           (*(int *)(*(long *)PTR_DAT_02c94b60 + 0xe0) == 0)) {
          thunk_FUN_00a4b314();
        }
        uVar5 = FUN_01bad03c(uVar5,uVar4,0);
        puVar1 = PTR_DAT_02cb6708;
        lVar2 = *(long *)PTR_DAT_02cb6708;
        if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
          thunk_FUN_00a4b314(lVar2);
          lVar2 = *(long *)puVar1;
        }
        uVar5 = FUN_00cbc200(*(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x10),uVar5,1,0);
        lVar2 = *(long *)(unaff_x19 + 0x38);
        if (lVar2 == 0) goto LAB_00d4b970;
      }
      else {
        if (*(long *)(unaff_x19 + 0x48) == 0) goto LAB_00d4b970;
        FUN_013fdf10(*(long *)(unaff_x19 + 0x48),1,0);
        if (*(long *)(unaff_x19 + 0x60) == 0) goto LAB_00d4b970;
        uVar5 = *(undefined8 *)(*(long *)(unaff_x19 + 0x60) + 0x20);
        lVar2 = FUN_00c8a03c(0);
        if (lVar2 == 0) goto LAB_00d4b970;
        uVar4 = FUN_00c37754(lVar2,0);
        lVar2 = *(long *)PTR_DAT_02c94b60;
        if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
          thunk_FUN_00a4b314(lVar2);
        }
        uVar5 = FUN_01bad03c(uVar5,uVar4,0);
        puVar1 = PTR_DAT_02cb6708;
        lVar2 = *(long *)PTR_DAT_02cb6708;
        if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
          thunk_FUN_00a4b314(lVar2);
          lVar2 = *(long *)puVar1;
        }
        FUN_00ca9fc8(*(undefined8 *)(*(long *)(lVar2 + 0xb8) + 0x10),uVar5,&uStack0000000000000008,2
                     ,0);
        lVar2 = *(long *)(unaff_x19 + 0x40);
        if (lVar2 == 0) goto LAB_00d4b970;
        uVar5 = uStack0000000000000008;
      }
      FUN_00f7a594(lVar2,uVar5,1,0);
      lVar2 = *(long *)(unaff_x19 + 0x60);
      uVar5 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca4020);
      FUN_0170af50();
      if (lVar2 != 0) {
        FUN_00d4aa0c(lVar2,uVar5);
        FUN_00d4b974();
        return;
      }
    }
  }
LAB_00d4b970:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetCurrentSetEndDate @ 00d4b67c */
/* C# metadata: public DateTime GetCurrentSetEndDate(string challengeId) { } */

undefined8 IL2CPP_GetCurrentSetEndDate_00d4b67c(long param_1)

{
  return *(undefined8 *)(param_1 + 0x60);
}



/* GetCurrentChallengesByKind @ 00d4b4d4 */
/* C# metadata: private List<ChallengeInstanceData> GetCurrentChallengesByKind(ChallengeKind kind) { } */

void IL2CPP_GetCurrentChallengesByKind_00d4b4d4(long param_1)

{
  int in_w8;
  undefined8 uVar1;
  long unaff_x19;
  long *unaff_x20;
  
  if (in_w8 == 0) {
    thunk_FUN_00a4b314();
    param_1 = *unaff_x20;
  }
  uVar1 = *(undefined8 *)(*(long *)(param_1 + 0xb8) + 0x18);
  *(undefined4 *)(unaff_x19 + 0x70) = 1;
  *(undefined8 *)(unaff_x19 + 0x20) = uVar1;
  FUN_019de16c();
  return;
}



/* GetCurrentChallenges @ 00d4b468 */
/* C# metadata: public List<ChallengeInstanceData> GetCurrentChallenges() { } */

void IL2CPP_GetCurrentChallenges_00d4b468(long param_1)

{
  long unaff_x19;
  long unaff_x20;
  long unaff_x21;
  undefined1 uStack0000000000000008;
  
  FUN_01193fc0(&uStack0000000000000008,**(undefined8 **)(param_1 + 0x5c0));
  if (unaff_x21 != 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05bc();
  }
  *(undefined8 *)(unaff_x20 + 0x68) = *(undefined8 *)(unaff_x19 + 0x68);
  *(undefined8 *)(unaff_x20 + 0x60) = *(undefined8 *)(unaff_x19 + 0x60);
  return;
}



/* HasPendingChallenge @ 00d4b31c */
/* C# metadata: private bool HasPendingChallenge(ChallengeInstanceData challengeInstance) { } */

long IL2CPP_HasPendingChallenge_00d4b31c(undefined8 *param_1)

{
  undefined *puVar1;
  undefined *puVar2;
  long lVar3;
  undefined8 uVar4;
  ulong uVar5;
  long unaff_x19;
  long lVar6;
  undefined1 uStack0000000000000008;
  undefined8 uStack0000000000000010;
  long lStack0000000000000018;
  
  _uStack0000000000000008 = 0;
  uStack0000000000000010 = 0;
  lStack0000000000000018 = 0;
  lVar3 = thunk_FUN_00a53c50(*param_1);
  func_0x00d4b48c();
  if (lVar3 == 0) {
LAB_00d4b440:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  *(undefined8 *)(lVar3 + 0x10) = *(undefined8 *)(unaff_x19 + 0x10);
  *(undefined8 *)(lVar3 + 0x40) = *(undefined8 *)(unaff_x19 + 0x40);
  *(undefined8 *)(lVar3 + 0x48) = *(undefined8 *)(unaff_x19 + 0x48);
  *(undefined8 *)(lVar3 + 0x50) = *(undefined8 *)(unaff_x19 + 0x50);
  *(undefined8 *)(lVar3 + 0x18) = *(undefined8 *)(unaff_x19 + 0x18);
  if (*(long *)(unaff_x19 + 0x58) != 0) {
    uVar4 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca7748);
    FUN_01ff4450(uVar4,*(undefined8 *)PTR_DAT_02ccfb60);
    *(undefined8 *)(lVar3 + 0x58) = uVar4;
    if (*(long *)(unaff_x19 + 0x58) == 0) goto LAB_00d4b440;
    FUN_01ff5f28(&uStack0000000000000008,*(long *)(unaff_x19 + 0x58),*(undefined8 *)PTR_DAT_02cb2188
                );
    puVar2 = PTR_DAT_02cc1b50;
    puVar1 = PTR_DAT_02cb7b00;
                    /* try { // try from 00d4b3c0 to 00d4b3c7 has its CatchHandler @ 00d4b44c */
    while (uVar5 = FUN_01193fc4(&uStack0000000000000008,*(undefined8 *)puVar2), (uVar5 & 1) != 0) {
      if (lStack0000000000000018 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4b438 to 00d4b43b has its CatchHandler @ 00d4b448 */
        FUN_00ab05f0();
      }
      lVar6 = *(long *)(lVar3 + 0x58);
                    /* try { // try from 00d4b3d8 to 00d4b3f3 has its CatchHandler @ 00d4b450 */
      uVar4 = FUN_00d6c88c(lStack0000000000000018,0);
      if (lVar6 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4b43c to 00d4b43f has its CatchHandler @ 00d4b444 */
        FUN_00ab05f0(uVar4,uVar4);
      }
      FUN_01ff50b0(lVar6,uVar4,*(undefined8 *)puVar1);
    }
    FUN_01193fc0(&uStack0000000000000008,*(undefined8 *)PTR_DAT_02caf5c0);
  }
  *(undefined8 *)(lVar3 + 0x68) = *(undefined8 *)(unaff_x19 + 0x68);
  *(undefined8 *)(lVar3 + 0x60) = *(undefined8 *)(unaff_x19 + 0x60);
  return lVar3;
}



/* SkipStage @ 00d4b210 */
/* C# metadata: public void SkipStage(Currency skipPrice, Action<PurchaseEventData> purchaseCallback) { } */

undefined8 IL2CPP_SkipStage_00d4b210(void)

{
  byte bVar1;
  undefined8 uVar2;
  long unaff_x19;
  long *unaff_x20;
  
  bVar1 = *(byte *)(*(long *)PTR_DAT_02cb3aa8 + 300);
  if ((*(byte *)(*unaff_x20 + 300) < bVar1) ||
     (*(long *)(*(long *)(*unaff_x20 + 200) + (ulong)bVar1 * 8 + -8) != *(long *)PTR_DAT_02cb3aa8))
  {
    return 1;
  }
  if (unaff_x20 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar2 = FUN_01c23264(*(undefined8 *)(unaff_x19 + 0x10),unaff_x20[2],2,0);
  return uVar2;
}



/* CompareChallenges @ 00d4b198 */
/* C# metadata: private int CompareChallenges(ChallengeInstanceData challenge1, ChallengeInstanceData challenge2) { } */

void IL2CPP_CompareChallenges_00d4b198(void)

{
  undefined8 uVar1;
  long unaff_x19;
  
  uVar1 = FUN_01c259c4();
  *(undefined8 *)(unaff_x19 + 0x40) = uVar1;
  return;
}



/* SortChallenges @ 00d4b0dc */
/* C# metadata: public void SortChallenges(List<ChallengeInstanceData> challenges) { } */

void IL2CPP_SortChallenges_00d4b0dc(void)

{
  undefined4 uVar1;
  long lVar2;
  undefined8 uVar3;
  long unaff_x19;
  long unaff_x21;
  long unaff_x22;
  long lVar4;
  undefined8 *unaff_x24;
  
  thunk_FUN_00a4b314();
  uVar1 = FUN_0165f9fc();
  *(undefined4 *)(unaff_x21 + 0x20) = uVar1;
  if (*(uint *)(unaff_x22 + 0x18) < 3) {
LAB_00d4b1c8:
    uVar3 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
    FUN_00ab05bc(uVar3,0);
  }
  lVar4 = *(long *)(unaff_x22 + 0x30);
  lVar2 = FUN_00ab0530(*unaff_x24,1);
  if (lVar2 != 0) {
    if (*(int *)(lVar2 + 0x18) == 0) goto LAB_00d4b1c8;
    *(undefined2 *)(lVar2 + 0x20) = 0x3d;
    if ((lVar4 != 0) && (lVar2 = FUN_01c21520(lVar4,lVar2,0), lVar2 != 0)) {
      if (*(uint *)(lVar2 + 0x18) < 2) goto LAB_00d4b1c8;
      uVar1 = FUN_0165f9fc(*(undefined8 *)(lVar2 + 0x28),0);
      *(undefined4 *)(unaff_x21 + 0x24) = uVar1;
      *(long *)(unaff_x19 + 0x68) = unaff_x21;
      lVar4 = *(long *)(unaff_x19 + 0x40);
      lVar2 = thunk_FUN_0148d58c();
      if (lVar2 != 0) {
        uVar3 = FUN_0186ec20(lVar2,0);
        uVar3 = FUN_01c19c44(uVar3,*(undefined8 *)PTR_DAT_02cb1f90,0);
        if (lVar4 != 0) {
          uVar3 = FUN_01c259c4(lVar4,uVar3,*(undefined8 *)PTR_DAT_02cada60,0);
          *(undefined8 *)(unaff_x19 + 0x40) = uVar3;
          return;
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetAllChallenges @ 00d4b070 */
/* C# metadata: public List<ChallengeInstanceData> GetAllChallenges() { } */

void IL2CPP_GetAllChallenges_00d4b070(void)

{
  undefined4 uVar1;
  long lVar2;
  long unaff_x19;
  long unaff_x21;
  long unaff_x22;
  long lVar3;
  undefined8 uVar4;
  undefined8 *unaff_x24;
  
  lVar3 = *(long *)(unaff_x22 + 0x28);
  lVar2 = FUN_00ab0530(*unaff_x24,1);
  if (lVar2 == 0) {
LAB_00d4b1c4:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  if (*(int *)(lVar2 + 0x18) != 0) {
    *(undefined2 *)(lVar2 + 0x20) = 0x3d;
    if ((lVar3 == 0) || (lVar2 = FUN_01c21520(lVar3,lVar2,0), lVar2 == 0)) goto LAB_00d4b1c4;
    if (1 < *(uint *)(lVar2 + 0x18)) {
      uVar4 = *(undefined8 *)(lVar2 + 0x28);
      lVar2 = *(long *)PTR_DAT_02cdabe0;
      if (((*(byte *)(lVar2 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar2 + 0xe0) == 0)) {
        thunk_FUN_00a4b314(lVar2);
      }
      uVar1 = FUN_0165f9fc(uVar4,0);
      *(undefined4 *)(unaff_x21 + 0x20) = uVar1;
      if (2 < *(uint *)(unaff_x22 + 0x18)) {
        lVar3 = *(long *)(unaff_x22 + 0x30);
        lVar2 = FUN_00ab0530(*unaff_x24,1);
        if (lVar2 != 0) {
          if (*(int *)(lVar2 + 0x18) == 0) goto LAB_00d4b1c8;
          *(undefined2 *)(lVar2 + 0x20) = 0x3d;
          if ((lVar3 != 0) && (lVar2 = FUN_01c21520(lVar3,lVar2,0), lVar2 != 0)) {
            if (*(uint *)(lVar2 + 0x18) < 2) goto LAB_00d4b1c8;
            uVar1 = FUN_0165f9fc(*(undefined8 *)(lVar2 + 0x28),0);
            *(undefined4 *)(unaff_x21 + 0x24) = uVar1;
            *(long *)(unaff_x19 + 0x68) = unaff_x21;
            lVar3 = *(long *)(unaff_x19 + 0x40);
            lVar2 = thunk_FUN_0148d58c();
            if (lVar2 != 0) {
              uVar4 = FUN_0186ec20(lVar2,0);
              uVar4 = FUN_01c19c44(uVar4,*(undefined8 *)PTR_DAT_02cb1f90,0);
              if (lVar3 != 0) {
                uVar4 = FUN_01c259c4(lVar3,uVar4,*(undefined8 *)PTR_DAT_02cada60,0);
                *(undefined8 *)(unaff_x19 + 0x40) = uVar4;
                return;
              }
            }
          }
        }
        goto LAB_00d4b1c4;
      }
    }
  }
LAB_00d4b1c8:
  uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar4,0);
}



/* GetActiveChallenges @ 00d4aea4 */
/* C# metadata: public List<ChallengeInstanceData> GetActiveChallenges() { } */

void IL2CPP_GetActiveChallenges_00d4aea4(long param_1,undefined8 param_2)

{
  undefined *puVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  long lVar5;
  ulong uVar6;
  long *plVar7;
  long lVar8;
  long lVar9;
  long lVar10;
  long unaff_x19;
  long unaff_x21;
  long lVar11;
  
  FUN_01c19c44(param_2,**(undefined8 **)(param_1 + 0xc38),0);
  if (unaff_x21 != 0) {
    uVar4 = FUN_01c259c4();
    *(undefined8 *)(unaff_x19 + 0x40) = uVar4;
    puVar1 = PTR_DAT_02cb3aa8;
    if ((*(long *)(unaff_x19 + 0x68) != 0) || (*(long *)(unaff_x19 + 0x60) != 0)) {
      return;
    }
    lVar5 = *(long *)PTR_DAT_02cb3aa8;
    if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      lVar5 = *(long *)puVar1;
    }
    lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 8);
    if (lVar5 != 0) {
      uVar6 = FUN_01a02e10(lVar5,*(undefined8 *)(unaff_x19 + 0x40),0);
      if ((uVar6 & 1) == 0) {
        return;
      }
      lVar5 = *(long *)puVar1;
      if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
        thunk_FUN_00a4b314();
        lVar5 = *(long *)puVar1;
      }
      lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 8);
      if (((lVar5 != 0) &&
          (plVar7 = (long *)FUN_01a03318(lVar5,*(undefined8 *)(unaff_x19 + 0x40),0),
          plVar7 != (long *)0x0)) &&
         (lVar5 = (**(code **)(*plVar7 + 0x188))(plVar7,*(undefined8 *)(*plVar7 + 400)), lVar5 != 0)
         ) {
        iVar2 = FUN_0148d560(lVar5,0);
        if (iVar2 == 3) {
          lVar8 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cdb030);
          FUN_00e12a5c(lVar8,0);
          lVar9 = thunk_FUN_0148d58c(lVar5,1,0);
          if (lVar9 == 0) goto LAB_00d4b1c4;
          lVar9 = FUN_0186ec20(lVar9,0);
          puVar1 = PTR_DAT_02cb6040;
          lVar10 = FUN_00ab0530(*(undefined8 *)PTR_DAT_02cb6040,1);
          if (lVar10 == 0) goto LAB_00d4b1c4;
          if (*(int *)(lVar10 + 0x18) == 0) goto LAB_00d4b1c8;
          *(undefined2 *)(lVar10 + 0x20) = 0x20;
          if ((lVar9 == 0) || (lVar9 = FUN_01c21520(lVar9,lVar10,0), lVar9 == 0)) goto LAB_00d4b1c4;
          if (*(int *)(lVar9 + 0x18) == 0) goto LAB_00d4b1c8;
          lVar11 = *(long *)(lVar9 + 0x20);
          lVar10 = FUN_00ab0530(*(undefined8 *)puVar1,1);
          if (lVar10 == 0) goto LAB_00d4b1c4;
          if (*(int *)(lVar10 + 0x18) == 0) goto LAB_00d4b1c8;
          *(undefined2 *)(lVar10 + 0x20) = 0x3d;
          if ((lVar11 == 0) || (lVar10 = FUN_01c21520(lVar11,lVar10,0), lVar10 == 0))
          goto LAB_00d4b1c4;
          if (*(uint *)(lVar10 + 0x18) < 2) goto LAB_00d4b1c8;
          if (lVar8 == 0) goto LAB_00d4b1c4;
          *(undefined8 *)(lVar8 + 0x10) = *(undefined8 *)(lVar10 + 0x28);
          if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_00d4b1c8;
          lVar11 = *(long *)(lVar9 + 0x28);
          lVar10 = FUN_00ab0530(*(undefined8 *)puVar1,1);
          if (lVar10 == 0) goto LAB_00d4b1c4;
          if (*(int *)(lVar10 + 0x18) == 0) goto LAB_00d4b1c8;
          *(undefined2 *)(lVar10 + 0x20) = 0x3d;
          if ((lVar11 == 0) || (lVar10 = FUN_01c21520(lVar11,lVar10,0), lVar10 == 0))
          goto LAB_00d4b1c4;
          if (*(uint *)(lVar10 + 0x18) < 2) {
LAB_00d4b1c8:
            uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
            FUN_00ab05bc(uVar4,0);
          }
          uVar4 = *(undefined8 *)(lVar10 + 0x28);
          lVar10 = *(long *)PTR_DAT_02cdabe0;
          if (((*(byte *)(lVar10 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar10 + 0xe0) == 0)) {
            thunk_FUN_00a4b314(lVar10);
          }
          uVar3 = FUN_0165f9fc(uVar4,0);
          *(undefined4 *)(lVar8 + 0x20) = uVar3;
          if (*(uint *)(lVar9 + 0x18) < 3) goto LAB_00d4b1c8;
          lVar10 = *(long *)(lVar9 + 0x30);
          lVar9 = FUN_00ab0530(*(undefined8 *)puVar1,1);
          if (lVar9 == 0) goto LAB_00d4b1c4;
          if (*(int *)(lVar9 + 0x18) == 0) goto LAB_00d4b1c8;
          *(undefined2 *)(lVar9 + 0x20) = 0x3d;
          if ((lVar10 == 0) || (lVar9 = FUN_01c21520(lVar10,lVar9,0), lVar9 == 0))
          goto LAB_00d4b1c4;
          if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_00d4b1c8;
          uVar3 = FUN_0165f9fc(*(undefined8 *)(lVar9 + 0x28),0);
          *(undefined4 *)(lVar8 + 0x24) = uVar3;
          *(long *)(unaff_x19 + 0x68) = lVar8;
        }
        lVar8 = *(long *)(unaff_x19 + 0x40);
        lVar5 = thunk_FUN_0148d58c(lVar5,0,0);
        if (lVar5 != 0) {
          uVar4 = FUN_0186ec20(lVar5,0);
          uVar4 = FUN_01c19c44(uVar4,*(undefined8 *)PTR_DAT_02cb1f90,0);
          if (lVar8 != 0) {
            uVar4 = FUN_01c259c4(lVar8,uVar4,*(undefined8 *)PTR_DAT_02cada60,0);
            *(undefined8 *)(unaff_x19 + 0x40) = uVar4;
            return;
          }
        }
      }
    }
  }
LAB_00d4b1c4:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* GetMainChallenges @ 00d4ad08 */
/* C# metadata: public List<ChallengeInstanceData> GetMainChallenges() { } */

void IL2CPP_GetMainChallenges_00d4ad08(void)

{
  undefined *puVar1;
  int iVar2;
  undefined4 uVar3;
  ulong uVar4;
  long lVar5;
  long *plVar6;
  long lVar7;
  undefined8 uVar8;
  long lVar9;
  long lVar10;
  long unaff_x19;
  long unaff_x20;
  long lVar11;
  
  thunk_FUN_00a52b84();
  thunk_FUN_00a52b84(PTR_DAT_02c9aee8);
  thunk_FUN_00a52b84(PTR_DAT_02cc9c38);
  *(undefined1 *)(unaff_x20 + 0xe6b) = 1;
  uVar4 = FUN_01c2135c(*(undefined8 *)(unaff_x19 + 0x40),0);
  if ((uVar4 & 1) != 0) {
    return;
  }
  uVar4 = FUN_01c2135c(*(undefined8 *)(unaff_x19 + 0x48),0);
  if (((uVar4 & 1) != 0) &&
     (uVar4 = FUN_01c2135c(*(undefined8 *)(unaff_x19 + 0x50),0), puVar1 = PTR_DAT_02cb3aa8,
     (uVar4 & 1) != 0)) {
    lVar5 = *(long *)PTR_DAT_02cb3aa8;
    if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      lVar5 = *(long *)puVar1;
    }
    if (**(long **)(lVar5 + 0xb8) == 0) goto LAB_00d4b1c4;
    uVar4 = FUN_01a02e10(**(long **)(lVar5 + 0xb8),*(undefined8 *)(unaff_x19 + 0x40),0);
    if ((uVar4 & 1) == 0) goto LAB_00d4aed8;
    lVar5 = *(long *)puVar1;
    if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      lVar5 = *(long *)puVar1;
    }
    if (((**(long **)(lVar5 + 0xb8) == 0) ||
        (plVar6 = (long *)FUN_01a03318(**(long **)(lVar5 + 0xb8),*(undefined8 *)(unaff_x19 + 0x40),0
                                      ), plVar6 == (long *)0x0)) ||
       (lVar5 = (**(code **)(*plVar6 + 0x188))(plVar6,*(undefined8 *)(*plVar6 + 400)), lVar5 == 0))
    goto LAB_00d4b1c4;
    iVar2 = FUN_0148d560(lVar5,0);
    if (iVar2 == 2) {
      lVar7 = thunk_FUN_0148d58c(lVar5,1,0);
      if (lVar7 == 0) goto LAB_00d4b1c4;
      uVar8 = FUN_0186ec20(lVar7,0);
      *(undefined8 *)(unaff_x19 + 0x48) = uVar8;
      lVar7 = FUN_00c8db64(0);
      if (lVar7 == 0) goto LAB_00d4b1c4;
      uVar8 = FUN_00d43b20(lVar7,*(undefined8 *)PTR_DAT_02c9aee8);
LAB_00d4ae7c:
      *(undefined8 *)(unaff_x19 + 0x50) = uVar8;
    }
    else if (iVar2 == 3) {
      lVar7 = thunk_FUN_0148d58c(lVar5,1,0);
      if (lVar7 == 0) goto LAB_00d4b1c4;
      uVar8 = FUN_0186ec20(lVar7,0);
      *(undefined8 *)(unaff_x19 + 0x48) = uVar8;
      lVar7 = thunk_FUN_0148d58c(lVar5,2,0);
      if (lVar7 == 0) goto LAB_00d4b1c4;
      uVar8 = FUN_0186ec20(lVar7,0);
      goto LAB_00d4ae7c;
    }
    lVar7 = *(long *)(unaff_x19 + 0x40);
    lVar5 = thunk_FUN_0148d58c(lVar5,0,0);
    if (lVar5 == 0) goto LAB_00d4b1c4;
    uVar8 = FUN_0186ec20(lVar5,0);
    uVar8 = FUN_01c19c44(uVar8,*(undefined8 *)PTR_DAT_02cc9c38,0);
    if (lVar7 == 0) goto LAB_00d4b1c4;
    uVar8 = FUN_01c259c4(lVar7,uVar8,*(undefined8 *)PTR_DAT_02cada60,0);
    *(undefined8 *)(unaff_x19 + 0x40) = uVar8;
  }
LAB_00d4aed8:
  puVar1 = PTR_DAT_02cb3aa8;
  if ((*(long *)(unaff_x19 + 0x68) != 0) || (*(long *)(unaff_x19 + 0x60) != 0)) {
    return;
  }
  lVar5 = *(long *)PTR_DAT_02cb3aa8;
  if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
    lVar5 = *(long *)puVar1;
  }
  lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 8);
  if (lVar5 != 0) {
    uVar4 = FUN_01a02e10(lVar5,*(undefined8 *)(unaff_x19 + 0x40),0);
    if ((uVar4 & 1) == 0) {
      return;
    }
    lVar5 = *(long *)puVar1;
    if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      lVar5 = *(long *)puVar1;
    }
    lVar5 = *(long *)(*(long *)(lVar5 + 0xb8) + 8);
    if (((lVar5 != 0) &&
        (plVar6 = (long *)FUN_01a03318(lVar5,*(undefined8 *)(unaff_x19 + 0x40),0),
        plVar6 != (long *)0x0)) &&
       (lVar5 = (**(code **)(*plVar6 + 0x188))(plVar6,*(undefined8 *)(*plVar6 + 400)), lVar5 != 0))
    {
      iVar2 = FUN_0148d560(lVar5,0);
      if (iVar2 == 3) {
        lVar7 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cdb030);
        FUN_00e12a5c(lVar7,0);
        lVar9 = thunk_FUN_0148d58c(lVar5,1,0);
        if (lVar9 == 0) goto LAB_00d4b1c4;
        lVar9 = FUN_0186ec20(lVar9,0);
        puVar1 = PTR_DAT_02cb6040;
        lVar10 = FUN_00ab0530(*(undefined8 *)PTR_DAT_02cb6040,1);
        if (lVar10 == 0) goto LAB_00d4b1c4;
        if (*(int *)(lVar10 + 0x18) == 0) goto LAB_00d4b1c8;
        *(undefined2 *)(lVar10 + 0x20) = 0x20;
        if ((lVar9 == 0) || (lVar9 = FUN_01c21520(lVar9,lVar10,0), lVar9 == 0)) goto LAB_00d4b1c4;
        if (*(int *)(lVar9 + 0x18) == 0) goto LAB_00d4b1c8;
        lVar11 = *(long *)(lVar9 + 0x20);
        lVar10 = FUN_00ab0530(*(undefined8 *)puVar1,1);
        if (lVar10 == 0) goto LAB_00d4b1c4;
        if (*(int *)(lVar10 + 0x18) == 0) goto LAB_00d4b1c8;
        *(undefined2 *)(lVar10 + 0x20) = 0x3d;
        if ((lVar11 == 0) || (lVar10 = FUN_01c21520(lVar11,lVar10,0), lVar10 == 0))
        goto LAB_00d4b1c4;
        if (*(uint *)(lVar10 + 0x18) < 2) goto LAB_00d4b1c8;
        if (lVar7 == 0) goto LAB_00d4b1c4;
        *(undefined8 *)(lVar7 + 0x10) = *(undefined8 *)(lVar10 + 0x28);
        if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_00d4b1c8;
        lVar11 = *(long *)(lVar9 + 0x28);
        lVar10 = FUN_00ab0530(*(undefined8 *)puVar1,1);
        if (lVar10 == 0) goto LAB_00d4b1c4;
        if (*(int *)(lVar10 + 0x18) == 0) goto LAB_00d4b1c8;
        *(undefined2 *)(lVar10 + 0x20) = 0x3d;
        if ((lVar11 == 0) || (lVar10 = FUN_01c21520(lVar11,lVar10,0), lVar10 == 0))
        goto LAB_00d4b1c4;
        if (*(uint *)(lVar10 + 0x18) < 2) {
LAB_00d4b1c8:
          uVar8 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
          FUN_00ab05bc(uVar8,0);
        }
        uVar8 = *(undefined8 *)(lVar10 + 0x28);
        lVar10 = *(long *)PTR_DAT_02cdabe0;
        if (((*(byte *)(lVar10 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar10 + 0xe0) == 0)) {
          thunk_FUN_00a4b314(lVar10);
        }
        uVar3 = FUN_0165f9fc(uVar8,0);
        *(undefined4 *)(lVar7 + 0x20) = uVar3;
        if (*(uint *)(lVar9 + 0x18) < 3) goto LAB_00d4b1c8;
        lVar10 = *(long *)(lVar9 + 0x30);
        lVar9 = FUN_00ab0530(*(undefined8 *)puVar1,1);
        if (lVar9 == 0) goto LAB_00d4b1c4;
        if (*(int *)(lVar9 + 0x18) == 0) goto LAB_00d4b1c8;
        *(undefined2 *)(lVar9 + 0x20) = 0x3d;
        if ((lVar10 == 0) || (lVar9 = FUN_01c21520(lVar10,lVar9,0), lVar9 == 0)) goto LAB_00d4b1c4;
        if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_00d4b1c8;
        uVar3 = FUN_0165f9fc(*(undefined8 *)(lVar9 + 0x28),0);
        *(undefined4 *)(lVar7 + 0x24) = uVar3;
        *(long *)(unaff_x19 + 0x68) = lVar7;
      }
      lVar7 = *(long *)(unaff_x19 + 0x40);
      lVar5 = thunk_FUN_0148d58c(lVar5,0,0);
      if (lVar5 != 0) {
        uVar8 = FUN_0186ec20(lVar5,0);
        uVar8 = FUN_01c19c44(uVar8,*(undefined8 *)PTR_DAT_02cb1f90,0);
        if (lVar7 != 0) {
          uVar8 = FUN_01c259c4(lVar7,uVar8,*(undefined8 *)PTR_DAT_02cada60,0);
          *(undefined8 *)(unaff_x19 + 0x40) = uVar8;
          return;
        }
      }
    }
  }
LAB_00d4b1c4:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* IsRelatedChallenge @ 00d4aba0 */
/* C# metadata: private bool IsRelatedChallenge(ChallengeInstanceData challenge) { } */

void IL2CPP_IsRelatedChallenge_00d4aba0(void)

{
  return;
}



/* GetActiveMainChallenges @ 00d4a990 */
/* C# metadata: public List<ChallengeInstanceData> GetActiveMainChallenges() { } */

void IL2CPP_GetActiveMainChallenges_00d4a990(long param_1)

{
  undefined8 uVar1;
  
  if ((DAT_02eb3e66 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cd3590);
    thunk_FUN_00a52b84(PTR_DAT_02ce0340);
    DAT_02eb3e66 = 1;
  }
  *(undefined4 *)(param_1 + 0x38) = 0x43160000;
  uVar1 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ce0340);
  FUN_01ff4450(uVar1,*(undefined8 *)PTR_DAT_02cd3590);
  *(undefined8 *)(param_1 + 0x58) = uVar1;
  FUN_01696358(param_1,0);
  return;
}



/* HasCurrentChallenge @ 00d4a980 */
/* C# metadata: public bool HasCurrentChallenge() { } */

void IL2CPP_HasCurrentChallenge_00d4a980(void)

{
  return;
}



/* GetCurrentChallenge @ 00d4a978 */
/* C# metadata: public ChallengeInstanceData GetCurrentChallenge() { } */

void IL2CPP_GetCurrentChallenge_00d4a978(void)

{
  return;
}



/* SetCurrentChallenge @ 00d4a884 */
/* C# metadata: public void SetCurrentChallenge(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_SetCurrentChallenge_00d4a884(ulong param_1,long param_2,long param_3)

{
  undefined *puVar1;
  ulong uVar2;
  long lVar3;
  long *plVar4;
  long unaff_x21;
  undefined8 uVar5;
  
  if ((param_1 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cda770);
    *(undefined1 *)(unaff_x21 + 0xe65) = 1;
  }
  puVar1 = PTR_DAT_02cda770;
  if (((*(byte *)(*(long *)PTR_DAT_02cda770 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02cda770 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  uVar2 = FUN_01691f48(param_3,0,0);
  if ((uVar2 & 1) == 0) {
    lVar3 = *(long *)puVar1;
    if (((*(byte *)(lVar3 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar3 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
    }
    uVar2 = FUN_01691f48(param_2,0,0);
    if ((uVar2 & 1) == 0) {
      lVar3 = FUN_013f84a8(param_2,0);
      if (lVar3 != 0) {
        uVar2 = FUN_013fdfa0(lVar3,0);
        if ((uVar2 & 1) == 0) {
          return;
        }
        if (param_3 != 0) {
          lVar3 = *(long *)puVar1;
          uVar5 = *(undefined8 *)(param_3 + 0x30);
          if (((*(byte *)(lVar3 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar3 + 0xe0) == 0)) {
            thunk_FUN_00a4b314();
          }
          uVar2 = FUN_01697b5c(uVar5,0,0);
          if ((uVar2 & 1) == 0) {
            return;
          }
          plVar4 = *(long **)(param_3 + 0x30);
          if (plVar4 != (long *)0x0) {
                    /* WARNING: Could not recover jumptable at 0x00d4a974. Too many branches */
                    /* WARNING: Treating indirect jump as call */
            (**(code **)(*plVar4 + 0x178))
                      (plVar4,*(undefined8 *)(param_2 + 0x40),*(undefined8 *)(*plVar4 + 0x180));
            return;
          }
        }
      }
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
  }
  return;
}



/* SetCurrentChallengeFinish @ 00d4a740 */
/* C# metadata: public void SetCurrentChallengeFinish(RunSessionData runSessionData) { } */

void IL2CPP_SetCurrentChallengeFinish_00d4a740
               (undefined1 param_1 [16],undefined8 param_2,undefined8 param_3)

{
  ulong uVar1;
  long lVar2;
  long unaff_x19;
  long unaff_x20;
  float fVar3;
  undefined8 uVar4;
  float fVar5;
  
  if (*(long *)(unaff_x19 + 0x40) != 0) {
    uVar1 = FUN_0103b660(*(long *)(unaff_x19 + 0x40),0);
    if ((uVar1 & 1) != 0) {
      return;
    }
    if (*(long *)(unaff_x19 + 0x40) != 0) {
      uVar1 = FUN_01035b14(*(long *)(unaff_x19 + 0x40),0);
      if ((uVar1 & 1) != 0) {
        return;
      }
      if (((*(long *)(unaff_x19 + 0x48) != 0) &&
          (lVar2 = *(long *)(*(long *)(unaff_x19 + 0x48) + 0xb0), lVar2 != 0)) &&
         (lVar2 = *(long *)(lVar2 + 0x58), lVar2 != 0)) {
        FUN_00f08050(lVar2,*(undefined8 *)(unaff_x19 + 0x30),0);
        if (*(long *)(unaff_x19 + 0x40) != 0) {
          uVar4 = FUN_0103b6a0(*(long *)(unaff_x19 + 0x40),0);
          if (*(long *)(unaff_x19 + 0x40) != 0) {
            fVar5 = *(float *)(unaff_x19 + 0x38);
            fVar3 = (float)FUN_010360fc(*(long *)(unaff_x19 + 0x40),0);
            thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cdd5e0);
            FUN_0114af3c();
            if (unaff_x20 != 0) {
              FUN_00d49e40(uVar4,param_2,param_3,fVar5 * fVar3);
              return;
            }
          }
        }
      }
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* DisableCurrentChallenge @ 00d4a724 */
/* C# metadata: public void DisableCurrentChallenge() { } */

void IL2CPP_DisableCurrentChallenge_00d4a724
               (undefined1 param_1 [16],undefined8 param_2,undefined8 param_3)

{
  ulong uVar1;
  long lVar2;
  long unaff_x19;
  long unaff_x20;
  float fVar3;
  undefined8 uVar4;
  float fVar5;
  
  uVar1 = FUN_01691f48();
  if ((uVar1 & 1) != 0) {
    return;
  }
  if (*(char *)(unaff_x19 + 0x50) != '\0') {
    if (*(long *)(unaff_x19 + 0x40) == 0) goto LAB_00d4a868;
    uVar1 = FUN_0103b660(*(long *)(unaff_x19 + 0x40),0);
    if ((uVar1 & 1) != 0) {
      return;
    }
    if (*(long *)(unaff_x19 + 0x40) == 0) goto LAB_00d4a868;
    uVar1 = FUN_01035b14(*(long *)(unaff_x19 + 0x40),0);
    if ((uVar1 & 1) != 0) {
      return;
    }
  }
  if (((*(long *)(unaff_x19 + 0x48) != 0) &&
      (lVar2 = *(long *)(*(long *)(unaff_x19 + 0x48) + 0xb0), lVar2 != 0)) &&
     (lVar2 = *(long *)(lVar2 + 0x58), lVar2 != 0)) {
    FUN_00f08050(lVar2,*(undefined8 *)(unaff_x19 + 0x30),0);
    if (*(long *)(unaff_x19 + 0x40) != 0) {
      uVar4 = FUN_0103b6a0(*(long *)(unaff_x19 + 0x40),0);
      if (*(long *)(unaff_x19 + 0x40) != 0) {
        fVar5 = *(float *)(unaff_x19 + 0x38);
        fVar3 = (float)FUN_010360fc(*(long *)(unaff_x19 + 0x40),0);
        thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cdd5e0);
        FUN_0114af3c();
        if (unaff_x20 != 0) {
          FUN_00d49e40(uVar4,param_2,param_3,fVar5 * fVar3);
          return;
        }
      }
    }
  }
LAB_00d4a868:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* NeedsToClaimPreviousChallenge @ 00d4a664 */
/* C# metadata: public bool NeedsToClaimPreviousChallenge(ChallengeInstanceData challengeInstance) { } */

void IL2CPP_NeedsToClaimPreviousChallenge_00d4a664
               (undefined1 param_1 [16],undefined8 param_2,undefined8 param_3,long param_4,
               long param_5)

{
  char cVar1;
  long lVar2;
  ulong uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  long lVar6;
  float fVar7;
  undefined8 uVar8;
  float fVar9;
  
  if ((DAT_02eb3e64 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02c91488);
    thunk_FUN_00a52b84(PTR_DAT_02cdd5e0);
    thunk_FUN_00a52b84(PTR_DAT_02ca50e8);
    thunk_FUN_00a52b84(PTR_DAT_02ccb238);
    thunk_FUN_00a52b84(PTR_DAT_02cda770);
    DAT_02eb3e64 = 1;
  }
  if ((param_5 == 0) || (lVar2 = FUN_013f84a8(param_5,0), lVar2 == 0)) goto LAB_00d4a868;
  lVar2 = FUN_01020e2c(lVar2,*(undefined8 *)PTR_DAT_02ca50e8);
  lVar6 = *(long *)PTR_DAT_02cda770;
  if (((*(byte *)(lVar6 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar6 + 0xe0) == 0)) {
    thunk_FUN_00a4b314(lVar6);
  }
  uVar3 = FUN_01691f48(lVar2,0,0);
  if ((uVar3 & 1) != 0) {
    return;
  }
  if (*(char *)(param_4 + 0x50) != '\0') {
    if (*(long *)(param_4 + 0x40) == 0) goto LAB_00d4a868;
    uVar3 = FUN_0103b660(*(long *)(param_4 + 0x40),0);
    if ((uVar3 & 1) != 0) {
      return;
    }
    if (*(long *)(param_4 + 0x40) == 0) goto LAB_00d4a868;
    uVar3 = FUN_01035b14(*(long *)(param_4 + 0x40),0);
    if ((uVar3 & 1) != 0) {
      return;
    }
  }
  if (((*(long *)(param_4 + 0x48) != 0) &&
      (lVar6 = *(long *)(*(long *)(param_4 + 0x48) + 0xb0), lVar6 != 0)) &&
     (lVar6 = *(long *)(lVar6 + 0x58), lVar6 != 0)) {
    uVar4 = FUN_00f08050(lVar6,*(undefined8 *)(param_4 + 0x30),0);
    if (*(long *)(param_4 + 0x40) != 0) {
      uVar8 = FUN_0103b6a0(*(long *)(param_4 + 0x40),0);
      if (*(long *)(param_4 + 0x40) != 0) {
        fVar9 = *(float *)(param_4 + 0x38);
        fVar7 = (float)FUN_010360fc(*(long *)(param_4 + 0x40),0);
        cVar1 = *(char *)(param_4 + 0x50);
        uVar5 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cdd5e0);
        FUN_0114af3c(uVar5,param_4,*(undefined8 *)PTR_DAT_02ccb238,*(undefined8 *)PTR_DAT_02c91488);
        if (lVar2 != 0) {
          FUN_00d49e40(uVar8,param_2,param_3,fVar9 * fVar7,lVar2,uVar4,cVar1 != '\0',uVar5);
          return;
        }
      }
    }
  }
LAB_00d4a868:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* TryGetChallenge @ 00d4a5fc */
/* C# metadata: public bool TryGetChallenge(string challengeId, out ChallengeInstanceData challengeInstanceData) { } */

void IL2CPP_TryGetChallenge_00d4a5fc(void)

{
  FUN_013f4ff8(*(undefined8 *)PTR_DAT_02cb3608,0);
  return;
}



/* GetRoundedScoreRequirement @ 00d4a5a0 */
/* C# metadata: public int GetRoundedScoreRequirement(int baseRequirementScore, float multiplier, int rounding) { } */

void IL2CPP_GetRoundedScoreRequirement_00d4a5a0
               (undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  ulong uVar1;
  long unaff_x19;
  
  uVar1 = FUN_01ff54fc(param_2,param_3,*param_1);
  if ((uVar1 & 1) == 0) {
    if (((*(byte *)(*(long *)PTR_DAT_02cb74f0 + 0x133) >> 2 & 1) != 0) &&
       (*(int *)(*(long *)PTR_DAT_02cb74f0 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
    }
    FUN_013f4ff8(*(undefined8 *)PTR_DAT_02cb3608,0);
    return;
  }
  if (*(long *)(unaff_x19 + 0x58) == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01ff6a50();
  FUN_00d4a4d0();
  return;
}



/* MergeAllRequirements @ 00d4a3d8 */
/* C# metadata: private void MergeAllRequirements(ChallengeData challengeData, ChallengeSetEntry challengeSetEntry, out ChallengeRequirements allRequirements) { } */

void IL2CPP_MergeAllRequirements_00d4a3d8(void)

{
  FUN_00d5aad4();
  return;
}



/* BuildChallengeAndRelatedFromGameData @ 00d4a354 */
/* C# metadata: private bool BuildChallengeAndRelatedFromGameData(string challengeId) { } */

void IL2CPP_BuildChallengeAndRelatedFromGameData_00d4a354(void)

{
  undefined8 uVar1;
  long unaff_x19;
  long lVar2;
  long unaff_x22;
  undefined8 *puVar3;
  
  lVar2 = *(long *)(unaff_x19 + 0x18);
  puVar3 = *(undefined8 **)(unaff_x22 + 0x328);
  uVar1 = thunk_FUN_00a53c50(*puVar3);
  FUN_013e6d24();
  if (lVar2 != 0) {
    FUN_00d5aad4(lVar2,uVar1,0);
    lVar2 = *(long *)(unaff_x19 + 0x20);
    uVar1 = thunk_FUN_00a53c50(*puVar3);
    FUN_013e6d24();
    if (lVar2 != 0) {
      FUN_00d5aad4(lVar2,uVar1,0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* BuildChallengeFromGameData @ 00d49bc8 */
/* C# metadata: private bool BuildChallengeFromGameData(ChallengeData challengeData) { } */

void IL2CPP_BuildChallengeFromGameData_00d49bc8(undefined8 param_1)

{
  FUN_00eba534(param_1,0);
  return;
}



/* UpdateNewChallengeNotification @ 00d499f4 */
/* C# metadata: private void UpdateNewChallengeNotification(bool newChallengeAvailable) { } */

void IL2CPP_UpdateNewChallengeNotification_00d499f4(void)

{
  undefined *puVar1;
  undefined *puVar2;
  int iVar3;
  undefined8 uVar4;
  ulong uVar5;
  long lVar6;
  long unaff_x19;
  long unaff_x20;
  long lVar7;
  uint uVar8;
  
  iVar3 = FUN_021a0f04();
  if (unaff_x19 == 0) {
LAB_00d49b5c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01ff54b4();
  puVar2 = PTR_DAT_02cefe28;
  puVar1 = PTR_DAT_02cda770;
  if (0 < iVar3) {
    lVar7 = 4;
    do {
      lVar6 = *(long *)(unaff_x20 + 0x28);
      if (lVar6 == 0) goto LAB_00d49b5c;
      uVar8 = (int)lVar7 - 4;
      if (*(uint *)(lVar6 + 0x18) <= uVar8) {
LAB_00d49b60:
        uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar4,0);
      }
      lVar6 = *(long *)(lVar6 + lVar7 * 8);
      if (lVar6 == 0) goto LAB_00d49b5c;
      uVar4 = FUN_0219eeb8(lVar6,0);
      lVar6 = *(long *)puVar1;
      if (((*(byte *)(lVar6 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar6 + 0xe0) == 0)) {
        thunk_FUN_00a4b314(lVar6);
      }
      uVar5 = FUN_01691f48(uVar4,0,0);
      if ((uVar5 & 1) == 0) {
        lVar6 = *(long *)(unaff_x20 + 0x28);
        if (lVar6 == 0) goto LAB_00d49b5c;
        if (*(uint *)(lVar6 + 0x18) <= uVar8) goto LAB_00d49b60;
        lVar6 = *(long *)(lVar6 + lVar7 * 8);
        if ((lVar6 == 0) || (lVar6 = FUN_0219eeb8(lVar6,0), lVar6 == 0)) goto LAB_00d49b5c;
        uVar4 = FUN_00bd69e4(lVar6,*(undefined8 *)puVar2);
        lVar6 = *(long *)puVar1;
        if (((*(byte *)(lVar6 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar6 + 0xe0) == 0)) {
          thunk_FUN_00a4b314(lVar6);
        }
        uVar5 = FUN_01697b5c(uVar4,0,0);
        if ((uVar5 & 1) != 0) {
          FUN_01ff50b0();
        }
      }
      lVar7 = lVar7 + 1;
    } while ((int)lVar7 + -4 < iVar3);
  }
  return;
}



/* BuildFromGameData @ 00d49948 */
/* C# metadata: private bool BuildFromGameData() { } */

void IL2CPP_BuildFromGameData_00d49948
               (undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
               long param_5,long param_6)

{
  undefined *puVar1;
  undefined *puVar2;
  undefined *puVar3;
  undefined4 uVar4;
  int iVar5;
  ulong uVar6;
  long lVar7;
  undefined8 uVar8;
  long lVar9;
  uint uVar10;
  
  if ((DAT_02eb3e59 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cefe28);
    thunk_FUN_00a52b84(PTR_DAT_02cf2d98);
    thunk_FUN_00a52b84(PTR_DAT_02cd7010);
    thunk_FUN_00a52b84(PTR_DAT_02cab1c0);
    thunk_FUN_00a52b84(PTR_DAT_02cda770);
    DAT_02eb3e59 = 1;
  }
  uVar8 = *(undefined8 *)(param_5 + 0x28);
  if (((*(byte *)(*(long *)PTR_DAT_02cf2d98 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02cf2d98 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  uVar4 = FUN_00b77bb0();
  iVar5 = FUN_021a0f04(param_1,param_2,param_3,param_4,uVar8,uVar4,0);
  if (param_6 == 0) {
LAB_00d49b5c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_01ff54b4(param_6,*(undefined8 *)PTR_DAT_02cab1c0);
  puVar3 = PTR_DAT_02cefe28;
  puVar2 = PTR_DAT_02cda770;
  puVar1 = PTR_DAT_02cd7010;
  if (0 < iVar5) {
    lVar9 = 4;
    do {
      lVar7 = *(long *)(param_5 + 0x28);
      if (lVar7 == 0) goto LAB_00d49b5c;
      uVar10 = (int)lVar9 - 4;
      if (*(uint *)(lVar7 + 0x18) <= uVar10) {
LAB_00d49b60:
        uVar8 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar8,0);
      }
      lVar7 = *(long *)(lVar7 + lVar9 * 8);
      if (lVar7 == 0) goto LAB_00d49b5c;
      uVar8 = FUN_0219eeb8(lVar7,0);
      lVar7 = *(long *)puVar2;
      if (((*(byte *)(lVar7 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar7 + 0xe0) == 0)) {
        thunk_FUN_00a4b314(lVar7);
      }
      uVar6 = FUN_01691f48(uVar8,0,0);
      if ((uVar6 & 1) == 0) {
        lVar7 = *(long *)(param_5 + 0x28);
        if (lVar7 == 0) goto LAB_00d49b5c;
        if (*(uint *)(lVar7 + 0x18) <= uVar10) goto LAB_00d49b60;
        lVar7 = *(long *)(lVar7 + lVar9 * 8);
        if ((lVar7 == 0) || (lVar7 = FUN_0219eeb8(lVar7,0), lVar7 == 0)) goto LAB_00d49b5c;
        uVar8 = FUN_00bd69e4(lVar7,*(undefined8 *)puVar3);
        lVar7 = *(long *)puVar2;
        if (((*(byte *)(lVar7 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar7 + 0xe0) == 0)) {
          thunk_FUN_00a4b314(lVar7);
        }
        uVar6 = FUN_01697b5c(uVar8,0,0);
        if ((uVar6 & 1) != 0) {
          FUN_01ff50b0(param_6,uVar8,*(undefined8 *)puVar1);
        }
      }
      lVar9 = lVar9 + 1;
    } while ((int)lVar9 + -4 < iVar5);
  }
  return;
}



/* HasPendingChallenge @ 00d49914 */
/* C# metadata: private bool HasPendingChallenge(string challengeId) { } */

void IL2CPP_HasPendingChallenge_00d49914(undefined8 param_1)

{
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(param_1,0);
}



/* HandleProfileMerged @ 00d498f0 */
/* C# metadata: private void HandleProfileMerged(ProfileModel profile) { } */

void IL2CPP_HandleProfileMerged_00d498f0(long *param_1)

{
  long lVar1;
  undefined1 uStack0000000000000020;
  
  lVar1 = *param_1;
  __cxa_end_catch();
  FUN_01193fc0(&uStack0000000000000020,*(undefined8 *)PTR_DAT_02cbb008);
  if (lVar1 != 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05bc(lVar1,0);
  }
  return;
}



/* HandleGameData @ 00d49710 */
/* C# metadata: private void HandleGameData() { } */

void IL2CPP_HandleGameData_00d49710
               (undefined1 param_1 [16],undefined1 param_2 [16],undefined8 param_3)

{
  undefined *puVar1;
  ulong uVar2;
  long lVar3;
  long lVar4;
  long lVar5;
  long unaff_x19;
  uint uVar6;
  int unaff_w21;
  long unaff_x22;
  undefined8 *puVar7;
  long unaff_x23;
  float fVar8;
  float fVar9;
  undefined8 uVar10;
  undefined8 uVar11;
  ulong uVar12;
  undefined8 uVar13;
  float unaff_s8;
  float fVar14;
  undefined8 uStack0000000000000008;
  undefined8 in_stack_00000010;
  long in_stack_00000018;
  undefined8 uStack0000000000000020;
  undefined8 in_stack_00000028;
  long in_stack_00000030;
  
  puVar7 = *(undefined8 **)(unaff_x22 + 0xd98);
  uVar6 = 0;
  while( true ) {
    if (*(uint *)(unaff_x23 + 0x18) <= uVar6) {
      FUN_0173a73c(0);
    }
    lVar5 = *(long *)(*(long *)(unaff_x23 + 0x10) + (long)(int)uVar6 * 8 + 0x20);
    if (lVar5 == 0) goto LAB_00d4976c;
    if (*(char *)(lVar5 + 0x28) == '\0') {
      FUN_0132559c(*(undefined8 *)(unaff_x19 + 0x20),uVar6,*puVar7);
      uVar6 = uVar6 - 1;
    }
    uVar6 = uVar6 + 1;
    if (unaff_w21 <= (int)uVar6) break;
    unaff_x23 = *(long *)(unaff_x19 + 0x20);
    if (unaff_x23 == 0) {
LAB_00d4976c:
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
  }
  fVar8 = (float)FUN_013f6f0c(*(undefined4 *)(unaff_x19 + 0x1c),ABS(unaff_s8),0);
  fVar14 = *(float *)(unaff_x19 + 0x18);
  fVar9 = (float)FUN_013e1e60(0);
  if (*(long *)(unaff_x19 + 0x20) != 0) {
    fVar8 = fVar8 * fVar14;
    uVar12 = (ulong)(uint)fVar8;
    FUN_01ff5f28(&uStack0000000000000008,*(long *)(unaff_x19 + 0x20),*(undefined8 *)PTR_DAT_02cb61d0
                );
    puVar1 = PTR_DAT_02cd5490;
    in_stack_00000030 = in_stack_00000018;
    in_stack_00000028 = in_stack_00000010;
    uStack0000000000000020 = uStack0000000000000008;
    while( true ) {
                    /* try { // try from 00d497d0 to 00d497d7 has its CatchHandler @ 00d498e4 */
      uVar2 = FUN_01193fc4(&uStack0000000000000020,*(undefined8 *)puVar1);
      lVar5 = in_stack_00000030;
      if ((uVar2 & 1) == 0) {
        FUN_01193fc0(&uStack0000000000000020,*(undefined8 *)PTR_DAT_02cbb008);
        return;
      }
      if (in_stack_00000030 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d4989c to 00d4989f has its CatchHandler @ 00d498c8 */
        FUN_00ab05f0();
      }
      if (*(long *)(in_stack_00000030 + 0x30) == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d498a0 to 00d498a3 has its CatchHandler @ 00d498c4 */
        FUN_00ab05f0();
      }
                    /* try { // try from 00d497ec to 00d497f3 has its CatchHandler @ 00d498d4 */
      lVar3 = FUN_00e6cca0(*(long *)(in_stack_00000030 + 0x30),0);
      lVar4 = *(long *)(lVar5 + 0x30);
      if (lVar4 == 0) break;
                    /* try { // try from 00d49800 to 00d49807 has its CatchHandler @ 00d498cc */
      lVar4 = FUN_00e6cca0(lVar4,0);
      if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d498a8 to 00d498ab has its CatchHandler @ 00d498bc */
        FUN_00ab05f0();
      }
                    /* try { // try from 00d4980c to 00d49813 has its CatchHandler @ 00d498dc */
      uVar10 = FUN_013e4290(lVar4,0);
      lVar5 = *(long *)(lVar5 + 0x38);
      if (lVar5 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d498ac to 00d498af has its CatchHandler @ 00d498b8 */
        FUN_00ab05f0();
      }
      uVar2 = uVar12;
      uVar13 = param_3;
                    /* try { // try from 00d49828 to 00d4982f has its CatchHandler @ 00d498e0 */
      uVar11 = FUN_013e4290(lVar5,0);
                    /* try { // try from 00d4983c to 00d49853 has its CatchHandler @ 00d498d0 */
      FUN_013e9d64(uVar10,uVar12,param_3,uVar11,uVar2,uVar13,fVar8 * fVar9,0);
      if (lVar3 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d498b0 to 00d498b3 has its CatchHandler @ 00d498b4 */
        FUN_00ab05f0();
      }
                    /* try { // try from 00d49858 to 00d49863 has its CatchHandler @ 00d498d8 */
      FUN_013e4340(lVar3,0);
    }
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d498a4 to 00d498a7 has its CatchHandler @ 00d498c0 */
    FUN_00ab05f0();
  }
  goto LAB_00d4976c;
}



/* CheckProfileChallenges @ 00d493ec */
/* C# metadata: private void CheckProfileChallenges() { } */

void IL2CPP_CheckProfileChallenges_00d493ec(void)

{
  uint uVar1;
  undefined *puVar2;
  undefined *puVar3;
  long lVar4;
  long lVar5;
  long lVar6;
  ulong uVar7;
  undefined8 uVar8;
  undefined1 in_w8;
  long unaff_x19;
  long unaff_x20;
  long lVar9;
  uint uVar10;
  undefined1 uStack0000000000000008;
  
  *(undefined1 *)(unaff_x20 + 0xe55) = in_w8;
  _uStack0000000000000008 = 0;
  if ((*(long *)(unaff_x19 + 0x80) != 0) &&
     (lVar4 = *(long *)(*(long *)(unaff_x19 + 0x80) + 0x100), lVar4 != 0)) {
    lVar4 = FUN_00dcc268(lVar4,0);
    lVar5 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cbaa08);
    FUN_01ff4450(lVar5,*(undefined8 *)PTR_DAT_02c9b318);
    puVar3 = PTR_DAT_02ce5f10;
    puVar2 = PTR_DAT_02cb16c8;
    if (lVar4 != 0) {
      uVar1 = *(uint *)(lVar4 + 0x18);
      if (0 < (int)uVar1) {
        uVar10 = 0;
        do {
          if (uVar1 <= uVar10) {
            uVar8 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
            FUN_00ab05bc(uVar8,0);
          }
          lVar9 = *(long *)(lVar4 + (long)(int)uVar10 * 8 + 0x20);
          if ((lVar9 == 0) || (lVar6 = FUN_013f84a8(lVar9,0), lVar6 == 0)) goto LAB_00d494e8;
          uVar7 = FUN_01021570(lVar6,&uStack0000000000000008,*(undefined8 *)puVar2);
          if ((uVar7 & 1) == 0) {
            if (lVar5 == 0) goto LAB_00d494e8;
            FUN_01ff50b0(lVar5,lVar9,*(undefined8 *)puVar3);
          }
          uVar1 = *(uint *)(lVar4 + 0x18);
          uVar10 = uVar10 + 1;
        } while ((int)uVar10 < (int)uVar1);
      }
      if (lVar5 != 0) {
        uVar8 = FUN_01ff71dc(lVar5,*(undefined8 *)PTR_DAT_02ca6810);
        *(undefined8 *)(unaff_x19 + 0x60) = uVar8;
        return;
      }
    }
  }
LAB_00d494e8:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* HandleProfileLoaded @ 00d493c8 */
/* C# metadata: private void HandleProfileLoaded(ProfileModel profile) { } */

void IL2CPP_HandleProfileLoaded_00d493c8(long param_1)

{
  uint uVar1;
  undefined *puVar2;
  undefined *puVar3;
  long lVar4;
  long lVar5;
  long lVar6;
  ulong uVar7;
  undefined8 uVar8;
  long unaff_x19;
  long unaff_x20;
  long lVar9;
  uint uVar10;
  undefined8 uStack0000000000000008;
  
  thunk_FUN_00a52b84(*(undefined8 *)(param_1 + 0x810));
  thunk_FUN_00a52b84(PTR_DAT_02c9b318);
  thunk_FUN_00a52b84(PTR_DAT_02cbaa08);
  *(undefined1 *)(unaff_x20 + 0xe55) = 1;
  uStack0000000000000008 = 0;
  if ((*(long *)(unaff_x19 + 0x80) != 0) &&
     (lVar4 = *(long *)(*(long *)(unaff_x19 + 0x80) + 0x100), lVar4 != 0)) {
    lVar4 = FUN_00dcc268(lVar4,0);
    lVar5 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cbaa08);
    FUN_01ff4450(lVar5,*(undefined8 *)PTR_DAT_02c9b318);
    puVar3 = PTR_DAT_02ce5f10;
    puVar2 = PTR_DAT_02cb16c8;
    if (lVar4 != 0) {
      uVar1 = *(uint *)(lVar4 + 0x18);
      if (0 < (int)uVar1) {
        uVar10 = 0;
        do {
          if (uVar1 <= uVar10) {
            uVar8 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
            FUN_00ab05bc(uVar8,0);
          }
          lVar9 = *(long *)(lVar4 + (long)(int)uVar10 * 8 + 0x20);
          if ((lVar9 == 0) || (lVar6 = FUN_013f84a8(lVar9,0), lVar6 == 0)) goto LAB_00d494e8;
          uVar7 = FUN_01021570(lVar6,&uStack0000000000000008,*(undefined8 *)puVar2);
          if ((uVar7 & 1) == 0) {
            if (lVar5 == 0) goto LAB_00d494e8;
            FUN_01ff50b0(lVar5,lVar9,*(undefined8 *)puVar3);
          }
          uVar1 = *(uint *)(lVar4 + 0x18);
          uVar10 = uVar10 + 1;
        } while ((int)uVar10 < (int)uVar1);
      }
      if (lVar5 != 0) {
        uVar8 = FUN_01ff71dc(lVar5,*(undefined8 *)PTR_DAT_02ca6810);
        *(undefined8 *)(unaff_x19 + 0x60) = uVar8;
        return;
      }
    }
  }
LAB_00d494e8:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* Initialize @ 00d49220 */
/* C# metadata: public void Initialize() { } */

/* WARNING: Removing unreachable block (ram,0x00d492f8) */

undefined8 IL2CPP_Initialize_00d49220(long param_1,undefined8 *param_2)

{
  long lVar1;
  long lVar2;
  undefined8 uVar3;
  uint uVar4;
  long unaff_x20;
  long *unaff_x21;
  long *unaff_x22;
  uint unaff_w24;
  long *unaff_x25;
  long *unaff_x26;
  long *unaff_x27;
  long *unaff_x28;
  undefined8 uStack0000000000000000;
  undefined8 uStack0000000000000008;
  
  while( true ) {
    unaff_x22[8] = param_1;
    lVar1 = FUN_01b77834(param_2,0);
    if ((lVar1 != 0) &&
       (lVar2 = thunk_FUN_00a53b54(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
    goto LAB_00d49330;
    uVar4 = *(uint *)(unaff_x22 + 3);
    if (uVar4 < 6) break;
    unaff_x22[9] = lVar1;
    if (*unaff_x27 != 0) {
      lVar1 = thunk_FUN_00a53b54(*unaff_x27,*(undefined8 *)(*unaff_x22 + 0x40));
      if (lVar1 == 0) goto LAB_00d49330;
      uVar4 = *(uint *)(unaff_x22 + 3);
    }
    if (uVar4 < 7) break;
    unaff_x22[10] = *unaff_x27;
    FUN_01c26d70(unaff_x22,0);
    if (unaff_x21 == (long *)0x0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    FUN_01c18520();
    FUN_01c29e30();
    do {
      uVar4 = unaff_w24;
      unaff_w24 = uVar4 + 1;
      if (0x62 < unaff_w24) {
        if (unaff_x21 != (long *)0x0) {
          uVar3 = (**(code **)(*unaff_x21 + 0x168))();
          uVar3 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar3,0);
          return uVar3;
        }
        goto LAB_00d4933c;
      }
      uStack0000000000000008._4_4_ = func_0x00d48e24();
      if (unaff_x20 == 0) goto LAB_00d4933c;
      uStack0000000000000008._0_4_ = func_0x00d48e24();
    } while (uStack0000000000000008._4_4_ == (int)uStack0000000000000008);
    unaff_x22 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
    if (unaff_x22 == (long *)0x0) goto LAB_00d4933c;
    if ((*unaff_x26 != 0) &&
       (lVar1 = thunk_FUN_00a53b54(*unaff_x26,*(undefined8 *)(*unaff_x22 + 0x40)), lVar1 == 0)) {
LAB_00d49330:
      uVar3 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
      FUN_00ab05bc(uVar3,0);
    }
    if ((int)unaff_x22[3] == 0) break;
    uStack0000000000000000._4_4_ = uVar4 + 0x2712;
    unaff_x22[4] = *unaff_x26;
    lVar1 = FUN_0158861c((long)&uStack0000000000000000 + 4,0);
    if ((lVar1 != 0) &&
       (lVar2 = thunk_FUN_00a53b54(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
    goto LAB_00d49330;
    uVar4 = *(uint *)(unaff_x22 + 3);
    if (uVar4 < 2) break;
    unaff_x22[5] = lVar1;
    if (*unaff_x28 != 0) {
      lVar1 = thunk_FUN_00a53b54(*unaff_x28,*(undefined8 *)(*unaff_x22 + 0x40));
      if (lVar1 == 0) goto LAB_00d49330;
      uVar4 = *(uint *)(unaff_x22 + 3);
    }
    if (uVar4 < 3) break;
    unaff_x22[6] = *unaff_x28;
    lVar1 = FUN_01b77834((long)&uStack0000000000000008 + 4,0);
    if ((lVar1 != 0) &&
       (lVar2 = thunk_FUN_00a53b54(lVar1,*(undefined8 *)(*unaff_x22 + 0x40)), lVar2 == 0))
    goto LAB_00d49330;
    uVar4 = *(uint *)(unaff_x22 + 3);
    if (uVar4 < 4) break;
    unaff_x22[7] = lVar1;
    if (*unaff_x25 != 0) {
      lVar1 = thunk_FUN_00a53b54(*unaff_x25,*(undefined8 *)(*unaff_x22 + 0x40));
      if (lVar1 == 0) goto LAB_00d49330;
      uVar4 = *(uint *)(unaff_x22 + 3);
    }
    if (uVar4 < 5) break;
    param_1 = *unaff_x25;
    param_2 = &uStack0000000000000008;
  }
  uVar3 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar3,0);
}



/* .ctor @ 00d490bc */
/* C# metadata: public void .ctor() { } */

undefined8 IL2CPP__ctor_00d490bc(void)

{
  undefined *puVar1;
  undefined *puVar2;
  undefined *puVar3;
  long *plVar4;
  long lVar5;
  long lVar6;
  undefined8 uVar7;
  uint uVar8;
  long unaff_x20;
  long *unaff_x21;
  bool bVar9;
  uint uVar10;
  long unaff_x26;
  long *plVar11;
  undefined8 uStack0000000000000000;
  undefined8 uStack0000000000000008;
  
  puVar3 = PTR_DAT_02ce3d98;
  puVar2 = PTR_DAT_02ca5218;
  puVar1 = PTR_DAT_02c94b98;
  plVar11 = *(long **)(unaff_x26 + 0xe48);
  bVar9 = false;
  uVar10 = 0xffffffff;
  do {
    uStack0000000000000008._4_4_ = func_0x00d48e24();
    if (unaff_x20 == 0) goto LAB_00d4933c;
    uStack0000000000000008._0_4_ = func_0x00d48e24();
    if (uStack0000000000000008._4_4_ != (int)uStack0000000000000008) {
      plVar4 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar4 == (long *)0x0) goto LAB_00d4933c;
      lVar5 = *plVar11;
      if ((lVar5 != 0) &&
         (lVar5 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
LAB_00d49330:
        uVar7 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar7,0);
      }
      if ((int)plVar4[3] == 0) goto LAB_00d49324;
      uStack0000000000000000._4_4_ = uVar10 + 0x2711;
      plVar4[4] = *plVar11;
      lVar5 = FUN_0158861c((long)&uStack0000000000000000 + 4,0);
      if ((lVar5 != 0) &&
         (lVar6 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
      goto LAB_00d49330;
      uVar8 = *(uint *)(plVar4 + 3);
      if (uVar8 < 2) {
LAB_00d49324:
        uVar7 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar7,0);
      }
      plVar4[5] = lVar5;
      lVar5 = *(long *)puVar3;
      if (lVar5 != 0) {
        lVar5 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40));
        if (lVar5 == 0) goto LAB_00d49330;
        uVar8 = *(uint *)(plVar4 + 3);
      }
      if (uVar8 < 3) goto LAB_00d49324;
      plVar4[6] = *(long *)puVar3;
      lVar5 = FUN_01b77834((long)&uStack0000000000000008 + 4,0);
      if ((lVar5 != 0) &&
         (lVar6 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
      goto LAB_00d49330;
      uVar8 = *(uint *)(plVar4 + 3);
      if (uVar8 < 4) goto LAB_00d49324;
      plVar4[7] = lVar5;
      lVar5 = *(long *)puVar2;
      if (lVar5 != 0) {
        lVar5 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40));
        if (lVar5 == 0) goto LAB_00d49330;
        uVar8 = *(uint *)(plVar4 + 3);
      }
      if (uVar8 < 5) goto LAB_00d49324;
      plVar4[8] = *(long *)puVar2;
      lVar5 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar5 != 0) &&
         (lVar6 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0))
      goto LAB_00d49330;
      uVar8 = *(uint *)(plVar4 + 3);
      if (uVar8 < 6) goto LAB_00d49324;
      plVar4[9] = lVar5;
      lVar5 = *(long *)puVar1;
      if (lVar5 != 0) {
        lVar5 = thunk_FUN_00a53b54(lVar5,*(undefined8 *)(*plVar4 + 0x40));
        if (lVar5 == 0) goto LAB_00d49330;
        uVar8 = *(uint *)(plVar4 + 3);
      }
      if (uVar8 < 7) goto LAB_00d49324;
      plVar4[10] = *(long *)puVar1;
      FUN_01c26d70(plVar4,0);
      if (unaff_x21 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520();
      FUN_01c29e30();
      bVar9 = true;
    }
    uVar10 = uVar10 + 1;
  } while (uVar10 < 99);
  if (bVar9) {
    if (unaff_x21 == (long *)0x0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    uVar7 = (**(code **)(*unaff_x21 + 0x168))();
    uVar7 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar7,0);
  }
  else {
    uVar7 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar7;
}



/* NotifyOnClearChallenge @ 00d4904c */
/* C# metadata: public void NotifyOnClearChallenge(ChallengeInstanceData instanceData) { } */

undefined8 IL2CPP_NotifyOnClearChallenge_00d4904c(long param_1)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  undefined *puVar6;
  long lVar7;
  long *plVar8;
  long *plVar9;
  long lVar10;
  long lVar11;
  undefined8 uVar12;
  uint uVar13;
  undefined8 *unaff_x20;
  uint uVar14;
  bool bVar15;
  undefined8 uStack0000000000000000;
  undefined8 uStack0000000000000008;
  
  func_0x00d48a90(param_1,0x1e2a2,0);
  if (param_1 == 0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar14 = 0xffffffff;
  do {
    func_0x00d48e24(param_1);
    uVar14 = uVar14 + 1;
  } while (uVar14 < 9999);
  uVar1 = *(undefined4 *)(param_1 + 0x24);
  uVar2 = *(undefined4 *)(param_1 + 0x28);
  lVar7 = thunk_FUN_00a53c50(*unaff_x20);
  func_0x00d48a90(lVar7,uVar1,uVar2);
  plVar8 = (long *)thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb2fa0);
  FUN_01c18518(plVar8,0);
  puVar6 = PTR_DAT_02ce3d98;
  puVar5 = PTR_DAT_02ca5e48;
  puVar4 = PTR_DAT_02ca5218;
  puVar3 = PTR_DAT_02c94b98;
  bVar15 = false;
  uVar14 = 0xffffffff;
  do {
    uStack0000000000000008._4_4_ = func_0x00d48e24(param_1);
    if (lVar7 == 0) goto LAB_00d4933c;
    uStack0000000000000008._0_4_ = func_0x00d48e24(lVar7);
    if (uStack0000000000000008._4_4_ != (int)uStack0000000000000008) {
      plVar9 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar9 == (long *)0x0) goto LAB_00d4933c;
      lVar10 = *(long *)puVar5;
      if ((lVar10 != 0) &&
         (lVar10 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar10 == 0)) {
LAB_00d49330:
        uVar12 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar12,0);
      }
      if ((int)plVar9[3] == 0) goto LAB_00d49324;
      uStack0000000000000000._4_4_ = uVar14 + 0x2711;
      plVar9[4] = *(long *)puVar5;
      lVar10 = FUN_0158861c((long)&uStack0000000000000000 + 4,0);
      if ((lVar10 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar11 == 0))
      goto LAB_00d49330;
      uVar13 = *(uint *)(plVar9 + 3);
      if (uVar13 < 2) {
LAB_00d49324:
        uVar12 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar12,0);
      }
      plVar9[5] = lVar10;
      lVar10 = *(long *)puVar6;
      if (lVar10 != 0) {
        lVar10 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40));
        if (lVar10 == 0) goto LAB_00d49330;
        uVar13 = *(uint *)(plVar9 + 3);
      }
      if (uVar13 < 3) goto LAB_00d49324;
      plVar9[6] = *(long *)puVar6;
      lVar10 = FUN_01b77834((long)&uStack0000000000000008 + 4,0);
      if ((lVar10 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar11 == 0))
      goto LAB_00d49330;
      uVar13 = *(uint *)(plVar9 + 3);
      if (uVar13 < 4) goto LAB_00d49324;
      plVar9[7] = lVar10;
      lVar10 = *(long *)puVar4;
      if (lVar10 != 0) {
        lVar10 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40));
        if (lVar10 == 0) goto LAB_00d49330;
        uVar13 = *(uint *)(plVar9 + 3);
      }
      if (uVar13 < 5) goto LAB_00d49324;
      plVar9[8] = *(long *)puVar4;
      lVar10 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar10 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40)), lVar11 == 0))
      goto LAB_00d49330;
      uVar13 = *(uint *)(plVar9 + 3);
      if (uVar13 < 6) goto LAB_00d49324;
      plVar9[9] = lVar10;
      lVar10 = *(long *)puVar3;
      if (lVar10 != 0) {
        lVar10 = thunk_FUN_00a53b54(lVar10,*(undefined8 *)(*plVar9 + 0x40));
        if (lVar10 == 0) goto LAB_00d49330;
        uVar13 = *(uint *)(plVar9 + 3);
      }
      if (uVar13 < 7) goto LAB_00d49324;
      plVar9[10] = *(long *)puVar3;
      uVar12 = FUN_01c26d70(plVar9,0);
      if (plVar8 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520(plVar8,uVar12,0);
      FUN_01c29e30(plVar8,0);
      bVar15 = true;
    }
    uVar14 = uVar14 + 1;
  } while (uVar14 < 99);
  if (bVar15) {
    if (plVar8 == (long *)0x0) goto LAB_00d4933c;
    uVar12 = (**(code **)(*plVar8 + 0x168))(plVar8,*(undefined8 *)(*plVar8 + 0x170));
    uVar12 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar12,0);
  }
  else {
    uVar12 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar12;
}



/* set_LastChallengeProgressSnapshot @ 00d49044 */
/* C# metadata: private void set_LastChallengeProgressSnapshot(ChallengeProgressSnapshot value) { } */

undefined8 IL2CPP_set_LastChallengeProgressSnapshot_00d49044(void)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  undefined *puVar6;
  long lVar7;
  long lVar8;
  long *plVar9;
  long *plVar10;
  long lVar11;
  long lVar12;
  undefined8 uVar13;
  uint uVar14;
  undefined8 *unaff_x20;
  uint uVar15;
  bool bVar16;
  undefined8 uStack0000000000000000;
  undefined8 uStack0000000000000008;
  
  lVar7 = thunk_FUN_00a53c50(*unaff_x20);
  func_0x00d48a90(lVar7,0x1e2a2,0);
  if (lVar7 == 0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar15 = 0xffffffff;
  do {
    func_0x00d48e24(lVar7);
    uVar15 = uVar15 + 1;
  } while (uVar15 < 9999);
  uVar1 = *(undefined4 *)(lVar7 + 0x24);
  uVar2 = *(undefined4 *)(lVar7 + 0x28);
  lVar8 = thunk_FUN_00a53c50(*unaff_x20);
  func_0x00d48a90(lVar8,uVar1,uVar2);
  plVar9 = (long *)thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb2fa0);
  FUN_01c18518(plVar9,0);
  puVar6 = PTR_DAT_02ce3d98;
  puVar5 = PTR_DAT_02ca5e48;
  puVar4 = PTR_DAT_02ca5218;
  puVar3 = PTR_DAT_02c94b98;
  bVar16 = false;
  uVar15 = 0xffffffff;
  do {
    uStack0000000000000008._4_4_ = func_0x00d48e24(lVar7);
    if (lVar8 == 0) goto LAB_00d4933c;
    uStack0000000000000008._0_4_ = func_0x00d48e24(lVar8);
    if (uStack0000000000000008._4_4_ != (int)uStack0000000000000008) {
      plVar10 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar10 == (long *)0x0) goto LAB_00d4933c;
      lVar11 = *(long *)puVar5;
      if ((lVar11 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar11 == 0)) {
LAB_00d49330:
        uVar13 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      if ((int)plVar10[3] == 0) goto LAB_00d49324;
      uStack0000000000000000._4_4_ = uVar15 + 0x2711;
      plVar10[4] = *(long *)puVar5;
      lVar11 = FUN_0158861c((long)&uStack0000000000000000 + 4,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 2) {
LAB_00d49324:
        uVar13 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      plVar10[5] = lVar11;
      lVar11 = *(long *)puVar6;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 3) goto LAB_00d49324;
      plVar10[6] = *(long *)puVar6;
      lVar11 = FUN_01b77834((long)&uStack0000000000000008 + 4,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 4) goto LAB_00d49324;
      plVar10[7] = lVar11;
      lVar11 = *(long *)puVar4;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 5) goto LAB_00d49324;
      plVar10[8] = *(long *)puVar4;
      lVar11 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 6) goto LAB_00d49324;
      plVar10[9] = lVar11;
      lVar11 = *(long *)puVar3;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 7) goto LAB_00d49324;
      plVar10[10] = *(long *)puVar3;
      uVar13 = FUN_01c26d70(plVar10,0);
      if (plVar9 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520(plVar9,uVar13,0);
      FUN_01c29e30(plVar9,0);
      bVar16 = true;
    }
    uVar15 = uVar15 + 1;
  } while (uVar15 < 99);
  if (bVar16) {
    if (plVar9 == (long *)0x0) goto LAB_00d4933c;
    uVar13 = (**(code **)(*plVar9 + 0x168))(plVar9,*(undefined8 *)(*plVar9 + 0x170));
    uVar13 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar13,0);
  }
  else {
    uVar13 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar13;
}



/* get_LastChallengeProgressSnapshot @ 00d4903c */
/* C# metadata: public ChallengeProgressSnapshot get_LastChallengeProgressSnapshot() { } */

undefined8 IL2CPP_get_LastChallengeProgressSnapshot_00d4903c(void)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  undefined *puVar6;
  long lVar7;
  long lVar8;
  long *plVar9;
  long *plVar10;
  long lVar11;
  long lVar12;
  undefined8 uVar13;
  uint uVar14;
  undefined8 *unaff_x20;
  uint uVar15;
  bool bVar16;
  undefined1 uStack0000000000000004;
  undefined1 uStack0000000000000008;
  undefined1 uStack000000000000000c;
  
  _uStack0000000000000008 = 0;
  _uStack000000000000000c = 0;
  _uStack0000000000000004 = 0;
  lVar7 = thunk_FUN_00a53c50(*unaff_x20);
  func_0x00d48a90(lVar7,0x1e2a2,0);
  if (lVar7 == 0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar15 = 0xffffffff;
  do {
    func_0x00d48e24(lVar7);
    uVar15 = uVar15 + 1;
  } while (uVar15 < 9999);
  uVar1 = *(undefined4 *)(lVar7 + 0x24);
  uVar2 = *(undefined4 *)(lVar7 + 0x28);
  lVar8 = thunk_FUN_00a53c50(*unaff_x20);
  func_0x00d48a90(lVar8,uVar1,uVar2);
  plVar9 = (long *)thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb2fa0);
  FUN_01c18518(plVar9,0);
  puVar6 = PTR_DAT_02ce3d98;
  puVar5 = PTR_DAT_02ca5e48;
  puVar4 = PTR_DAT_02ca5218;
  puVar3 = PTR_DAT_02c94b98;
  bVar16 = false;
  uVar15 = 0xffffffff;
  do {
    _uStack000000000000000c = func_0x00d48e24(lVar7);
    if (lVar8 == 0) goto LAB_00d4933c;
    _uStack0000000000000008 = func_0x00d48e24(lVar8);
    if (_uStack000000000000000c != _uStack0000000000000008) {
      plVar10 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar10 == (long *)0x0) goto LAB_00d4933c;
      lVar11 = *(long *)puVar5;
      if ((lVar11 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar11 == 0)) {
LAB_00d49330:
        uVar13 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      if ((int)plVar10[3] == 0) goto LAB_00d49324;
      _uStack0000000000000004 = uVar15 + 0x2711;
      plVar10[4] = *(long *)puVar5;
      lVar11 = FUN_0158861c(&uStack0000000000000004,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 2) {
LAB_00d49324:
        uVar13 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      plVar10[5] = lVar11;
      lVar11 = *(long *)puVar6;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 3) goto LAB_00d49324;
      plVar10[6] = *(long *)puVar6;
      lVar11 = FUN_01b77834(&uStack000000000000000c,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 4) goto LAB_00d49324;
      plVar10[7] = lVar11;
      lVar11 = *(long *)puVar4;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 5) goto LAB_00d49324;
      plVar10[8] = *(long *)puVar4;
      lVar11 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 6) goto LAB_00d49324;
      plVar10[9] = lVar11;
      lVar11 = *(long *)puVar3;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 7) goto LAB_00d49324;
      plVar10[10] = *(long *)puVar3;
      uVar13 = FUN_01c26d70(plVar10,0);
      if (plVar9 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520(plVar9,uVar13,0);
      FUN_01c29e30(plVar9,0);
      bVar16 = true;
    }
    uVar15 = uVar15 + 1;
  } while (uVar15 < 99);
  if (bVar16) {
    if (plVar9 == (long *)0x0) goto LAB_00d4933c;
    uVar13 = (**(code **)(*plVar9 + 0x168))(plVar9,*(undefined8 *)(*plVar9 + 0x170));
    uVar13 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar13,0);
  }
  else {
    uVar13 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar13;
}



/* set_Access @ 00d49034 */
/* C# metadata: private void set_Access(ChallengeAccess value) { } */

undefined8 IL2CPP_set_Access_00d49034(void)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  undefined *puVar6;
  long lVar7;
  long lVar8;
  long *plVar9;
  long *plVar10;
  long lVar11;
  long lVar12;
  undefined8 uVar13;
  uint uVar14;
  uint uVar15;
  bool bVar16;
  undefined1 uStack0000000000000004;
  undefined1 uStack0000000000000008;
  undefined1 uStack000000000000000c;
  
  puVar3 = PTR_DAT_02cee3f0;
  _uStack0000000000000008 = 0;
  _uStack000000000000000c = 0;
  _uStack0000000000000004 = 0;
  lVar7 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cee3f0);
  func_0x00d48a90(lVar7,0x1e2a2,0);
  if (lVar7 == 0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar15 = 0xffffffff;
  do {
    func_0x00d48e24(lVar7);
    uVar15 = uVar15 + 1;
  } while (uVar15 < 9999);
  uVar1 = *(undefined4 *)(lVar7 + 0x24);
  uVar2 = *(undefined4 *)(lVar7 + 0x28);
  lVar8 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
  func_0x00d48a90(lVar8,uVar1,uVar2);
  plVar9 = (long *)thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb2fa0);
  FUN_01c18518(plVar9,0);
  puVar6 = PTR_DAT_02ce3d98;
  puVar5 = PTR_DAT_02ca5e48;
  puVar4 = PTR_DAT_02ca5218;
  puVar3 = PTR_DAT_02c94b98;
  bVar16 = false;
  uVar15 = 0xffffffff;
  do {
    _uStack000000000000000c = func_0x00d48e24(lVar7);
    if (lVar8 == 0) goto LAB_00d4933c;
    _uStack0000000000000008 = func_0x00d48e24(lVar8);
    if (_uStack000000000000000c != _uStack0000000000000008) {
      plVar10 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar10 == (long *)0x0) goto LAB_00d4933c;
      lVar11 = *(long *)puVar5;
      if ((lVar11 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar11 == 0)) {
LAB_00d49330:
        uVar13 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      if ((int)plVar10[3] == 0) goto LAB_00d49324;
      _uStack0000000000000004 = uVar15 + 0x2711;
      plVar10[4] = *(long *)puVar5;
      lVar11 = FUN_0158861c(&uStack0000000000000004,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 2) {
LAB_00d49324:
        uVar13 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      plVar10[5] = lVar11;
      lVar11 = *(long *)puVar6;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 3) goto LAB_00d49324;
      plVar10[6] = *(long *)puVar6;
      lVar11 = FUN_01b77834(&uStack000000000000000c,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 4) goto LAB_00d49324;
      plVar10[7] = lVar11;
      lVar11 = *(long *)puVar4;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 5) goto LAB_00d49324;
      plVar10[8] = *(long *)puVar4;
      lVar11 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 6) goto LAB_00d49324;
      plVar10[9] = lVar11;
      lVar11 = *(long *)puVar3;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 7) goto LAB_00d49324;
      plVar10[10] = *(long *)puVar3;
      uVar13 = FUN_01c26d70(plVar10,0);
      if (plVar9 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520(plVar9,uVar13,0);
      FUN_01c29e30(plVar9,0);
      bVar16 = true;
    }
    uVar15 = uVar15 + 1;
  } while (uVar15 < 99);
  if (bVar16) {
    if (plVar9 == (long *)0x0) goto LAB_00d4933c;
    uVar13 = (**(code **)(*plVar9 + 0x168))(plVar9,*(undefined8 *)(*plVar9 + 0x170));
    uVar13 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar13,0);
  }
  else {
    uVar13 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar13;
}



/* get_Access @ 00d4902c */
/* C# metadata: public ChallengeAccess get_Access() { } */

undefined8 IL2CPP_get_Access_00d4902c(void)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  undefined *puVar6;
  long lVar7;
  long lVar8;
  long *plVar9;
  long *plVar10;
  long lVar11;
  long lVar12;
  undefined8 uVar13;
  uint uVar14;
  long unaff_x19;
  uint uVar15;
  bool bVar16;
  undefined1 uStack0000000000000004;
  undefined1 uStack0000000000000008;
  undefined1 uStack000000000000000c;
  
  *(undefined1 *)(unaff_x19 + 0xe54) = 1;
  puVar3 = PTR_DAT_02cee3f0;
  _uStack0000000000000008 = 0;
  _uStack000000000000000c = 0;
  _uStack0000000000000004 = 0;
  lVar7 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cee3f0);
  func_0x00d48a90(lVar7,0x1e2a2,0);
  if (lVar7 == 0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar15 = 0xffffffff;
  do {
    func_0x00d48e24(lVar7);
    uVar15 = uVar15 + 1;
  } while (uVar15 < 9999);
  uVar1 = *(undefined4 *)(lVar7 + 0x24);
  uVar2 = *(undefined4 *)(lVar7 + 0x28);
  lVar8 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
  func_0x00d48a90(lVar8,uVar1,uVar2);
  plVar9 = (long *)thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb2fa0);
  FUN_01c18518(plVar9,0);
  puVar6 = PTR_DAT_02ce3d98;
  puVar5 = PTR_DAT_02ca5e48;
  puVar4 = PTR_DAT_02ca5218;
  puVar3 = PTR_DAT_02c94b98;
  bVar16 = false;
  uVar15 = 0xffffffff;
  do {
    _uStack000000000000000c = func_0x00d48e24(lVar7);
    if (lVar8 == 0) goto LAB_00d4933c;
    _uStack0000000000000008 = func_0x00d48e24(lVar8);
    if (_uStack000000000000000c != _uStack0000000000000008) {
      plVar10 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar10 == (long *)0x0) goto LAB_00d4933c;
      lVar11 = *(long *)puVar5;
      if ((lVar11 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar11 == 0)) {
LAB_00d49330:
        uVar13 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      if ((int)plVar10[3] == 0) goto LAB_00d49324;
      _uStack0000000000000004 = uVar15 + 0x2711;
      plVar10[4] = *(long *)puVar5;
      lVar11 = FUN_0158861c(&uStack0000000000000004,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 2) {
LAB_00d49324:
        uVar13 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      plVar10[5] = lVar11;
      lVar11 = *(long *)puVar6;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 3) goto LAB_00d49324;
      plVar10[6] = *(long *)puVar6;
      lVar11 = FUN_01b77834(&uStack000000000000000c,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 4) goto LAB_00d49324;
      plVar10[7] = lVar11;
      lVar11 = *(long *)puVar4;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 5) goto LAB_00d49324;
      plVar10[8] = *(long *)puVar4;
      lVar11 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 6) goto LAB_00d49324;
      plVar10[9] = lVar11;
      lVar11 = *(long *)puVar3;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 7) goto LAB_00d49324;
      plVar10[10] = *(long *)puVar3;
      uVar13 = FUN_01c26d70(plVar10,0);
      if (plVar9 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520(plVar9,uVar13,0);
      FUN_01c29e30(plVar9,0);
      bVar16 = true;
    }
    uVar15 = uVar15 + 1;
  } while (uVar15 < 99);
  if (bVar16) {
    if (plVar9 == (long *)0x0) goto LAB_00d4933c;
    uVar13 = (**(code **)(*plVar9 + 0x168))(plVar9,*(undefined8 *)(*plVar9 + 0x170));
    uVar13 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar13,0);
  }
  else {
    uVar13 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar13;
}



/* get_ChallengeInstances @ 00d48ff8 */
/* C# metadata: private Dictionary<string, ChallengeInstanceData> get_ChallengeInstances() { } */

undefined8 IL2CPP_get_ChallengeInstances_00d48ff8(void)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined *puVar5;
  undefined *puVar6;
  long lVar7;
  long lVar8;
  long *plVar9;
  long *plVar10;
  long lVar11;
  long lVar12;
  undefined8 uVar13;
  uint uVar14;
  long unaff_x19;
  uint uVar15;
  bool bVar16;
  undefined1 uStack0000000000000004;
  undefined8 uStack0000000000000008;
  
  thunk_FUN_00a52b84();
  thunk_FUN_00a52b84(PTR_DAT_02cd7c20);
  thunk_FUN_00a52b84(PTR_DAT_02ca5e48);
  thunk_FUN_00a52b84(PTR_DAT_02ca5218);
  thunk_FUN_00a52b84(PTR_DAT_02cda360);
  *(undefined1 *)(unaff_x19 + 0xe54) = 1;
  puVar3 = PTR_DAT_02cee3f0;
  uStack0000000000000008._0_4_ = 0;
  uStack0000000000000008._4_4_ = 0;
  _uStack0000000000000004 = 0;
  lVar7 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cee3f0);
  func_0x00d48a90(lVar7,0x1e2a2,0);
  if (lVar7 == 0) {
LAB_00d4933c:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar15 = 0xffffffff;
  do {
    func_0x00d48e24(lVar7);
    uVar15 = uVar15 + 1;
  } while (uVar15 < 9999);
  uVar1 = *(undefined4 *)(lVar7 + 0x24);
  uVar2 = *(undefined4 *)(lVar7 + 0x28);
  lVar8 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
  func_0x00d48a90(lVar8,uVar1,uVar2);
  plVar9 = (long *)thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb2fa0);
  FUN_01c18518(plVar9,0);
  puVar6 = PTR_DAT_02ce3d98;
  puVar5 = PTR_DAT_02ca5e48;
  puVar4 = PTR_DAT_02ca5218;
  puVar3 = PTR_DAT_02c94b98;
  bVar16 = false;
  uVar15 = 0xffffffff;
  do {
    uStack0000000000000008._4_4_ = func_0x00d48e24(lVar7);
    if (lVar8 == 0) goto LAB_00d4933c;
    uStack0000000000000008._0_4_ = func_0x00d48e24(lVar8);
    if (uStack0000000000000008._4_4_ != (int)uStack0000000000000008) {
      plVar10 = (long *)FUN_00ab0530(*(undefined8 *)PTR_DAT_02cc3970,7);
      if (plVar10 == (long *)0x0) goto LAB_00d4933c;
      lVar11 = *(long *)puVar5;
      if ((lVar11 != 0) &&
         (lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar11 == 0)) {
LAB_00d49330:
        uVar13 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      if ((int)plVar10[3] == 0) goto LAB_00d49324;
      _uStack0000000000000004 = uVar15 + 0x2711;
      plVar10[4] = *(long *)puVar5;
      lVar11 = FUN_0158861c(&uStack0000000000000004,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 2) {
LAB_00d49324:
        uVar13 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar13,0);
      }
      plVar10[5] = lVar11;
      lVar11 = *(long *)puVar6;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 3) goto LAB_00d49324;
      plVar10[6] = *(long *)puVar6;
      lVar11 = FUN_01b77834((long)&uStack0000000000000008 + 4,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 4) goto LAB_00d49324;
      plVar10[7] = lVar11;
      lVar11 = *(long *)puVar4;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 5) goto LAB_00d49324;
      plVar10[8] = *(long *)puVar4;
      lVar11 = FUN_01b77834(&uStack0000000000000008,0);
      if ((lVar11 != 0) &&
         (lVar12 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40)), lVar12 == 0))
      goto LAB_00d49330;
      uVar14 = *(uint *)(plVar10 + 3);
      if (uVar14 < 6) goto LAB_00d49324;
      plVar10[9] = lVar11;
      lVar11 = *(long *)puVar3;
      if (lVar11 != 0) {
        lVar11 = thunk_FUN_00a53b54(lVar11,*(undefined8 *)(*plVar10 + 0x40));
        if (lVar11 == 0) goto LAB_00d49330;
        uVar14 = *(uint *)(plVar10 + 3);
      }
      if (uVar14 < 7) goto LAB_00d49324;
      plVar10[10] = *(long *)puVar3;
      uVar13 = FUN_01c26d70(plVar10,0);
      if (plVar9 == (long *)0x0) goto LAB_00d4933c;
      FUN_01c18520(plVar9,uVar13,0);
      FUN_01c29e30(plVar9,0);
      bVar16 = true;
    }
    uVar15 = uVar15 + 1;
  } while (uVar15 < 99);
  if (bVar16) {
    if (plVar9 == (long *)0x0) goto LAB_00d4933c;
    uVar13 = (**(code **)(*plVar9 + 0x168))(plVar9,*(undefined8 *)(*plVar9 + 0x170));
    uVar13 = FUN_01c19c44(*(undefined8 *)PTR_DAT_02cda360,uVar13,0);
  }
  else {
    uVar13 = *(undefined8 *)PTR_DAT_02cd7c20;
  }
  return uVar13;
}



/* get_IsScoreShared @ 00d48f74 */
/* C# metadata: private bool get_IsScoreShared() { } */

void IL2CPP_get_IsScoreShared_00d48f74(undefined8 *param_1,undefined8 param_2)

{
  *param_1 = param_2;
  return;
}



/* get_ProgressTracker @ 00d48f6c */
/* C# metadata: public ChallengeProgressTracker get_ProgressTracker() { } */

void IL2CPP_get_ProgressTracker_00d48f6c(long *param_1,undefined8 param_2)

{
  **(undefined8 **)(*param_1 + 0xb8) = param_2;
  return;
}



/* remove_OnCurrentChallengeChanged @ 00d48ecc */
/* C# metadata: public void remove_OnCurrentChallengeChanged(Action value) { } */

undefined4 IL2CPP_remove_OnCurrentChallengeChanged_00d48ecc(undefined8 param_1,undefined8 param_2)

{
  undefined4 unaff_w19;
  
  FUN_01148fa8(param_1,param_2,*(undefined8 *)PTR_DAT_02cb4a28);
  return unaff_w19;
}



/* add_OnCurrentChallengeChanged @ 00d48e2c */
/* C# metadata: public void add_OnCurrentChallengeChanged(Action value) { } */

uint IL2CPP_add_OnCurrentChallengeChanged_00d48e2c(long param_1)

{
  int iVar1;
  undefined8 uVar2;
  uint uVar3;
  long lVar4;
  
  if ((DAT_02eb3e52 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cb4a28);
    DAT_02eb3e52 = 1;
  }
  uVar3 = *(uint *)(param_1 + 0x20);
  if (0x26f < (int)uVar3) {
    func_0x00d48bbc(param_1);
    uVar3 = 0;
    *(undefined4 *)(param_1 + 0x20) = 0;
  }
  lVar4 = *(long *)(param_1 + 0x18);
  *(uint *)(param_1 + 0x20) = uVar3 + 1;
  if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  if (*(uint *)(lVar4 + 0x18) <= uVar3) {
    uVar2 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
    FUN_00ab05bc(uVar2,0);
  }
  uVar3 = *(uint *)(lVar4 + (long)(int)uVar3 * 4 + 0x20);
  uVar3 = uVar3 ^ uVar3 >> 0xb;
  uVar3 = (uVar3 & 0x13a58ad) << 7 ^ uVar3;
  iVar1 = *(int *)(param_1 + 0x28) + 1;
  uVar3 = (uVar3 & 0x1df8c) << 0xf ^ uVar3;
  *(int *)(param_1 + 0x28) = iVar1;
  if (*(long *)(param_1 + 0x10) != 0) {
    FUN_01148fa8(*(long *)(param_1 + 0x10),iVar1,*(undefined8 *)PTR_DAT_02cb4a28);
  }
  return uVar3 ^ uVar3 >> 0x12;
}



/* remove_OnUpdateChallengeNotifications @ 00d48d8c */
/* C# metadata: public void remove_OnUpdateChallengeNotifications(Action value) { } */

void IL2CPP_remove_OnUpdateChallengeNotifications_00d48d8c(void)

{
  uint uVar1;
  uint uVar2;
  long lVar3;
  undefined8 uVar4;
  ulong uVar5;
  long *unaff_x20;
  long unaff_x21;
  uint unaff_w23;
  
  lVar3 = *unaff_x20;
  uVar1 = *(uint *)(unaff_x21 + 0x20);
  uVar2 = *(uint *)(unaff_x21 + 0x650);
  if (((*(byte *)(lVar3 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar3 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
    lVar3 = *unaff_x20;
  }
  lVar3 = **(long **)(lVar3 + 0xb8);
  if (lVar3 == 0) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar5 = (ulong)uVar1 & 1;
  if ((*(uint *)(lVar3 + 0x18) <= (uint)uVar5) || (*(uint *)(unaff_x21 + 0x18) < 0x270)) {
    uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
    FUN_00ab05bc(uVar4,0);
  }
  *(uint *)(unaff_x21 + 0x9dc) =
       uVar2 ^ (uVar1 & 0x7ffffffe | unaff_w23 & 0x80000000) >> 1 ^
       *(uint *)(lVar3 + uVar5 * 4 + 0x20);
  return;
}



/* add_OnUpdateChallengeNotifications @ 00d48cec */
/* C# metadata: public void add_OnUpdateChallengeNotifications(Action value) { } */

void IL2CPP_add_OnUpdateChallengeNotifications_00d48cec(ulong param_1)

{
  uint uVar1;
  uint uVar2;
  long lVar3;
  undefined8 uVar4;
  long lVar5;
  ulong uVar6;
  ulong uVar7;
  ulong in_x10;
  long unaff_x19;
  long *unaff_x20;
  long unaff_x21;
  ulong unaff_x22;
  uint unaff_w23;
  long unaff_x24;
  
  while (uVar7 = in_x10, (uint)uVar7 - 0xe4 < (uint)param_1) {
    lVar3 = *unaff_x20;
    lVar5 = unaff_x21 + unaff_x22 * 4;
    uVar1 = *(uint *)(lVar5 + 0x24);
    uVar2 = *(uint *)(lVar5 + -0x36c);
    if (((*(byte *)(lVar3 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar3 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      lVar3 = *unaff_x20;
    }
    lVar5 = **(long **)(lVar3 + 0xb8);
    if (lVar5 == 0) {
LAB_00d48e20:
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    uVar6 = (ulong)uVar1 & 1;
    if ((*(uint *)(lVar5 + 0x18) <= (uint)uVar6) ||
       ((ulong)*(uint *)(unaff_x21 + 0x18) <= uVar7 - 1)) break;
    *(uint *)(unaff_x24 + 0x20) =
         uVar2 ^ (uVar1 & 0x7ffffffe | unaff_w23 & 0x80000000) >> 1 ^
         *(uint *)(lVar5 + uVar6 * 4 + 0x20);
    unaff_x21 = *(long *)(unaff_x19 + 0x18);
    if (unaff_x21 == 0) goto LAB_00d48e20;
    param_1 = *(ulong *)(unaff_x21 + 0x18);
    if ((param_1 & 0xffffffff) <= uVar7) break;
    unaff_x24 = unaff_x21 + uVar7 * 4;
    unaff_w23 = *(uint *)(unaff_x24 + 0x20);
    if (0x26e < (uint)uVar7) {
      if (((uint)param_1 != 0) && (0x18c < (uint)param_1)) {
        lVar5 = *unaff_x20;
        uVar1 = *(uint *)(unaff_x21 + 0x20);
        uVar2 = *(uint *)(unaff_x21 + 0x650);
        if (((*(byte *)(lVar5 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar5 + 0xe0) == 0)) {
          thunk_FUN_00a4b314();
          lVar5 = *unaff_x20;
        }
        lVar5 = **(long **)(lVar5 + 0xb8);
        if (lVar5 == 0) goto LAB_00d48e20;
        uVar7 = (ulong)uVar1 & 1;
        if (((uint)uVar7 < *(uint *)(lVar5 + 0x18)) && (0x26f < *(uint *)(unaff_x21 + 0x18))) {
          *(uint *)(unaff_x21 + 0x9dc) =
               uVar2 ^ (uVar1 & 0x7ffffffe | unaff_w23 & 0x80000000) >> 1 ^
               *(uint *)(lVar5 + uVar7 * 4 + 0x20);
          return;
        }
      }
      break;
    }
    in_x10 = uVar7 + 1;
    unaff_x22 = uVar7;
    if ((param_1 & 0xffffffff) <= uVar7 + 1) break;
  }
  uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar4,0);
}



/* remove_OnChallengeStartedFirstTime @ 00d48c4c */
/* C# metadata: public void remove_OnChallengeStartedFirstTime(Action<ChallengeInstanceData> value) { } */

void IL2CPP_remove_OnChallengeStartedFirstTime_00d48c4c(long param_1)

{
  uint uVar1;
  uint uVar2;
  long lVar3;
  long lVar4;
  undefined8 uVar5;
  uint uVar6;
  long lVar7;
  ulong uVar8;
  long lVar9;
  uint in_w9;
  ulong uVar10;
  long unaff_x19;
  long *unaff_x20;
  long unaff_x21;
  ulong unaff_x22;
  long unaff_x23;
  uint unaff_w24;
  ulong unaff_x25;
  ulong unaff_x26;
  uint unaff_w27;
  
  while( true ) {
    if (((in_w9 >> 2 & 1) != 0) && (*(int *)(param_1 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      param_1 = *unaff_x20;
    }
    lVar7 = **(long **)(param_1 + 0xb8);
    if (lVar7 == 0) goto LAB_00d48e20;
    if ((*(uint *)(lVar7 + 0x18) <= (uint)(unaff_x26 & 1)) ||
       ((ulong)*(uint *)(unaff_x21 + 0x18) <= unaff_x25 - 0x18d)) break;
    *(uint *)(unaff_x23 + 0x20) =
         unaff_w24 ^ ((uint)unaff_x26 & 0x7ffffffe | unaff_w27 & 0x80000000) >> 1 ^
         *(uint *)(lVar7 + (unaff_x26 & 1) * 4 + 0x20);
    uVar8 = unaff_x25 - 0x18c;
    if (0xe1 < unaff_x25 - 0x18d) {
      lVar7 = *(long *)(unaff_x19 + 0x18);
      goto joined_r0x00d48cbc;
    }
    unaff_x21 = *(long *)(unaff_x19 + 0x18);
    if (unaff_x21 == 0) goto LAB_00d48e20;
    uVar10 = (ulong)*(uint *)(unaff_x21 + 0x18);
    if (((uVar10 <= uVar8) || (unaff_x22 = unaff_x25 - 0x18b, uVar10 <= unaff_x22)) ||
       (unaff_x25 = unaff_x25 + 1, uVar10 <= unaff_x25)) break;
    param_1 = *unaff_x20;
    unaff_x23 = unaff_x21 + uVar8 * 4;
    unaff_w27 = *(uint *)(unaff_x23 + 0x20);
    unaff_x26 = (ulong)*(uint *)(unaff_x23 + 0x24);
    in_w9 = (uint)*(byte *)(param_1 + 0x133);
    unaff_w24 = *(uint *)(unaff_x21 + uVar8 * 4 + 0x654);
  }
LAB_00d48e14:
  uVar5 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar5,0);
joined_r0x00d48cbc:
  if (lVar7 == 0) {
LAB_00d48e20:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  uVar8 = *(ulong *)(lVar7 + 0x18);
  if ((uVar8 & 0xffffffff) <= unaff_x22) goto LAB_00d48e14;
  lVar4 = lVar7 + unaff_x22 * 4;
  uVar1 = *(uint *)(lVar4 + 0x20);
  uVar6 = (uint)uVar8;
  if (0x26e < (uint)unaff_x22) {
    if ((uVar6 == 0) || (uVar6 < 0x18d)) goto LAB_00d48e14;
    lVar4 = *unaff_x20;
    uVar6 = *(uint *)(lVar7 + 0x20);
    uVar2 = *(uint *)(lVar7 + 0x650);
    if (((*(byte *)(lVar4 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar4 + 0xe0) == 0)) {
      thunk_FUN_00a4b314();
      lVar4 = *unaff_x20;
    }
    lVar4 = **(long **)(lVar4 + 0xb8);
    if (lVar4 != 0) {
      uVar8 = (ulong)uVar6 & 1;
      if (((uint)uVar8 < *(uint *)(lVar4 + 0x18)) && (0x26f < *(uint *)(lVar7 + 0x18))) {
        *(uint *)(lVar7 + 0x9dc) =
             uVar2 ^ (uVar6 & 0x7ffffffe | uVar1 & 0x80000000) >> 1 ^
             *(uint *)(lVar4 + uVar8 * 4 + 0x20);
        return;
      }
      goto LAB_00d48e14;
    }
    goto LAB_00d48e20;
  }
  if (((uVar8 & 0xffffffff) <= unaff_x22 + 1) || (uVar6 <= (uint)unaff_x22 - 0xe3))
  goto LAB_00d48e14;
  lVar3 = *unaff_x20;
  lVar9 = lVar7 + unaff_x22 * 4;
  uVar6 = *(uint *)(lVar9 + 0x24);
  uVar2 = *(uint *)(lVar9 + -0x36c);
  if (((*(byte *)(lVar3 + 0x133) >> 2 & 1) != 0) && (*(int *)(lVar3 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
    lVar3 = *unaff_x20;
  }
  lVar9 = **(long **)(lVar3 + 0xb8);
  if (lVar9 == 0) goto LAB_00d48e20;
  uVar8 = (ulong)uVar6 & 1;
  if ((*(uint *)(lVar9 + 0x18) <= (uint)uVar8) || (*(uint *)(lVar7 + 0x18) <= unaff_x22))
  goto LAB_00d48e14;
  *(uint *)(lVar4 + 0x20) =
       uVar2 ^ (uVar6 & 0x7ffffffe | uVar1 & 0x80000000) >> 1 ^ *(uint *)(lVar9 + uVar8 * 4 + 0x20);
  lVar7 = *(long *)(unaff_x19 + 0x18);
  unaff_x22 = unaff_x22 + 1;
  goto joined_r0x00d48cbc;
}



/* add_OnChallengeStartedFirstTime @ 00d48bac */
/* C# metadata: public void add_OnChallengeStartedFirstTime(Action<ChallengeInstanceData> value) { } */

void IL2CPP_add_OnChallengeStartedFirstTime_00d48bac(void)

{
  undefined8 uVar1;
  
  uVar1 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar1,0);
}



/* remove_OnChallengeGroupUpdated @ 00d48b0c */
/* C# metadata: public void remove_OnChallengeGroupUpdated(Action<ChallengeInstanceData> value) { } */

void IL2CPP_remove_OnChallengeGroupUpdated_00d48b0c(long param_1)

{
  bool bVar1;
  int iVar2;
  undefined8 uVar3;
  uint uVar4;
  int iVar5;
  long lVar6;
  int unaff_w19;
  long unaff_x20;
  undefined4 unaff_w21;
  
  uVar4 = 1;
  *(undefined4 *)(param_1 + 0x20) = unaff_w21;
  *(undefined4 *)(unaff_x20 + 0x20) = 1;
  while( true ) {
    lVar6 = *(long *)(unaff_x20 + 0x18);
    if (lVar6 == 0) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
    if ((*(uint *)(lVar6 + 0x18) <= uVar4 - 1) || (*(uint *)(lVar6 + 0x18) <= uVar4)) break;
    *(int *)(lVar6 + 0x20 + (long)(int)uVar4 * 4) =
         *(int *)(lVar6 + 0x20 + (long)(int)(uVar4 - 1) * 4) * 0x10dcd;
    uVar4 = *(int *)(unaff_x20 + 0x20) + 1;
    *(uint *)(unaff_x20 + 0x20) = uVar4;
    if (0x26f < (int)uVar4) {
      func_0x00d48bbc();
      iVar2 = unaff_w19;
      iVar5 = unaff_w19;
      if (0x26f < unaff_w19) {
        do {
          func_0x00d48bbc();
          iVar5 = iVar2 + -0x270;
          bVar1 = 0x4df < iVar2;
          iVar2 = iVar5;
        } while (bVar1);
      }
      *(int *)(unaff_x20 + 0x20) = iVar5;
      *(int *)(unaff_x20 + 0x28) = unaff_w19;
      return;
    }
  }
  uVar3 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar3,0);
}



/* add_OnChallengeGroupUpdated @ 00d48a6c */
/* C# metadata: public void add_OnChallengeGroupUpdated(Action<ChallengeInstanceData> value) { } */

void IL2CPP_add_OnChallengeGroupUpdated_00d48a6c(void)

{
  return;
}



/* remove_OnClearChallenge @ 00d489cc */
/* C# metadata: public void remove_OnClearChallenge(Action<ChallengeInstanceData> value) { } */

void IL2CPP_remove_OnClearChallenge_00d489cc(void)

{
  return;
}



/* add_OnClearChallenge @ 00d4892c */
/* C# metadata: public void add_OnClearChallenge(Action<ChallengeInstanceData> value) { } */

void IL2CPP_add_OnClearChallenge_00d4892c(void)

{
  FUN_0103ec3c();
  return;
}



/* remove_OnSkipCooldown @ 00d4888c */
/* C# metadata: public void remove_OnSkipCooldown(Action<string, Currency> value) { } */

void IL2CPP_remove_OnSkipCooldown_00d4888c(undefined8 param_1)

{
  long *plVar1;
  undefined8 *puVar2;
  long lVar3;
  ulong uVar4;
  int *piVar5;
  long unaff_x19;
  
  plVar1 = (long *)FUN_0103f0f4(param_1,0);
  if (plVar1 != (long *)0x0) {
    lVar3 = *plVar1;
    if ((ulong)*(ushort *)(lVar3 + 0x12a) != 0) {
      uVar4 = 0;
      piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
      do {
        if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_02ce0e80) {
          puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 5) * 0x10 + 0x138);
          goto LAB_00d488fc;
        }
        uVar4 = uVar4 + 1;
        piVar5 = piVar5 + 4;
      } while (uVar4 < *(ushort *)(lVar3 + 0x12a));
    }
    puVar2 = (undefined8 *)FUN_00a48c58(plVar1,*(long *)PTR_DAT_02ce0e80,5);
LAB_00d488fc:
    (*(code *)*puVar2)(plVar1);
  }
  if (((*(long *)(unaff_x19 + 0x20) == 0) || (lVar3 = func_0x00d48774(), lVar3 == 0)) ||
     (*(long *)(lVar3 + 0x30) == 0)) {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_0103ec3c(*(long *)(lVar3 + 0x30),0);
  return;
}



/* add_OnSkipCooldown @ 00d487ec */
/* C# metadata: public void add_OnSkipCooldown(Action<string, Currency> value) { } */

void IL2CPP_add_OnSkipCooldown_00d487ec(void)

{
  undefined8 uVar1;
  long unaff_x19;
  long *unaff_x21;
  
  if (((*(byte *)(*unaff_x21 + 0x133) >> 2 & 1) != 0) && (*(int *)(*unaff_x21 + 0xe0) == 0)) {
    thunk_FUN_00a4b314();
  }
  uVar1 = FUN_0132df90(*(undefined8 *)PTR_DAT_02ce8f18);
  *(undefined8 *)(unaff_x19 + 0x18) = uVar1;
  return;
}



/* remove_OnChallengeUpdated @ 00d4874c */
/* C# metadata: public void remove_OnChallengeUpdated(Action<string, RewardState> value) { } */

void IL2CPP_remove_OnChallengeUpdated_00d4874c(long param_1)

{
  long lVar1;
  
  if (((param_1 == 0) || (lVar1 = func_0x00d48774(), lVar1 == 0)) || (*(long *)(lVar1 + 0x30) == 0))
  {
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  FUN_0103ec3c(*(long *)(lVar1 + 0x30),0);
  return;
}



/* add_OnChallengeUpdated @ 00d486ac */
/* C# metadata: public void add_OnChallengeUpdated(Action<string, RewardState> value) { } */

void IL2CPP_add_OnChallengeUpdated_00d486ac(long param_1)

{
  long lVar1;
  long *plVar2;
  undefined8 *puVar3;
  ulong uVar4;
  int *piVar5;
  long unaff_x19;
  
  if ((((param_1 != 0) && (lVar1 = func_0x00d48774(), lVar1 != 0)) && (*(long *)(lVar1 + 0x30) != 0)
      ) && ((lVar1 = *(long *)(*(long *)(lVar1 + 0x30) + 0x28), lVar1 != 0 &&
            (plVar2 = (long *)FUN_0103f0f4(lVar1,0), plVar2 != (long *)0x0)))) {
    lVar1 = *plVar2;
    if ((ulong)*(ushort *)(lVar1 + 0x12a) != 0) {
      uVar4 = 0;
      piVar5 = (int *)(*(long *)(lVar1 + 0xb0) + 8);
      do {
        if (*(long *)(piVar5 + -2) == *(long *)PTR_DAT_02ce0e80) {
          puVar3 = (undefined8 *)(lVar1 + (long)(*piVar5 + 4) * 0x10 + 0x138);
          goto LAB_00d48738;
        }
        uVar4 = uVar4 + 1;
        piVar5 = piVar5 + 4;
      } while (uVar4 < *(ushort *)(lVar1 + 0x12a));
    }
    puVar3 = (undefined8 *)FUN_00a48c58(plVar2,*(long *)PTR_DAT_02ce0e80,4);
LAB_00d48738:
    (*(code *)*puVar3)(plVar2);
    if (((*(long *)(unaff_x19 + 0x20) != 0) && (lVar1 = func_0x00d48774(), lVar1 != 0)) &&
       (*(long *)(lVar1 + 0x30) != 0)) {
      FUN_0103ec3c(*(long *)(lVar1 + 0x30),0);
      return;
    }
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* remove_OnEliteChallengeRewardCollected @ 00d4860c */
/* C# metadata: public void remove_OnEliteChallengeRewardCollected(EliteChallengeClaimedAnalyticsEvent value) { } */

long IL2CPP_remove_OnEliteChallengeRewardCollected_00d4860c(void)

{
  long lVar1;
  ulong uVar2;
  long unaff_x19;
  long lVar3;
  uint unaff_w20;
  long unaff_x21;
  undefined8 *unaff_x22;
  undefined8 uVar4;
  long unaff_x25;
  long unaff_x26;
  undefined1 unaff_w27;
  
  do {
    thunk_FUN_00a52b84();
    *(undefined1 *)(unaff_x25 + 0xe4a) = unaff_w27;
    lVar3 = unaff_x19;
    do {
      if (lVar3 == 0) {
LAB_00d48654:
                    /* WARNING: Subroutine does not return */
        FUN_00ab05f0();
      }
      if ((*(uint *)(lVar3 + 0x10) & 0xfffffffe) != 2) {
        return lVar3;
      }
      lVar1 = FUN_00c8dc04(0);
      if (lVar1 == 0) goto LAB_00d48654;
      uVar2 = FUN_00d740b4(lVar1,lVar3,0);
      if ((uVar2 & 1) != 0) {
        return lVar3;
      }
      if ((unaff_x21 == 0) || (lVar1 = *(long *)(unaff_x21 + 0x30), lVar1 == 0)) goto LAB_00d48654;
      if ((int)*(uint *)(lVar1 + 0x18) <= (int)unaff_w20) {
        return 0;
      }
      if (*(uint *)(lVar1 + 0x18) <= unaff_w20) {
        uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar4,0);
      }
      lVar1 = *(long *)(lVar1 + unaff_x26);
      if (lVar1 == 0) goto LAB_00d48654;
      if (*(int *)(lVar1 + 0x10) != 2) {
        return 0;
      }
      uVar4 = *(undefined8 *)(lVar1 + 0x18);
      unaff_x19 = thunk_FUN_00a53c50(*unaff_x22);
      FUN_00d47b80(unaff_x19,uVar4);
      if (unaff_x19 == 0) goto LAB_00d48654;
      unaff_w20 = unaff_w20 + 1;
      unaff_x26 = unaff_x26 + 8;
      *(undefined4 *)(unaff_x19 + 0x20) = *(undefined4 *)(lVar3 + 0x20);
      lVar3 = unaff_x19;
    } while ((*(byte *)(unaff_x25 + 0xe4a) & 1) != 0);
  } while( true );
}



/* add_OnEliteChallengeRewardCollected @ 00d4856c */
/* C# metadata: public void add_OnEliteChallengeRewardCollected(EliteChallengeClaimedAnalyticsEvent value) { } */

long IL2CPP_add_OnEliteChallengeRewardCollected_00d4856c(long param_1,long param_2)

{
  long lVar1;
  ulong uVar2;
  uint uVar3;
  ulong unaff_x20;
  undefined8 *unaff_x22;
  undefined8 uVar4;
  long lVar5;
  
  lVar5 = (-(unaff_x20 >> 0x1f & 1) & 0xfffffff800000000 | (unaff_x20 & 0xffffffff) << 3) + 0x20;
  while( true ) {
    if ((DAT_02eb3e4a & 1) == 0) {
      thunk_FUN_00a52b84();
      DAT_02eb3e4a = 1;
    }
    if (param_1 == 0) break;
    if ((*(uint *)(param_1 + 0x10) & 0xfffffffe) != 2) {
      return param_1;
    }
    lVar1 = FUN_00c8dc04(0);
    if (lVar1 == 0) break;
    uVar2 = FUN_00d740b4(lVar1,param_1,0);
    if ((uVar2 & 1) != 0) {
      return param_1;
    }
    if ((param_2 == 0) || (lVar1 = *(long *)(param_2 + 0x30), lVar1 == 0)) break;
    uVar3 = (uint)unaff_x20;
    if ((int)*(uint *)(lVar1 + 0x18) <= (int)uVar3) {
      return 0;
    }
    if (*(uint *)(lVar1 + 0x18) <= uVar3) {
      uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
      FUN_00ab05bc(uVar4,0);
    }
    lVar1 = *(long *)(lVar1 + lVar5);
    if (lVar1 == 0) break;
    if (*(int *)(lVar1 + 0x10) != 2) {
      return 0;
    }
    uVar4 = *(undefined8 *)(lVar1 + 0x18);
    lVar1 = thunk_FUN_00a53c50(*unaff_x22);
    FUN_00d47b80(lVar1,uVar4);
    if (lVar1 == 0) break;
    unaff_x20 = (ulong)(uVar3 + 1);
    lVar5 = lVar5 + 8;
    *(undefined4 *)(lVar1 + 0x20) = *(undefined4 *)(param_1 + 0x20);
    param_1 = lVar1;
  }
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* remove_OnEliteChallengeJoined @ 00d484cc */
/* C# metadata: public void remove_OnEliteChallengeJoined(EliteChallengeJoinedAnalyticsEvent value) { } */

void IL2CPP_remove_OnEliteChallengeJoined_00d484cc(long param_1)

{
  uint uVar1;
  uint uVar2;
  undefined4 uVar3;
  ulong uVar4;
  long lVar5;
  long unaff_x19;
  long unaff_x20;
  long unaff_x21;
  undefined4 unaff_w23;
  undefined8 *unaff_x24;
  int unaff_w27;
  long lVar6;
  float unaff_s8;
  float fVar7;
  
  while (*(long *)(param_1 + 0x20) != 0) {
    uVar3 = FUN_013f845c(unaff_w23,*(undefined4 *)(*(long *)(param_1 + 0x20) + 0x28),0);
    *(undefined4 *)(unaff_x21 + 0x24) = uVar3;
    FUN_01ff6d88();
    do {
      do {
        if (unaff_w27 < 0) {
          do {
            if (unaff_x20 == 0) goto LAB_00d48540;
            FUN_01ff50b0();
            if (*(int *)(unaff_x19 + 0x18) < 1) {
              return;
            }
            unaff_x21 = thunk_FUN_00a53c50(*unaff_x24);
            FUN_019de16c(unaff_x21,0);
            if (*(int *)(unaff_x19 + 0x18) == 0) {
              FUN_0173a73c(0);
            }
            lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
            if ((lVar5 == 0) || (unaff_x21 == 0)) goto LAB_00d48540;
            *(undefined8 *)(unaff_x21 + 0x18) = *(undefined8 *)(lVar5 + 0x18);
            if (*(int *)(unaff_x19 + 0x18) == 0) {
              FUN_0173a73c(0);
            }
            lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
            if (lVar5 == 0) goto LAB_00d48540;
            *(undefined4 *)(unaff_x21 + 0x10) = *(undefined4 *)(lVar5 + 0x10);
            if (*(int *)(unaff_x19 + 0x18) == 0) {
              FUN_0173a73c(0);
            }
            lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
            if (lVar5 == 0) goto LAB_00d48540;
            *(undefined4 *)(unaff_x21 + 0x20) = *(undefined4 *)(lVar5 + 0x24);
            if (*(int *)(unaff_x19 + 0x18) == 0) {
              FUN_0173a73c(0);
            }
            lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
            if (lVar5 == 0) goto LAB_00d48540;
            *(undefined4 *)(unaff_x21 + 0x24) = *(undefined4 *)(lVar5 + 0x28);
            if (*(int *)(unaff_x19 + 0x18) == 0) {
              FUN_0173a73c(0);
            }
            lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
            if (lVar5 == 0) goto LAB_00d48540;
            *(float *)(unaff_x21 + 0x28) = (float)*(int *)(lVar5 + 0x20) / unaff_s8;
            FUN_01ff6d88();
            uVar2 = *(uint *)(unaff_x19 + 0x18);
          } while ((int)(uVar2 - 1) < 0);
          unaff_w27 = uVar2 - 2;
        }
        else {
          uVar2 = *(uint *)(unaff_x19 + 0x18);
          unaff_w27 = unaff_w27 + -1;
        }
        uVar1 = unaff_w27 + 1;
        if (uVar2 <= uVar1) {
          FUN_0173a73c(0);
        }
        lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + (long)(int)uVar1 * 8 + 0x20);
        if (lVar5 == 0) goto LAB_00d48540;
      } while (*(int *)(lVar5 + 0x10) != *(int *)(unaff_x21 + 0x10));
      lVar6 = (long)(int)uVar1;
      if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
        FUN_0173a73c(0);
        lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar6 * 8 + 0x20);
        if (lVar5 == 0) goto LAB_00d48540;
      }
      uVar4 = FUN_01c2129c(*(undefined8 *)(lVar5 + 0x18),*(undefined8 *)(unaff_x21 + 0x18),0);
    } while ((uVar4 & 1) == 0);
    fVar7 = *(float *)(unaff_x21 + 0x28);
    if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
      FUN_0173a73c(0);
    }
    lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar6 * 8 + 0x20);
    if (lVar5 == 0) break;
    uVar3 = *(undefined4 *)(unaff_x21 + 0x20);
    *(float *)(unaff_x21 + 0x28) = fVar7 + (float)*(int *)(lVar5 + 0x20) / unaff_s8;
    if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
      FUN_0173a73c(0);
    }
    lVar5 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar6 * 8 + 0x20);
    if (lVar5 == 0) break;
    uVar3 = FUN_014094a8(uVar3,*(undefined4 *)(lVar5 + 0x24),0);
    *(undefined4 *)(unaff_x21 + 0x20) = uVar3;
    unaff_w23 = *(undefined4 *)(unaff_x21 + 0x24);
    if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
      FUN_0173a73c(0);
    }
    param_1 = *(long *)(unaff_x19 + 0x10) + lVar6 * 8;
  }
LAB_00d48540:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* add_OnEliteChallengeJoined @ 00d4842c */
/* C# metadata: public void add_OnEliteChallengeJoined(EliteChallengeJoinedAnalyticsEvent value) { } */
/* BOUNDARY UNRESOLVED: no function */

/* remove_OnChallengeRewardCollected @ 00d4838c */
/* C# metadata: public void remove_OnChallengeRewardCollected(ChallengeAnalyticsEvent value) { } */
/* BOUNDARY UNRESOLVED: no function */

/* add_OnChallengeRewardCollected @ 00d482ec */
/* C# metadata: public void add_OnChallengeRewardCollected(ChallengeAnalyticsEvent value) { } */
/* BOUNDARY UNRESOLVED: no function */

/* remove_OnChallengeRewardUnlocked @ 00d4824c */
/* C# metadata: public void remove_OnChallengeRewardUnlocked(ChallengeAnalyticsEvent value) { } */

long IL2CPP_remove_OnChallengeRewardUnlocked_00d4824c(void)

{
  uint uVar1;
  uint uVar2;
  undefined *puVar3;
  undefined *puVar4;
  undefined4 uVar5;
  long lVar6;
  long lVar7;
  ulong uVar8;
  long lVar9;
  long unaff_x19;
  long unaff_x20;
  int iVar10;
  long lVar11;
  float unaff_s8;
  float fVar12;
  
  thunk_FUN_00a52b84(PTR_DAT_02c9b548);
  thunk_FUN_00a52b84(PTR_DAT_02ca5c58);
  thunk_FUN_00a52b84(PTR_DAT_02cc6a68);
  *(undefined1 *)(unaff_x20 + 0xe4b) = 1;
  lVar6 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02ca5c58);
  FUN_01ff4450(lVar6,*(undefined8 *)PTR_DAT_02cedee8);
  puVar4 = PTR_DAT_02cd2f00;
  puVar3 = PTR_DAT_02cc6a68;
  if (unaff_x19 != 0) {
    iVar10 = *(int *)(unaff_x19 + 0x18);
    while( true ) {
      if (iVar10 < 1) {
        return lVar6;
      }
      lVar7 = thunk_FUN_00a53c50(*(undefined8 *)puVar3);
      FUN_019de16c(lVar7,0);
      if (*(int *)(unaff_x19 + 0x18) == 0) {
        FUN_0173a73c(0);
      }
      lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
      if ((lVar9 == 0) || (lVar7 == 0)) break;
      *(undefined8 *)(lVar7 + 0x18) = *(undefined8 *)(lVar9 + 0x18);
      if (*(int *)(unaff_x19 + 0x18) == 0) {
        FUN_0173a73c(0);
      }
      lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
      if (lVar9 == 0) break;
      *(undefined4 *)(lVar7 + 0x10) = *(undefined4 *)(lVar9 + 0x10);
      if (*(int *)(unaff_x19 + 0x18) == 0) {
        FUN_0173a73c(0);
      }
      lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
      if (lVar9 == 0) break;
      *(undefined4 *)(lVar7 + 0x20) = *(undefined4 *)(lVar9 + 0x24);
      if (*(int *)(unaff_x19 + 0x18) == 0) {
        FUN_0173a73c(0);
      }
      lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
      if (lVar9 == 0) break;
      *(undefined4 *)(lVar7 + 0x24) = *(undefined4 *)(lVar9 + 0x28);
      if (*(int *)(unaff_x19 + 0x18) == 0) {
        FUN_0173a73c(0);
      }
      lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + 0x20);
      if (lVar9 == 0) break;
      *(float *)(lVar7 + 0x28) = (float)*(int *)(lVar9 + 0x20) / unaff_s8;
      FUN_01ff6d88();
      uVar2 = *(uint *)(unaff_x19 + 0x18);
      if (-1 < (int)(uVar2 - 1)) {
        iVar10 = uVar2 - 2;
        while( true ) {
          uVar1 = iVar10 + 1;
          if (uVar2 <= uVar1) {
            FUN_0173a73c(0);
          }
          lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + (long)(int)uVar1 * 8 + 0x20);
          if (lVar9 == 0) goto LAB_00d48540;
          if (*(int *)(lVar9 + 0x10) == *(int *)(lVar7 + 0x10)) {
            lVar11 = (long)(int)uVar1;
            if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
              FUN_0173a73c(0);
              lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar11 * 8 + 0x20);
              if (lVar9 == 0) goto LAB_00d48540;
            }
            uVar8 = FUN_01c2129c(*(undefined8 *)(lVar9 + 0x18),*(undefined8 *)(lVar7 + 0x18),0);
            if ((uVar8 & 1) != 0) {
              fVar12 = *(float *)(lVar7 + 0x28);
              if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
                FUN_0173a73c(0);
              }
              lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar11 * 8 + 0x20);
              if (lVar9 == 0) goto LAB_00d48540;
              uVar5 = *(undefined4 *)(lVar7 + 0x20);
              *(float *)(lVar7 + 0x28) = fVar12 + (float)*(int *)(lVar9 + 0x20) / unaff_s8;
              if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
                FUN_0173a73c(0);
              }
              lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar11 * 8 + 0x20);
              if (lVar9 == 0) goto LAB_00d48540;
              uVar5 = FUN_014094a8(uVar5,*(undefined4 *)(lVar9 + 0x24),0);
              *(undefined4 *)(lVar7 + 0x20) = uVar5;
              uVar5 = *(undefined4 *)(lVar7 + 0x24);
              if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
                FUN_0173a73c(0);
              }
              lVar9 = *(long *)(*(long *)(unaff_x19 + 0x10) + lVar11 * 8 + 0x20);
              if (lVar9 == 0) goto LAB_00d48540;
              uVar5 = FUN_013f845c(uVar5,*(undefined4 *)(lVar9 + 0x28),0);
              *(undefined4 *)(lVar7 + 0x24) = uVar5;
              FUN_01ff6d88();
            }
          }
          if (iVar10 < 0) break;
          uVar2 = *(uint *)(unaff_x19 + 0x18);
          iVar10 = iVar10 + -1;
        }
      }
      if (lVar6 == 0) break;
      FUN_01ff50b0(lVar6,lVar7,*(undefined8 *)puVar4);
      iVar10 = *(int *)(unaff_x19 + 0x18);
    }
  }
LAB_00d48540:
                    /* WARNING: Subroutine does not return */
  FUN_00ab05f0();
}



/* add_OnChallengeRewardUnlocked @ 00d481ac */
/* C# metadata: public void add_OnChallengeRewardUnlocked(ChallengeAnalyticsEvent value) { } */

void IL2CPP_add_OnChallengeRewardUnlocked_00d481ac(void)

{
  long lVar1;
  undefined8 uVar2;
  long unaff_x20;
  long unaff_x21;
  ulong unaff_x22;
  long unaff_x23;
  
  do {
    FUN_01ff50b0();
    do {
      unaff_x22 = unaff_x22 + 1;
      if ((long)(int)*(uint *)(unaff_x21 + 0x18) <= (long)unaff_x22) {
        return;
      }
      if (*(uint *)(unaff_x21 + 0x18) <= unaff_x22) {
        uVar2 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar2,0);
      }
      lVar1 = func_0x00d48544(*(undefined8 *)(unaff_x23 + unaff_x22 * 8));
    } while (lVar1 == 0);
    if (unaff_x20 == 0) {
                    /* WARNING: Subroutine does not return */
      FUN_00ab05f0();
    }
  } while( true );
}



/* IsRunning @ 00d44aa4 */
/* C# metadata: public bool IsRunning(ChallengeInstanceData instanceData) { } */

undefined8 IL2CPP_IsRunning_00d44aa4(long param_1,undefined8 param_2,long param_3)

{
  uint uVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  ulong in_x9;
  ulong in_x10;
  int *in_x11;
  long unaff_x19;
  
  do {
    if (in_x9 <= in_x10) {
      puVar2 = (undefined8 *)FUN_00a48c58();
LAB_00d44b3c:
      uVar1 = (*(code *)*puVar2)();
      if (*(uint *)(unaff_x19 + 0x18) <= uVar1) {
        uVar3 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar3,0);
      }
      return *(undefined8 *)(unaff_x19 + (long)(int)uVar1 * 8 + 0x20);
    }
    if (*(long *)(in_x11 + 2) == param_3) {
      puVar2 = (undefined8 *)(param_1 + (long)(in_x11[4] + 1) * 0x10 + 0x138);
      goto LAB_00d44b3c;
    }
    in_x10 = in_x10 + 1;
    in_x11 = in_x11 + 4;
  } while( true );
}



/* GetChallengeUIData @ 00d4403c */
/* C# metadata: public ChallengeUIData GetChallengeUIData(string challengeId) { } */

void IL2CPP_GetChallengeUIData_00d4403c(void)

{
  FUN_021c125c();
  return;
}



/* MarkChallengeFTUEAsSeen @ 00d43fb8 */
/* C# metadata: public void MarkChallengeFTUEAsSeen(ChallengeInstanceData challengeInstance) { } */

undefined8 IL2CPP_MarkChallengeFTUEAsSeen_00d43fb8(void)

{
  long lVar1;
  undefined8 uVar2;
  uint in_w8;
  long unaff_x19;
  long unaff_x20;
  long unaff_x21;
  undefined8 unaff_x22;
  long unaff_x24;
  
  if (1 < in_w8) {
    *(undefined8 *)(unaff_x24 + 0x28) = unaff_x22;
    if (unaff_x21 != 0) {
      lVar1 = thunk_FUN_00a53b54();
      if (lVar1 == 0) goto LAB_00d44058;
      in_w8 = *(uint *)(unaff_x24 + 0x18);
    }
    if (2 < in_w8) {
      *(long *)(unaff_x24 + 0x30) = unaff_x21;
      if (unaff_x20 != 0) {
        lVar1 = thunk_FUN_00a53b54();
        if (lVar1 == 0) {
LAB_00d44058:
          uVar2 = thunk_FUN_00a4ae10();
                    /* WARNING: Subroutine does not return */
          FUN_00ab05bc(uVar2,0);
        }
        in_w8 = *(uint *)(unaff_x24 + 0x18);
      }
      if (3 < in_w8) {
        *(long *)(unaff_x24 + 0x38) = unaff_x20;
        thunk_FUN_00a52b84(PTR_DAT_02cafae8);
        uVar2 = FUN_01c25d84();
        if (*(long *)(unaff_x19 + 0x68) == 0) {
                    /* WARNING: Subroutine does not return */
          FUN_00ab05f0();
        }
        FUN_021c125c(*(long *)(unaff_x19 + 0x68),uVar2,0);
        return uVar2;
      }
    }
  }
  uVar2 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
  FUN_00ab05bc(uVar2,0);
}



/* ShouldShowChallengeFTUE @ 00d43e38 */
/* C# metadata: public bool ShouldShowChallengeFTUE(ChallengeInstanceData challengeInstance) { } */

undefined8
IL2CPP_ShouldShowChallengeFTUE_00d43e38
          (ulong param_1,long param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  long *plVar3;
  long unaff_x22;
  long lVar4;
  
  if ((param_1 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cd9738);
    *(undefined1 *)(unaff_x22 + 0xe12) = 1;
  }
  uVar1 = FUN_00d43b20(param_2,param_3);
  if (*(long *)(param_2 + 0x60) == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d43efc to 00d43eff has its CatchHandler @ 00d43f10 */
    FUN_00ab05f0();
  }
                    /* try { // try from 00d43e74 to 00d43e7f has its CatchHandler @ 00d43f24 */
  FUN_01c2951c(*(long *)(param_2 + 0x60),0);
  lVar4 = *(long *)(param_2 + 0x60);
  if (((*(byte *)(*(long *)PTR_DAT_02cd9738 + 0x133) >> 2 & 1) != 0) &&
     (*(int *)(*(long *)PTR_DAT_02cd9738 + 0xe0) == 0)) {
                    /* try { // try from 00d43ea0 to 00d43ea3 has its CatchHandler @ 00d43f14 */
    thunk_FUN_00a4b314();
  }
                    /* try { // try from 00d43ea4 to 00d43eaf has its CatchHandler @ 00d43f20 */
  uVar2 = FUN_01b9b96c(0);
  if (lVar4 == 0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d43f00 to 00d43f03 has its CatchHandler @ 00d43f0c */
    FUN_00ab05f0(uVar2,uVar2);
  }
                    /* try { // try from 00d43eb4 to 00d43ecb has its CatchHandler @ 00d43f1c */
  FUN_01c2ab68(lVar4,uVar2,uVar1,param_4);
  plVar3 = *(long **)(param_2 + 0x60);
  if (plVar3 == (long *)0x0) {
                    /* WARNING: Subroutine does not return */
                    /* try { // try from 00d43f04 to 00d43f07 has its CatchHandler @ 00d43f08 */
    FUN_00ab05f0();
  }
                    /* try { // try from 00d43edc to 00d43edf has its CatchHandler @ 00d43f18 */
  uVar1 = (**(code **)(*plVar3 + 0x168))(plVar3,*(undefined8 *)(*plVar3 + 0x170));
  return uVar1;
}



/* GetChallenge @ 00d42acc */
/* C# metadata: public ChallengeInstanceData GetChallenge(string challengeId) { } */

undefined8 IL2CPP_GetChallenge_00d42acc(void)

{
  ulong uVar1;
  undefined8 uVar2;
  
  uVar1 = FUN_01c2129c();
  if ((uVar1 & 1) == 0) {
    uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cce2b8);
    FUN_00da8710(uVar2,0);
  }
  else {
    uVar2 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cc4928);
    FUN_00da8b04(uVar2,0);
  }
  return uVar2;
}



/* IsAccessGranted @ 00d41e4c */
/* C# metadata: public bool IsAccessGranted(ChallengeInstanceData instanceData) { } */

void IL2CPP_IsAccessGranted_00d41e4c(long param_1,long param_2)

{
  undefined4 uVar1;
  undefined *puVar2;
  undefined *puVar3;
  undefined8 uVar4;
  long lVar5;
  undefined8 uVar6;
  ulong uVar7;
  long lVar8;
  ulong uVar9;
  undefined8 uStack0000000000000018;
  undefined8 in_stack_00000020;
  undefined4 in_stack_00000028;
  
  if ((DAT_02eb3e08 & 1) == 0) {
    thunk_FUN_00a52b84(PTR_DAT_02cc9e80);
    thunk_FUN_00a52b84(PTR_DAT_02cc8e00);
    thunk_FUN_00a52b84(PTR_DAT_02cb1c28);
    thunk_FUN_00a52b84(PTR_DAT_02c92fc8);
    DAT_02eb3e08 = 1;
  }
  puVar3 = PTR_DAT_02cc9e80;
  puVar2 = PTR_DAT_02c92fc8;
  lVar8 = *(long *)(param_1 + 0x20);
  if (lVar8 == 0) {
LAB_00d42030:
                    /* WARNING: Subroutine does not return */
    FUN_00ab05f0();
  }
  if (0 < (int)*(ulong *)(lVar8 + 0x18)) {
    uVar9 = 0;
    uVar7 = *(ulong *)(lVar8 + 0x18) & 0xffffffff;
    do {
      if (uVar7 <= uVar9) {
        uVar4 = thunk_FUN_00a4aa18();
                    /* WARNING: Subroutine does not return */
        FUN_00ab05bc(uVar4,0);
      }
      if (param_2 == 0) goto LAB_00d42030;
      uVar1 = *(undefined4 *)(lVar8 + 0x20 + uVar9 * 4);
      uVar7 = FUN_011a49e8(param_2,uVar1,0);
      if ((uVar7 & 1) == 0) {
        uStack0000000000000018 = 0;
        in_stack_00000020 = 0;
        in_stack_00000028 = 0;
        FUN_021996c8(0,0,0,0,0x41700000,&uStack0000000000000018,0);
        if (((*(byte *)(*(long *)PTR_DAT_02cc8e00 + 0x133) >> 2 & 1) != 0) &&
           (*(int *)(*(long *)PTR_DAT_02cc8e00 + 0xe0) == 0)) {
          thunk_FUN_00a4b314();
        }
        FUN_021998d4(0);
        uVar4 = thunk_FUN_00a53c50(*(undefined8 *)PTR_DAT_02cb1c28);
        FUN_02199618(0x3f800000,uVar4,0);
        lVar5 = FUN_011a23c4(param_2,0);
        uVar6 = thunk_FUN_00a53c50(*(undefined8 *)puVar2);
        FUN_0119d18c(uVar6,uVar1,param_2,uVar4,0);
        if (lVar5 == 0) goto LAB_00d42030;
        FUN_01f03ffc(lVar5,uVar1,uVar6,*(undefined8 *)puVar3);
      }
      uVar7 = (ulong)*(uint *)(lVar8 + 0x18);
      uVar9 = uVar9 + 1;
    } while ((long)uVar9 < (long)(int)*(uint *)(lVar8 + 0x18));
  }
  return;
}



