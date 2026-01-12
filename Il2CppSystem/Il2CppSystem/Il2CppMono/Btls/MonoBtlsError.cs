using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Btls
{
	// Token: 0x02000073 RID: 115
	public static class MonoBtlsError : Object
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x00016BAC File Offset: 0x00014DAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563380, RefRangeEnd = 563382, XrefRangeStart = 563378, XrefRangeEnd = 563380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_error_clear_error()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_clear_error_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00016BE0 File Offset: 0x00014DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563382, XrefRangeEnd = 563384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_error_get_error_line(out IntPtr file, out int line)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &file;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &line;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_get_error_line_Private_Static_Int32_byref_IntPtr_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00016C48 File Offset: 0x00014E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563384, XrefRangeEnd = 563386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_error_get_error_string_n(int error, IntPtr buf, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buf;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_get_error_string_n_Private_Static_Void_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00016CB4 File Offset: 0x00014EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563386, XrefRangeEnd = 563388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_error_get_reason(int error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_get_reason_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00016D08 File Offset: 0x00014F08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 563380, RefRangeEnd = 563382, XrefRangeStart = 563380, XrefRangeEnd = 563382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearError()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_ClearError_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00016D3C File Offset: 0x00014F3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 563407, RefRangeEnd = 563408, XrefRangeStart = 563388, XrefRangeEnd = 563407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetErrorString(int error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_GetErrorString_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00016D8C File Offset: 0x00014F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 563408, XrefRangeEnd = 563419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetError(out string file, out int line)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &line;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_GetError_Public_Static_Int32_byref_String_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			file = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00016E08 File Offset: 0x00015008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetErrorReason(int error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsError.NativeMethodInfoPtr_GetErrorReason_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00016E5C File Offset: 0x0001505C
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsError()
		{
			Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsError");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr);
			MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_clear_error_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663738);
			MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_get_error_line_Private_Static_Int32_byref_IntPtr_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663739);
			MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_get_error_string_n_Private_Static_Void_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663740);
			MonoBtlsError.NativeMethodInfoPtr_mono_btls_error_get_reason_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663741);
			MonoBtlsError.NativeMethodInfoPtr_ClearError_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663742);
			MonoBtlsError.NativeMethodInfoPtr_GetErrorString_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663743);
			MonoBtlsError.NativeMethodInfoPtr_GetError_Public_Static_Int32_byref_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663744);
			MonoBtlsError.NativeMethodInfoPtr_GetErrorReason_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsError>.NativeClassPtr, 100663745);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoBtlsError(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_error_clear_error_Private_Static_Void_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_error_get_error_line_Private_Static_Int32_byref_IntPtr_byref_Int32_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_error_get_error_string_n_Private_Static_Void_Int32_IntPtr_Int32_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_error_get_reason_Private_Static_Int32_Int32_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_ClearError_Public_Static_Void_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_GetErrorString_Public_Static_String_Int32_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_GetError_Public_Static_Int32_byref_String_byref_Int32_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_GetErrorReason_Public_Static_Int32_Int32_0;
	}
}
