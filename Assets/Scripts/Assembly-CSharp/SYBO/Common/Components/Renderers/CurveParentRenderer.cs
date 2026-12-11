using UnityEngine;

namespace SYBO.Common.Components.Renderers
{
	public class CurveParentRenderer : MonoBehaviour
	{
		[SerializeField]
		private CurveParent _curveParent;

		[SerializeField]
		private GameObject _curveNode;

		protected void Start()
		{
		}
	}
}
