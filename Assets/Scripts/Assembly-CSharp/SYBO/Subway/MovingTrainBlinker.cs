using DG.Tweening;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class MovingTrainBlinker : MonoBehaviour
	{
		[SerializeField]
		private MovingTrainBlinkerConfig _config;

		private Material _cachedMaterial;

		private Tweener _tweener;

		private Color _color;

		private Material CachedMaterial => null;

		public void OnCharacterEnter(CharacterMotor motor)
		{
		}

		private void UpdateMaterial(float value)
		{
		}
	}
}
