using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200010D RID: 269
	public class XmlAttributes : Object
	{
		// Token: 0x060015FA RID: 5626 RVA: 0x0007B4C0 File Offset: 0x000796C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 515886, RefRangeEnd = 515888, XrefRangeStart = 515864, XrefRangeEnd = 515886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAttributes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0007B50C File Offset: 0x0007970C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 515980, RefRangeEnd = 515984, XrefRangeStart = 515888, XrefRangeEnd = 515980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAttributes(ICustomAttributeProvider provider)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr__ctor_Public_Void_ICustomAttributeProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x0007B570 File Offset: 0x00079770
		public unsafe XmlAnyAttributeAttribute XmlAnyAttribute
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlAnyAttribute_Public_get_XmlAnyAttributeAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlAnyAttributeAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x0007B5C8 File Offset: 0x000797C8
		public unsafe XmlAnyElementAttributes XmlAnyElements
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlAnyElements_Public_get_XmlAnyElementAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlAnyElementAttributes>(intPtr3) : null;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x0007B620 File Offset: 0x00079820
		public unsafe XmlArrayAttribute XmlArray
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlArray_Public_get_XmlArrayAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlArrayAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x0007B678 File Offset: 0x00079878
		public unsafe XmlArrayItemAttributes XmlArrayItems
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlArrayItems_Public_get_XmlArrayItemAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlArrayItemAttributes>(intPtr3) : null;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x0007B6D0 File Offset: 0x000798D0
		public unsafe XmlAttributeAttribute XmlAttribute
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlAttribute_Public_get_XmlAttributeAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlAttributeAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x0007B728 File Offset: 0x00079928
		public unsafe XmlChoiceIdentifierAttribute XmlChoiceIdentifier
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlChoiceIdentifier_Public_get_XmlChoiceIdentifierAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlChoiceIdentifierAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x0007B780 File Offset: 0x00079980
		public unsafe Object XmlDefaultValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlDefaultValue_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x0007B7D8 File Offset: 0x000799D8
		public unsafe XmlElementAttributes XmlElements
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlElements_Public_get_XmlElementAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElementAttributes>(intPtr3) : null;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x0007B830 File Offset: 0x00079A30
		public unsafe bool XmlIgnore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlIgnore_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x0007B880 File Offset: 0x00079A80
		public unsafe bool Xmlns
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_Xmlns_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x0007B8D0 File Offset: 0x00079AD0
		public unsafe XmlRootAttribute XmlRoot
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlRoot_Public_get_XmlRootAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlRootAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x0007B928 File Offset: 0x00079B28
		public unsafe XmlTextAttribute XmlText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlText_Public_get_XmlTextAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x0007B980 File Offset: 0x00079B80
		public unsafe XmlTypeAttribute XmlType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_XmlType_Public_get_XmlTypeAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x0007B9D8 File Offset: 0x00079BD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 516062, RefRangeEnd = 516063, XrefRangeStart = 515984, XrefRangeEnd = 516062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKeyHash(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x0007BA34 File Offset: 0x00079C34
		public unsafe Nullable<int> Order
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 516072, RefRangeEnd = 516075, XrefRangeStart = 516063, XrefRangeEnd = 516072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_Order_Internal_get_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x0007BA80 File Offset: 0x00079C80
		public unsafe int SortableOrder
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 516081, RefRangeEnd = 516083, XrefRangeStart = 516075, XrefRangeEnd = 516081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAttributes.NativeMethodInfoPtr_get_SortableOrder_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x0007BAD0 File Offset: 0x00079CD0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAttributes()
		{
			Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlAttributes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr);
			XmlAttributes.NativeFieldInfoPtr_xmlAnyAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlAnyAttribute");
			XmlAttributes.NativeFieldInfoPtr_xmlAnyElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlAnyElements");
			XmlAttributes.NativeFieldInfoPtr_xmlArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlArray");
			XmlAttributes.NativeFieldInfoPtr_xmlArrayItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlArrayItems");
			XmlAttributes.NativeFieldInfoPtr_xmlAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlAttribute");
			XmlAttributes.NativeFieldInfoPtr_xmlChoiceIdentifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlChoiceIdentifier");
			XmlAttributes.NativeFieldInfoPtr_xmlDefaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlDefaultValue");
			XmlAttributes.NativeFieldInfoPtr_xmlElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlElements");
			XmlAttributes.NativeFieldInfoPtr_xmlEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlEnum");
			XmlAttributes.NativeFieldInfoPtr_xmlIgnore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlIgnore");
			XmlAttributes.NativeFieldInfoPtr_xmlns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlns");
			XmlAttributes.NativeFieldInfoPtr_xmlRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlRoot");
			XmlAttributes.NativeFieldInfoPtr_xmlText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlText");
			XmlAttributes.NativeFieldInfoPtr_xmlType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, "xmlType");
			XmlAttributes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666463);
			XmlAttributes.NativeMethodInfoPtr__ctor_Public_Void_ICustomAttributeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666464);
			XmlAttributes.NativeMethodInfoPtr_get_XmlAnyAttribute_Public_get_XmlAnyAttributeAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666465);
			XmlAttributes.NativeMethodInfoPtr_get_XmlAnyElements_Public_get_XmlAnyElementAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666466);
			XmlAttributes.NativeMethodInfoPtr_get_XmlArray_Public_get_XmlArrayAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666467);
			XmlAttributes.NativeMethodInfoPtr_get_XmlArrayItems_Public_get_XmlArrayItemAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666468);
			XmlAttributes.NativeMethodInfoPtr_get_XmlAttribute_Public_get_XmlAttributeAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666469);
			XmlAttributes.NativeMethodInfoPtr_get_XmlChoiceIdentifier_Public_get_XmlChoiceIdentifierAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666470);
			XmlAttributes.NativeMethodInfoPtr_get_XmlDefaultValue_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666471);
			XmlAttributes.NativeMethodInfoPtr_get_XmlElements_Public_get_XmlElementAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666472);
			XmlAttributes.NativeMethodInfoPtr_get_XmlIgnore_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666473);
			XmlAttributes.NativeMethodInfoPtr_get_Xmlns_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666474);
			XmlAttributes.NativeMethodInfoPtr_get_XmlRoot_Public_get_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666475);
			XmlAttributes.NativeMethodInfoPtr_get_XmlText_Public_get_XmlTextAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666476);
			XmlAttributes.NativeMethodInfoPtr_get_XmlType_Public_get_XmlTypeAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666477);
			XmlAttributes.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666478);
			XmlAttributes.NativeMethodInfoPtr_get_Order_Internal_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666479);
			XmlAttributes.NativeMethodInfoPtr_get_SortableOrder_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAttributes>.NativeClassPtr, 100666480);
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlAttributes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x0007BD80 File Offset: 0x00079F80
		// (set) Token: 0x0600160F RID: 5647 RVA: 0x0007BDB4 File Offset: 0x00079FB4
		public unsafe XmlAnyAttributeAttribute xmlAnyAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlAnyAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAnyAttributeAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlAnyAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x0007BDDC File Offset: 0x00079FDC
		// (set) Token: 0x06001611 RID: 5649 RVA: 0x0007BE10 File Offset: 0x0007A010
		public unsafe XmlAnyElementAttributes xmlAnyElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlAnyElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAnyElementAttributes>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlAnyElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x0007BE38 File Offset: 0x0007A038
		// (set) Token: 0x06001613 RID: 5651 RVA: 0x0007BE6C File Offset: 0x0007A06C
		public unsafe XmlArrayAttribute xmlArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlArrayAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x0007BE94 File Offset: 0x0007A094
		// (set) Token: 0x06001615 RID: 5653 RVA: 0x0007BEC8 File Offset: 0x0007A0C8
		public unsafe XmlArrayItemAttributes xmlArrayItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlArrayItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlArrayItemAttributes>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlArrayItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x0007BEF0 File Offset: 0x0007A0F0
		// (set) Token: 0x06001617 RID: 5655 RVA: 0x0007BF24 File Offset: 0x0007A124
		public unsafe XmlAttributeAttribute xmlAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlAttributeAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001618 RID: 5656 RVA: 0x0007BF4C File Offset: 0x0007A14C
		// (set) Token: 0x06001619 RID: 5657 RVA: 0x0007BF80 File Offset: 0x0007A180
		public unsafe XmlChoiceIdentifierAttribute xmlChoiceIdentifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlChoiceIdentifier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlChoiceIdentifierAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlChoiceIdentifier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x0007BFA8 File Offset: 0x0007A1A8
		// (set) Token: 0x0600161B RID: 5659 RVA: 0x0007BFDC File Offset: 0x0007A1DC
		public unsafe Object xmlDefaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlDefaultValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlDefaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x0600161C RID: 5660 RVA: 0x0007C004 File Offset: 0x0007A204
		// (set) Token: 0x0600161D RID: 5661 RVA: 0x0007C038 File Offset: 0x0007A238
		public unsafe XmlElementAttributes xmlElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElementAttributes>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x0007C060 File Offset: 0x0007A260
		// (set) Token: 0x0600161F RID: 5663 RVA: 0x0007C094 File Offset: 0x0007A294
		public unsafe XmlEnumAttribute xmlEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlEnum);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlEnumAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlEnum), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001620 RID: 5664 RVA: 0x0007C0BC File Offset: 0x0007A2BC
		// (set) Token: 0x06001621 RID: 5665 RVA: 0x0007C0E4 File Offset: 0x0007A2E4
		public unsafe bool xmlIgnore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlIgnore);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlIgnore)) = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x0007C108 File Offset: 0x0007A308
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x0007C130 File Offset: 0x0007A330
		public unsafe bool xmlns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlns);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlns)) = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x0007C154 File Offset: 0x0007A354
		// (set) Token: 0x06001625 RID: 5669 RVA: 0x0007C188 File Offset: 0x0007A388
		public unsafe XmlRootAttribute xmlRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlRootAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x0007C1B0 File Offset: 0x0007A3B0
		// (set) Token: 0x06001627 RID: 5671 RVA: 0x0007C1E4 File Offset: 0x0007A3E4
		public unsafe XmlTextAttribute xmlText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x0007C20C File Offset: 0x0007A40C
		// (set) Token: 0x06001629 RID: 5673 RVA: 0x0007C240 File Offset: 0x0007A440
		public unsafe XmlTypeAttribute xmlType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlAttributes.NativeFieldInfoPtr_xmlType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001274 RID: 4724
		private static readonly IntPtr NativeFieldInfoPtr_xmlAnyAttribute;

		// Token: 0x04001275 RID: 4725
		private static readonly IntPtr NativeFieldInfoPtr_xmlAnyElements;

		// Token: 0x04001276 RID: 4726
		private static readonly IntPtr NativeFieldInfoPtr_xmlArray;

		// Token: 0x04001277 RID: 4727
		private static readonly IntPtr NativeFieldInfoPtr_xmlArrayItems;

		// Token: 0x04001278 RID: 4728
		private static readonly IntPtr NativeFieldInfoPtr_xmlAttribute;

		// Token: 0x04001279 RID: 4729
		private static readonly IntPtr NativeFieldInfoPtr_xmlChoiceIdentifier;

		// Token: 0x0400127A RID: 4730
		private static readonly IntPtr NativeFieldInfoPtr_xmlDefaultValue;

		// Token: 0x0400127B RID: 4731
		private static readonly IntPtr NativeFieldInfoPtr_xmlElements;

		// Token: 0x0400127C RID: 4732
		private static readonly IntPtr NativeFieldInfoPtr_xmlEnum;

		// Token: 0x0400127D RID: 4733
		private static readonly IntPtr NativeFieldInfoPtr_xmlIgnore;

		// Token: 0x0400127E RID: 4734
		private static readonly IntPtr NativeFieldInfoPtr_xmlns;

		// Token: 0x0400127F RID: 4735
		private static readonly IntPtr NativeFieldInfoPtr_xmlRoot;

		// Token: 0x04001280 RID: 4736
		private static readonly IntPtr NativeFieldInfoPtr_xmlText;

		// Token: 0x04001281 RID: 4737
		private static readonly IntPtr NativeFieldInfoPtr_xmlType;

		// Token: 0x04001282 RID: 4738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001283 RID: 4739
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ICustomAttributeProvider_0;

		// Token: 0x04001284 RID: 4740
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlAnyAttribute_Public_get_XmlAnyAttributeAttribute_0;

		// Token: 0x04001285 RID: 4741
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlAnyElements_Public_get_XmlAnyElementAttributes_0;

		// Token: 0x04001286 RID: 4742
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlArray_Public_get_XmlArrayAttribute_0;

		// Token: 0x04001287 RID: 4743
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlArrayItems_Public_get_XmlArrayItemAttributes_0;

		// Token: 0x04001288 RID: 4744
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlAttribute_Public_get_XmlAttributeAttribute_0;

		// Token: 0x04001289 RID: 4745
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlChoiceIdentifier_Public_get_XmlChoiceIdentifierAttribute_0;

		// Token: 0x0400128A RID: 4746
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlDefaultValue_Public_get_Object_0;

		// Token: 0x0400128B RID: 4747
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlElements_Public_get_XmlElementAttributes_0;

		// Token: 0x0400128C RID: 4748
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlIgnore_Public_get_Boolean_0;

		// Token: 0x0400128D RID: 4749
		private static readonly IntPtr NativeMethodInfoPtr_get_Xmlns_Public_get_Boolean_0;

		// Token: 0x0400128E RID: 4750
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlRoot_Public_get_XmlRootAttribute_0;

		// Token: 0x0400128F RID: 4751
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlText_Public_get_XmlTextAttribute_0;

		// Token: 0x04001290 RID: 4752
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlType_Public_get_XmlTypeAttribute_0;

		// Token: 0x04001291 RID: 4753
		private static readonly IntPtr NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0;

		// Token: 0x04001292 RID: 4754
		private static readonly IntPtr NativeMethodInfoPtr_get_Order_Internal_get_Nullable_1_Int32_0;

		// Token: 0x04001293 RID: 4755
		private static readonly IntPtr NativeMethodInfoPtr_get_SortableOrder_Internal_get_Int32_0;
	}
}
