using UnityEngine;

namespace SYBO.Subway
{
	public class SpeedStripesEffectController : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		private static readonly int ParamBool_Active;

		private Renderer[] _renderers;

		private void Awake()
		{
		}

		public void Activate(bool active)
		{
		}
	}
}
