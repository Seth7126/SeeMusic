using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000115 RID: 277
	public class XmlIncludeAttribute : Attribute
	{
		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x0007D4B4 File Offset: 0x0007B6B4
		public unsafe Type Type
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlIncludeAttribute.NativeMethodInfoPtr_get_Type_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x0007D50C File Offset: 0x0007B70C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlIncludeAttribute()
		{
			Il2CppClassPointerStore<XmlIncludeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlIncludeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlIncludeAttribute>.NativeClassPtr);
			XmlIncludeAttribute.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlIncludeAttribute>.NativeClassPtr, "type");
			XmlIncludeAttribute.NativeMethodInfoPtr_get_Type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlIncludeAttribute>.NativeClassPtr, 100666508);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x00002428 File Offset: 0x00000628
		public XmlIncludeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x0007D564 File Offset: 0x0007B764
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x0007D598 File Offset: 0x0007B798
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlIncludeAttribute.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlIncludeAttribute.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012BC RID: 4796
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040012BD RID: 4797
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Type_0;
	}
}
