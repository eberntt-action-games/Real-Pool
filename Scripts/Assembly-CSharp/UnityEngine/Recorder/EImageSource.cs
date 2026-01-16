using System;

namespace UnityEngine.Recorder
{
	[Flags]
	public enum EImageSource
	{
		ActiveCameras = 1,
		SceneView = 2,
		MainCamera = 4,
		TaggedCamera = 8,
		RenderTexture = 0x10
	}
}
