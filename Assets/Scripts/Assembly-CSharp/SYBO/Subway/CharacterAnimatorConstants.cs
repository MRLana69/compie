namespace SYBO.Subway
{
	public static class CharacterAnimatorConstants
	{
		public enum Layer
		{
			Base = 0,
			Pogostick = 1,
			Jetpack = 2,
			Sneakers = 3,
			Hoverboard = 4
		}

		public static readonly int ParamTrigger_RunStart;

		public static readonly int ParamTrigger_Reset;

		public static readonly int ParamTrigger_Roll;

		public static readonly int ParamTrigger_Jump;

		public static readonly int ParamBool_Jumping;

		public static readonly int ParamBool_Falling;

		public static readonly int ParamBool_SkipFall;

		public static readonly int ParamFloat_LandSpeed;

		public static readonly int ParamTrigger_DoubleJump;

		public static readonly int ParamTrigger_LaneChangeLeft;

		public static readonly int ParamTrigger_LaneChangeRight;

		public static readonly int ParamBool_HasHoverboard;

		public static readonly int ParamTrigger_GetOnBoard;

		public static readonly int ParamBool_Grinding;

		public static readonly int ParamFloat_SpeedMultiplier;

		public static readonly int ParamBool_HasMagnet;

		public static readonly int ParamTrigger_ForceRun;

		public static readonly int ParamTrigger_Stumble;

		public static readonly int ParamInt_StumbleType;

		public static readonly int ParamInt_HorizontalHit;

		public static readonly int ParamInt_VerticalHit;

		public static readonly int ParamTrigger_Die;

		public static readonly int ParamTrigger_HitMovingTrain;

		public static readonly int ParamTrigger_StumbleDeath;

		public const string ParamTrigger_ScrollPose_Name = "ScrollPose";

		public const string ParamTrigger_EventScreenPose_Name = "EventScreenPose";

		public const string ParamTrigger_OutfitChanged_Name = "OutfitChanged";

		public const string ParamInt_OutfitIndex_Name = "OutfitIndex";

		public const string ParamTrigger_EventBreath_Name = "EventBreath";

		public static readonly int ParamTrigger_ScrollPose;

		public static readonly int ParamTrigger_EventScreenPose;

		public static readonly int ParamTrigger_OutfitChanged;

		public static readonly int ParamInt_OutfitIndex;

		public static readonly int ParamTrigger_EventBreath;

		public const string Layer_Hoverboard = "Hoverboard";

		public const string State_HoverboardPreviewIntro = "HoverboardPreviewIntro";

		public const string State_HoverboardPreviewIdle = "HoverboardPreviewIdle";

		public const string State_HoverboardUnlockIntro = "HoverboardUnlockIntro";

		public static readonly int ParamTrigger_PlayHoverboardPreview;

		public static readonly int ParamTrigger_PlayHoverboardUnlock;

		public static readonly int ParamTrigger_CelebrationAnimation;

		public const string ParamTrigger_UnlockOutfit_Name = "UnlockOutfit";

		public static readonly int ParamTrigger_UnlockOutfit;

		public static readonly int ParamTrigger_HighscoreRunMain;
	}
}
