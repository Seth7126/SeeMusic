using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000220 RID: 544
	public class XmlSchemaMinInclusiveFacet : XmlSchemaFacet
	{
		// Token: 0x06002A45 RID: 10821 RVA: 0x000E301C File Offset: 0x000E121C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545148, RefRangeEnd = 545149, XrefRangeStart = 545147, XrefRangeEnd = 545148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaMinInclusiveFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaMinInclusiveFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaMinInclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x000E3067 File Offset: 0x000E1267
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaMinInclusiveFacet()
		{
			Il2CppClassPointerStore<XmlSchemaMinInclusiveFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaMinInclusiveFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaMinInclusiveFacet>.NativeClassPtr);
			XmlSchemaMinInclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaMinInclusiveFacet>.NativeClassPtr, 100668861);
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaMinInclusiveFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002114 RID: 8468
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
