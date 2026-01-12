using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000EA RID: 234
	public sealed class RegexBoyerMoore : Object
	{
		// Token: 0x06000AEB RID: 2795 RVA: 0x00039708 File Offset: 0x00037908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572286, RefRangeEnd = 572287, XrefRangeStart = 572253, XrefRangeEnd = 572286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexBoyerMoore(string pattern, bool caseInsensitive, bool rightToLeft, CultureInfo culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseInsensitive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightToLeft;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexBoyerMoore.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x000397A8 File Offset: 0x000379A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 572288, RefRangeEnd = 572290, XrefRangeStart = 572287, XrefRangeEnd = 572288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchPattern(string text, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexBoyerMoore.NativeMethodInfoPtr_MatchPattern_Private_Boolean_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00039824 File Offset: 0x00037A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572290, XrefRangeEnd = 572292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMatch(string text, int index, int beglimit, int endlimit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beglimit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endlimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexBoyerMoore.NativeMethodInfoPtr_IsMatch_Public_Boolean_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x000398C4 File Offset: 0x00037AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572292, XrefRangeEnd = 572304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Scan(string text, int index, int beglimit, int endlimit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref beglimit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endlimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexBoyerMoore.NativeMethodInfoPtr_Scan_Public_Int32_String_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00039964 File Offset: 0x00037B64
		// Note: this type is marked as 'beforefieldinit'.
		static RegexBoyerMoore()
		{
			Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexBoyerMoore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr);
			RegexBoyerMoore.NativeFieldInfoPtr_Positive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "Positive");
			RegexBoyerMoore.NativeFieldInfoPtr_NegativeASCII = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "NegativeASCII");
			RegexBoyerMoore.NativeFieldInfoPtr_NegativeUnicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "NegativeUnicode");
			RegexBoyerMoore.NativeFieldInfoPtr_Pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "Pattern");
			RegexBoyerMoore.NativeFieldInfoPtr_LowASCII = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "LowASCII");
			RegexBoyerMoore.NativeFieldInfoPtr_HighASCII = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "HighASCII");
			RegexBoyerMoore.NativeFieldInfoPtr_RightToLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "RightToLeft");
			RegexBoyerMoore.NativeFieldInfoPtr_CaseInsensitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "CaseInsensitive");
			RegexBoyerMoore.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, "_culture");
			RegexBoyerMoore.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, 100664641);
			RegexBoyerMoore.NativeMethodInfoPtr_MatchPattern_Private_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, 100664642);
			RegexBoyerMoore.NativeMethodInfoPtr_IsMatch_Public_Boolean_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, 100664643);
			RegexBoyerMoore.NativeMethodInfoPtr_Scan_Public_Int32_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexBoyerMoore>.NativeClassPtr, 100664644);
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexBoyerMoore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00039A98 File Offset: 0x00037C98
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00039ACC File Offset: 0x00037CCC
		public unsafe Il2CppStructArray<int> Positive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_Positive);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_Positive), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00039AF4 File Offset: 0x00037CF4
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x00039B28 File Offset: 0x00037D28
		public unsafe Il2CppStructArray<int> NegativeASCII
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_NegativeASCII);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_NegativeASCII), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00039B50 File Offset: 0x00037D50
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x00039B84 File Offset: 0x00037D84
		public unsafe Il2CppReferenceArray<Il2CppStructArray<int>> NegativeUnicode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_NegativeUnicode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_NegativeUnicode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00039BAC File Offset: 0x00037DAC
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00039BD5 File Offset: 0x00037DD5
		public unsafe string Pattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_Pattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_Pattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x00039BFC File Offset: 0x00037DFC
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x00039C24 File Offset: 0x00037E24
		public unsafe int LowASCII
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_LowASCII);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_LowASCII)) = value;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00039C48 File Offset: 0x00037E48
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x00039C70 File Offset: 0x00037E70
		public unsafe int HighASCII
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_HighASCII);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_HighASCII)) = value;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00039C94 File Offset: 0x00037E94
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00039CBC File Offset: 0x00037EBC
		public unsafe bool RightToLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_RightToLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_RightToLeft)) = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00039CE0 File Offset: 0x00037EE0
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00039D08 File Offset: 0x00037F08
		public unsafe bool CaseInsensitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_CaseInsensitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr_CaseInsensitive)) = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00039D2C File Offset: 0x00037F2C
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00039D60 File Offset: 0x00037F60
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexBoyerMoore.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeFieldInfoPtr_Positive;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeFieldInfoPtr_NegativeASCII;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeFieldInfoPtr_NegativeUnicode;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeFieldInfoPtr_Pattern;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeFieldInfoPtr_LowASCII;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeFieldInfoPtr_HighASCII;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeFieldInfoPtr_RightToLeft;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeFieldInfoPtr_CaseInsensitive;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_CultureInfo_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_MatchPattern_Private_Boolean_String_Int32_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_IsMatch_Public_Boolean_String_Int32_Int32_Int32_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_Scan_Public_Int32_String_Int32_Int32_Int32_0;
	}
}
