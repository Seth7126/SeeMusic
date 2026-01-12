using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B0 RID: 176
	public static class StringReferenceExtensions : Object
	{
		// Token: 0x060007DB RID: 2011 RVA: 0x0002BA78 File Offset: 0x00029C78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887124, XrefRangeEnd = 887128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOf(this StringReference s, char c, int startIndex, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReferenceExtensions.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_StringReference_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0002BB10 File Offset: 0x00029D10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887128, XrefRangeEnd = 887130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWith(this StringReference s, string text)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReferenceExtensions.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_StringReference_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0002BB88 File Offset: 0x00029D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 887130, XrefRangeEnd = 887132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWith(this StringReference s, string text)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringReferenceExtensions.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_StringReference_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0002BC00 File Offset: 0x00029E00
		// Note: this type is marked as 'beforefieldinit'.
		static StringReferenceExtensions()
		{
			Il2CppClassPointerStore<StringReferenceExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "StringReferenceExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringReferenceExtensions>.NativeClassPtr);
			StringReferenceExtensions.NativeMethodInfoPtr_IndexOf_Public_Static_Int32_StringReference_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReferenceExtensions>.NativeClassPtr, 100664285);
			StringReferenceExtensions.NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_StringReference_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReferenceExtensions>.NativeClassPtr, 100664286);
			StringReferenceExtensions.NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_StringReference_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringReferenceExtensions>.NativeClassPtr, 100664287);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00002B3B File Offset: 0x00000D3B
		public StringReferenceExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Static_Int32_StringReference_Char_Int32_Int32_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Public_Static_Boolean_StringReference_String_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Public_Static_Boolean_StringReference_String_0;
	}
}
