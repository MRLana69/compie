using UnityEngine;

public class FriendGhostHelper : MonoBehaviour
{
	public enum AnimatingState
	{
		_notset = 0,
		OnScreen = 1,
		OffScreen = 2,
		AnimatingIn = 3,
		AnimatingOut = 4
	}

	public UISprite background;

	public UISprite frame;

	public UILabel points;

	public UILabel scoreType;

	public UITexture picture;

	public UISprite competitorIcon;

	private Transform _cachedTransform;

	private Vector3 _resetPosition;

	private Vector3 _activePosition;

	private Vector3 _moveOutPosition;

	private float _backgroundAlphaDefault;

	private float _frameAlphaDefault;

	private float _pointsAlphaDefault;

	private float _scoreTypeAlphaDefault;

	private float _pictureAlphaDefault;

	public int defaultBackgroundWidth;

	private bool inited;

	private bool _gameRunning;

	public bool noFriendsLeftToGhost;

	private FriendGhostHandler handler;

	private float _animationDuration;

	private float _currentAnimationDuration;

	public AnimatingState currentAnimationState;

	private void Update()
	{
	}

	private void Init()
	{
	}

	public void NewGame()
	{
	}

	public void AnimateIn()
	{
	}

	public void AnimateOut()
	{
	}

	public void NoFriendsLeft()
	{
	}

	public void GameOver()
	{
	}

	public void Reset()
	{
	}
}
