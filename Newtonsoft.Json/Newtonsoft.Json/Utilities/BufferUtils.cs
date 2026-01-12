using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000083 RID: 131
	public static class BufferUtils : Object
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x00024CF4 File Offset: 0x00022EF4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 885585, RefRangeEnd = 885599, XrefRangeStart = 885579, XrefRangeEnd = 885585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> RentBuffer(IArrayPool<char> bufferPool, int minSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufferPool);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferUtils.NativeMethodInfoPtr_RentBuffer_Public_Static_Il2CppStructArray_1_Char_IArrayPool_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00024D68 File Offset: 0x00022F68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 885602, RefRangeEnd = 885606, XrefRangeStart = 885599, XrefRangeEnd = 885602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReturnBuffer(IArrayPool<char> bufferPool, Il2CppStructArray<char> buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufferPool);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferUtils.NativeMethodInfoPtr_ReturnBuffer_Public_Static_Void_IArrayPool_1_Char_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00024DCC File Offset: 0x00022FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885606, XrefRangeEnd = 885614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> EnsureBufferSize(IArrayPool<char> bufferPool, int size, Il2CppStructArray<char> buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufferPool);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferUtils.NativeMethodInfoPtr_EnsureBufferSize_Public_Static_Il2CppStructArray_1_Char_IArrayPool_1_Char_Int32_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00024E58 File Offset: 0x00023058
		// Note: this type is marked as 'beforefieldinit'.
		static BufferUtils()
		{
			Il2CppClassPointerStore<BufferUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "BufferUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferUtils>.NativeClassPtr);
			BufferUtils.NativeMethodInfoPtr_RentBuffer_Public_Static_Il2CppStructArray_1_Char_IArrayPool_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferUtils>.NativeClassPtr, 100664121);
			BufferUtils.NativeMethodInfoPtr_ReturnBuffer_Public_Static_Void_IArrayPool_1_Char_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferUtils>.NativeClassPtr, 100664122);
			BufferUtils.NativeMethodInfoPtr_EnsureBufferSize_Public_Static_Il2CppStructArray_1_Char_IArrayPool_1_Char_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferUtils>.NativeClassPtr, 100664123);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00002B3B File Offset: 0x00000D3B
		public BufferUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_RentBuffer_Public_Static_Il2CppStructArray_1_Char_IArrayPool_1_Char_Int32_0;

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr_ReturnBuffer_Public_Static_Void_IArrayPool_1_Char_Il2CppStructArray_1_Char_0;

		// Token: 0x04000555 RID: 1365
		private static readonly IntPtr NativeMethodInfoPtr_EnsureBufferSize_Public_Static_Il2CppStructArray_1_Char_IArrayPool_1_Char_Int32_Il2CppStructArray_1_Char_0;
	}
}
