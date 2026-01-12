using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200028C RID: 652
	public sealed class XPathNodeInfoAtom : Object
	{
		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060032F0 RID: 13040 RVA: 0x001109C0 File Offset: 0x0010EBC0
		public unsafe XPathNodePageInfo PageInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_PageInfo_Public_get_XPathNodePageInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XPathNodePageInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x00110A18 File Offset: 0x0010EC18
		public unsafe string LocalName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_LocalName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x060032F2 RID: 13042 RVA: 0x00110A64 File Offset: 0x0010EC64
		public unsafe string NamespaceUri
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_NamespaceUri_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x00110AB0 File Offset: 0x0010ECB0
		public unsafe string Prefix
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x060032F4 RID: 13044 RVA: 0x00110AFC File Offset: 0x0010ECFC
		public unsafe Il2CppReferenceArray<XPathNode> SiblingPage
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_SiblingPage_Public_get_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr3) : null;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x00110B54 File Offset: 0x0010ED54
		public unsafe Il2CppReferenceArray<XPathNode> ParentPage
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_ParentPage_Public_get_Il2CppReferenceArray_1_XPathNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr3) : null;
			}
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060032F6 RID: 13046 RVA: 0x00110BAC File Offset: 0x0010EDAC
		public unsafe XPathDocument Document
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_Document_Public_get_XPathDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XPathDocument>(intPtr3) : null;
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060032F7 RID: 13047 RVA: 0x00110C04 File Offset: 0x0010EE04
		public unsafe int LineNumberBase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_LineNumberBase_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x060032F8 RID: 13048 RVA: 0x00110C54 File Offset: 0x0010EE54
		public unsafe int LinePositionBase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XPathNodeInfoAtom.NativeMethodInfoPtr_get_LinePositionBase_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x00110CA4 File Offset: 0x0010EEA4
		// Note: this type is marked as 'beforefieldinit'.
		static XPathNodeInfoAtom()
		{
			Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.Cache", "XPathNodeInfoAtom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr);
			XPathNodeInfoAtom.NativeFieldInfoPtr__localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_localName");
			XPathNodeInfoAtom.NativeFieldInfoPtr__namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_namespaceUri");
			XPathNodeInfoAtom.NativeFieldInfoPtr__prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_prefix");
			XPathNodeInfoAtom.NativeFieldInfoPtr__pageParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_pageParent");
			XPathNodeInfoAtom.NativeFieldInfoPtr__pageSibling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_pageSibling");
			XPathNodeInfoAtom.NativeFieldInfoPtr__doc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_doc");
			XPathNodeInfoAtom.NativeFieldInfoPtr__lineNumBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_lineNumBase");
			XPathNodeInfoAtom.NativeFieldInfoPtr__linePosBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_linePosBase");
			XPathNodeInfoAtom.NativeFieldInfoPtr__pageInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, "_pageInfo");
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_PageInfo_Public_get_XPathNodePageInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670002);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_LocalName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670003);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_NamespaceUri_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670004);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670005);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_SiblingPage_Public_get_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670006);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_ParentPage_Public_get_Il2CppReferenceArray_1_XPathNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670007);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_Document_Public_get_XPathDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670008);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_LineNumberBase_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670009);
			XPathNodeInfoAtom.NativeMethodInfoPtr_get_LinePositionBase_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XPathNodeInfoAtom>.NativeClassPtr, 100670010);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000021EC File Offset: 0x000003EC
		public XPathNodeInfoAtom(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060032FB RID: 13051 RVA: 0x00110E3C File Offset: 0x0010F03C
		// (set) Token: 0x060032FC RID: 13052 RVA: 0x00110E65 File Offset: 0x0010F065
		public unsafe string _localName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__localName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__localName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x00110E8C File Offset: 0x0010F08C
		// (set) Token: 0x060032FE RID: 13054 RVA: 0x00110EB5 File Offset: 0x0010F0B5
		public unsafe string _namespaceUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__namespaceUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060032FF RID: 13055 RVA: 0x00110EDC File Offset: 0x0010F0DC
		// (set) Token: 0x06003300 RID: 13056 RVA: 0x00110F05 File Offset: 0x0010F105
		public unsafe string _prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x00110F2C File Offset: 0x0010F12C
		// (set) Token: 0x06003302 RID: 13058 RVA: 0x00110F60 File Offset: 0x0010F160
		public unsafe Il2CppReferenceArray<XPathNode> _pageParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__pageParent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__pageParent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06003303 RID: 13059 RVA: 0x00110F88 File Offset: 0x0010F188
		// (set) Token: 0x06003304 RID: 13060 RVA: 0x00110FBC File Offset: 0x0010F1BC
		public unsafe Il2CppReferenceArray<XPathNode> _pageSibling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__pageSibling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XPathNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__pageSibling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06003305 RID: 13061 RVA: 0x00110FE4 File Offset: 0x0010F1E4
		// (set) Token: 0x06003306 RID: 13062 RVA: 0x00111018 File Offset: 0x0010F218
		public unsafe XPathDocument _doc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__doc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XPathDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__doc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06003307 RID: 13063 RVA: 0x00111040 File Offset: 0x0010F240
		// (set) Token: 0x06003308 RID: 13064 RVA: 0x00111068 File Offset: 0x0010F268
		public unsafe int _lineNumBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__lineNumBase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__lineNumBase)) = value;
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x0011108C File Offset: 0x0010F28C
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x001110B4 File Offset: 0x0010F2B4
		public unsafe int _linePosBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__linePosBase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__linePosBase)) = value;
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x001110D8 File Offset: 0x0010F2D8
		// (set) Token: 0x0600330C RID: 13068 RVA: 0x0011110C File Offset: 0x0010F30C
		public unsafe XPathNodePageInfo _pageInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__pageInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XPathNodePageInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XPathNodeInfoAtom.NativeFieldInfoPtr__pageInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002874 RID: 10356
		private static readonly IntPtr NativeFieldInfoPtr__localName;

		// Token: 0x04002875 RID: 10357
		private static readonly IntPtr NativeFieldInfoPtr__namespaceUri;

		// Token: 0x04002876 RID: 10358
		private static readonly IntPtr NativeFieldInfoPtr__prefix;

		// Token: 0x04002877 RID: 10359
		private static readonly IntPtr NativeFieldInfoPtr__pageParent;

		// Token: 0x04002878 RID: 10360
		private static readonly IntPtr NativeFieldInfoPtr__pageSibling;

		// Token: 0x04002879 RID: 10361
		private static readonly IntPtr NativeFieldInfoPtr__doc;

		// Token: 0x0400287A RID: 10362
		private static readonly IntPtr NativeFieldInfoPtr__lineNumBase;

		// Token: 0x0400287B RID: 10363
		private static readonly IntPtr NativeFieldInfoPtr__linePosBase;

		// Token: 0x0400287C RID: 10364
		private static readonly IntPtr NativeFieldInfoPtr__pageInfo;

		// Token: 0x0400287D RID: 10365
		private static readonly IntPtr NativeMethodInfoPtr_get_PageInfo_Public_get_XPathNodePageInfo_0;

		// Token: 0x0400287E RID: 10366
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_get_String_0;

		// Token: 0x0400287F RID: 10367
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceUri_Public_get_String_0;

		// Token: 0x04002880 RID: 10368
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x04002881 RID: 10369
		private static readonly IntPtr NativeMethodInfoPtr_get_SiblingPage_Public_get_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x04002882 RID: 10370
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentPage_Public_get_Il2CppReferenceArray_1_XPathNode_0;

		// Token: 0x04002883 RID: 10371
		private static readonly IntPtr NativeMethodInfoPtr_get_Document_Public_get_XPathDocument_0;

		// Token: 0x04002884 RID: 10372
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumberBase_Public_get_Int32_0;

		// Token: 0x04002885 RID: 10373
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePositionBase_Public_get_Int32_0;
	}
}
