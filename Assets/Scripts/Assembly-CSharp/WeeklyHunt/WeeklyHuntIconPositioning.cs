using UnityEngine;

namespace WeeklyHunt
{
	public class WeeklyHuntIconPositioning : MonoBehaviour
	{
		public enum IconPlacement
		{
			NotSet = 0,
			FrontUIButton = 1,
			CelebrationPopup = 2,
			WeeklyHuntPopupActive = 3,
			WeeklyHuntPopupInactive = 4,
			SlideIn = 5,
			IngameCounter = 6,
			IngameCounterBackground = 7,
			WeeklyHuntPageProgress = 8
		}

		[SerializeField]
		private IconPlacement _placement;

		private bool RUN_ONCE;

		private int HEIGHT_PAGE_PROGRESS;

		private Vector2 PAGE_ICON_POSITION;

		public static Vector3 MODEL_ICON_POSITION_OFFSET;

		public static Vector3 MODEL_ICON_ROTATION;

		public static Vector3 MODEL_ICON_SCALE_OFFSET;

		public static Vector3 INGAME_COUNTER_GAMEOBJECT_POSITION;

		private int HEIGHT_INGAME;

		private Vector2 INGAME_COUNTER_ICON_POSITION;

		private Vector2 INGAME_COUNTER_BACKGROUND_POSITION;

		public static float HUNT_BG_SCALE_OFFSET;

		private int HEIGHT_SLIDE_IN;

		private Vector2 SLIDEIN_ICON_POSITION;

		private int HEIGHT_CELEBRATION_POPUP;

		private int CELEBRATION_POPUP_ICON_PADDING;

		private float CELEBRATION_POPUP_ICON_Y_OFFSET;

		public void ForceUpdate()
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void SetSize()
		{
		}

		private void SetPosition()
		{
		}
	}
}
