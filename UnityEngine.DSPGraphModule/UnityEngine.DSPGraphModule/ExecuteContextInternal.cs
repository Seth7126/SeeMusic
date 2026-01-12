using System;
using Il2CppInterop.Runtime;

namespace Unity.Audio
{
	// Token: 0x0200001A RID: 26
	public struct ExecuteContextInternal
	{
		// Token: 0x06000039 RID: 57 RVA: 0x000023A8 File Offset: 0x000005A8
		public unsafe static void Internal_PostEvent(void* dspNodePtr, long eventTypeHashCode, void* eventPtr, int eventSize)
		{
			ExecuteContextInternal.Internal_PostEventDelegateField(IL2CPP.Il2CppObjectBaseToPtr(dspNodePtr), eventTypeHashCode, IL2CPP.Il2CppObjectBaseToPtr(eventPtr), eventSize);
		}

		// Token: 0x04000012 RID: 18
		private static readonly ExecuteContextInternal.Internal_PostEventDelegate Internal_PostEventDelegateField = IL2CPP.ResolveICall<ExecuteContextInternal.Internal_PostEventDelegate>("Unity.Audio.ExecuteContextInternal::Internal_PostEvent");

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600003C RID: 60
		private delegate void Internal_PostEventDelegate(IntPtr dspNodePtr, long eventTypeHashCode, IntPtr eventPtr, int eventSize);
	}
}
