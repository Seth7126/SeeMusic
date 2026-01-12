using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime
{
	// Token: 0x0200041E RID: 1054
	public static class RuntimeImports : Object
	{
		// Token: 0x0600335F RID: 13151 RVA: 0x00120A18 File Offset: 0x0011EC18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318645, XrefRangeEnd = 1318646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RhZeroMemory(ref byte b, ulong byteLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &b;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeImports.NativeMethodInfoPtr_RhZeroMemory_Internal_Static_Void_byref_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x00120A74 File Offset: 0x0011EC74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ZeroMemory(void* p, uint byteLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeImports.NativeMethodInfoPtr_ZeroMemory_Private_Static_Void_ptr_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x00120AD4 File Offset: 0x0011ECD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318647, RefRangeEnd = 1318649, XrefRangeStart = 1318646, XrefRangeEnd = 1318647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Memmove(byte* dest, byte* src, uint len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeImports.NativeMethodInfoPtr_Memmove_Internal_Static_Void_ptr_Byte_ptr_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003362 RID: 13154 RVA: 0x00120B4C File Offset: 0x0011ED4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318650, RefRangeEnd = 1318651, XrefRangeStart = 1318649, XrefRangeEnd = 1318650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Memmove_wbarrier(byte* dest, byte* src, uint len, IntPtr type_handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type_handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeImports.NativeMethodInfoPtr_Memmove_wbarrier_Internal_Static_Void_ptr_Byte_ptr_Byte_UInt32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x00120BD4 File Offset: 0x0011EDD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318652, RefRangeEnd = 1318653, XrefRangeStart = 1318651, XrefRangeEnd = 1318652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void _ecvt_s(byte* buffer, int sizeInBytes, double value, int count, int* dec, int* sign)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sizeInBytes;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dec);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sign);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeImports.NativeMethodInfoPtr__ecvt_s_Internal_Static_Void_ptr_Byte_Int32_Double_Int32_ptr_Int32_ptr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x00120C88 File Offset: 0x0011EE88
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeImports()
		{
			Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime", "RuntimeImports");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr);
			RuntimeImports.NativeMethodInfoPtr_RhZeroMemory_Internal_Static_Void_byref_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr, 100670549);
			RuntimeImports.NativeMethodInfoPtr_ZeroMemory_Private_Static_Void_ptr_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr, 100670550);
			RuntimeImports.NativeMethodInfoPtr_Memmove_Internal_Static_Void_ptr_Byte_ptr_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr, 100670551);
			RuntimeImports.NativeMethodInfoPtr_Memmove_wbarrier_Internal_Static_Void_ptr_Byte_ptr_Byte_UInt32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr, 100670552);
			RuntimeImports.NativeMethodInfoPtr__ecvt_s_Internal_Static_Void_ptr_Byte_Int32_Double_Int32_ptr_Int32_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeImports>.NativeClassPtr, 100670553);
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeImports(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002D24 RID: 11556
		private static readonly IntPtr NativeMethodInfoPtr_RhZeroMemory_Internal_Static_Void_byref_Byte_UInt64_0;

		// Token: 0x04002D25 RID: 11557
		private static readonly IntPtr NativeMethodInfoPtr_ZeroMemory_Private_Static_Void_ptr_Void_UInt32_0;

		// Token: 0x04002D26 RID: 11558
		private static readonly IntPtr NativeMethodInfoPtr_Memmove_Internal_Static_Void_ptr_Byte_ptr_Byte_UInt32_0;

		// Token: 0x04002D27 RID: 11559
		private static readonly IntPtr NativeMethodInfoPtr_Memmove_wbarrier_Internal_Static_Void_ptr_Byte_ptr_Byte_UInt32_IntPtr_0;

		// Token: 0x04002D28 RID: 11560
		private static readonly IntPtr NativeMethodInfoPtr__ecvt_s_Internal_Static_Void_ptr_Byte_Int32_Double_Int32_ptr_Int32_ptr_Int32_0;
	}
}
