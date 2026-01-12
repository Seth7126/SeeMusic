using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000136 RID: 310
	public class XmlElementWrapper : XmlNodeWrapper
	{
		// Token: 0x06000FE6 RID: 4070 RVA: 0x0005A50C File Offset: 0x0005870C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElementWrapper(XmlElement element)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0005A570 File Offset: 0x00058770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899739, XrefRangeEnd = 899746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAttributeNode(IXmlNode attribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementWrapper.NativeMethodInfoPtr_SetAttributeNode_Public_Virtual_Final_New_Void_IXmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0005A5CC File Offset: 0x000587CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899746, XrefRangeEnd = 899747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetPrefixOfNamespace(string namespaceUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementWrapper.NativeMethodInfoPtr_GetPrefixOfNamespace_Public_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0005A630 File Offset: 0x00058830
		public unsafe virtual bool IsEmpty
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899747, XrefRangeEnd = 899749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlElementWrapper.NativeMethodInfoPtr_get_IsEmpty_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0005A680 File Offset: 0x00058880
		// Note: this type is marked as 'beforefieldinit'.
		static XmlElementWrapper()
		{
			Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XmlElementWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr);
			XmlElementWrapper.NativeFieldInfoPtr__element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr, "_element");
			XmlElementWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr, 100665486);
			XmlElementWrapper.NativeMethodInfoPtr_SetAttributeNode_Public_Virtual_Final_New_Void_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr, 100665487);
			XmlElementWrapper.NativeMethodInfoPtr_GetPrefixOfNamespace_Public_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr, 100665488);
			XmlElementWrapper.NativeMethodInfoPtr_get_IsEmpty_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlElementWrapper>.NativeClassPtr, 100665489);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0005A4A4 File Offset: 0x000586A4
		public XmlElementWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0005A714 File Offset: 0x00058914
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x0005A748 File Offset: 0x00058948
		public unsafe XmlElement _element
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementWrapper.NativeFieldInfoPtr__element);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlElementWrapper.NativeFieldInfoPtr__element), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeFieldInfoPtr__element;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlElement_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_SetAttributeNode_Public_Virtual_Final_New_Void_IXmlNode_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefixOfNamespace_Public_Virtual_Final_New_String_String_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Public_Virtual_Final_New_get_Boolean_0;
	}
}
