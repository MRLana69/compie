using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace SYBO.CrossPromo.Loaders;

public class ImageLoader : MonoBehaviour
{
	public enum ImageSource
	{
		Texture = 0,
		Url = 1
	}

	[CompilerGenerated]
	private Action<ImageLoader> m_PrepareCompleted;

	[CompilerGenerated]
	private Action<string> m_ErrorReceived;

	private CancellationTokenSource _source;

	private Texture _texture;

	private string _url;

	public Texture Texture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Url
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event Action<ImageLoader> PrepareCompleted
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

	public event Action<string> ErrorReceived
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

	private void OnDestroy()
	{
	}

	public void Prepare()
	{
	}

	private void DownloadTextureFromUrl(CancellationTokenSource source)
	{
	}
}
