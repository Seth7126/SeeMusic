using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C6A RID: 3178
	public class PIX
	{
		// Token: 0x06003C7F RID: 15487 RVA: 0x000B5017 File Offset: 0x000B3217
		public static void BeginGPUCapture()
		{
			PIX.BeginGPUCaptureDelegateField();
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x000B5052 File Offset: 0x000B3252
		public static void EndGPUCapture()
		{
			PIX.EndGPUCaptureDelegateField();
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x000B505E File Offset: 0x000B325E
		public static bool IsAttached()
		{
			return PIX.IsAttachedDelegateField();
		}

		// Token: 0x04002741 RID: 10049
		private static readonly PIX.BeginGPUCaptureDelegate BeginGPUCaptureDelegateField = IL2CPP.ResolveICall<PIX.BeginGPUCaptureDelegate>("UnityEngine.Rendering.PIX::BeginGPUCapture");

		// Token: 0x04002742 RID: 10050
		private static readonly PIX.EndGPUCaptureDelegate EndGPUCaptureDelegateField = IL2CPP.ResolveICall<PIX.EndGPUCaptureDelegate>("UnityEngine.Rendering.PIX::EndGPUCapture");

		// Token: 0x04002743 RID: 10051
		private static readonly PIX.IsAttachedDelegate IsAttachedDelegateField = IL2CPP.ResolveICall<PIX.IsAttachedDelegate>("UnityEngine.Rendering.PIX::IsAttached");

		// Token: 0x02000C6B RID: 3179
		// (Invoke) Token: 0x06003C84 RID: 15492
		private delegate void BeginGPUCaptureDelegate();

		// Token: 0x02000C6C RID: 3180
		// (Invoke) Token: 0x06003C86 RID: 15494
		private delegate void EndGPUCaptureDelegate();

		// Token: 0x02000C6D RID: 3181
		// (Invoke) Token: 0x06003C88 RID: 15496
		private delegate bool IsAttachedDelegate();
	}
}
