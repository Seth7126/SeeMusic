using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003C7 RID: 967
	public class SHA512 : HashAlgorithm
	{
		// Token: 0x06002F0D RID: 12045 RVA: 0x00109E74 File Offset: 0x00108074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314164, XrefRangeEnd = 1314165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SHA512()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SHA512>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA512.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x00109EC0 File Offset: 0x001080C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1314169, RefRangeEnd = 1314172, XrefRangeStart = 1314165, XrefRangeEnd = 1314169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SHA512 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA512.NativeMethodInfoPtr_Create_Public_Static_SHA512_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SHA512>(intPtr3) : null;
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x00109F08 File Offset: 0x00108108
		// Note: this type is marked as 'beforefieldinit'.
		static SHA512()
		{
			Il2CppClassPointerStore<SHA512>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "SHA512");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SHA512>.NativeClassPtr);
			SHA512.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA512>.NativeClassPtr, 100669947);
			SHA512.NativeMethodInfoPtr_Create_Public_Static_SHA512_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA512>.NativeClassPtr, 100669948);
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x0001473C File Offset: 0x0001293C
		public SHA512(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002935 RID: 10549
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002936 RID: 10550
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SHA512_0;
	}
}
