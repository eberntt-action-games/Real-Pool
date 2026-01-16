using UnityEngine;

namespace UnityEditor.Recorder
{
	public class RecorderVersion : ScriptableObject
	{
		public const string Version = "0.2";

		public static int BuildNumber = 32;

		public const string Stage = "(experimental)";

		public static string Tag
		{
			get
			{
				return string.Format("{0}.{1:0000}", "0.2", BuildNumber);
			}
		}
	}
}
