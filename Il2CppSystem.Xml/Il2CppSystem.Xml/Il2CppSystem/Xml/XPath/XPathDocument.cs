using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using MS.Internal.Xml.Cache;

namespace Il2CppSystem.Xml.XPath
{
	// Token: 0x020000E8 RID: 232
	public class XPathDocument : Object
	{
		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x0007354C File Offset: 0x0007174C
		public unsafe XmlNameTable NameTable
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocument.NativeMethodInfoPtr_get_NameTable_Internal_get_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x000735A4 File Offset: 0x000717A4
		public unsafe bool HasLineInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathDocument.NativeMethodInfoPtr_get_HasLineInfo_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x000735F4 File Offset: 0x000717F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 513732, RefRangeEnd = 513733, XrefRangeStart = 513731, XrefRangeEnd = 513732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetXmlNamespaceNode(out Il2CppReferenceArray<XPathNode> pageXmlNmsp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XPathDocument.NativeMethodInfoPtr_GetXmlNamespaceNode_Internal_Int32_byref_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				pageXmlNmsp = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x00073674 File Offset: 0x00071874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 513743, RefRangeEnd = 513744, XrefRangeStart = 513733, XrefRangeEnd = 513743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LookupNamespaces(Il2CppReferenceArray<XPathNode> pageElem, int idxElem, out Il2CppReferenceArray<XPathNode> pageNmsp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pageElem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idxElem;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XPathDocument.NativeMethodInfoPtr_LookupNamespaces_Internal_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			pageNmsp = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x00073720 File Offset: 0x00071920
		// Note: this type is marked as 'beforefieldinit'.
		static XPathDocument()
		{
			Il2CppClassPointerStore<XPathDocument>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.XPath", "XPathDocument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr);
			XPathDocument.NativeFieldInfoPtr_pageXmlNmsp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, "pageXmlNmsp");
			XPathDocument.NativeFieldInfoPtr_idxXmlNmsp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, "idxXmlNmsp");
			XPathDocument.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, "nameTable");
			XPathDocument.NativeFieldInfoPtr_hasLineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, "hasLineInfo");
			XPathDocument.NativeFieldInfoPtr_mapNmsp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, "mapNmsp");
			XPathDocument.NativeMethodInfoPtr_get_NameTable_Internal_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, 100666271);
			XPathDocument.NativeMethodInfoPtr_get_HasLineInfo_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, 100666272);
			XPathDocument.NativeMethodInfoPtr_GetXmlNamespaceNode_Internal_Int32_byref_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, 100666273);
			XPathDocument.NativeMethodInfoPtr_LookupNamespaces_Internal_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathDocument>.NativeClassPtr, 100666274);
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x000021EC File Offset: 0x000003EC
		public XPathDocument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x00073804 File Offset: 0x00071A04
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x00073838 File Offset: 0x00071A38
		public unsafe Il2CppReferenceArray<XPathNode> pageXmlNmsp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_pageXmlNmsp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_pageXmlNmsp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x00073860 File Offset: 0x00071A60
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x00073888 File Offset: 0x00071A88
		public unsafe int idxXmlNmsp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_idxXmlNmsp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_idxXmlNmsp)) = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x000738AC File Offset: 0x00071AAC
		// (set) Token: 0x0600145A RID: 5210 RVA: 0x000738E0 File Offset: 0x00071AE0
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x00073908 File Offset: 0x00071B08
		// (set) Token: 0x0600145C RID: 5212 RVA: 0x00073930 File Offset: 0x00071B30
		public unsafe bool hasLineInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_hasLineInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_hasLineInfo)) = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x00073954 File Offset: 0x00071B54
		// (set) Token: 0x0600145E RID: 5214 RVA: 0x00073988 File Offset: 0x00071B88
		public unsafe Dictionary<XPathNodeRef, XPathNodeRef> mapNmsp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_mapNmsp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XPathNodeRef, XPathNodeRef>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathDocument.NativeFieldInfoPtr_mapNmsp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001148 RID: 4424
		private static readonly IntPtr NativeFieldInfoPtr_pageXmlNmsp;

		// Token: 0x04001149 RID: 4425
		private static readonly IntPtr NativeFieldInfoPtr_idxXmlNmsp;

		// Token: 0x0400114A RID: 4426
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x0400114B RID: 4427
		private static readonly IntPtr NativeFieldInfoPtr_hasLineInfo;

		// Token: 0x0400114C RID: 4428
		private static readonly IntPtr NativeFieldInfoPtr_mapNmsp;

		// Token: 0x0400114D RID: 4429
		private static readonly IntPtr NativeMethodInfoPtr_get_NameTable_Internal_get_XmlNameTable_0;

		// Token: 0x0400114E RID: 4430
		private static readonly IntPtr NativeMethodInfoPtr_get_HasLineInfo_Internal_get_Boolean_0;

		// Token: 0x0400114F RID: 4431
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlNamespaceNode_Internal_Int32_byref_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x04001150 RID: 4432
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespaces_Internal_Int32_Il2CppReferenceArray_1_XPathNode_Int32_byref_Il2CppReferenceArray_1_XPathNode_0;
	}
}
