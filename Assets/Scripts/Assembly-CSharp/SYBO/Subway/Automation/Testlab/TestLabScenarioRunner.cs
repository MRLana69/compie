using System.Collections.Generic;
using System.Threading;
using SYBO.Build.Testlab;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioRunner : MonoBehaviour
	{
		private CancellationTokenSource _source;

		private Log _log;

		private Dictionary<string, TestLabAbstractScenario> _scenariosMap;

		public void OnEnable()
		{
		}

		public void Start()
		{
		}

		public void Execute(ITestlabContext context, Log log, CancellationToken ct)
		{
		}

		private List<string> SplitData(string data, int maxCharacters)
		{
			return null;
		}
	}
}
