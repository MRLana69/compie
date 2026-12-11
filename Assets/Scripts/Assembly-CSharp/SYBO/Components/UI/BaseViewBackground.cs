using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class BaseViewBackground : MonoBehaviour
	{
		[SerializeField]
		private List<Camera> _cameras;

		[SerializeField]
		private GameObject _root;

		public virtual int CameraCount => 0;

		public virtual int Depth { get; set; }

		public virtual void ShowAtDepth(int depth)
		{
		}

		public virtual void Hide()
		{
		}
	}
}
