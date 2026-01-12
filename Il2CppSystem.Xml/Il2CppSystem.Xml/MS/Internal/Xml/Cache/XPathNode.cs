using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000288 RID: 648
	public sealed class XPathNode : ValueType
	{
		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x060032B0 RID: 12976 RVA: 0x0010F618 File Offset: 0x0010D818
		public unsafe XPathNodeType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_NodeType_Public_get_XPathNodeType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x0010F670 File Offset: 0x0010D870
		public unsafe string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x060032B2 RID: 12978 RVA: 0x0010F6C0 File Offset: 0x0010D8C0
		public unsafe string LocalName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560067, RefRangeEnd = 560070, XrefRangeStart = 560067, XrefRangeEnd = 560067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_LocalName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x060032B3 RID: 12979 RVA: 0x0010F710 File Offset: 0x0010D910
		public unsafe string NamespaceUri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_NamespaceUri_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x060032B4 RID: 12980 RVA: 0x0010F760 File Offset: 0x0010D960
		public unsafe XPathDocument Document
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_Document_Public_get_XPathDocument_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XPathDocument>(intPtr3) : null;
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x0010F7BC File Offset: 0x0010D9BC
		public unsafe int LineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_LineNumber_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x060032B6 RID: 12982 RVA: 0x0010F814 File Offset: 0x0010DA14
		public unsafe int LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_LinePosition_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x0010F86C File Offset: 0x0010DA6C
		public unsafe int CollapsedLinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_CollapsedLinePosition_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x060032B8 RID: 12984 RVA: 0x0010F8C4 File Offset: 0x0010DAC4
		public unsafe XPathNodePageInfo PageInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_PageInfo_Public_get_XPathNodePageInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XPathNodePageInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x0010F920 File Offset: 0x0010DB20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560070, XrefRangeEnd = 560071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetParent(out Il2CppReferenceArray<XPathNode> pageNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_GetParent_Public_Int32_byref_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				pageNode = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x0010F9A4 File Offset: 0x0010DBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560071, XrefRangeEnd = 560072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSibling(out Il2CppReferenceArray<XPathNode> pageNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_GetSibling_Public_Int32_byref_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				pageNode = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x0010FA28 File Offset: 0x0010DC28
		public unsafe bool IsXmlNamespaceNode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 560075, RefRangeEnd = 560076, XrefRangeStart = 560072, XrefRangeEnd = 560075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_IsXmlNamespaceNode_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x0010FA80 File Offset: 0x0010DC80
		public unsafe bool HasSibling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_HasSibling_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x0010FAD8 File Offset: 0x0010DCD8
		public unsafe bool HasCollapsedText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_HasCollapsedText_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x060032BE RID: 12990 RVA: 0x0010FB30 File Offset: 0x0010DD30
		public unsafe bool IsText
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 560076, XrefRangeEnd = 560080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_IsText_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x060032BF RID: 12991 RVA: 0x0010FB88 File Offset: 0x0010DD88
		public unsafe bool HasNamespaceDecls
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_HasNamespaceDecls_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x060032C0 RID: 12992 RVA: 0x0010FBE0 File Offset: 0x0010DDE0
		public unsafe string Value
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNode.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x0010FC30 File Offset: 0x0010DE30
		// Note: this type is marked as 'beforefieldinit'.
		static XPathNode()
		{
			Il2CppClassPointerStore<XPathNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.Cache", "XPathNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathNode>.NativeClassPtr);
			XPathNode.NativeFieldInfoPtr__info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_info");
			XPathNode.NativeFieldInfoPtr__idxSibling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_idxSibling");
			XPathNode.NativeFieldInfoPtr__idxParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_idxParent");
			XPathNode.NativeFieldInfoPtr__idxSimilar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_idxSimilar");
			XPathNode.NativeFieldInfoPtr__posOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_posOffset");
			XPathNode.NativeFieldInfoPtr__props = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_props");
			XPathNode.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, "_value");
			XPathNode.NativeMethodInfoPtr_get_NodeType_Public_get_XPathNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669972);
			XPathNode.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669973);
			XPathNode.NativeMethodInfoPtr_get_LocalName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669974);
			XPathNode.NativeMethodInfoPtr_get_NamespaceUri_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669975);
			XPathNode.NativeMethodInfoPtr_get_Document_Public_get_XPathDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669976);
			XPathNode.NativeMethodInfoPtr_get_LineNumber_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669977);
			XPathNode.NativeMethodInfoPtr_get_LinePosition_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669978);
			XPathNode.NativeMethodInfoPtr_get_CollapsedLinePosition_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669979);
			XPathNode.NativeMethodInfoPtr_get_PageInfo_Public_get_XPathNodePageInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669980);
			XPathNode.NativeMethodInfoPtr_GetParent_Public_Int32_byref_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669981);
			XPathNode.NativeMethodInfoPtr_GetSibling_Public_Int32_byref_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669982);
			XPathNode.NativeMethodInfoPtr_get_IsXmlNamespaceNode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669983);
			XPathNode.NativeMethodInfoPtr_get_HasSibling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669984);
			XPathNode.NativeMethodInfoPtr_get_HasCollapsedText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669985);
			XPathNode.NativeMethodInfoPtr_get_IsText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669986);
			XPathNode.NativeMethodInfoPtr_get_HasNamespaceDecls_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669987);
			XPathNode.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNode>.NativeClassPtr, 100669988);
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x0000A113 File Offset: 0x00008313
		public XPathNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x0010FE40 File Offset: 0x0010E040
		public XPathNode()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XPathNode>.NativeClassPtr))
		{
		}

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x060032C4 RID: 12996 RVA: 0x0010FE54 File Offset: 0x0010E054
		// (set) Token: 0x060032C5 RID: 12997 RVA: 0x0010FE88 File Offset: 0x0010E088
		public unsafe XPathNodeInfoAtom _info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XPathNodeInfoAtom>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x060032C6 RID: 12998 RVA: 0x0010FEB0 File Offset: 0x0010E0B0
		// (set) Token: 0x060032C7 RID: 12999 RVA: 0x0010FED8 File Offset: 0x0010E0D8
		public unsafe ushort _idxSibling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__idxSibling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__idxSibling)) = value;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x060032C8 RID: 13000 RVA: 0x0010FEFC File Offset: 0x0010E0FC
		// (set) Token: 0x060032C9 RID: 13001 RVA: 0x0010FF24 File Offset: 0x0010E124
		public unsafe ushort _idxParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__idxParent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__idxParent)) = value;
			}
		}

		// Token: 0x170010DC RID: 4316
		// (get) Token: 0x060032CA RID: 13002 RVA: 0x0010FF48 File Offset: 0x0010E148
		// (set) Token: 0x060032CB RID: 13003 RVA: 0x0010FF70 File Offset: 0x0010E170
		public unsafe ushort _idxSimilar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__idxSimilar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__idxSimilar)) = value;
			}
		}

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x060032CC RID: 13004 RVA: 0x0010FF94 File Offset: 0x0010E194
		// (set) Token: 0x060032CD RID: 13005 RVA: 0x0010FFBC File Offset: 0x0010E1BC
		public unsafe ushort _posOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__posOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__posOffset)) = value;
			}
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x060032CE RID: 13006 RVA: 0x0010FFE0 File Offset: 0x0010E1E0
		// (set) Token: 0x060032CF RID: 13007 RVA: 0x00110008 File Offset: 0x0010E208
		public unsafe uint _props
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__props);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__props)) = value;
			}
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060032D0 RID: 13008 RVA: 0x0011002C File Offset: 0x0010E22C
		// (set) Token: 0x060032D1 RID: 13009 RVA: 0x00110055 File Offset: 0x0010E255
		public unsafe string _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNode.NativeFieldInfoPtr__value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400284A RID: 10314
		private static readonly IntPtr NativeFieldInfoPtr__info;

		// Token: 0x0400284B RID: 10315
		private static readonly IntPtr NativeFieldInfoPtr__idxSibling;

		// Token: 0x0400284C RID: 10316
		private static readonly IntPtr NativeFieldInfoPtr__idxParent;

		// Token: 0x0400284D RID: 10317
		private static readonly IntPtr NativeFieldInfoPtr__idxSimilar;

		// Token: 0x0400284E RID: 10318
		private static readonly IntPtr NativeFieldInfoPtr__posOffset;

		// Token: 0x0400284F RID: 10319
		private static readonly IntPtr NativeFieldInfoPtr__props;

		// Token: 0x04002850 RID: 10320
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04002851 RID: 10321
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_get_XPathNodeType_0;

		// Token: 0x04002852 RID: 10322
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x04002853 RID: 10323
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_get_String_0;

		// Token: 0x04002854 RID: 10324
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceUri_Public_get_String_0;

		// Token: 0x04002855 RID: 10325
		private static readonly IntPtr NativeMethodInfoPtr_get_Document_Public_get_XPathDocument_0;

		// Token: 0x04002856 RID: 10326
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Public_get_Int32_0;

		// Token: 0x04002857 RID: 10327
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Public_get_Int32_0;

		// Token: 0x04002858 RID: 10328
		private static readonly IntPtr NativeMethodInfoPtr_get_CollapsedLinePosition_Public_get_Int32_0;

		// Token: 0x04002859 RID: 10329
		private static readonly IntPtr NativeMethodInfoPtr_get_PageInfo_Public_get_XPathNodePageInfo_0;

		// Token: 0x0400285A RID: 10330
		private static readonly IntPtr NativeMethodInfoPtr_GetParent_Public_Int32_byref_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x0400285B RID: 10331
		private static readonly IntPtr NativeMethodInfoPtr_GetSibling_Public_Int32_byref_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x0400285C RID: 10332
		private static readonly IntPtr NativeMethodInfoPtr_get_IsXmlNamespaceNode_Public_get_Boolean_0;

		// Token: 0x0400285D RID: 10333
		private static readonly IntPtr NativeMethodInfoPtr_get_HasSibling_Public_get_Boolean_0;

		// Token: 0x0400285E RID: 10334
		private static readonly IntPtr NativeMethodInfoPtr_get_HasCollapsedText_Public_get_Boolean_0;

		// Token: 0x0400285F RID: 10335
		private static readonly IntPtr NativeMethodInfoPtr_get_IsText_Public_get_Boolean_0;

		// Token: 0x04002860 RID: 10336
		private static readonly IntPtr NativeMethodInfoPtr_get_HasNamespaceDecls_Public_get_Boolean_0;

		// Token: 0x04002861 RID: 10337
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;
	}
}
