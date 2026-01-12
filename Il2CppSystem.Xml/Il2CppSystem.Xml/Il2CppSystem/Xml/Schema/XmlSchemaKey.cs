using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200022D RID: 557
	public class XmlSchemaKey : XmlSchemaIdentityConstraint
	{
		// Token: 0x06002AAC RID: 10924 RVA: 0x000E4CE4 File Offset: 0x000E2EE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 545233, RefRangeEnd = 545235, XrefRangeStart = 545233, XrefRangeEnd = 545235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaKey()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaKey>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaKey.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000E4D2F File Offset: 0x000E2F2F
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaKey()
		{
			Il2CppClassPointerStore<XmlSchemaKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaKey>.NativeClassPtr);
			XmlSchemaKey.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaKey>.NativeClassPtr, 100668910);
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000E4CD8 File Offset: 0x000E2ED8
		public XmlSchemaKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002158 RID: 8536
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
