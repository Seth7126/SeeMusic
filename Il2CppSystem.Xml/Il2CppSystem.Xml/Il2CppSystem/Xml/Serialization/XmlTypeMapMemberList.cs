using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200013E RID: 318
	public class XmlTypeMapMemberList : XmlTypeMapMemberElement
	{
		// Token: 0x06001994 RID: 6548 RVA: 0x0008EC9C File Offset: 0x0008CE9C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521118, XrefRangeEnd = 521124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0008ECE7 File Offset: 0x0008CEE7
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberList()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberList>.NativeClassPtr);
			XmlTypeMapMemberList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberList>.NativeClassPtr, 100666920);
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x0008ED20 File Offset: 0x0008CF20
		public XmlTypeMapMemberList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014EF RID: 5359
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
