using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200021A RID: 538
	public class XmlSchemaLengthFacet : XmlSchemaNumericFacet
	{
		// Token: 0x06002A33 RID: 10803 RVA: 0x000E2CF8 File Offset: 0x000E0EF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545133, RefRangeEnd = 545134, XrefRangeStart = 545132, XrefRangeEnd = 545133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaLengthFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaLengthFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaLengthFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x000E2D43 File Offset: 0x000E0F43
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaLengthFacet()
		{
			Il2CppClassPointerStore<XmlSchemaLengthFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaLengthFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaLengthFacet>.NativeClassPtr);
			XmlSchemaLengthFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaLengthFacet>.NativeClassPtr, 100668855);
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		public XmlSchemaLengthFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400210E RID: 8462
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
