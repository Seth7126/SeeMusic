using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000C0E RID: 3086
	public static class FrameDebugger
	{
		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06003B3B RID: 15163 RVA: 0x000B4335 File Offset: 0x000B2535
		public static bool enabled
		{
			get
			{
				return FrameDebugger.IsLocalEnabled() || FrameDebugger.IsRemoteEnabled();
			}
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x000B4346 File Offset: 0x000B2546
		public static bool IsLocalEnabled()
		{
			return FrameDebugger.IsLocalEnabledDelegateField();
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x000B4372 File Offset: 0x000B2572
		public static bool IsRemoteEnabled()
		{
			return FrameDebugger.IsRemoteEnabledDelegateField();
		}

		// Token: 0x04002631 RID: 9777
		private static readonly FrameDebugger.IsLocalEnabledDelegate IsLocalEnabledDelegateField = IL2CPP.ResolveICall<FrameDebugger.IsLocalEnabledDelegate>("UnityEngine.FrameDebugger::IsLocalEnabled");

		// Token: 0x04002632 RID: 9778
		private static readonly FrameDebugger.IsRemoteEnabledDelegate IsRemoteEnabledDelegateField = IL2CPP.ResolveICall<FrameDebugger.IsRemoteEnabledDelegate>("UnityEngine.FrameDebugger::IsRemoteEnabled");

		// Token: 0x02000C0F RID: 3087
		// (Invoke) Token: 0x06003B40 RID: 15168
		private delegate bool IsLocalEnabledDelegate();

		// Token: 0x02000C10 RID: 3088
		// (Invoke) Token: 0x06003B42 RID: 15170
		private delegate bool IsRemoteEnabledDelegate();
	}
}
