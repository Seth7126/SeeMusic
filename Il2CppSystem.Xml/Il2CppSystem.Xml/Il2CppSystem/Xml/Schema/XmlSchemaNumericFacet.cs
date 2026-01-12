using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000219 RID: 537
	public class XmlSchemaNumericFacet : XmlSchemaFacet
	{
		// Token: 0x06002A30 RID: 10800 RVA: 0x000E2C68 File Offset: 0x000E0E68
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaNumericFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaNumericFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaNumericFacet.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000E2CB3 File Offset: 0x000E0EB3
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaNumericFacet()
		{
			Il2CppClassPointerStore<XmlSchemaNumericFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaNumericFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaNumericFacet>.NativeClassPtr);
			XmlSchemaNumericFacet.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaNumericFacet>.NativeClassPtr, 100668854);
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x000E2CEC File Offset: 0x000E0EEC
		public XmlSchemaNumericFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400210D RID: 8461
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
