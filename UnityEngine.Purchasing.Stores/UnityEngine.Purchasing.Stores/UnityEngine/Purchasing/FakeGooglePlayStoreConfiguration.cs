using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000037 RID: 55
	public class FakeGooglePlayStoreConfiguration : Object
	{
		// Token: 0x0600023C RID: 572 RVA: 0x0000BE08 File Offset: 0x0000A008
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeGooglePlayStoreConfiguration()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeGooglePlayStoreConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeGooglePlayStoreConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000BE53 File Offset: 0x0000A053
		// Note: this type is marked as 'beforefieldinit'.
		static FakeGooglePlayStoreConfiguration()
		{
			Il2CppClassPointerStore<FakeGooglePlayStoreConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeGooglePlayStoreConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeGooglePlayStoreConfiguration>.NativeClassPtr);
			FakeGooglePlayStoreConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeGooglePlayStoreConfiguration>.NativeClassPtr, 100663486);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00002510 File Offset: 0x00000710
		public FakeGooglePlayStoreConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
