using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000622 RID: 1570
	public class SystemClock : Object
	{
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x0006871C File Offset: 0x0006691C
		public unsafe static DateTime now
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823199, RefRangeEnd = 823200, XrefRangeStart = 823195, XrefRangeEnd = 823199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemClock.NativeMethodInfoPtr_get_now_Public_Static_get_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x00068760 File Offset: 0x00066960
		// Note: this type is marked as 'beforefieldinit'.
		static SystemClock()
		{
			Il2CppClassPointerStore<SystemClock>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SystemClock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemClock>.NativeClassPtr);
			SystemClock.NativeFieldInfoPtr_s_Epoch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemClock>.NativeClassPtr, "s_Epoch");
			SystemClock.NativeMethodInfoPtr_get_now_Public_Static_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemClock>.NativeClassPtr, 100665717);
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SystemClock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x000687B8 File Offset: 0x000669B8
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x000687D6 File Offset: 0x000669D6
		public unsafe static DateTime s_Epoch
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(SystemClock.NativeFieldInfoPtr_s_Epoch, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SystemClock.NativeFieldInfoPtr_s_Epoch, (void*)(&value));
			}
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x000687E8 File Offset: 0x000669E8
		public static long ToUnixTimeMilliseconds(DateTime date)
		{
			return Convert.ToInt64((date.ToUniversalTime() - SystemClock.s_Epoch).TotalMilliseconds);
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x00068818 File Offset: 0x00066A18
		public static long ToUnixTimeSeconds(DateTime date)
		{
			return Convert.ToInt64((date.ToUniversalTime() - SystemClock.s_Epoch).TotalSeconds);
		}

		// Token: 0x04001420 RID: 5152
		private static readonly IntPtr NativeFieldInfoPtr_s_Epoch;

		// Token: 0x04001421 RID: 5153
		private static readonly IntPtr NativeMethodInfoPtr_get_now_Public_Static_get_DateTime_0;
	}
}
