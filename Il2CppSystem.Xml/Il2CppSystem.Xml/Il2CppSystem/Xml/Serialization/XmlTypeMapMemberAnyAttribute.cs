using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000142 RID: 322
	public class XmlTypeMapMemberAnyAttribute : XmlTypeMapMember
	{
		// Token: 0x060019AA RID: 6570 RVA: 0x0008F258 File Offset: 0x0008D458
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521118, XrefRangeEnd = 521124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberAnyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberAnyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberAnyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x0008F2A3 File Offset: 0x0008D4A3
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberAnyAttribute()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberAnyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberAnyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberAnyAttribute>.NativeClassPtr);
			XmlTypeMapMemberAnyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberAnyAttribute>.NativeClassPtr, 100666930);
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x0008E49C File Offset: 0x0008C69C
		public XmlTypeMapMemberAnyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014FB RID: 5371
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
