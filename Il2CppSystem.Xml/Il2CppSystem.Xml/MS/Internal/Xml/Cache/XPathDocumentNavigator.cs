using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000287 RID: 647
	public sealed class XPathDocumentNavigator : XPathNavigator
	{
		// Token: 0x06003295 RID: 12949 RVA: 0x0010ED00 File Offset: 0x0010CF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560014, XrefRangeEnd = 560020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XPathDocumentNavigator(Il2CppReferenceArray<XPathNode> pageCurrent, int idxCurrent, Il2CppReferenceArray<XPathNode> pageParent, int idxParent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pageCurrent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxCurrent;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pageParent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxParent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_XPathNode_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06003296 RID: 12950 RVA: 0x0010EDA0 File Offset: 0x0010CFA0
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560020, XrefRangeEnd = 560036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x0010EDEC File Offset: 0x0010CFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560036, XrefRangeEnd = 560045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override XPathNavigator Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_Clone_Public_Virtual_XPathNavigator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XPathNavigator>(intPtr3) : null;
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x0010EE44 File Offset: 0x0010D044
		public unsafe override XPathNodeType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XPathNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06003299 RID: 12953 RVA: 0x0010EE94 File Offset: 0x0010D094
		public unsafe override string LocalName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x0600329A RID: 12954 RVA: 0x0010EEE0 File Offset: 0x0010D0E0
		public unsafe override string NamespaceURI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x0600329B RID: 12955 RVA: 0x0010EF2C File Offset: 0x0010D12C
		public unsafe override string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x0010EF78 File Offset: 0x0010D178
		public unsafe override XmlNameTable NameTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
			}
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x0010EFD0 File Offset: 0x0010D1D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560045, XrefRangeEnd = 560057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref namespaceScope;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_MoveToFirstNamespace_Public_Virtual_Boolean_XPathNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x0010F034 File Offset: 0x0010D234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560057, XrefRangeEnd = 560064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scope;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_MoveToNextNamespace_Public_Virtual_Boolean_XPathNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x0010F098 File Offset: 0x0010D298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560064, XrefRangeEnd = 560065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_MoveToParent_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x0010F0E8 File Offset: 0x0010D2E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560065, XrefRangeEnd = 560067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSamePosition(XPathNavigator other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_IsSamePosition_Public_Virtual_Boolean_XPathNavigator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060032A1 RID: 12961 RVA: 0x0010F150 File Offset: 0x0010D350
		public unsafe override Object UnderlyingObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_UnderlyingObject_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x0010F1A8 File Offset: 0x0010D3A8
		[CallerCount(0)]
		public unsafe bool HasLineInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x0010F1F8 File Offset: 0x0010D3F8
		public unsafe int LineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x060032A4 RID: 12964 RVA: 0x0010F248 File Offset: 0x0010D448
		public unsafe int LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x0010F298 File Offset: 0x0010D498
		[CallerCount(0)]
		public unsafe int GetPositionHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocumentNavigator.NativeMethodInfoPtr_GetPositionHashCode_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x0010F2E8 File Offset: 0x0010D4E8
		// Note: this type is marked as 'beforefieldinit'.
		static XPathDocumentNavigator()
		{
			Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.Cache", "XPathDocumentNavigator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr);
			XPathDocumentNavigator.NativeFieldInfoPtr__pageCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, "_pageCurrent");
			XPathDocumentNavigator.NativeFieldInfoPtr__pageParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, "_pageParent");
			XPathDocumentNavigator.NativeFieldInfoPtr__idxCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, "_idxCurrent");
			XPathDocumentNavigator.NativeFieldInfoPtr__idxParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, "_idxParent");
			XPathDocumentNavigator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_XPathNode_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669955);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669956);
			XPathDocumentNavigator.NativeMethodInfoPtr_Clone_Public_Virtual_XPathNavigator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669957);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XPathNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669958);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669959);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669960);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669961);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669962);
			XPathDocumentNavigator.NativeMethodInfoPtr_MoveToFirstNamespace_Public_Virtual_Boolean_XPathNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669963);
			XPathDocumentNavigator.NativeMethodInfoPtr_MoveToNextNamespace_Public_Virtual_Boolean_XPathNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669964);
			XPathDocumentNavigator.NativeMethodInfoPtr_MoveToParent_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669965);
			XPathDocumentNavigator.NativeMethodInfoPtr_IsSamePosition_Public_Virtual_Boolean_XPathNavigator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669966);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_UnderlyingObject_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669967);
			XPathDocumentNavigator.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669968);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669969);
			XPathDocumentNavigator.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669970);
			XPathDocumentNavigator.NativeMethodInfoPtr_GetPositionHashCode_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocumentNavigator>.NativeClassPtr, 100669971);
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x0010F4BC File Offset: 0x0010D6BC
		public XPathDocumentNavigator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x0010F4C8 File Offset: 0x0010D6C8
		// (set) Token: 0x060032A9 RID: 12969 RVA: 0x0010F4FC File Offset: 0x0010D6FC
		public unsafe Il2CppReferenceArray<XPathNode> _pageCurrent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__pageCurrent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__pageCurrent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x0010F524 File Offset: 0x0010D724
		// (set) Token: 0x060032AB RID: 12971 RVA: 0x0010F558 File Offset: 0x0010D758
		public unsafe Il2CppReferenceArray<XPathNode> _pageParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__pageParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__pageParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060032AC RID: 12972 RVA: 0x0010F580 File Offset: 0x0010D780
		// (set) Token: 0x060032AD RID: 12973 RVA: 0x0010F5A8 File Offset: 0x0010D7A8
		public unsafe int _idxCurrent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__idxCurrent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__idxCurrent)) = value;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060032AE RID: 12974 RVA: 0x0010F5CC File Offset: 0x0010D7CC
		// (set) Token: 0x060032AF RID: 12975 RVA: 0x0010F5F4 File Offset: 0x0010D7F4
		public unsafe int _idxParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__idxParent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocumentNavigator.NativeFieldInfoPtr__idxParent)) = value;
			}
		}

		// Token: 0x04002835 RID: 10293
		private static readonly IntPtr NativeFieldInfoPtr__pageCurrent;

		// Token: 0x04002836 RID: 10294
		private static readonly IntPtr NativeFieldInfoPtr__pageParent;

		// Token: 0x04002837 RID: 10295
		private static readonly IntPtr NativeFieldInfoPtr__idxCurrent;

		// Token: 0x04002838 RID: 10296
		private static readonly IntPtr NativeFieldInfoPtr__idxParent;

		// Token: 0x04002839 RID: 10297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_XPathNode_Int32_Il2CppReferenceArray_1_XPathNode_Int32_0;

		// Token: 0x0400283A RID: 10298
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x0400283B RID: 10299
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_XPathNavigator_0;

		// Token: 0x0400283C RID: 10300
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XPathNodeType_0;

		// Token: 0x0400283D RID: 10301
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0;

		// Token: 0x0400283E RID: 10302
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0;

		// Token: 0x0400283F RID: 10303
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0;

		// Token: 0x04002840 RID: 10304
		private static readonly IntPtr NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0;

		// Token: 0x04002841 RID: 10305
		private static readonly IntPtr NativeMethodInfoPtr_MoveToFirstNamespace_Public_Virtual_Boolean_XPathNamespaceScope_0;

		// Token: 0x04002842 RID: 10306
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextNamespace_Public_Virtual_Boolean_XPathNamespaceScope_0;

		// Token: 0x04002843 RID: 10307
		private static readonly IntPtr NativeMethodInfoPtr_MoveToParent_Public_Virtual_Boolean_0;

		// Token: 0x04002844 RID: 10308
		private static readonly IntPtr NativeMethodInfoPtr_IsSamePosition_Public_Virtual_Boolean_XPathNavigator_0;

		// Token: 0x04002845 RID: 10309
		private static readonly IntPtr NativeMethodInfoPtr_get_UnderlyingObject_Public_Virtual_get_Object_0;

		// Token: 0x04002846 RID: 10310
		private static readonly IntPtr NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04002847 RID: 10311
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04002848 RID: 10312
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04002849 RID: 10313
		private static readonly IntPtr NativeMethodInfoPtr_GetPositionHashCode_Public_Int32_0;
	}
}
