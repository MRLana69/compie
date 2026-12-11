using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class JetpackEffectsController : MonoBehaviour
	{
		[SerializeField]
		private JetpackCloudController _leftCloud;

		[SerializeField]
		private ModelAttachPointType _leftCloudAttachPoint;

		[SerializeField]
		private JetpackCloudController _rightCloud;

		[SerializeField]
		private ModelAttachPointType _rightCloudAttachPoint;

		[SerializeField]
		private AnimationCurve _heightAdjustmentCurve;

		[SerializeField]
		private float _heightAdjustmentTime;

		[SerializeField]
		private Vector3 _heightAdjustmentRotationVector;

		[SerializeField]
		private Vector3 _heightAdjustmentScaleVector;

		private Vector3 _baseRotation;

		private Vector3 _baseScale;

		private float _boostTimer;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void AttachToJetpack(ModelAttachPoints modelAttachPoints)
		{
		}

		public void StartBoost()
		{
		}

		public void StartBoost(float time)
		{
		}

		public void Detach()
		{
		}
	}
}
