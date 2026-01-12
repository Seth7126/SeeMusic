using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000225 RID: 549
	public class XmlSchemaWhiteSpaceFacet : XmlSchemaFacet
	{
		// Token: 0x06002A54 RID: 10836 RVA: 0x000E32B0 File Offset: 0x000E14B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545158, RefRangeEnd = 545159, XrefRangeStart = 545157, XrefRangeEnd = 545158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaWhiteSpaceFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaWhiteSpaceFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaWhiteSpaceFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x000E32FB File Offset: 0x000E14FB
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaWhiteSpaceFacet()
		{
			Il2CppClassPointerStore<XmlSchemaWhiteSpaceFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaWhiteSpaceFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaWhiteSpaceFacet>.NativeClassPtr);
			XmlSchemaWhiteSpaceFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaWhiteSpaceFacet>.NativeClassPtr, 100668866);
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaWhiteSpaceFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002119 RID: 8473
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
