using System;
using System.IO;
using UnityEngine;
using UnityEngine.Recorder;

namespace UTJ.FrameCapturer.Recorders
{
	[Recorder(typeof(MP4RecorderSettings), "Video", "UTJ/MP4")]
	public class MP4Recorder : GenericRecorder<MP4RecorderSettings>
	{
		private fcAPI.fcMP4Context m_ctx;

		public override bool BeginRecording(RecordingSession session)
		{
			if (!base.BeginRecording(session))
			{
				return false;
			}
			m_Settings.m_DestinationPath.CreateDirectory();
			BaseRenderTextureInput baseRenderTextureInput = (BaseRenderTextureInput)m_Inputs[0];
			if (baseRenderTextureInput.outputWidth > 4096 || baseRenderTextureInput.outputHeight > 2160)
			{
				Debug.LogError("Mp4 format does not support requested resolution.");
			}
			return true;
		}

		public override void EndRecording(RecordingSession session)
		{
			m_ctx.Release();
			base.EndRecording(session);
		}

		public override void RecordFrame(RecordingSession session)
		{
			if (m_Inputs.Count != 1)
			{
				throw new Exception("Unsupported number of sources");
			}
			BaseRenderTextureInput baseRenderTextureInput = (BaseRenderTextureInput)m_Inputs[0];
			RenderTexture outputRT = baseRenderTextureInput.outputRT;
			if (!m_ctx)
			{
				fcAPI.fcMP4Config conf = m_Settings.m_MP4EncoderSettings;
				conf.video = true;
				conf.audio = false;
				conf.videoWidth = outputRT.width;
				conf.videoHeight = outputRT.height;
				conf.videoTargetFramerate = (int)Math.Ceiling(m_Settings.m_FrameRate);
				if (m_Settings.m_AutoSelectBR)
				{
					conf.videoTargetBitrate = (int)(((double)(outputRT.width * outputRT.height) / 1000.0 / 245.0 + 1.16) * ((double)conf.videoTargetFramerate / 48.0 + 0.5) * 1000000.0);
				}
				string path = m_Settings.m_BaseFileName.BuildFileName(session, base.recordedFramesCount, outputRT.width, outputRT.height, "mp4");
				string path2 = Path.Combine(m_Settings.m_DestinationPath.GetFullPath(), path);
				m_ctx = fcAPI.fcMP4OSCreateContext(ref conf, path2);
			}
			fcAPI.fcLock(outputRT, TextureFormat.RGB24, delegate(byte[] data, fcAPI.fcPixelFormat fmt)
			{
				fcAPI.fcMP4AddVideoFramePixels(m_ctx, data, fmt, session.recorderTime);
			});
		}
	}
}
