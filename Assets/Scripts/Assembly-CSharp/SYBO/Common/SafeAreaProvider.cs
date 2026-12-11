using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SYBO.Common
{
	public class SafeAreaProvider : UIBehaviour
	{
		public static Vector2 CurrentScreen;

		public static Rect CurrentSafeArea;

		public static Rect UnitySafeArea;

		public static ScreenOrientation CurrentOrientation;

		public static Action OnSafeAreaChanged;

		private bool _initialized;

		private float _orientationCheckDelay;

		[SerializeField]
		private SafeAreaProfiles _profiles;

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		private void Initialize()
		{
		}

		public Rect GetCurrentArea()
		{
			return default;
		}

		protected override void OnRectTransformDimensionsChange()
		{
		}

		private void Update()
		{
		}

		private void RefreshArea()
		{
		}

		private bool RefreshOrientation()
		{
			return false;
		}
	}
}
