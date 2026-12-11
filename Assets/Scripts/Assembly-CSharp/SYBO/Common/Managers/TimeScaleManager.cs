using SYBO.Components.Utilities;
using SYBO.Subway.Inputs;

namespace SYBO.Common.Managers
{
	public class TimeScaleManager : SingletonMonoBehaviour<TimeScaleManager>
	{
		private const float TimeScaleDefault = 1f;

		private float _timeScaleInMenuDefault;

		private float _timeScaleInGameDefault;

		public float TimeScale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float TimeScaleInMenuDefault
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float TimeScaleInGameDefault
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		protected override void SubclassInitialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void InputManager_OnInputEvent(object sender, InputEventArgs inputEventArgs)
		{
		}
	}
}
