using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000223 RID: 547
	public class XmlSchemaTotalDigitsFacet : XmlSchemaNumericFacet
	{
		// Token: 0x06002A4E RID: 10830 RVA: 0x000E31A8 File Offset: 0x000E13A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545154, RefRangeEnd = 545155, XrefRangeStart = 545153, XrefRangeEnd = 545154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaTotalDigitsFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaTotalDigitsFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaTotalDigitsFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x000E31F3 File Offset: 0x000E13F3
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaTotalDigitsFacet()
		{
			Il2CppClassPointerStore<XmlSchemaTotalDigitsFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaTotalDigitsFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaTotalDigitsFacet>.NativeClassPtr);
			XmlSchemaTotalDigitsFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaTotalDigitsFacet>.NativeClassPtr, 100668864);
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		public XmlSchemaTotalDigitsFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002117 RID: 8471
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
