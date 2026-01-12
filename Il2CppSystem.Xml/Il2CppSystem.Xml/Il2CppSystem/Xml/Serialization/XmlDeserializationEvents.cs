using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000110 RID: 272
	public sealed class XmlDeserializationEvents : ValueType
	{
		// Token: 0x06001639 RID: 5689 RVA: 0x0007C6D8 File Offset: 0x0007A8D8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDeserializationEvents()
		{
			Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlDeserializationEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr);
			XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr, "onUnknownAttribute");
			XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr, "onUnknownElement");
			XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr, "onUnknownNode");
			XmlDeserializationEvents.NativeFieldInfoPtr_onUnreferencedObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr, "onUnreferencedObject");
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0000A113 File Offset: 0x00008313
		public XmlDeserializationEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x0007C758 File Offset: 0x0007A958
		public XmlDeserializationEvents()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDeserializationEvents>.NativeClassPtr))
		{
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x0007C76C File Offset: 0x0007A96C
		// (set) Token: 0x0600163D RID: 5693 RVA: 0x0007C7A0 File Offset: 0x0007A9A0
		public unsafe XmlAttributeEventHandler onUnknownAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAttributeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x0007C7C8 File Offset: 0x0007A9C8
		// (set) Token: 0x0600163F RID: 5695 RVA: 0x0007C7FC File Offset: 0x0007A9FC
		public unsafe XmlElementEventHandler onUnknownElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElementEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x0007C824 File Offset: 0x0007AA24
		// (set) Token: 0x06001641 RID: 5697 RVA: 0x0007C858 File Offset: 0x0007AA58
		public unsafe XmlNodeEventHandler onUnknownNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNodeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnknownNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x0007C880 File Offset: 0x0007AA80
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x0007C8B4 File Offset: 0x0007AAB4
		public unsafe UnreferencedObjectEventHandler onUnreferencedObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnreferencedObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnreferencedObjectEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDeserializationEvents.NativeFieldInfoPtr_onUnreferencedObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400129D RID: 4765
		private static readonly IntPtr NativeFieldInfoPtr_onUnknownAttribute;

		// Token: 0x0400129E RID: 4766
		private static readonly IntPtr NativeFieldInfoPtr_onUnknownElement;

		// Token: 0x0400129F RID: 4767
		private static readonly IntPtr NativeFieldInfoPtr_onUnknownNode;

		// Token: 0x040012A0 RID: 4768
		private static readonly IntPtr NativeFieldInfoPtr_onUnreferencedObject;
	}
}
