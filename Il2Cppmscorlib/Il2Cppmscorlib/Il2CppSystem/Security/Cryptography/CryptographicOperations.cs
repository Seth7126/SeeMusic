using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x02000396 RID: 918
	public static class CryptographicOperations : Object
	{
		// Token: 0x06002CC6 RID: 11462 RVA: 0x000FED20 File Offset: 0x000FCF20
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 1311905, RefRangeEnd = 1311928, XrefRangeStart = 1311902, XrefRangeEnd = 1311905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ZeroMemory(Span<byte> buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CryptographicOperations.NativeMethodInfoPtr_ZeroMemory_Public_Static_Void_Span_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000FED6F File Offset: 0x000FCF6F
		// Note: this type is marked as 'beforefieldinit'.
		static CryptographicOperations()
		{
			Il2CppClassPointerStore<CryptographicOperations>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "CryptographicOperations");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CryptographicOperations>.NativeClassPtr);
			CryptographicOperations.NativeMethodInfoPtr_ZeroMemory_Public_Static_Void_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CryptographicOperations>.NativeClassPtr, 100669672);
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x0000215C File Offset: 0x0000035C
		public CryptographicOperations(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027A1 RID: 10145
		private static readonly IntPtr NativeMethodInfoPtr_ZeroMemory_Public_Static_Void_Span_1_Byte_0;
	}
}
