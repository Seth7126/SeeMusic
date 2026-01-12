using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200011A RID: 282
	[DefaultMember("Item")]
	public class XmlMembersMapping : XmlMapping
	{
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x0007DE28 File Offset: 0x0007C028
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlMembersMapping.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x0007DE78 File Offset: 0x0007C078
		public unsafe bool HasWrapperElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlMembersMapping.NativeMethodInfoPtr_get_HasWrapperElement_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x0007DEC8 File Offset: 0x0007C0C8
		// Note: this type is marked as 'beforefieldinit'.
		static XmlMembersMapping()
		{
			Il2CppClassPointerStore<XmlMembersMapping>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlMembersMapping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlMembersMapping>.NativeClassPtr);
			XmlMembersMapping.NativeFieldInfoPtr__hasWrapperElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlMembersMapping>.NativeClassPtr, "_hasWrapperElement");
			XmlMembersMapping.NativeFieldInfoPtr__mapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlMembersMapping>.NativeClassPtr, "_mapping");
			XmlMembersMapping.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlMembersMapping>.NativeClassPtr, 100666521);
			XmlMembersMapping.NativeMethodInfoPtr_get_HasWrapperElement_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlMembersMapping>.NativeClassPtr, 100666522);
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x0007DF48 File Offset: 0x0007C148
		public XmlMembersMapping(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x0007DF54 File Offset: 0x0007C154
		// (set) Token: 0x06001699 RID: 5785 RVA: 0x0007DF7C File Offset: 0x0007C17C
		public unsafe bool _hasWrapperElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlMembersMapping.NativeFieldInfoPtr__hasWrapperElement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlMembersMapping.NativeFieldInfoPtr__hasWrapperElement)) = value;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x0007DFA0 File Offset: 0x0007C1A0
		// (set) Token: 0x0600169B RID: 5787 RVA: 0x0007DFD4 File Offset: 0x0007C1D4
		public unsafe Il2CppReferenceArray<XmlMemberMapping> _mapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlMembersMapping.NativeFieldInfoPtr__mapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlMemberMapping>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlMembersMapping.NativeFieldInfoPtr__mapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012D4 RID: 4820
		private static readonly IntPtr NativeFieldInfoPtr__hasWrapperElement;

		// Token: 0x040012D5 RID: 4821
		private static readonly IntPtr NativeFieldInfoPtr__mapping;

		// Token: 0x040012D6 RID: 4822
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040012D7 RID: 4823
		private static readonly IntPtr NativeMethodInfoPtr_get_HasWrapperElement_Internal_get_Boolean_0;
	}
}
