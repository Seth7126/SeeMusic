using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000CA4 RID: 3236
	public static class ExternalGPUProfiler
	{
		// Token: 0x06003D1A RID: 15642 RVA: 0x000B5A4B File Offset: 0x000B3C4B
		public static void BeginGPUCapture()
		{
			ExternalGPUProfiler.BeginGPUCaptureDelegateField();
		}

		// Token: 0x06003D1C RID: 15644 RVA: 0x000B5A86 File Offset: 0x000B3C86
		public static void EndGPUCapture()
		{
			ExternalGPUProfiler.EndGPUCaptureDelegateField();
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x000B5A92 File Offset: 0x000B3C92
		public static bool IsAttached()
		{
			return ExternalGPUProfiler.IsAttachedDelegateField();
		}

		// Token: 0x040027A6 RID: 10150
		private static readonly ExternalGPUProfiler.BeginGPUCaptureDelegate BeginGPUCaptureDelegateField = IL2CPP.ResolveICall<ExternalGPUProfiler.BeginGPUCaptureDelegate>("UnityEngine.Experimental.Rendering.ExternalGPUProfiler::BeginGPUCapture");

		// Token: 0x040027A7 RID: 10151
		private static readonly ExternalGPUProfiler.EndGPUCaptureDelegate EndGPUCaptureDelegateField = IL2CPP.ResolveICall<ExternalGPUProfiler.EndGPUCaptureDelegate>("UnityEngine.Experimental.Rendering.ExternalGPUProfiler::EndGPUCapture");

		// Token: 0x040027A8 RID: 10152
		private static readonly ExternalGPUProfiler.IsAttachedDelegate IsAttachedDelegateField = IL2CPP.ResolveICall<ExternalGPUProfiler.IsAttachedDelegate>("UnityEngine.Experimental.Rendering.ExternalGPUProfiler::IsAttached");

		// Token: 0x02000CA5 RID: 3237
		// (Invoke) Token: 0x06003D1F RID: 15647
		private delegate void BeginGPUCaptureDelegate();

		// Token: 0x02000CA6 RID: 3238
		// (Invoke) Token: 0x06003D21 RID: 15649
		private delegate void EndGPUCaptureDelegate();

		// Token: 0x02000CA7 RID: 3239
		// (Invoke) Token: 0x06003D23 RID: 15651
		private delegate bool IsAttachedDelegate();
	}
}
