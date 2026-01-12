using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000666 RID: 1638
	public class DateTimeFormatInfoScanner : Object
	{
		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06004DC4 RID: 19908 RVA: 0x001A631C File Offset: 0x001A451C
		public unsafe static Dictionary<string, string> KnownWords
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1349754, RefRangeEnd = 1349755, XrefRangeStart = 1349657, XrefRangeEnd = 1349754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_get_KnownWords_Private_Static_get_Dictionary_2_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06004DC5 RID: 19909 RVA: 0x001A6364 File Offset: 0x001A4564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349755, XrefRangeEnd = 1349762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SkipWhiteSpacesAndNonLetter(string pattern, int currentIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_SkipWhiteSpacesAndNonLetter_Internal_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x001A63D0 File Offset: 0x001A45D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1349792, RefRangeEnd = 1349794, XrefRangeStart = 1349762, XrefRangeEnd = 1349792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDateWordOrPostfix(string formatPostfix, string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(formatPostfix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_AddDateWordOrPostfix_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x001A6444 File Offset: 0x001A4644
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1349819, RefRangeEnd = 1349821, XrefRangeStart = 1349794, XrefRangeEnd = 1349819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddDateWords(string pattern, int index, string formatPostfix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(formatPostfix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_AddDateWords_Internal_Int32_String_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x001A64D8 File Offset: 0x001A46D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349821, XrefRangeEnd = 1349823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ScanRepeatChar(string pattern, char ch, int index, out int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_ScanRepeatChar_Internal_Static_Int32_String_Char_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x001A656C File Offset: 0x001A476C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1349839, RefRangeEnd = 1349840, XrefRangeStart = 1349823, XrefRangeEnd = 1349839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddIgnorableSymbols(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_AddIgnorableSymbols_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x001A65C8 File Offset: 0x001A47C8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1349865, RefRangeEnd = 1349871, XrefRangeStart = 1349840, XrefRangeEnd = 1349865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanDateWord(string pattern)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pattern);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_ScanDateWord_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x001A6624 File Offset: 0x001A4824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1349899, RefRangeEnd = 1349900, XrefRangeStart = 1349871, XrefRangeEnd = 1349899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetDateWordsOfDTFI(DateTimeFormatInfo dtfi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtfi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetDateWordsOfDTFI_Internal_Il2CppStringArray_DateTimeFormatInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x001A6694 File Offset: 0x001A4894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349900, XrefRangeEnd = 1349905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique GetFormatFlagGenitiveMonth(Il2CppStringArray monthNames, Il2CppStringArray genitveMonthNames, Il2CppStringArray abbrevMonthNames, Il2CppStringArray genetiveAbbrevMonthNames)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(monthNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genitveMonthNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(abbrevMonthNames);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genetiveAbbrevMonthNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagGenitiveMonth_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x001A6734 File Offset: 0x001A4934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349905, XrefRangeEnd = 1349913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique GetFormatFlagUseSpaceInMonthNames(Il2CppStringArray monthNames, Il2CppStringArray genitveMonthNames, Il2CppStringArray abbrevMonthNames, Il2CppStringArray genetiveAbbrevMonthNames)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(monthNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genitveMonthNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(abbrevMonthNames);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genetiveAbbrevMonthNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagUseSpaceInMonthNames_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x001A67D4 File Offset: 0x001A49D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349913, XrefRangeEnd = 1349915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique GetFormatFlagUseSpaceInDayNames(Il2CppStringArray dayNames, Il2CppStringArray abbrevDayNames)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dayNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(abbrevDayNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagUseSpaceInDayNames_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x001A6844 File Offset: 0x001A4A44
		[CallerCount(0)]
		public unsafe static EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique GetFormatFlagUseHebrewCalendar(int calID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagUseHebrewCalendar_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x001A6898 File Offset: 0x001A4A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349915, XrefRangeEnd = 1349917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EqualStringArrays(Il2CppStringArray array1, Il2CppStringArray array2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_EqualStringArrays_Private_Static_Boolean_Il2CppStringArray_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x001A6908 File Offset: 0x001A4B08
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1349924, RefRangeEnd = 1349936, XrefRangeStart = 1349917, XrefRangeEnd = 1349924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ArrayElementsHaveSpace(Il2CppStringArray array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_ArrayElementsHaveSpace_Private_Static_Boolean_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x001A6960 File Offset: 0x001A4B60
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1349947, RefRangeEnd = 1349955, XrefRangeStart = 1349936, XrefRangeEnd = 1349947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ArrayElementsBeginWithDigit(Il2CppStringArray array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr_ArrayElementsBeginWithDigit_Private_Static_Boolean_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x001A69B8 File Offset: 0x001A4BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1349955, XrefRangeEnd = 1349964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTimeFormatInfoScanner()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DateTimeFormatInfoScanner.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x001A6A04 File Offset: 0x001A4C04
		// Note: this type is marked as 'beforefieldinit'.
		static DateTimeFormatInfoScanner()
		{
			Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "DateTimeFormatInfoScanner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr);
			DateTimeFormatInfoScanner.NativeFieldInfoPtr_m_dateWords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, "m_dateWords");
			DateTimeFormatInfoScanner.NativeFieldInfoPtr_s_knownWords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, "s_knownWords");
			DateTimeFormatInfoScanner.NativeFieldInfoPtr__ymdFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, "_ymdFlags");
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_get_KnownWords_Private_Static_get_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673749);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_SkipWhiteSpacesAndNonLetter_Internal_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673750);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_AddDateWordOrPostfix_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673751);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_AddDateWords_Internal_Int32_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673752);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_ScanRepeatChar_Internal_Static_Int32_String_Char_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673753);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_AddIgnorableSymbols_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673754);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_ScanDateWord_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673755);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetDateWordsOfDTFI_Internal_Il2CppStringArray_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673756);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagGenitiveMonth_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673757);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagUseSpaceInMonthNames_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673758);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagUseSpaceInDayNames_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673759);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_GetFormatFlagUseHebrewCalendar_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673760);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_EqualStringArrays_Private_Static_Boolean_Il2CppStringArray_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673761);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_ArrayElementsHaveSpace_Private_Static_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673762);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr_ArrayElementsBeginWithDigit_Private_Static_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673763);
			DateTimeFormatInfoScanner.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DateTimeFormatInfoScanner>.NativeClassPtr, 100673764);
		}

		// Token: 0x06004DD5 RID: 19925 RVA: 0x0000215C File Offset: 0x0000035C
		public DateTimeFormatInfoScanner(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06004DD6 RID: 19926 RVA: 0x001A6BB0 File Offset: 0x001A4DB0
		// (set) Token: 0x06004DD7 RID: 19927 RVA: 0x001A6BE4 File Offset: 0x001A4DE4
		public unsafe List<string> m_dateWords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfoScanner.NativeFieldInfoPtr_m_dateWords);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfoScanner.NativeFieldInfoPtr_m_dateWords), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06004DD8 RID: 19928 RVA: 0x001A6C0C File Offset: 0x001A4E0C
		// (set) Token: 0x06004DD9 RID: 19929 RVA: 0x001A6C37 File Offset: 0x001A4E37
		public unsafe static Dictionary<string, string> s_knownWords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DateTimeFormatInfoScanner.NativeFieldInfoPtr_s_knownWords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DateTimeFormatInfoScanner.NativeFieldInfoPtr_s_knownWords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06004DDA RID: 19930 RVA: 0x001A6C4C File Offset: 0x001A4E4C
		// (set) Token: 0x06004DDB RID: 19931 RVA: 0x001A6C74 File Offset: 0x001A4E74
		public unsafe DateTimeFormatInfoScanner.FoundDatePattern _ymdFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfoScanner.NativeFieldInfoPtr__ymdFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DateTimeFormatInfoScanner.NativeFieldInfoPtr__ymdFlags)) = value;
			}
		}

		// Token: 0x040041D2 RID: 16850
		private static readonly IntPtr NativeFieldInfoPtr_m_dateWords;

		// Token: 0x040041D3 RID: 16851
		private static readonly IntPtr NativeFieldInfoPtr_s_knownWords;

		// Token: 0x040041D4 RID: 16852
		private static readonly IntPtr NativeFieldInfoPtr__ymdFlags;

		// Token: 0x040041D5 RID: 16853
		private static readonly IntPtr NativeMethodInfoPtr_get_KnownWords_Private_Static_get_Dictionary_2_String_String_0;

		// Token: 0x040041D6 RID: 16854
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhiteSpacesAndNonLetter_Internal_Static_Int32_String_Int32_0;

		// Token: 0x040041D7 RID: 16855
		private static readonly IntPtr NativeMethodInfoPtr_AddDateWordOrPostfix_Internal_Void_String_String_0;

		// Token: 0x040041D8 RID: 16856
		private static readonly IntPtr NativeMethodInfoPtr_AddDateWords_Internal_Int32_String_Int32_String_0;

		// Token: 0x040041D9 RID: 16857
		private static readonly IntPtr NativeMethodInfoPtr_ScanRepeatChar_Internal_Static_Int32_String_Char_Int32_byref_Int32_0;

		// Token: 0x040041DA RID: 16858
		private static readonly IntPtr NativeMethodInfoPtr_AddIgnorableSymbols_Internal_Void_String_0;

		// Token: 0x040041DB RID: 16859
		private static readonly IntPtr NativeMethodInfoPtr_ScanDateWord_Internal_Void_String_0;

		// Token: 0x040041DC RID: 16860
		private static readonly IntPtr NativeMethodInfoPtr_GetDateWordsOfDTFI_Internal_Il2CppStringArray_DateTimeFormatInfo_0;

		// Token: 0x040041DD RID: 16861
		private static readonly IntPtr NativeMethodInfoPtr_GetFormatFlagGenitiveMonth_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_0;

		// Token: 0x040041DE RID: 16862
		private static readonly IntPtr NativeMethodInfoPtr_GetFormatFlagUseSpaceInMonthNames_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_Il2CppStringArray_0;

		// Token: 0x040041DF RID: 16863
		private static readonly IntPtr NativeMethodInfoPtr_GetFormatFlagUseSpaceInDayNames_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Il2CppStringArray_Il2CppStringArray_0;

		// Token: 0x040041E0 RID: 16864
		private static readonly IntPtr NativeMethodInfoPtr_GetFormatFlagUseHebrewCalendar_Internal_Static_EnumPrivateSealedvaNoUs8vUsUsUsUsUsUnique_Int32_0;

		// Token: 0x040041E1 RID: 16865
		private static readonly IntPtr NativeMethodInfoPtr_EqualStringArrays_Private_Static_Boolean_Il2CppStringArray_Il2CppStringArray_0;

		// Token: 0x040041E2 RID: 16866
		private static readonly IntPtr NativeMethodInfoPtr_ArrayElementsHaveSpace_Private_Static_Boolean_Il2CppStringArray_0;

		// Token: 0x040041E3 RID: 16867
		private static readonly IntPtr NativeMethodInfoPtr_ArrayElementsBeginWithDigit_Private_Static_Boolean_Il2CppStringArray_0;

		// Token: 0x040041E4 RID: 16868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000667 RID: 1639
		public enum FoundDatePattern
		{
			// Token: 0x040041E6 RID: 16870
			None,
			// Token: 0x040041E7 RID: 16871
			FoundYearPatternFlag,
			// Token: 0x040041E8 RID: 16872
			FoundMonthPatternFlag,
			// Token: 0x040041E9 RID: 16873
			FoundDayPatternFlag = 4,
			// Token: 0x040041EA RID: 16874
			FoundYMDPatternFlag = 7
		}
	}
}
