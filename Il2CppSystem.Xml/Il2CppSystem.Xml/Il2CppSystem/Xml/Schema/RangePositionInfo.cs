using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000173 RID: 371
	public sealed class RangePositionInfo : ValueType
	{
		// Token: 0x06001CC4 RID: 7364 RVA: 0x0009EE08 File Offset: 0x0009D008
		// Note: this type is marked as 'beforefieldinit'.
		static RangePositionInfo()
		{
			Il2CppClassPointerStore<RangePositionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "RangePositionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RangePositionInfo>.NativeClassPtr);
			RangePositionInfo.NativeFieldInfoPtr_curpos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangePositionInfo>.NativeClassPtr, "curpos");
			RangePositionInfo.NativeFieldInfoPtr_rangeCounters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RangePositionInfo>.NativeClassPtr, "rangeCounters");
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x0000A113 File Offset: 0x00008313
		public RangePositionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x0009EE60 File Offset: 0x0009D060
		public RangePositionInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RangePositionInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06001CC7 RID: 7367 RVA: 0x0009EE74 File Offset: 0x0009D074
		// (set) Token: 0x06001CC8 RID: 7368 RVA: 0x0009EEA8 File Offset: 0x0009D0A8
		public unsafe BitSet curpos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangePositionInfo.NativeFieldInfoPtr_curpos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangePositionInfo.NativeFieldInfoPtr_curpos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x0009EED0 File Offset: 0x0009D0D0
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x0009EF04 File Offset: 0x0009D104
		public unsafe Il2CppStructArray<Decimal> rangeCounters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangePositionInfo.NativeFieldInfoPtr_rangeCounters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Decimal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RangePositionInfo.NativeFieldInfoPtr_rangeCounters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400170A RID: 5898
		private static readonly IntPtr NativeFieldInfoPtr_curpos;

		// Token: 0x0400170B RID: 5899
		private static readonly IntPtr NativeFieldInfoPtr_rangeCounters;
	}
}
