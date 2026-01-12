using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000006 RID: 6
	public class TimeUtils : Object
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002E40 File Offset: 0x00001040
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1092343, RefRangeEnd = 1092348, XrefRangeStart = 1092338, XrefRangeEnd = 1092343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetReliableTicks()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeUtils.NativeMethodInfoPtr_GetReliableTicks_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002E84 File Offset: 0x00001084
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1092349, RefRangeEnd = 1092354, XrefRangeStart = 1092348, XrefRangeEnd = 1092349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetEnvironmentTicks()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeUtils.NativeMethodInfoPtr_GetEnvironmentTicks_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002EC8 File Offset: 0x000010C8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1092355, RefRangeEnd = 1092360, XrefRangeStart = 1092354, XrefRangeEnd = 1092355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetRealtimeTicks()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeUtils.NativeMethodInfoPtr_GetRealtimeTicks_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002F0C File Offset: 0x0000110C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeUtils()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeUtils.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002F58 File Offset: 0x00001158
		// Note: this type is marked as 'beforefieldinit'.
		static TimeUtils()
		{
			Il2CppClassPointerStore<TimeUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Utils", "TimeUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr);
			TimeUtils.NativeFieldInfoPtr_TicksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr, "TicksPerSecond");
			TimeUtils.NativeMethodInfoPtr_GetReliableTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr, 100663329);
			TimeUtils.NativeMethodInfoPtr_GetEnvironmentTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr, 100663330);
			TimeUtils.NativeMethodInfoPtr_GetRealtimeTicks_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr, 100663331);
			TimeUtils.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeUtils>.NativeClassPtr, 100663332);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000222C File Offset: 0x0000042C
		public TimeUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002FEC File Offset: 0x000011EC
		// (set) Token: 0x06000034 RID: 52 RVA: 0x0000300A File Offset: 0x0000120A
		public unsafe static long TicksPerSecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(TimeUtils.NativeFieldInfoPtr_TicksPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeUtils.NativeFieldInfoPtr_TicksPerSecond, (void*)(&value));
			}
		}

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_TicksPerSecond;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_GetReliableTicks_Public_Static_Int64_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_GetEnvironmentTicks_Public_Static_Int64_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_GetRealtimeTicks_Public_Static_Int64_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
