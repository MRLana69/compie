using UnityEngine;

namespace SYBO.Subway.StateSystem.States.Settings
{
	public class JetpackStateSettings : ScriptableSingleton<JetpackStateSettings>
	{
		[SerializeField]
		private float _speedup;

		[SerializeField]
		private float _coinOffset;

		public float Speedup => 0f;

		public float CoinOffset => 0f;
	}
}
