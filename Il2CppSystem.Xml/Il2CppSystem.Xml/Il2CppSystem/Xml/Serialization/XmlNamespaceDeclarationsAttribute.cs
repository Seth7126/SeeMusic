using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200011B RID: 283
	public class XmlNamespaceDeclarationsAttribute : Attribute
	{
		// Token: 0x0600169C RID: 5788 RVA: 0x0007DFFC File Offset: 0x0007C1FC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNamespaceDeclarationsAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNamespaceDeclarationsAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamespaceDeclarationsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0007E047 File Offset: 0x0007C247
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNamespaceDeclarationsAttribute()
		{
			Il2CppClassPointerStore<XmlNamespaceDeclarationsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlNamespaceDeclarationsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNamespaceDeclarationsAttribute>.NativeClassPtr);
			XmlNamespaceDeclarationsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamespaceDeclarationsAttribute>.NativeClassPtr, 100666523);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00002428 File Offset: 0x00000628
		public XmlNamespaceDeclarationsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012D8 RID: 4824
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
