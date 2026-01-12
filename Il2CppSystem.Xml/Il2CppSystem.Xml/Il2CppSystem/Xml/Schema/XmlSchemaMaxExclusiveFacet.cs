using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000221 RID: 545
	public class XmlSchemaMaxExclusiveFacet : XmlSchemaFacet
	{
		// Token: 0x06002A48 RID: 10824 RVA: 0x000E30A0 File Offset: 0x000E12A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545150, RefRangeEnd = 545151, XrefRangeStart = 545149, XrefRangeEnd = 545150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaMaxExclusiveFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaMaxExclusiveFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaMaxExclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x000E30EB File Offset: 0x000E12EB
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaMaxExclusiveFacet()
		{
			Il2CppClassPointerStore<XmlSchemaMaxExclusiveFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaMaxExclusiveFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaMaxExclusiveFacet>.NativeClassPtr);
			XmlSchemaMaxExclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaMaxExclusiveFacet>.NativeClassPtr, 100668862);
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaMaxExclusiveFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002115 RID: 8469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
