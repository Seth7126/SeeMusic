using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine
{
	// Token: 0x02000B92 RID: 2962
	public static class FrameTimingManager
	{
		// Token: 0x06003989 RID: 14729 RVA: 0x000B2049 File Offset: 0x000B0249
		public static void CaptureFrameTimings()
		{
			FrameTimingManager.CaptureFrameTimingsDelegateField();
		}

		// Token: 0x0600398B RID: 14731 RVA: 0x000B20B0 File Offset: 0x000B02B0
		public static uint GetLatestTimings(uint numFrames, Il2CppStructArray<FrameTiming> timings)
		{
			return FrameTimingManager.GetLatestTimingsDelegateField(numFrames, IL2CPP.Il2CppObjectBaseToPtr(timings));
		}

		// Token: 0x0600398C RID: 14732 RVA: 0x000B20C9 File Offset: 0x000B02C9
		public static float GetVSyncsPerSecond()
		{
			return FrameTimingManager.GetVSyncsPerSecondDelegateField();
		}

		// Token: 0x0600398D RID: 14733 RVA: 0x000B20D5 File Offset: 0x000B02D5
		public static ulong GetGpuTimerFrequency()
		{
			return FrameTimingManager.GetGpuTimerFrequencyDelegateField();
		}

		// Token: 0x0600398E RID: 14734 RVA: 0x000B20E1 File Offset: 0x000B02E1
		public static ulong GetCpuTimerFrequency()
		{
			return FrameTimingManager.GetCpuTimerFrequencyDelegateField();
		}

		// Token: 0x040025AC RID: 9644
		private static readonly FrameTimingManager.CaptureFrameTimingsDelegate CaptureFrameTimingsDelegateField = IL2CPP.ResolveICall<FrameTimingManager.CaptureFrameTimingsDelegate>("UnityEngine.FrameTimingManager::CaptureFrameTimings");

		// Token: 0x040025AD RID: 9645
		private static readonly FrameTimingManager.GetLatestTimingsDelegate GetLatestTimingsDelegateField = IL2CPP.ResolveICall<FrameTimingManager.GetLatestTimingsDelegate>("UnityEngine.FrameTimingManager::GetLatestTimings");

		// Token: 0x040025AE RID: 9646
		private static readonly FrameTimingManager.GetVSyncsPerSecondDelegate GetVSyncsPerSecondDelegateField = IL2CPP.ResolveICall<FrameTimingManager.GetVSyncsPerSecondDelegate>("UnityEngine.FrameTimingManager::GetVSyncsPerSecond");

		// Token: 0x040025AF RID: 9647
		private static readonly FrameTimingManager.GetGpuTimerFrequencyDelegate GetGpuTimerFrequencyDelegateField = IL2CPP.ResolveICall<FrameTimingManager.GetGpuTimerFrequencyDelegate>("UnityEngine.FrameTimingManager::GetGpuTimerFrequency");

		// Token: 0x040025B0 RID: 9648
		private static readonly FrameTimingManager.GetCpuTimerFrequencyDelegate GetCpuTimerFrequencyDelegateField = IL2CPP.ResolveICall<FrameTimingManager.GetCpuTimerFrequencyDelegate>("UnityEngine.FrameTimingManager::GetCpuTimerFrequency");

		// Token: 0x02000B93 RID: 2963
		// (Invoke) Token: 0x06003990 RID: 14736
		private delegate void CaptureFrameTimingsDelegate();

		// Token: 0x02000B94 RID: 2964
		// (Invoke) Token: 0x06003992 RID: 14738
		private delegate uint GetLatestTimingsDelegate(uint numFrames, IntPtr timings);

		// Token: 0x02000B95 RID: 2965
		// (Invoke) Token: 0x06003994 RID: 14740
		private delegate float GetVSyncsPerSecondDelegate();

		// Token: 0x02000B96 RID: 2966
		// (Invoke) Token: 0x06003996 RID: 14742
		private delegate ulong GetGpuTimerFrequencyDelegate();

		// Token: 0x02000B97 RID: 2967
		// (Invoke) Token: 0x06003998 RID: 14744
		private delegate ulong GetCpuTimerFrequencyDelegate();
	}
}
