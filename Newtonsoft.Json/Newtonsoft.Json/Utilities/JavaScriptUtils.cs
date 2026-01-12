using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000084 RID: 132
	public static class JavaScriptUtils : Object
	{
		// Token: 0x060006A2 RID: 1698 RVA: 0x00024EC4 File Offset: 0x000230C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885618, RefRangeEnd = 885619, XrefRangeStart = 885614, XrefRangeEnd = 885618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<bool> GetCharEscapeFlags(StringEscapeHandling stringEscapeHandling, char quoteChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stringEscapeHandling;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quoteChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_GetCharEscapeFlags_Public_Static_Il2CppStructArray_1_Boolean_StringEscapeHandling_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00024F30 File Offset: 0x00023130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885621, RefRangeEnd = 885622, XrefRangeStart = 885619, XrefRangeEnd = 885621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldEscapeJavaScriptString(string s, Il2CppStructArray<bool> charEscapeFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(charEscapeFlags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_ShouldEscapeJavaScriptString_Public_Static_Boolean_String_Il2CppStructArray_1_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00024FA0 File Offset: 0x000231A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 885718, RefRangeEnd = 885720, XrefRangeStart = 885622, XrefRangeEnd = 885718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteEscapedJavaScriptString(TextWriter writer, string s, char delimiter, bool appendDelimiters, Il2CppStructArray<bool> charEscapeFlags, StringEscapeHandling stringEscapeHandling, IArrayPool<char> bufferPool, ref Il2CppStructArray<char> writeBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delimiter;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendDelimiters;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(charEscapeFlags);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stringEscapeHandling;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufferPool);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(writeBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_WriteEscapedJavaScriptString_Public_Static_Void_TextWriter_String_Char_Boolean_Il2CppStructArray_1_Boolean_StringEscapeHandling_IArrayPool_1_Char_byref_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00025084 File Offset: 0x00023284
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 885756, RefRangeEnd = 885761, XrefRangeStart = 885720, XrefRangeEnd = 885756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters, StringEscapeHandling stringEscapeHandling)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delimiter;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendDelimiters;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stringEscapeHandling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_ToEscapedJavaScriptString_Public_Static_String_String_Char_Boolean_StringEscapeHandling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00025110 File Offset: 0x00023310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885761, XrefRangeEnd = 885762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FirstCharToEscape(string s, Il2CppStructArray<bool> charEscapeFlags, StringEscapeHandling stringEscapeHandling)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(charEscapeFlags);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stringEscapeHandling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_FirstCharToEscape_Private_Static_Int32_String_Il2CppStructArray_1_Boolean_StringEscapeHandling_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00025194 File Offset: 0x00023394
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885826, RefRangeEnd = 885829, XrefRangeStart = 885762, XrefRangeEnd = 885826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetDateFromConstructorJson(JsonReader reader, out DateTime dateTime, out string errorMessage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dateTime;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_TryGetDateFromConstructorJson_Public_Static_Boolean_JsonReader_byref_DateTime_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			errorMessage = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00025228 File Offset: 0x00023428
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885839, RefRangeEnd = 885842, XrefRangeStart = 885829, XrefRangeEnd = 885839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetDateConstructorValue(JsonReader reader, out Nullable<long> integer, out string errorMessage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(JavaScriptUtils.NativeMethodInfoPtr_TryGetDateConstructorValue_Private_Static_Boolean_JsonReader_byref_Nullable_1_Int64_byref_String_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			integer = ((intPtr5 == 0) ? null : new Nullable(intPtr5));
			errorMessage = IL2CPP.Il2CppStringToManaged(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000252D8 File Offset: 0x000234D8
		// Note: this type is marked as 'beforefieldinit'.
		static JavaScriptUtils()
		{
			Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "JavaScriptUtils");
			JavaScriptUtils.NativeFieldInfoPtr_SingleQuoteCharEscapeFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, "SingleQuoteCharEscapeFlags");
			JavaScriptUtils.NativeFieldInfoPtr_DoubleQuoteCharEscapeFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, "DoubleQuoteCharEscapeFlags");
			JavaScriptUtils.NativeFieldInfoPtr_HtmlCharEscapeFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, "HtmlCharEscapeFlags");
			JavaScriptUtils.NativeMethodInfoPtr_GetCharEscapeFlags_Public_Static_Il2CppStructArray_1_Boolean_StringEscapeHandling_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664125);
			JavaScriptUtils.NativeMethodInfoPtr_ShouldEscapeJavaScriptString_Public_Static_Boolean_String_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664126);
			JavaScriptUtils.NativeMethodInfoPtr_WriteEscapedJavaScriptString_Public_Static_Void_TextWriter_String_Char_Boolean_Il2CppStructArray_1_Boolean_StringEscapeHandling_IArrayPool_1_Char_byref_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664127);
			JavaScriptUtils.NativeMethodInfoPtr_ToEscapedJavaScriptString_Public_Static_String_String_Char_Boolean_StringEscapeHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664128);
			JavaScriptUtils.NativeMethodInfoPtr_FirstCharToEscape_Private_Static_Int32_String_Il2CppStructArray_1_Boolean_StringEscapeHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664129);
			JavaScriptUtils.NativeMethodInfoPtr_TryGetDateFromConstructorJson_Public_Static_Boolean_JsonReader_byref_DateTime_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664130);
			JavaScriptUtils.NativeMethodInfoPtr_TryGetDateConstructorValue_Private_Static_Boolean_JsonReader_byref_Nullable_1_Int64_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaScriptUtils>.NativeClassPtr, 100664131);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JavaScriptUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x000253C8 File Offset: 0x000235C8
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x000253F3 File Offset: 0x000235F3
		public unsafe static Il2CppStructArray<bool> SingleQuoteCharEscapeFlags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JavaScriptUtils.NativeFieldInfoPtr_SingleQuoteCharEscapeFlags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JavaScriptUtils.NativeFieldInfoPtr_SingleQuoteCharEscapeFlags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00025408 File Offset: 0x00023608
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00025433 File Offset: 0x00023633
		public unsafe static Il2CppStructArray<bool> DoubleQuoteCharEscapeFlags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JavaScriptUtils.NativeFieldInfoPtr_DoubleQuoteCharEscapeFlags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JavaScriptUtils.NativeFieldInfoPtr_DoubleQuoteCharEscapeFlags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00025448 File Offset: 0x00023648
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00025473 File Offset: 0x00023673
		public unsafe static Il2CppStructArray<bool> HtmlCharEscapeFlags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JavaScriptUtils.NativeFieldInfoPtr_HtmlCharEscapeFlags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JavaScriptUtils.NativeFieldInfoPtr_HtmlCharEscapeFlags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeFieldInfoPtr_SingleQuoteCharEscapeFlags;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeFieldInfoPtr_DoubleQuoteCharEscapeFlags;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeFieldInfoPtr_HtmlCharEscapeFlags;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeMethodInfoPtr_GetCharEscapeFlags_Public_Static_Il2CppStructArray_1_Boolean_StringEscapeHandling_Char_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_ShouldEscapeJavaScriptString_Public_Static_Boolean_String_Il2CppStructArray_1_Boolean_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_WriteEscapedJavaScriptString_Public_Static_Void_TextWriter_String_Char_Boolean_Il2CppStructArray_1_Boolean_StringEscapeHandling_IArrayPool_1_Char_byref_Il2CppStructArray_1_Char_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_ToEscapedJavaScriptString_Public_Static_String_String_Char_Boolean_StringEscapeHandling_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_FirstCharToEscape_Private_Static_Int32_String_Il2CppStructArray_1_Boolean_StringEscapeHandling_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDateFromConstructorJson_Public_Static_Boolean_JsonReader_byref_DateTime_byref_String_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDateConstructorValue_Private_Static_Boolean_JsonReader_byref_Nullable_1_Int64_byref_String_0;
	}
}
