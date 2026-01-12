using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001E0 RID: 480
	public class SchemaInfo : Object
	{
		// Token: 0x060023AC RID: 9132 RVA: 0x000C343C File Offset: 0x000C163C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 536437, RefRangeEnd = 536451, XrefRangeStart = 536397, XrefRangeEnd = 536437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x000C3488 File Offset: 0x000C1688
		// (set) Token: 0x060023AE RID: 9134 RVA: 0x000C34E0 File Offset: 0x000C16E0
		public unsafe XmlQualifiedName DocTypeName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_DocTypeName_Public_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_set_DocTypeName_Public_set_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (set) Token: 0x060023AF RID: 9135 RVA: 0x000C353C File Offset: 0x000C173C
		public unsafe string InternalDtdSubset
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_set_InternalDtdSubset_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000C3598 File Offset: 0x000C1798
		public unsafe Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_ElementDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaElementDecl>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000C35F0 File Offset: 0x000C17F0
		public unsafe Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_UndeclaredElementDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaElementDecl>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x000C3648 File Offset: 0x000C1848
		public unsafe Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 536458, RefRangeEnd = 536468, XrefRangeStart = 536451, XrefRangeEnd = 536458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_GeneralEntities_Internal_get_Dictionary_2_XmlQualifiedName_SchemaEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaEntity>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x000C36A0 File Offset: 0x000C18A0
		public unsafe Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 536475, RefRangeEnd = 536480, XrefRangeStart = 536468, XrefRangeEnd = 536475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_ParameterEntities_Internal_get_Dictionary_2_XmlQualifiedName_SchemaEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaEntity>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x000C36F8 File Offset: 0x000C18F8
		// (set) Token: 0x060023B5 RID: 9141 RVA: 0x000C3748 File Offset: 0x000C1948
		public unsafe SchemaType SchemaType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_SchemaType_Internal_get_SchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 536480, RefRangeEnd = 536489, XrefRangeStart = 536480, XrefRangeEnd = 536480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_set_SchemaType_Internal_set_Void_SchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x000C379C File Offset: 0x000C199C
		public unsafe Dictionary<string, bool> TargetNamespaces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_TargetNamespaces_Internal_get_Dictionary_2_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x060023B7 RID: 9143 RVA: 0x000C37F4 File Offset: 0x000C19F4
		public unsafe Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_ElementDeclsByType_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaElementDecl>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x000C384C File Offset: 0x000C1A4C
		public unsafe Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_AttributeDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaAttDef>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x000C38A4 File Offset: 0x000C1AA4
		public unsafe Dictionary<string, SchemaNotation> Notations
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 536496, RefRangeEnd = 536504, XrefRangeStart = 536489, XrefRangeEnd = 536496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_Notations_Internal_get_Dictionary_2_String_SchemaNotation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SchemaNotation>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x000C38FC File Offset: 0x000C1AFC
		// (set) Token: 0x060023BB RID: 9147 RVA: 0x000C394C File Offset: 0x000C1B4C
		public unsafe int ErrorCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_get_ErrorCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_set_ErrorCount_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x000C39A0 File Offset: 0x000C1BA0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 536507, RefRangeEnd = 536512, XrefRangeStart = 536504, XrefRangeEnd = 536507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl GetElementDecl(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_GetElementDecl_Internal_SchemaElementDecl_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr3) : null;
			}
		}

		// Token: 0x060023BD RID: 9149 RVA: 0x000C3A10 File Offset: 0x000C1C10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536515, RefRangeEnd = 536516, XrefRangeStart = 536512, XrefRangeEnd = 536515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl GetTypeDecl(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_GetTypeDecl_Internal_SchemaElementDecl_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr3) : null;
			}
		}

		// Token: 0x060023BE RID: 9150 RVA: 0x000C3A80 File Offset: 0x000C1C80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 536519, RefRangeEnd = 536521, XrefRangeStart = 536516, XrefRangeEnd = 536519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaElement GetElement(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_GetElement_Internal_XmlSchemaElement_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
			}
		}

		// Token: 0x060023BF RID: 9151 RVA: 0x000C3AF0 File Offset: 0x000C1CF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536525, RefRangeEnd = 536526, XrefRangeStart = 536521, XrefRangeEnd = 536525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSchema(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_HasSchema_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x000C3B58 File Offset: 0x000C1D58
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 536530, RefRangeEnd = 536536, XrefRangeStart = 536526, XrefRangeEnd = 536530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_Contains_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000C3BC0 File Offset: 0x000C1DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536544, RefRangeEnd = 536545, XrefRangeStart = 536536, XrefRangeEnd = 536544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ed);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(qname);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_GetAttributeXdr_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr3) : null;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000C3C48 File Offset: 0x000C1E48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 536568, RefRangeEnd = 536570, XrefRangeStart = 536545, XrefRangeEnd = 536568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ed);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(qname);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(partialValidationType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &attributeMatchState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_GetAttributeXsd_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_XmlSchemaObject_byref_AttributeMatchState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr3) : null;
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000C3CFC File Offset: 0x000C1EFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536571, RefRangeEnd = 536572, XrefRangeStart = 536570, XrefRangeEnd = 536571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ed);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(qname);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &skip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_GetAttributeXsd_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr3) : null;
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x000C3D98 File Offset: 0x000C1F98
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 536613, RefRangeEnd = 536623, XrefRangeStart = 536572, XrefRangeEnd = 536613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventhandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_Add_Internal_Void_SchemaInfo_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x000C3E0C File Offset: 0x000C200C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536641, RefRangeEnd = 536642, XrefRangeStart = 536623, XrefRangeEnd = 536641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Finish()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_Finish_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x060023C6 RID: 9158 RVA: 0x000C3E50 File Offset: 0x000C2050
		public unsafe virtual bool System.Xml.IDtdInfo.HasDefaultAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_HasDefaultAttributes_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060023C7 RID: 9159 RVA: 0x000C3EA0 File Offset: 0x000C20A0
		public unsafe virtual bool System.Xml.IDtdInfo.HasNonCDataAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_HasNonCDataAttributes_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000C3EF0 File Offset: 0x000C20F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536642, XrefRangeEnd = 536651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDtdAttributeListInfo System_Xml_IDtdInfo_LookupAttributeList(string prefix, string localName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_LookupAttributeList_Private_Virtual_Final_New_IDtdAttributeListInfo_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdAttributeListInfo>(intPtr3) : null;
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000C3F78 File Offset: 0x000C2178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536651, XrefRangeEnd = 536658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDtdEntityInfo System_Xml_IDtdInfo_LookupEntity(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_LookupEntity_Private_Virtual_Final_New_IDtdEntityInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdEntityInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x000C3FE8 File Offset: 0x000C21E8
		public unsafe virtual XmlQualifiedName System.Xml.IDtdInfo.Name
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_Name_Private_Virtual_Final_New_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x000C4040 File Offset: 0x000C2240
		public unsafe virtual string System.Xml.IDtdInfo.InternalDtdSubset
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_InternalDtdSubset_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000C408C File Offset: 0x000C228C
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaInfo()
		{
			Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SchemaInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr);
			SchemaInfo.NativeFieldInfoPtr_elementDecls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "elementDecls");
			SchemaInfo.NativeFieldInfoPtr_undeclaredElementDecls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "undeclaredElementDecls");
			SchemaInfo.NativeFieldInfoPtr_generalEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "generalEntities");
			SchemaInfo.NativeFieldInfoPtr_parameterEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "parameterEntities");
			SchemaInfo.NativeFieldInfoPtr_docTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "docTypeName");
			SchemaInfo.NativeFieldInfoPtr_internalDtdSubset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "internalDtdSubset");
			SchemaInfo.NativeFieldInfoPtr_hasNonCDataAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "hasNonCDataAttributes");
			SchemaInfo.NativeFieldInfoPtr_hasDefaultAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "hasDefaultAttributes");
			SchemaInfo.NativeFieldInfoPtr_targetNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "targetNamespaces");
			SchemaInfo.NativeFieldInfoPtr_attributeDecls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "attributeDecls");
			SchemaInfo.NativeFieldInfoPtr_errorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "errorCount");
			SchemaInfo.NativeFieldInfoPtr_schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "schemaType");
			SchemaInfo.NativeFieldInfoPtr_elementDeclsByType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "elementDeclsByType");
			SchemaInfo.NativeFieldInfoPtr_notations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, "notations");
			SchemaInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668185);
			SchemaInfo.NativeMethodInfoPtr_get_DocTypeName_Public_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668186);
			SchemaInfo.NativeMethodInfoPtr_set_DocTypeName_Public_set_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668187);
			SchemaInfo.NativeMethodInfoPtr_set_InternalDtdSubset_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668188);
			SchemaInfo.NativeMethodInfoPtr_get_ElementDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668189);
			SchemaInfo.NativeMethodInfoPtr_get_UndeclaredElementDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668190);
			SchemaInfo.NativeMethodInfoPtr_get_GeneralEntities_Internal_get_Dictionary_2_XmlQualifiedName_SchemaEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668191);
			SchemaInfo.NativeMethodInfoPtr_get_ParameterEntities_Internal_get_Dictionary_2_XmlQualifiedName_SchemaEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668192);
			SchemaInfo.NativeMethodInfoPtr_get_SchemaType_Internal_get_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668193);
			SchemaInfo.NativeMethodInfoPtr_set_SchemaType_Internal_set_Void_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668194);
			SchemaInfo.NativeMethodInfoPtr_get_TargetNamespaces_Internal_get_Dictionary_2_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668195);
			SchemaInfo.NativeMethodInfoPtr_get_ElementDeclsByType_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668196);
			SchemaInfo.NativeMethodInfoPtr_get_AttributeDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668197);
			SchemaInfo.NativeMethodInfoPtr_get_Notations_Internal_get_Dictionary_2_String_SchemaNotation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668198);
			SchemaInfo.NativeMethodInfoPtr_get_ErrorCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668199);
			SchemaInfo.NativeMethodInfoPtr_set_ErrorCount_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668200);
			SchemaInfo.NativeMethodInfoPtr_GetElementDecl_Internal_SchemaElementDecl_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668201);
			SchemaInfo.NativeMethodInfoPtr_GetTypeDecl_Internal_SchemaElementDecl_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668202);
			SchemaInfo.NativeMethodInfoPtr_GetElement_Internal_XmlSchemaElement_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668203);
			SchemaInfo.NativeMethodInfoPtr_HasSchema_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668204);
			SchemaInfo.NativeMethodInfoPtr_Contains_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668205);
			SchemaInfo.NativeMethodInfoPtr_GetAttributeXdr_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668206);
			SchemaInfo.NativeMethodInfoPtr_GetAttributeXsd_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_XmlSchemaObject_byref_AttributeMatchState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668207);
			SchemaInfo.NativeMethodInfoPtr_GetAttributeXsd_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668208);
			SchemaInfo.NativeMethodInfoPtr_Add_Internal_Void_SchemaInfo_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668209);
			SchemaInfo.NativeMethodInfoPtr_Finish_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668210);
			SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_HasDefaultAttributes_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668211);
			SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_HasNonCDataAttributes_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668212);
			SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_LookupAttributeList_Private_Virtual_Final_New_IDtdAttributeListInfo_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668213);
			SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_LookupEntity_Private_Virtual_Final_New_IDtdEntityInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668214);
			SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_Name_Private_Virtual_Final_New_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668215);
			SchemaInfo.NativeMethodInfoPtr_System_Xml_IDtdInfo_get_InternalDtdSubset_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaInfo>.NativeClassPtr, 100668216);
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000021EC File Offset: 0x000003EC
		public SchemaInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x000C4454 File Offset: 0x000C2654
		// (set) Token: 0x060023CF RID: 9167 RVA: 0x000C4488 File Offset: 0x000C2688
		public unsafe Dictionary<XmlQualifiedName, SchemaElementDecl> elementDecls
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_elementDecls);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaElementDecl>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_elementDecls), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000C44B0 File Offset: 0x000C26B0
		// (set) Token: 0x060023D1 RID: 9169 RVA: 0x000C44E4 File Offset: 0x000C26E4
		public unsafe Dictionary<XmlQualifiedName, SchemaElementDecl> undeclaredElementDecls
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_undeclaredElementDecls);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaElementDecl>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_undeclaredElementDecls), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x060023D2 RID: 9170 RVA: 0x000C450C File Offset: 0x000C270C
		// (set) Token: 0x060023D3 RID: 9171 RVA: 0x000C4540 File Offset: 0x000C2740
		public unsafe Dictionary<XmlQualifiedName, SchemaEntity> generalEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_generalEntities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaEntity>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_generalEntities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x060023D4 RID: 9172 RVA: 0x000C4568 File Offset: 0x000C2768
		// (set) Token: 0x060023D5 RID: 9173 RVA: 0x000C459C File Offset: 0x000C279C
		public unsafe Dictionary<XmlQualifiedName, SchemaEntity> parameterEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_parameterEntities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaEntity>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_parameterEntities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x060023D6 RID: 9174 RVA: 0x000C45C4 File Offset: 0x000C27C4
		// (set) Token: 0x060023D7 RID: 9175 RVA: 0x000C45F8 File Offset: 0x000C27F8
		public unsafe XmlQualifiedName docTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_docTypeName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_docTypeName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x060023D8 RID: 9176 RVA: 0x000C4620 File Offset: 0x000C2820
		// (set) Token: 0x060023D9 RID: 9177 RVA: 0x000C4649 File Offset: 0x000C2849
		public unsafe string internalDtdSubset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_internalDtdSubset);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_internalDtdSubset), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x060023DA RID: 9178 RVA: 0x000C4670 File Offset: 0x000C2870
		// (set) Token: 0x060023DB RID: 9179 RVA: 0x000C4698 File Offset: 0x000C2898
		public unsafe bool hasNonCDataAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_hasNonCDataAttributes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_hasNonCDataAttributes)) = value;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060023DC RID: 9180 RVA: 0x000C46BC File Offset: 0x000C28BC
		// (set) Token: 0x060023DD RID: 9181 RVA: 0x000C46E4 File Offset: 0x000C28E4
		public unsafe bool hasDefaultAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_hasDefaultAttributes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_hasDefaultAttributes)) = value;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x000C4708 File Offset: 0x000C2908
		// (set) Token: 0x060023DF RID: 9183 RVA: 0x000C473C File Offset: 0x000C293C
		public unsafe Dictionary<string, bool> targetNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_targetNamespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_targetNamespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x000C4764 File Offset: 0x000C2964
		// (set) Token: 0x060023E1 RID: 9185 RVA: 0x000C4798 File Offset: 0x000C2998
		public unsafe Dictionary<XmlQualifiedName, SchemaAttDef> attributeDecls
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_attributeDecls);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaAttDef>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_attributeDecls), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x000C47C0 File Offset: 0x000C29C0
		// (set) Token: 0x060023E3 RID: 9187 RVA: 0x000C47E8 File Offset: 0x000C29E8
		public unsafe int errorCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_errorCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_errorCount)) = value;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060023E4 RID: 9188 RVA: 0x000C480C File Offset: 0x000C2A0C
		// (set) Token: 0x060023E5 RID: 9189 RVA: 0x000C4834 File Offset: 0x000C2A34
		public unsafe SchemaType schemaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_schemaType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_schemaType)) = value;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060023E6 RID: 9190 RVA: 0x000C4858 File Offset: 0x000C2A58
		// (set) Token: 0x060023E7 RID: 9191 RVA: 0x000C488C File Offset: 0x000C2A8C
		public unsafe Dictionary<XmlQualifiedName, SchemaElementDecl> elementDeclsByType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_elementDeclsByType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaElementDecl>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_elementDeclsByType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060023E8 RID: 9192 RVA: 0x000C48B4 File Offset: 0x000C2AB4
		// (set) Token: 0x060023E9 RID: 9193 RVA: 0x000C48E8 File Offset: 0x000C2AE8
		public unsafe Dictionary<string, SchemaNotation> notations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_notations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SchemaNotation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaInfo.NativeFieldInfoPtr_notations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001C05 RID: 7173
		private static readonly IntPtr NativeFieldInfoPtr_elementDecls;

		// Token: 0x04001C06 RID: 7174
		private static readonly IntPtr NativeFieldInfoPtr_undeclaredElementDecls;

		// Token: 0x04001C07 RID: 7175
		private static readonly IntPtr NativeFieldInfoPtr_generalEntities;

		// Token: 0x04001C08 RID: 7176
		private static readonly IntPtr NativeFieldInfoPtr_parameterEntities;

		// Token: 0x04001C09 RID: 7177
		private static readonly IntPtr NativeFieldInfoPtr_docTypeName;

		// Token: 0x04001C0A RID: 7178
		private static readonly IntPtr NativeFieldInfoPtr_internalDtdSubset;

		// Token: 0x04001C0B RID: 7179
		private static readonly IntPtr NativeFieldInfoPtr_hasNonCDataAttributes;

		// Token: 0x04001C0C RID: 7180
		private static readonly IntPtr NativeFieldInfoPtr_hasDefaultAttributes;

		// Token: 0x04001C0D RID: 7181
		private static readonly IntPtr NativeFieldInfoPtr_targetNamespaces;

		// Token: 0x04001C0E RID: 7182
		private static readonly IntPtr NativeFieldInfoPtr_attributeDecls;

		// Token: 0x04001C0F RID: 7183
		private static readonly IntPtr NativeFieldInfoPtr_errorCount;

		// Token: 0x04001C10 RID: 7184
		private static readonly IntPtr NativeFieldInfoPtr_schemaType;

		// Token: 0x04001C11 RID: 7185
		private static readonly IntPtr NativeFieldInfoPtr_elementDeclsByType;

		// Token: 0x04001C12 RID: 7186
		private static readonly IntPtr NativeFieldInfoPtr_notations;

		// Token: 0x04001C13 RID: 7187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04001C14 RID: 7188
		private static readonly IntPtr NativeMethodInfoPtr_get_DocTypeName_Public_get_XmlQualifiedName_0;

		// Token: 0x04001C15 RID: 7189
		private static readonly IntPtr NativeMethodInfoPtr_set_DocTypeName_Public_set_Void_XmlQualifiedName_0;

		// Token: 0x04001C16 RID: 7190
		private static readonly IntPtr NativeMethodInfoPtr_set_InternalDtdSubset_Internal_set_Void_String_0;

		// Token: 0x04001C17 RID: 7191
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0;

		// Token: 0x04001C18 RID: 7192
		private static readonly IntPtr NativeMethodInfoPtr_get_UndeclaredElementDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0;

		// Token: 0x04001C19 RID: 7193
		private static readonly IntPtr NativeMethodInfoPtr_get_GeneralEntities_Internal_get_Dictionary_2_XmlQualifiedName_SchemaEntity_0;

		// Token: 0x04001C1A RID: 7194
		private static readonly IntPtr NativeMethodInfoPtr_get_ParameterEntities_Internal_get_Dictionary_2_XmlQualifiedName_SchemaEntity_0;

		// Token: 0x04001C1B RID: 7195
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Internal_get_SchemaType_0;

		// Token: 0x04001C1C RID: 7196
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaType_Internal_set_Void_SchemaType_0;

		// Token: 0x04001C1D RID: 7197
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetNamespaces_Internal_get_Dictionary_2_String_Boolean_0;

		// Token: 0x04001C1E RID: 7198
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementDeclsByType_Internal_get_Dictionary_2_XmlQualifiedName_SchemaElementDecl_0;

		// Token: 0x04001C1F RID: 7199
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeDecls_Internal_get_Dictionary_2_XmlQualifiedName_SchemaAttDef_0;

		// Token: 0x04001C20 RID: 7200
		private static readonly IntPtr NativeMethodInfoPtr_get_Notations_Internal_get_Dictionary_2_String_SchemaNotation_0;

		// Token: 0x04001C21 RID: 7201
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorCount_Internal_get_Int32_0;

		// Token: 0x04001C22 RID: 7202
		private static readonly IntPtr NativeMethodInfoPtr_set_ErrorCount_Internal_set_Void_Int32_0;

		// Token: 0x04001C23 RID: 7203
		private static readonly IntPtr NativeMethodInfoPtr_GetElementDecl_Internal_SchemaElementDecl_XmlQualifiedName_0;

		// Token: 0x04001C24 RID: 7204
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeDecl_Internal_SchemaElementDecl_XmlQualifiedName_0;

		// Token: 0x04001C25 RID: 7205
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Internal_XmlSchemaElement_XmlQualifiedName_0;

		// Token: 0x04001C26 RID: 7206
		private static readonly IntPtr NativeMethodInfoPtr_HasSchema_Internal_Boolean_String_0;

		// Token: 0x04001C27 RID: 7207
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Internal_Boolean_String_0;

		// Token: 0x04001C28 RID: 7208
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeXdr_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_0;

		// Token: 0x04001C29 RID: 7209
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeXsd_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_XmlSchemaObject_byref_AttributeMatchState_0;

		// Token: 0x04001C2A RID: 7210
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributeXsd_Internal_SchemaAttDef_SchemaElementDecl_XmlQualifiedName_byref_Boolean_0;

		// Token: 0x04001C2B RID: 7211
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_SchemaInfo_ValidationEventHandler_0;

		// Token: 0x04001C2C RID: 7212
		private static readonly IntPtr NativeMethodInfoPtr_Finish_Internal_Void_0;

		// Token: 0x04001C2D RID: 7213
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdInfo_get_HasDefaultAttributes_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001C2E RID: 7214
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdInfo_get_HasNonCDataAttributes_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001C2F RID: 7215
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdInfo_LookupAttributeList_Private_Virtual_Final_New_IDtdAttributeListInfo_String_String_0;

		// Token: 0x04001C30 RID: 7216
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdInfo_LookupEntity_Private_Virtual_Final_New_IDtdEntityInfo_String_0;

		// Token: 0x04001C31 RID: 7217
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdInfo_get_Name_Private_Virtual_Final_New_get_XmlQualifiedName_0;

		// Token: 0x04001C32 RID: 7218
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdInfo_get_InternalDtdSubset_Private_Virtual_Final_New_get_String_0;
	}
}
