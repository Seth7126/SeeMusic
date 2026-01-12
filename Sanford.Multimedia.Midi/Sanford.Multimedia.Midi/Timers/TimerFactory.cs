using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Timers
{
	// Token: 0x0200000B RID: 11
	public static class TimerFactory : Object
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000046C0 File Offset: 0x000028C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173419, XrefRangeEnd = 1173430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsRunningOnMono()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerFactory.NativeMethodInfoPtr_IsRunningOnMono_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004704 File Offset: 0x00002904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173476, RefRangeEnd = 1173477, XrefRangeStart = 1173430, XrefRangeEnd = 1173476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ITimer Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimerFactory.NativeMethodInfoPtr_Create_Public_Static_ITimer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITimer>(intPtr3) : null;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000474C File Offset: 0x0000294C
		// Note: this type is marked as 'beforefieldinit'.
		static TimerFactory()
		{
			Il2CppClassPointerStore<TimerFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Timers", "TimerFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimerFactory>.NativeClassPtr);
			TimerFactory.NativeMethodInfoPtr_IsRunningOnMono_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerFactory>.NativeClassPtr, 100663355);
			TimerFactory.NativeMethodInfoPtr_Create_Public_Static_ITimer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimerFactory>.NativeClassPtr, 100663356);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000028DC File Offset: 0x00000ADC
		public TimerFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_IsRunningOnMono_Private_Static_Boolean_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ITimer_0;
	}
}
