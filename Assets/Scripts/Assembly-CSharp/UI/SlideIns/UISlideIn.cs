using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideIn : MonoBehaviour
	{
		[SerializeField]
		private UIWidget _darkBackground;

		private Vector3 posOff;

		private Vector3 posOn;

		private bool _triggerSlideOut;

		private float _slideOutTimer;

		private bool _triggerReadyForNext;

		private float _readyForNextTimer;

		[CompilerGenerated]
		private Action m_onDidShowCallback;

		private event Action onDidShowCallback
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

		public virtual void SetupSlideIn(SlideIn slideIn)
		{
		}

		protected void Start()
		{
		}

		protected void SlideIn(Action onDidShowCallback = null)
		{
		}

		private IEnumerator InvokeDidShowCallback(float waitTime)
		{
			return null;
		}

		protected virtual void SlideOut()
		{
		}

		protected virtual void ReadyForNewMessage()
		{
		}

		private void Update()
		{
		}

		public IEnumerator PreloadSlideIn()
		{
			return null;
		}
	}
}
