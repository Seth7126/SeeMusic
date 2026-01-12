using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200013A RID: 314
	public class XmlTypeMapElementInfoList : ArrayList
	{
		// Token: 0x0600193C RID: 6460 RVA: 0x0008D16C File Offset: 0x0008B36C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 520967, RefRangeEnd = 520971, XrefRangeStart = 520966, XrefRangeEnd = 520967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfoList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapElementInfoList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapElementInfoList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0008D1B7 File Offset: 0x0008B3B7
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapElementInfoList()
		{
			Il2CppClassPointerStore<XmlTypeMapElementInfoList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapElementInfoList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapElementInfoList>.NativeClassPtr);
			XmlTypeMapElementInfoList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapElementInfoList>.NativeClassPtr, 100666876);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0008D1F0 File Offset: 0x0008B3F0
		public XmlTypeMapElementInfoList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014B1 RID: 5297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
