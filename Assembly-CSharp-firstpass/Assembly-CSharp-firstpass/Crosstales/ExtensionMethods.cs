using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;
using Il2CppSystem.Threading;
using UnityEngine;

namespace Crosstales
{
	// Token: 0x0200003B RID: 59
	public static class ExtensionMethods : global::Il2CppSystem.Object
	{
		// Token: 0x06000383 RID: 899 RVA: 0x0000F830 File Offset: 0x0000DA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032116, XrefRangeEnd = 1032122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToTitleCase(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToTitleCase_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000F884 File Offset: 0x0000DA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032122, XrefRangeEnd = 1032127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTReverse(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTReverse_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000F8D8 File Offset: 0x0000DAD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032130, RefRangeEnd = 1032131, XrefRangeStart = 1032127, XrefRangeEnd = 1032130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTReplace(this string str, string oldString, string newString, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(oldString);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newString);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTReplace_Public_Static_String_String_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000F970 File Offset: 0x0000DB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032131, XrefRangeEnd = 1032149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTRemoveChars(this string str, Il2CppStructArray<char> removeChars = null)
		{
			if (removeChars == null)
			{
				removeChars = new Il2CppStructArray<char>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(removeChars);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTRemoveChars_Public_Static_String_String_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1032150, RefRangeEnd = 1032152, XrefRangeStart = 1032149, XrefRangeEnd = 1032150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTEquals(this string str, string toCheck, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTEquals_Public_Static_Boolean_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000FA74 File Offset: 0x0000DC74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032153, RefRangeEnd = 1032154, XrefRangeStart = 1032152, XrefRangeEnd = 1032153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTContains(this string str, string toCheck, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTContains_Public_Static_Boolean_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000FAF8 File Offset: 0x0000DCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032154, XrefRangeEnd = 1032173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTContainsAny(this string str, string searchTerms, char splitChar = ' ')
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchTerms);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTContainsAny_Public_Static_Boolean_String_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000FB7C File Offset: 0x0000DD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032173, XrefRangeEnd = 1032192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTContainsAll(this string str, string searchTerms, char splitChar = ' ')
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchTerms);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTContainsAll_Public_Static_Boolean_String_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000FC00 File Offset: 0x0000DE00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032192, XrefRangeEnd = 1032195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTRemoveNewLines(this string str, string replacement = "#nl#", string newLine = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newLine);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTRemoveNewLines_Public_Static_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000FC84 File Offset: 0x0000DE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032195, XrefRangeEnd = 1032203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTAddNewLines(this string str, string replacement = "#nl#", string newLine = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(replacement);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newLine);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTAddNewLines_Public_Static_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000FD08 File Offset: 0x0000DF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032203, XrefRangeEnd = 1032206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisNumeric(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisNumeric_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000FD60 File Offset: 0x0000DF60
		[CallerCount(0)]
		public unsafe static bool CTIsNumeric(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsNumeric_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032206, XrefRangeEnd = 1032213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisInteger(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisInteger_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000FE10 File Offset: 0x0000E010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032213, XrefRangeEnd = 1032217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTIsInteger(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsInteger_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000FE68 File Offset: 0x0000E068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032217, XrefRangeEnd = 1032221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisEmail(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisEmail_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032221, XrefRangeEnd = 1032222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTIsEmail(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsEmail_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000FF18 File Offset: 0x0000E118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032222, XrefRangeEnd = 1032226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisWebsite(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisWebsite_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000FF70 File Offset: 0x0000E170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032226, XrefRangeEnd = 1032227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTIsWebsite(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsWebsite_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032227, XrefRangeEnd = 1032231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisCreditcard(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisCreditcard_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00010020 File Offset: 0x0000E220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032231, XrefRangeEnd = 1032232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTIsCreditcard(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsCreditcard_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00010078 File Offset: 0x0000E278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032232, XrefRangeEnd = 1032235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisIPv4(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisIPv4_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000100D0 File Offset: 0x0000E2D0
		[CallerCount(0)]
		public unsafe static bool CTIsIPv4(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsIPv4_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00010128 File Offset: 0x0000E328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032235, XrefRangeEnd = 1032239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTisAlphanumeric(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTisAlphanumeric_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00010180 File Offset: 0x0000E380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032239, XrefRangeEnd = 1032240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTIsAlphanumeric(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsAlphanumeric_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000101D8 File Offset: 0x0000E3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032240, XrefRangeEnd = 1032244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CThasLineEndings(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CThasLineEndings_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00010230 File Offset: 0x0000E430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032244, XrefRangeEnd = 1032245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTHasLineEndings(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTHasLineEndings_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00010288 File Offset: 0x0000E488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032245, XrefRangeEnd = 1032249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CThasInvalidChars(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CThasInvalidChars_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000102E0 File Offset: 0x0000E4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032249, XrefRangeEnd = 1032250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTHasInvalidChars(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTHasInvalidChars_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00010338 File Offset: 0x0000E538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032251, RefRangeEnd = 1032252, XrefRangeStart = 1032250, XrefRangeEnd = 1032251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTStartsWith(this string str, string toCheck, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTStartsWith_Public_Static_Boolean_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000103BC File Offset: 0x0000E5BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032253, RefRangeEnd = 1032254, XrefRangeStart = 1032252, XrefRangeEnd = 1032253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTEndsWith(this string str, string toCheck, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTEndsWith_Public_Static_Boolean_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00010440 File Offset: 0x0000E640
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1032255, RefRangeEnd = 1032258, XrefRangeStart = 1032254, XrefRangeEnd = 1032255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CTLastIndexOf(this string str, string toCheck, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTLastIndexOf_Public_Static_Int32_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000104C4 File Offset: 0x0000E6C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032259, RefRangeEnd = 1032260, XrefRangeStart = 1032258, XrefRangeEnd = 1032259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CTIndexOf(this string str, string toCheck, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIndexOf_Public_Static_Int32_String_String_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00010548 File Offset: 0x0000E748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032260, XrefRangeEnd = 1032261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CTIndexOf(this string str, string toCheck, int startIndex, StringComparison comp = StringComparison.OrdinalIgnoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(toCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIndexOf_Public_Static_Int32_String_String_Int32_StringComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000105E0 File Offset: 0x0000E7E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032261, XrefRangeEnd = 1032269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToBase64(this string str, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToBase64_Public_Static_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001064C File Offset: 0x0000E84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032269, XrefRangeEnd = 1032277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTFromBase64(this string str, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFromBase64_Public_Static_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000106B8 File Offset: 0x0000E8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032277, XrefRangeEnd = 1032278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTFromBase64ToByteArray(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFromBase64ToByteArray_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00010718 File Offset: 0x0000E918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032278, XrefRangeEnd = 1032291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToHex(this string str, bool addPrefix = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addPrefix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToHex_Public_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00010780 File Offset: 0x0000E980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032291, XrefRangeEnd = 1032305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTHexToString(this string hexString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hexString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTHexToString_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000107D4 File Offset: 0x0000E9D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032326, RefRangeEnd = 1032327, XrefRangeStart = 1032305, XrefRangeEnd = 1032326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 CTHexToColor32(this string hexString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hexString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTHexToColor32_Public_Static_Color32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001082C File Offset: 0x0000EA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032327, XrefRangeEnd = 1032331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color CTHexToColor(this string hexString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(hexString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTHexToColor_Public_Static_Color_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00010884 File Offset: 0x0000EA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032331, XrefRangeEnd = 1032332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToByteArray(this string str, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToByteArray_Public_Static_Il2CppStructArray_1_Byte_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000108FC File Offset: 0x0000EAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032332, XrefRangeEnd = 1032340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTClearTags(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTClearTags_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00010950 File Offset: 0x0000EB50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032340, XrefRangeEnd = 1032348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTClearSpaces(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTClearSpaces_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x000109A4 File Offset: 0x0000EBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032348, XrefRangeEnd = 1032356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTClearLineEndings(this string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTClearLineEndings_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000109F8 File Offset: 0x0000EBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032356, XrefRangeEnd = 1032364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTShuffle<T>(this Il2CppArrayBase<T> array, int seed = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTShuffle_Public_Static_Void_Il2CppArrayBase_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00010A58 File Offset: 0x0000EC58
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1032378, RefRangeEnd = 1032382, XrefRangeStart = 1032364, XrefRangeEnd = 1032378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump<T>(this Il2CppArrayBase<T> array, string prefix = "", string postfix = "", bool appendNewLine = true, string delimiter = "; ")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(postfix);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendNewLine;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(delimiter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTDump_Public_Static_String_Il2CppArrayBase_1_T_String_String_Boolean_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00010B08 File Offset: 0x0000ED08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032382, XrefRangeEnd = 1032401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this Il2CppStructArray<Quaternion> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00010B5C File Offset: 0x0000ED5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032401, XrefRangeEnd = 1032414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this Il2CppStructArray<Vector2> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00010BB0 File Offset: 0x0000EDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032414, XrefRangeEnd = 1032430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this Il2CppStructArray<Vector3> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00010C04 File Offset: 0x0000EE04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032430, XrefRangeEnd = 1032449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this Il2CppStructArray<Vector4> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00010C58 File Offset: 0x0000EE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032449, XrefRangeEnd = 1032458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray CTToStringArray<T>(this Il2CppArrayBase<T> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTToStringArray_Public_Static_Il2CppStringArray_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00010CB8 File Offset: 0x0000EEB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032458, XrefRangeEnd = 1032464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> CTToFloatArray(this Il2CppStructArray<byte> array, int count = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToFloatArray_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00010D2C File Offset: 0x0000EF2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032464, XrefRangeEnd = 1032467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToByteArray(this Il2CppStructArray<float> array, int count = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToByteArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1032476, RefRangeEnd = 1032478, XrefRangeStart = 1032467, XrefRangeEnd = 1032476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTToTexture(this Il2CppStructArray<byte> data, Texture2D supportTexture = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(supportTexture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToTexture_Public_Static_Texture2D_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00010E18 File Offset: 0x0000F018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032478, XrefRangeEnd = 1032491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sprite CTToSprite(this Il2CppStructArray<byte> data, Texture2D supportTexture = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(supportTexture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToSprite_Public_Static_Sprite_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00010E90 File Offset: 0x0000F090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032491, XrefRangeEnd = 1032492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToString(this Il2CppStructArray<byte> data, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToString_Public_Static_String_Il2CppStructArray_1_Byte_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00010EFC File Offset: 0x0000F0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032492, XrefRangeEnd = 1032493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToBase64(this Il2CppStructArray<byte> data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToBase64_Public_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00010F50 File Offset: 0x0000F150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032493, XrefRangeEnd = 1032501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> GetColumn<T>(this Il2CppObjectBase matrix, int columnNumber)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(matrix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref columnNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_GetColumn_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00010FB8 File Offset: 0x0000F1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032501, XrefRangeEnd = 1032509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> GetRow<T>(this Il2CppObjectBase matrix, int rowNumber)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(matrix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_GetRow_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00011020 File Offset: 0x0000F220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032509, XrefRangeEnd = 1032525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTShuffle<T>(this IList<T> list, int seed = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTShuffle_Public_Static_Void_IList_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00011080 File Offset: 0x0000F280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032525, XrefRangeEnd = 1032552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump<T>(this IList<T> list, string prefix = "", string postfix = "", bool appendNewLine = true, string delimiter = "; ")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(postfix);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendNewLine;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(delimiter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTDump_Public_Static_String_IList_1_T_String_String_Boolean_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00011130 File Offset: 0x0000F330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032552, XrefRangeEnd = 1032587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this IList<Quaternion> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00011184 File Offset: 0x0000F384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032587, XrefRangeEnd = 1032616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this IList<Vector2> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000111D8 File Offset: 0x0000F3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032616, XrefRangeEnd = 1032648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this IList<Vector3> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0001122C File Offset: 0x0000F42C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032648, XrefRangeEnd = 1032683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump(this IList<Vector4> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00011280 File Offset: 0x0000F480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032683, XrefRangeEnd = 1032705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<string> CTToString<T>(this IList<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTToString_Public_Static_List_1_String_IList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000112E0 File Offset: 0x0000F4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032705, XrefRangeEnd = 1032739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTDump<K, V>(this IDictionary<K, V> dict, string prefix = "", string postfix = "", bool appendNewLine = true, string delimiter = "; ")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dict);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(postfix);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendNewLine;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(delimiter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTDump_Public_Static_String_IDictionary_2_K_V_String_String_Boolean_String_0<K, V>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00011390 File Offset: 0x0000F590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032739, XrefRangeEnd = 1032767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTAddRange<K, V>(this IDictionary<K, V> dict, IDictionary<K, V> collection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dict);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTAddRange_Public_Static_Void_IDictionary_2_K_V_IDictionary_2_K_V_0<K, V>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000113F4 File Offset: 0x0000F5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032767, XrefRangeEnd = 1032778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTReadFully(this Stream input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTReadFully_Public_Static_Il2CppStructArray_1_Byte_Stream_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00011454 File Offset: 0x0000F654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032778, XrefRangeEnd = 1032782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToHexRGB(this Color32 input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToHexRGB_Public_Static_String_Color32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000114A4 File Offset: 0x0000F6A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032782, XrefRangeEnd = 1032783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToHexRGB(this Color input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToHexRGB_Public_Static_String_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000114F4 File Offset: 0x0000F6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032783, XrefRangeEnd = 1032787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToHexRGBA(this Color32 input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToHexRGBA_Public_Static_String_Color32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00011544 File Offset: 0x0000F744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032787, XrefRangeEnd = 1032788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CTToHexRGBA(this Color input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToHexRGBA_Public_Static_String_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00011594 File Offset: 0x0000F794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032788, XrefRangeEnd = 1032791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 CTVector3(this Color32 color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Color32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000115E8 File Offset: 0x0000F7E8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1032791, RefRangeEnd = 1032815, XrefRangeStart = 1032791, XrefRangeEnd = 1032791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 CTVector3(this Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001163C File Offset: 0x0000F83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032815, XrefRangeEnd = 1032818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 CTVector4(this Color32 color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Color32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00011690 File Offset: 0x0000F890
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 482797, RefRangeEnd = 482883, XrefRangeStart = 482797, XrefRangeEnd = 482883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 CTVector4(this Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000116E4 File Offset: 0x0000F8E4
		[CallerCount(0)]
		public unsafe static Vector2 CTMultiply(this Vector2 a, Vector2 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTMultiply_Public_Static_Vector2_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001174C File Offset: 0x0000F94C
		[CallerCount(0)]
		public unsafe static Vector3 CTMultiply(this Vector3 a, Vector3 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTMultiply_Public_Static_Vector3_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000117B4 File Offset: 0x0000F9B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032818, XrefRangeEnd = 1032822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 CTFlatten(this Vector3 a)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFlatten_Public_Static_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00011808 File Offset: 0x0000FA08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032822, XrefRangeEnd = 1032823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion CTQuaternion(this Vector3 eulerAngle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eulerAngle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTQuaternion_Public_Static_Quaternion_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001185C File Offset: 0x0000FA5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032823, XrefRangeEnd = 1032827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color CTColorRGB(this Vector3 rgb, float alpha = 1f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rgb;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alpha;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTColorRGB_Public_Static_Color_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000118C4 File Offset: 0x0000FAC4
		[CallerCount(0)]
		public unsafe static Vector4 CTMultiply(this Vector4 a, Vector4 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTMultiply_Public_Static_Vector4_Vector4_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0001192C File Offset: 0x0000FB2C
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 482797, RefRangeEnd = 482883, XrefRangeStart = 482797, XrefRangeEnd = 482883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion CTQuaternion(this Vector4 angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTQuaternion_Public_Static_Quaternion_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00011980 File Offset: 0x0000FB80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032831, RefRangeEnd = 1032832, XrefRangeStart = 1032827, XrefRangeEnd = 1032831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color CTColorRGBA(this Vector4 rgba)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rgba;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTColorRGBA_Public_Static_Color_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000119D4 File Offset: 0x0000FBD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032832, XrefRangeEnd = 1032834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 CTVector3(this Quaternion angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00011A28 File Offset: 0x0000FC28
		[CallerCount(86)]
		[CachedScanResults(RefRangeStart = 482797, RefRangeEnd = 482883, XrefRangeStart = 482797, XrefRangeEnd = 482883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 CTVector4(this Quaternion angle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref angle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00011A7C File Offset: 0x0000FC7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1032845, RefRangeEnd = 1032849, XrefRangeStart = 1032834, XrefRangeEnd = 1032845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 CTCorrectLossyScale(this Canvas canvas)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTCorrectLossyScale_Public_Static_Vector3_Canvas_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032864, RefRangeEnd = 1032865, XrefRangeStart = 1032849, XrefRangeEnd = 1032864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTGetLocalCorners(this RectTransform transform, Il2CppStructArray<Vector3> fourCornersArray, Canvas canvas, float inset = 0f, bool corrected = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fourCornersArray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref corrected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetLocalCorners_Public_Static_Void_RectTransform_Il2CppStructArray_1_Vector3_Canvas_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00011B74 File Offset: 0x0000FD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032865, XrefRangeEnd = 1032872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector3> CTGetLocalCorners(this RectTransform transform, Canvas canvas, float inset = 0f, bool corrected = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref corrected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetLocalCorners_Public_Static_Il2CppStructArray_1_Vector3_RectTransform_Canvas_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00011C10 File Offset: 0x0000FE10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1032890, RefRangeEnd = 1032891, XrefRangeStart = 1032872, XrefRangeEnd = 1032890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTGetScreenCorners(this RectTransform transform, Il2CppStructArray<Vector3> fourCornersArray, Canvas canvas, float inset = 0f, bool corrected = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fourCornersArray);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref corrected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetScreenCorners_Public_Static_Void_RectTransform_Il2CppStructArray_1_Vector3_Canvas_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00011CB0 File Offset: 0x0000FEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032891, XrefRangeEnd = 1032898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector3> CTGetScreenCorners(this RectTransform transform, Canvas canvas, float inset = 0f, bool corrected = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref corrected;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetScreenCorners_Public_Static_Il2CppStructArray_1_Vector3_RectTransform_Canvas_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00011D4C File Offset: 0x0000FF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032898, XrefRangeEnd = 1032943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds CTGetBounds(this RectTransform transform, float uiScaleFactor = 1f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uiScaleFactor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetBounds_Public_Static_Bounds_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032943, XrefRangeEnd = 1032957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTSetLeft(this RectTransform transform, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTSetLeft_Public_Static_Void_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00011E18 File Offset: 0x00010018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032957, XrefRangeEnd = 1032971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTSetRight(this RectTransform transform, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTSetRight_Public_Static_Void_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00011E78 File Offset: 0x00010078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032971, XrefRangeEnd = 1032985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTSetTop(this RectTransform transform, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTSetTop_Public_Static_Void_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00011ED8 File Offset: 0x000100D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032985, XrefRangeEnd = 1032999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTSetBottom(this RectTransform transform, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTSetBottom_Public_Static_Void_RectTransform_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00011F38 File Offset: 0x00010138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032999, XrefRangeEnd = 1033004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CTGetLeft(this RectTransform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetLeft_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00011F90 File Offset: 0x00010190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033004, XrefRangeEnd = 1033009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CTGetRight(this RectTransform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetRight_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00011FE8 File Offset: 0x000101E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033009, XrefRangeEnd = 1033014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CTGetTop(this RectTransform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetTop_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00012040 File Offset: 0x00010240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033014, XrefRangeEnd = 1033019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float CTGetBottom(this RectTransform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetBottom_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012098 File Offset: 0x00010298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033019, XrefRangeEnd = 1033026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 CTGetLRTB(this RectTransform transform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetLRTB_Public_Static_Vector4_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000120F0 File Offset: 0x000102F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033026, XrefRangeEnd = 1033040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTSetLRTB(this RectTransform transform, Vector4 lrtb)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lrtb;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTSetLRTB_Public_Static_Void_RectTransform_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00012150 File Offset: 0x00010350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033040, XrefRangeEnd = 1033090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<GameObject> CTFindAll(this Component component, string name, int maxDepth = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFindAll_Public_Static_List_1_GameObject_Component_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr3) : null;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000121DC File Offset: 0x000103DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033090, XrefRangeEnd = 1033114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> CTFindAll<T>(this Component component, string name) where T : Component
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTFindAll_Public_Static_List_1_T_Component_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00012254 File Offset: 0x00010454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033114, XrefRangeEnd = 1033132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CTFind(this MonoBehaviour mb, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_GameObject_MonoBehaviour_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000122CC File Offset: 0x000104CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033132, XrefRangeEnd = 1033148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CTFind<T>(this MonoBehaviour mb, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTFind_Public_Static_T_MonoBehaviour_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001233C File Offset: 0x0001053C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033148, XrefRangeEnd = 1033166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CTFind(this GameObject go, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_GameObject_GameObject_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x000123B4 File Offset: 0x000105B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033166, XrefRangeEnd = 1033182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CTFind<T>(this GameObject go, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTFind_Public_Static_T_GameObject_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00012424 File Offset: 0x00010624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033182, XrefRangeEnd = 1033193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Bounds CTGetBounds(this GameObject go)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTGetBounds_Public_Static_Bounds_GameObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001247C File Offset: 0x0001067C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1033215, RefRangeEnd = 1033218, XrefRangeStart = 1033193, XrefRangeEnd = 1033215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform CTFind(this Transform transform, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_Transform_Transform_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000124F4 File Offset: 0x000106F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033218, XrefRangeEnd = 1033230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T CTFind<T>(this Transform transform, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.MethodInfoStoreGeneric_CTFind_Public_Static_T_Transform_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00012564 File Offset: 0x00010764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033230, XrefRangeEnd = 1033258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToPNG(this Sprite sprite)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToPNG_Public_Static_Il2CppStructArray_1_Byte_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000125C4 File Offset: 0x000107C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033258, XrefRangeEnd = 1033286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToJPG(this Sprite sprite)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToJPG_Public_Static_Il2CppStructArray_1_Byte_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00012624 File Offset: 0x00010824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033286, XrefRangeEnd = 1033314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToTGA(this Sprite sprite)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToTGA_Public_Static_Il2CppStructArray_1_Byte_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00012684 File Offset: 0x00010884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033314, XrefRangeEnd = 1033342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToEXR(this Sprite sprite)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToEXR_Public_Static_Il2CppStructArray_1_Byte_Sprite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000126E4 File Offset: 0x000108E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033342, XrefRangeEnd = 1033354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToPNG(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToPNG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00012744 File Offset: 0x00010944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033354, XrefRangeEnd = 1033366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToJPG(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000127A4 File Offset: 0x000109A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033366, XrefRangeEnd = 1033378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToTGA(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToTGA_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00012804 File Offset: 0x00010A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033378, XrefRangeEnd = 1033390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> CTToEXR(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00012864 File Offset: 0x00010A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033390, XrefRangeEnd = 1033396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Sprite CTToSprite(this Texture2D texture, float pixelsPerUnit = 100f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerUnit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToSprite_Public_Static_Sprite_Texture2D_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x000128D8 File Offset: 0x00010AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033396, XrefRangeEnd = 1033413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTRotate90(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTRotate90_Public_Static_Texture2D_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00012938 File Offset: 0x00010B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033413, XrefRangeEnd = 1033429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTRotate180(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTRotate180_Public_Static_Texture2D_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012998 File Offset: 0x00010B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033429, XrefRangeEnd = 1033446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTRotate270(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTRotate270_Public_Static_Texture2D_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x000129F8 File Offset: 0x00010BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033446, XrefRangeEnd = 1033452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTToTexture2D(this Texture texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTToTexture2D_Public_Static_Texture2D_Texture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012A58 File Offset: 0x00010C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033452, XrefRangeEnd = 1033459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTFlipHorizontal(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFlipHorizontal_Public_Static_Texture2D_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00012AB8 File Offset: 0x00010CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033459, XrefRangeEnd = 1033466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CTFlipVertical(this Texture2D texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTFlipVertical_Public_Static_Texture2D_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00012B18 File Offset: 0x00010D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033466, XrefRangeEnd = 1033479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTHasActiveClip(this AudioSource source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTHasActiveClip_Public_Static_Boolean_AudioSource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012B70 File Offset: 0x00010D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033479, XrefRangeEnd = 1033485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CTAbort(this Thread thread, bool silent = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref silent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTAbort_Public_Static_Void_Thread_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00012BD0 File Offset: 0x00010DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1033485, XrefRangeEnd = 1033495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CTIsVisibleFrom(this Renderer renderer, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_CTIsVisibleFrom_Public_Static_Boolean_Renderer_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00012C40 File Offset: 0x00010E40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033521, RefRangeEnd = 1033523, XrefRangeStart = 1033495, XrefRangeEnd = 1033521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform deepSearch(Transform parent, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_deepSearch_Private_Static_Transform_Transform_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012CB8 File Offset: 0x00010EB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1033558, RefRangeEnd = 1033560, XrefRangeStart = 1033523, XrefRangeEnd = 1033558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Transform> getAllChildren(this Transform parent, int maxDepth = 0, List<Transform> transformList = null, int depth = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDepth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transformList);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_getAllChildren_Private_Static_List_1_Transform_Transform_Int32_List_1_Transform_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Transform>>(intPtr3) : null;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00012D54 File Offset: 0x00010F54
		[CallerCount(0)]
		public unsafe static float bytesToFloat(byte firstByte, byte secondByte)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref firstByte;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref secondByte;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.NativeMethodInfoPtr_bytesToFloat_Private_Static_Single_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012DBA File Offset: 0x00010FBA
		public static string CTRemoveChars(string str, params char[] removeChars)
		{
			return str.CTRemoveChars(new Il2CppStructArray<char>(removeChars));
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00012DD0 File Offset: 0x00010FD0
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionMethods()
		{
			Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales", "ExtensionMethods");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr);
			ExtensionMethods.NativeFieldInfoPtr_FLAT_VECTOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "FLAT_VECTOR");
			ExtensionMethods.NativeMethodInfoPtr_CTToTitleCase_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663590);
			ExtensionMethods.NativeMethodInfoPtr_CTReverse_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663591);
			ExtensionMethods.NativeMethodInfoPtr_CTReplace_Public_Static_String_String_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663592);
			ExtensionMethods.NativeMethodInfoPtr_CTRemoveChars_Public_Static_String_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663593);
			ExtensionMethods.NativeMethodInfoPtr_CTEquals_Public_Static_Boolean_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663594);
			ExtensionMethods.NativeMethodInfoPtr_CTContains_Public_Static_Boolean_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663595);
			ExtensionMethods.NativeMethodInfoPtr_CTContainsAny_Public_Static_Boolean_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663596);
			ExtensionMethods.NativeMethodInfoPtr_CTContainsAll_Public_Static_Boolean_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663597);
			ExtensionMethods.NativeMethodInfoPtr_CTRemoveNewLines_Public_Static_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663598);
			ExtensionMethods.NativeMethodInfoPtr_CTAddNewLines_Public_Static_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663599);
			ExtensionMethods.NativeMethodInfoPtr_CTisNumeric_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663600);
			ExtensionMethods.NativeMethodInfoPtr_CTIsNumeric_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663601);
			ExtensionMethods.NativeMethodInfoPtr_CTisInteger_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663602);
			ExtensionMethods.NativeMethodInfoPtr_CTIsInteger_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663603);
			ExtensionMethods.NativeMethodInfoPtr_CTisEmail_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663604);
			ExtensionMethods.NativeMethodInfoPtr_CTIsEmail_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663605);
			ExtensionMethods.NativeMethodInfoPtr_CTisWebsite_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663606);
			ExtensionMethods.NativeMethodInfoPtr_CTIsWebsite_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663607);
			ExtensionMethods.NativeMethodInfoPtr_CTisCreditcard_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663608);
			ExtensionMethods.NativeMethodInfoPtr_CTIsCreditcard_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663609);
			ExtensionMethods.NativeMethodInfoPtr_CTisIPv4_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663610);
			ExtensionMethods.NativeMethodInfoPtr_CTIsIPv4_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663611);
			ExtensionMethods.NativeMethodInfoPtr_CTisAlphanumeric_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663612);
			ExtensionMethods.NativeMethodInfoPtr_CTIsAlphanumeric_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663613);
			ExtensionMethods.NativeMethodInfoPtr_CThasLineEndings_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663614);
			ExtensionMethods.NativeMethodInfoPtr_CTHasLineEndings_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663615);
			ExtensionMethods.NativeMethodInfoPtr_CThasInvalidChars_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663616);
			ExtensionMethods.NativeMethodInfoPtr_CTHasInvalidChars_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663617);
			ExtensionMethods.NativeMethodInfoPtr_CTStartsWith_Public_Static_Boolean_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663618);
			ExtensionMethods.NativeMethodInfoPtr_CTEndsWith_Public_Static_Boolean_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663619);
			ExtensionMethods.NativeMethodInfoPtr_CTLastIndexOf_Public_Static_Int32_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663620);
			ExtensionMethods.NativeMethodInfoPtr_CTIndexOf_Public_Static_Int32_String_String_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663621);
			ExtensionMethods.NativeMethodInfoPtr_CTIndexOf_Public_Static_Int32_String_String_Int32_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663622);
			ExtensionMethods.NativeMethodInfoPtr_CTToBase64_Public_Static_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663623);
			ExtensionMethods.NativeMethodInfoPtr_CTFromBase64_Public_Static_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663624);
			ExtensionMethods.NativeMethodInfoPtr_CTFromBase64ToByteArray_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663625);
			ExtensionMethods.NativeMethodInfoPtr_CTToHex_Public_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663626);
			ExtensionMethods.NativeMethodInfoPtr_CTHexToString_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663627);
			ExtensionMethods.NativeMethodInfoPtr_CTHexToColor32_Public_Static_Color32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663628);
			ExtensionMethods.NativeMethodInfoPtr_CTHexToColor_Public_Static_Color_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663629);
			ExtensionMethods.NativeMethodInfoPtr_CTToByteArray_Public_Static_Il2CppStructArray_1_Byte_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663630);
			ExtensionMethods.NativeMethodInfoPtr_CTClearTags_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663631);
			ExtensionMethods.NativeMethodInfoPtr_CTClearSpaces_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663632);
			ExtensionMethods.NativeMethodInfoPtr_CTClearLineEndings_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663633);
			ExtensionMethods.NativeMethodInfoPtr_CTShuffle_Public_Static_Void_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663634);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppArrayBase_1_T_String_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663635);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663636);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663637);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663638);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663639);
			ExtensionMethods.NativeMethodInfoPtr_CTToStringArray_Public_Static_Il2CppStringArray_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663640);
			ExtensionMethods.NativeMethodInfoPtr_CTToFloatArray_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663641);
			ExtensionMethods.NativeMethodInfoPtr_CTToByteArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663642);
			ExtensionMethods.NativeMethodInfoPtr_CTToTexture_Public_Static_Texture2D_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663643);
			ExtensionMethods.NativeMethodInfoPtr_CTToSprite_Public_Static_Sprite_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663644);
			ExtensionMethods.NativeMethodInfoPtr_CTToString_Public_Static_String_Il2CppStructArray_1_Byte_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663645);
			ExtensionMethods.NativeMethodInfoPtr_CTToBase64_Public_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663646);
			ExtensionMethods.NativeMethodInfoPtr_GetColumn_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663647);
			ExtensionMethods.NativeMethodInfoPtr_GetRow_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663648);
			ExtensionMethods.NativeMethodInfoPtr_CTShuffle_Public_Static_Void_IList_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663649);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_T_String_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663650);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663651);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663652);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663653);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663654);
			ExtensionMethods.NativeMethodInfoPtr_CTToString_Public_Static_List_1_String_IList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663655);
			ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IDictionary_2_K_V_String_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663656);
			ExtensionMethods.NativeMethodInfoPtr_CTAddRange_Public_Static_Void_IDictionary_2_K_V_IDictionary_2_K_V_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663657);
			ExtensionMethods.NativeMethodInfoPtr_CTReadFully_Public_Static_Il2CppStructArray_1_Byte_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663658);
			ExtensionMethods.NativeMethodInfoPtr_CTToHexRGB_Public_Static_String_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663659);
			ExtensionMethods.NativeMethodInfoPtr_CTToHexRGB_Public_Static_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663660);
			ExtensionMethods.NativeMethodInfoPtr_CTToHexRGBA_Public_Static_String_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663661);
			ExtensionMethods.NativeMethodInfoPtr_CTToHexRGBA_Public_Static_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663662);
			ExtensionMethods.NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663663);
			ExtensionMethods.NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663664);
			ExtensionMethods.NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663665);
			ExtensionMethods.NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663666);
			ExtensionMethods.NativeMethodInfoPtr_CTMultiply_Public_Static_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663667);
			ExtensionMethods.NativeMethodInfoPtr_CTMultiply_Public_Static_Vector3_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663668);
			ExtensionMethods.NativeMethodInfoPtr_CTFlatten_Public_Static_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663669);
			ExtensionMethods.NativeMethodInfoPtr_CTQuaternion_Public_Static_Quaternion_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663670);
			ExtensionMethods.NativeMethodInfoPtr_CTColorRGB_Public_Static_Color_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663671);
			ExtensionMethods.NativeMethodInfoPtr_CTMultiply_Public_Static_Vector4_Vector4_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663672);
			ExtensionMethods.NativeMethodInfoPtr_CTQuaternion_Public_Static_Quaternion_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663673);
			ExtensionMethods.NativeMethodInfoPtr_CTColorRGBA_Public_Static_Color_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663674);
			ExtensionMethods.NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663675);
			ExtensionMethods.NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663676);
			ExtensionMethods.NativeMethodInfoPtr_CTCorrectLossyScale_Public_Static_Vector3_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663677);
			ExtensionMethods.NativeMethodInfoPtr_CTGetLocalCorners_Public_Static_Void_RectTransform_Il2CppStructArray_1_Vector3_Canvas_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663678);
			ExtensionMethods.NativeMethodInfoPtr_CTGetLocalCorners_Public_Static_Il2CppStructArray_1_Vector3_RectTransform_Canvas_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663679);
			ExtensionMethods.NativeMethodInfoPtr_CTGetScreenCorners_Public_Static_Void_RectTransform_Il2CppStructArray_1_Vector3_Canvas_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663680);
			ExtensionMethods.NativeMethodInfoPtr_CTGetScreenCorners_Public_Static_Il2CppStructArray_1_Vector3_RectTransform_Canvas_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663681);
			ExtensionMethods.NativeMethodInfoPtr_CTGetBounds_Public_Static_Bounds_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663682);
			ExtensionMethods.NativeMethodInfoPtr_CTSetLeft_Public_Static_Void_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663683);
			ExtensionMethods.NativeMethodInfoPtr_CTSetRight_Public_Static_Void_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663684);
			ExtensionMethods.NativeMethodInfoPtr_CTSetTop_Public_Static_Void_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663685);
			ExtensionMethods.NativeMethodInfoPtr_CTSetBottom_Public_Static_Void_RectTransform_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663686);
			ExtensionMethods.NativeMethodInfoPtr_CTGetLeft_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663687);
			ExtensionMethods.NativeMethodInfoPtr_CTGetRight_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663688);
			ExtensionMethods.NativeMethodInfoPtr_CTGetTop_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663689);
			ExtensionMethods.NativeMethodInfoPtr_CTGetBottom_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663690);
			ExtensionMethods.NativeMethodInfoPtr_CTGetLRTB_Public_Static_Vector4_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663691);
			ExtensionMethods.NativeMethodInfoPtr_CTSetLRTB_Public_Static_Void_RectTransform_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663692);
			ExtensionMethods.NativeMethodInfoPtr_CTFindAll_Public_Static_List_1_GameObject_Component_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663693);
			ExtensionMethods.NativeMethodInfoPtr_CTFindAll_Public_Static_List_1_T_Component_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663694);
			ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_GameObject_MonoBehaviour_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663695);
			ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_T_MonoBehaviour_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663696);
			ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_GameObject_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663697);
			ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_T_GameObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663698);
			ExtensionMethods.NativeMethodInfoPtr_CTGetBounds_Public_Static_Bounds_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663699);
			ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_Transform_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663700);
			ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_T_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663701);
			ExtensionMethods.NativeMethodInfoPtr_CTToPNG_Public_Static_Il2CppStructArray_1_Byte_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663702);
			ExtensionMethods.NativeMethodInfoPtr_CTToJPG_Public_Static_Il2CppStructArray_1_Byte_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663703);
			ExtensionMethods.NativeMethodInfoPtr_CTToTGA_Public_Static_Il2CppStructArray_1_Byte_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663704);
			ExtensionMethods.NativeMethodInfoPtr_CTToEXR_Public_Static_Il2CppStructArray_1_Byte_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663705);
			ExtensionMethods.NativeMethodInfoPtr_CTToPNG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663706);
			ExtensionMethods.NativeMethodInfoPtr_CTToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663707);
			ExtensionMethods.NativeMethodInfoPtr_CTToTGA_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663708);
			ExtensionMethods.NativeMethodInfoPtr_CTToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663709);
			ExtensionMethods.NativeMethodInfoPtr_CTToSprite_Public_Static_Sprite_Texture2D_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663710);
			ExtensionMethods.NativeMethodInfoPtr_CTRotate90_Public_Static_Texture2D_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663711);
			ExtensionMethods.NativeMethodInfoPtr_CTRotate180_Public_Static_Texture2D_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663712);
			ExtensionMethods.NativeMethodInfoPtr_CTRotate270_Public_Static_Texture2D_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663713);
			ExtensionMethods.NativeMethodInfoPtr_CTToTexture2D_Public_Static_Texture2D_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663714);
			ExtensionMethods.NativeMethodInfoPtr_CTFlipHorizontal_Public_Static_Texture2D_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663715);
			ExtensionMethods.NativeMethodInfoPtr_CTFlipVertical_Public_Static_Texture2D_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663716);
			ExtensionMethods.NativeMethodInfoPtr_CTHasActiveClip_Public_Static_Boolean_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663717);
			ExtensionMethods.NativeMethodInfoPtr_CTAbort_Public_Static_Void_Thread_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663718);
			ExtensionMethods.NativeMethodInfoPtr_CTIsVisibleFrom_Public_Static_Boolean_Renderer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663719);
			ExtensionMethods.NativeMethodInfoPtr_deepSearch_Private_Static_Transform_Transform_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663720);
			ExtensionMethods.NativeMethodInfoPtr_getAllChildren_Private_Static_List_1_Transform_Transform_Int32_List_1_Transform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663721);
			ExtensionMethods.NativeMethodInfoPtr_bytesToFloat_Private_Static_Single_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, 100663722);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000027A0 File Offset: 0x000009A0
		public ExtensionMethods(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00013878 File Offset: 0x00011A78
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00013896 File Offset: 0x00011A96
		public unsafe static Vector3 FLAT_VECTOR
		{
			get
			{
				Vector3 vector;
				IL2CPP.il2cpp_field_static_get_value(ExtensionMethods.NativeFieldInfoPtr_FLAT_VECTOR, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExtensionMethods.NativeFieldInfoPtr_FLAT_VECTOR, (void*)(&value));
			}
		}

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeFieldInfoPtr_FLAT_VECTOR;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_CTToTitleCase_Public_Static_String_String_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_CTReverse_Public_Static_String_String_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr_CTReplace_Public_Static_String_String_String_String_StringComparison_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_CTRemoveChars_Public_Static_String_String_Il2CppStructArray_1_Char_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr_CTEquals_Public_Static_Boolean_String_String_StringComparison_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr_CTContains_Public_Static_Boolean_String_String_StringComparison_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_CTContainsAny_Public_Static_Boolean_String_String_Char_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_CTContainsAll_Public_Static_Boolean_String_String_Char_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_CTRemoveNewLines_Public_Static_String_String_String_String_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_CTAddNewLines_Public_Static_String_String_String_String_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_CTisNumeric_Public_Static_Boolean_String_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_CTIsNumeric_Public_Static_Boolean_String_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_CTisInteger_Public_Static_Boolean_String_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_CTIsInteger_Public_Static_Boolean_String_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_CTisEmail_Public_Static_Boolean_String_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_CTIsEmail_Public_Static_Boolean_String_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_CTisWebsite_Public_Static_Boolean_String_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_CTIsWebsite_Public_Static_Boolean_String_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_CTisCreditcard_Public_Static_Boolean_String_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_CTIsCreditcard_Public_Static_Boolean_String_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_CTisIPv4_Public_Static_Boolean_String_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_CTIsIPv4_Public_Static_Boolean_String_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_CTisAlphanumeric_Public_Static_Boolean_String_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_CTIsAlphanumeric_Public_Static_Boolean_String_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_CThasLineEndings_Public_Static_Boolean_String_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_CTHasLineEndings_Public_Static_Boolean_String_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_CThasInvalidChars_Public_Static_Boolean_String_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_CTHasInvalidChars_Public_Static_Boolean_String_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_CTStartsWith_Public_Static_Boolean_String_String_StringComparison_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_CTEndsWith_Public_Static_Boolean_String_String_StringComparison_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_CTLastIndexOf_Public_Static_Int32_String_String_StringComparison_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_CTIndexOf_Public_Static_Int32_String_String_StringComparison_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_CTIndexOf_Public_Static_Int32_String_String_Int32_StringComparison_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_CTToBase64_Public_Static_String_String_Encoding_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_CTFromBase64_Public_Static_String_String_Encoding_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_CTFromBase64ToByteArray_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_CTToHex_Public_Static_String_String_Boolean_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_CTHexToString_Public_Static_String_String_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_CTHexToColor32_Public_Static_Color32_String_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_CTHexToColor_Public_Static_Color_String_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_CTToByteArray_Public_Static_Il2CppStructArray_1_Byte_String_Encoding_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_CTClearTags_Public_Static_String_String_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_CTClearSpaces_Public_Static_String_String_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_CTClearLineEndings_Public_Static_String_String_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_CTShuffle_Public_Static_Void_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppArrayBase_1_T_String_String_Boolean_String_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Quaternion_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector2_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector3_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppStructArray_1_Vector4_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_CTToStringArray_Public_Static_Il2CppStringArray_Il2CppArrayBase_1_T_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_CTToFloatArray_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_CTToByteArray_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_CTToTexture_Public_Static_Texture2D_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_CTToSprite_Public_Static_Sprite_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_CTToString_Public_Static_String_Il2CppStructArray_1_Byte_Encoding_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_CTToBase64_Public_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_GetColumn_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_GetRow_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_CTShuffle_Public_Static_Void_IList_1_T_Int32_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_T_String_String_Boolean_String_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Quaternion_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector2_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector3_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_Vector4_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_CTToString_Public_Static_List_1_String_IList_1_T_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_CTDump_Public_Static_String_IDictionary_2_K_V_String_String_Boolean_String_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_CTAddRange_Public_Static_Void_IDictionary_2_K_V_IDictionary_2_K_V_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_CTReadFully_Public_Static_Il2CppStructArray_1_Byte_Stream_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_CTToHexRGB_Public_Static_String_Color32_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_CTToHexRGB_Public_Static_String_Color_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_CTToHexRGBA_Public_Static_String_Color32_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_CTToHexRGBA_Public_Static_String_Color_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Color32_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Color_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Color32_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Color_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_CTMultiply_Public_Static_Vector2_Vector2_Vector2_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_CTMultiply_Public_Static_Vector3_Vector3_Vector3_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_CTFlatten_Public_Static_Vector3_Vector3_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_CTQuaternion_Public_Static_Quaternion_Vector3_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_CTColorRGB_Public_Static_Color_Vector3_Single_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_CTMultiply_Public_Static_Vector4_Vector4_Vector4_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_CTQuaternion_Public_Static_Quaternion_Vector4_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_CTColorRGBA_Public_Static_Color_Vector4_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_CTVector3_Public_Static_Vector3_Quaternion_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_CTVector4_Public_Static_Vector4_Quaternion_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_CTCorrectLossyScale_Public_Static_Vector3_Canvas_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_CTGetLocalCorners_Public_Static_Void_RectTransform_Il2CppStructArray_1_Vector3_Canvas_Single_Boolean_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_CTGetLocalCorners_Public_Static_Il2CppStructArray_1_Vector3_RectTransform_Canvas_Single_Boolean_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_CTGetScreenCorners_Public_Static_Void_RectTransform_Il2CppStructArray_1_Vector3_Canvas_Single_Boolean_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_CTGetScreenCorners_Public_Static_Il2CppStructArray_1_Vector3_RectTransform_Canvas_Single_Boolean_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_CTGetBounds_Public_Static_Bounds_RectTransform_Single_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_CTSetLeft_Public_Static_Void_RectTransform_Single_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_CTSetRight_Public_Static_Void_RectTransform_Single_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_CTSetTop_Public_Static_Void_RectTransform_Single_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_CTSetBottom_Public_Static_Void_RectTransform_Single_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_CTGetLeft_Public_Static_Single_RectTransform_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_CTGetRight_Public_Static_Single_RectTransform_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_CTGetTop_Public_Static_Single_RectTransform_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_CTGetBottom_Public_Static_Single_RectTransform_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_CTGetLRTB_Public_Static_Vector4_RectTransform_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_CTSetLRTB_Public_Static_Void_RectTransform_Vector4_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_CTFindAll_Public_Static_List_1_GameObject_Component_String_Int32_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_CTFindAll_Public_Static_List_1_T_Component_String_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_CTFind_Public_Static_GameObject_MonoBehaviour_String_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_CTFind_Public_Static_T_MonoBehaviour_String_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_CTFind_Public_Static_GameObject_GameObject_String_0;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_CTFind_Public_Static_T_GameObject_String_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_CTGetBounds_Public_Static_Bounds_GameObject_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_CTFind_Public_Static_Transform_Transform_String_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_CTFind_Public_Static_T_Transform_String_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_CTToPNG_Public_Static_Il2CppStructArray_1_Byte_Sprite_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_CTToJPG_Public_Static_Il2CppStructArray_1_Byte_Sprite_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_CTToTGA_Public_Static_Il2CppStructArray_1_Byte_Sprite_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_CTToEXR_Public_Static_Il2CppStructArray_1_Byte_Sprite_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_CTToPNG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_CTToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_CTToTGA_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_CTToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_CTToSprite_Public_Static_Sprite_Texture2D_Single_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_CTRotate90_Public_Static_Texture2D_Texture2D_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_CTRotate180_Public_Static_Texture2D_Texture2D_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_CTRotate270_Public_Static_Texture2D_Texture2D_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_CTToTexture2D_Public_Static_Texture2D_Texture_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_CTFlipHorizontal_Public_Static_Texture2D_Texture2D_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_CTFlipVertical_Public_Static_Texture2D_Texture2D_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_CTHasActiveClip_Public_Static_Boolean_AudioSource_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_CTAbort_Public_Static_Void_Thread_Boolean_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_CTIsVisibleFrom_Public_Static_Boolean_Renderer_Camera_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_deepSearch_Private_Static_Transform_Transform_String_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_getAllChildren_Private_Static_List_1_Transform_Transform_Int32_List_1_Transform_Int32_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_bytesToFloat_Private_Static_Single_Byte_Byte_0;

		// Token: 0x0200003C RID: 60
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600040D RID: 1037 RVA: 0x000138A8 File Offset: 0x00011AA8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600040E RID: 1038 RVA: 0x000138F4 File Offset: 0x00011AF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032088, XrefRangeEnd = 1032097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CTRemoveChars_b__4_0(string current, char rmChar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(current);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rmChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeMethodInfoPtr__CTRemoveChars_b__4_0_Internal_String_String_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600040F RID: 1039 RVA: 0x0001396C File Offset: 0x00011B6C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique()
			{
				Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr, "<>9");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr, "<>9__4_0");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr, 100663725);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeMethodInfoPtr__CTRemoveChars_b__4_0_Internal_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>.NativeClassPtr, 100663726);
			}

			// Token: 0x06000410 RID: 1040 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000411 RID: 1041 RVA: 0x000139E8 File Offset: 0x00011BE8
			// (set) Token: 0x06000412 RID: 1042 RVA: 0x00013A13 File Offset: 0x00011C13
			public unsafe static ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x06000413 RID: 1043 RVA: 0x00013A28 File Offset: 0x00011C28
			// (set) Token: 0x06000414 RID: 1044 RVA: 0x00013A53 File Offset: 0x00011C53
			public unsafe static Func<string, char, string> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, char, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedObFu3StChStUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000302 RID: 770
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000303 RID: 771
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04000304 RID: 772
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000305 RID: 773
			private static readonly IntPtr NativeMethodInfoPtr__CTRemoveChars_b__4_0_Internal_String_String_Char_0;
		}

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0 : global::Il2CppSystem.Object
		{
			// Token: 0x06000415 RID: 1045 RVA: 0x00013A68 File Offset: 0x00011C68
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000416 RID: 1046 RVA: 0x00013AB4 File Offset: 0x00011CB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032097, XrefRangeEnd = 1032101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CTContainsAny_b__0(string searchTerm)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(searchTerm);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeMethodInfoPtr__CTContainsAny_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000417 RID: 1047 RVA: 0x00013B1C File Offset: 0x00011D1C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0()
			{
				Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0>.NativeClassPtr);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeFieldInfoPtr_str = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0>.NativeClassPtr, "str");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0>.NativeClassPtr, 100663727);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeMethodInfoPtr__CTContainsAny_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0>.NativeClassPtr, 100663728);
			}

			// Token: 0x06000418 RID: 1048 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x06000419 RID: 1049 RVA: 0x00013B84 File Offset: 0x00011D84
			// (set) Token: 0x0600041A RID: 1050 RVA: 0x00013BAD File Offset: 0x00011DAD
			public unsafe string str
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeFieldInfoPtr_str);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt0.NativeFieldInfoPtr_str), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000306 RID: 774
			private static readonly IntPtr NativeFieldInfoPtr_str;

			// Token: 0x04000307 RID: 775
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000308 RID: 776
			private static readonly IntPtr NativeMethodInfoPtr__CTContainsAny_b__0_Internal_Boolean_String_0;
		}

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1 : global::Il2CppSystem.Object
		{
			// Token: 0x0600041B RID: 1051 RVA: 0x00013BD4 File Offset: 0x00011DD4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600041C RID: 1052 RVA: 0x00013C20 File Offset: 0x00011E20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032101, XrefRangeEnd = 1032105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CTContainsAll_b__0(string searchTerm)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(searchTerm);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeMethodInfoPtr__CTContainsAll_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600041D RID: 1053 RVA: 0x00013C88 File Offset: 0x00011E88
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1()
			{
				Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1>.NativeClassPtr);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeFieldInfoPtr_str = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1>.NativeClassPtr, "str");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1>.NativeClassPtr, 100663729);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeMethodInfoPtr__CTContainsAll_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1>.NativeClassPtr, 100663730);
			}

			// Token: 0x0600041E RID: 1054 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x0600041F RID: 1055 RVA: 0x00013CF0 File Offset: 0x00011EF0
			// (set) Token: 0x06000420 RID: 1056 RVA: 0x00013D19 File Offset: 0x00011F19
			public unsafe string str
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeFieldInfoPtr_str);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStstVoBoseSt1.NativeFieldInfoPtr_str), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000309 RID: 777
			private static readonly IntPtr NativeFieldInfoPtr_str;

			// Token: 0x0400030A RID: 778
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400030B RID: 779
			private static readonly IntPtr NativeMethodInfoPtr__CTContainsAll_b__0_Internal_Boolean_String_0;
		}

		// Token: 0x0200003F RID: 63
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass58_0`1")]
		public sealed class __c__DisplayClass58_0<T> : global::Il2CppSystem.Object
		{
			// Token: 0x06000421 RID: 1057 RVA: 0x00013D40 File Offset: 0x00011F40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass58_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__DisplayClass58_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x00013D8C File Offset: 0x00011F8C
			[CallerCount(0)]
			public unsafe T _GetColumn_b__0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__DisplayClass58_0<T>.NativeMethodInfoPtr__GetColumn_b__0_Internal_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06000423 RID: 1059 RVA: 0x00013DEC File Offset: 0x00011FEC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass58_0()
			{
				Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass58_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr);
				ExtensionMethods.__c__DisplayClass58_0<T>.NativeFieldInfoPtr_matrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr, "matrix");
				ExtensionMethods.__c__DisplayClass58_0<T>.NativeFieldInfoPtr_columnNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr, "columnNumber");
				ExtensionMethods.__c__DisplayClass58_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr, 100663731);
				ExtensionMethods.__c__DisplayClass58_0<T>.NativeMethodInfoPtr__GetColumn_b__0_Internal_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass58_0<T>>.NativeClassPtr, 100663732);
			}

			// Token: 0x06000424 RID: 1060 RVA: 0x000027A0 File Offset: 0x000009A0
			public __c__DisplayClass58_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x06000425 RID: 1061 RVA: 0x00013EA4 File Offset: 0x000120A4
			// (set) Token: 0x06000426 RID: 1062 RVA: 0x00013ECD File Offset: 0x000120CD
			public unsafe Il2CppObjectBase matrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass58_0<T>.NativeFieldInfoPtr_matrix);
					return Il2CppObjectBase.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass58_0<T>.NativeFieldInfoPtr_matrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x06000427 RID: 1063 RVA: 0x00013EF4 File Offset: 0x000120F4
			// (set) Token: 0x06000428 RID: 1064 RVA: 0x00013F1C File Offset: 0x0001211C
			public unsafe int columnNumber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass58_0<T>.NativeFieldInfoPtr_columnNumber);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass58_0<T>.NativeFieldInfoPtr_columnNumber)) = value;
				}
			}

			// Token: 0x0400030C RID: 780
			private static readonly IntPtr NativeFieldInfoPtr_matrix;

			// Token: 0x0400030D RID: 781
			private static readonly IntPtr NativeFieldInfoPtr_columnNumber;

			// Token: 0x0400030E RID: 782
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400030F RID: 783
			private static readonly IntPtr NativeMethodInfoPtr__GetColumn_b__0_Internal_T_Int32_0;
		}

		// Token: 0x02000040 RID: 64
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass59_0`1")]
		public sealed class __c__DisplayClass59_0<T> : global::Il2CppSystem.Object
		{
			// Token: 0x06000429 RID: 1065 RVA: 0x00013F40 File Offset: 0x00012140
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass59_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__DisplayClass59_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600042A RID: 1066 RVA: 0x00013F8C File Offset: 0x0001218C
			[CallerCount(0)]
			public unsafe T _GetRow_b__0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__DisplayClass59_0<T>.NativeMethodInfoPtr__GetRow_b__0_Internal_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x0600042B RID: 1067 RVA: 0x00013FEC File Offset: 0x000121EC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass59_0()
			{
				Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass59_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr);
				ExtensionMethods.__c__DisplayClass59_0<T>.NativeFieldInfoPtr_matrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr, "matrix");
				ExtensionMethods.__c__DisplayClass59_0<T>.NativeFieldInfoPtr_rowNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr, "rowNumber");
				ExtensionMethods.__c__DisplayClass59_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr, 100663733);
				ExtensionMethods.__c__DisplayClass59_0<T>.NativeMethodInfoPtr__GetRow_b__0_Internal_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass59_0<T>>.NativeClassPtr, 100663734);
			}

			// Token: 0x0600042C RID: 1068 RVA: 0x000027A0 File Offset: 0x000009A0
			public __c__DisplayClass59_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x0600042D RID: 1069 RVA: 0x000140A4 File Offset: 0x000122A4
			// (set) Token: 0x0600042E RID: 1070 RVA: 0x000140CD File Offset: 0x000122CD
			public unsafe Il2CppObjectBase matrix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass59_0<T>.NativeFieldInfoPtr_matrix);
					return Il2CppObjectBase.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass59_0<T>.NativeFieldInfoPtr_matrix), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x0600042F RID: 1071 RVA: 0x000140F4 File Offset: 0x000122F4
			// (set) Token: 0x06000430 RID: 1072 RVA: 0x0001411C File Offset: 0x0001231C
			public unsafe int rowNumber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass59_0<T>.NativeFieldInfoPtr_rowNumber);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass59_0<T>.NativeFieldInfoPtr_rowNumber)) = value;
				}
			}

			// Token: 0x04000310 RID: 784
			private static readonly IntPtr NativeFieldInfoPtr_matrix;

			// Token: 0x04000311 RID: 785
			private static readonly IntPtr NativeFieldInfoPtr_rowNumber;

			// Token: 0x04000312 RID: 786
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeMethodInfoPtr__GetRow_b__0_Internal_T_Int32_0;
		}

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__66`1")]
		[Serializable]
		public sealed class __c__66<T> : global::Il2CppSystem.Object
		{
			// Token: 0x06000431 RID: 1073 RVA: 0x00014140 File Offset: 0x00012340
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__66()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__66<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x0001418C File Offset: 0x0001238C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032105, XrefRangeEnd = 1032107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _CTToString_b__66_0(T element)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = element;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref element;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__66<T>.NativeMethodInfoPtr__CTToString_b__66_0_Internal_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.Il2CppStringToManaged(intPtr2);
				}
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x0001422C File Offset: 0x0001242C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__66()
			{
				Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__66`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr);
				ExtensionMethods.__c__66<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr, "<>9");
				ExtensionMethods.__c__66<T>.NativeFieldInfoPtr___9__66_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr, "<>9__66_0");
				ExtensionMethods.__c__66<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr, 100663736);
				ExtensionMethods.__c__66<T>.NativeMethodInfoPtr__CTToString_b__66_0_Internal_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__66<T>>.NativeClassPtr, 100663737);
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x000027A0 File Offset: 0x000009A0
			public __c__66(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x06000435 RID: 1077 RVA: 0x000142E4 File Offset: 0x000124E4
			// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001430F File Offset: 0x0001250F
			public unsafe static ExtensionMethods.__c__66<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExtensionMethods.__c__66<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExtensionMethods.__c__66<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExtensionMethods.__c__66<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x06000437 RID: 1079 RVA: 0x00014324 File Offset: 0x00012524
			// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001434F File Offset: 0x0001254F
			public unsafe static Func<T, string> __9__66_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExtensionMethods.__c__66<T>.NativeFieldInfoPtr___9__66_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExtensionMethods.__c__66<T>.NativeFieldInfoPtr___9__66_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeFieldInfoPtr___9__66_0;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeMethodInfoPtr__CTToString_b__66_0_Internal_String_T_0;
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass93_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000439 RID: 1081 RVA: 0x00014364 File Offset: 0x00012564
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600043A RID: 1082 RVA: 0x000143B0 File Offset: 0x000125B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032107, XrefRangeEnd = 1032113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Bounds _CTGetBounds_b__0(RectTransform child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeMethodInfoPtr__CTGetBounds_b__0_Internal_Bounds_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600043B RID: 1083 RVA: 0x00014418 File Offset: 0x00012618
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique()
			{
				Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass93_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeFieldInfoPtr_uiScaleFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr, "uiScaleFactor");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr, "<>9__0");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr, 100663738);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeMethodInfoPtr__CTGetBounds_b__0_Internal_Bounds_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique>.NativeClassPtr, 100663739);
			}

			// Token: 0x0600043C RID: 1084 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x0600043D RID: 1085 RVA: 0x00014494 File Offset: 0x00012694
			// (set) Token: 0x0600043E RID: 1086 RVA: 0x000144BC File Offset: 0x000126BC
			public unsafe float uiScaleFactor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeFieldInfoPtr_uiScaleFactor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeFieldInfoPtr_uiScaleFactor)) = value;
				}
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x0600043F RID: 1087 RVA: 0x000144E0 File Offset: 0x000126E0
			// (set) Token: 0x06000440 RID: 1088 RVA: 0x00014514 File Offset: 0x00012714
			public unsafe Func<RectTransform, Bounds> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RectTransform, Bounds>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedSiuiFu2ReBoUnique.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000318 RID: 792
			private static readonly IntPtr NativeFieldInfoPtr_uiScaleFactor;

			// Token: 0x04000319 RID: 793
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400031A RID: 794
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400031B RID: 795
			private static readonly IntPtr NativeMethodInfoPtr__CTGetBounds_b__0_Internal_Bounds_RectTransform_0;
		}

		// Token: 0x02000043 RID: 67
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass104_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000441 RID: 1089 RVA: 0x0001453C File Offset: 0x0001273C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000442 RID: 1090 RVA: 0x00014588 File Offset: 0x00012788
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1032113, XrefRangeEnd = 1032116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CTFindAll_b__0(GameObject child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__CTFindAll_b__0_Internal_Boolean_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x000145F0 File Offset: 0x000127F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass104_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663740);
				ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__CTFindAll_b__0_Internal_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100663741);
			}

			// Token: 0x06000444 RID: 1092 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000445 RID: 1093 RVA: 0x00014658 File Offset: 0x00012858
			// (set) Token: 0x06000446 RID: 1094 RVA: 0x00014681 File Offset: 0x00012881
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400031C RID: 796
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x0400031D RID: 797
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400031E RID: 798
			private static readonly IntPtr NativeMethodInfoPtr__CTFindAll_b__0_Internal_Boolean_GameObject_0;
		}

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("Crosstales.ExtensionMethods/<>c__DisplayClass105_0`1")]
		public sealed class __c__DisplayClass105_0<T> : global::Il2CppSystem.Object where T : Component
		{
			// Token: 0x06000447 RID: 1095 RVA: 0x000146A8 File Offset: 0x000128A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass105_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass105_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__DisplayClass105_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000448 RID: 1096 RVA: 0x000146F4 File Offset: 0x000128F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _CTFindAll_b__0(T child)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = child;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref child;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExtensionMethods.__c__DisplayClass105_0<T>.NativeMethodInfoPtr__CTFindAll_b__0_Internal_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x0001479C File Offset: 0x0001299C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass105_0()
			{
				Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass105_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr, "<>c__DisplayClass105_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass105_0<T>>.NativeClassPtr);
				ExtensionMethods.__c__DisplayClass105_0<T>.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass105_0<T>>.NativeClassPtr, "name");
				ExtensionMethods.__c__DisplayClass105_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass105_0<T>>.NativeClassPtr, 100663742);
				ExtensionMethods.__c__DisplayClass105_0<T>.NativeMethodInfoPtr__CTFindAll_b__0_Internal_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionMethods.__c__DisplayClass105_0<T>>.NativeClassPtr, 100663743);
			}

			// Token: 0x0600044A RID: 1098 RVA: 0x000027A0 File Offset: 0x000009A0
			public __c__DisplayClass105_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x0600044B RID: 1099 RVA: 0x00014840 File Offset: 0x00012A40
			// (set) Token: 0x0600044C RID: 1100 RVA: 0x00014869 File Offset: 0x00012A69
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass105_0<T>.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionMethods.__c__DisplayClass105_0<T>.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400031F RID: 799
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000320 RID: 800
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000321 RID: 801
			private static readonly IntPtr NativeMethodInfoPtr__CTFindAll_b__0_Internal_Boolean_T_0;
		}

		// Token: 0x02000045 RID: 69
		private sealed class MethodInfoStoreGeneric_CTShuffle_Public_Static_Void_Il2CppArrayBase_1_T_Int32_0<T>
		{
			// Token: 0x04000322 RID: 802
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTShuffle_Public_Static_Void_Il2CppArrayBase_1_T_Int32_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000046 RID: 70
		private sealed class MethodInfoStoreGeneric_CTDump_Public_Static_String_Il2CppArrayBase_1_T_String_String_Boolean_String_0<T>
		{
			// Token: 0x04000323 RID: 803
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_Il2CppArrayBase_1_T_String_String_Boolean_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000047 RID: 71
		private sealed class MethodInfoStoreGeneric_CTToStringArray_Public_Static_Il2CppStringArray_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000324 RID: 804
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTToStringArray_Public_Static_Il2CppStringArray_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000048 RID: 72
		private sealed class MethodInfoStoreGeneric_GetColumn_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0<T>
		{
			// Token: 0x04000325 RID: 805
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_GetColumn_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000049 RID: 73
		private sealed class MethodInfoStoreGeneric_GetRow_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0<T>
		{
			// Token: 0x04000326 RID: 806
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_GetRow_Public_Static_Il2CppArrayBase_1_T_Il2CppObjectBase_Int32_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004A RID: 74
		private sealed class MethodInfoStoreGeneric_CTShuffle_Public_Static_Void_IList_1_T_Int32_0<T>
		{
			// Token: 0x04000327 RID: 807
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTShuffle_Public_Static_Void_IList_1_T_Int32_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004B RID: 75
		private sealed class MethodInfoStoreGeneric_CTDump_Public_Static_String_IList_1_T_String_String_Boolean_String_0<T>
		{
			// Token: 0x04000328 RID: 808
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IList_1_T_String_String_Boolean_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004C RID: 76
		private sealed class MethodInfoStoreGeneric_CTToString_Public_Static_List_1_String_IList_1_T_0<T>
		{
			// Token: 0x04000329 RID: 809
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTToString_Public_Static_List_1_String_IList_1_T_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004D RID: 77
		private sealed class MethodInfoStoreGeneric_CTDump_Public_Static_String_IDictionary_2_K_V_String_String_Boolean_String_0<K, V>
		{
			// Token: 0x0400032A RID: 810
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTDump_Public_Static_String_IDictionary_2_K_V_String_String_Boolean_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200004E RID: 78
		private sealed class MethodInfoStoreGeneric_CTAddRange_Public_Static_Void_IDictionary_2_K_V_IDictionary_2_K_V_0<K, V>
		{
			// Token: 0x0400032B RID: 811
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTAddRange_Public_Static_Void_IDictionary_2_K_V_IDictionary_2_K_V_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_CTFindAll_Public_Static_List_1_T_Component_String_0<T>
		{
			// Token: 0x0400032C RID: 812
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTFindAll_Public_Static_List_1_T_Component_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000050 RID: 80
		private sealed class MethodInfoStoreGeneric_CTFind_Public_Static_T_MonoBehaviour_String_0<T>
		{
			// Token: 0x0400032D RID: 813
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_T_MonoBehaviour_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000051 RID: 81
		private sealed class MethodInfoStoreGeneric_CTFind_Public_Static_T_GameObject_String_0<T>
		{
			// Token: 0x0400032E RID: 814
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_T_GameObject_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000052 RID: 82
		private sealed class MethodInfoStoreGeneric_CTFind_Public_Static_T_Transform_String_0<T>
		{
			// Token: 0x0400032F RID: 815
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExtensionMethods.NativeMethodInfoPtr_CTFind_Public_Static_T_Transform_String_0, Il2CppClassPointerStore<ExtensionMethods>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
