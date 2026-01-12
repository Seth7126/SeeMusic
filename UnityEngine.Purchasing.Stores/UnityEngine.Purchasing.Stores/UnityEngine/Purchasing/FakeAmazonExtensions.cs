using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000007 RID: 7
	public class FakeAmazonExtensions : Object
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002634 File Offset: 0x00000834
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeAmazonExtensions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeAmazonExtensions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeAmazonExtensions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000267F File Offset: 0x0000087F
		// Note: this type is marked as 'beforefieldinit'.
		static FakeAmazonExtensions()
		{
			Il2CppClassPointerStore<FakeAmazonExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeAmazonExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeAmazonExtensions>.NativeClassPtr);
			FakeAmazonExtensions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeAmazonExtensions>.NativeClassPtr, 100663305);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002510 File Offset: 0x00000710
		public FakeAmazonExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
