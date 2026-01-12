using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000260 RID: 608
	[StructLayout(2)]
	public struct NativeOverlapped
	{
		// Token: 0x06001D90 RID: 7568 RVA: 0x000B08F0 File Offset: 0x000AEAF0
		// Note: this type is marked as 'beforefieldinit'.
		static NativeOverlapped()
		{
			Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "NativeOverlapped");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr);
			NativeOverlapped.NativeFieldInfoPtr_InternalLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr, "InternalLow");
			NativeOverlapped.NativeFieldInfoPtr_InternalHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr, "InternalHigh");
			NativeOverlapped.NativeFieldInfoPtr_OffsetLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr, "OffsetLow");
			NativeOverlapped.NativeFieldInfoPtr_OffsetHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr, "OffsetHigh");
			NativeOverlapped.NativeFieldInfoPtr_EventHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr, "EventHandle");
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x000B0984 File Offset: 0x000AEB84
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeOverlapped>.NativeClassPtr, ref this));
		}

		// Token: 0x04001CF5 RID: 7413
		private static readonly IntPtr NativeFieldInfoPtr_InternalLow;

		// Token: 0x04001CF6 RID: 7414
		private static readonly IntPtr NativeFieldInfoPtr_InternalHigh;

		// Token: 0x04001CF7 RID: 7415
		private static readonly IntPtr NativeFieldInfoPtr_OffsetLow;

		// Token: 0x04001CF8 RID: 7416
		private static readonly IntPtr NativeFieldInfoPtr_OffsetHigh;

		// Token: 0x04001CF9 RID: 7417
		private static readonly IntPtr NativeFieldInfoPtr_EventHandle;

		// Token: 0x04001CFA RID: 7418
		[FieldOffset(0)]
		public IntPtr InternalLow;

		// Token: 0x04001CFB RID: 7419
		[FieldOffset(8)]
		public IntPtr InternalHigh;

		// Token: 0x04001CFC RID: 7420
		[FieldOffset(16)]
		public int OffsetLow;

		// Token: 0x04001CFD RID: 7421
		[FieldOffset(20)]
		public int OffsetHigh;

		// Token: 0x04001CFE RID: 7422
		[FieldOffset(24)]
		public IntPtr EventHandle;
	}
}
