using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Plugins.Facebook
{
	public class FacebookSession : MonoBehaviour
	{
		public enum State
		{
			CREATED = 0,
			CREATED_TOKEN_LOADED = 1,
			OPENING = 2,
			OPENED = 3,
			OPENED_TOKEN_UPDATED = 4,
			CLOSED_LOGIN_FAILED = 5,
			CLOSED = 6
		}

		public delegate void StatusChangedHandler(State status, FacebookError error);

		public delegate void DialogCompleteHandler(IDictionary<string, object> result, FacebookError error);

		public delegate void RequestCompleteHandler(IDictionary<string, object> result, FacebookError error, bool isFromCache);

		private static readonly IJsonSerializer _jsonConverter;

		private static FacebookSession _instance;

		private int _id;

		private AndroidJavaObject _facebookSessionJavaObject;

		private static FacebookLogLevel _loggingLevel;

		[CompilerGenerated]
		private static StatusChangedHandler m_statusChangedEvent;

		public static string appId { get; set; }

		public static bool isSupported => false;

		public static bool dialogsSupported => false;

		public static FacebookSession instance => null;

		public static event StatusChangedHandler statusChangedEvent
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

		public static FacebookSession Create(string permissions, FacebookDefaultAudience defaultAudience)
		{
			return null;
		}

		public static void SetLoggingLevel(FacebookLogLevel level)
		{
		}

		public void OpenForRead()
		{
		}

		public void Cancel()
		{
		}

		public void Close(bool clearToken)
		{
		}

		public State GetState()
		{
			return State.CREATED;
		}

		public static bool IsOpened(State state)
		{
			return false;
		}

		public static bool IsClosed(State state)
		{
			return false;
		}

		public static bool HasOpenInstance()
		{
			return false;
		}

		public string GetAccessToken()
		{
			return null;
		}

		public DateTime? GetExpirationDateUTC()
		{
			return null;
		}

		public string GetPermissions()
		{
			return null;
		}

		public FacebookLoginType GetLoginType()
		{
			return FacebookLoginType.NONE;
		}

		public void RequestNewReadPermissions(string permissions)
		{
		}

		public void RequestNewPublishPermissions(string permissions, FacebookDefaultAudience defaultAudience)
		{
		}

		public bool CanShowNativeShareDialog()
		{
			return false;
		}

		public void ShowNativeShareDialog(IDictionary<string, object> parameters, DialogCompleteHandler dialogCompleteHandler)
		{
		}

		public void ShowDialog(string action, IDictionary<string, object> parameters, DialogCompleteHandler dialogCompleteHandler)
		{
		}

		public void GraphRequest(string graphPath, IDictionary<string, object> parameters, HttpMethod httpMethod, RequestCompleteHandler requestCompleteHandler)
		{
		}

		public void UploadPhotoRequest(Texture2D image, string graphPath, string caption, RequestCompleteHandler requestCompleteHandler)
		{
		}

		public void UploadPhotoRequest(string file, string graphPath, string caption, RequestCompleteHandler requestCompleteHandler)
		{
		}

		public string GetAndroidKeyHash()
		{
			return null;
		}

		public void Test()
		{
		}

		[UsedImplicitly]
		private void OnFacebookSessionStateChangedWithObject(string state, IDictionary<string, object> error)
		{
		}

		[UsedImplicitly]
		private void OnFacebookSessionStateChanged(string json)
		{
		}

		[UsedImplicitly]
		private void OnFacebookSessionDialogComplete(string json)
		{
		}

		private void OnFacebookSessionRequestCompleteWithObject(IDictionary<string, object> result, IDictionary<string, object> error, int cookie)
		{
		}

		[UsedImplicitly]
		private void OnFacebookSessionRequestComplete(string json)
		{
		}

		[UsedImplicitly]
		private void Start()
		{
		}

		private static bool _IsSupported()
		{
			return false;
		}

		private bool _Init(string permissions, string defaultAudience)
		{
			return false;
		}

		private static void _SetLoggingLevel(FacebookLogLevel level)
		{
		}

		private bool _OpenForRead()
		{
			return false;
		}

		private void _Cancel()
		{
		}

		private void _Close(bool clearToken)
		{
		}

		private string _GetState()
		{
			return null;
		}

		private string _GetAccessToken()
		{
			return null;
		}

		private long _GetExpirationDate()
		{
			return 0L;
		}

		private string _GetLoginType()
		{
			return null;
		}

		private string _GetPermissions()
		{
			return null;
		}

		public bool _RequestNewReadPermissions(string permissions)
		{
			return false;
		}

		private bool _RequestNewPublishPermissions(string permissions, string defaultAudience)
		{
			return false;
		}

		private bool _CanShowNativeShareDialog()
		{
			return false;
		}

		private bool _ShowNativeShareDialog(string paramsJSON, int cookie)
		{
			return false;
		}

		private bool _ShowNativeShareDialogWithOpenGraphAction(string paramsJSON, int cookie)
		{
			return false;
		}

		private bool _ShowDialog(string action, string paramsJSON, int cookie)
		{
			return false;
		}

		private bool _GraphRequest(string graphPath, IDictionary<string, object> parameters, string httpMethod, int cookie)
		{
			return false;
		}

		private bool _UploadPhotoRequest(Texture2D image, string graphPath, string caption, int cookie)
		{
			return false;
		}

		private bool _UploadPhotoRequest(string file, string graphPath, string caption, int cookie)
		{
			return false;
		}

		private string _GetAndroidKeyHash()
		{
			return null;
		}

		private void _Test()
		{
		}

		private void EnableInput(bool enable)
		{
		}

		private static void LogError(string msg)
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
