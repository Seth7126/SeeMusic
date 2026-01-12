using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000B8 RID: 184
	public static class IriHelper : Object
	{
		// Token: 0x06000761 RID: 1889 RVA: 0x00026FC0 File Offset: 0x000251C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 567635, RefRangeEnd = 567639, XrefRangeStart = 567635, XrefRangeEnd = 567635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckIriUnicodeRange(char unicode, bool isQuery)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isQuery;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IriHelper.NativeMethodInfoPtr_CheckIriUnicodeRange_Internal_Static_Boolean_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00027028 File Offset: 0x00025228
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 567743, RefRangeEnd = 567746, XrefRangeStart = 567639, XrefRangeEnd = 567743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckIriUnicodeRange(char highSurr, char lowSurr, ref bool surrogatePair, bool isQuery)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref highSurr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowSurr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &surrogatePair;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isQuery;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IriHelper.NativeMethodInfoPtr_CheckIriUnicodeRange_Internal_Static_Boolean_Char_Char_byref_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x000270B8 File Offset: 0x000252B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567746, XrefRangeEnd = 567752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckIsReserved(char ch, UriComponents component)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref component;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IriHelper.NativeMethodInfoPtr_CheckIsReserved_Internal_Static_Boolean_Char_UriComponents_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00027120 File Offset: 0x00025320
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 567794, RefRangeEnd = 567799, XrefRangeStart = 567752, XrefRangeEnd = 567794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EscapeUnescapeIri(char* pInput, int start, int end, UriComponents component)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pInput);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref component;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IriHelper.NativeMethodInfoPtr_EscapeUnescapeIri_Internal_Static_String_ptr_Char_Int32_Int32_UriComponents_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000271AC File Offset: 0x000253AC
		// Note: this type is marked as 'beforefieldinit'.
		static IriHelper()
		{
			Il2CppClassPointerStore<IriHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "IriHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IriHelper>.NativeClassPtr);
			IriHelper.NativeMethodInfoPtr_CheckIriUnicodeRange_Internal_Static_Boolean_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IriHelper>.NativeClassPtr, 100664197);
			IriHelper.NativeMethodInfoPtr_CheckIriUnicodeRange_Internal_Static_Boolean_Char_Char_byref_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IriHelper>.NativeClassPtr, 100664198);
			IriHelper.NativeMethodInfoPtr_CheckIsReserved_Internal_Static_Boolean_Char_UriComponents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IriHelper>.NativeClassPtr, 100664199);
			IriHelper.NativeMethodInfoPtr_EscapeUnescapeIri_Internal_Static_String_ptr_Char_Int32_Int32_UriComponents_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IriHelper>.NativeClassPtr, 100664200);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0000257C File Offset: 0x0000077C
		public IriHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeMethodInfoPtr_CheckIriUnicodeRange_Internal_Static_Boolean_Char_Boolean_0;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeMethodInfoPtr_CheckIriUnicodeRange_Internal_Static_Boolean_Char_Char_byref_Boolean_Boolean_0;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsReserved_Internal_Static_Boolean_Char_UriComponents_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_EscapeUnescapeIri_Internal_Static_String_ptr_Char_Int32_Int32_UriComponents_0;
	}
}
