using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common
{
	public class ModelAttachPoints : MonoBehaviour
	{
		[SerializeField]
		private ModelAttachPoint[] _attachPoints;

		public Transform GetAttachPoint(ModelAttachPointType attachPointType)
		{
			return null;
		}

		public List<Transform> GetAttachPoints(ModelAttachPointType attachPointType)
		{
			return null;
		}
	}
}
