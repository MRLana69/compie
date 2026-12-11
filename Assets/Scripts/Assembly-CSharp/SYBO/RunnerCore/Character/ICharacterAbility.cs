using System;

namespace SYBO.RunnerCore.Character
{
	public interface ICharacterAbility
	{
		int UserCount { get; }

		string AbilityID { get; }

		event Action<int> UserCountChanged;

		void RegisterUser(object user);

		void UnregisterUser(object user);
	}
}
