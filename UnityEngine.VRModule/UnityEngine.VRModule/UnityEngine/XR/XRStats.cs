using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine.XR
{
	// Token: 0x0200001C RID: 28
	public static class XRStats
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000028AE File Offset: 0x00000AAE
		public static bool TryGetGPUTimeLastFrame(out float gpuTimeLastFrame)
		{
			return XRStats.TryGetGPUTimeLastFrameDelegateField(out gpuTimeLastFrame);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000028ED File Offset: 0x00000AED
		public static bool TryGetDroppedFrameCount(out int droppedFrameCount)
		{
			return XRStats.TryGetDroppedFrameCountDelegateField(out droppedFrameCount);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000028FD File Offset: 0x00000AFD
		public static bool TryGetFramePresentCount(out int framePresentCount)
		{
			return XRStats.TryGetFramePresentCountDelegateField(out framePresentCount);
		}

		// Token: 0x04000032 RID: 50
		private static readonly XRStats.TryGetGPUTimeLastFrameDelegate TryGetGPUTimeLastFrameDelegateField = IL2CPP.ResolveICall<XRStats.TryGetGPUTimeLastFrameDelegate>("UnityEngine.XR.XRStats::TryGetGPUTimeLastFrame");

		// Token: 0x04000033 RID: 51
		private static readonly XRStats.TryGetDroppedFrameCountDelegate TryGetDroppedFrameCountDelegateField = IL2CPP.ResolveICall<XRStats.TryGetDroppedFrameCountDelegate>("UnityEngine.XR.XRStats::TryGetDroppedFrameCount");

		// Token: 0x04000034 RID: 52
		private static readonly XRStats.TryGetFramePresentCountDelegate TryGetFramePresentCountDelegateField = IL2CPP.ResolveICall<XRStats.TryGetFramePresentCountDelegate>("UnityEngine.XR.XRStats::TryGetFramePresentCount");

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x0600005D RID: 93
		private delegate bool TryGetGPUTimeLastFrameDelegate([Out] IntPtr gpuTimeLastFrame);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600005F RID: 95
		private delegate bool TryGetDroppedFrameCountDelegate([Out] IntPtr droppedFrameCount);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x06000061 RID: 97
		private delegate bool TryGetFramePresentCountDelegate([Out] IntPtr framePresentCount);
	}
}
