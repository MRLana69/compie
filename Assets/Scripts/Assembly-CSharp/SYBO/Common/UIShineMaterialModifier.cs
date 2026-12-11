using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	[ExecuteInEditMode]
	public class UIShineMaterialModifier : MonoBehaviour
	{
		public Material Material;

		public Image Image;

		[SerializeField]
		private float _progress;

		private float _prevProgress;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
