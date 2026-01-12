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

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B1 RID: 177
	public static class StringUtils : Object
	{
		// Token: 0x060007E0 RID: 2016 RVA: 0x0002BC6C File Offset: 0x00029E6C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 887137, RefRangeEnd = 887165, XrefRangeStart = 887136, XrefRangeEnd = 887137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullOrEmpty(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002BCC4 File Offset: 0x00029EC4
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 887183, RefRangeEnd = 887209, XrefRangeStart = 887165, XrefRangeEnd = 887183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatWith(this string format, IFormatProvider provider, Object arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002BD48 File Offset: 0x00029F48
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 887231, RefRangeEnd = 887249, XrefRangeStart = 887209, XrefRangeEnd = 887231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatWith(this string format, IFormatProvider provider, Object arg0, Object arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0002BDE4 File Offset: 0x00029FE4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 887275, RefRangeEnd = 887281, XrefRangeStart = 887249, XrefRangeEnd = 887275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatWith(this string format, IFormatProvider provider, Object arg0, Object arg1, Object arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002BE98 File Offset: 0x0002A098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887281, XrefRangeEnd = 887311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatWith(this string format, IFormatProvider provider, Object arg0, Object arg1, Object arg2, Object arg3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002BF64 File Offset: 0x0002A164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887311, XrefRangeEnd = 887320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatWith(this string format, IFormatProvider provider, Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_FormatWith_Private_Static_String_String_IFormatProvider_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002BFFC File Offset: 0x0002A1FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887320, XrefRangeEnd = 887332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StringWriter CreateStringWriter(int capacity)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_CreateStringWriter_Public_Static_StringWriter_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringWriter>(intPtr3) : null;
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002C058 File Offset: 0x0002A258
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887332, RefRangeEnd = 887333, XrefRangeStart = 887332, XrefRangeEnd = 887332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ToCharAsUnicode(char c, Il2CppStructArray<char> buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_ToCharAsUnicode_Public_Static_Void_Char_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x0002C0B8 File Offset: 0x0002A2B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887341, RefRangeEnd = 887342, XrefRangeStart = 887333, XrefRangeEnd = 887341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TSource ForgivingCaseSensitiveFind<TSource>(this IEnumerable<TSource> source, Func<TSource, string> valueSelector, string testValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(testValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.MethodInfoStoreGeneric_ForgivingCaseSensitiveFind_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_String_String_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSource>(intPtr, false, true);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002C140 File Offset: 0x0002A340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887362, RefRangeEnd = 887363, XrefRangeStart = 887342, XrefRangeEnd = 887362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToCamelCase(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_ToCamelCase_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002C194 File Offset: 0x0002A394
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887371, RefRangeEnd = 887373, XrefRangeStart = 887363, XrefRangeEnd = 887371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToLower(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_ToLower_Private_Static_Char_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0002C1E8 File Offset: 0x0002A3E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887374, RefRangeEnd = 887375, XrefRangeStart = 887373, XrefRangeEnd = 887374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToSnakeCase(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_ToSnakeCase_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0002C23C File Offset: 0x0002A43C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887376, RefRangeEnd = 887377, XrefRangeStart = 887375, XrefRangeEnd = 887376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToKebabCase(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_ToKebabCase_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0002C290 File Offset: 0x0002A490
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887412, RefRangeEnd = 887414, XrefRangeStart = 887377, XrefRangeEnd = 887412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToSeparatedCase(string s, char separator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_ToSeparatedCase_Private_Static_String_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0002C2F8 File Offset: 0x0002A4F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887418, RefRangeEnd = 887420, XrefRangeStart = 887414, XrefRangeEnd = 887418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHighSurrogate(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_IsHighSurrogate_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0002C34C File Offset: 0x0002A54C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887424, RefRangeEnd = 887426, XrefRangeStart = 887420, XrefRangeEnd = 887424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLowSurrogate(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_IsLowSurrogate_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002C3A0 File Offset: 0x0002A5A0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 887428, RefRangeEnd = 887435, XrefRangeStart = 887426, XrefRangeEnd = 887428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf(string s, char c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002C40C File Offset: 0x0002A60C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887435, RefRangeEnd = 887436, XrefRangeStart = 887435, XrefRangeEnd = 887435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWith(this string source, char value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0002C478 File Offset: 0x0002A678
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 887436, RefRangeEnd = 887437, XrefRangeStart = 887436, XrefRangeEnd = 887436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWith(this string source, char value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002C4E4 File Offset: 0x0002A6E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887474, RefRangeEnd = 887476, XrefRangeStart = 887437, XrefRangeEnd = 887474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Trim(this string s, int start, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.NativeMethodInfoPtr_Trim_Public_Static_String_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002C55D File Offset: 0x0002A75D
		public static string FormatWith(string format, IFormatProvider provider, params Object[] args)
		{
			return format.FormatWith(provider, new Il2CppReferenceArray<Object>(args));
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002C578 File Offset: 0x0002A778
		// Note: this type is marked as 'beforefieldinit'.
		static StringUtils()
		{
			Il2CppClassPointerStore<StringUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "StringUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringUtils>.NativeClassPtr);
			StringUtils.NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664288);
			StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664289);
			StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664290);
			StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664291);
			StringUtils.NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664292);
			StringUtils.NativeMethodInfoPtr_FormatWith_Private_Static_String_String_IFormatProvider_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664293);
			StringUtils.NativeMethodInfoPtr_CreateStringWriter_Public_Static_StringWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664294);
			StringUtils.NativeMethodInfoPtr_ToCharAsUnicode_Public_Static_Void_Char_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664295);
			StringUtils.NativeMethodInfoPtr_ForgivingCaseSensitiveFind_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664296);
			StringUtils.NativeMethodInfoPtr_ToCamelCase_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664297);
			StringUtils.NativeMethodInfoPtr_ToLower_Private_Static_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664298);
			StringUtils.NativeMethodInfoPtr_ToSnakeCase_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664299);
			StringUtils.NativeMethodInfoPtr_ToKebabCase_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664300);
			StringUtils.NativeMethodInfoPtr_ToSeparatedCase_Private_Static_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664301);
			StringUtils.NativeMethodInfoPtr_IsHighSurrogate_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664302);
			StringUtils.NativeMethodInfoPtr_IsLowSurrogate_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664303);
			StringUtils.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664304);
			StringUtils.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664305);
			StringUtils.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664306);
			StringUtils.NativeMethodInfoPtr_Trim_Public_Static_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, 100664307);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00002B3B File Offset: 0x00000D3B
		public StringUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_IsNullOrEmpty_Public_Static_Boolean_String_0;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_0;

		// Token: 0x04000630 RID: 1584
		private static readonly IntPtr NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_0;

		// Token: 0x04000631 RID: 1585
		private static readonly IntPtr NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_Object_0;

		// Token: 0x04000632 RID: 1586
		private static readonly IntPtr NativeMethodInfoPtr_FormatWith_Public_Static_String_String_IFormatProvider_Object_Object_Object_Object_0;

		// Token: 0x04000633 RID: 1587
		private static readonly IntPtr NativeMethodInfoPtr_FormatWith_Private_Static_String_String_IFormatProvider_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000634 RID: 1588
		private static readonly IntPtr NativeMethodInfoPtr_CreateStringWriter_Public_Static_StringWriter_Int32_0;

		// Token: 0x04000635 RID: 1589
		private static readonly IntPtr NativeMethodInfoPtr_ToCharAsUnicode_Public_Static_Void_Char_Il2CppStructArray_1_Char_0;

		// Token: 0x04000636 RID: 1590
		private static readonly IntPtr NativeMethodInfoPtr_ForgivingCaseSensitiveFind_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_String_String_0;

		// Token: 0x04000637 RID: 1591
		private static readonly IntPtr NativeMethodInfoPtr_ToCamelCase_Public_Static_String_String_0;

		// Token: 0x04000638 RID: 1592
		private static readonly IntPtr NativeMethodInfoPtr_ToLower_Private_Static_Char_Char_0;

		// Token: 0x04000639 RID: 1593
		private static readonly IntPtr NativeMethodInfoPtr_ToSnakeCase_Public_Static_String_String_0;

		// Token: 0x0400063A RID: 1594
		private static readonly IntPtr NativeMethodInfoPtr_ToKebabCase_Public_Static_String_String_0;

		// Token: 0x0400063B RID: 1595
		private static readonly IntPtr NativeMethodInfoPtr_ToSeparatedCase_Private_Static_String_String_Char_0;

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeMethodInfoPtr_IsHighSurrogate_Public_Static_Boolean_Char_0;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeMethodInfoPtr_IsLowSurrogate_Public_Static_Boolean_Char_0;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_String_Char_0;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_String_Char_0;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_String_Char_0;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_Static_String_String_Int32_Int32_0;

		// Token: 0x020000B2 RID: 178
		public enum SeparatedCaseState
		{
			// Token: 0x04000643 RID: 1603
			Start,
			// Token: 0x04000644 RID: 1604
			Lower,
			// Token: 0x04000645 RID: 1605
			Upper,
			// Token: 0x04000646 RID: 1606
			NewWord
		}

		// Token: 0x020000B3 RID: 179
		[ObfuscatedName("Newtonsoft.Json.Utilities.StringUtils/<>c__DisplayClass14_0`1")]
		public sealed class __c__DisplayClass14_0<TSource> : Object
		{
			// Token: 0x060007F7 RID: 2039 RVA: 0x0002C738 File Offset: 0x0002A938
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass14_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringUtils.__c__DisplayClass14_0<TSource>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007F8 RID: 2040 RVA: 0x0002C784 File Offset: 0x0002A984
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887132, XrefRangeEnd = 887134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ForgivingCaseSensitiveFind_b__0(TSource s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TSource).IsValueType)
					{
						TSource tsource = s;
						intPtr = ((tsource is string) ? IL2CPP.ManagedStringToIl2Cpp(tsource as string) : IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref s;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StringUtils.__c__DisplayClass14_0<TSource>.NativeMethodInfoPtr__ForgivingCaseSensitiveFind_b__0_Internal_Boolean_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060007F9 RID: 2041 RVA: 0x0002C82C File Offset: 0x0002AA2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887134, XrefRangeEnd = 887136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ForgivingCaseSensitiveFind_b__1(TSource s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TSource).IsValueType)
					{
						TSource tsource = s;
						intPtr = ((tsource is string) ? IL2CPP.ManagedStringToIl2Cpp(tsource as string) : IL2CPP.Il2CppObjectBaseToPtr(tsource as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref s;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StringUtils.__c__DisplayClass14_0<TSource>.NativeMethodInfoPtr__ForgivingCaseSensitiveFind_b__1_Internal_Boolean_TSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return *IL2CPP.il2cpp_object_unbox(intPtr2);
				}
			}

			// Token: 0x060007FA RID: 2042 RVA: 0x0002C8D4 File Offset: 0x0002AAD4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass14_0()
			{
				Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StringUtils>.NativeClassPtr, "<>c__DisplayClass14_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr);
				StringUtils.__c__DisplayClass14_0<TSource>.NativeFieldInfoPtr_valueSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr, "valueSelector");
				StringUtils.__c__DisplayClass14_0<TSource>.NativeFieldInfoPtr_testValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr, "testValue");
				StringUtils.__c__DisplayClass14_0<TSource>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr, 100664308);
				StringUtils.__c__DisplayClass14_0<TSource>.NativeMethodInfoPtr__ForgivingCaseSensitiveFind_b__0_Internal_Boolean_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr, 100664309);
				StringUtils.__c__DisplayClass14_0<TSource>.NativeMethodInfoPtr__ForgivingCaseSensitiveFind_b__1_Internal_Boolean_TSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringUtils.__c__DisplayClass14_0<TSource>>.NativeClassPtr, 100664310);
			}

			// Token: 0x060007FB RID: 2043 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass14_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000218 RID: 536
			// (get) Token: 0x060007FC RID: 2044 RVA: 0x0002C9A0 File Offset: 0x0002ABA0
			// (set) Token: 0x060007FD RID: 2045 RVA: 0x0002C9D4 File Offset: 0x0002ABD4
			public unsafe Func<TSource, string> valueSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringUtils.__c__DisplayClass14_0<TSource>.NativeFieldInfoPtr_valueSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSource, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringUtils.__c__DisplayClass14_0<TSource>.NativeFieldInfoPtr_valueSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000219 RID: 537
			// (get) Token: 0x060007FE RID: 2046 RVA: 0x0002C9FC File Offset: 0x0002ABFC
			// (set) Token: 0x060007FF RID: 2047 RVA: 0x0002CA25 File Offset: 0x0002AC25
			public unsafe string testValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringUtils.__c__DisplayClass14_0<TSource>.NativeFieldInfoPtr_testValue);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringUtils.__c__DisplayClass14_0<TSource>.NativeFieldInfoPtr_testValue), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000647 RID: 1607
			private static readonly IntPtr NativeFieldInfoPtr_valueSelector;

			// Token: 0x04000648 RID: 1608
			private static readonly IntPtr NativeFieldInfoPtr_testValue;

			// Token: 0x04000649 RID: 1609
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400064A RID: 1610
			private static readonly IntPtr NativeMethodInfoPtr__ForgivingCaseSensitiveFind_b__0_Internal_Boolean_TSource_0;

			// Token: 0x0400064B RID: 1611
			private static readonly IntPtr NativeMethodInfoPtr__ForgivingCaseSensitiveFind_b__1_Internal_Boolean_TSource_0;
		}

		// Token: 0x020000B4 RID: 180
		private sealed class MethodInfoStoreGeneric_ForgivingCaseSensitiveFind_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_String_String_0<TSource>
		{
			// Token: 0x0400064C RID: 1612
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(StringUtils.NativeMethodInfoPtr_ForgivingCaseSensitiveFind_Public_Static_TSource_IEnumerable_1_TSource_Func_2_TSource_String_String_0, Il2CppClassPointerStore<StringUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}
	}
}
