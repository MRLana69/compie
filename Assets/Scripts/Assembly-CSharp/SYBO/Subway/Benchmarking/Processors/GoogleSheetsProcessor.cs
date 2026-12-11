using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Common.Benchmarking;
using UnityEngine;

namespace SYBO.Subway.Benchmarking.Processors
{
	public class GoogleSheetsProcessor : IBenchmarkProcessor
	{
		private class ParameterContainer
		{
			public string Key { get; private set; }

			public string Value { get; private set; }

			public ParameterContainer(string key, string value)
			{
			}
		}

		private class GoogleSheetsProcessorUpdater : MonoBehaviour
		{
		}

		public static Action OnUploadCompleted;

		private const string ValueParameterKey = "val";

		private const string SpreadsheetIdParameterKey = "ssid";

		private const string WorksheetNameParameterKey = "sheet";

		private const string TemplateParameterKey = "template";

		private const string ActionParameterKey = "action";

		private const string GroupByParameterKey = "groupby";

		private string _spreadsheetId;

		private string _googleScriptUrl;

		private const string UploadSuccessResponse = "Upload Successful";

		private const string ActionConnectTestParameter = "ConnectionTest";

		private const string ConnectionTestSuccessResponse = "Connection Established";

		private string _worksheetName;

		private string _template;

		private GoogleSheetsProcessorUpdater _processorUpdater;

		private bool _connectionSuccessful;

		public char SeparatorCharacter => '\0';

		public GoogleSheetsProcessor(string worksheetNamePostfix = "", string overrideSheetId = "1HIlWcwxXV0dVjsf0gLpgFE0B0bei1vdn2xJNTAIxFv4", string overrideScriptUrl = "https://script.google.com/macros/s/AKfycbzysbyZuNXvOTJh5llqjN4N2dP4PAXusuwfaHjvTD3ESkx5Sas/exec")
		{
		}

		public void Process(IBenchmark benchmark)
		{
		}

		private IEnumerator UploadReportToGoogleSheets(IBenchmark benchmark)
		{
			return null;
		}

		private List<string> Serialize(IBenchmarkMetric[] metrics)
		{
			return null;
		}

		private List<string> SerializeMetric(IBenchmarkMetric metric)
		{
			return null;
		}

		private IEnumerator TestGoogleConnection()
		{
			return null;
		}

		private string ConstructGetUriWithParameters(string url, List<ParameterContainer> parameters)
		{
			return null;
		}

		private WWWForm ConstructPostParametersForm(List<ParameterContainer> parameters)
		{
			return null;
		}
	}
}
