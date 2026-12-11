using System;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Routes.Builders;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	public abstract class Route : MonoBehaviour
	{
		public class CharacterEntryStartedEventArgs : EventArgs
		{
			public readonly Route FromRoute;

			public readonly Route ToRoute;

			public CharacterEntryStartedEventArgs(Route fromRoute, Route toRoute)
			{
			}
		}

		public class CharacterEntrySkippedEventArgs : EventArgs
		{
			public readonly bool HasCharacterStartedEntryTransition;

			public CharacterEntrySkippedEventArgs(bool hasCharacterStartedEntryTransition)
			{
			}
		}

		public class CharacterEnteredEventArgs : EventArgs
		{
			public readonly Route FromRoute;

			public CharacterEnteredEventArgs(Route fromRoute)
			{
			}
		}

		public class CharacterExitedEventArgs : EventArgs
		{
			public readonly Route ToRoute;

			public CharacterExitedEventArgs(Route toRoute)
			{
			}
		}

		protected RouteManager _routeManager;

		protected Transform _transform;

		private Character _character;

		private bool _characterEnteredAndLanded;

		private float _characterEnterTimeStamp;

		private float _characterExitedTimeStamp;

		[CompilerGenerated]
		private EventHandler<CharacterEntryStartedEventArgs> m_OnCharacterEntryStarted;

		[CompilerGenerated]
		private EventHandler<CharacterEntrySkippedEventArgs> m_OnCharacterEntrySkipped;

		[CompilerGenerated]
		private EventHandler<CharacterEnteredEventArgs> m_OnCharacterEntered;

		[CompilerGenerated]
		private EventHandler m_OnCharacterEnteredLanded;

		[CompilerGenerated]
		private EventHandler<CharacterExitedEventArgs> m_OnCharacterExited;

		[CompilerGenerated]
		private EventHandler m_OnDestructing;

		public abstract RouteBuilder Builder { get; }

		public abstract RouteType Type { get; }

		public Vector3 OriginGamePosition { get; private set; }

		public bool CharacterSkippedEntry { get; private set; }

		public bool CharacterEntered { get; private set; }

		public bool HasCharacterStartedEntryTransition { get; private set; }

		public bool IsCharacterInThisRoute => false;

		public float TimeCharacterInRoute => 0f;

		public float TimeCharacterEnterTimeStamp => 0f;

		public event EventHandler<CharacterEntryStartedEventArgs> OnCharacterEntryStarted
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

		public event EventHandler<CharacterEntrySkippedEventArgs> OnCharacterEntrySkipped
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

		public event EventHandler<CharacterEnteredEventArgs> OnCharacterEntered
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

		public event EventHandler OnCharacterEnteredLanded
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

		public event EventHandler<CharacterExitedEventArgs> OnCharacterExited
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

		public event EventHandler OnDestructing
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

		public virtual void Initialize(RouteManager routeManager, Vector3 originGamePosition, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, RouteType previousRouteType, SyboRandom randomGenerator)
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected void OnEnable()
		{
		}

		protected void OnValidate()
		{
		}

		public static Vector3 GetPosition(float x, float z)
		{
			return default;
		}

		public static int GetTrackX(int trackIndex)
		{
			return 0;
		}

		public void UpdateRoute(float characterGamePositionZ, SyboRandom random)
		{
		}

		public virtual void CharacterStartEntryTransition(Route fromRoute, Route toRoute)
		{
		}

		public virtual void NotifyCharacterEntrySkipped()
		{
		}

		public void NotifyCharacterEntered(Character character, Route previousRoute)
		{
		}

		public virtual void CharacterEnteredLanded()
		{
		}

		public virtual void NotifyCharacterExited(Route nextRoute)
		{
		}

		public virtual void CharacterStartExitTransition(Route nextRoute)
		{
		}

		public Vector3 GetRelativePosition(Vector3 gamePosition)
		{
			return default;
		}

		public override string ToString()
		{
			return null;
		}

		protected virtual void RaiseOnCharacterEntered(CharacterEnteredEventArgs args)
		{
		}

		protected virtual void RaiseOnCharacterExited(CharacterExitedEventArgs args)
		{
		}

		private void Character_OnLanding(Character character)
		{
		}
	}
}
