using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace ForieroEngine.MIDIUnified.Utils
{
	// Token: 0x020000C5 RID: 197
	public static class ByteArrayExtensions : Object
	{
		// Token: 0x06000F66 RID: 3942 RVA: 0x00045850 File Offset: 0x00043A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953445, XrefRangeEnd = 953446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEntirelyNull(Il2CppStructArray<byte> buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteArrayExtensions.NativeMethodInfoPtr_IsEntirelyNull_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x000458A8 File Offset: 0x00043AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953446, XrefRangeEnd = 953464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DescribeAsHex(Il2CppStructArray<byte> buffer, string separator, int bytesPerLine)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(separator);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytesPerLine;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteArrayExtensions.NativeMethodInfoPtr_DescribeAsHex_Public_Static_String_Il2CppStructArray_1_Byte_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00045928 File Offset: 0x00043B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953464, XrefRangeEnd = 953466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DecodeAsString(Il2CppStructArray<byte> buffer, int offset, int length, Encoding encoding)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteArrayExtensions.NativeMethodInfoPtr_DecodeAsString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x000459BC File Offset: 0x00043BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953466, XrefRangeEnd = 953472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Concat(Il2CppReferenceArray<Il2CppStructArray<byte>> byteArrays = null)
		{
			if (byteArrays == null)
			{
				byteArrays = new Il2CppReferenceArray<Il2CppStructArray<byte>>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(byteArrays);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByteArrayExtensions.NativeMethodInfoPtr_Concat_Public_Static_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00045A2F File Offset: 0x00043C2F
		public static Il2CppStructArray<byte> Concat(params byte[] byteArrays)
		{
			return ByteArrayExtensions.Concat(new Il2CppStructArray<byte>(byteArrays));
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00045A40 File Offset: 0x00043C40
		// Note: this type is marked as 'beforefieldinit'.
		static ByteArrayExtensions()
		{
			Il2CppClassPointerStore<ByteArrayExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Utils", "ByteArrayExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByteArrayExtensions>.NativeClassPtr);
			ByteArrayExtensions.NativeMethodInfoPtr_IsEntirelyNull_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteArrayExtensions>.NativeClassPtr, 100664881);
			ByteArrayExtensions.NativeMethodInfoPtr_DescribeAsHex_Public_Static_String_Il2CppStructArray_1_Byte_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteArrayExtensions>.NativeClassPtr, 100664882);
			ByteArrayExtensions.NativeMethodInfoPtr_DecodeAsString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteArrayExtensions>.NativeClassPtr, 100664883);
			ByteArrayExtensions.NativeMethodInfoPtr_Concat_Public_Static_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByteArrayExtensions>.NativeClassPtr, 100664884);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000024BB File Offset: 0x000006BB
		public ByteArrayExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C25 RID: 3109
		private static readonly IntPtr NativeMethodInfoPtr_IsEntirelyNull_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000C26 RID: 3110
		private static readonly IntPtr NativeMethodInfoPtr_DescribeAsHex_Public_Static_String_Il2CppStructArray_1_Byte_String_Int32_0;

		// Token: 0x04000C27 RID: 3111
		private static readonly IntPtr NativeMethodInfoPtr_DecodeAsString_Public_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_Encoding_0;

		// Token: 0x04000C28 RID: 3112
		private static readonly IntPtr NativeMethodInfoPtr_Concat_Public_Static_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_Il2CppStructArray_1_Byte_0;
	}
}
