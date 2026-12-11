using System;
using System.Collections.Generic;
using Facebook.Unity.Mobile;
using UnityEngine;

namespace Facebook.Unity;

public sealed class FB : ScriptableObject
{
	private delegate void OnDLLLoaded();

	public sealed class Mobile
	{
		private static IMobileFacebook MobileFacebookImpl => null;

		public static void SetDataProcessingOptions(IEnumerable<string> options)
		{
		}

		public static void SetDataProcessingOptions(IEnumerable<string> options, int country, int state)
		{
		}

		public static bool IsImplicitPurchaseLoggingEnabled()
		{
			return false;
		}
	}

	internal abstract class CompiledFacebookLoader : MonoBehaviour
	{
		protected abstract FacebookGameObject FBGameObject { get; }

		public void Start()
		{
		}
	}

	private const string DefaultJSSDKLocale = "en_US";

	private static IFacebook facebook;

	private static bool isInitCalled;

	private static string facebookDomain;

	private static string gamingDomain;

	private static string graphApiVersion;

	public static string AppId { get; private set; }

	public static string ClientToken { get; private set; }

	public static string GraphApiVersion
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static bool IsLoggedIn => false;

	public static bool IsInitialized => false;

	public static bool LimitAppEventUsage
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal static IFacebook FacebookImpl
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal static string FacebookDomain
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private static OnDLLLoaded OnDLLLoadedDelegate { get; set; }

	public static void Init(InitDelegate onInitComplete = null, HideUnityDelegate onHideUnity = null, string authResponse = null)
	{
	}

	public static void Init(string appId, string clientToken = null, bool cookie = true, bool logging = true, bool status = true, bool xfbml = false, bool frictionlessRequests = true, string authResponse = null, string javascriptSDKLocale = "en_US", HideUnityDelegate onHideUnity = null, InitDelegate onInitComplete = null)
	{
	}

	public static void LogInWithPublishPermissions(IEnumerable<string> permissions = null, FacebookDelegate<ILoginResult> callback = null)
	{
	}

	public static void LogInWithReadPermissions(IEnumerable<string> permissions = null, FacebookDelegate<ILoginResult> callback = null)
	{
	}

	public static void LogOut()
	{
	}

	public static void AppRequest(string message, OGActionType actionType, string objectId, IEnumerable<string> to, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
	{
	}

	public static void AppRequest(string message, OGActionType actionType, string objectId, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
	{
	}

	public static void AppRequest(string message, IEnumerable<string> to = null, IEnumerable<object> filters = null, IEnumerable<string> excludeIds = null, int? maxRecipients = null, string data = "", string title = "", FacebookDelegate<IAppRequestResult> callback = null)
	{
	}

	public static void ShareLink(Uri contentURL = null, string contentTitle = "", string contentDescription = "", Uri photoURL = null, FacebookDelegate<IShareResult> callback = null)
	{
	}

	public static void FeedShare(string toId = "", Uri link = null, string linkName = "", string linkCaption = "", string linkDescription = "", Uri picture = null, string mediaSource = "", FacebookDelegate<IShareResult> callback = null)
	{
	}

	public static void API(string query, HttpMethod method, FacebookDelegate<IGraphResult> callback = null, IDictionary<string, string> formData = null)
	{
	}

	public static void API(string query, HttpMethod method, FacebookDelegate<IGraphResult> callback, WWWForm formData)
	{
	}

	public static void ActivateApp()
	{
	}

	public static void GetAppLink(FacebookDelegate<IAppLinkResult> callback)
	{
	}

	public static void ClearAppLink()
	{
	}

	public static void LogAppEvent(string logEvent, float? valueToSum = null, Dictionary<string, object> parameters = null)
	{
	}

	public static void LogPurchase(decimal logPurchase, string currency = null, Dictionary<string, object> parameters = null)
	{
	}

	public static void LogPurchase(float logPurchase, string currency = null, Dictionary<string, object> parameters = null)
	{
	}

	private static void LogVersion()
	{
	}
}
