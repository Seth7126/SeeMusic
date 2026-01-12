using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020004F1 RID: 1265
	public static class HashUnsafeUtilities : Object
	{
		// Token: 0x06001802 RID: 6146 RVA: 0x0004471C File Offset: 0x0004291C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772696, XrefRangeEnd = 772700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ComputeHash128(void* data, ulong dataSize, ulong* hash1, ulong* hash2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashUnsafeUtilities.NativeMethodInfoPtr_ComputeHash128_Public_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x000447AC File Offset: 0x000429AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 772700, XrefRangeEnd = 772704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ComputeHash128(void* data, ulong dataSize, Hash128* hash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hash);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashUnsafeUtilities.NativeMethodInfoPtr_ComputeHash128_Public_Static_Void_ptr_Void_UInt64_ptr_Hash128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x00044824 File Offset: 0x00042A24
		// Note: this type is marked as 'beforefieldinit'.
		static HashUnsafeUtilities()
		{
			Il2CppClassPointerStore<HashUnsafeUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "HashUnsafeUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashUnsafeUtilities>.NativeClassPtr);
			HashUnsafeUtilities.NativeMethodInfoPtr_ComputeHash128_Public_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashUnsafeUtilities>.NativeClassPtr, 100664777);
			HashUnsafeUtilities.NativeMethodInfoPtr_ComputeHash128_Public_Static_Void_ptr_Void_UInt64_ptr_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashUnsafeUtilities>.NativeClassPtr, 100664778);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000039F2 File Offset: 0x00001BF2
		public HashUnsafeUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash128_Public_Static_Void_ptr_Void_UInt64_ptr_UInt64_ptr_UInt64_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash128_Public_Static_Void_ptr_Void_UInt64_ptr_Hash128_0;
	}
}
