using UnityEngine;

namespace SYBO.Subway
{
	public class MenuModelOffsetSync : MonoBehaviour
	{
		[SerializeField]
		private bool _sync;

		private MenuModelTransformOffset _offsetObject;

		[SerializeField]
		[HideInInspector]
		private Object _containerObject;

		public void LinkToOffsetObject(MenuModelTransformOffset offsetObject, Object containerObject)
		{
		}

		private void Update()
		{
		}
	}
}
