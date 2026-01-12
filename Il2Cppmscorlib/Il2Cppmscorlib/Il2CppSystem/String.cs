using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Buffers;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;

namespace Il2CppSystem
{
	// Token: 0x02000096 RID: 150
	[Serializable]
	public sealed class String : Object
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x0001F93C File Offset: 0x0001DB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192901, XrefRangeEnd = 1192903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EqualsHelper(string strA, string strB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_EqualsHelper_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001F9AC File Offset: 0x0001DBAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1192903, XrefRangeEnd = 1192905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinalHelper(string strA, int indexA, int countA, string strB, int indexB, int countB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexA;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countA;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexB;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref countB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareOrdinalHelper_Private_Static_Int32_String_Int32_Int32_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001FA68 File Offset: 0x0001DC68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1192909, RefRangeEnd = 1192910, XrefRangeStart = 1192905, XrefRangeEnd = 1192909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinalHelper(string strA, string strB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareOrdinalHelper_Private_Static_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1192911, RefRangeEnd = 1192919, XrefRangeStart = 1192910, XrefRangeEnd = 1192911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(string strA, string strB, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001FB5C File Offset: 0x0001DD5C
		[CallerCount(84)]
		[CachedScanResults(RefRangeStart = 1192925, RefRangeEnd = 1193009, XrefRangeStart = 1192919, XrefRangeEnd = 1192925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(string strA, string strB, StringComparison comparisonType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001FBE0 File Offset: 0x0001DDE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1193009, XrefRangeEnd = 1193017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(string strA, string strB, CultureInfo culture, CompareOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_CultureInfo_CompareOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001FC7C File Offset: 0x0001DE7C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1193025, RefRangeEnd = 1193049, XrefRangeStart = 1193017, XrefRangeEnd = 1193025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_Boolean_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001FD18 File Offset: 0x0001DF18
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1193082, RefRangeEnd = 1193099, XrefRangeStart = 1193049, XrefRangeEnd = 1193082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexA;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexB;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_Int32_String_Int32_Int32_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001FDD4 File Offset: 0x0001DFD4
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 1193100, RefRangeEnd = 1193143, XrefRangeStart = 1193099, XrefRangeEnd = 1193100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinal(string strA, string strB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareOrdinal_Public_Static_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001FE44 File Offset: 0x0001E044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1193143, XrefRangeEnd = 1193150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinal(ReadOnlySpan<char> strA, ReadOnlySpan<char> strB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(strA));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(strB));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareOrdinal_Internal_Static_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001FEC0 File Offset: 0x0001E0C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1193159, RefRangeEnd = 1193163, XrefRangeStart = 1193150, XrefRangeEnd = 1193159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexA;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexB;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareOrdinal_Public_Static_Int32_String_Int32_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001FF6C File Offset: 0x0001E16C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1193172, RefRangeEnd = 1193173, XrefRangeStart = 1193163, XrefRangeEnd = 1193172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001FFD4 File Offset: 0x0001E1D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1193179, RefRangeEnd = 1193181, XrefRangeStart = 1193173, XrefRangeEnd = 1193179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(string strB)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strB);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0002003C File Offset: 0x0001E23C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1193187, RefRangeEnd = 1193215, XrefRangeStart = 1193181, XrefRangeEnd = 1193187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EndsWith(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_EndsWith_Public_Boolean_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000200A4 File Offset: 0x0001E2A4
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1193238, RefRangeEnd = 1193266, XrefRangeStart = 1193215, XrefRangeEnd = 1193238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EndsWith(string value, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_EndsWith_Public_Boolean_String_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00020120 File Offset: 0x0001E320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1193266, XrefRangeEnd = 1193269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00020188 File Offset: 0x0001E388
		[CallerCount(191)]
		[CachedScanResults(RefRangeStart = 1193270, RefRangeEnd = 1193461, XrefRangeStart = 1193269, XrefRangeEnd = 1193270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000201F0 File Offset: 0x0001E3F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1193471, RefRangeEnd = 1193477, XrefRangeStart = 1193461, XrefRangeEnd = 1193471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(string value, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Equals_Public_Boolean_String_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0002026C File Offset: 0x0001E46C
		[CallerCount(6483)]
		[CachedScanResults(RefRangeStart = 1193478, RefRangeEnd = 1199961, XrefRangeStart = 1193477, XrefRangeEnd = 1193478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Equals(string a, string b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Equals_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x000202DC File Offset: 0x0001E4DC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 1199971, RefRangeEnd = 1200165, XrefRangeStart = 1199961, XrefRangeEnd = 1199971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Equals(string a, string b, StringComparison comparisonType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(b);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Equals_Public_Static_Boolean_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00020360 File Offset: 0x0001E560
		[CallerCount(6483)]
		[CachedScanResults(RefRangeStart = 1193478, RefRangeEnd = 1199961, XrefRangeStart = 1193478, XrefRangeEnd = 1199961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(string a, string b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x000203D0 File Offset: 0x0001E5D0
		[CallerCount(674)]
		[CachedScanResults(RefRangeStart = 1200166, RefRangeEnd = 1200840, XrefRangeStart = 1200165, XrefRangeEnd = 1200166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(string a, string b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00020440 File Offset: 0x0001E640
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00020490 File Offset: 0x0001E690
		[CallerCount(0)]
		public unsafe int GetLegacyNonRandomizedHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_GetLegacyNonRandomizedHashCode_Internal_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000204E0 File Offset: 0x0001E6E0
		[CallerCount(189)]
		[CachedScanResults(RefRangeStart = 1200846, RefRangeEnd = 1201035, XrefRangeStart = 1200840, XrefRangeEnd = 1200846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWith(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_StartsWith_Public_Boolean_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00020548 File Offset: 0x0001E748
		[CallerCount(69)]
		[CachedScanResults(RefRangeStart = 1201041, RefRangeEnd = 1201110, XrefRangeStart = 1201035, XrefRangeEnd = 1201041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWith(string value, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_StartsWith_Public_Boolean_String_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000205C4 File Offset: 0x0001E7C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1201111, RefRangeEnd = 1201112, XrefRangeStart = 1201110, XrefRangeEnd = 1201111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckStringComparison(StringComparison comparisonType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref comparisonType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CheckStringComparison_Internal_Static_Void_StringComparison_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0002060C File Offset: 0x0001E80C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201112, XrefRangeEnd = 1201113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(Il2CppStructArray<char> value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00020670 File Offset: 0x0001E870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201113, XrefRangeEnd = 1201117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(Il2CppStructArray<char> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000206C4 File Offset: 0x0001E8C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(Il2CppStructArray<char> value, int startIndex, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002074C File Offset: 0x0001E94C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1201121, RefRangeEnd = 1201126, XrefRangeStart = 1201117, XrefRangeEnd = 1201121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(Il2CppStructArray<char> value, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x000207C8 File Offset: 0x0001E9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(char* value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002082C File Offset: 0x0001EA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201126, XrefRangeEnd = 1201131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(char* ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_Char_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00020880 File Offset: 0x0001EA80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(char* value, int startIndex, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00020908 File Offset: 0x0001EB08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1201134, RefRangeEnd = 1201135, XrefRangeStart = 1201131, XrefRangeEnd = 1201134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(char* ptr, int startIndex, int length)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr2[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_Char_Int32_Int32_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00020984 File Offset: 0x0001EB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(sbyte* value, int startIndex, int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_ptr_SByte_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00020A0C File Offset: 0x0001EC0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1201140, RefRangeEnd = 1201142, XrefRangeStart = 1201135, XrefRangeEnd = 1201140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(sbyte* value, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_SByte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00020A88 File Offset: 0x0001EC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201142, XrefRangeEnd = 1201146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateStringForSByteConstructor(byte* pb, int numBytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateStringForSByteConstructor_Private_Static_String_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00020AF0 File Offset: 0x0001ECF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(sbyte* value, int startIndex, int length, Encoding enc)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_ptr_SByte_Int32_Int32_Encoding_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00020B90 File Offset: 0x0001ED90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1201154, RefRangeEnd = 1201155, XrefRangeStart = 1201146, XrefRangeEnd = 1201154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(sbyte* value, int startIndex, int length, Encoding enc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_SByte_Int32_Int32_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00020C24 File Offset: 0x0001EE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(char c, int count)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00020C94 File Offset: 0x0001EE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201155, XrefRangeEnd = 1201157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(char c, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00020CF8 File Offset: 0x0001EEF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201157, XrefRangeEnd = 1201158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe String(ReadOnlySpan<char> value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<string>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00020D60 File Offset: 0x0001EF60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201158, XrefRangeEnd = 1201165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Ctor(ReadOnlySpan<char> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Ctor_Private_Static_String_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00020DB8 File Offset: 0x0001EFB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1201169, RefRangeEnd = 1201170, XrefRangeStart = 1201165, XrefRangeEnd = 1201169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Create<TState>(int length, TState state, SpanAction<char, TState> action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TState).IsValueType)
			{
				TState tstate = state;
				intPtr = ((tstate is string) ? IL2CPP.ManagedStringToIl2Cpp(tstate as string) : IL2CPP.Il2CppObjectBaseToPtr(tstate as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref state;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(String.MethodInfoStoreGeneric_Create_Public_Static_String_Int32_TState_SpanAction_2_Char_TState_0<TState>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00020E74 File Offset: 0x0001F074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1201170, XrefRangeEnd = 1201171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator ReadOnlySpan<char>(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_op_Implicit_Public_Static_ReadOnlySpan_1_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00020F20 File Offset: 0x0001F120
		[CallerCount(53)]
		[CachedScanResults(RefRangeStart = 1201173, RefRangeEnd = 1201226, XrefRangeStart = 1201171, XrefRangeEnd = 1201173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Copy(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Copy_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00020F74 File Offset: 0x0001F174
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1201267, RefRangeEnd = 1201293, XrefRangeStart = 1201226, XrefRangeEnd = 1201267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(int sourceIndex, Il2CppStructArray<char> destination, int destinationIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sourceIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CopyTo_Public_Void_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00021008 File Offset: 0x0001F208
		[CallerCount(89)]
		[CachedScanResults(RefRangeStart = 1201298, RefRangeEnd = 1201387, XrefRangeStart = 1201293, XrefRangeEnd = 1201298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<char> ToCharArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToCharArray_Public_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00021060 File Offset: 0x0001F260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1201392, RefRangeEnd = 1201393, XrefRangeStart = 1201387, XrefRangeEnd = 1201392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<char> ToCharArray(int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToCharArray_Public_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000210DC File Offset: 0x0001F2DC
		[CallerCount(894)]
		[CachedScanResults(RefRangeStart = 1201393, RefRangeEnd = 1202287, XrefRangeStart = 1201393, XrefRangeEnd = 1201393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullOrEmpty(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00021134 File Offset: 0x0001F334
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1202294, RefRangeEnd = 1202306, XrefRangeStart = 1202287, XrefRangeEnd = 1202294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullOrWhiteSpace(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IsNullOrWhiteSpace_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0002118C File Offset: 0x0001F38C
		[CallerCount(271)]
		[CachedScanResults(RefRangeStart = 1202306, RefRangeEnd = 1202577, XrefRangeStart = 1202306, XrefRangeEnd = 1202306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ref char GetRawStringData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_GetRawStringData_Internal_byref_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref char>(intPtr3) : null;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000211E4 File Offset: 0x0001F3E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1202579, RefRangeEnd = 1202587, XrefRangeStart = 1202577, XrefRangeEnd = 1202579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateStringFromEncoding(byte* bytes, int byteLength, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateStringFromEncoding_Internal_Static_String_ptr_Byte_Int32_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00021264 File Offset: 0x0001F464
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1202588, RefRangeEnd = 1202592, XrefRangeStart = 1202587, XrefRangeEnd = 1202588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateFromChar(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateFromChar_Internal_Static_String_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000212B4 File Offset: 0x0001F4B4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1202593, RefRangeEnd = 1202600, XrefRangeStart = 1202592, XrefRangeEnd = 1202593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void wstrcpy(char* dmem, char* smem, int charCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dmem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(smem);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_wstrcpy_Internal_Static_Void_ptr_Char_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002132C File Offset: 0x0001F52C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00021378 File Offset: 0x0001F578
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000213DC File Offset: 0x0001F5DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202600, XrefRangeEnd = 1202604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<char> System_Collections_Generic_IEnumerable_System_Char__GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Char__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<char>>(intPtr3) : null;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00021434 File Offset: 0x0001F634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202604, XrefRangeEnd = 1202608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0002148C File Offset: 0x0001F68C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1202610, RefRangeEnd = 1202612, XrefRangeStart = 1202608, XrefRangeEnd = 1202610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int wcslen(char* ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = IL2CPP.Il2CppObjectBaseToPtr(ptr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_wcslen_Internal_Static_Int32_ptr_Char_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000214E4 File Offset: 0x0001F6E4
		[CallerCount(0)]
		public unsafe TypeCode GetTypeCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00021534 File Offset: 0x0001F734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202612, XrefRangeEnd = 1202616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_IConvertible_ToBoolean(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002159C File Offset: 0x0001F79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202616, XrefRangeEnd = 1202620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char System_IConvertible_ToChar(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00021604 File Offset: 0x0001F804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202620, XrefRangeEnd = 1202624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe sbyte System_IConvertible_ToSByte(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0002166C File Offset: 0x0001F86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202624, XrefRangeEnd = 1202628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte System_IConvertible_ToByte(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x000216D4 File Offset: 0x0001F8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202628, XrefRangeEnd = 1202632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short System_IConvertible_ToInt16(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0002173C File Offset: 0x0001F93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202632, XrefRangeEnd = 1202636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort System_IConvertible_ToUInt16(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000217A4 File Offset: 0x0001F9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202636, XrefRangeEnd = 1202640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int System_IConvertible_ToInt32(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002180C File Offset: 0x0001FA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202640, XrefRangeEnd = 1202644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint System_IConvertible_ToUInt32(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00021874 File Offset: 0x0001FA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202644, XrefRangeEnd = 1202648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long System_IConvertible_ToInt64(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000218DC File Offset: 0x0001FADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202648, XrefRangeEnd = 1202652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong System_IConvertible_ToUInt64(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00021944 File Offset: 0x0001FB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202652, XrefRangeEnd = 1202656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float System_IConvertible_ToSingle(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000219AC File Offset: 0x0001FBAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202656, XrefRangeEnd = 1202660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double System_IConvertible_ToDouble(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00021A14 File Offset: 0x0001FC14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202660, XrefRangeEnd = 1202664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal System_IConvertible_ToDecimal(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00021A7C File Offset: 0x0001FC7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202664, XrefRangeEnd = 1202668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime System_IConvertible_ToDateTime(IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00021AE4 File Offset: 0x0001FCE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202668, XrefRangeEnd = 1202672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object System_IConvertible_ToType(Type type, IFormatProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00021B6C File Offset: 0x0001FD6C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1202676, RefRangeEnd = 1202688, XrefRangeStart = 1202672, XrefRangeEnd = 1202676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Normalize(NormalizationForm normalizationForm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref normalizationForm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Normalize_Public_String_NormalizationForm_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00021BCC File Offset: 0x0001FDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202688, XrefRangeEnd = 1202696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillStringChecked(string dest, int destPos, string src)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(src);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_FillStringChecked_Private_Static_Void_String_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00021C44 File Offset: 0x0001FE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1202696, XrefRangeEnd = 1202700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Concat(Object arg0, Object arg1, Object arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Concat_Public_Static_String_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00021CC8 File Offset: 0x0001FEC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1202711, RefRangeEnd = 1202712, XrefRangeStart = 1202700, XrefRangeEnd = 1202711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Concat(Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Concat_Public_Static_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00021D30 File Offset: 0x0001FF30
		[CallerCount(2730)]
		[CachedScanResults(RefRangeStart = 1202716, RefRangeEnd = 1205446, XrefRangeStart = 1202712, XrefRangeEnd = 1202716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Concat(string str0, string str1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Concat_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00021D9C File Offset: 0x0001FF9C
		[CallerCount(1245)]
		[CachedScanResults(RefRangeStart = 1205450, RefRangeEnd = 1206695, XrefRangeStart = 1205446, XrefRangeEnd = 1205450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Concat(string str0, string str1, string str2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Concat_Public_Static_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00021E20 File Offset: 0x00020020
		[CallerCount(349)]
		[CachedScanResults(RefRangeStart = 1206700, RefRangeEnd = 1207049, XrefRangeStart = 1206695, XrefRangeEnd = 1206700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Concat(string str0, string str1, string str2, string str3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Concat_Public_Static_String_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00021EBC File Offset: 0x000200BC
		[CallerCount(387)]
		[CachedScanResults(RefRangeStart = 1207055, RefRangeEnd = 1207442, XrefRangeStart = 1207049, XrefRangeEnd = 1207055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Concat(Il2CppStringArray values = null)
		{
			if (values == null)
			{
				values = new Il2CppStringArray(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Concat_Public_Static_String_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00021F24 File Offset: 0x00020124
		[CallerCount(370)]
		[CachedScanResults(RefRangeStart = 1207450, RefRangeEnd = 1207820, XrefRangeStart = 1207442, XrefRangeEnd = 1207450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(string format, Object arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00021F90 File Offset: 0x00020190
		[CallerCount(273)]
		[CachedScanResults(RefRangeStart = 1207828, RefRangeEnd = 1208101, XrefRangeStart = 1207820, XrefRangeEnd = 1207828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(string format, Object arg0, Object arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_String_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00022014 File Offset: 0x00020214
		[CallerCount(134)]
		[CachedScanResults(RefRangeStart = 1208109, RefRangeEnd = 1208243, XrefRangeStart = 1208101, XrefRangeEnd = 1208109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(string format, Object arg0, Object arg1, Object arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_String_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000220B0 File Offset: 0x000202B0
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 1208251, RefRangeEnd = 1208364, XrefRangeStart = 1208243, XrefRangeEnd = 1208251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00022130 File Offset: 0x00020330
		[CallerCount(173)]
		[CachedScanResults(RefRangeStart = 1208372, RefRangeEnd = 1208545, XrefRangeStart = 1208364, XrefRangeEnd = 1208372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(IFormatProvider provider, string format, Object arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000221B4 File Offset: 0x000203B4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1208553, RefRangeEnd = 1208571, XrefRangeStart = 1208545, XrefRangeEnd = 1208553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(IFormatProvider provider, string format, Object arg0, Object arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00022250 File Offset: 0x00020450
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1208579, RefRangeEnd = 1208590, XrefRangeStart = 1208571, XrefRangeEnd = 1208579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(IFormatProvider provider, string format, Object arg0, Object arg1, Object arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00022304 File Offset: 0x00020504
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 1208598, RefRangeEnd = 1208627, XrefRangeStart = 1208590, XrefRangeEnd = 1208598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Format(IFormatProvider provider, string format, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0002239C File Offset: 0x0002059C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1208627, XrefRangeEnd = 1208634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatHelper(IFormatProvider provider, string format, ParamsArray args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_FormatHelper_Private_Static_String_IFormatProvider_String_ParamsArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00022424 File Offset: 0x00020624
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1208638, RefRangeEnd = 1208646, XrefRangeStart = 1208634, XrefRangeEnd = 1208638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Insert(int startIndex, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Insert_Public_String_Int32_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0002249C File Offset: 0x0002069C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1208647, RefRangeEnd = 1208648, XrefRangeStart = 1208646, XrefRangeEnd = 1208647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(char separator, Il2CppStringArray value = null)
		{
			if (value == null)
			{
				value = new Il2CppStringArray(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref separator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Join_Public_Static_String_Char_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00022518 File Offset: 0x00020718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1208648, XrefRangeEnd = 1208649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(char separator, Il2CppStringArray value, int startIndex, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref separator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Join_Public_Static_String_Char_Il2CppStringArray_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000225A4 File Offset: 0x000207A4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 1208652, RefRangeEnd = 1208674, XrefRangeStart = 1208649, XrefRangeEnd = 1208652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(string separator, Il2CppStringArray value = null)
		{
			if (value == null)
			{
				value = new Il2CppStringArray(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Join_Public_Static_String_String_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00022624 File Offset: 0x00020824
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1208680, RefRangeEnd = 1208682, XrefRangeStart = 1208674, XrefRangeEnd = 1208680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join<T>(string separator, IEnumerable<T> values)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.MethodInfoStoreGeneric_Join_Public_Static_String_String_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00022690 File Offset: 0x00020890
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1208720, RefRangeEnd = 1208730, XrefRangeStart = 1208682, XrefRangeEnd = 1208720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(string separator, IEnumerable<string> values)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Join_Public_Static_String_String_IEnumerable_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000226FC File Offset: 0x000208FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1208733, RefRangeEnd = 1208736, XrefRangeStart = 1208730, XrefRangeEnd = 1208733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(string separator, Il2CppStringArray value, int startIndex, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Join_Public_Static_String_String_Il2CppStringArray_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00022790 File Offset: 0x00020990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1208736, XrefRangeEnd = 1208773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string JoinCore<T>(char* separator, int separatorLength, IEnumerable<T> values)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.MethodInfoStoreGeneric_JoinCore_Private_Static_String_ptr_Char_Int32_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00022810 File Offset: 0x00020A10
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1208779, RefRangeEnd = 1208783, XrefRangeStart = 1208773, XrefRangeEnd = 1208779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string JoinCore(char* separator, int separatorLength, Il2CppStringArray value, int startIndex, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separatorLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_JoinCore_Private_Static_String_ptr_Char_Int32_Il2CppStringArray_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000228B4 File Offset: 0x00020AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1208785, RefRangeEnd = 1208786, XrefRangeStart = 1208783, XrefRangeEnd = 1208785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string PadLeft(int totalWidth, char paddingChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref totalWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_PadLeft_Public_String_Int32_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00022924 File Offset: 0x00020B24
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1208788, RefRangeEnd = 1208792, XrefRangeStart = 1208786, XrefRangeEnd = 1208788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string PadRight(int totalWidth, char paddingChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref totalWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_PadRight_Public_String_Int32_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00022994 File Offset: 0x00020B94
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1208796, RefRangeEnd = 1208828, XrefRangeStart = 1208792, XrefRangeEnd = 1208796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Remove(int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Remove_Public_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00022A04 File Offset: 0x00020C04
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1208845, RefRangeEnd = 1208849, XrefRangeStart = 1208828, XrefRangeEnd = 1208845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Remove(int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Remove_Public_String_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00022A64 File Offset: 0x00020C64
		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 1208851, RefRangeEnd = 1208901, XrefRangeStart = 1208849, XrefRangeEnd = 1208851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(char oldChar, char newChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Replace_Public_String_Char_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00022AD4 File Offset: 0x00020CD4
		[CallerCount(838)]
		[CachedScanResults(RefRangeStart = 1208923, RefRangeEnd = 1209761, XrefRangeStart = 1208901, XrefRangeEnd = 1208923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Replace(string oldValue, string newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(oldValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Replace_Public_String_String_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00022B50 File Offset: 0x00020D50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1209786, RefRangeEnd = 1209787, XrefRangeStart = 1209761, XrefRangeEnd = 1209786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReplaceHelper(int oldValueLength, string newValue, ReadOnlySpan<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldValueLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(indices));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ReplaceHelper_Private_String_Int32_String_ReadOnlySpan_1_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00022BE4 File Offset: 0x00020DE4
		[CallerCount(68)]
		[CachedScanResults(RefRangeStart = 1209789, RefRangeEnd = 1209857, XrefRangeStart = 1209787, XrefRangeEnd = 1209789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(char separator, StringSplitOptions options = StringSplitOptions.None)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref separator;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Char_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00022C60 File Offset: 0x00020E60
		[CallerCount(81)]
		[CachedScanResults(RefRangeStart = 1209861, RefRangeEnd = 1209942, XrefRangeStart = 1209857, XrefRangeEnd = 1209861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(Il2CppStructArray<char> separator = null)
		{
			if (separator == null)
			{
				separator = new Il2CppStructArray<char>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00022CE4 File Offset: 0x00020EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1209946, RefRangeEnd = 1209947, XrefRangeStart = 1209942, XrefRangeEnd = 1209946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(Il2CppStructArray<char> separator, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00022D64 File Offset: 0x00020F64
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1209951, RefRangeEnd = 1209956, XrefRangeStart = 1209947, XrefRangeEnd = 1209951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(Il2CppStructArray<char> separator, StringSplitOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00022DE4 File Offset: 0x00020FE4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1209975, RefRangeEnd = 1209980, XrefRangeStart = 1209956, XrefRangeEnd = 1209975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray SplitInternal(ReadOnlySpan<char> separators, int count, StringSplitOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(separators));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_ReadOnlySpan_1_Char_Int32_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00022E7C File Offset: 0x0002107C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1209983, RefRangeEnd = 1209984, XrefRangeStart = 1209980, XrefRangeEnd = 1209983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(string separator, StringSplitOptions options = StringSplitOptions.None)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00022EFC File Offset: 0x000210FC
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1209985, RefRangeEnd = 1210010, XrefRangeStart = 1209984, XrefRangeEnd = 1209985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray Split(Il2CppStringArray separator, StringSplitOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStringArray_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00022F7C File Offset: 0x0002117C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1210021, RefRangeEnd = 1210023, XrefRangeStart = 1210010, XrefRangeEnd = 1210021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray SplitInternal(string separator, Il2CppStringArray separators, int count, StringSplitOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(separators);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_String_Il2CppStringArray_Int32_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00023028 File Offset: 0x00021228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1210023, XrefRangeEnd = 1210051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray SplitInternal(string separator, int count, StringSplitOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_String_Int32_StringSplitOptions_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000230BC File Offset: 0x000212BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1210066, RefRangeEnd = 1210068, XrefRangeStart = 1210051, XrefRangeEnd = 1210066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray SplitKeepEmptyEntries(ReadOnlySpan<int> sepList, ReadOnlySpan<int> lengthList, int defaultLength, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sepList));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lengthList));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_SplitKeepEmptyEntries_Private_Il2CppStringArray_ReadOnlySpan_1_Int32_ReadOnlySpan_1_Int32_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00023174 File Offset: 0x00021374
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1210090, RefRangeEnd = 1210092, XrefRangeStart = 1210068, XrefRangeEnd = 1210090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray SplitOmitEmptyEntries(ReadOnlySpan<int> sepList, ReadOnlySpan<int> lengthList, int defaultLength, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sepList));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lengthList));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultLength;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_SplitOmitEmptyEntries_Private_Il2CppStringArray_ReadOnlySpan_1_Int32_ReadOnlySpan_1_Int32_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0002322C File Offset: 0x0002142C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1210119, RefRangeEnd = 1210120, XrefRangeStart = 1210092, XrefRangeEnd = 1210119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeSeparatorList(ReadOnlySpan<char> separators, ref ValueListBuilder<int> sepListBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(separators));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(sepListBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_MakeSeparatorList_Private_Void_ReadOnlySpan_1_Char_byref_ValueListBuilder_1_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000232A4 File Offset: 0x000214A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1210120, XrefRangeEnd = 1210131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeSeparatorList(string separator, ref ValueListBuilder<int> sepListBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(separator);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(sepListBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_MakeSeparatorList_Private_Void_String_byref_ValueListBuilder_1_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00023318 File Offset: 0x00021518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1210131, XrefRangeEnd = 1210145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeSeparatorList(Il2CppStringArray separators, ref ValueListBuilder<int> sepListBuilder, ref ValueListBuilder<int> lengthListBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(separators);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(sepListBuilder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lengthListBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_MakeSeparatorList_Private_Void_Il2CppStringArray_byref_ValueListBuilder_1_Int32_byref_ValueListBuilder_1_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000233A4 File Offset: 0x000215A4
		[CallerCount(140)]
		[CachedScanResults(RefRangeStart = 1210146, RefRangeEnd = 1210286, XrefRangeStart = 1210145, XrefRangeEnd = 1210146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Substring(int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Substring_Public_String_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00023404 File Offset: 0x00021604
		[CallerCount(408)]
		[CachedScanResults(RefRangeStart = 1210287, RefRangeEnd = 1210695, XrefRangeStart = 1210286, XrefRangeEnd = 1210287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Substring(int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Substring_Public_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00023474 File Offset: 0x00021674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1210695, XrefRangeEnd = 1210697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string InternalSubString(int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_InternalSubString_Private_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000234E4 File Offset: 0x000216E4
		[CallerCount(472)]
		[CachedScanResults(RefRangeStart = 1210702, RefRangeEnd = 1211174, XrefRangeStart = 1210697, XrefRangeEnd = 1210702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToLower()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToLower_Public_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00023530 File Offset: 0x00021730
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1211182, RefRangeEnd = 1211209, XrefRangeStart = 1211174, XrefRangeEnd = 1211182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToLower(CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToLower_Public_String_CultureInfo_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00023594 File Offset: 0x00021794
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 1211214, RefRangeEnd = 1211257, XrefRangeStart = 1211209, XrefRangeEnd = 1211214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToLowerInvariant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToLowerInvariant_Public_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x000235E0 File Offset: 0x000217E0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1211262, RefRangeEnd = 1211267, XrefRangeStart = 1211257, XrefRangeEnd = 1211262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToUpper()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToUpper_Public_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0002362C File Offset: 0x0002182C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1211275, RefRangeEnd = 1211285, XrefRangeStart = 1211267, XrefRangeEnd = 1211275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToUpper(CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToUpper_Public_String_CultureInfo_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00023690 File Offset: 0x00021890
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1211290, RefRangeEnd = 1211298, XrefRangeStart = 1211285, XrefRangeEnd = 1211290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToUpperInvariant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ToUpperInvariant_Public_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000236DC File Offset: 0x000218DC
		[CallerCount(114)]
		[CachedScanResults(RefRangeStart = 1211299, RefRangeEnd = 1211413, XrefRangeStart = 1211298, XrefRangeEnd = 1211299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Trim()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Trim_Public_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00023728 File Offset: 0x00021928
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1211414, RefRangeEnd = 1211416, XrefRangeStart = 1211413, XrefRangeEnd = 1211414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Trim(char trimChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trimChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Trim_Public_String_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00023788 File Offset: 0x00021988
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1211417, RefRangeEnd = 1211438, XrefRangeStart = 1211416, XrefRangeEnd = 1211417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Trim(Il2CppStructArray<char> trimChars = null)
		{
			if (trimChars == null)
			{
				trimChars = new Il2CppStructArray<char>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trimChars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Trim_Public_String_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00023800 File Offset: 0x00021A00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1211439, RefRangeEnd = 1211445, XrefRangeStart = 1211438, XrefRangeEnd = 1211439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimStart(char trimChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trimChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimStart_Public_String_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00023860 File Offset: 0x00021A60
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1211446, RefRangeEnd = 1211450, XrefRangeStart = 1211445, XrefRangeEnd = 1211446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimStart(Il2CppStructArray<char> trimChars = null)
		{
			if (trimChars == null)
			{
				trimChars = new Il2CppStructArray<char>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trimChars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimStart_Public_String_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000238D8 File Offset: 0x00021AD8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1211451, RefRangeEnd = 1211458, XrefRangeStart = 1211450, XrefRangeEnd = 1211451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimEnd_Public_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00023924 File Offset: 0x00021B24
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1211459, RefRangeEnd = 1211470, XrefRangeStart = 1211458, XrefRangeEnd = 1211459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimEnd(char trimChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trimChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimEnd_Public_String_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00023984 File Offset: 0x00021B84
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1211471, RefRangeEnd = 1211482, XrefRangeStart = 1211470, XrefRangeEnd = 1211471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimEnd(Il2CppStructArray<char> trimChars = null)
		{
			if (trimChars == null)
			{
				trimChars = new Il2CppStructArray<char>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trimChars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimEnd_Public_String_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x000239FC File Offset: 0x00021BFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1211492, RefRangeEnd = 1211494, XrefRangeStart = 1211482, XrefRangeEnd = 1211492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimWhiteSpaceHelper(String.TrimType trimType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trimType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimWhiteSpaceHelper_Private_String_TrimType_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00023A5C File Offset: 0x00021C5C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1211497, RefRangeEnd = 1211503, XrefRangeStart = 1211494, XrefRangeEnd = 1211497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TrimHelper(char* trimChars, int trimCharsLength, String.TrimType trimType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trimChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trimCharsLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trimType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_TrimHelper_Private_String_ptr_Char_Int32_TrimType_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00023AE4 File Offset: 0x00021CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1211503, XrefRangeEnd = 1211504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateTrimmedString(int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateTrimmedString_Private_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00023B54 File Offset: 0x00021D54
		[CallerCount(479)]
		[CachedScanResults(RefRangeStart = 1211510, RefRangeEnd = 1211989, XrefRangeStart = 1211504, XrefRangeEnd = 1211510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_Contains_Public_Boolean_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00023BBC File Offset: 0x00021DBC
		[CallerCount(152)]
		[CachedScanResults(RefRangeStart = 1211990, RefRangeEnd = 1212142, XrefRangeStart = 1211989, XrefRangeEnd = 1211990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00023C20 File Offset: 0x00021E20
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 1212143, RefRangeEnd = 1212166, XrefRangeStart = 1212142, XrefRangeEnd = 1212143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(char value, int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00023C98 File Offset: 0x00021E98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1212167, RefRangeEnd = 1212170, XrefRangeStart = 1212166, XrefRangeEnd = 1212167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(char value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00023D20 File Offset: 0x00021F20
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 1212171, RefRangeEnd = 1212208, XrefRangeStart = 1212170, XrefRangeEnd = 1212171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfAny(Il2CppStructArray<char> anyOf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00023D88 File Offset: 0x00021F88
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1212209, RefRangeEnd = 1212214, XrefRangeStart = 1212208, XrefRangeEnd = 1212209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfAny(Il2CppStructArray<char> anyOf, int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00023E04 File Offset: 0x00022004
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1212222, RefRangeEnd = 1212226, XrefRangeStart = 1212214, XrefRangeEnd = 1212222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfAny(Il2CppStructArray<char> anyOf, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00023E94 File Offset: 0x00022094
		[CallerCount(0)]
		public unsafe int IndexOfAny(char value1, char value2, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfAny_Private_Int32_Char_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00023F30 File Offset: 0x00022130
		[CallerCount(0)]
		public unsafe int IndexOfAny(char value1, char value2, char value3, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfAny_Private_Int32_Char_Char_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00023FE0 File Offset: 0x000221E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212226, XrefRangeEnd = 1212231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfCharArray(Il2CppStructArray<char> anyOf, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfCharArray_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00024070 File Offset: 0x00022270
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1212233, RefRangeEnd = 1212237, XrefRangeStart = 1212231, XrefRangeEnd = 1212233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeProbabilisticMap(uint* charMap, ReadOnlySpan<char> anyOf)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(charMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(anyOf));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_InitializeProbabilisticMap_Private_Static_Void_ptr_UInt32_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000240D8 File Offset: 0x000222D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212237, XrefRangeEnd = 1212238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ArrayContains(char searchChar, Il2CppStructArray<char> anyOf)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref searchChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_ArrayContains_Private_Static_Boolean_Char_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00024144 File Offset: 0x00022344
		[CallerCount(0)]
		public unsafe static bool IsCharBitSet(uint* charMap, byte value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(charMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IsCharBitSet_Private_Static_Boolean_ptr_UInt32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000241B0 File Offset: 0x000223B0
		[CallerCount(0)]
		public unsafe static void SetCharBit(uint* charMap, byte value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(charMap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_SetCharBit_Private_Static_Void_ptr_UInt32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00024210 File Offset: 0x00022410
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 1212239, RefRangeEnd = 1212309, XrefRangeStart = 1212238, XrefRangeEnd = 1212239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00024278 File Offset: 0x00022478
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1212310, RefRangeEnd = 1212317, XrefRangeStart = 1212309, XrefRangeEnd = 1212310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string value, int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x000242F4 File Offset: 0x000224F4
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1212318, RefRangeEnd = 1212350, XrefRangeStart = 1212317, XrefRangeEnd = 1212318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string value, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00024370 File Offset: 0x00022570
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1212351, RefRangeEnd = 1212354, XrefRangeStart = 1212350, XrefRangeEnd = 1212351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string value, int startIndex, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00024400 File Offset: 0x00022600
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1212360, RefRangeEnd = 1212364, XrefRangeStart = 1212354, XrefRangeEnd = 1212360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_Int32_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000244A0 File Offset: 0x000226A0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1212365, RefRangeEnd = 1212393, XrefRangeStart = 1212364, XrefRangeEnd = 1212365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00024504 File Offset: 0x00022704
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1212394, RefRangeEnd = 1212401, XrefRangeStart = 1212393, XrefRangeEnd = 1212394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(char value, int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0002457C File Offset: 0x0002277C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1212402, RefRangeEnd = 1212404, XrefRangeStart = 1212401, XrefRangeEnd = 1212402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(char value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00024604 File Offset: 0x00022804
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1212405, RefRangeEnd = 1212412, XrefRangeStart = 1212404, XrefRangeEnd = 1212405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfAny(Il2CppStructArray<char> anyOf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0002466C File Offset: 0x0002286C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1212413, RefRangeEnd = 1212416, XrefRangeStart = 1212412, XrefRangeEnd = 1212413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfAny(Il2CppStructArray<char> anyOf, int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000246E8 File Offset: 0x000228E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1212417, RefRangeEnd = 1212419, XrefRangeStart = 1212416, XrefRangeEnd = 1212417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfAny(Il2CppStructArray<char> anyOf, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00024778 File Offset: 0x00022978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212419, XrefRangeEnd = 1212424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfCharArray(Il2CppStructArray<char> anyOf, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anyOf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOfCharArray_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00024808 File Offset: 0x00022A08
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1212425, RefRangeEnd = 1212441, XrefRangeStart = 1212424, XrefRangeEnd = 1212425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00024870 File Offset: 0x00022A70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1212442, RefRangeEnd = 1212445, XrefRangeStart = 1212441, XrefRangeEnd = 1212442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(string value, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000248EC File Offset: 0x00022AEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1212447, RefRangeEnd = 1212449, XrefRangeStart = 1212445, XrefRangeEnd = 1212447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparisonType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_Int32_Int32_StringComparison_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0002498C File Offset: 0x00022B8C
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000249DC File Offset: 0x00022BDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1212451, RefRangeEnd = 1212452, XrefRangeStart = 1212449, XrefRangeEnd = 1212451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfUnchecked(string value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfUnchecked_Internal_Int32_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00024A6C File Offset: 0x00022C6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1212458, RefRangeEnd = 1212460, XrefRangeStart = 1212452, XrefRangeEnd = 1212458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfUncheckedIgnoreCase(string value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_IndexOfUncheckedIgnoreCase_Internal_Int32_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00024AFC File Offset: 0x00022CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1212461, RefRangeEnd = 1212462, XrefRangeStart = 1212460, XrefRangeEnd = 1212461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfUnchecked(string value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOfUnchecked_Internal_Int32_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00024B8C File Offset: 0x00022D8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1212467, RefRangeEnd = 1212469, XrefRangeStart = 1212462, XrefRangeEnd = 1212467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfUncheckedIgnoreCase(string value, int startIndex, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_LastIndexOfUncheckedIgnoreCase_Internal_Int32_String_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00024C1C File Offset: 0x00022E1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1212469, RefRangeEnd = 1212471, XrefRangeStart = 1212469, XrefRangeEnd = 1212469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWithOrdinalUnchecked(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_StartsWithOrdinalUnchecked_Internal_Boolean_String_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00024C84 File Offset: 0x00022E84
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1212472, RefRangeEnd = 1212490, XrefRangeStart = 1212471, XrefRangeEnd = 1212472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FastAllocateString(int length)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_FastAllocateString_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00024CD4 File Offset: 0x00022ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212490, XrefRangeEnd = 1212491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void memset(byte* dest, int val, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_memset_Private_Static_Void_ptr_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00024D44 File Offset: 0x00022F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212491, XrefRangeEnd = 1212492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void memcpy(byte* dest, byte* src, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_memcpy_Private_Static_Void_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00024DBC File Offset: 0x00022FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212492, XrefRangeEnd = 1212494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void bzero(byte* dest, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_bzero_Internal_Static_Void_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00024E1C File Offset: 0x0002301C
		[CallerCount(0)]
		public unsafe static void bzero_aligned_1(byte* dest, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_bzero_aligned_1_Internal_Static_Void_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00024E7C File Offset: 0x0002307C
		[CallerCount(0)]
		public unsafe static void bzero_aligned_2(byte* dest, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_bzero_aligned_2_Internal_Static_Void_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00024EDC File Offset: 0x000230DC
		[CallerCount(0)]
		public unsafe static void bzero_aligned_4(byte* dest, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_bzero_aligned_4_Internal_Static_Void_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00024F3C File Offset: 0x0002313C
		[CallerCount(0)]
		public unsafe static void bzero_aligned_8(byte* dest, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_bzero_aligned_8_Internal_Static_Void_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00024F9C File Offset: 0x0002319C
		[CallerCount(0)]
		public unsafe static void memcpy_aligned_1(byte* dest, byte* src, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_memcpy_aligned_1_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00025014 File Offset: 0x00023214
		[CallerCount(0)]
		public unsafe static void memcpy_aligned_2(byte* dest, byte* src, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_memcpy_aligned_2_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0002508C File Offset: 0x0002328C
		[CallerCount(0)]
		public unsafe static void memcpy_aligned_4(byte* dest, byte* src, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_memcpy_aligned_4_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00025104 File Offset: 0x00023304
		[CallerCount(0)]
		public unsafe static void memcpy_aligned_8(byte* dest, byte* src, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_memcpy_aligned_8_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0002517C File Offset: 0x0002337C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1212494, XrefRangeEnd = 1212495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(sbyte* value, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_ptr_SByte_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00025204 File Offset: 0x00023404
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1212500, RefRangeEnd = 1212505, XrefRangeStart = 1212495, XrefRangeEnd = 1212500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(char* value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_ptr_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00025268 File Offset: 0x00023468
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1212506, RefRangeEnd = 1212520, XrefRangeStart = 1212505, XrefRangeEnd = 1212506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(char* value, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_ptr_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x000252F0 File Offset: 0x000234F0
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 1212521, RefRangeEnd = 1212591, XrefRangeStart = 1212520, XrefRangeEnd = 1212521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(Il2CppStructArray<char> val, int startIndex, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(val);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00025378 File Offset: 0x00023578
		[CallerCount(108)]
		[CachedScanResults(RefRangeStart = 1212594, RefRangeEnd = 1212702, XrefRangeStart = 1212591, XrefRangeEnd = 1212594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(Il2CppStructArray<char> val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_Il2CppStructArray_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000253DC File Offset: 0x000235DC
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1212704, RefRangeEnd = 1212719, XrefRangeStart = 1212702, XrefRangeEnd = 1212704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(char c, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0002544C File Offset: 0x0002364C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1212720, RefRangeEnd = 1212723, XrefRangeStart = 1212719, XrefRangeEnd = 1212720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(sbyte* value, int startIndex, int length, Encoding enc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_ptr_SByte_Int32_Int32_Encoding_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x000254EC File Offset: 0x000236EC
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1212730, RefRangeEnd = 1212756, XrefRangeStart = 1212723, XrefRangeEnd = 1212730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateString(ReadOnlySpan<char> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_CreateString_Private_String_ReadOnlySpan_1_Char_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000142 RID: 322
		[IndexerName("Chars")]
		public unsafe char this[int index]
		{
			[CallerCount(1547)]
			[CachedScanResults(RefRangeStart = 1212757, RefRangeEnd = 1214304, XrefRangeStart = 1212756, XrefRangeEnd = 1212757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(String.NativeMethodInfoPtr_get_Chars_Public_get_Char_Int32_0, IL2CPP.ManagedStringToIl2Cpp(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000255B6 File Offset: 0x000237B6
		public static string Concat(params Object[] args)
		{
			return String.Concat(new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000255C6 File Offset: 0x000237C6
		public static string Concat(params string[] values)
		{
			return String.Concat(new Il2CppStringArray(values));
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x000255D6 File Offset: 0x000237D6
		public static string Format(string format, params Object[] args)
		{
			return String.Format(format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000255EA File Offset: 0x000237EA
		public static string Format(IFormatProvider provider, string format, params Object[] args)
		{
			return String.Format(provider, format, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00025602 File Offset: 0x00023802
		public static string Join(char separator, params string[] value)
		{
			return String.Join(separator, new Il2CppStringArray(value));
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00025616 File Offset: 0x00023816
		public static string Join(string separator, params string[] value)
		{
			return String.Join(separator, new Il2CppStringArray(value));
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0002562A File Offset: 0x0002382A
		public Il2CppStringArray Split(params char[] separator)
		{
			return this.Split(new Il2CppStructArray<char>(separator));
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0002563B File Offset: 0x0002383B
		public string Trim(params char[] trimChars)
		{
			return this.Trim(new Il2CppStructArray<char>(trimChars));
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0002564C File Offset: 0x0002384C
		public string TrimStart(params char[] trimChars)
		{
			return this.TrimStart(new Il2CppStructArray<char>(trimChars));
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0002565D File Offset: 0x0002385D
		public string TrimEnd(params char[] trimChars)
		{
			return this.TrimEnd(new Il2CppStructArray<char>(trimChars));
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00025670 File Offset: 0x00023870
		// Note: this type is marked as 'beforefieldinit'.
		static String()
		{
			Il2CppClassPointerStore<string>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "String");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<string>.NativeClassPtr);
			String.NativeFieldInfoPtr_StackallocIntBufferSizeLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "StackallocIntBufferSizeLimit");
			String.NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "PROBABILISTICMAP_BLOCK_INDEX_MASK");
			String.NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_SHIFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "PROBABILISTICMAP_BLOCK_INDEX_SHIFT");
			String.NativeFieldInfoPtr_PROBABILISTICMAP_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "PROBABILISTICMAP_SIZE");
			String.NativeFieldInfoPtr__stringLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "_stringLength");
			String.NativeFieldInfoPtr__firstChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "_firstChar");
			String.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<string>.NativeClassPtr, "Empty");
			String.NativeMethodInfoPtr_EqualsHelper_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663964);
			String.NativeMethodInfoPtr_CompareOrdinalHelper_Private_Static_Int32_String_Int32_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663965);
			String.NativeMethodInfoPtr_CompareOrdinalHelper_Private_Static_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663966);
			String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663967);
			String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663968);
			String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_CultureInfo_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663969);
			String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_Boolean_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663970);
			String.NativeMethodInfoPtr_Compare_Public_Static_Int32_String_Int32_String_Int32_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663971);
			String.NativeMethodInfoPtr_CompareOrdinal_Public_Static_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663972);
			String.NativeMethodInfoPtr_CompareOrdinal_Internal_Static_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663973);
			String.NativeMethodInfoPtr_CompareOrdinal_Public_Static_Int32_String_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663974);
			String.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663975);
			String.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663976);
			String.NativeMethodInfoPtr_EndsWith_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663977);
			String.NativeMethodInfoPtr_EndsWith_Public_Boolean_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663978);
			String.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663979);
			String.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663980);
			String.NativeMethodInfoPtr_Equals_Public_Boolean_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663981);
			String.NativeMethodInfoPtr_Equals_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663982);
			String.NativeMethodInfoPtr_Equals_Public_Static_Boolean_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663983);
			String.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663984);
			String.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663985);
			String.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663986);
			String.NativeMethodInfoPtr_GetLegacyNonRandomizedHashCode_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663987);
			String.NativeMethodInfoPtr_StartsWith_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663988);
			String.NativeMethodInfoPtr_StartsWith_Public_Boolean_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663989);
			String.NativeMethodInfoPtr_CheckStringComparison_Internal_Static_Void_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663990);
			String.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663991);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663992);
			String.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663993);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663994);
			String.NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663995);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663996);
			String.NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663997);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663998);
			String.NativeMethodInfoPtr__ctor_Public_Void_ptr_SByte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100663999);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_SByte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664000);
			String.NativeMethodInfoPtr_CreateStringForSByteConstructor_Private_Static_String_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664001);
			String.NativeMethodInfoPtr__ctor_Public_Void_ptr_SByte_Int32_Int32_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664002);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_SByte_Int32_Int32_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664003);
			String.NativeMethodInfoPtr__ctor_Public_Void_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664004);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664005);
			String.NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664006);
			String.NativeMethodInfoPtr_Ctor_Private_Static_String_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664007);
			String.NativeMethodInfoPtr_Create_Public_Static_String_Int32_TState_SpanAction_2_Char_TState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664008);
			String.NativeMethodInfoPtr_op_Implicit_Public_Static_ReadOnlySpan_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664009);
			String.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664010);
			String.NativeMethodInfoPtr_Copy_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664011);
			String.NativeMethodInfoPtr_CopyTo_Public_Void_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664012);
			String.NativeMethodInfoPtr_ToCharArray_Public_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664013);
			String.NativeMethodInfoPtr_ToCharArray_Public_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664014);
			String.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664015);
			String.NativeMethodInfoPtr_IsNullOrWhiteSpace_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664016);
			String.NativeMethodInfoPtr_GetRawStringData_Internal_byref_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664017);
			String.NativeMethodInfoPtr_CreateStringFromEncoding_Internal_Static_String_ptr_Byte_Int32_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664018);
			String.NativeMethodInfoPtr_CreateFromChar_Internal_Static_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664019);
			String.NativeMethodInfoPtr_wstrcpy_Internal_Static_Void_ptr_Char_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664020);
			String.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664021);
			String.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664022);
			String.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Char__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664023);
			String.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664024);
			String.NativeMethodInfoPtr_wcslen_Internal_Static_Int32_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664025);
			String.NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664026);
			String.NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664027);
			String.NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664028);
			String.NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664029);
			String.NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664030);
			String.NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664031);
			String.NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664032);
			String.NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664033);
			String.NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664034);
			String.NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664035);
			String.NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664036);
			String.NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664037);
			String.NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664038);
			String.NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664039);
			String.NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664040);
			String.NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664041);
			String.NativeMethodInfoPtr_Normalize_Public_String_NormalizationForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664042);
			String.NativeMethodInfoPtr_FillStringChecked_Private_Static_Void_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664043);
			String.NativeMethodInfoPtr_Concat_Public_Static_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664044);
			String.NativeMethodInfoPtr_Concat_Public_Static_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664045);
			String.NativeMethodInfoPtr_Concat_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664046);
			String.NativeMethodInfoPtr_Concat_Public_Static_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664047);
			String.NativeMethodInfoPtr_Concat_Public_Static_String_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664048);
			String.NativeMethodInfoPtr_Concat_Public_Static_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664049);
			String.NativeMethodInfoPtr_Format_Public_Static_String_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664050);
			String.NativeMethodInfoPtr_Format_Public_Static_String_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664051);
			String.NativeMethodInfoPtr_Format_Public_Static_String_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664052);
			String.NativeMethodInfoPtr_Format_Public_Static_String_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664053);
			String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664054);
			String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664055);
			String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664056);
			String.NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664057);
			String.NativeMethodInfoPtr_FormatHelper_Private_Static_String_IFormatProvider_String_ParamsArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664058);
			String.NativeMethodInfoPtr_Insert_Public_String_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664059);
			String.NativeMethodInfoPtr_Join_Public_Static_String_Char_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664060);
			String.NativeMethodInfoPtr_Join_Public_Static_String_Char_Il2CppStringArray_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664061);
			String.NativeMethodInfoPtr_Join_Public_Static_String_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664062);
			String.NativeMethodInfoPtr_Join_Public_Static_String_String_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664063);
			String.NativeMethodInfoPtr_Join_Public_Static_String_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664064);
			String.NativeMethodInfoPtr_Join_Public_Static_String_String_Il2CppStringArray_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664065);
			String.NativeMethodInfoPtr_JoinCore_Private_Static_String_ptr_Char_Int32_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664066);
			String.NativeMethodInfoPtr_JoinCore_Private_Static_String_ptr_Char_Int32_Il2CppStringArray_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664067);
			String.NativeMethodInfoPtr_PadLeft_Public_String_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664068);
			String.NativeMethodInfoPtr_PadRight_Public_String_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664069);
			String.NativeMethodInfoPtr_Remove_Public_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664070);
			String.NativeMethodInfoPtr_Remove_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664071);
			String.NativeMethodInfoPtr_Replace_Public_String_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664072);
			String.NativeMethodInfoPtr_Replace_Public_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664073);
			String.NativeMethodInfoPtr_ReplaceHelper_Private_String_Int32_String_ReadOnlySpan_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664074);
			String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Char_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664075);
			String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664076);
			String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664077);
			String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664078);
			String.NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_ReadOnlySpan_1_Char_Int32_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664079);
			String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664080);
			String.NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStringArray_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664081);
			String.NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_String_Il2CppStringArray_Int32_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664082);
			String.NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_String_Int32_StringSplitOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664083);
			String.NativeMethodInfoPtr_SplitKeepEmptyEntries_Private_Il2CppStringArray_ReadOnlySpan_1_Int32_ReadOnlySpan_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664084);
			String.NativeMethodInfoPtr_SplitOmitEmptyEntries_Private_Il2CppStringArray_ReadOnlySpan_1_Int32_ReadOnlySpan_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664085);
			String.NativeMethodInfoPtr_MakeSeparatorList_Private_Void_ReadOnlySpan_1_Char_byref_ValueListBuilder_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664086);
			String.NativeMethodInfoPtr_MakeSeparatorList_Private_Void_String_byref_ValueListBuilder_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664087);
			String.NativeMethodInfoPtr_MakeSeparatorList_Private_Void_Il2CppStringArray_byref_ValueListBuilder_1_Int32_byref_ValueListBuilder_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664088);
			String.NativeMethodInfoPtr_Substring_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664089);
			String.NativeMethodInfoPtr_Substring_Public_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664090);
			String.NativeMethodInfoPtr_InternalSubString_Private_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664091);
			String.NativeMethodInfoPtr_ToLower_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664092);
			String.NativeMethodInfoPtr_ToLower_Public_String_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664093);
			String.NativeMethodInfoPtr_ToLowerInvariant_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664094);
			String.NativeMethodInfoPtr_ToUpper_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664095);
			String.NativeMethodInfoPtr_ToUpper_Public_String_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664096);
			String.NativeMethodInfoPtr_ToUpperInvariant_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664097);
			String.NativeMethodInfoPtr_Trim_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664098);
			String.NativeMethodInfoPtr_Trim_Public_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664099);
			String.NativeMethodInfoPtr_Trim_Public_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664100);
			String.NativeMethodInfoPtr_TrimStart_Public_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664101);
			String.NativeMethodInfoPtr_TrimStart_Public_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664102);
			String.NativeMethodInfoPtr_TrimEnd_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664103);
			String.NativeMethodInfoPtr_TrimEnd_Public_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664104);
			String.NativeMethodInfoPtr_TrimEnd_Public_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664105);
			String.NativeMethodInfoPtr_TrimWhiteSpaceHelper_Private_String_TrimType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664106);
			String.NativeMethodInfoPtr_TrimHelper_Private_String_ptr_Char_Int32_TrimType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664107);
			String.NativeMethodInfoPtr_CreateTrimmedString_Private_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664108);
			String.NativeMethodInfoPtr_Contains_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664109);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664110);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664111);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664112);
			String.NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664113);
			String.NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664114);
			String.NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664115);
			String.NativeMethodInfoPtr_IndexOfAny_Private_Int32_Char_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664116);
			String.NativeMethodInfoPtr_IndexOfAny_Private_Int32_Char_Char_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664117);
			String.NativeMethodInfoPtr_IndexOfCharArray_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664118);
			String.NativeMethodInfoPtr_InitializeProbabilisticMap_Private_Static_Void_ptr_UInt32_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664119);
			String.NativeMethodInfoPtr_ArrayContains_Private_Static_Boolean_Char_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664120);
			String.NativeMethodInfoPtr_IsCharBitSet_Private_Static_Boolean_ptr_UInt32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664121);
			String.NativeMethodInfoPtr_SetCharBit_Private_Static_Void_ptr_UInt32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664122);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664123);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664124);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664125);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664126);
			String.NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664127);
			String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664128);
			String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664129);
			String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664130);
			String.NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664131);
			String.NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664132);
			String.NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664133);
			String.NativeMethodInfoPtr_LastIndexOfCharArray_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664134);
			String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664135);
			String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664136);
			String.NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_Int32_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664137);
			String.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664138);
			String.NativeMethodInfoPtr_IndexOfUnchecked_Internal_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664139);
			String.NativeMethodInfoPtr_IndexOfUncheckedIgnoreCase_Internal_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664140);
			String.NativeMethodInfoPtr_LastIndexOfUnchecked_Internal_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664141);
			String.NativeMethodInfoPtr_LastIndexOfUncheckedIgnoreCase_Internal_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664142);
			String.NativeMethodInfoPtr_StartsWithOrdinalUnchecked_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664143);
			String.NativeMethodInfoPtr_FastAllocateString_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664144);
			String.NativeMethodInfoPtr_memset_Private_Static_Void_ptr_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664145);
			String.NativeMethodInfoPtr_memcpy_Private_Static_Void_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664146);
			String.NativeMethodInfoPtr_bzero_Internal_Static_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664147);
			String.NativeMethodInfoPtr_bzero_aligned_1_Internal_Static_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664148);
			String.NativeMethodInfoPtr_bzero_aligned_2_Internal_Static_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664149);
			String.NativeMethodInfoPtr_bzero_aligned_4_Internal_Static_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664150);
			String.NativeMethodInfoPtr_bzero_aligned_8_Internal_Static_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664151);
			String.NativeMethodInfoPtr_memcpy_aligned_1_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664152);
			String.NativeMethodInfoPtr_memcpy_aligned_2_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664153);
			String.NativeMethodInfoPtr_memcpy_aligned_4_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664154);
			String.NativeMethodInfoPtr_memcpy_aligned_8_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664155);
			String.NativeMethodInfoPtr_CreateString_Private_String_ptr_SByte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664156);
			String.NativeMethodInfoPtr_CreateString_Private_String_ptr_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664157);
			String.NativeMethodInfoPtr_CreateString_Private_String_ptr_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664158);
			String.NativeMethodInfoPtr_CreateString_Private_String_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664159);
			String.NativeMethodInfoPtr_CreateString_Private_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664160);
			String.NativeMethodInfoPtr_CreateString_Private_String_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664161);
			String.NativeMethodInfoPtr_CreateString_Private_String_ptr_SByte_Int32_Int32_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664162);
			String.NativeMethodInfoPtr_CreateString_Private_String_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664163);
			String.NativeMethodInfoPtr_get_Chars_Public_get_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<string>.NativeClassPtr, 100664164);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0000215C File Offset: 0x0000035C
		public String(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x000266E0 File Offset: 0x000248E0
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x000266FE File Offset: 0x000248FE
		public unsafe static int StackallocIntBufferSizeLimit
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(String.NativeFieldInfoPtr_StackallocIntBufferSizeLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(String.NativeFieldInfoPtr_StackallocIntBufferSizeLimit, (void*)(&value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00026710 File Offset: 0x00024910
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0002672E File Offset: 0x0002492E
		public unsafe static int PROBABILISTICMAP_BLOCK_INDEX_MASK
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(String.NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_MASK, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(String.NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_MASK, (void*)(&value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00026740 File Offset: 0x00024940
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0002675E File Offset: 0x0002495E
		public unsafe static int PROBABILISTICMAP_BLOCK_INDEX_SHIFT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(String.NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_SHIFT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(String.NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_SHIFT, (void*)(&value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00026770 File Offset: 0x00024970
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0002678E File Offset: 0x0002498E
		public unsafe static int PROBABILISTICMAP_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(String.NativeFieldInfoPtr_PROBABILISTICMAP_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(String.NativeFieldInfoPtr_PROBABILISTICMAP_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x000267A0 File Offset: 0x000249A0
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x000267C8 File Offset: 0x000249C8
		public unsafe int _stringLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(String.NativeFieldInfoPtr__stringLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.ManagedStringToIl2Cpp(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(String.NativeFieldInfoPtr__stringLength)) = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000267EC File Offset: 0x000249EC
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x00026814 File Offset: 0x00024A14
		public unsafe char _firstChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(String.NativeFieldInfoPtr__firstChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.ManagedStringToIl2Cpp(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(String.NativeFieldInfoPtr__firstChar)) = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00026838 File Offset: 0x00024A38
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x00026858 File Offset: 0x00024A58
		public unsafe static string Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(String.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(String.NativeFieldInfoPtr_Empty, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0002686D File Offset: 0x00024A6D
		public new static implicit operator String(string A_0)
		{
			if (A_0 == null)
			{
				return A_0;
			}
			return new String(IL2CPP.ManagedStringToIl2Cpp(A_0));
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0002687F File Offset: 0x00024A7F
		public static implicit operator string(String A_0)
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(A_0);
			if (intPtr == 0)
			{
				return null;
			}
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeFieldInfoPtr_StackallocIntBufferSizeLimit;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_MASK;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeFieldInfoPtr_PROBABILISTICMAP_BLOCK_INDEX_SHIFT;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeFieldInfoPtr_PROBABILISTICMAP_SIZE;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeFieldInfoPtr__stringLength;

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeFieldInfoPtr__firstChar;

		// Token: 0x04000585 RID: 1413
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04000586 RID: 1414
		private static readonly IntPtr NativeMethodInfoPtr_EqualsHelper_Private_Static_Boolean_String_String_0;

		// Token: 0x04000587 RID: 1415
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinalHelper_Private_Static_Int32_String_Int32_Int32_String_Int32_Int32_0;

		// Token: 0x04000588 RID: 1416
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinalHelper_Private_Static_Int32_String_String_0;

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_Boolean_0;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_StringComparison_0;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_CultureInfo_CompareOptions_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_String_String_Boolean_CultureInfo_0;

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_String_Int32_String_Int32_Int32_StringComparison_0;

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinal_Public_Static_Int32_String_String_0;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinal_Internal_Static_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinal_Public_Static_Int32_String_Int32_String_Int32_Int32_0;

		// Token: 0x04000591 RID: 1425
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000592 RID: 1426
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_String_0;

		// Token: 0x04000593 RID: 1427
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Public_Boolean_String_0;

		// Token: 0x04000594 RID: 1428
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Public_Boolean_String_StringComparison_0;

		// Token: 0x04000595 RID: 1429
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000596 RID: 1430
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_String_StringComparison_0;

		// Token: 0x04000598 RID: 1432
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Static_Boolean_String_String_0;

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Static_Boolean_String_String_StringComparison_0;

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_String_String_0;

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_String_String_0;

		// Token: 0x0400059C RID: 1436
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400059D RID: 1437
		private static readonly IntPtr NativeMethodInfoPtr_GetLegacyNonRandomizedHashCode_Internal_Int32_0;

		// Token: 0x0400059E RID: 1438
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Boolean_String_0;

		// Token: 0x0400059F RID: 1439
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Boolean_String_StringComparison_0;

		// Token: 0x040005A0 RID: 1440
		private static readonly IntPtr NativeMethodInfoPtr_CheckStringComparison_Internal_Static_Void_StringComparison_0;

		// Token: 0x040005A1 RID: 1441
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_0;

		// Token: 0x040005A2 RID: 1442
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_Il2CppStructArray_1_Char_0;

		// Token: 0x040005A3 RID: 1443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_0;

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_Char_0;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Char_Int32_Int32_0;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_Char_Int32_Int32_0;

		// Token: 0x040005A9 RID: 1449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_SByte_Int32_Int32_0;

		// Token: 0x040005AA RID: 1450
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_SByte_Int32_Int32_0;

		// Token: 0x040005AB RID: 1451
		private static readonly IntPtr NativeMethodInfoPtr_CreateStringForSByteConstructor_Private_Static_String_ptr_Byte_Int32_0;

		// Token: 0x040005AC RID: 1452
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_SByte_Int32_Int32_Encoding_0;

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_ptr_SByte_Int32_Int32_Encoding_0;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Char_Int32_0;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_Char_Int32_0;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeMethodInfoPtr_Ctor_Private_Static_String_ReadOnlySpan_1_Char_0;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_String_Int32_TState_SpanAction_2_Char_TState_0;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ReadOnlySpan_1_Char_String_0;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_String_String_0;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeMethodInfoPtr_ToCharArray_Public_Il2CppStructArray_1_Char_0;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeMethodInfoPtr_ToCharArray_Public_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeMethodInfoPtr_IsNullOrWhiteSpace_Public_Static_Boolean_String_0;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeMethodInfoPtr_GetRawStringData_Internal_byref_Char_0;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeMethodInfoPtr_CreateStringFromEncoding_Internal_Static_String_ptr_Byte_Int32_Encoding_0;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromChar_Internal_Static_String_Char_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_wstrcpy_Internal_Static_Void_ptr_Char_ptr_Char_Int32_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Char__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Char_0;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeMethodInfoPtr_wcslen_Internal_Static_Int32_ptr_Char_0;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeMethodInfoPtr_Normalize_Public_String_NormalizationForm_0;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr_FillStringChecked_Private_Static_Void_String_Int32_String_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_String_Object_Object_Object_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_String_String_String_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_String_String_String_String_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_String_String_String_String_String_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_String_Il2CppStringArray_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_String_Object_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_String_Object_Object_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_String_Object_Object_Object_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_Object_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Object_Object_Object_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Static_String_IFormatProvider_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_FormatHelper_Private_Static_String_IFormatProvider_String_ParamsArray_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_String_Int32_String_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_Char_Il2CppStringArray_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_Char_Il2CppStringArray_Int32_Int32_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_String_Il2CppStringArray_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_String_IEnumerable_1_T_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_String_IEnumerable_1_String_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_String_Il2CppStringArray_Int32_Int32_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_JoinCore_Private_Static_String_ptr_Char_Int32_IEnumerable_1_T_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_JoinCore_Private_Static_String_ptr_Char_Int32_Il2CppStringArray_Int32_Int32_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_PadLeft_Public_String_Int32_Char_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_PadRight_Public_String_Int32_Char_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_String_Int32_Int32_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_String_Int32_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_Char_Char_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_String_String_String_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceHelper_Private_String_Int32_String_ReadOnlySpan_1_Int32_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Char_StringSplitOptions_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStructArray_1_Char_StringSplitOptions_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_ReadOnlySpan_1_Char_Int32_StringSplitOptions_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_String_StringSplitOptions_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_Split_Public_Il2CppStringArray_Il2CppStringArray_StringSplitOptions_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_String_Il2CppStringArray_Int32_StringSplitOptions_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_SplitInternal_Private_Il2CppStringArray_String_Int32_StringSplitOptions_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_SplitKeepEmptyEntries_Private_Il2CppStringArray_ReadOnlySpan_1_Int32_ReadOnlySpan_1_Int32_Int32_Int32_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_SplitOmitEmptyEntries_Private_Il2CppStringArray_ReadOnlySpan_1_Int32_ReadOnlySpan_1_Int32_Int32_Int32_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_MakeSeparatorList_Private_Void_ReadOnlySpan_1_Char_byref_ValueListBuilder_1_Int32_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_MakeSeparatorList_Private_Void_String_byref_ValueListBuilder_1_Int32_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_MakeSeparatorList_Private_Void_Il2CppStringArray_byref_ValueListBuilder_1_Int32_byref_ValueListBuilder_1_Int32_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_Substring_Public_String_Int32_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_Substring_Public_String_Int32_Int32_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_InternalSubString_Private_String_Int32_Int32_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_ToLower_Public_String_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_ToLower_Public_String_CultureInfo_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_ToLowerInvariant_Public_String_0;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr_ToUpper_Public_String_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_ToUpper_Public_String_CultureInfo_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_ToUpperInvariant_Public_String_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_String_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_String_Char_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_String_Il2CppStructArray_1_Char_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_TrimStart_Public_String_Char_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_TrimStart_Public_String_Il2CppStructArray_1_Char_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_TrimEnd_Public_String_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_TrimEnd_Public_String_Char_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_TrimEnd_Public_String_Il2CppStructArray_1_Char_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_TrimWhiteSpaceHelper_Private_String_TrimType_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_TrimHelper_Private_String_ptr_Char_Int32_TrimType_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_CreateTrimmedString_Private_String_Int32_Int32_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_String_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_Char_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_Char_Int32_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_Char_Int32_Int32_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Private_Int32_Char_Char_Int32_Int32_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfAny_Private_Int32_Char_Char_Char_Int32_Int32_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfCharArray_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_InitializeProbabilisticMap_Private_Static_Void_ptr_UInt32_ReadOnlySpan_1_Char_0;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr_ArrayContains_Private_Static_Boolean_Char_Il2CppStructArray_1_Char_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_IsCharBitSet_Private_Static_Boolean_ptr_UInt32_Byte_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_SetCharBit_Private_Static_Void_ptr_UInt32_Byte_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_String_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_String_StringComparison_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_StringComparison_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_String_Int32_Int32_StringComparison_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_0;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_Int32_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Int32_Char_Int32_Int32_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfAny_Public_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000630 RID: 1584
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfCharArray_Private_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000631 RID: 1585
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_0;

		// Token: 0x04000632 RID: 1586
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_StringComparison_0;

		// Token: 0x04000633 RID: 1587
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Int32_String_Int32_Int32_StringComparison_0;

		// Token: 0x04000634 RID: 1588
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04000635 RID: 1589
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfUnchecked_Internal_Int32_String_Int32_Int32_0;

		// Token: 0x04000636 RID: 1590
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfUncheckedIgnoreCase_Internal_Int32_String_Int32_Int32_0;

		// Token: 0x04000637 RID: 1591
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfUnchecked_Internal_Int32_String_Int32_Int32_0;

		// Token: 0x04000638 RID: 1592
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfUncheckedIgnoreCase_Internal_Int32_String_Int32_Int32_0;

		// Token: 0x04000639 RID: 1593
		private static readonly IntPtr NativeMethodInfoPtr_StartsWithOrdinalUnchecked_Internal_Boolean_String_0;

		// Token: 0x0400063A RID: 1594
		private static readonly IntPtr NativeMethodInfoPtr_FastAllocateString_Internal_Static_String_Int32_0;

		// Token: 0x0400063B RID: 1595
		private static readonly IntPtr NativeMethodInfoPtr_memset_Private_Static_Void_ptr_Byte_Int32_Int32_0;

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeMethodInfoPtr_memcpy_Private_Static_Void_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeMethodInfoPtr_bzero_Internal_Static_Void_ptr_Byte_Int32_0;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeMethodInfoPtr_bzero_aligned_1_Internal_Static_Void_ptr_Byte_Int32_0;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeMethodInfoPtr_bzero_aligned_2_Internal_Static_Void_ptr_Byte_Int32_0;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeMethodInfoPtr_bzero_aligned_4_Internal_Static_Void_ptr_Byte_Int32_0;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeMethodInfoPtr_bzero_aligned_8_Internal_Static_Void_ptr_Byte_Int32_0;

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeMethodInfoPtr_memcpy_aligned_1_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x04000643 RID: 1603
		private static readonly IntPtr NativeMethodInfoPtr_memcpy_aligned_2_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeMethodInfoPtr_memcpy_aligned_4_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeMethodInfoPtr_memcpy_aligned_8_Internal_Static_Void_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_ptr_SByte_Int32_Int32_0;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_ptr_Char_0;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_ptr_Char_Int32_Int32_0;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_Il2CppStructArray_1_Char_0;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_Char_Int32_0;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_ptr_SByte_Int32_Int32_Encoding_0;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Private_String_ReadOnlySpan_1_Char_0;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeMethodInfoPtr_get_Chars_Public_get_Char_Int32_0;

		// Token: 0x02000097 RID: 151
		public enum TrimType
		{
			// Token: 0x04000650 RID: 1616
			Head,
			// Token: 0x04000651 RID: 1617
			Tail,
			// Token: 0x04000652 RID: 1618
			Both
		}

		// Token: 0x02000098 RID: 152
		[StructLayout(2)]
		public struct ProbabilisticMap
		{
			// Token: 0x06000674 RID: 1652 RVA: 0x00026893 File Offset: 0x00024A93
			// Note: this type is marked as 'beforefieldinit'.
			static ProbabilisticMap()
			{
				Il2CppClassPointerStore<String.ProbabilisticMap>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<string>.NativeClassPtr, "ProbabilisticMap");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<String.ProbabilisticMap>.NativeClassPtr);
			}

			// Token: 0x06000675 RID: 1653 RVA: 0x000268B3 File Offset: 0x00024AB3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<String.ProbabilisticMap>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_Create_Public_Static_String_Int32_TState_SpanAction_2_Char_TState_0<TState>
		{
			// Token: 0x04000653 RID: 1619
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(String.NativeMethodInfoPtr_Create_Public_Static_String_Int32_TState_SpanAction_2_Char_TState_0, Il2CppClassPointerStore<string>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TState>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_Join_Public_Static_String_String_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000654 RID: 1620
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(String.NativeMethodInfoPtr_Join_Public_Static_String_String_IEnumerable_1_T_0, Il2CppClassPointerStore<string>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009B RID: 155
		private sealed class MethodInfoStoreGeneric_JoinCore_Private_Static_String_ptr_Char_Int32_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000655 RID: 1621
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(String.NativeMethodInfoPtr_JoinCore_Private_Static_String_ptr_Char_Int32_IEnumerable_1_T_0, Il2CppClassPointerStore<string>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
