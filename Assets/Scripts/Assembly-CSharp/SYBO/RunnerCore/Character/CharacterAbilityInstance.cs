using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SYBO.RunnerCore.Character
{
	public abstract class CharacterAbilityInstance : ICharacterAbility
	{
		private readonly List<object> _users;

		[CompilerGenerated]
		private Action<int> m_UserCountChanged;

		public string AbilityID { get; private set; }

		public int UserCount => 0;

		public event Action<int> UserCountChanged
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

		public CharacterAbilityInstance(string id)
		{
		}

		public void RegisterUser(object user)
		{
		}

		public void UnregisterUser(object user)
		{
		}

		protected void OnUserCountChanged()
		{
		}
	}
}
