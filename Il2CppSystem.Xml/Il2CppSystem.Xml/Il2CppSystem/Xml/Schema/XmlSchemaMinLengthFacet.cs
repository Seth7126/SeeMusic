using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200021B RID: 539
	public class XmlSchemaMinLengthFacet : XmlSchemaNumericFacet
	{
		// Token: 0x06002A36 RID: 10806 RVA: 0x000E2D88 File Offset: 0x000E0F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545135, RefRangeEnd = 545136, XrefRangeStart = 545134, XrefRangeEnd = 545135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaMinLengthFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaMinLengthFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaMinLengthFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x000E2DD3 File Offset: 0x000E0FD3
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaMinLengthFacet()
		{
			Il2CppClassPointerStore<XmlSchemaMinLengthFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaMinLengthFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaMinLengthFacet>.NativeClassPtr);
			XmlSchemaMinLengthFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaMinLengthFacet>.NativeClassPtr, 100668856);
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		public XmlSchemaMinLengthFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400210F RID: 8463
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
