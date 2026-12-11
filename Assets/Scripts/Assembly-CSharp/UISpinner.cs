using UnityEngine;

public class UISpinner : MonoBehaviour
{
	[SerializeField]
	private UISprite _sprite;

	[SerializeField]
	private float _speed;

	[SerializeField]
	private bool _rotateClockWise;

	[SerializeField]
	private bool _startManually;

	[SerializeField]
	private bool _enableDisableSprite;

	[SerializeField]
	private bool _callStartSpinning;

	[SerializeField]
	private bool _callStopSpinning;

	private bool _shouldRotate;

	private float _deltaTime;

	public bool IsAnimating => false;

	private void OnEnable()
	{
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void StartSpinning()
	{
	}

	public void StopSpinning()
	{
	}

	public void ResetSpriteRotation()
	{
	}
}
