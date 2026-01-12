using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003B4 RID: 948
	public class MD5 : HashAlgorithm
	{
		// Token: 0x06002DE7 RID: 11751 RVA: 0x001044C4 File Offset: 0x001026C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313066, RefRangeEnd = 1313067, XrefRangeStart = 1313065, XrefRangeEnd = 1313066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MD5()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MD5>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MD5.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DE8 RID: 11752 RVA: 0x00104510 File Offset: 0x00102710
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1313071, RefRangeEnd = 1313075, XrefRangeStart = 1313067, XrefRangeEnd = 1313071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MD5 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MD5.NativeMethodInfoPtr_Create_Public_Static_MD5_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MD5>(intPtr3) : null;
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x00104558 File Offset: 0x00102758
		// Note: this type is marked as 'beforefieldinit'.
		static MD5()
		{
			Il2CppClassPointerStore<MD5>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "MD5");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MD5>.NativeClassPtr);
			MD5.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MD5>.NativeClassPtr, 100669812);
			MD5.NativeMethodInfoPtr_Create_Public_Static_MD5_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MD5>.NativeClassPtr, 100669813);
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x0001473C File Offset: 0x0001293C
		public MD5(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002871 RID: 10353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002872 RID: 10354
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_MD5_0;
	}
}
