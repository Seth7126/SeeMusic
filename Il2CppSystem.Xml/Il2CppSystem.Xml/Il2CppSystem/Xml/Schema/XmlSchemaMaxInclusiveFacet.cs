using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000222 RID: 546
	public class XmlSchemaMaxInclusiveFacet : XmlSchemaFacet
	{
		// Token: 0x06002A4B RID: 10827 RVA: 0x000E3124 File Offset: 0x000E1324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545152, RefRangeEnd = 545153, XrefRangeStart = 545151, XrefRangeEnd = 545152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaMaxInclusiveFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaMaxInclusiveFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaMaxInclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000E316F File Offset: 0x000E136F
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaMaxInclusiveFacet()
		{
			Il2CppClassPointerStore<XmlSchemaMaxInclusiveFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaMaxInclusiveFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaMaxInclusiveFacet>.NativeClassPtr);
			XmlSchemaMaxInclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaMaxInclusiveFacet>.NativeClassPtr, 100668863);
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaMaxInclusiveFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002116 RID: 8470
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
