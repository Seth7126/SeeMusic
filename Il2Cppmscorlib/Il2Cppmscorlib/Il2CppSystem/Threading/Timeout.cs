using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000259 RID: 601
	public static class Timeout : Object
	{
		// Token: 0x06001D29 RID: 7465 RVA: 0x000AEA64 File Offset: 0x000ACC64
		// Note: this type is marked as 'beforefieldinit'.
		static Timeout()
		{
			Il2CppClassPointerStore<Timeout>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Timeout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Timeout>.NativeClassPtr);
			Timeout.NativeFieldInfoPtr_InfiniteTimeSpan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timeout>.NativeClassPtr, "InfiniteTimeSpan");
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x0000215C File Offset: 0x0000035C
		public Timeout(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000AEAA0 File Offset: 0x000ACCA0
		// (set) Token: 0x06001D2C RID: 7468 RVA: 0x000AEABE File Offset: 0x000ACCBE
		public unsafe static TimeSpan InfiniteTimeSpan
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(Timeout.NativeFieldInfoPtr_InfiniteTimeSpan, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Timeout.NativeFieldInfoPtr_InfiniteTimeSpan, (void*)(&value));
			}
		}

		// Token: 0x04001CB1 RID: 7345
		private static readonly IntPtr NativeFieldInfoPtr_InfiniteTimeSpan;
	}
}
