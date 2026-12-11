using UnityEngine;

namespace UI.Generic
{
	public class FitSpriteToWidget : MonoBehaviour
	{
		public enum FittingMode
		{
			Constrain = 0,
			Fill = 1,
			FitWidth = 2,
			FitHeight = 3,
			Stretch = 4,
			PixelPerfect = 5,
			MaxSize = 6
		}

		private enum Execute
		{
			Off = 0,
			OnEnable = 1,
			OnStart = 2,
			OnUpdate = 3,
			OnFixedUpdate = 4,
			OnLateUpdate = 5
		}

		[SerializeField]
		private UISprite _spriteToFit;

		[SerializeField]
		private UIWidget _widgetContainer;

		[SerializeField]
		public FittingMode fittingMode;

		[SerializeField]
		private Execute _execute;

		public UIWidget widgetContainer
		{
			set
			{
			}
		}

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		private void LateUpdate()
		{
		}

		public void FitNow()
		{
		}

		private void FitMaxSize(int spriteWidth, int spriteHeight)
		{
		}

		private void FitPixelPerfect(int spriteWidth, int spriteHeight)
		{
		}

		private void FitStretch()
		{
		}

		private void FitHeight()
		{
		}

		private void FitWidth()
		{
		}

		private void FitFill()
		{
		}

		private void FitConstrain()
		{
		}
	}
}
