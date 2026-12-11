using System;
using UnityEngine.Networking;

namespace UnityEngine.ResourceManagement;

internal class WebRequestQueueOperation
{
	private bool m_Completed;

	public UnityWebRequestAsyncOperation Result;

	public Action<UnityWebRequestAsyncOperation> OnComplete;

	internal UnityWebRequest m_WebRequest;

	public bool IsDone => false;

	public WebRequestQueueOperation(UnityWebRequest request)
	{
	}

	internal void Complete(UnityWebRequestAsyncOperation asyncOp)
	{
	}
}
