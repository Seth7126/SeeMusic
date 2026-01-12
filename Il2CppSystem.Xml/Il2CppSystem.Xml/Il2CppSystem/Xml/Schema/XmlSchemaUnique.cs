using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200022C RID: 556
	public class XmlSchemaUnique : XmlSchemaIdentityConstraint
	{
		// Token: 0x06002AA9 RID: 10921 RVA: 0x000E4C54 File Offset: 0x000E2E54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 545233, RefRangeEnd = 545235, XrefRangeStart = 545232, XrefRangeEnd = 545233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000E4C9F File Offset: 0x000E2E9F
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaUnique()
		{
			Il2CppClassPointerStore<XmlSchemaUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaUnique");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaUnique>.NativeClassPtr);
			XmlSchemaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaUnique>.NativeClassPtr, 100668909);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000E4CD8 File Offset: 0x000E2ED8
		public XmlSchemaUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002157 RID: 8535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
