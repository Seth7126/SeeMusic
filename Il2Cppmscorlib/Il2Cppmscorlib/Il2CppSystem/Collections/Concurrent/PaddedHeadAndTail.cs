using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Collections.Concurrent
{
	// Token: 0x020006F2 RID: 1778
	[StructLayout(2)]
	public struct PaddedHeadAndTail
	{
		// Token: 0x06005726 RID: 22310 RVA: 0x001D6880 File Offset: 0x001D4A80
		// Note: this type is marked as 'beforefieldinit'.
		static PaddedHeadAndTail()
		{
			Il2CppClassPointerStore<PaddedHeadAndTail>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Concurrent", "PaddedHeadAndTail");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaddedHeadAndTail>.NativeClassPtr);
			PaddedHeadAndTail.NativeFieldInfoPtr_Head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaddedHeadAndTail>.NativeClassPtr, "Head");
			PaddedHeadAndTail.NativeFieldInfoPtr_Tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaddedHeadAndTail>.NativeClassPtr, "Tail");
		}

		// Token: 0x06005727 RID: 22311 RVA: 0x001D68D8 File Offset: 0x001D4AD8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PaddedHeadAndTail>.NativeClassPtr, ref this));
		}

		// Token: 0x04004956 RID: 18774
		private static readonly IntPtr NativeFieldInfoPtr_Head;

		// Token: 0x04004957 RID: 18775
		private static readonly IntPtr NativeFieldInfoPtr_Tail;

		// Token: 0x04004958 RID: 18776
		[FieldOffset(128)]
		public int Head;

		// Token: 0x04004959 RID: 18777
		[FieldOffset(256)]
		public int Tail;
	}
}
