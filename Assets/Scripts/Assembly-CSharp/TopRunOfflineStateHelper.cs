using JetBrains.Annotations;
using TopRun.UI;
using UI.Generic.Layout;
using UnityEngine;

public class TopRunOfflineStateHelper : MonoBehaviour
{
	public enum OfflineState
	{
		TryAgain = 0,
		Loading = 1
	}

	[SerializeField]
	private GameObject _tryAgainState;

	[SerializeField]
	private GameObject _loadingState;

	[SerializeField]
	private UILabel _tryAgainDescriptionLabel;

	[SerializeField]
	private UILabel _tryAgainButtonLabel;

	[SerializeField]
	private UILabel _loadingLabel;

	[SerializeField]
	private Layout _tryAgainLayout;

	[SerializeField]
	private Layout _loadingLayout;

	private TopRunOnlineScreen _topRunOnlineScreen;

	private GameOverTopRunContent _topRunOnlineGameOverScreen;

	public void SetState(OfflineState newState, TopRunOnlineScreen topRunScreen = null, GameOverTopRunContent topRunGOScreen = null)
	{
	}

	private void SetTryAgainState()
	{
	}

	private void SetLoadingState()
	{
	}

	[UsedImplicitly]
	private void OnClick()
	{
	}

	private void EnableLoadingOverlay()
	{
	}
}
