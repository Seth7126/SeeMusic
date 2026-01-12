using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003C3 RID: 963
	public class SHA256 : HashAlgorithm
	{
		// Token: 0x06002ECD RID: 11981 RVA: 0x0010895C File Offset: 0x00106B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313861, XrefRangeEnd = 1313862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SHA256()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SHA256>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA256.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x001089A8 File Offset: 0x00106BA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313866, RefRangeEnd = 1313867, XrefRangeStart = 1313862, XrefRangeEnd = 1313866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SHA256 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA256.NativeMethodInfoPtr_Create_Public_Static_SHA256_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SHA256>(intPtr3) : null;
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x001089F0 File Offset: 0x00106BF0
		// Note: this type is marked as 'beforefieldinit'.
		static SHA256()
		{
			Il2CppClassPointerStore<SHA256>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "SHA256");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SHA256>.NativeClassPtr);
			SHA256.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA256>.NativeClassPtr, 100669909);
			SHA256.NativeMethodInfoPtr_Create_Public_Static_SHA256_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA256>.NativeClassPtr, 100669910);
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x0001473C File Offset: 0x0001293C
		public SHA256(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002907 RID: 10503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002908 RID: 10504
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SHA256_0;
	}
}
