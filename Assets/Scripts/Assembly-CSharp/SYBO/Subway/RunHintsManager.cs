using System.Collections.Generic;

namespace SYBO.Subway
{
	public class RunHintsManager
	{
		public List<RunHintListener> HintListeners;

		public void Initialize(List<RunHint> hints)
		{
		}

		private void CleanupHints()
		{
		}

		private RunHintListener GetListener(RunHint hint)
		{
			return null;
		}
	}
}
