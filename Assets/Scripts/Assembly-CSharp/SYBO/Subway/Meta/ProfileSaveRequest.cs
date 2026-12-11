using System.Threading;

namespace SYBO.Subway.Meta
{
	internal class ProfileSaveRequest
	{
		public ProfileModel Model;

		public SaveStatus Status;

		public SaveStatus PrevStatus;

		public bool HasRetried;

		public CancellationToken CancellationToken;

		public void ChangeStatus(SaveStatus status)
		{
		}
	}
}
