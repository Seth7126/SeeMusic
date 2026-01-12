using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003C1 RID: 961
	public class SHA1 : HashAlgorithm
	{
		// Token: 0x06002EB6 RID: 11958 RVA: 0x00108260 File Offset: 0x00106460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313798, RefRangeEnd = 1313799, XrefRangeStart = 1313797, XrefRangeEnd = 1313798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SHA1()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SHA1>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA1.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x001082AC File Offset: 0x001064AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1313803, RefRangeEnd = 1313809, XrefRangeStart = 1313799, XrefRangeEnd = 1313803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SHA1 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA1.NativeMethodInfoPtr_Create_Public_Static_SHA1_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SHA1>(intPtr3) : null;
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x001082F4 File Offset: 0x001064F4
		// Note: this type is marked as 'beforefieldinit'.
		static SHA1()
		{
			Il2CppClassPointerStore<SHA1>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "SHA1");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SHA1>.NativeClassPtr);
			SHA1.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA1>.NativeClassPtr, 100669898);
			SHA1.NativeMethodInfoPtr_Create_Public_Static_SHA1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA1>.NativeClassPtr, 100669899);
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x0001473C File Offset: 0x0001293C
		public SHA1(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040028F8 RID: 10488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040028F9 RID: 10489
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SHA1_0;
	}
}
