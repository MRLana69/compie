using System;
using UnityEngine;

namespace UI.RenderTexture
{
	[Serializable]
	public class RenderTextureObject
	{
		public string name;

		public GameObject prefab;

		public Vector3 position;

		public Vector3 rotation;

		public Vector3 scale;

		public AnimationClip animationClip;

		[HideInInspector]
		public float animationDelay;
	}
}
