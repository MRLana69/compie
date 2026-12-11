using UnityEngine;

namespace SYBO.Subway
{
	public class MeshFlickering : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer _Mesh;

		[SerializeField]
		private float _FlickerSpeed;

		[SerializeField]
		private string _FlickerPattern;

		[SerializeField]
		private bool _UpdatePattern;

		private bool[] _pattern;

		private void Awake()
		{
		}

		private void UpdatePattern()
		{
		}

		private void Update()
		{
		}
	}
}
