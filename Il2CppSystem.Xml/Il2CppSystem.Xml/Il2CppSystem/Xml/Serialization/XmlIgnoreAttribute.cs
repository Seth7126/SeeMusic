using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000114 RID: 276
	public class XmlIgnoreAttribute : Attribute
	{
		// Token: 0x0600166C RID: 5740 RVA: 0x0007D430 File Offset: 0x0007B630
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlIgnoreAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlIgnoreAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlIgnoreAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x0007D47B File Offset: 0x0007B67B
		// Note: this type is marked as 'beforefieldinit'.
		static XmlIgnoreAttribute()
		{
			Il2CppClassPointerStore<XmlIgnoreAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlIgnoreAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlIgnoreAttribute>.NativeClassPtr);
			XmlIgnoreAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlIgnoreAttribute>.NativeClassPtr, 100666507);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00002428 File Offset: 0x00000628
		public XmlIgnoreAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012BB RID: 4795
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
