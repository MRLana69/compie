using System.Collections;
using System.Collections.Generic;
using SYBO.Components.Utilities;

namespace SYBO.Common
{
	public class WorkLoadQueue : SingletonMonoBehaviour<WorkLoadQueue>
	{
		private List<IEnumerator> _workQueue;

		private Stack<IEnumerator> _jobStack;

		private bool _relaxOneFrame;

		public bool IsIdle => false;

		protected override void SubclassInitialize()
		{
		}

		public void EnqueueWork(IEnumerator workItem)
		{
		}

		public void CancelWork(IEnumerator workItem)
		{
		}

		private void Update()
		{
		}

		public void WorkUntilDone()
		{
		}

		private void Work()
		{
		}
	}
}
