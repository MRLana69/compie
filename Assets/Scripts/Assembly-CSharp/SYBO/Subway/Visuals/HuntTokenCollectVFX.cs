using System.Collections;
using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public abstract class HuntTokenCollectVFX : MonoBehaviour
	{
		protected ParticleSystem _particleSystem;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public virtual void Setup()
		{
		}

		public abstract IEnumerator PlayEffect();
	}
}
