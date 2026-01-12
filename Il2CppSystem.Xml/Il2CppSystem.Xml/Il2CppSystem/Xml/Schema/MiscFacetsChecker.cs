using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001C6 RID: 454
	public class MiscFacetsChecker : FacetsChecker
	{
		// Token: 0x06002100 RID: 8448 RVA: 0x000B4820 File Offset: 0x000B2A20
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MiscFacetsChecker()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MiscFacetsChecker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiscFacetsChecker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x000B486B File Offset: 0x000B2A6B
		// Note: this type is marked as 'beforefieldinit'.
		static MiscFacetsChecker()
		{
			Il2CppClassPointerStore<MiscFacetsChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "MiscFacetsChecker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiscFacetsChecker>.NativeClassPtr);
			MiscFacetsChecker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiscFacetsChecker>.NativeClassPtr, 100667810);
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x000B34B4 File Offset: 0x000B16B4
		public MiscFacetsChecker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040019E3 RID: 6627
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
