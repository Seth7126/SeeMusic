using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000BC RID: 188
	public class DtdParser : Object
	{
		// Token: 0x0600118F RID: 4495 RVA: 0x00063680 File Offset: 0x00061880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 508515, XrefRangeEnd = 508527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DtdParser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x000636CC File Offset: 0x000618CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 508542, RefRangeEnd = 508547, XrefRangeStart = 508527, XrefRangeEnd = 508542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDtdParser Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Create_Internal_Static_IDtdParser_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdParser>(intPtr3) : null;
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x00063714 File Offset: 0x00061914
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 508588, RefRangeEnd = 508590, XrefRangeStart = 508547, XrefRangeEnd = 508588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(IDtdParserAdapter readerAdapter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(readerAdapter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Initialize_Private_Void_IDtdParserAdapter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x00063770 File Offset: 0x00061970
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 508623, RefRangeEnd = 508624, XrefRangeStart = 508590, XrefRangeEnd = 508623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(docTypeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(publicId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(systemId);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(internalSubset);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(adapter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_InitializeFreeFloatingDtd_Private_Void_String_String_String_String_String_IDtdParserAdapter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x00063844 File Offset: 0x00061A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 508624, XrefRangeEnd = 508626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDtdInfo System_Xml_IDtdParser_ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(adapter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saveInternalSubset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_System_Xml_IDtdParser_ParseInternalDtd_Private_Virtual_Final_New_IDtdInfo_IDtdParserAdapter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdInfo>(intPtr3) : null;
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x000638C4 File Offset: 0x00061AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 508626, XrefRangeEnd = 508628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDtdInfo System_Xml_IDtdParser_ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(docTypeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(publicId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(systemId);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(internalSubset);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(adapter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_System_Xml_IDtdParser_ParseFreeFloatingDtd_Private_Virtual_Final_New_IDtdInfo_String_String_String_String_String_IDtdParserAdapter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdInfo>(intPtr3) : null;
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x000639AC File Offset: 0x00061BAC
		public unsafe bool ParsingInternalSubset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_ParsingInternalSubset_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x000639FC File Offset: 0x00061BFC
		public unsafe bool IgnoreEntityReferences
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_IgnoreEntityReferences_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x00063A4C File Offset: 0x00061C4C
		public unsafe bool SaveInternalSubsetValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 508628, XrefRangeEnd = 508631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_SaveInternalSubsetValue_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x00063A9C File Offset: 0x00061C9C
		public unsafe bool ParsingTopLevelMarkup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_ParsingTopLevelMarkup_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00063AEC File Offset: 0x00061CEC
		public unsafe bool SupportNamespaces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_SupportNamespaces_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00063B3C File Offset: 0x00061D3C
		public unsafe bool Normalize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_Normalize_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x00063B8C File Offset: 0x00061D8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 508663, RefRangeEnd = 508665, XrefRangeStart = 508631, XrefRangeEnd = 508663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Parse(bool saveInternalSubset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref saveInternalSubset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Parse_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00063BE0 File Offset: 0x00061DE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 508684, RefRangeEnd = 508685, XrefRangeStart = 508665, XrefRangeEnd = 508684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseInDocumentDtd(bool saveInternalSubset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref saveInternalSubset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseInDocumentDtd_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00063C34 File Offset: 0x00061E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 508685, XrefRangeEnd = 508689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseFreeFloatingDtd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseFreeFloatingDtd_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x00063C78 File Offset: 0x00061E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 508689, XrefRangeEnd = 508690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseInternalSubset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseInternalSubset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00063CBC File Offset: 0x00061EBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 508702, RefRangeEnd = 508705, XrefRangeStart = 508690, XrefRangeEnd = 508702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseExternalSubset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseExternalSubset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x00063D00 File Offset: 0x00061F00
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 508780, RefRangeEnd = 508785, XrefRangeStart = 508705, XrefRangeEnd = 508780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseSubset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseSubset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00063D44 File Offset: 0x00061F44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 508861, RefRangeEnd = 508862, XrefRangeStart = 508785, XrefRangeEnd = 508861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAttlistDecl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseAttlistDecl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00063D88 File Offset: 0x00061F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 508896, RefRangeEnd = 508897, XrefRangeStart = 508862, XrefRangeEnd = 508896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrDef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementDecl);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreErrors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseAttlistType_Private_Void_SchemaAttDef_SchemaElementDecl_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00063E0C File Offset: 0x0006200C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 508917, RefRangeEnd = 508918, XrefRangeStart = 508897, XrefRangeEnd = 508917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrDef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreErrors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseAttlistDefault_Private_Void_SchemaAttDef_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00063E78 File Offset: 0x00062078
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 508975, RefRangeEnd = 508976, XrefRangeStart = 508918, XrefRangeEnd = 508975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseElementDecl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseElementDecl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00063EBC File Offset: 0x000620BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509049, RefRangeEnd = 509050, XrefRangeStart = 508976, XrefRangeEnd = 509049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcv);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startParenEntityId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseElementOnlyContent_Private_Void_ParticleContentValidator_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00063F28 File Offset: 0x00062128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509050, XrefRangeEnd = 509052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseHowMany(ParticleContentValidator pcv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcv);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseHowMany_Private_Void_ParticleContentValidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00063F84 File Offset: 0x00062184
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509085, RefRangeEnd = 509086, XrefRangeStart = 509052, XrefRangeEnd = 509085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcv);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startParenEntityId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseElementMixedContent_Private_Void_ParticleContentValidator_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00063FF0 File Offset: 0x000621F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509134, RefRangeEnd = 509135, XrefRangeStart = 509086, XrefRangeEnd = 509134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseEntityDecl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseEntityDecl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00064034 File Offset: 0x00062234
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509165, RefRangeEnd = 509166, XrefRangeStart = 509135, XrefRangeEnd = 509165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseNotationDecl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseNotationDecl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00064078 File Offset: 0x00062278
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509189, RefRangeEnd = 509190, XrefRangeStart = 509166, XrefRangeEnd = 509189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUndeclaredNotation(string notationName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(notationName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_AddUndeclaredNotation_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000640D4 File Offset: 0x000622D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509216, RefRangeEnd = 509217, XrefRangeStart = 509190, XrefRangeEnd = 509216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseComment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseComment_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00064118 File Offset: 0x00062318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509217, XrefRangeEnd = 509232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParsePI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParsePI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0006415C File Offset: 0x0006235C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509244, RefRangeEnd = 509245, XrefRangeStart = 509232, XrefRangeEnd = 509244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseCondSection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseCondSection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000641A0 File Offset: 0x000623A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 509277, RefRangeEnd = 509280, XrefRangeStart = 509245, XrefRangeEnd = 509277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseExternalId(DtdParser.Token idTokenType, DtdParser.Token declType, out string publicId, out string systemId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idTokenType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref declType;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseExternalId_Private_Void_Token_Token_byref_String_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			publicId = IL2CPP.Il2CppStringToManaged(intPtr);
			systemId = IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00064258 File Offset: 0x00062458
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 509329, RefRangeEnd = 509371, XrefRangeStart = 509280, XrefRangeEnd = 509329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token GetToken(bool needWhiteSpace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needWhiteSpace;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_GetToken_Private_Token_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x000642BC File Offset: 0x000624BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509376, RefRangeEnd = 509377, XrefRangeStart = 509371, XrefRangeEnd = 509376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanSubsetContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanSubsetContent_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0006430C File Offset: 0x0006250C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509377, XrefRangeEnd = 509378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanNameExpected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanNameExpected_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0006435C File Offset: 0x0006255C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509378, XrefRangeEnd = 509379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanQNameExpected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanQNameExpected_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x000643AC File Offset: 0x000625AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509379, XrefRangeEnd = 509380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanNmtokenExpected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanNmtokenExpected_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x000643FC File Offset: 0x000625FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509380, XrefRangeEnd = 509384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanDoctype1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanDoctype1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0006444C File Offset: 0x0006264C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509384, XrefRangeEnd = 509385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanDoctype2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanDoctype2_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0006449C File Offset: 0x0006269C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509385, XrefRangeEnd = 509388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanClosingTag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanClosingTag_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000644EC File Offset: 0x000626EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509388, XrefRangeEnd = 509390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanElement1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0006453C File Offset: 0x0006273C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509390, XrefRangeEnd = 509399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanElement2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement2_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x0006458C File Offset: 0x0006278C
		[CallerCount(0)]
		public unsafe DtdParser.Token ScanElement3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement3_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x000645DC File Offset: 0x000627DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509399, XrefRangeEnd = 509406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanElement4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement4_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0006462C File Offset: 0x0006282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509406, XrefRangeEnd = 509407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanElement5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement5_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x0006467C File Offset: 0x0006287C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509407, XrefRangeEnd = 509409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanElement6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement6_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x000646CC File Offset: 0x000628CC
		[CallerCount(0)]
		public unsafe DtdParser.Token ScanElement7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanElement7_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0006471C File Offset: 0x0006291C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509409, XrefRangeEnd = 509414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0006476C File Offset: 0x0006296C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509414, XrefRangeEnd = 509422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist2_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x000647BC File Offset: 0x000629BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509422, XrefRangeEnd = 509425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist3_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0006480C File Offset: 0x00062A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509425, XrefRangeEnd = 509427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist4_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0006485C File Offset: 0x00062A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509427, XrefRangeEnd = 509429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist5_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000648AC File Offset: 0x00062AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509429, XrefRangeEnd = 509433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist6_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x000648FC File Offset: 0x00062AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509433, XrefRangeEnd = 509438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanAttlist7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanAttlist7_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0006494C File Offset: 0x00062B4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 509532, RefRangeEnd = 509534, XrefRangeStart = 509438, XrefRangeEnd = 509532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanLiteral(DtdParser.LiteralType literalType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref literalType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanLiteral_Private_Token_LiteralType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x000649B0 File Offset: 0x00062BB0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 509543, RefRangeEnd = 509548, XrefRangeStart = 509534, XrefRangeEnd = 509543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName ScanEntityName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanEntityName_Private_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00064A08 File Offset: 0x00062C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509548, XrefRangeEnd = 509553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanNotation1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanNotation1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00064A58 File Offset: 0x00062C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509553, XrefRangeEnd = 509559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanSystemId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanSystemId_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00064AA8 File Offset: 0x00062CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509559, XrefRangeEnd = 509560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanEntity1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanEntity1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x00064AF8 File Offset: 0x00062CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509560, XrefRangeEnd = 509565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanEntity2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanEntity2_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011CB RID: 4555 RVA: 0x00064B48 File Offset: 0x00062D48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509565, XrefRangeEnd = 509566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanEntity3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanEntity3_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011CC RID: 4556 RVA: 0x00064B98 File Offset: 0x00062D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509566, XrefRangeEnd = 509572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanPublicId1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanPublicId1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011CD RID: 4557 RVA: 0x00064BE8 File Offset: 0x00062DE8
		[CallerCount(0)]
		public unsafe DtdParser.Token ScanPublicId2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanPublicId2_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011CE RID: 4558 RVA: 0x00064C38 File Offset: 0x00062E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509572, XrefRangeEnd = 509589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanCondSection1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanCondSection1_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011CF RID: 4559 RVA: 0x00064C88 File Offset: 0x00062E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509589, XrefRangeEnd = 509592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanCondSection2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanCondSection2_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00064CD8 File Offset: 0x00062ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509592, XrefRangeEnd = 509624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DtdParser.Token ScanCondSection3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanCondSection3_Private_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00064D28 File Offset: 0x00062F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509624, XrefRangeEnd = 509625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanName_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00064D6C File Offset: 0x00062F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509625, XrefRangeEnd = 509626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanQName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanQName_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00064DB0 File Offset: 0x00062FB0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 509651, RefRangeEnd = 509660, XrefRangeStart = 509626, XrefRangeEnd = 509651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanQName(bool isQName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isQName;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanQName_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00064E04 File Offset: 0x00063004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509660, XrefRangeEnd = 509661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadDataInName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ReadDataInName_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00064E54 File Offset: 0x00063054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509674, RefRangeEnd = 509675, XrefRangeStart = 509661, XrefRangeEnd = 509674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanNmtoken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ScanNmtoken_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00064E98 File Offset: 0x00063098
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 509676, RefRangeEnd = 509678, XrefRangeStart = 509675, XrefRangeEnd = 509676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EatPublicKeyword()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_EatPublicKeyword_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x00064EE8 File Offset: 0x000630E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509679, RefRangeEnd = 509680, XrefRangeStart = 509678, XrefRangeEnd = 509679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EatSystemKeyword()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_EatSystemKeyword_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00064F38 File Offset: 0x00063138
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 509685, RefRangeEnd = 509695, XrefRangeStart = 509680, XrefRangeEnd = 509685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlQualifiedName GetNameQualified(bool canHavePrefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref canHavePrefix;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_GetNameQualified_Private_XmlQualifiedName_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00064FA0 File Offset: 0x000631A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509695, XrefRangeEnd = 509696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetNameString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_GetNameString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00064FEC File Offset: 0x000631EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetNmtokenString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_GetNmtokenString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00065038 File Offset: 0x00063238
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 509698, RefRangeEnd = 509702, XrefRangeStart = 509696, XrefRangeEnd = 509698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_GetValue_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00065084 File Offset: 0x00063284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509702, XrefRangeEnd = 509707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetValueWithStrippedSpaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_GetValueWithStrippedSpaces_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x000650D0 File Offset: 0x000632D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 509712, RefRangeEnd = 509716, XrefRangeStart = 509707, XrefRangeEnd = 509712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ReadData_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00065120 File Offset: 0x00063320
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 509724, RefRangeEnd = 509745, XrefRangeStart = 509716, XrefRangeEnd = 509724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadParsingBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_LoadParsingBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00065164 File Offset: 0x00063364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509745, XrefRangeEnd = 509746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveParsingBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_SaveParsingBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x000651A8 File Offset: 0x000633A8
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 509756, RefRangeEnd = 509779, XrefRangeStart = 509746, XrefRangeEnd = 509756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveParsingBuffer(int internalSubsetValueEndPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref internalSubsetValueEndPos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_SaveParsingBuffer_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x000651FC File Offset: 0x000633FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509779, XrefRangeEnd = 509781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref paramEntity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inLiteral;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inAttribute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_HandleEntityReference_Private_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00065284 File Offset: 0x00063484
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 509794, RefRangeEnd = 509797, XrefRangeStart = 509781, XrefRangeEnd = 509794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paramEntity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inLiteral;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inAttribute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_HandleEntityReference_Private_Boolean_XmlQualifiedName_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00065324 File Offset: 0x00063524
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 509805, RefRangeEnd = 509807, XrefRangeStart = 509797, XrefRangeEnd = 509805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleEntityEnd(bool inLiteral)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inLiteral;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_HandleEntityEnd_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00065388 File Offset: 0x00063588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 509822, RefRangeEnd = 509823, XrefRangeStart = 509807, XrefRangeEnd = 509822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paramEntity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mustBeDeclared;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inAttribute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_VerifyEntityReference_Private_SchemaEntity_XmlQualifiedName_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaEntity>(intPtr3) : null;
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00065430 File Offset: 0x00063630
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 509836, RefRangeEnd = 509847, XrefRangeStart = 509823, XrefRangeEnd = 509836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(code);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_SendValidationEvent_Private_Void_Int32_XmlSeverityType_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000654C8 File Offset: 0x000636C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 509860, RefRangeEnd = 509862, XrefRangeStart = 509847, XrefRangeEnd = 509860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSeverityType severity, string code, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref severity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(code);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0006554C File Offset: 0x0006374C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 509868, RefRangeEnd = 509872, XrefRangeStart = 509862, XrefRangeEnd = 509868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref severity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_XmlSchemaException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000655B8 File Offset: 0x000637B8
		[CallerCount(0)]
		public unsafe bool IsAttributeValueType(DtdParser.Token token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_IsAttributeValueType_Private_Boolean_Token_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0006561C File Offset: 0x0006381C
		public unsafe int LineNo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509872, XrefRangeEnd = 509876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_LineNo_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x0006566C File Offset: 0x0006386C
		public unsafe int LinePos
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 509876, XrefRangeEnd = 509879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_LinePos_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x000656BC File Offset: 0x000638BC
		public unsafe string BaseUriStr
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 509888, RefRangeEnd = 509893, XrefRangeStart = 509879, XrefRangeEnd = 509888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_get_BaseUriStr_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00065708 File Offset: 0x00063908
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 509898, RefRangeEnd = 509906, XrefRangeStart = 509893, XrefRangeEnd = 509898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnUnexpectedError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_OnUnexpectedError_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0006574C File Offset: 0x0006394C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 509909, RefRangeEnd = 509920, XrefRangeStart = 509906, XrefRangeEnd = 509909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(int curPos, string res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref curPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(res);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000657B8 File Offset: 0x000639B8
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 509941, RefRangeEnd = 509967, XrefRangeStart = 509920, XrefRangeEnd = 509941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(int curPos, string res, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref curPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(res);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x0006583C File Offset: 0x00063A3C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 509988, RefRangeEnd = 509995, XrefRangeStart = 509967, XrefRangeEnd = 509988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(int curPos, string res, Il2CppStringArray args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref curPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(res);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x000658C0 File Offset: 0x00063AC0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 510010, RefRangeEnd = 510014, XrefRangeStart = 509995, XrefRangeEnd = 510010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, string arg, int lineNo, int linePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_Throw_Private_Void_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00065958 File Offset: 0x00063B58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 510018, RefRangeEnd = 510021, XrefRangeStart = 510014, XrefRangeEnd = 510018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowInvalidChar(int pos, string data, int invCharPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invCharPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x000659D8 File Offset: 0x00063BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510021, XrefRangeEnd = 510025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowInvalidChar(Il2CppStructArray<char> data, int length, int invCharPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invCharPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00065A58 File Offset: 0x00063C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510025, XrefRangeEnd = 510026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedToken(int pos, string expectedToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x00065AC4 File Offset: 0x00063CC4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 510038, RefRangeEnd = 510051, XrefRangeStart = 510026, XrefRangeEnd = 510038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00065B48 File Offset: 0x00063D48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 510053, RefRangeEnd = 510056, XrefRangeStart = 510051, XrefRangeEnd = 510053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ParseUnexpectedToken(int startPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startPos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x00065BA8 File Offset: 0x00063DA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 510071, RefRangeEnd = 510074, XrefRangeStart = 510056, XrefRangeEnd = 510071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string StripSpaces(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.NativeMethodInfoPtr_StripSpaces_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x00065BFC File Offset: 0x00063DFC
		// Note: this type is marked as 'beforefieldinit'.
		static DtdParser()
		{
			Il2CppClassPointerStore<DtdParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "DtdParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DtdParser>.NativeClassPtr);
			DtdParser.NativeFieldInfoPtr_readerAdapter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "readerAdapter");
			DtdParser.NativeFieldInfoPtr_readerAdapterWithValidation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "readerAdapterWithValidation");
			DtdParser.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "nameTable");
			DtdParser.NativeFieldInfoPtr_schemaInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "schemaInfo");
			DtdParser.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "xmlCharType");
			DtdParser.NativeFieldInfoPtr_systemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "systemId");
			DtdParser.NativeFieldInfoPtr_publicId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "publicId");
			DtdParser.NativeFieldInfoPtr_normalize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "normalize");
			DtdParser.NativeFieldInfoPtr_validate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "validate");
			DtdParser.NativeFieldInfoPtr_supportNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "supportNamespaces");
			DtdParser.NativeFieldInfoPtr_v1Compat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "v1Compat");
			DtdParser.NativeFieldInfoPtr_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "chars");
			DtdParser.NativeFieldInfoPtr_charsUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "charsUsed");
			DtdParser.NativeFieldInfoPtr_curPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "curPos");
			DtdParser.NativeFieldInfoPtr_scanningFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "scanningFunction");
			DtdParser.NativeFieldInfoPtr_nextScaningFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "nextScaningFunction");
			DtdParser.NativeFieldInfoPtr_savedScanningFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "savedScanningFunction");
			DtdParser.NativeFieldInfoPtr_whitespaceSeen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "whitespaceSeen");
			DtdParser.NativeFieldInfoPtr_tokenStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "tokenStartPos");
			DtdParser.NativeFieldInfoPtr_colonPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "colonPos");
			DtdParser.NativeFieldInfoPtr_internalSubsetValueSb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "internalSubsetValueSb");
			DtdParser.NativeFieldInfoPtr_externalEntitiesDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "externalEntitiesDepth");
			DtdParser.NativeFieldInfoPtr_currentEntityId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "currentEntityId");
			DtdParser.NativeFieldInfoPtr_freeFloatingDtd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "freeFloatingDtd");
			DtdParser.NativeFieldInfoPtr_hasFreeFloatingInternalSubset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "hasFreeFloatingInternalSubset");
			DtdParser.NativeFieldInfoPtr_stringBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "stringBuilder");
			DtdParser.NativeFieldInfoPtr_condSectionDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "condSectionDepth");
			DtdParser.NativeFieldInfoPtr_literalLineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "literalLineInfo");
			DtdParser.NativeFieldInfoPtr_literalQuoteChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "literalQuoteChar");
			DtdParser.NativeFieldInfoPtr_documentBaseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "documentBaseUri");
			DtdParser.NativeFieldInfoPtr_externalDtdBaseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "externalDtdBaseUri");
			DtdParser.NativeFieldInfoPtr_undeclaredNotations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "undeclaredNotations");
			DtdParser.NativeFieldInfoPtr_condSectionEntityIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "condSectionEntityIds");
			DtdParser.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665852);
			DtdParser.NativeMethodInfoPtr_Create_Internal_Static_IDtdParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665853);
			DtdParser.NativeMethodInfoPtr_Initialize_Private_Void_IDtdParserAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665854);
			DtdParser.NativeMethodInfoPtr_InitializeFreeFloatingDtd_Private_Void_String_String_String_String_String_IDtdParserAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665855);
			DtdParser.NativeMethodInfoPtr_System_Xml_IDtdParser_ParseInternalDtd_Private_Virtual_Final_New_IDtdInfo_IDtdParserAdapter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665856);
			DtdParser.NativeMethodInfoPtr_System_Xml_IDtdParser_ParseFreeFloatingDtd_Private_Virtual_Final_New_IDtdInfo_String_String_String_String_String_IDtdParserAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665857);
			DtdParser.NativeMethodInfoPtr_get_ParsingInternalSubset_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665858);
			DtdParser.NativeMethodInfoPtr_get_IgnoreEntityReferences_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665859);
			DtdParser.NativeMethodInfoPtr_get_SaveInternalSubsetValue_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665860);
			DtdParser.NativeMethodInfoPtr_get_ParsingTopLevelMarkup_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665861);
			DtdParser.NativeMethodInfoPtr_get_SupportNamespaces_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665862);
			DtdParser.NativeMethodInfoPtr_get_Normalize_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665863);
			DtdParser.NativeMethodInfoPtr_Parse_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665864);
			DtdParser.NativeMethodInfoPtr_ParseInDocumentDtd_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665865);
			DtdParser.NativeMethodInfoPtr_ParseFreeFloatingDtd_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665866);
			DtdParser.NativeMethodInfoPtr_ParseInternalSubset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665867);
			DtdParser.NativeMethodInfoPtr_ParseExternalSubset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665868);
			DtdParser.NativeMethodInfoPtr_ParseSubset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665869);
			DtdParser.NativeMethodInfoPtr_ParseAttlistDecl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665870);
			DtdParser.NativeMethodInfoPtr_ParseAttlistType_Private_Void_SchemaAttDef_SchemaElementDecl_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665871);
			DtdParser.NativeMethodInfoPtr_ParseAttlistDefault_Private_Void_SchemaAttDef_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665872);
			DtdParser.NativeMethodInfoPtr_ParseElementDecl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665873);
			DtdParser.NativeMethodInfoPtr_ParseElementOnlyContent_Private_Void_ParticleContentValidator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665874);
			DtdParser.NativeMethodInfoPtr_ParseHowMany_Private_Void_ParticleContentValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665875);
			DtdParser.NativeMethodInfoPtr_ParseElementMixedContent_Private_Void_ParticleContentValidator_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665876);
			DtdParser.NativeMethodInfoPtr_ParseEntityDecl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665877);
			DtdParser.NativeMethodInfoPtr_ParseNotationDecl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665878);
			DtdParser.NativeMethodInfoPtr_AddUndeclaredNotation_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665879);
			DtdParser.NativeMethodInfoPtr_ParseComment_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665880);
			DtdParser.NativeMethodInfoPtr_ParsePI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665881);
			DtdParser.NativeMethodInfoPtr_ParseCondSection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665882);
			DtdParser.NativeMethodInfoPtr_ParseExternalId_Private_Void_Token_Token_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665883);
			DtdParser.NativeMethodInfoPtr_GetToken_Private_Token_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665884);
			DtdParser.NativeMethodInfoPtr_ScanSubsetContent_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665885);
			DtdParser.NativeMethodInfoPtr_ScanNameExpected_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665886);
			DtdParser.NativeMethodInfoPtr_ScanQNameExpected_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665887);
			DtdParser.NativeMethodInfoPtr_ScanNmtokenExpected_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665888);
			DtdParser.NativeMethodInfoPtr_ScanDoctype1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665889);
			DtdParser.NativeMethodInfoPtr_ScanDoctype2_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665890);
			DtdParser.NativeMethodInfoPtr_ScanClosingTag_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665891);
			DtdParser.NativeMethodInfoPtr_ScanElement1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665892);
			DtdParser.NativeMethodInfoPtr_ScanElement2_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665893);
			DtdParser.NativeMethodInfoPtr_ScanElement3_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665894);
			DtdParser.NativeMethodInfoPtr_ScanElement4_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665895);
			DtdParser.NativeMethodInfoPtr_ScanElement5_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665896);
			DtdParser.NativeMethodInfoPtr_ScanElement6_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665897);
			DtdParser.NativeMethodInfoPtr_ScanElement7_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665898);
			DtdParser.NativeMethodInfoPtr_ScanAttlist1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665899);
			DtdParser.NativeMethodInfoPtr_ScanAttlist2_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665900);
			DtdParser.NativeMethodInfoPtr_ScanAttlist3_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665901);
			DtdParser.NativeMethodInfoPtr_ScanAttlist4_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665902);
			DtdParser.NativeMethodInfoPtr_ScanAttlist5_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665903);
			DtdParser.NativeMethodInfoPtr_ScanAttlist6_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665904);
			DtdParser.NativeMethodInfoPtr_ScanAttlist7_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665905);
			DtdParser.NativeMethodInfoPtr_ScanLiteral_Private_Token_LiteralType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665906);
			DtdParser.NativeMethodInfoPtr_ScanEntityName_Private_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665907);
			DtdParser.NativeMethodInfoPtr_ScanNotation1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665908);
			DtdParser.NativeMethodInfoPtr_ScanSystemId_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665909);
			DtdParser.NativeMethodInfoPtr_ScanEntity1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665910);
			DtdParser.NativeMethodInfoPtr_ScanEntity2_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665911);
			DtdParser.NativeMethodInfoPtr_ScanEntity3_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665912);
			DtdParser.NativeMethodInfoPtr_ScanPublicId1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665913);
			DtdParser.NativeMethodInfoPtr_ScanPublicId2_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665914);
			DtdParser.NativeMethodInfoPtr_ScanCondSection1_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665915);
			DtdParser.NativeMethodInfoPtr_ScanCondSection2_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665916);
			DtdParser.NativeMethodInfoPtr_ScanCondSection3_Private_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665917);
			DtdParser.NativeMethodInfoPtr_ScanName_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665918);
			DtdParser.NativeMethodInfoPtr_ScanQName_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665919);
			DtdParser.NativeMethodInfoPtr_ScanQName_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665920);
			DtdParser.NativeMethodInfoPtr_ReadDataInName_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665921);
			DtdParser.NativeMethodInfoPtr_ScanNmtoken_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665922);
			DtdParser.NativeMethodInfoPtr_EatPublicKeyword_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665923);
			DtdParser.NativeMethodInfoPtr_EatSystemKeyword_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665924);
			DtdParser.NativeMethodInfoPtr_GetNameQualified_Private_XmlQualifiedName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665925);
			DtdParser.NativeMethodInfoPtr_GetNameString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665926);
			DtdParser.NativeMethodInfoPtr_GetNmtokenString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665927);
			DtdParser.NativeMethodInfoPtr_GetValue_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665928);
			DtdParser.NativeMethodInfoPtr_GetValueWithStrippedSpaces_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665929);
			DtdParser.NativeMethodInfoPtr_ReadData_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665930);
			DtdParser.NativeMethodInfoPtr_LoadParsingBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665931);
			DtdParser.NativeMethodInfoPtr_SaveParsingBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665932);
			DtdParser.NativeMethodInfoPtr_SaveParsingBuffer_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665933);
			DtdParser.NativeMethodInfoPtr_HandleEntityReference_Private_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665934);
			DtdParser.NativeMethodInfoPtr_HandleEntityReference_Private_Boolean_XmlQualifiedName_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665935);
			DtdParser.NativeMethodInfoPtr_HandleEntityEnd_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665936);
			DtdParser.NativeMethodInfoPtr_VerifyEntityReference_Private_SchemaEntity_XmlQualifiedName_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665937);
			DtdParser.NativeMethodInfoPtr_SendValidationEvent_Private_Void_Int32_XmlSeverityType_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665938);
			DtdParser.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665939);
			DtdParser.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_XmlSchemaException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665940);
			DtdParser.NativeMethodInfoPtr_IsAttributeValueType_Private_Boolean_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665941);
			DtdParser.NativeMethodInfoPtr_get_LineNo_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665942);
			DtdParser.NativeMethodInfoPtr_get_LinePos_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665943);
			DtdParser.NativeMethodInfoPtr_get_BaseUriStr_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665944);
			DtdParser.NativeMethodInfoPtr_OnUnexpectedError_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665945);
			DtdParser.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665946);
			DtdParser.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665947);
			DtdParser.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665948);
			DtdParser.NativeMethodInfoPtr_Throw_Private_Void_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665949);
			DtdParser.NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665950);
			DtdParser.NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665951);
			DtdParser.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665952);
			DtdParser.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665953);
			DtdParser.NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665954);
			DtdParser.NativeMethodInfoPtr_StripSpaces_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, 100665955);
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x000021EC File Offset: 0x000003EC
		public DtdParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x000666E0 File Offset: 0x000648E0
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x00066714 File Offset: 0x00064914
		public unsafe IDtdParserAdapter readerAdapter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_readerAdapter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDtdParserAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_readerAdapter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x0006673C File Offset: 0x0006493C
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x00066770 File Offset: 0x00064970
		public unsafe IDtdParserAdapterWithValidation readerAdapterWithValidation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_readerAdapterWithValidation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDtdParserAdapterWithValidation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_readerAdapterWithValidation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x00066798 File Offset: 0x00064998
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x000667CC File Offset: 0x000649CC
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x000667F4 File Offset: 0x000649F4
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x00066828 File Offset: 0x00064A28
		public unsafe SchemaInfo schemaInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_schemaInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_schemaInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x00066850 File Offset: 0x00064A50
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x00066882 File Offset: 0x00064A82
		public XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x000668B8 File Offset: 0x00064AB8
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x000668E1 File Offset: 0x00064AE1
		public unsafe string systemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_systemId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_systemId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x00066908 File Offset: 0x00064B08
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x00066931 File Offset: 0x00064B31
		public unsafe string publicId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_publicId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_publicId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x00066958 File Offset: 0x00064B58
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x00066980 File Offset: 0x00064B80
		public unsafe bool normalize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_normalize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_normalize)) = value;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x000669A4 File Offset: 0x00064BA4
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x000669CC File Offset: 0x00064BCC
		public unsafe bool validate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_validate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_validate)) = value;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x000669F0 File Offset: 0x00064BF0
		// (set) Token: 0x0600120C RID: 4620 RVA: 0x00066A18 File Offset: 0x00064C18
		public unsafe bool supportNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_supportNamespaces);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_supportNamespaces)) = value;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x00066A3C File Offset: 0x00064C3C
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x00066A64 File Offset: 0x00064C64
		public unsafe bool v1Compat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_v1Compat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_v1Compat)) = value;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x00066A88 File Offset: 0x00064C88
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x00066ABC File Offset: 0x00064CBC
		public unsafe Il2CppStructArray<char> chars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_chars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_chars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x00066AE4 File Offset: 0x00064CE4
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x00066B0C File Offset: 0x00064D0C
		public unsafe int charsUsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_charsUsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_charsUsed)) = value;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x00066B30 File Offset: 0x00064D30
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x00066B58 File Offset: 0x00064D58
		public unsafe int curPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_curPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_curPos)) = value;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x00066B7C File Offset: 0x00064D7C
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x00066BA4 File Offset: 0x00064DA4
		public unsafe DtdParser.ScanningFunction scanningFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_scanningFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_scanningFunction)) = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x00066BC8 File Offset: 0x00064DC8
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x00066BF0 File Offset: 0x00064DF0
		public unsafe DtdParser.ScanningFunction nextScaningFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_nextScaningFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_nextScaningFunction)) = value;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x00066C14 File Offset: 0x00064E14
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x00066C3C File Offset: 0x00064E3C
		public unsafe DtdParser.ScanningFunction savedScanningFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_savedScanningFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_savedScanningFunction)) = value;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x00066C60 File Offset: 0x00064E60
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x00066C88 File Offset: 0x00064E88
		public unsafe bool whitespaceSeen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_whitespaceSeen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_whitespaceSeen)) = value;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x00066CAC File Offset: 0x00064EAC
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x00066CD4 File Offset: 0x00064ED4
		public unsafe int tokenStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_tokenStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_tokenStartPos)) = value;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x00066CF8 File Offset: 0x00064EF8
		// (set) Token: 0x06001220 RID: 4640 RVA: 0x00066D20 File Offset: 0x00064F20
		public unsafe int colonPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_colonPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_colonPos)) = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00066D44 File Offset: 0x00064F44
		// (set) Token: 0x06001222 RID: 4642 RVA: 0x00066D78 File Offset: 0x00064F78
		public unsafe StringBuilder internalSubsetValueSb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_internalSubsetValueSb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_internalSubsetValueSb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x00066DA0 File Offset: 0x00064FA0
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x00066DC8 File Offset: 0x00064FC8
		public unsafe int externalEntitiesDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_externalEntitiesDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_externalEntitiesDepth)) = value;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x00066DEC File Offset: 0x00064FEC
		// (set) Token: 0x06001226 RID: 4646 RVA: 0x00066E14 File Offset: 0x00065014
		public unsafe int currentEntityId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_currentEntityId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_currentEntityId)) = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x00066E38 File Offset: 0x00065038
		// (set) Token: 0x06001228 RID: 4648 RVA: 0x00066E60 File Offset: 0x00065060
		public unsafe bool freeFloatingDtd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_freeFloatingDtd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_freeFloatingDtd)) = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x00066E84 File Offset: 0x00065084
		// (set) Token: 0x0600122A RID: 4650 RVA: 0x00066EAC File Offset: 0x000650AC
		public unsafe bool hasFreeFloatingInternalSubset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_hasFreeFloatingInternalSubset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_hasFreeFloatingInternalSubset)) = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x00066ED0 File Offset: 0x000650D0
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x00066F04 File Offset: 0x00065104
		public unsafe StringBuilder stringBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_stringBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_stringBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x00066F2C File Offset: 0x0006512C
		// (set) Token: 0x0600122E RID: 4654 RVA: 0x00066F54 File Offset: 0x00065154
		public unsafe int condSectionDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_condSectionDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_condSectionDepth)) = value;
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x00066F78 File Offset: 0x00065178
		// (set) Token: 0x06001230 RID: 4656 RVA: 0x00066FA0 File Offset: 0x000651A0
		public unsafe LineInfo literalLineInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_literalLineInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_literalLineInfo)) = value;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x00066FC4 File Offset: 0x000651C4
		// (set) Token: 0x06001232 RID: 4658 RVA: 0x00066FEC File Offset: 0x000651EC
		public unsafe char literalQuoteChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_literalQuoteChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_literalQuoteChar)) = value;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x00067010 File Offset: 0x00065210
		// (set) Token: 0x06001234 RID: 4660 RVA: 0x00067039 File Offset: 0x00065239
		public unsafe string documentBaseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_documentBaseUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_documentBaseUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x00067060 File Offset: 0x00065260
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x00067089 File Offset: 0x00065289
		public unsafe string externalDtdBaseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_externalDtdBaseUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_externalDtdBaseUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x000670B0 File Offset: 0x000652B0
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x000670E4 File Offset: 0x000652E4
		public unsafe Dictionary<string, DtdParser.UndeclaredNotation> undeclaredNotations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_undeclaredNotations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, DtdParser.UndeclaredNotation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_undeclaredNotations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0006710C File Offset: 0x0006530C
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x00067140 File Offset: 0x00065340
		public unsafe Il2CppStructArray<int> condSectionEntityIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_condSectionEntityIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.NativeFieldInfoPtr_condSectionEntityIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EBB RID: 3771
		private static readonly IntPtr NativeFieldInfoPtr_readerAdapter;

		// Token: 0x04000EBC RID: 3772
		private static readonly IntPtr NativeFieldInfoPtr_readerAdapterWithValidation;

		// Token: 0x04000EBD RID: 3773
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x04000EBE RID: 3774
		private static readonly IntPtr NativeFieldInfoPtr_schemaInfo;

		// Token: 0x04000EBF RID: 3775
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x04000EC0 RID: 3776
		private static readonly IntPtr NativeFieldInfoPtr_systemId;

		// Token: 0x04000EC1 RID: 3777
		private static readonly IntPtr NativeFieldInfoPtr_publicId;

		// Token: 0x04000EC2 RID: 3778
		private static readonly IntPtr NativeFieldInfoPtr_normalize;

		// Token: 0x04000EC3 RID: 3779
		private static readonly IntPtr NativeFieldInfoPtr_validate;

		// Token: 0x04000EC4 RID: 3780
		private static readonly IntPtr NativeFieldInfoPtr_supportNamespaces;

		// Token: 0x04000EC5 RID: 3781
		private static readonly IntPtr NativeFieldInfoPtr_v1Compat;

		// Token: 0x04000EC6 RID: 3782
		private static readonly IntPtr NativeFieldInfoPtr_chars;

		// Token: 0x04000EC7 RID: 3783
		private static readonly IntPtr NativeFieldInfoPtr_charsUsed;

		// Token: 0x04000EC8 RID: 3784
		private static readonly IntPtr NativeFieldInfoPtr_curPos;

		// Token: 0x04000EC9 RID: 3785
		private static readonly IntPtr NativeFieldInfoPtr_scanningFunction;

		// Token: 0x04000ECA RID: 3786
		private static readonly IntPtr NativeFieldInfoPtr_nextScaningFunction;

		// Token: 0x04000ECB RID: 3787
		private static readonly IntPtr NativeFieldInfoPtr_savedScanningFunction;

		// Token: 0x04000ECC RID: 3788
		private static readonly IntPtr NativeFieldInfoPtr_whitespaceSeen;

		// Token: 0x04000ECD RID: 3789
		private static readonly IntPtr NativeFieldInfoPtr_tokenStartPos;

		// Token: 0x04000ECE RID: 3790
		private static readonly IntPtr NativeFieldInfoPtr_colonPos;

		// Token: 0x04000ECF RID: 3791
		private static readonly IntPtr NativeFieldInfoPtr_internalSubsetValueSb;

		// Token: 0x04000ED0 RID: 3792
		private static readonly IntPtr NativeFieldInfoPtr_externalEntitiesDepth;

		// Token: 0x04000ED1 RID: 3793
		private static readonly IntPtr NativeFieldInfoPtr_currentEntityId;

		// Token: 0x04000ED2 RID: 3794
		private static readonly IntPtr NativeFieldInfoPtr_freeFloatingDtd;

		// Token: 0x04000ED3 RID: 3795
		private static readonly IntPtr NativeFieldInfoPtr_hasFreeFloatingInternalSubset;

		// Token: 0x04000ED4 RID: 3796
		private static readonly IntPtr NativeFieldInfoPtr_stringBuilder;

		// Token: 0x04000ED5 RID: 3797
		private static readonly IntPtr NativeFieldInfoPtr_condSectionDepth;

		// Token: 0x04000ED6 RID: 3798
		private static readonly IntPtr NativeFieldInfoPtr_literalLineInfo;

		// Token: 0x04000ED7 RID: 3799
		private static readonly IntPtr NativeFieldInfoPtr_literalQuoteChar;

		// Token: 0x04000ED8 RID: 3800
		private static readonly IntPtr NativeFieldInfoPtr_documentBaseUri;

		// Token: 0x04000ED9 RID: 3801
		private static readonly IntPtr NativeFieldInfoPtr_externalDtdBaseUri;

		// Token: 0x04000EDA RID: 3802
		private static readonly IntPtr NativeFieldInfoPtr_undeclaredNotations;

		// Token: 0x04000EDB RID: 3803
		private static readonly IntPtr NativeFieldInfoPtr_condSectionEntityIds;

		// Token: 0x04000EDC RID: 3804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000EDD RID: 3805
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_IDtdParser_0;

		// Token: 0x04000EDE RID: 3806
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_IDtdParserAdapter_0;

		// Token: 0x04000EDF RID: 3807
		private static readonly IntPtr NativeMethodInfoPtr_InitializeFreeFloatingDtd_Private_Void_String_String_String_String_String_IDtdParserAdapter_0;

		// Token: 0x04000EE0 RID: 3808
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParser_ParseInternalDtd_Private_Virtual_Final_New_IDtdInfo_IDtdParserAdapter_Boolean_0;

		// Token: 0x04000EE1 RID: 3809
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParser_ParseFreeFloatingDtd_Private_Virtual_Final_New_IDtdInfo_String_String_String_String_String_IDtdParserAdapter_0;

		// Token: 0x04000EE2 RID: 3810
		private static readonly IntPtr NativeMethodInfoPtr_get_ParsingInternalSubset_Private_get_Boolean_0;

		// Token: 0x04000EE3 RID: 3811
		private static readonly IntPtr NativeMethodInfoPtr_get_IgnoreEntityReferences_Private_get_Boolean_0;

		// Token: 0x04000EE4 RID: 3812
		private static readonly IntPtr NativeMethodInfoPtr_get_SaveInternalSubsetValue_Private_get_Boolean_0;

		// Token: 0x04000EE5 RID: 3813
		private static readonly IntPtr NativeMethodInfoPtr_get_ParsingTopLevelMarkup_Private_get_Boolean_0;

		// Token: 0x04000EE6 RID: 3814
		private static readonly IntPtr NativeMethodInfoPtr_get_SupportNamespaces_Private_get_Boolean_0;

		// Token: 0x04000EE7 RID: 3815
		private static readonly IntPtr NativeMethodInfoPtr_get_Normalize_Private_get_Boolean_0;

		// Token: 0x04000EE8 RID: 3816
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Private_Void_Boolean_0;

		// Token: 0x04000EE9 RID: 3817
		private static readonly IntPtr NativeMethodInfoPtr_ParseInDocumentDtd_Private_Void_Boolean_0;

		// Token: 0x04000EEA RID: 3818
		private static readonly IntPtr NativeMethodInfoPtr_ParseFreeFloatingDtd_Private_Void_0;

		// Token: 0x04000EEB RID: 3819
		private static readonly IntPtr NativeMethodInfoPtr_ParseInternalSubset_Private_Void_0;

		// Token: 0x04000EEC RID: 3820
		private static readonly IntPtr NativeMethodInfoPtr_ParseExternalSubset_Private_Void_0;

		// Token: 0x04000EED RID: 3821
		private static readonly IntPtr NativeMethodInfoPtr_ParseSubset_Private_Void_0;

		// Token: 0x04000EEE RID: 3822
		private static readonly IntPtr NativeMethodInfoPtr_ParseAttlistDecl_Private_Void_0;

		// Token: 0x04000EEF RID: 3823
		private static readonly IntPtr NativeMethodInfoPtr_ParseAttlistType_Private_Void_SchemaAttDef_SchemaElementDecl_Boolean_0;

		// Token: 0x04000EF0 RID: 3824
		private static readonly IntPtr NativeMethodInfoPtr_ParseAttlistDefault_Private_Void_SchemaAttDef_Boolean_0;

		// Token: 0x04000EF1 RID: 3825
		private static readonly IntPtr NativeMethodInfoPtr_ParseElementDecl_Private_Void_0;

		// Token: 0x04000EF2 RID: 3826
		private static readonly IntPtr NativeMethodInfoPtr_ParseElementOnlyContent_Private_Void_ParticleContentValidator_Int32_0;

		// Token: 0x04000EF3 RID: 3827
		private static readonly IntPtr NativeMethodInfoPtr_ParseHowMany_Private_Void_ParticleContentValidator_0;

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeMethodInfoPtr_ParseElementMixedContent_Private_Void_ParticleContentValidator_Int32_0;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeMethodInfoPtr_ParseEntityDecl_Private_Void_0;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeMethodInfoPtr_ParseNotationDecl_Private_Void_0;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeMethodInfoPtr_AddUndeclaredNotation_Private_Void_String_0;

		// Token: 0x04000EF8 RID: 3832
		private static readonly IntPtr NativeMethodInfoPtr_ParseComment_Private_Void_0;

		// Token: 0x04000EF9 RID: 3833
		private static readonly IntPtr NativeMethodInfoPtr_ParsePI_Private_Void_0;

		// Token: 0x04000EFA RID: 3834
		private static readonly IntPtr NativeMethodInfoPtr_ParseCondSection_Private_Void_0;

		// Token: 0x04000EFB RID: 3835
		private static readonly IntPtr NativeMethodInfoPtr_ParseExternalId_Private_Void_Token_Token_byref_String_byref_String_0;

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeMethodInfoPtr_GetToken_Private_Token_Boolean_0;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeMethodInfoPtr_ScanSubsetContent_Private_Token_0;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeMethodInfoPtr_ScanNameExpected_Private_Token_0;

		// Token: 0x04000EFF RID: 3839
		private static readonly IntPtr NativeMethodInfoPtr_ScanQNameExpected_Private_Token_0;

		// Token: 0x04000F00 RID: 3840
		private static readonly IntPtr NativeMethodInfoPtr_ScanNmtokenExpected_Private_Token_0;

		// Token: 0x04000F01 RID: 3841
		private static readonly IntPtr NativeMethodInfoPtr_ScanDoctype1_Private_Token_0;

		// Token: 0x04000F02 RID: 3842
		private static readonly IntPtr NativeMethodInfoPtr_ScanDoctype2_Private_Token_0;

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeMethodInfoPtr_ScanClosingTag_Private_Token_0;

		// Token: 0x04000F04 RID: 3844
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement1_Private_Token_0;

		// Token: 0x04000F05 RID: 3845
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement2_Private_Token_0;

		// Token: 0x04000F06 RID: 3846
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement3_Private_Token_0;

		// Token: 0x04000F07 RID: 3847
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement4_Private_Token_0;

		// Token: 0x04000F08 RID: 3848
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement5_Private_Token_0;

		// Token: 0x04000F09 RID: 3849
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement6_Private_Token_0;

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeMethodInfoPtr_ScanElement7_Private_Token_0;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist1_Private_Token_0;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist2_Private_Token_0;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist3_Private_Token_0;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist4_Private_Token_0;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist5_Private_Token_0;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist6_Private_Token_0;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeMethodInfoPtr_ScanAttlist7_Private_Token_0;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeMethodInfoPtr_ScanLiteral_Private_Token_LiteralType_0;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeMethodInfoPtr_ScanEntityName_Private_XmlQualifiedName_0;

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeMethodInfoPtr_ScanNotation1_Private_Token_0;

		// Token: 0x04000F15 RID: 3861
		private static readonly IntPtr NativeMethodInfoPtr_ScanSystemId_Private_Token_0;

		// Token: 0x04000F16 RID: 3862
		private static readonly IntPtr NativeMethodInfoPtr_ScanEntity1_Private_Token_0;

		// Token: 0x04000F17 RID: 3863
		private static readonly IntPtr NativeMethodInfoPtr_ScanEntity2_Private_Token_0;

		// Token: 0x04000F18 RID: 3864
		private static readonly IntPtr NativeMethodInfoPtr_ScanEntity3_Private_Token_0;

		// Token: 0x04000F19 RID: 3865
		private static readonly IntPtr NativeMethodInfoPtr_ScanPublicId1_Private_Token_0;

		// Token: 0x04000F1A RID: 3866
		private static readonly IntPtr NativeMethodInfoPtr_ScanPublicId2_Private_Token_0;

		// Token: 0x04000F1B RID: 3867
		private static readonly IntPtr NativeMethodInfoPtr_ScanCondSection1_Private_Token_0;

		// Token: 0x04000F1C RID: 3868
		private static readonly IntPtr NativeMethodInfoPtr_ScanCondSection2_Private_Token_0;

		// Token: 0x04000F1D RID: 3869
		private static readonly IntPtr NativeMethodInfoPtr_ScanCondSection3_Private_Token_0;

		// Token: 0x04000F1E RID: 3870
		private static readonly IntPtr NativeMethodInfoPtr_ScanName_Private_Void_0;

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeMethodInfoPtr_ScanQName_Private_Void_0;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeMethodInfoPtr_ScanQName_Private_Void_Boolean_0;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeMethodInfoPtr_ReadDataInName_Private_Boolean_0;

		// Token: 0x04000F22 RID: 3874
		private static readonly IntPtr NativeMethodInfoPtr_ScanNmtoken_Private_Void_0;

		// Token: 0x04000F23 RID: 3875
		private static readonly IntPtr NativeMethodInfoPtr_EatPublicKeyword_Private_Boolean_0;

		// Token: 0x04000F24 RID: 3876
		private static readonly IntPtr NativeMethodInfoPtr_EatSystemKeyword_Private_Boolean_0;

		// Token: 0x04000F25 RID: 3877
		private static readonly IntPtr NativeMethodInfoPtr_GetNameQualified_Private_XmlQualifiedName_Boolean_0;

		// Token: 0x04000F26 RID: 3878
		private static readonly IntPtr NativeMethodInfoPtr_GetNameString_Private_String_0;

		// Token: 0x04000F27 RID: 3879
		private static readonly IntPtr NativeMethodInfoPtr_GetNmtokenString_Private_String_0;

		// Token: 0x04000F28 RID: 3880
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Private_String_0;

		// Token: 0x04000F29 RID: 3881
		private static readonly IntPtr NativeMethodInfoPtr_GetValueWithStrippedSpaces_Private_String_0;

		// Token: 0x04000F2A RID: 3882
		private static readonly IntPtr NativeMethodInfoPtr_ReadData_Private_Int32_0;

		// Token: 0x04000F2B RID: 3883
		private static readonly IntPtr NativeMethodInfoPtr_LoadParsingBuffer_Private_Void_0;

		// Token: 0x04000F2C RID: 3884
		private static readonly IntPtr NativeMethodInfoPtr_SaveParsingBuffer_Private_Void_0;

		// Token: 0x04000F2D RID: 3885
		private static readonly IntPtr NativeMethodInfoPtr_SaveParsingBuffer_Private_Void_Int32_0;

		// Token: 0x04000F2E RID: 3886
		private static readonly IntPtr NativeMethodInfoPtr_HandleEntityReference_Private_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000F2F RID: 3887
		private static readonly IntPtr NativeMethodInfoPtr_HandleEntityReference_Private_Boolean_XmlQualifiedName_Boolean_Boolean_Boolean_0;

		// Token: 0x04000F30 RID: 3888
		private static readonly IntPtr NativeMethodInfoPtr_HandleEntityEnd_Private_Boolean_Boolean_0;

		// Token: 0x04000F31 RID: 3889
		private static readonly IntPtr NativeMethodInfoPtr_VerifyEntityReference_Private_SchemaEntity_XmlQualifiedName_Boolean_Boolean_Boolean_0;

		// Token: 0x04000F32 RID: 3890
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_Int32_XmlSeverityType_String_String_0;

		// Token: 0x04000F33 RID: 3891
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_String_String_0;

		// Token: 0x04000F34 RID: 3892
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_XmlSchemaException_0;

		// Token: 0x04000F35 RID: 3893
		private static readonly IntPtr NativeMethodInfoPtr_IsAttributeValueType_Private_Boolean_Token_0;

		// Token: 0x04000F36 RID: 3894
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNo_Private_get_Int32_0;

		// Token: 0x04000F37 RID: 3895
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePos_Private_get_Int32_0;

		// Token: 0x04000F38 RID: 3896
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseUriStr_Private_get_String_0;

		// Token: 0x04000F39 RID: 3897
		private static readonly IntPtr NativeMethodInfoPtr_OnUnexpectedError_Private_Void_0;

		// Token: 0x04000F3A RID: 3898
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Int32_String_0;

		// Token: 0x04000F3B RID: 3899
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Int32_String_String_0;

		// Token: 0x04000F3C RID: 3900
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Int32_String_Il2CppStringArray_0;

		// Token: 0x04000F3D RID: 3901
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_String_Int32_Int32_0;

		// Token: 0x04000F3E RID: 3902
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Int32_String_Int32_0;

		// Token: 0x04000F3F RID: 3903
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000F40 RID: 3904
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_0;

		// Token: 0x04000F41 RID: 3905
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_String_0;

		// Token: 0x04000F42 RID: 3906
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_Int32_0;

		// Token: 0x04000F43 RID: 3907
		private static readonly IntPtr NativeMethodInfoPtr_StripSpaces_Internal_Static_String_String_0;

		// Token: 0x020000BD RID: 189
		public enum Token
		{
			// Token: 0x04000F45 RID: 3909
			EnumValue0,
			// Token: 0x04000F46 RID: 3910
			ID,
			// Token: 0x04000F47 RID: 3911
			EnumValue2,
			// Token: 0x04000F48 RID: 3912
			EnumValue3,
			// Token: 0x04000F49 RID: 3913
			EnumValue4,
			// Token: 0x04000F4A RID: 3914
			EnumValue5,
			// Token: 0x04000F4B RID: 3915
			EnumValue6,
			// Token: 0x04000F4C RID: 3916
			EnumValue7,
			// Token: 0x04000F4D RID: 3917
			EnumValue8,
			// Token: 0x04000F4E RID: 3918
			None,
			// Token: 0x04000F4F RID: 3919
			PERef,
			// Token: 0x04000F50 RID: 3920
			AttlistDecl,
			// Token: 0x04000F51 RID: 3921
			ElementDecl,
			// Token: 0x04000F52 RID: 3922
			EntityDecl,
			// Token: 0x04000F53 RID: 3923
			NotationDecl,
			// Token: 0x04000F54 RID: 3924
			Comment,
			// Token: 0x04000F55 RID: 3925
			PI,
			// Token: 0x04000F56 RID: 3926
			CondSectionStart,
			// Token: 0x04000F57 RID: 3927
			CondSectionEnd,
			// Token: 0x04000F58 RID: 3928
			Eof,
			// Token: 0x04000F59 RID: 3929
			EnumValue20,
			// Token: 0x04000F5A RID: 3930
			EnumValue21,
			// Token: 0x04000F5B RID: 3931
			EnumValue22,
			// Token: 0x04000F5C RID: 3932
			QName,
			// Token: 0x04000F5D RID: 3933
			Name,
			// Token: 0x04000F5E RID: 3934
			Nmtoken,
			// Token: 0x04000F5F RID: 3935
			Quote,
			// Token: 0x04000F60 RID: 3936
			LeftParen,
			// Token: 0x04000F61 RID: 3937
			RightParen,
			// Token: 0x04000F62 RID: 3938
			GreaterThan,
			// Token: 0x04000F63 RID: 3939
			Or,
			// Token: 0x04000F64 RID: 3940
			LeftBracket,
			// Token: 0x04000F65 RID: 3941
			RightBracket,
			// Token: 0x04000F66 RID: 3942
			EnumValue33,
			// Token: 0x04000F67 RID: 3943
			EnumValue34,
			// Token: 0x04000F68 RID: 3944
			Literal,
			// Token: 0x04000F69 RID: 3945
			EnumValue36,
			// Token: 0x04000F6A RID: 3946
			NData,
			// Token: 0x04000F6B RID: 3947
			Percent,
			// Token: 0x04000F6C RID: 3948
			Star,
			// Token: 0x04000F6D RID: 3949
			QMark,
			// Token: 0x04000F6E RID: 3950
			Plus,
			// Token: 0x04000F6F RID: 3951
			EnumValue42,
			// Token: 0x04000F70 RID: 3952
			Comma,
			// Token: 0x04000F71 RID: 3953
			EnumValue44,
			// Token: 0x04000F72 RID: 3954
			EnumValue45,
			// Token: 0x04000F73 RID: 3955
			EnumValue46,
			// Token: 0x04000F74 RID: 3956
			EnumValue47
		}

		// Token: 0x020000BE RID: 190
		public enum ScanningFunction
		{
			// Token: 0x04000F76 RID: 3958
			SubsetContent,
			// Token: 0x04000F77 RID: 3959
			Name,
			// Token: 0x04000F78 RID: 3960
			QName,
			// Token: 0x04000F79 RID: 3961
			Nmtoken,
			// Token: 0x04000F7A RID: 3962
			Doctype1,
			// Token: 0x04000F7B RID: 3963
			Doctype2,
			// Token: 0x04000F7C RID: 3964
			Element1,
			// Token: 0x04000F7D RID: 3965
			Element2,
			// Token: 0x04000F7E RID: 3966
			Element3,
			// Token: 0x04000F7F RID: 3967
			Element4,
			// Token: 0x04000F80 RID: 3968
			Element5,
			// Token: 0x04000F81 RID: 3969
			Element6,
			// Token: 0x04000F82 RID: 3970
			Element7,
			// Token: 0x04000F83 RID: 3971
			Attlist1,
			// Token: 0x04000F84 RID: 3972
			Attlist2,
			// Token: 0x04000F85 RID: 3973
			Attlist3,
			// Token: 0x04000F86 RID: 3974
			Attlist4,
			// Token: 0x04000F87 RID: 3975
			Attlist5,
			// Token: 0x04000F88 RID: 3976
			Attlist6,
			// Token: 0x04000F89 RID: 3977
			Attlist7,
			// Token: 0x04000F8A RID: 3978
			Entity1,
			// Token: 0x04000F8B RID: 3979
			Entity2,
			// Token: 0x04000F8C RID: 3980
			Entity3,
			// Token: 0x04000F8D RID: 3981
			Notation1,
			// Token: 0x04000F8E RID: 3982
			CondSection1,
			// Token: 0x04000F8F RID: 3983
			CondSection2,
			// Token: 0x04000F90 RID: 3984
			CondSection3,
			// Token: 0x04000F91 RID: 3985
			Literal,
			// Token: 0x04000F92 RID: 3986
			SystemId,
			// Token: 0x04000F93 RID: 3987
			PublicId1,
			// Token: 0x04000F94 RID: 3988
			PublicId2,
			// Token: 0x04000F95 RID: 3989
			ClosingTag,
			// Token: 0x04000F96 RID: 3990
			ParamEntitySpace,
			// Token: 0x04000F97 RID: 3991
			None
		}

		// Token: 0x020000BF RID: 191
		public enum LiteralType
		{
			// Token: 0x04000F99 RID: 3993
			AttributeValue,
			// Token: 0x04000F9A RID: 3994
			EntityReplText,
			// Token: 0x04000F9B RID: 3995
			SystemOrPublicID
		}

		// Token: 0x020000C0 RID: 192
		public class UndeclaredNotation : Object
		{
			// Token: 0x0600123B RID: 4667 RVA: 0x00067168 File Offset: 0x00065368
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 508511, RefRangeEnd = 508512, XrefRangeStart = 508508, XrefRangeEnd = 508511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UndeclaredNotation(string name, int lineNo, int linePos)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.UndeclaredNotation.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600123C RID: 4668 RVA: 0x000671F0 File Offset: 0x000653F0
			// Note: this type is marked as 'beforefieldinit'.
			static UndeclaredNotation()
			{
				Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "UndeclaredNotation");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr);
				DtdParser.UndeclaredNotation.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr, "name");
				DtdParser.UndeclaredNotation.NativeFieldInfoPtr_lineNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr, "lineNo");
				DtdParser.UndeclaredNotation.NativeFieldInfoPtr_linePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr, "linePos");
				DtdParser.UndeclaredNotation.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr, "next");
				DtdParser.UndeclaredNotation.NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser.UndeclaredNotation>.NativeClassPtr, 100665956);
			}

			// Token: 0x0600123D RID: 4669 RVA: 0x000021EC File Offset: 0x000003EC
			public UndeclaredNotation(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000614 RID: 1556
			// (get) Token: 0x0600123E RID: 4670 RVA: 0x00067280 File Offset: 0x00065480
			// (set) Token: 0x0600123F RID: 4671 RVA: 0x000672A9 File Offset: 0x000654A9
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000615 RID: 1557
			// (get) Token: 0x06001240 RID: 4672 RVA: 0x000672D0 File Offset: 0x000654D0
			// (set) Token: 0x06001241 RID: 4673 RVA: 0x000672F8 File Offset: 0x000654F8
			public unsafe int lineNo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_lineNo);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_lineNo)) = value;
				}
			}

			// Token: 0x17000616 RID: 1558
			// (get) Token: 0x06001242 RID: 4674 RVA: 0x0006731C File Offset: 0x0006551C
			// (set) Token: 0x06001243 RID: 4675 RVA: 0x00067344 File Offset: 0x00065544
			public unsafe int linePos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_linePos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_linePos)) = value;
				}
			}

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x06001244 RID: 4676 RVA: 0x00067368 File Offset: 0x00065568
			// (set) Token: 0x06001245 RID: 4677 RVA: 0x0006739C File Offset: 0x0006559C
			public unsafe DtdParser.UndeclaredNotation next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DtdParser.UndeclaredNotation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.UndeclaredNotation.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F9C RID: 3996
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000F9D RID: 3997
			private static readonly IntPtr NativeFieldInfoPtr_lineNo;

			// Token: 0x04000F9E RID: 3998
			private static readonly IntPtr NativeFieldInfoPtr_linePos;

			// Token: 0x04000F9F RID: 3999
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x04000FA0 RID: 4000
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Int32_Int32_0;
		}

		// Token: 0x020000C1 RID: 193
		public class ParseElementOnlyContent_LocalFrame : Object
		{
			// Token: 0x06001246 RID: 4678 RVA: 0x000673C4 File Offset: 0x000655C4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 508513, RefRangeEnd = 508515, XrefRangeStart = 508512, XrefRangeEnd = 508513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseElementOnlyContent_LocalFrame(int startParentEntityIdParam)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DtdParser.ParseElementOnlyContent_LocalFrame>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref startParentEntityIdParam;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtdParser.ParseElementOnlyContent_LocalFrame.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001247 RID: 4679 RVA: 0x00067424 File Offset: 0x00065624
			// Note: this type is marked as 'beforefieldinit'.
			static ParseElementOnlyContent_LocalFrame()
			{
				Il2CppClassPointerStore<DtdParser.ParseElementOnlyContent_LocalFrame>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DtdParser>.NativeClassPtr, "ParseElementOnlyContent_LocalFrame");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DtdParser.ParseElementOnlyContent_LocalFrame>.NativeClassPtr);
				DtdParser.ParseElementOnlyContent_LocalFrame.NativeFieldInfoPtr_startParenEntityId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser.ParseElementOnlyContent_LocalFrame>.NativeClassPtr, "startParenEntityId");
				DtdParser.ParseElementOnlyContent_LocalFrame.NativeFieldInfoPtr_parsingSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DtdParser.ParseElementOnlyContent_LocalFrame>.NativeClassPtr, "parsingSchema");
				DtdParser.ParseElementOnlyContent_LocalFrame.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtdParser.ParseElementOnlyContent_LocalFrame>.NativeClassPtr, 100665957);
			}

			// Token: 0x06001248 RID: 4680 RVA: 0x000021EC File Offset: 0x000003EC
			public ParseElementOnlyContent_LocalFrame(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x06001249 RID: 4681 RVA: 0x0006748C File Offset: 0x0006568C
			// (set) Token: 0x0600124A RID: 4682 RVA: 0x000674B4 File Offset: 0x000656B4
			public unsafe int startParenEntityId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.ParseElementOnlyContent_LocalFrame.NativeFieldInfoPtr_startParenEntityId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.ParseElementOnlyContent_LocalFrame.NativeFieldInfoPtr_startParenEntityId)) = value;
				}
			}

			// Token: 0x17000619 RID: 1561
			// (get) Token: 0x0600124B RID: 4683 RVA: 0x000674D8 File Offset: 0x000656D8
			// (set) Token: 0x0600124C RID: 4684 RVA: 0x00067500 File Offset: 0x00065700
			public unsafe DtdParser.Token parsingSchema
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.ParseElementOnlyContent_LocalFrame.NativeFieldInfoPtr_parsingSchema);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DtdParser.ParseElementOnlyContent_LocalFrame.NativeFieldInfoPtr_parsingSchema)) = value;
				}
			}

			// Token: 0x04000FA1 RID: 4001
			private static readonly IntPtr NativeFieldInfoPtr_startParenEntityId;

			// Token: 0x04000FA2 RID: 4002
			private static readonly IntPtr NativeFieldInfoPtr_parsingSchema;

			// Token: 0x04000FA3 RID: 4003
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
		}
	}
}
