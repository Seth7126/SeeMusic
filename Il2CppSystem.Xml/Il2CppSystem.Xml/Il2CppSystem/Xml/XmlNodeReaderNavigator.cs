using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000A9 RID: 169
	public class XmlNodeReaderNavigator : Object
	{
		// Token: 0x0600103C RID: 4156 RVA: 0x0005C100 File Offset: 0x0005A300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 505914, RefRangeEnd = 505915, XrefRangeStart = 505879, XrefRangeEnd = 505914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeReaderNavigator(XmlNode node)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr__ctor_Public_Void_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0005C164 File Offset: 0x0005A364
		public unsafe XmlNodeType NodeType
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 505915, RefRangeEnd = 505919, XrefRangeStart = 505915, XrefRangeEnd = 505915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_NodeType_Public_get_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0005C1B4 File Offset: 0x0005A3B4
		public unsafe string NamespaceURI
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505919, XrefRangeEnd = 505920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_NamespaceURI_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0005C200 File Offset: 0x0005A400
		public unsafe string Name
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 505921, RefRangeEnd = 505922, XrefRangeStart = 505920, XrefRangeEnd = 505921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x0005C24C File Offset: 0x0005A44C
		public unsafe string LocalName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505922, XrefRangeEnd = 505924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_LocalName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0005C298 File Offset: 0x0005A498
		public unsafe bool CreatedOnAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_CreatedOnAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0005C2E8 File Offset: 0x0005A4E8
		[CallerCount(0)]
		public unsafe bool IsLocalNameEmpty(XmlNodeType nt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_IsLocalNameEmpty_Private_Boolean_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0005C34C File Offset: 0x0005A54C
		public unsafe string Prefix
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x0005C398 File Offset: 0x0005A598
		public unsafe string Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 505945, RefRangeEnd = 505946, XrefRangeStart = 505924, XrefRangeEnd = 505945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0005C3E4 File Offset: 0x0005A5E4
		public unsafe string BaseURI
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505946, XrefRangeEnd = 505947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_BaseURI_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0005C430 File Offset: 0x0005A630
		public unsafe XmlSpace XmlSpace
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505947, XrefRangeEnd = 505948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_XmlSpace_Public_get_XmlSpace_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0005C480 File Offset: 0x0005A680
		public unsafe string XmlLang
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505948, XrefRangeEnd = 505949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_XmlLang_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0005C4CC File Offset: 0x0005A6CC
		public unsafe bool IsEmptyElement
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 505950, RefRangeEnd = 505953, XrefRangeStart = 505949, XrefRangeEnd = 505950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_IsEmptyElement_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0005C51C File Offset: 0x0005A71C
		public unsafe bool IsDefault
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505953, XrefRangeEnd = 505954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_IsDefault_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0005C56C File Offset: 0x0005A76C
		public unsafe IXmlSchemaInfo SchemaInfo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505954, XrefRangeEnd = 505955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_SchemaInfo_Public_get_IXmlSchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlSchemaInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0005C5C4 File Offset: 0x0005A7C4
		public unsafe XmlNameTable NameTable
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_NameTable_Public_get_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0005C61C File Offset: 0x0005A81C
		public unsafe int AttributeCount
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 505957, RefRangeEnd = 505959, XrefRangeStart = 505955, XrefRangeEnd = 505957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_AttributeCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0005C66C File Offset: 0x0005A86C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505960, RefRangeEnd = 505962, XrefRangeStart = 505959, XrefRangeEnd = 505960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckIndexCondition(int attributeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attributeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_CheckIndexCondition_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0005C6C0 File Offset: 0x0005A8C0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 505980, RefRangeEnd = 505985, XrefRangeStart = 505962, XrefRangeEnd = 505980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitDecAttr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_InitDecAttr_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0005C704 File Offset: 0x0005A904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505985, XrefRangeEnd = 505994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDeclarationAttr(XmlDeclaration decl, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDeclarationAttr_Public_String_XmlDeclaration_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0005C780 File Offset: 0x0005A980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505994, XrefRangeEnd = 505995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDeclarationAttr(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDeclarationAttr_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0005C7E0 File Offset: 0x0005A9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505995, XrefRangeEnd = 505997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDecAttrInd(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDecAttrInd_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0005C848 File Offset: 0x0005AA48
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 506007, RefRangeEnd = 506012, XrefRangeStart = 505997, XrefRangeEnd = 506007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitDocTypeAttr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_InitDocTypeAttr_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0005C88C File Offset: 0x0005AA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506012, XrefRangeEnd = 506018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDocumentTypeAttr(XmlDocumentType docType, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(docType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDocumentTypeAttr_Public_String_XmlDocumentType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0005C908 File Offset: 0x0005AB08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506018, XrefRangeEnd = 506019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetDocumentTypeAttr(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDocumentTypeAttr_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0005C968 File Offset: 0x0005AB68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506019, XrefRangeEnd = 506021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDocTypeAttrInd(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDocTypeAttrInd_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0005C9D0 File Offset: 0x0005ABD0
		[CallerCount(0)]
		public unsafe string GetAttributeFromElement(XmlElement elem, string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttributeFromElement_Private_String_XmlElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0005CA4C File Offset: 0x0005AC4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506032, RefRangeEnd = 506033, XrefRangeStart = 506021, XrefRangeEnd = 506032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttribute_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0005CAB0 File Offset: 0x0005ACB0
		[CallerCount(0)]
		public unsafe string GetAttributeFromElement(XmlElement elem, string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttributeFromElement_Private_String_XmlElement_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0005CB44 File Offset: 0x0005AD44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506044, RefRangeEnd = 506045, XrefRangeStart = 506033, XrefRangeEnd = 506044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAttribute(string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttribute_Public_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0005CBC0 File Offset: 0x0005ADC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506048, RefRangeEnd = 506049, XrefRangeStart = 506045, XrefRangeEnd = 506048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAttribute(int attributeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attributeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttribute_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0005CC20 File Offset: 0x0005AE20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506049, XrefRangeEnd = 506050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogMove(int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_LogMove_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0005CC74 File Offset: 0x0005AE74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506050, XrefRangeEnd = 506051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RollBackMove(ref int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_RollBackMove_Public_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0005CCCC File Offset: 0x0005AECC
		public unsafe bool IsOnDeclOrDocType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_IsOnDeclOrDocType_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0005CD1C File Offset: 0x0005AF1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 506053, RefRangeEnd = 506055, XrefRangeStart = 506051, XrefRangeEnd = 506053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetToAttribute(ref int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_ResetToAttribute_Public_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x0005CD74 File Offset: 0x0005AF74
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 506062, RefRangeEnd = 506067, XrefRangeStart = 506055, XrefRangeEnd = 506062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetMove(ref int level, ref XmlNodeType nt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_ResetMove_Public_Void_byref_Int32_byref_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0005CDE0 File Offset: 0x0005AFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506067, XrefRangeEnd = 506070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0005CE48 File Offset: 0x0005B048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506070, XrefRangeEnd = 506074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToAttributeFromElement(XmlElement elem, string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttributeFromElement_Private_Boolean_XmlElement_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0005CEE0 File Offset: 0x0005B0E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 506077, RefRangeEnd = 506079, XrefRangeStart = 506074, XrefRangeEnd = 506077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToAttribute(string name, string namespaceURI)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceURI);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0005CF60 File Offset: 0x0005B160
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506081, RefRangeEnd = 506082, XrefRangeStart = 506079, XrefRangeEnd = 506081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveToAttribute(int attributeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref attributeIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttribute_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0005CFB4 File Offset: 0x0005B1B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506085, RefRangeEnd = 506086, XrefRangeStart = 506082, XrefRangeEnd = 506085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToNextAttribute(ref int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToNextAttribute_Public_Boolean_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0005D018 File Offset: 0x0005B218
		[CallerCount(0)]
		public unsafe bool MoveToParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToParent_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0005D068 File Offset: 0x0005B268
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506086, RefRangeEnd = 506087, XrefRangeStart = 506086, XrefRangeEnd = 506086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToFirstChild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToFirstChild_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0005D0B8 File Offset: 0x0005B2B8
		[CallerCount(0)]
		public unsafe bool MoveToNextSibling(XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToNextSibling_Private_Boolean_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0005D120 File Offset: 0x0005B320
		[CallerCount(0)]
		public unsafe bool MoveToNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToNext_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x0005D170 File Offset: 0x0005B370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506087, XrefRangeEnd = 506088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToElement_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x0005D1C0 File Offset: 0x0005B3C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 506108, RefRangeEnd = 506112, XrefRangeStart = 506088, XrefRangeEnd = 506108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LookupNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_LookupNamespace_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x0005D224 File Offset: 0x0005B424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 506112, XrefRangeEnd = 506126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string DefaultLookupNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_DefaultLookupNamespace_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0005D288 File Offset: 0x0005B488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506156, RefRangeEnd = 506157, XrefRangeStart = 506126, XrefRangeEnd = 506156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LookupPrefix(string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_LookupPrefix_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0005D2EC File Offset: 0x0005B4EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506206, RefRangeEnd = 506207, XrefRangeStart = 506157, XrefRangeEnd = 506206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scope;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_GetNamespacesInScope_Internal_IDictionary_2_String_String_XmlNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0005D354 File Offset: 0x0005B554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 506208, RefRangeEnd = 506209, XrefRangeStart = 506207, XrefRangeEnd = 506208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadAttributeValue(ref int level, ref bool bResolveEntity, ref XmlNodeType nt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &level;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bResolveEntity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_ReadAttributeValue_Public_Boolean_byref_Int32_byref_Boolean_byref_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0005D3E0 File Offset: 0x0005B5E0
		public unsafe XmlDocument Document
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Document_Public_get_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr3) : null;
			}
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0005D438 File Offset: 0x0005B638
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNodeReaderNavigator()
		{
			Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlNodeReaderNavigator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr);
			XmlNodeReaderNavigator.NativeFieldInfoPtr_curNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "curNode");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_elemNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "elemNode");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_logNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "logNode");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_attrIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "attrIndex");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_logAttrIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "logAttrIndex");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "nameTable");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_doc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "doc");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_nAttrInd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "nAttrInd");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_nDeclarationAttrCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "nDeclarationAttrCount");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_nDocTypeAttrCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "nDocTypeAttrCount");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_nLogLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "nLogLevel");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_nLogAttrInd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "nLogAttrInd");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_bLogOnAttrVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "bLogOnAttrVal");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_bCreatedOnAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "bCreatedOnAttribute");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_decNodeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "decNodeAttributes");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_docTypeNodeAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "docTypeNodeAttributes");
			XmlNodeReaderNavigator.NativeFieldInfoPtr_bOnAttrVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "bOnAttrVal");
			XmlNodeReaderNavigator.NativeMethodInfoPtr__ctor_Public_Void_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665646);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_NodeType_Public_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665647);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_NamespaceURI_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665648);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665649);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_LocalName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665650);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_CreatedOnAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665651);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_IsLocalNameEmpty_Private_Boolean_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665652);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665653);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665654);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_BaseURI_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665655);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_XmlSpace_Public_get_XmlSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665656);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_XmlLang_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665657);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_IsEmptyElement_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665658);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_IsDefault_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665659);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_SchemaInfo_Public_get_IXmlSchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665660);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_NameTable_Public_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665661);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_AttributeCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665662);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_CheckIndexCondition_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665663);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_InitDecAttr_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665664);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDeclarationAttr_Public_String_XmlDeclaration_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665665);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDeclarationAttr_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665666);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDecAttrInd_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665667);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_InitDocTypeAttr_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665668);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDocumentTypeAttr_Public_String_XmlDocumentType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665669);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDocumentTypeAttr_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665670);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetDocTypeAttrInd_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665671);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttributeFromElement_Private_String_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665672);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttribute_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665673);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttributeFromElement_Private_String_XmlElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665674);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttribute_Public_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665675);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetAttribute_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665676);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_LogMove_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665677);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_RollBackMove_Public_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665678);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_IsOnDeclOrDocType_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665679);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_ResetToAttribute_Public_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665680);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_ResetMove_Public_Void_byref_Int32_byref_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665681);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665682);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttributeFromElement_Private_Boolean_XmlElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665683);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665684);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToAttribute_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665685);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToNextAttribute_Public_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665686);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToParent_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665687);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToFirstChild_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665688);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToNextSibling_Private_Boolean_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665689);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToNext_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665690);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_MoveToElement_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665691);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_LookupNamespace_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665692);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_DefaultLookupNamespace_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665693);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_LookupPrefix_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665694);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_GetNamespacesInScope_Internal_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665695);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_ReadAttributeValue_Public_Boolean_byref_Int32_byref_Boolean_byref_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665696);
			XmlNodeReaderNavigator.NativeMethodInfoPtr_get_Document_Public_get_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, 100665697);
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlNodeReaderNavigator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x0005D9CC File Offset: 0x0005BBCC
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x0005DA00 File Offset: 0x0005BC00
		public unsafe XmlNode curNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_curNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_curNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0005DA28 File Offset: 0x0005BC28
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x0005DA5C File Offset: 0x0005BC5C
		public unsafe XmlNode elemNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_elemNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_elemNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0005DA84 File Offset: 0x0005BC84
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x0005DAB8 File Offset: 0x0005BCB8
		public unsafe XmlNode logNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_logNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_logNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0005DAE0 File Offset: 0x0005BCE0
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x0005DB08 File Offset: 0x0005BD08
		public unsafe int attrIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_attrIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_attrIndex)) = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0005DB2C File Offset: 0x0005BD2C
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x0005DB54 File Offset: 0x0005BD54
		public unsafe int logAttrIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_logAttrIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_logAttrIndex)) = value;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x0005DB78 File Offset: 0x0005BD78
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x0005DBAC File Offset: 0x0005BDAC
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0005DBD4 File Offset: 0x0005BDD4
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x0005DC08 File Offset: 0x0005BE08
		public unsafe XmlDocument doc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_doc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_doc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x0005DC30 File Offset: 0x0005BE30
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x0005DC58 File Offset: 0x0005BE58
		public unsafe int nAttrInd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nAttrInd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nAttrInd)) = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0005DC7C File Offset: 0x0005BE7C
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x0005DCA4 File Offset: 0x0005BEA4
		public unsafe int nDeclarationAttrCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nDeclarationAttrCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nDeclarationAttrCount)) = value;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0005DCC8 File Offset: 0x0005BEC8
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x0005DCF0 File Offset: 0x0005BEF0
		public unsafe int nDocTypeAttrCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nDocTypeAttrCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nDocTypeAttrCount)) = value;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0005DD14 File Offset: 0x0005BF14
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x0005DD3C File Offset: 0x0005BF3C
		public unsafe int nLogLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nLogLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nLogLevel)) = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0005DD60 File Offset: 0x0005BF60
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x0005DD88 File Offset: 0x0005BF88
		public unsafe int nLogAttrInd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nLogAttrInd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_nLogAttrInd)) = value;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0005DDAC File Offset: 0x0005BFAC
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x0005DDD4 File Offset: 0x0005BFD4
		public unsafe bool bLogOnAttrVal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_bLogOnAttrVal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_bLogOnAttrVal)) = value;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x0005DDF8 File Offset: 0x0005BFF8
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x0005DE20 File Offset: 0x0005C020
		public unsafe bool bCreatedOnAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_bCreatedOnAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_bCreatedOnAttribute)) = value;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0005DE44 File Offset: 0x0005C044
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x0005DE78 File Offset: 0x0005C078
		public unsafe Il2CppReferenceArray<XmlNodeReaderNavigator.VirtualAttribute> decNodeAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_decNodeAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlNodeReaderNavigator.VirtualAttribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_decNodeAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0005DEA0 File Offset: 0x0005C0A0
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x0005DED4 File Offset: 0x0005C0D4
		public unsafe Il2CppReferenceArray<XmlNodeReaderNavigator.VirtualAttribute> docTypeNodeAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_docTypeNodeAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlNodeReaderNavigator.VirtualAttribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_docTypeNodeAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0005DEFC File Offset: 0x0005C0FC
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x0005DF24 File Offset: 0x0005C124
		public unsafe bool bOnAttrVal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_bOnAttrVal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.NativeFieldInfoPtr_bOnAttrVal)) = value;
			}
		}

		// Token: 0x04000DBA RID: 3514
		private static readonly IntPtr NativeFieldInfoPtr_curNode;

		// Token: 0x04000DBB RID: 3515
		private static readonly IntPtr NativeFieldInfoPtr_elemNode;

		// Token: 0x04000DBC RID: 3516
		private static readonly IntPtr NativeFieldInfoPtr_logNode;

		// Token: 0x04000DBD RID: 3517
		private static readonly IntPtr NativeFieldInfoPtr_attrIndex;

		// Token: 0x04000DBE RID: 3518
		private static readonly IntPtr NativeFieldInfoPtr_logAttrIndex;

		// Token: 0x04000DBF RID: 3519
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x04000DC0 RID: 3520
		private static readonly IntPtr NativeFieldInfoPtr_doc;

		// Token: 0x04000DC1 RID: 3521
		private static readonly IntPtr NativeFieldInfoPtr_nAttrInd;

		// Token: 0x04000DC2 RID: 3522
		private static readonly IntPtr NativeFieldInfoPtr_nDeclarationAttrCount;

		// Token: 0x04000DC3 RID: 3523
		private static readonly IntPtr NativeFieldInfoPtr_nDocTypeAttrCount;

		// Token: 0x04000DC4 RID: 3524
		private static readonly IntPtr NativeFieldInfoPtr_nLogLevel;

		// Token: 0x04000DC5 RID: 3525
		private static readonly IntPtr NativeFieldInfoPtr_nLogAttrInd;

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeFieldInfoPtr_bLogOnAttrVal;

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeFieldInfoPtr_bCreatedOnAttribute;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeFieldInfoPtr_decNodeAttributes;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeFieldInfoPtr_docTypeNodeAttributes;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeFieldInfoPtr_bOnAttrVal;

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNode_0;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_get_XmlNodeType_0;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceURI_Public_get_String_0;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_get_String_0;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeMethodInfoPtr_get_CreatedOnAttribute_Internal_get_Boolean_0;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalNameEmpty_Private_Boolean_XmlNodeType_0;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseURI_Public_get_String_0;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlSpace_Public_get_XmlSpace_0;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlLang_Public_get_String_0;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmptyElement_Public_get_Boolean_0;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefault_Public_get_Boolean_0;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaInfo_Public_get_IXmlSchemaInfo_0;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeMethodInfoPtr_get_NameTable_Public_get_XmlNameTable_0;

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeCount_Public_get_Int32_0;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeMethodInfoPtr_CheckIndexCondition_Private_Void_Int32_0;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeMethodInfoPtr_InitDecAttr_Private_Void_0;

		// Token: 0x04000DDE RID: 3550
		private static readonly IntPtr NativeMethodInfoPtr_GetDeclarationAttr_Public_String_XmlDeclaration_String_0;

		// Token: 0x04000DDF RID: 3551
		private static readonly IntPtr NativeMethodInfoPtr_GetDeclarationAttr_Public_String_Int32_0;

		// Token: 0x04000DE0 RID: 3552
		private static readonly IntPtr NativeMethodInfoPtr_GetDecAttrInd_Public_Int32_String_0;

		// Token: 0x04000DE1 RID: 3553
		private static readonly IntPtr NativeMethodInfoPtr_InitDocTypeAttr_Private_Void_0;

		// Token: 0x04000DE2 RID: 3554
		private static readonly IntPtr NativeMethodInfoPtr_GetDocumentTypeAttr_Public_String_XmlDocumentType_String_0;

		// Token: 0x04000DE3 RID: 3555
		private static readonly IntPtr NativeMethodInfoPtr_GetDocumentTypeAttr_Public_String_Int32_0;

		// Token: 0x04000DE4 RID: 3556
		private static readonly IntPtr NativeMethodInfoPtr_GetDocTypeAttrInd_Public_Int32_String_0;

		// Token: 0x04000DE5 RID: 3557
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeFromElement_Private_String_XmlElement_String_0;

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_String_String_0;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeFromElement_Private_String_XmlElement_String_String_0;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_String_String_String_0;

		// Token: 0x04000DE9 RID: 3561
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_String_Int32_0;

		// Token: 0x04000DEA RID: 3562
		private static readonly IntPtr NativeMethodInfoPtr_LogMove_Public_Void_Int32_0;

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_RollBackMove_Public_Void_byref_Int32_0;

		// Token: 0x04000DEC RID: 3564
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOnDeclOrDocType_Private_get_Boolean_0;

		// Token: 0x04000DED RID: 3565
		private static readonly IntPtr NativeMethodInfoPtr_ResetToAttribute_Public_Void_byref_Int32_0;

		// Token: 0x04000DEE RID: 3566
		private static readonly IntPtr NativeMethodInfoPtr_ResetMove_Public_Void_byref_Int32_byref_XmlNodeType_0;

		// Token: 0x04000DEF RID: 3567
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_0;

		// Token: 0x04000DF0 RID: 3568
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttributeFromElement_Private_Boolean_XmlElement_String_String_0;

		// Token: 0x04000DF1 RID: 3569
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Boolean_String_String_0;

		// Token: 0x04000DF2 RID: 3570
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Void_Int32_0;

		// Token: 0x04000DF3 RID: 3571
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextAttribute_Public_Boolean_byref_Int32_0;

		// Token: 0x04000DF4 RID: 3572
		private static readonly IntPtr NativeMethodInfoPtr_MoveToParent_Public_Boolean_0;

		// Token: 0x04000DF5 RID: 3573
		private static readonly IntPtr NativeMethodInfoPtr_MoveToFirstChild_Public_Boolean_0;

		// Token: 0x04000DF6 RID: 3574
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextSibling_Private_Boolean_XmlNode_0;

		// Token: 0x04000DF7 RID: 3575
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNext_Public_Boolean_0;

		// Token: 0x04000DF8 RID: 3576
		private static readonly IntPtr NativeMethodInfoPtr_MoveToElement_Public_Boolean_0;

		// Token: 0x04000DF9 RID: 3577
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Public_String_String_0;

		// Token: 0x04000DFA RID: 3578
		private static readonly IntPtr NativeMethodInfoPtr_DefaultLookupNamespace_Internal_String_String_0;

		// Token: 0x04000DFB RID: 3579
		private static readonly IntPtr NativeMethodInfoPtr_LookupPrefix_Internal_String_String_0;

		// Token: 0x04000DFC RID: 3580
		private static readonly IntPtr NativeMethodInfoPtr_GetNamespacesInScope_Internal_IDictionary_2_String_String_XmlNamespaceScope_0;

		// Token: 0x04000DFD RID: 3581
		private static readonly IntPtr NativeMethodInfoPtr_ReadAttributeValue_Public_Boolean_byref_Int32_byref_Boolean_byref_XmlNodeType_0;

		// Token: 0x04000DFE RID: 3582
		private static readonly IntPtr NativeMethodInfoPtr_get_Document_Public_get_XmlDocument_0;

		// Token: 0x020000AA RID: 170
		public sealed class VirtualAttribute : ValueType
		{
			// Token: 0x06001094 RID: 4244 RVA: 0x0005DF48 File Offset: 0x0005C148
			[CallerCount(141)]
			[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VirtualAttribute(string name, string value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeReaderNavigator.VirtualAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001095 RID: 4245 RVA: 0x0005DFC8 File Offset: 0x0005C1C8
			// Note: this type is marked as 'beforefieldinit'.
			static VirtualAttribute()
			{
				Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlNodeReaderNavigator>.NativeClassPtr, "VirtualAttribute");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr);
				XmlNodeReaderNavigator.VirtualAttribute.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr, "name");
				XmlNodeReaderNavigator.VirtualAttribute.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr, "value");
				XmlNodeReaderNavigator.VirtualAttribute.NativeMethodInfoPtr__ctor_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr, 100665698);
			}

			// Token: 0x06001096 RID: 4246 RVA: 0x0000A113 File Offset: 0x00008313
			public VirtualAttribute(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001097 RID: 4247 RVA: 0x0005E02F File Offset: 0x0005C22F
			public VirtualAttribute()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeReaderNavigator.VirtualAttribute>.NativeClassPtr))
			{
			}

			// Token: 0x17000590 RID: 1424
			// (get) Token: 0x06001098 RID: 4248 RVA: 0x0005E044 File Offset: 0x0005C244
			// (set) Token: 0x06001099 RID: 4249 RVA: 0x0005E06D File Offset: 0x0005C26D
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.VirtualAttribute.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.VirtualAttribute.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000591 RID: 1425
			// (get) Token: 0x0600109A RID: 4250 RVA: 0x0005E094 File Offset: 0x0005C294
			// (set) Token: 0x0600109B RID: 4251 RVA: 0x0005E0BD File Offset: 0x0005C2BD
			public unsafe string value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.VirtualAttribute.NativeFieldInfoPtr_value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeReaderNavigator.VirtualAttribute.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000DFF RID: 3583
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000E00 RID: 3584
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04000E01 RID: 3585
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_0;
		}
	}
}
