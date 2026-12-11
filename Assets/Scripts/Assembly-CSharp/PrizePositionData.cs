using System.Collections.Generic;
using UnityEngine;
using WeeklyHunt;

public static class PrizePositionData
{
	public struct TransformValues
	{
		public Vector3 PositionOffset;

		public Vector3 RotationOffset;

		public Vector3 ScaleOffset;

		public TransformValues(Vector3 positionOffset, Vector3 rotation, Vector3 scale)
		{
			PositionOffset = default;
			RotationOffset = default;
			ScaleOffset = default;
		}
	}

	public static Vector3 HOVERBOARD_POSITION_OFFSET;

	public static Vector3 HOVERBOARD_SCALE_OFFSET;

	public static Vector3 HOVERBOARD_ROTATION_OFFSET;

	public static Vector3 KEY_POSITION_OFFSET;

	public static Vector3 KEY_SCALE_OFFSET;

	public static Vector3 KEY_ROTATION_OFFSET;

	public static Vector3 COIN_POSITION_OFFSET;

	public static Vector3 COIN_SCALE_OFFSET;

	public static Vector3 COIN_ROTATION_OFFSET;

	public static Vector3 SCORE_BOOSTER_POSITION_OFFSET;

	public static Vector3 SCORE_BOOSTER_SCALE_OFFSET;

	public static Vector3 SCORE_BOOSTER_ROTATION_OFFSET;

	public static Vector3 HEADSTART_POSITION_OFFSET;

	public static Vector3 HEADSTART_SCALE_OFFSET;

	public static Vector3 HEADSTART_ROTATION_OFFSET;

	public static Vector3 SUPER_MYSTERY_BOX_POSITION_OFFSET;

	public static Vector3 SUPER_MYSTERY_BOX_SCALE_OFFSET;

	public static Vector3 SUPER_MYSTERY_BOX_ROTATION_OFFSET;

	public static Vector3 WEEKLY_TOKEN_MYSTERY_BOX_POSITION_OFFSET;

	public static Vector3 WEEKLY_TOKEN_MYSTERY_BOX_SCALE_OFFSET;

	public static Vector3 WEEKLY_TOKEN_MYSTERY_BOX_ROTATION_OFFSET;

	public static Vector3 UNKNOWN_REWARD_POSITION_OFFSET;

	public static Vector3 UNKNOWN_REWARD_SCALE_OFFSET;

	public static Vector3 UNKNOWN_REWARD_ROTATION_OFFSET;

	public static Vector3 CHRISTMAS2014_BOARD_POSITION;

	public static Vector3 CHRISTMAS2014_BOARD_SCALE;

	public static Vector3 CHRISTMAS2014_BOARD_ROTATION;

	public static Vector3 RIO_HUNT_BOARD_POSITION;

	public static Vector3 RIO_HUNT_BOARD_SCALE;

	public static Vector3 RIO_HUNT_BOARD_ROTATION;

	public static Vector3 CHERRY2017_BOARD_POSITION;

	public static Vector3 CHERRY2017_BOARD_ROTATION;

	public static Vector3 CHERRY2017_BOARD_SCALE;

	public static Vector3 NORTHPOLE2016_HUNT_BOARD_POSITION;

	public static Vector3 NORTHPOLE2016_HUNT_BOARD_SCALE;

	public static Vector3 NORTHPOLE2016_HUNT_BOARD_ROTATION;

	public static Vector3 CHICKY_HUNT_BOARD_POSITION;

	public static Vector3 CHICKY_HUNT_BOARD_SCALE;

	public static Vector3 CHICKY_HUNT_BOARD_ROTATION;

	public static Vector3 EAGLE_HUNT_BOARD_POSITION;

	public static Vector3 EAGLE_HUNT_BOARD_SCALE;

	public static Vector3 EAGLE_HUNT_BOARD_ROTATION;

	public static Vector3 PRESENT_POSITION;

	public static Vector3 PRESENT_SCALE;

	public static Vector3 PRESENT_ROTATION;

	private static Dictionary<WeeklyHuntData.WeeklyHuntPrize, TransformValues?> _cachedPositionData;

	public static Vector3 rewardRotationOffsetFrom;

	public static Vector3 rewardRotationOffsetTo;

	public static float rewardRotationDuration;

	public static TransformValues? GetPositioningDataForUnknownReward(bool hidePrize = false)
	{
		return null;
	}

	public static TransformValues? GetPrizePositioningData(WeeklyHuntData.PrizeData prize, bool hidePrize = false)
	{
		return null;
	}

	public static void PositionModel(TransformValues? positionData, Transform rewardTransform, UIWidget prizeGuideWidget = null, bool hidePrize = false)
	{
	}

	public static void FitAndApplyOffsets(Transform rewardTransform, Vector3 newPosition, TransformValues? offsetValues, UIWidget targetWidget = null, bool isPresent = false)
	{
	}
}
