using System.Runtime.CompilerServices;
using UnityEngine;

public class AndroidIncomingCallBridge : MonoBehaviour
{
	public delegate void IncomingCallEvent(string state);

	private const string CALLBACK_RECEIVER_NAME = "IncomingCallReceiverBridge";

	[CompilerGenerated]
	private IncomingCallEvent m_onPhoneStateChanged;

	public event IncomingCallEvent onPhoneStateChanged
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

	public static AndroidIncomingCallBridge CreatePlugin()
	{
		return null;
	}

	public void Init()
	{
	}

	private void _callback_onAudioStateChanged(string isModeNormal)
	{
	}

	private static void LogError(string msg, Object context = null)
	{
	}

	private static void LogWarning(string msg, Object context = null)
	{
	}

	private static void Log(string msg, Object context = null)
	{
	}
}
