using UnityEngine;

namespace SYBO.Subway
{
	public class ModularRewardContainer3D : ModularRewardContainer
	{
		[SerializeField]
		protected bool _show3DModel;

		[SerializeField]
		private Transform _3DModelRoot;

		private GameObject _rewardInstance;

		protected void Show3DModel(GameObject prefab)
		{
		}

		public override void Cleanup()
		{
		}
	}
}
