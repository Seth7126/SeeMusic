using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200021E RID: 542
	public class XmlSchemaEnumerationFacet : XmlSchemaFacet
	{
		// Token: 0x06002A3F RID: 10815 RVA: 0x000E2F14 File Offset: 0x000E1114
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 545142, RefRangeEnd = 545145, XrefRangeStart = 545141, XrefRangeEnd = 545142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaEnumerationFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaEnumerationFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaEnumerationFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x000E2F5F File Offset: 0x000E115F
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaEnumerationFacet()
		{
			Il2CppClassPointerStore<XmlSchemaEnumerationFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaEnumerationFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaEnumerationFacet>.NativeClassPtr);
			XmlSchemaEnumerationFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaEnumerationFacet>.NativeClassPtr, 100668859);
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaEnumerationFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002112 RID: 8466
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
