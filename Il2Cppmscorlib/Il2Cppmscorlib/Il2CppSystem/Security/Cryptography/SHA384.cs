using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003C5 RID: 965
	public class SHA384 : HashAlgorithm
	{
		// Token: 0x06002EED RID: 12013 RVA: 0x001093E8 File Offset: 0x001075E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314012, XrefRangeEnd = 1314013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SHA384()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SHA384>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA384.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EEE RID: 12014 RVA: 0x00109434 File Offset: 0x00107634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1314017, RefRangeEnd = 1314019, XrefRangeStart = 1314013, XrefRangeEnd = 1314017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SHA384 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA384.NativeMethodInfoPtr_Create_Public_Static_SHA384_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SHA384>(intPtr3) : null;
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x0010947C File Offset: 0x0010767C
		// Note: this type is marked as 'beforefieldinit'.
		static SHA384()
		{
			Il2CppClassPointerStore<SHA384>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "SHA384");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SHA384>.NativeClassPtr);
			SHA384.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA384>.NativeClassPtr, 100669928);
			SHA384.NativeMethodInfoPtr_Create_Public_Static_SHA384_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA384>.NativeClassPtr, 100669929);
		}

		// Token: 0x06002EF0 RID: 12016 RVA: 0x0001473C File Offset: 0x0001293C
		public SHA384(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400291E RID: 10526
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400291F RID: 10527
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SHA384_0;
	}
}
