using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003BC RID: 956
	public class RIPEMD160 : HashAlgorithm
	{
		// Token: 0x06002E5E RID: 11870 RVA: 0x00106738 File Offset: 0x00104938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313418, XrefRangeEnd = 1313419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RIPEMD160()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RIPEMD160>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RIPEMD160.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x00106784 File Offset: 0x00104984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313419, XrefRangeEnd = 1313423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RIPEMD160 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RIPEMD160.NativeMethodInfoPtr_Create_Public_Static_RIPEMD160_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RIPEMD160>(intPtr3) : null;
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x001067CC File Offset: 0x001049CC
		// Note: this type is marked as 'beforefieldinit'.
		static RIPEMD160()
		{
			Il2CppClassPointerStore<RIPEMD160>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RIPEMD160");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RIPEMD160>.NativeClassPtr);
			RIPEMD160.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RIPEMD160>.NativeClassPtr, 100669859);
			RIPEMD160.NativeMethodInfoPtr_Create_Public_Static_RIPEMD160_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RIPEMD160>.NativeClassPtr, 100669860);
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x0001473C File Offset: 0x0001293C
		public RIPEMD160(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040028BE RID: 10430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040028BF RID: 10431
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_RIPEMD160_0;
	}
}
