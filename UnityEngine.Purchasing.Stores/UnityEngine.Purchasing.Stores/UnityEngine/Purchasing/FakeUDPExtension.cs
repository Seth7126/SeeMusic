using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000067 RID: 103
	public class FakeUDPExtension : Object
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x00013530 File Offset: 0x00011730
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeUDPExtension()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeUDPExtension>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeUDPExtension.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001357B File Offset: 0x0001177B
		// Note: this type is marked as 'beforefieldinit'.
		static FakeUDPExtension()
		{
			Il2CppClassPointerStore<FakeUDPExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeUDPExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeUDPExtension>.NativeClassPtr);
			FakeUDPExtension.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeUDPExtension>.NativeClassPtr, 100663646);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00002510 File Offset: 0x00000710
		public FakeUDPExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
