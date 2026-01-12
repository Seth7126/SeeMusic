using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000682 RID: 1666
	[Serializable]
	public class EraInfo : Object
	{
		// Token: 0x06004F5B RID: 20315 RVA: 0x001ADA4C File Offset: 0x001ABC4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1351367, XrefRangeEnd = 1351373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EraInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref era;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startYear;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startMonth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startDay;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yearOffset;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minEraYear;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxEraYear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EraInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F5C RID: 20316 RVA: 0x001ADB1C File Offset: 0x001ABD1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1351382, RefRangeEnd = 1351387, XrefRangeStart = 1351373, XrefRangeEnd = 1351382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EraInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref era;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startYear;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startMonth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startDay;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yearOffset;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minEraYear;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxEraYear;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(eraName);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(abbrevEraName);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(englishEraName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EraInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F5D RID: 20317 RVA: 0x001ADC38 File Offset: 0x001ABE38
		// Note: this type is marked as 'beforefieldinit'.
		static EraInfo()
		{
			Il2CppClassPointerStore<EraInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "EraInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EraInfo>.NativeClassPtr);
			EraInfo.NativeFieldInfoPtr_era = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "era");
			EraInfo.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "ticks");
			EraInfo.NativeFieldInfoPtr_yearOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "yearOffset");
			EraInfo.NativeFieldInfoPtr_minEraYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "minEraYear");
			EraInfo.NativeFieldInfoPtr_maxEraYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "maxEraYear");
			EraInfo.NativeFieldInfoPtr_eraName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "eraName");
			EraInfo.NativeFieldInfoPtr_abbrevEraName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "abbrevEraName");
			EraInfo.NativeFieldInfoPtr_englishEraName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, "englishEraName");
			EraInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, 100673895);
			EraInfo.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EraInfo>.NativeClassPtr, 100673896);
		}

		// Token: 0x06004F5E RID: 20318 RVA: 0x0000215C File Offset: 0x0000035C
		public EraInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06004F5F RID: 20319 RVA: 0x001ADD30 File Offset: 0x001ABF30
		// (set) Token: 0x06004F60 RID: 20320 RVA: 0x001ADD58 File Offset: 0x001ABF58
		public unsafe int era
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_era);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_era)) = value;
			}
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06004F61 RID: 20321 RVA: 0x001ADD7C File Offset: 0x001ABF7C
		// (set) Token: 0x06004F62 RID: 20322 RVA: 0x001ADDA4 File Offset: 0x001ABFA4
		public unsafe long ticks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_ticks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_ticks)) = value;
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06004F63 RID: 20323 RVA: 0x001ADDC8 File Offset: 0x001ABFC8
		// (set) Token: 0x06004F64 RID: 20324 RVA: 0x001ADDF0 File Offset: 0x001ABFF0
		public unsafe int yearOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_yearOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_yearOffset)) = value;
			}
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x06004F65 RID: 20325 RVA: 0x001ADE14 File Offset: 0x001AC014
		// (set) Token: 0x06004F66 RID: 20326 RVA: 0x001ADE3C File Offset: 0x001AC03C
		public unsafe int minEraYear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_minEraYear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_minEraYear)) = value;
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06004F67 RID: 20327 RVA: 0x001ADE60 File Offset: 0x001AC060
		// (set) Token: 0x06004F68 RID: 20328 RVA: 0x001ADE88 File Offset: 0x001AC088
		public unsafe int maxEraYear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_maxEraYear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_maxEraYear)) = value;
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x06004F69 RID: 20329 RVA: 0x001ADEAC File Offset: 0x001AC0AC
		// (set) Token: 0x06004F6A RID: 20330 RVA: 0x001ADED5 File Offset: 0x001AC0D5
		public unsafe string eraName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_eraName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_eraName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06004F6B RID: 20331 RVA: 0x001ADEFC File Offset: 0x001AC0FC
		// (set) Token: 0x06004F6C RID: 20332 RVA: 0x001ADF25 File Offset: 0x001AC125
		public unsafe string abbrevEraName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_abbrevEraName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_abbrevEraName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06004F6D RID: 20333 RVA: 0x001ADF4C File Offset: 0x001AC14C
		// (set) Token: 0x06004F6E RID: 20334 RVA: 0x001ADF75 File Offset: 0x001AC175
		public unsafe string englishEraName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_englishEraName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EraInfo.NativeFieldInfoPtr_englishEraName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004360 RID: 17248
		private static readonly IntPtr NativeFieldInfoPtr_era;

		// Token: 0x04004361 RID: 17249
		private static readonly IntPtr NativeFieldInfoPtr_ticks;

		// Token: 0x04004362 RID: 17250
		private static readonly IntPtr NativeFieldInfoPtr_yearOffset;

		// Token: 0x04004363 RID: 17251
		private static readonly IntPtr NativeFieldInfoPtr_minEraYear;

		// Token: 0x04004364 RID: 17252
		private static readonly IntPtr NativeFieldInfoPtr_maxEraYear;

		// Token: 0x04004365 RID: 17253
		private static readonly IntPtr NativeFieldInfoPtr_eraName;

		// Token: 0x04004366 RID: 17254
		private static readonly IntPtr NativeFieldInfoPtr_abbrevEraName;

		// Token: 0x04004367 RID: 17255
		private static readonly IntPtr NativeFieldInfoPtr_englishEraName;

		// Token: 0x04004368 RID: 17256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004369 RID: 17257
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Int32_Int32_String_String_String_0;
	}
}
