using System;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace UnityEngine;

[Obsolete]
public class WWW : CustomYieldInstruction, IDisposable
{
	private UnityWebRequest _uwr;

	public string error => null;

	public string text => null;

	public Texture2D texture => null;

	public string url => null;

	public override bool keepWaiting => false;

	public WWW(string url, WWWForm form)
	{
	}

	public WWW(string url, byte[] postData, Dictionary<string, string> headers)
	{
	}

	private Texture2D CreateTextureFromDownloadedData(bool markNonReadable)
	{
		return null;
	}

	public void Dispose()
	{
	}

	private bool WaitUntilDoneIfPossible()
	{
		return false;
	}
}
