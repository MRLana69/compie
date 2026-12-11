using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

public class GameOverOfflineHelper : MonoBehaviour
{
	public GameObject FacebookLoginButton;

	public GameObject GameCenterLoginButton;

	public UISprite FacebookIcon;

	public UISprite GameCenterIcon;

	[UsedImplicitly]
	private void Start()
	{
	}

	public void EnableButtons()
	{
	}

	public void DisableButtons()
	{
	}

	private IEnumerator AnimateAlpha(UISprite sprite1, UISprite sprite2, float duration, float toAlpha)
	{
		return null;
	}

	private void HandleColliders(bool AddNow)
	{
	}
}
