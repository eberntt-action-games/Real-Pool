using System;
using UnityEngine.Timeline;

namespace UnityEngine.Recorder.Timeline
{
	[Serializable]
	[TrackClipType(typeof(RecorderClip))]
	[TrackMediaType(TimelineAsset.MediaType.Script)]
	[TrackColor(0f, 0.53f, 0.08f)]
	public class RecorderTrack : TrackAsset
	{
	}
}
