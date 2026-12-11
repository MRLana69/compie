using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class DoubleCoinsButton : MonoBehaviour
{
	private bool _owned;

	[SerializeField]
	private UILabel _doubleCoinsLabel;

	[SerializeField]
	private Color _notOwnedLabelColor;

	[SerializeField]
	private bool _switch;

	[SerializeField]
	private UISprite _overlaySprite;

	[SerializeField]
	private bool _notOwnedOverlayActive;

	[SerializeField]
	private bool _ownedOverlayActive;

	[SerializeField]
	private Color _notOwnedOverlayColor;

	[SerializeField]
	private Color _ownedOverlayColor;

	[SerializeField]
	private UISprite _backgroundSprite;

	[SerializeField]
	private Color _notOwnedBackgroundColor;

	[SerializeField]
	private Color _ownedBackgroundColor;

	[SerializeField]
	private Animation _animation;

	[SerializeField]
	private GameObject _animationSprite;

	[SerializeField]
	private bool _notOwnedAnimationActive;

	[SerializeField]
	private bool _ownedAnimationActive;

	[SerializeField]
	private GameObject _ownedCheck;

	[SerializeField]
	private Collider _collider;

	[CompilerGenerated]
	private Action m_onClicked;

	public event Action onClicked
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

	private void Awake()
	{
	}

	public void ChangeState(bool owned)
	{
	}

	public void OnClick()
	{
	}

	private void Update()
	{
	}
}
