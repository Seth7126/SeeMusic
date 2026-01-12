using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000AD RID: 173
	public class TimeSpanUnits : Object
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x0001FF80 File Offset: 0x0001E180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068407, XrefRangeEnd = 1068408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpanUnits(double d, int m, int y)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeSpanUnits.NativeMethodInfoPtr__ctor_Public_Void_Double_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00020004 File Offset: 0x0001E204
		// Note: this type is marked as 'beforefieldinit'.
		static TimeSpanUnits()
		{
			Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "TimeSpanUnits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr);
			TimeSpanUnits.NativeFieldInfoPtr_days = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr, "days");
			TimeSpanUnits.NativeFieldInfoPtr_months = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr, "months");
			TimeSpanUnits.NativeFieldInfoPtr_years = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr, "years");
			TimeSpanUnits.NativeMethodInfoPtr__ctor_Public_Void_Double_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeSpanUnits>.NativeClassPtr, 100663935);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00002510 File Offset: 0x00000710
		public TimeSpanUnits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00020084 File Offset: 0x0001E284
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x000200AC File Offset: 0x0001E2AC
		public unsafe double days
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanUnits.NativeFieldInfoPtr_days);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanUnits.NativeFieldInfoPtr_days)) = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000200D0 File Offset: 0x0001E2D0
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x000200F8 File Offset: 0x0001E2F8
		public unsafe int months
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanUnits.NativeFieldInfoPtr_months);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanUnits.NativeFieldInfoPtr_months)) = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0002011C File Offset: 0x0001E31C
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00020144 File Offset: 0x0001E344
		public unsafe int years
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanUnits.NativeFieldInfoPtr_years);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeSpanUnits.NativeFieldInfoPtr_years)) = value;
			}
		}

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeFieldInfoPtr_days;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeFieldInfoPtr_months;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeFieldInfoPtr_years;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Int32_Int32_0;
	}
}
