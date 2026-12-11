using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class LetterSpawner : SingleSpawner
	{
		private const string MenuName = "LetterSpawner";

		[SerializeField]
		private LetterPickup.LetterType _letterType;

		public override void Spawn(Vector3 positon, Transform parent, MonoBehaviour coroutineRunner = null)
		{
		}
	}
}
