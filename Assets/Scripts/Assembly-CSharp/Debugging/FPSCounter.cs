using UnityEngine;

namespace Debugging
{
	public class FPSCounter : MonoBehaviour
	{
		public UILabel OptionalMinFPSLabel;

		public float UpdateInterval;

		private UILabel _label;

		private float accum;

		private int frames;

		private float timeleft;

		private float maxFrame;

		private bool _visible;

		private static FPSCounter _instance;

		private GameObject _prefabInstanceRoot;

		public bool Visible => false;

		public static FPSCounter Instance => null;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public static FPSCounter Create(GameObject anchor)
		{
			return null;
		}

		public void ToggleVisible(bool visible)
		{
		}
	}
}
