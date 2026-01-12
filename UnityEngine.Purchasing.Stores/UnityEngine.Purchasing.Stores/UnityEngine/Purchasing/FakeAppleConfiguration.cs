using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200007C RID: 124
	public class FakeAppleConfiguration : Object
	{
		// Token: 0x060004DE RID: 1246 RVA: 0x00017A44 File Offset: 0x00015C44
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeAppleConfiguration()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeAppleConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeAppleConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00017A8F File Offset: 0x00015C8F
		// Note: this type is marked as 'beforefieldinit'.
		static FakeAppleConfiguration()
		{
			Il2CppClassPointerStore<FakeAppleConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeAppleConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeAppleConfiguration>.NativeClassPtr);
			FakeAppleConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeAppleConfiguration>.NativeClassPtr, 100663747);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00002510 File Offset: 0x00000710
		public FakeAppleConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
