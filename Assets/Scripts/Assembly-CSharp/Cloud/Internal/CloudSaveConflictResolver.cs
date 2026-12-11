using System;
using System.Collections.Generic;
using Kiloo.Common.Backend.Cloud;

namespace Cloud.Internal
{
	public class CloudSaveConflictResolver
	{
		public enum Recommendation
		{
			None = 0,
			Mine = 1,
			Theirs = 2
		}

		private ICloudConflict _conflict;

		private UserData _localData;

		private UserData _cloudData;

		public Recommendation recommendation => Recommendation.None;

		public float recommendationEvaluation { get; private set; }

		public CloudConflictResolution resolution => CloudConflictResolution.NotResolved;

		public DateTime lastModifiedMine => default;

		public DateTime lastModifiedTheirs => default;

		public string sourceMine => null;

		public string sourceTheirs => null;

		public CloudSaveConflictResolver(ICloudConflict conflict, bool shouldAttemptAutoResolution = true)
		{
		}

		public void RefreshLocalUserData()
		{
		}

		private void AttemptAutoResolution()
		{
		}

		public void ResolveToMine()
		{
		}

		public void ResolveToTheirs()
		{
		}

		public List<CloudSaveComparisonRow> GetComparisonRows()
		{
			return null;
		}

		private void DetermineRecommendation()
		{
		}

		private static float Evaluate(float localValue, float cloudValue, float factor)
		{
			return 0f;
		}

		private static void Log(string logMessage)
		{
		}
	}
}
