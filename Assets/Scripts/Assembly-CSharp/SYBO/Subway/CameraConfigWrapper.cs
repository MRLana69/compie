using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class CameraConfigWrapper
	{
		[CompilerGenerated]
		private Action<CameraConfig> m_StateChanged;

		[SerializeField]
		private CameraConfig _config;

		private bool _isActive;

		public CameraConfig Config => null;

		public bool IsActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public event Action<CameraConfig> StateChanged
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

		public virtual void Initialize()
		{
		}

		public virtual void Uninitialize()
		{
		}
	}
}
