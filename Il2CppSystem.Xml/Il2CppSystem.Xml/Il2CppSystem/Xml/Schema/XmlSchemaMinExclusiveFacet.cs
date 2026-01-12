using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200021F RID: 543
	public class XmlSchemaMinExclusiveFacet : XmlSchemaFacet
	{
		// Token: 0x06002A42 RID: 10818 RVA: 0x000E2F98 File Offset: 0x000E1198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545146, RefRangeEnd = 545147, XrefRangeStart = 545145, XrefRangeEnd = 545146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaMinExclusiveFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaMinExclusiveFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaMinExclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x000E2FE3 File Offset: 0x000E11E3
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaMinExclusiveFacet()
		{
			Il2CppClassPointerStore<XmlSchemaMinExclusiveFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaMinExclusiveFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaMinExclusiveFacet>.NativeClassPtr);
			XmlSchemaMinExclusiveFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaMinExclusiveFacet>.NativeClassPtr, 100668860);
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaMinExclusiveFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002113 RID: 8467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
