using UnityEngine;

namespace SYBO.Common.Components
{
	public class DeselectMeComponent : MonoBehaviour
	{
		[SerializeField]
		private Transform _redirectTarget;

		[SerializeField]
		private DeselectMeMode _deselectMeMode;

		public Transform RedirectTarget => null;

		public DeselectMeMode DeselectMeMode
		{
			get
			{
				return DeselectMeMode.Enabled;
			}
			set
			{
			}
		}
	}
}
