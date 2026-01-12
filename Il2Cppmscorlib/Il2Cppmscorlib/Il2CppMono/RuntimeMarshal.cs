using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000039 RID: 57
	public static class RuntimeMarshal : Object
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00007400 File Offset: 0x00005600
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187125, RefRangeEnd = 1187127, XrefRangeStart = 1187117, XrefRangeEnd = 1187125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PtrToUtf8String(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeMarshal.NativeMethodInfoPtr_PtrToUtf8String_Internal_Static_String_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00007450 File Offset: 0x00005650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187130, RefRangeEnd = 1187132, XrefRangeStart = 1187127, XrefRangeEnd = 1187130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeStringMarshal MarshalString(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeMarshal.NativeMethodInfoPtr_MarshalString_Internal_Static_SafeStringMarshal_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SafeStringMarshal(intPtr);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000074A4 File Offset: 0x000056A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187132, XrefRangeEnd = 1187136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int DecodeBlobSize(IntPtr in_ptr, out IntPtr out_ptr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref in_ptr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &out_ptr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeMarshal.NativeMethodInfoPtr_DecodeBlobSize_Private_Static_Int32_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000750C File Offset: 0x0000570C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187147, RefRangeEnd = 1187148, XrefRangeStart = 1187136, XrefRangeEnd = 1187147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> DecodeBlobArray(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeMarshal.NativeMethodInfoPtr_DecodeBlobArray_Internal_Static_Il2CppStructArray_1_Byte_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007568 File Offset: 0x00005768
		[CallerCount(0)]
		public unsafe static int AsciHexDigitValue(int c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeMarshal.NativeMethodInfoPtr_AsciHexDigitValue_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000075BC File Offset: 0x000057BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1187149, RefRangeEnd = 1187152, XrefRangeStart = 1187148, XrefRangeEnd = 1187149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeAssemblyName(ref MonoAssemblyName name, bool freeStruct)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &name;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref freeStruct;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeMarshal.NativeMethodInfoPtr_FreeAssemblyName_Internal_Static_Void_byref_MonoAssemblyName_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00007618 File Offset: 0x00005818
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeMarshal()
		{
			Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "RuntimeMarshal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr);
			RuntimeMarshal.NativeMethodInfoPtr_PtrToUtf8String_Internal_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr, 100663423);
			RuntimeMarshal.NativeMethodInfoPtr_MarshalString_Internal_Static_SafeStringMarshal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr, 100663424);
			RuntimeMarshal.NativeMethodInfoPtr_DecodeBlobSize_Private_Static_Int32_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr, 100663425);
			RuntimeMarshal.NativeMethodInfoPtr_DecodeBlobArray_Internal_Static_Il2CppStructArray_1_Byte_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr, 100663426);
			RuntimeMarshal.NativeMethodInfoPtr_AsciHexDigitValue_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr, 100663427);
			RuntimeMarshal.NativeMethodInfoPtr_FreeAssemblyName_Internal_Static_Void_byref_MonoAssemblyName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeMarshal>.NativeClassPtr, 100663428);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeMarshal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_PtrToUtf8String_Internal_Static_String_IntPtr_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_MarshalString_Internal_Static_SafeStringMarshal_String_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_DecodeBlobSize_Private_Static_Int32_IntPtr_byref_IntPtr_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_DecodeBlobArray_Internal_Static_Il2CppStructArray_1_Byte_IntPtr_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_AsciHexDigitValue_Internal_Static_Int32_Int32_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr_FreeAssemblyName_Internal_Static_Void_byref_MonoAssemblyName_Boolean_0;
	}
}
