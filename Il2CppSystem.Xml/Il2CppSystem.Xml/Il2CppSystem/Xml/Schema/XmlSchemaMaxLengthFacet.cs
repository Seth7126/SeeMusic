using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200021C RID: 540
	public class XmlSchemaMaxLengthFacet : XmlSchemaNumericFacet
	{
		// Token: 0x06002A39 RID: 10809 RVA: 0x000E2E0C File Offset: 0x000E100C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545137, RefRangeEnd = 545138, XrefRangeStart = 545136, XrefRangeEnd = 545137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaMaxLengthFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaMaxLengthFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaMaxLengthFacet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x000E2E57 File Offset: 0x000E1057
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaMaxLengthFacet()
		{
			Il2CppClassPointerStore<XmlSchemaMaxLengthFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaMaxLengthFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaMaxLengthFacet>.NativeClassPtr);
			XmlSchemaMaxLengthFacet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaMaxLengthFacet>.NativeClassPtr, 100668857);
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		public XmlSchemaMaxLengthFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002110 RID: 8464
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
