using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000105 RID: 261
	public class XmlAnyAttributeAttribute : Attribute
	{
		// Token: 0x06001590 RID: 5520 RVA: 0x00079758 File Offset: 0x00077958
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAnyAttributeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAnyAttributeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAnyAttributeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000797A3 File Offset: 0x000779A3
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAnyAttributeAttribute()
		{
			Il2CppClassPointerStore<XmlAnyAttributeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlAnyAttributeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAnyAttributeAttribute>.NativeClassPtr);
			XmlAnyAttributeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAnyAttributeAttribute>.NativeClassPtr, 100666417);
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00002428 File Offset: 0x00000628
		public XmlAnyAttributeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001230 RID: 4656
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
