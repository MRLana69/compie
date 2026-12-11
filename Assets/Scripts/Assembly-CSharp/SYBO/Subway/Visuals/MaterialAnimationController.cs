using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class MaterialAnimationController : MonoBehaviour
	{
		[SerializeField]
		private Shader _targetShader;

		[SerializeField]
		private string _materialNameSubstring;

		[SerializeField]
		private bool _searchChildrenForRenderer;

		[SerializeField]
		private float _colorMultiplier;

		private List<Renderer> _targetRenderers;

		private List<Material> _targetMaterials;

		private bool _targetSet;

		private static MaterialPropertyBlock _propertyBlock;

		public float ColorMultiplier
		{
			set
			{
			}
		}

		private void Update()
		{
		}

		private bool SetTargetMaterials()
		{
			return false;
		}
	}
}
