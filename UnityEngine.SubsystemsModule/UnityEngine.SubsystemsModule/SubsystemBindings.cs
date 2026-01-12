using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000019 RID: 25
	public static class SubsystemBindings
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00003782 File Offset: 0x00001982
		public static void DestroySubsystem(IntPtr nativePtr)
		{
			SubsystemBindings.DestroySubsystemDelegateField(nativePtr);
		}

		// Token: 0x04000038 RID: 56
		private static readonly SubsystemBindings.DestroySubsystemDelegate DestroySubsystemDelegateField = IL2CPP.ResolveICall<SubsystemBindings.DestroySubsystemDelegate>("UnityEngine.SubsystemBindings::DestroySubsystem");

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600008F RID: 143
		private delegate void DestroySubsystemDelegate(IntPtr nativePtr);
	}
}
