using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class EffectFollowPlayerAxis : MonoBehaviour
	{
		[SerializeField]
		private Transform[] _effectRoots;

		private Quaternion[] _effectRotation;

		private CharacterMotor _motor;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
