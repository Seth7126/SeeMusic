using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000EB RID: 235
	public sealed class RegexCharClass : Object
	{
		// Token: 0x06000B03 RID: 2819 RVA: 0x00039D88 File Offset: 0x00037F88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 572328, RefRangeEnd = 572332, XrefRangeStart = 572314, XrefRangeEnd = 572328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexCharClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00039DD4 File Offset: 0x00037FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572332, XrefRangeEnd = 572336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexCharClass(bool negate, List<RegexCharClass.SingleRange> ranges, StringBuilder categories, RegexCharClass subtraction)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref negate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranges);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(categories);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(subtraction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr__ctor_Private_Void_Boolean_List_1_SingleRange_StringBuilder_RegexCharClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00039E7C File Offset: 0x0003807C
		public unsafe bool CanMerge
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_get_CanMerge_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000304 RID: 772
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00039ECC File Offset: 0x000380CC
		public unsafe bool Negate
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_set_Negate_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00039F20 File Offset: 0x00038120
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 572337, RefRangeEnd = 572340, XrefRangeStart = 572336, XrefRangeEnd = 572337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChar(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddChar_Public_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x00039F74 File Offset: 0x00038174
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 572356, RefRangeEnd = 572358, XrefRangeStart = 572340, XrefRangeEnd = 572356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCharClass(RegexCharClass cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddCharClass_Public_Void_RegexCharClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00039FD0 File Offset: 0x000381D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 572371, RefRangeEnd = 572374, XrefRangeStart = 572358, XrefRangeEnd = 572371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSet(string set)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(set);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddSet_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0003A02C File Offset: 0x0003822C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSubtraction(RegexCharClass sub)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sub);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddSubtraction_Public_Void_RegexCharClass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0003A088 File Offset: 0x00038288
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 572381, RefRangeEnd = 572386, XrefRangeStart = 572374, XrefRangeEnd = 572381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(char first, char last)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref first;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref last;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddRange_Public_Void_Char_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0003A0F0 File Offset: 0x000382F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 572422, RefRangeEnd = 572424, XrefRangeStart = 572386, XrefRangeEnd = 572422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(categoryName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invert;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref caseInsensitive;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddCategoryFromName_Public_Void_String_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0003A188 File Offset: 0x00038388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572424, XrefRangeEnd = 572426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCategory(string category)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(category);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddCategory_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0003A1E4 File Offset: 0x000383E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572435, RefRangeEnd = 572436, XrefRangeStart = 572426, XrefRangeEnd = 572435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLowercase(CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddLowercase_Public_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0003A240 File Offset: 0x00038440
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 572454, RefRangeEnd = 572457, XrefRangeStart = 572436, XrefRangeEnd = 572454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddLowercaseRange(char chMin, char chMax, CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chMin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddLowercaseRange_Private_Void_Char_Char_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0003A2C0 File Offset: 0x000384C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572473, RefRangeEnd = 572474, XrefRangeStart = 572457, XrefRangeEnd = 572473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddWord(bool ecma, bool negate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ecma;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref negate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddWord_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0003A328 File Offset: 0x00038528
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572490, RefRangeEnd = 572491, XrefRangeStart = 572474, XrefRangeEnd = 572490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSpace(bool ecma, bool negate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ecma;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref negate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddSpace_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0003A390 File Offset: 0x00038590
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572500, RefRangeEnd = 572501, XrefRangeStart = 572491, XrefRangeEnd = 572500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDigit(bool ecma, bool negate, string pattern)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ecma;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref negate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_AddDigit_Public_Void_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0003A410 File Offset: 0x00038610
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572503, RefRangeEnd = 572504, XrefRangeStart = 572501, XrefRangeEnd = 572503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char SingletonChar(string set)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(set);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_SingletonChar_Public_Static_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0003A468 File Offset: 0x00038668
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 572508, RefRangeEnd = 572510, XrefRangeStart = 572504, XrefRangeEnd = 572508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMergeable(string charClass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(charClass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsMergeable_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0003A4C0 File Offset: 0x000386C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572518, RefRangeEnd = 572519, XrefRangeStart = 572510, XrefRangeEnd = 572518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEmpty(string charClass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(charClass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0003A518 File Offset: 0x00038718
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572530, RefRangeEnd = 572531, XrefRangeStart = 572519, XrefRangeEnd = 572530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSingleton(string set)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(set);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsSingleton_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0003A570 File Offset: 0x00038770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572542, RefRangeEnd = 572543, XrefRangeStart = 572531, XrefRangeEnd = 572542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSingletonInverse(string set)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(set);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsSingletonInverse_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0003A5C8 File Offset: 0x000387C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572543, XrefRangeEnd = 572545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSubtraction(string charClass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(charClass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsSubtraction_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0003A620 File Offset: 0x00038820
		[CallerCount(0)]
		public unsafe static bool IsNegated(string set)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(set);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsNegated_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0003A678 File Offset: 0x00038878
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 572554, RefRangeEnd = 572556, XrefRangeStart = 572545, XrefRangeEnd = 572554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsECMAWordChar(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsECMAWordChar_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0003A6CC File Offset: 0x000388CC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 572564, RefRangeEnd = 572572, XrefRangeStart = 572556, XrefRangeEnd = 572564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWordChar(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_IsWordChar_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x0003A720 File Offset: 0x00038920
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 572576, RefRangeEnd = 572580, XrefRangeStart = 572572, XrefRangeEnd = 572576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CharInClass(char ch, string set)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(set);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_CharInClass_Public_Static_Boolean_Char_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0003A78C File Offset: 0x0003898C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 572590, RefRangeEnd = 572594, XrefRangeStart = 572580, XrefRangeEnd = 572590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CharInClassRecursive(char ch, string set, int start)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(set);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_CharInClassRecursive_Private_Static_Boolean_Char_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0003A80C File Offset: 0x00038A0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572603, RefRangeEnd = 572604, XrefRangeStart = 572594, XrefRangeEnd = 572603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(set);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mySetLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref myCategoryLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_CharInClassInternal_Private_Static_Boolean_Char_String_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x0003A8B0 File Offset: 0x00038AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572604, XrefRangeEnd = 572621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(set);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mySetLength;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref myCategoryLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_CharInCategory_Private_Static_Boolean_Char_String_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0003A954 File Offset: 0x00038B54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572623, RefRangeEnd = 572624, XrefRangeStart = 572621, XrefRangeEnd = 572623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CharInCategoryGroup(char ch, UnicodeCategory chcategory, string category, ref int i)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chcategory;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(category);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_CharInCategoryGroup_Private_Static_Boolean_Char_UnicodeCategory_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0003A9E8 File Offset: 0x00038BE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572624, XrefRangeEnd = 572629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NegateCategory(string category)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(category);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_NegateCategory_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0003AA3C File Offset: 0x00038C3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 572633, RefRangeEnd = 572635, XrefRangeStart = 572629, XrefRangeEnd = 572633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexCharClass Parse(string charClass)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(charClass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_Parse_Public_Static_RegexCharClass_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexCharClass>(intPtr3) : null;
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0003AA9C File Offset: 0x00038C9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 572665, RefRangeEnd = 572668, XrefRangeStart = 572635, XrefRangeEnd = 572665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexCharClass ParseRecursive(string charClass, int start)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(charClass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_ParseRecursive_Private_Static_RegexCharClass_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexCharClass>(intPtr3) : null;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0003AB10 File Offset: 0x00038D10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 572669, RefRangeEnd = 572670, XrefRangeStart = 572668, XrefRangeEnd = 572669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RangeCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_RangeCount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0003AB60 File Offset: 0x00038D60
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 575252, RefRangeEnd = 575257, XrefRangeStart = 572670, XrefRangeEnd = 575252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToStringClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_ToStringClass_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0003ABAC File Offset: 0x00038DAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 575261, RefRangeEnd = 575264, XrefRangeStart = 575257, XrefRangeEnd = 575261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexCharClass.SingleRange GetRangeAt(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_GetRangeAt_Private_SingleRange_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0003AC10 File Offset: 0x00038E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575291, RefRangeEnd = 575292, XrefRangeStart = 575264, XrefRangeEnd = 575291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Canonicalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_Canonicalize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0003AC54 File Offset: 0x00038E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575292, XrefRangeEnd = 575306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SetFromProperty(string capname, bool invert, string pattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(capname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invert;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.NativeMethodInfoPtr_SetFromProperty_Private_Static_String_String_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0003ACD4 File Offset: 0x00038ED4
		// Note: this type is marked as 'beforefieldinit'.
		static RegexCharClass()
		{
			Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexCharClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr);
			RegexCharClass.NativeFieldInfoPtr_s_internalRegexIgnoreCase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_internalRegexIgnoreCase");
			RegexCharClass.NativeFieldInfoPtr_s_space = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_space");
			RegexCharClass.NativeFieldInfoPtr_s_notSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_notSpace");
			RegexCharClass.NativeFieldInfoPtr_s_word = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_word");
			RegexCharClass.NativeFieldInfoPtr_s_notWord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_notWord");
			RegexCharClass.NativeFieldInfoPtr_SpaceClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "SpaceClass");
			RegexCharClass.NativeFieldInfoPtr_NotSpaceClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "NotSpaceClass");
			RegexCharClass.NativeFieldInfoPtr_WordClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "WordClass");
			RegexCharClass.NativeFieldInfoPtr_NotWordClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "NotWordClass");
			RegexCharClass.NativeFieldInfoPtr_DigitClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "DigitClass");
			RegexCharClass.NativeFieldInfoPtr_NotDigitClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "NotDigitClass");
			RegexCharClass.NativeFieldInfoPtr_s_definedCategories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_definedCategories");
			RegexCharClass.NativeFieldInfoPtr_s_propTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_propTable");
			RegexCharClass.NativeFieldInfoPtr_s_lcTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "s_lcTable");
			RegexCharClass.NativeFieldInfoPtr__rangelist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "_rangelist");
			RegexCharClass.NativeFieldInfoPtr__categories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "_categories");
			RegexCharClass.NativeFieldInfoPtr__canonical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "_canonical");
			RegexCharClass.NativeFieldInfoPtr__negate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "_negate");
			RegexCharClass.NativeFieldInfoPtr__subtractor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "_subtractor");
			RegexCharClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664645);
			RegexCharClass.NativeMethodInfoPtr__ctor_Private_Void_Boolean_List_1_SingleRange_StringBuilder_RegexCharClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664646);
			RegexCharClass.NativeMethodInfoPtr_get_CanMerge_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664647);
			RegexCharClass.NativeMethodInfoPtr_set_Negate_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664648);
			RegexCharClass.NativeMethodInfoPtr_AddChar_Public_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664649);
			RegexCharClass.NativeMethodInfoPtr_AddCharClass_Public_Void_RegexCharClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664650);
			RegexCharClass.NativeMethodInfoPtr_AddSet_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664651);
			RegexCharClass.NativeMethodInfoPtr_AddSubtraction_Public_Void_RegexCharClass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664652);
			RegexCharClass.NativeMethodInfoPtr_AddRange_Public_Void_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664653);
			RegexCharClass.NativeMethodInfoPtr_AddCategoryFromName_Public_Void_String_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664654);
			RegexCharClass.NativeMethodInfoPtr_AddCategory_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664655);
			RegexCharClass.NativeMethodInfoPtr_AddLowercase_Public_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664656);
			RegexCharClass.NativeMethodInfoPtr_AddLowercaseRange_Private_Void_Char_Char_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664657);
			RegexCharClass.NativeMethodInfoPtr_AddWord_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664658);
			RegexCharClass.NativeMethodInfoPtr_AddSpace_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664659);
			RegexCharClass.NativeMethodInfoPtr_AddDigit_Public_Void_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664660);
			RegexCharClass.NativeMethodInfoPtr_SingletonChar_Public_Static_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664661);
			RegexCharClass.NativeMethodInfoPtr_IsMergeable_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664662);
			RegexCharClass.NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664663);
			RegexCharClass.NativeMethodInfoPtr_IsSingleton_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664664);
			RegexCharClass.NativeMethodInfoPtr_IsSingletonInverse_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664665);
			RegexCharClass.NativeMethodInfoPtr_IsSubtraction_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664666);
			RegexCharClass.NativeMethodInfoPtr_IsNegated_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664667);
			RegexCharClass.NativeMethodInfoPtr_IsECMAWordChar_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664668);
			RegexCharClass.NativeMethodInfoPtr_IsWordChar_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664669);
			RegexCharClass.NativeMethodInfoPtr_CharInClass_Public_Static_Boolean_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664670);
			RegexCharClass.NativeMethodInfoPtr_CharInClassRecursive_Private_Static_Boolean_Char_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664671);
			RegexCharClass.NativeMethodInfoPtr_CharInClassInternal_Private_Static_Boolean_Char_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664672);
			RegexCharClass.NativeMethodInfoPtr_CharInCategory_Private_Static_Boolean_Char_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664673);
			RegexCharClass.NativeMethodInfoPtr_CharInCategoryGroup_Private_Static_Boolean_Char_UnicodeCategory_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664674);
			RegexCharClass.NativeMethodInfoPtr_NegateCategory_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664675);
			RegexCharClass.NativeMethodInfoPtr_Parse_Public_Static_RegexCharClass_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664676);
			RegexCharClass.NativeMethodInfoPtr_ParseRecursive_Private_Static_RegexCharClass_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664677);
			RegexCharClass.NativeMethodInfoPtr_RangeCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664678);
			RegexCharClass.NativeMethodInfoPtr_ToStringClass_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664679);
			RegexCharClass.NativeMethodInfoPtr_GetRangeAt_Private_SingleRange_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664680);
			RegexCharClass.NativeMethodInfoPtr_Canonicalize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664681);
			RegexCharClass.NativeMethodInfoPtr_SetFromProperty_Private_Static_String_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, 100664682);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexCharClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0003B178 File Offset: 0x00039378
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x0003B198 File Offset: 0x00039398
		public unsafe static string s_internalRegexIgnoreCase
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_internalRegexIgnoreCase, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_internalRegexIgnoreCase, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0003B1B0 File Offset: 0x000393B0
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x0003B1D0 File Offset: 0x000393D0
		public unsafe static string s_space
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_space, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_space, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0003B1E8 File Offset: 0x000393E8
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x0003B208 File Offset: 0x00039408
		public unsafe static string s_notSpace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_notSpace, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_notSpace, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0003B220 File Offset: 0x00039420
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x0003B240 File Offset: 0x00039440
		public unsafe static string s_word
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_word, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_word, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0003B258 File Offset: 0x00039458
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x0003B278 File Offset: 0x00039478
		public unsafe static string s_notWord
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_notWord, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_notWord, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0003B290 File Offset: 0x00039490
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x0003B2B0 File Offset: 0x000394B0
		public unsafe static string SpaceClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_SpaceClass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_SpaceClass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0003B2C8 File Offset: 0x000394C8
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x0003B2E8 File Offset: 0x000394E8
		public unsafe static string NotSpaceClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_NotSpaceClass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_NotSpaceClass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0003B300 File Offset: 0x00039500
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0003B320 File Offset: 0x00039520
		public unsafe static string WordClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_WordClass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_WordClass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0003B338 File Offset: 0x00039538
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0003B358 File Offset: 0x00039558
		public unsafe static string NotWordClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_NotWordClass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_NotWordClass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0003B370 File Offset: 0x00039570
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x0003B390 File Offset: 0x00039590
		public unsafe static string DigitClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_DigitClass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_DigitClass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0003B3A8 File Offset: 0x000395A8
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x0003B3C8 File Offset: 0x000395C8
		public unsafe static string NotDigitClass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_NotDigitClass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_NotDigitClass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0003B3E0 File Offset: 0x000395E0
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x0003B40B File Offset: 0x0003960B
		public unsafe static Dictionary<string, string> s_definedCategories
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_definedCategories, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_definedCategories, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0003B420 File Offset: 0x00039620
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x0003B44B File Offset: 0x0003964B
		public unsafe static Il2CppReferenceArray<Il2CppStringArray> s_propTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_propTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStringArray>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_propTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0003B460 File Offset: 0x00039660
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x0003B48B File Offset: 0x0003968B
		public unsafe static Il2CppStructArray<RegexCharClass.LowerCaseMapping> s_lcTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RegexCharClass.NativeFieldInfoPtr_s_lcTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RegexCharClass.LowerCaseMapping>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RegexCharClass.NativeFieldInfoPtr_s_lcTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0003B4A0 File Offset: 0x000396A0
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x0003B4D4 File Offset: 0x000396D4
		public unsafe List<RegexCharClass.SingleRange> _rangelist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__rangelist);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RegexCharClass.SingleRange>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__rangelist), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0003B4FC File Offset: 0x000396FC
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0003B530 File Offset: 0x00039730
		public unsafe StringBuilder _categories
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__categories);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__categories), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0003B558 File Offset: 0x00039758
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0003B580 File Offset: 0x00039780
		public unsafe bool _canonical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__canonical);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__canonical)) = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0003B5A4 File Offset: 0x000397A4
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x0003B5CC File Offset: 0x000397CC
		public unsafe bool _negate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__negate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__negate)) = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0003B5F0 File Offset: 0x000397F0
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x0003B624 File Offset: 0x00039824
		public unsafe RegexCharClass _subtractor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__subtractor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexCharClass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexCharClass.NativeFieldInfoPtr__subtractor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeFieldInfoPtr_s_internalRegexIgnoreCase;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeFieldInfoPtr_s_space;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeFieldInfoPtr_s_notSpace;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeFieldInfoPtr_s_word;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeFieldInfoPtr_s_notWord;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeFieldInfoPtr_SpaceClass;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeFieldInfoPtr_NotSpaceClass;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeFieldInfoPtr_WordClass;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeFieldInfoPtr_NotWordClass;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeFieldInfoPtr_DigitClass;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeFieldInfoPtr_NotDigitClass;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeFieldInfoPtr_s_definedCategories;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeFieldInfoPtr_s_propTable;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeFieldInfoPtr_s_lcTable;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeFieldInfoPtr__rangelist;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeFieldInfoPtr__categories;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeFieldInfoPtr__canonical;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeFieldInfoPtr__negate;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeFieldInfoPtr__subtractor;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_List_1_SingleRange_StringBuilder_RegexCharClass_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_get_CanMerge_Public_get_Boolean_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_set_Negate_Public_set_Void_Boolean_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_AddChar_Public_Void_Char_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_AddCharClass_Public_Void_RegexCharClass_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_AddSet_Private_Void_String_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_AddSubtraction_Public_Void_RegexCharClass_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_Char_Char_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr_AddCategoryFromName_Public_Void_String_Boolean_Boolean_String_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr_AddCategory_Private_Void_String_0;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr_AddLowercase_Public_Void_CultureInfo_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr_AddLowercaseRange_Private_Void_Char_Char_CultureInfo_0;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr_AddWord_Public_Void_Boolean_Boolean_0;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeMethodInfoPtr_AddSpace_Public_Void_Boolean_Boolean_0;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_AddDigit_Public_Void_Boolean_Boolean_String_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_SingletonChar_Public_Static_Char_String_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_IsMergeable_Public_Static_Boolean_String_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_String_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr_IsSingleton_Public_Static_Boolean_String_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_IsSingletonInverse_Public_Static_Boolean_String_0;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr_IsSubtraction_Private_Static_Boolean_String_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_IsNegated_Private_Static_Boolean_String_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_IsECMAWordChar_Public_Static_Boolean_Char_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_IsWordChar_Public_Static_Boolean_Char_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_CharInClass_Public_Static_Boolean_Char_String_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_CharInClassRecursive_Private_Static_Boolean_Char_String_Int32_0;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeMethodInfoPtr_CharInClassInternal_Private_Static_Boolean_Char_String_Int32_Int32_Int32_0;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeMethodInfoPtr_CharInCategory_Private_Static_Boolean_Char_String_Int32_Int32_Int32_0;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr_CharInCategoryGroup_Private_Static_Boolean_Char_UnicodeCategory_String_byref_Int32_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_NegateCategory_Private_Static_String_String_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_RegexCharClass_String_0;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeMethodInfoPtr_ParseRecursive_Private_Static_RegexCharClass_String_Int32_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeMethodInfoPtr_RangeCount_Private_Int32_0;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr_ToStringClass_Public_String_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_GetRangeAt_Private_SingleRange_Int32_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_Canonicalize_Private_Void_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_SetFromProperty_Private_Static_String_String_Boolean_String_0;

		// Token: 0x020000EC RID: 236
		[StructLayout(2)]
		public struct LowerCaseMapping
		{
			// Token: 0x06000B51 RID: 2897 RVA: 0x0003B64C File Offset: 0x0003984C
			[CallerCount(0)]
			public unsafe LowerCaseMapping(char chMin, char chMax, int lcOp, int data)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref chMin;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chMax;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lcOp;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.LowerCaseMapping.NativeMethodInfoPtr__ctor_Internal_Void_Char_Char_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B52 RID: 2898 RVA: 0x0003B6CC File Offset: 0x000398CC
			// Note: this type is marked as 'beforefieldinit'.
			static LowerCaseMapping()
			{
				Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "LowerCaseMapping");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr);
				RegexCharClass.LowerCaseMapping.NativeFieldInfoPtr_ChMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr, "ChMin");
				RegexCharClass.LowerCaseMapping.NativeFieldInfoPtr_ChMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr, "ChMax");
				RegexCharClass.LowerCaseMapping.NativeFieldInfoPtr_LcOp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr, "LcOp");
				RegexCharClass.LowerCaseMapping.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr, "Data");
				RegexCharClass.LowerCaseMapping.NativeMethodInfoPtr__ctor_Internal_Void_Char_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr, 100664684);
			}

			// Token: 0x06000B53 RID: 2899 RVA: 0x0003B75B File Offset: 0x0003995B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RegexCharClass.LowerCaseMapping>.NativeClassPtr, ref this));
			}

			// Token: 0x040008F5 RID: 2293
			private static readonly IntPtr NativeFieldInfoPtr_ChMin;

			// Token: 0x040008F6 RID: 2294
			private static readonly IntPtr NativeFieldInfoPtr_ChMax;

			// Token: 0x040008F7 RID: 2295
			private static readonly IntPtr NativeFieldInfoPtr_LcOp;

			// Token: 0x040008F8 RID: 2296
			private static readonly IntPtr NativeFieldInfoPtr_Data;

			// Token: 0x040008F9 RID: 2297
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Char_Char_Int32_Int32_0;

			// Token: 0x040008FA RID: 2298
			[FieldOffset(0)]
			public readonly char ChMin;

			// Token: 0x040008FB RID: 2299
			[FieldOffset(2)]
			public readonly char ChMax;

			// Token: 0x040008FC RID: 2300
			[FieldOffset(4)]
			public readonly int LcOp;

			// Token: 0x040008FD RID: 2301
			[FieldOffset(8)]
			public readonly int Data;
		}

		// Token: 0x020000ED RID: 237
		public sealed class SingleRangeComparer : Object
		{
			// Token: 0x06000B54 RID: 2900 RVA: 0x0003B770 File Offset: 0x00039970
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SingleRangeComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexCharClass.SingleRangeComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.SingleRangeComparer.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B55 RID: 2901 RVA: 0x0003B7BC File Offset: 0x000399BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 572304, XrefRangeEnd = 572308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Compare(RegexCharClass.SingleRange x, RegexCharClass.SingleRange y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.SingleRangeComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_SingleRange_SingleRange_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B56 RID: 2902 RVA: 0x0003B834 File Offset: 0x00039A34
			// Note: this type is marked as 'beforefieldinit'.
			static SingleRangeComparer()
			{
				Il2CppClassPointerStore<RegexCharClass.SingleRangeComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "SingleRangeComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexCharClass.SingleRangeComparer>.NativeClassPtr);
				RegexCharClass.SingleRangeComparer.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.SingleRangeComparer>.NativeClassPtr, "Instance");
				RegexCharClass.SingleRangeComparer.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass.SingleRangeComparer>.NativeClassPtr, 100664685);
				RegexCharClass.SingleRangeComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_SingleRange_SingleRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass.SingleRangeComparer>.NativeClassPtr, 100664686);
			}

			// Token: 0x06000B57 RID: 2903 RVA: 0x0000257C File Offset: 0x0000077C
			public SingleRangeComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0003B89C File Offset: 0x00039A9C
			// (set) Token: 0x06000B59 RID: 2905 RVA: 0x0003B8C7 File Offset: 0x00039AC7
			public unsafe static RegexCharClass.SingleRangeComparer Instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RegexCharClass.SingleRangeComparer.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexCharClass.SingleRangeComparer>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RegexCharClass.SingleRangeComparer.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008FE RID: 2302
			private static readonly IntPtr NativeFieldInfoPtr_Instance;

			// Token: 0x040008FF RID: 2303
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

			// Token: 0x04000900 RID: 2304
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_SingleRange_SingleRange_0;
		}

		// Token: 0x020000EE RID: 238
		[StructLayout(2)]
		public struct SingleRange
		{
			// Token: 0x06000B5A RID: 2906 RVA: 0x0003B8DC File Offset: 0x00039ADC
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 572308, RefRangeEnd = 572314, XrefRangeStart = 572308, XrefRangeEnd = 572308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SingleRange(char first, char last)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref first;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref last;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexCharClass.SingleRange.NativeMethodInfoPtr__ctor_Internal_Void_Char_Char_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B5B RID: 2907 RVA: 0x0003B934 File Offset: 0x00039B34
			// Note: this type is marked as 'beforefieldinit'.
			static SingleRange()
			{
				Il2CppClassPointerStore<RegexCharClass.SingleRange>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RegexCharClass>.NativeClassPtr, "SingleRange");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexCharClass.SingleRange>.NativeClassPtr);
				RegexCharClass.SingleRange.NativeFieldInfoPtr_First = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.SingleRange>.NativeClassPtr, "First");
				RegexCharClass.SingleRange.NativeFieldInfoPtr_Last = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexCharClass.SingleRange>.NativeClassPtr, "Last");
				RegexCharClass.SingleRange.NativeMethodInfoPtr__ctor_Internal_Void_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexCharClass.SingleRange>.NativeClassPtr, 100664688);
			}

			// Token: 0x06000B5C RID: 2908 RVA: 0x0003B99B File Offset: 0x00039B9B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RegexCharClass.SingleRange>.NativeClassPtr, ref this));
			}

			// Token: 0x04000901 RID: 2305
			private static readonly IntPtr NativeFieldInfoPtr_First;

			// Token: 0x04000902 RID: 2306
			private static readonly IntPtr NativeFieldInfoPtr_Last;

			// Token: 0x04000903 RID: 2307
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Char_Char_0;

			// Token: 0x04000904 RID: 2308
			[FieldOffset(0)]
			public readonly char First;

			// Token: 0x04000905 RID: 2309
			[FieldOffset(2)]
			public readonly char Last;
		}
	}
}
