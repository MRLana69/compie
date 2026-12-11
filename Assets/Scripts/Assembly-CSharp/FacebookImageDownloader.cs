using System;
using System.Collections;
using UnityEngine;

public static class FacebookImageDownloader
{
	public static void DownloadImages(string iconImageUrl, string coverImageUrl, Action<Texture2D, Texture2D> onFinishedDownloading)
	{
	}

	private static IEnumerator StartImageDownload(string iconImageUrl, string coverImageUrl, Action<Texture2D, Texture2D> onFinishedDownloading)
	{
		return null;
	}

	private static IEnumerator LoadImage(string url, Action<Texture2D> result)
	{
		return null;
	}
}
