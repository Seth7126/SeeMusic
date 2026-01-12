using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json
{
	// Token: 0x02000017 RID: 23
	public static class JsonConvert : Object
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003614 File Offset: 0x00001814
		public unsafe static Func<JsonSerializerSettings> DefaultSettings
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878238, XrefRangeEnd = 878242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_get_DefaultSettings_Public_Static_get_Func_1_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<JsonSerializerSettings>>(intPtr3) : null;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000365C File Offset: 0x0000185C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878242, XrefRangeEnd = 878246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000036AC File Offset: 0x000018AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878246, XrefRangeEnd = 878263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000036FC File Offset: 0x000018FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878275, RefRangeEnd = 878277, XrefRangeStart = 878263, XrefRangeEnd = 878275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(float value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref floatFormatHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quoteChar;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Internal_Static_String_Single_FloatFormatHandling_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003784 File Offset: 0x00001984
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878287, RefRangeEnd = 878289, XrefRangeStart = 878277, XrefRangeEnd = 878287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EnsureFloatFormat(double value, string text, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref floatFormatHandling;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quoteChar;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_EnsureFloatFormat_Private_Static_String_Double_String_FloatFormatHandling_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003824 File Offset: 0x00001A24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878301, RefRangeEnd = 878303, XrefRangeStart = 878289, XrefRangeEnd = 878301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(double value, FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref floatFormatHandling;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quoteChar;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Internal_Static_String_Double_FloatFormatHandling_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000038AC File Offset: 0x00001AAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878316, RefRangeEnd = 878318, XrefRangeStart = 878303, XrefRangeEnd = 878316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EnsureDecimalPlace(double value, string text)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_EnsureDecimalPlace_Private_Static_String_Double_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003914 File Offset: 0x00001B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878318, XrefRangeEnd = 878322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EnsureDecimalPlace(string text)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_EnsureDecimalPlace_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003968 File Offset: 0x00001B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878322, XrefRangeEnd = 878337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000039B8 File Offset: 0x00001BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878337, XrefRangeEnd = 878347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003A0C File Offset: 0x00001C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878347, XrefRangeEnd = 878354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(string value, char delimiter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delimiter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_String_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003A74 File Offset: 0x00001C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878354, XrefRangeEnd = 878358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(string value, char delimiter, StringEscapeHandling stringEscapeHandling)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delimiter;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stringEscapeHandling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_String_Char_StringEscapeHandling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003AF0 File Offset: 0x00001CF0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 878366, RefRangeEnd = 878373, XrefRangeStart = 878358, XrefRangeEnd = 878366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObject(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003B44 File Offset: 0x00001D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878390, RefRangeEnd = 878391, XrefRangeStart = 878373, XrefRangeEnd = 878390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObject(Object value, Formatting formatting, Il2CppReferenceArray<JsonConverter> converters = null)
		{
			if (converters == null)
			{
				converters = new Il2CppReferenceArray<JsonConverter>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatting;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Formatting_Il2CppReferenceArray_1_JsonConverter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003BD8 File Offset: 0x00001DD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878400, RefRangeEnd = 878402, XrefRangeStart = 878391, XrefRangeEnd = 878400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObject(Object value, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003C44 File Offset: 0x00001E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878402, XrefRangeEnd = 878408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObject(Object value, Type type, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Type_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003CC8 File Offset: 0x00001EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878412, RefRangeEnd = 878413, XrefRangeStart = 878408, XrefRangeEnd = 878412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObject(Object value, Formatting formatting, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatting;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Formatting_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003D48 File Offset: 0x00001F48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878420, RefRangeEnd = 878422, XrefRangeStart = 878413, XrefRangeEnd = 878420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObject(Object value, Type type, Formatting formatting, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatting;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Type_Formatting_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003DE0 File Offset: 0x00001FE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 878457, RefRangeEnd = 878461, XrefRangeStart = 878422, XrefRangeEnd = 878457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string SerializeObjectInternal(Object value, Type type, JsonSerializer jsonSerializer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(jsonSerializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_SerializeObjectInternal_Private_Static_String_Object_Type_JsonSerializer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003E64 File Offset: 0x00002064
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 878464, RefRangeEnd = 878474, XrefRangeStart = 878461, XrefRangeEnd = 878464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DeserializeObject<T>(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.MethodInfoStoreGeneric_DeserializeObject_Public_Static_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003EBC File Offset: 0x000020BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878474, XrefRangeEnd = 878483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DeserializeObject<T>(string value, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.MethodInfoStoreGeneric_DeserializeObject_Public_Static_T_String_JsonSerializerSettings_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003F2C File Offset: 0x0000212C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878515, RefRangeEnd = 878516, XrefRangeStart = 878483, XrefRangeEnd = 878515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object DeserializeObject(string value, Type type, JsonSerializerSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConvert.NativeMethodInfoPtr_DeserializeObject_Public_Static_Object_String_Type_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003FBA File Offset: 0x000021BA
		public static string SerializeObject(Object value, Formatting formatting, params JsonConverter[] converters)
		{
			return JsonConvert.SerializeObject(value, formatting, new Il2CppReferenceArray<JsonConverter>(converters));
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003FD4 File Offset: 0x000021D4
		// Note: this type is marked as 'beforefieldinit'.
		static JsonConvert()
		{
			Il2CppClassPointerStore<JsonConvert>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonConvert");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr);
			JsonConvert.NativeFieldInfoPtr_field_Private_Static_Func_1_JsonSerializerSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "<DefaultSettings>k__BackingField");
			JsonConvert.NativeFieldInfoPtr_True = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "True");
			JsonConvert.NativeFieldInfoPtr_False = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "False");
			JsonConvert.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "Null");
			JsonConvert.NativeFieldInfoPtr_Undefined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "Undefined");
			JsonConvert.NativeFieldInfoPtr_PositiveInfinity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "PositiveInfinity");
			JsonConvert.NativeFieldInfoPtr_NegativeInfinity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "NegativeInfinity");
			JsonConvert.NativeFieldInfoPtr_NaN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, "NaN");
			JsonConvert.NativeMethodInfoPtr_get_DefaultSettings_Public_Static_get_Func_1_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663323);
			JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663324);
			JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663325);
			JsonConvert.NativeMethodInfoPtr_ToString_Internal_Static_String_Single_FloatFormatHandling_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663326);
			JsonConvert.NativeMethodInfoPtr_EnsureFloatFormat_Private_Static_String_Double_String_FloatFormatHandling_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663327);
			JsonConvert.NativeMethodInfoPtr_ToString_Internal_Static_String_Double_FloatFormatHandling_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663328);
			JsonConvert.NativeMethodInfoPtr_EnsureDecimalPlace_Private_Static_String_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663329);
			JsonConvert.NativeMethodInfoPtr_EnsureDecimalPlace_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663330);
			JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663331);
			JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663332);
			JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663333);
			JsonConvert.NativeMethodInfoPtr_ToString_Public_Static_String_String_Char_StringEscapeHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663334);
			JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663335);
			JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Formatting_Il2CppReferenceArray_1_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663336);
			JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663337);
			JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Type_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663338);
			JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Formatting_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663339);
			JsonConvert.NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Type_Formatting_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663340);
			JsonConvert.NativeMethodInfoPtr_SerializeObjectInternal_Private_Static_String_Object_Type_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663341);
			JsonConvert.NativeMethodInfoPtr_DeserializeObject_Public_Static_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663342);
			JsonConvert.NativeMethodInfoPtr_DeserializeObject_Public_Static_T_String_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663343);
			JsonConvert.NativeMethodInfoPtr_DeserializeObject_Public_Static_Object_String_Type_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConvert>.NativeClassPtr, 100663344);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonConvert(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000425C File Offset: 0x0000245C
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00004287 File Offset: 0x00002487
		public unsafe static Func<JsonSerializerSettings> field_Private_Static_Func_1_JsonSerializerSettings_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_field_Private_Static_Func_1_JsonSerializerSettings_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonSerializerSettings>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_field_Private_Static_Func_1_JsonSerializerSettings_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000429C File Offset: 0x0000249C
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000042BC File Offset: 0x000024BC
		public unsafe static string True
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_True, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_True, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000042D4 File Offset: 0x000024D4
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000042F4 File Offset: 0x000024F4
		public unsafe static string False
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_False, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_False, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000430C File Offset: 0x0000250C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000432C File Offset: 0x0000252C
		public unsafe static string Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_Null, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004344 File Offset: 0x00002544
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004364 File Offset: 0x00002564
		public unsafe static string Undefined
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_Undefined, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_Undefined, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000437C File Offset: 0x0000257C
		// (set) Token: 0x0600007E RID: 126 RVA: 0x0000439C File Offset: 0x0000259C
		public unsafe static string PositiveInfinity
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_PositiveInfinity, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_PositiveInfinity, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000043B4 File Offset: 0x000025B4
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000043D4 File Offset: 0x000025D4
		public unsafe static string NegativeInfinity
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_NegativeInfinity, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_NegativeInfinity, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000043EC File Offset: 0x000025EC
		// (set) Token: 0x06000082 RID: 130 RVA: 0x0000440C File Offset: 0x0000260C
		public unsafe static string NaN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonConvert.NativeFieldInfoPtr_NaN, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonConvert.NativeFieldInfoPtr_NaN, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Func_1_JsonSerializerSettings_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_True;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeFieldInfoPtr_False;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeFieldInfoPtr_Undefined;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_PositiveInfinity;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_NegativeInfinity;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_NaN;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultSettings_Public_Static_get_Func_1_JsonSerializerSettings_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Boolean_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Char_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Static_String_Single_FloatFormatHandling_Char_Boolean_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_EnsureFloatFormat_Private_Static_String_Double_String_FloatFormatHandling_Char_Boolean_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Static_String_Double_FloatFormatHandling_Char_Boolean_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_EnsureDecimalPlace_Private_Static_String_Double_String_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_EnsureDecimalPlace_Private_Static_String_String_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Decimal_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_String_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_String_Char_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_String_Char_StringEscapeHandling_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Formatting_Il2CppReferenceArray_1_JsonConverter_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_JsonSerializerSettings_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Type_JsonSerializerSettings_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Formatting_JsonSerializerSettings_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObject_Public_Static_String_Object_Type_Formatting_JsonSerializerSettings_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_SerializeObjectInternal_Private_Static_String_Object_Type_JsonSerializer_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Public_Static_T_String_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Public_Static_T_String_JsonSerializerSettings_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeObject_Public_Static_Object_String_Type_JsonSerializerSettings_0;

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_DeserializeObject_Public_Static_T_String_0<T>
		{
			// Token: 0x04000069 RID: 105
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonConvert.NativeMethodInfoPtr_DeserializeObject_Public_Static_T_String_0, Il2CppClassPointerStore<JsonConvert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000019 RID: 25
		private sealed class MethodInfoStoreGeneric_DeserializeObject_Public_Static_T_String_JsonSerializerSettings_0<T>
		{
			// Token: 0x0400006A RID: 106
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonConvert.NativeMethodInfoPtr_DeserializeObject_Public_Static_T_String_JsonSerializerSettings_0, Il2CppClassPointerStore<JsonConvert>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
