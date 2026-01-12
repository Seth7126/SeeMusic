using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F1 RID: 241
	public sealed class RegexFC : Object
	{
		// Token: 0x06000BF0 RID: 3056 RVA: 0x0003D53C File Offset: 0x0003B73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575470, XrefRangeEnd = 575476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFC(bool nullable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexFC>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nullable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0003D59C File Offset: 0x0003B79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575476, XrefRangeEnd = 575485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFC(char ch, bool not, bool nullable, bool caseInsensitive)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexFC>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref not;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseInsensitive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr__ctor_Public_Void_Char_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0003D634 File Offset: 0x0003B834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575494, RefRangeEnd = 575495, XrefRangeStart = 575485, XrefRangeEnd = 575494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFC(string charClass, bool nullable, bool caseInsensitive)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexFC>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(charClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseInsensitive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0003D6BC File Offset: 0x0003B8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575495, XrefRangeEnd = 575497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddFC(RegexFC fc, bool concatenate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref concatenate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr_AddFC_Public_Boolean_RegexFC_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0003D738 File Offset: 0x0003B938
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0003D788 File Offset: 0x0003B988
		public unsafe bool CaseInsensitive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr_get_CaseInsensitive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr_set_CaseInsensitive_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0003D7DC File Offset: 0x0003B9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575497, XrefRangeEnd = 575508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetFirstChars(CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFC.NativeMethodInfoPtr_GetFirstChars_Public_String_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0003D840 File Offset: 0x0003BA40
		// Note: this type is marked as 'beforefieldinit'.
		static RegexFC()
		{
			Il2CppClassPointerStore<RegexFC>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexFC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexFC>.NativeClassPtr);
			RegexFC.NativeFieldInfoPtr__cc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, "_cc");
			RegexFC.NativeFieldInfoPtr__nullable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, "_nullable");
			RegexFC.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, "<CaseInsensitive>k__BackingField");
			RegexFC.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664707);
			RegexFC.NativeMethodInfoPtr__ctor_Public_Void_Char_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664708);
			RegexFC.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664709);
			RegexFC.NativeMethodInfoPtr_AddFC_Public_Boolean_RegexFC_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664710);
			RegexFC.NativeMethodInfoPtr_get_CaseInsensitive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664711);
			RegexFC.NativeMethodInfoPtr_set_CaseInsensitive_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664712);
			RegexFC.NativeMethodInfoPtr_GetFirstChars_Public_String_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFC>.NativeClassPtr, 100664713);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexFC(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0003D938 File Offset: 0x0003BB38
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x0003D96C File Offset: 0x0003BB6C
		public unsafe RegexCharClass _cc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFC.NativeFieldInfoPtr__cc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexCharClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFC.NativeFieldInfoPtr__cc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x0003D994 File Offset: 0x0003BB94
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x0003D9BC File Offset: 0x0003BBBC
		public unsafe bool _nullable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFC.NativeFieldInfoPtr__nullable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFC.NativeFieldInfoPtr__nullable)) = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x0003D9E0 File Offset: 0x0003BBE0
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x0003DA08 File Offset: 0x0003BC08
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFC.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFC.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeFieldInfoPtr__cc;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeFieldInfoPtr__nullable;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Char_Boolean_Boolean_Boolean_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Boolean_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_AddFC_Public_Boolean_RegexFC_Boolean_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_get_CaseInsensitive_Public_get_Boolean_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_set_CaseInsensitive_Private_set_Void_Boolean_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstChars_Public_String_CultureInfo_0;
	}
}
