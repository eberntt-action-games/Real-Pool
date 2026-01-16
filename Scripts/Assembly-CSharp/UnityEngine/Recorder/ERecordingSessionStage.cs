namespace UnityEngine.Recorder
{
	public enum ERecordingSessionStage
	{
		BeginRecording = 0,
		NewFrameStarting = 1,
		NewFrameReady = 2,
		FrameDone = 3,
		EndRecording = 4,
		SessionCreated = 5
	}
}
