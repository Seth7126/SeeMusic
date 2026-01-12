using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200000D RID: 13
	public static class BinHexEncoder : Object
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003300 File Offset: 0x00001500
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492402, RefRangeEnd = 492404, XrefRangeStart = 492397, XrefRangeEnd = 492402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Encode(Il2CppStructArray<byte> buffer, int index, int count, XmlWriter writer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinHexEncoder.NativeMethodInfoPtr_Encode_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_Int32_XmlWriter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003388 File Offset: 0x00001588
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492409, RefRangeEnd = 492411, XrefRangeStart = 492404, XrefRangeEnd = 492409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Encode(Il2CppStructArray<byte> inArray, int offsetIn, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetIn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinHexEncoder.NativeMethodInfoPtr_Encode_Internal_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003404 File Offset: 0x00001604
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492416, RefRangeEnd = 492418, XrefRangeStart = 492411, XrefRangeEnd = 492416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Encode(Il2CppStructArray<byte> inArray, int offsetIn, int count, Il2CppStructArray<char> outArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetIn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outArray);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinHexEncoder.NativeMethodInfoPtr_Encode_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000349C File Offset: 0x0000169C
		// Note: this type is marked as 'beforefieldinit'.
		static BinHexEncoder()
		{
			Il2CppClassPointerStore<BinHexEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "BinHexEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinHexEncoder>.NativeClassPtr);
			BinHexEncoder.NativeMethodInfoPtr_Encode_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_Int32_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinHexEncoder>.NativeClassPtr, 100663317);
			BinHexEncoder.NativeMethodInfoPtr_Encode_Internal_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinHexEncoder>.NativeClassPtr, 100663318);
			BinHexEncoder.NativeMethodInfoPtr_Encode_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinHexEncoder>.NativeClassPtr, 100663319);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000021EC File Offset: 0x000003EC
		public BinHexEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_Int32_XmlWriter_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Internal_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_Int32_Il2CppStructArray_1_Char_0;
	}
}
