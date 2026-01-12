using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200021D RID: 541
	public class XmlSchemaPatternFacet : XmlSchemaFacet
	{
		// Token: 0x06002A3C RID: 10812 RVA: 0x000E2E90 File Offset: 0x000E1090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 545139, RefRangeEnd = 545141, XrefRangeStart = 545138, XrefRangeEnd = 545139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaPatternFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaPatternFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaPatternFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x000E2EDB File Offset: 0x000E10DB
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaPatternFacet()
		{
			Il2CppClassPointerStore<XmlSchemaPatternFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaPatternFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaPatternFacet>.NativeClassPtr);
			XmlSchemaPatternFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaPatternFacet>.NativeClassPtr, 100668858);
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaPatternFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002111 RID: 8465
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
