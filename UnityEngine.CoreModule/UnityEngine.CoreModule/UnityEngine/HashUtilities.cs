using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020004F0 RID: 1264
	public static class HashUtilities : Object
	{
		// Token: 0x060017FC RID: 6140 RVA: 0x00044688 File Offset: 0x00042888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 772695, RefRangeEnd = 772696, XrefRangeStart = 772691, XrefRangeEnd = 772695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendHash(ref Hash128 inHash, ref Hash128 outHash)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &inHash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outHash;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashUtilities.NativeMethodInfoPtr_AppendHash_Public_Static_Void_byref_Hash128_byref_Hash128_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x000446E2 File Offset: 0x000428E2
		// Note: this type is marked as 'beforefieldinit'.
		static HashUtilities()
		{
			Il2CppClassPointerStore<HashUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "HashUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashUtilities>.NativeClassPtr);
			HashUtilities.NativeMethodInfoPtr_AppendHash_Public_Static_Void_byref_Hash128_byref_Hash128_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashUtilities>.NativeClassPtr, 100664776);
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x000039F2 File Offset: 0x00001BF2
		public HashUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void QuantisedMatrixHash(ref Matrix4x4 value, ref Hash128 hash)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void QuantisedVectorHash(ref Vector3 value, ref Hash128 hash)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void ComputeHash128(Il2CppStructArray<byte> value, ref Hash128 hash)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_AppendHash_Public_Static_Void_byref_Hash128_byref_Hash128_0;
	}
}
