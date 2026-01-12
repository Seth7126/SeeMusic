using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Timers
{
	// Token: 0x02000006 RID: 6
	[StructLayout(2)]
	public struct TimerCaps
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00003120 File Offset: 0x00001320
		public unsafe static TimerCaps Default
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerCaps.NativeMethodInfoPtr_get_Default_Public_Static_get_TimerCaps_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003164 File Offset: 0x00001364
		// Note: this type is marked as 'beforefieldinit'.
		static TimerCaps()
		{
			Il2CppClassPointerStore<TimerCaps>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Timers", "TimerCaps");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerCaps>.NativeClassPtr);
			TimerCaps.NativeFieldInfoPtr_periodMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerCaps>.NativeClassPtr, "periodMin");
			TimerCaps.NativeFieldInfoPtr_periodMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimerCaps>.NativeClassPtr, "periodMax");
			TimerCaps.NativeMethodInfoPtr_get_Default_Public_Static_get_TimerCaps_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerCaps>.NativeClassPtr, 100663323);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000031D0 File Offset: 0x000013D0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimerCaps>.NativeClassPtr, ref this));
		}

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_periodMin;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_periodMax;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_TimerCaps_0;

		// Token: 0x0400002E RID: 46
		[FieldOffset(0)]
		public int periodMin;

		// Token: 0x0400002F RID: 47
		[FieldOffset(4)]
		public int periodMax;
	}
}
