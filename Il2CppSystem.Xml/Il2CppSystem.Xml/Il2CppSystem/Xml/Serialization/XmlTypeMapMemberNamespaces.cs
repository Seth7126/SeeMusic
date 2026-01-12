using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000143 RID: 323
	public class XmlTypeMapMemberNamespaces : XmlTypeMapMember
	{
		// Token: 0x060019AD RID: 6573 RVA: 0x0008F2DC File Offset: 0x0008D4DC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521118, XrefRangeEnd = 521124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberNamespaces()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberNamespaces>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberNamespaces.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x0008F327 File Offset: 0x0008D527
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberNamespaces()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberNamespaces>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberNamespaces");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberNamespaces>.NativeClassPtr);
			XmlTypeMapMemberNamespaces.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberNamespaces>.NativeClassPtr, 100666931);
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0008E49C File Offset: 0x0008C69C
		public XmlTypeMapMemberNamespaces(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014FC RID: 5372
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
