using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class CharacterCollisionTrigger : MonoBehaviour
	{
		[CompilerGenerated]
		private EventHandler m_OnCharacterEnter;

		public event EventHandler OnCharacterEnter
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnTriggerEnter(Collider other)
		{
		}
	}
}
