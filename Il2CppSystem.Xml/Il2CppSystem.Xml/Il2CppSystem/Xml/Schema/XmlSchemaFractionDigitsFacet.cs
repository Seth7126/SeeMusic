using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000224 RID: 548
	public class XmlSchemaFractionDigitsFacet : XmlSchemaNumericFacet
	{
		// Token: 0x06002A51 RID: 10833 RVA: 0x000E322C File Offset: 0x000E142C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545156, RefRangeEnd = 545157, XrefRangeStart = 545155, XrefRangeEnd = 545156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaFractionDigitsFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaFractionDigitsFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaFractionDigitsFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x000E3277 File Offset: 0x000E1477
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaFractionDigitsFacet()
		{
			Il2CppClassPointerStore<XmlSchemaFractionDigitsFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaFractionDigitsFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaFractionDigitsFacet>.NativeClassPtr);
			XmlSchemaFractionDigitsFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFractionDigitsFacet>.NativeClassPtr, 100668865);
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		public XmlSchemaFractionDigitsFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002118 RID: 8472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
