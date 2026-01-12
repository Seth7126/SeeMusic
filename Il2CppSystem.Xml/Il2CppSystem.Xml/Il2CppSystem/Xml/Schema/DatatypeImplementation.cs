using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200017B RID: 379
	public class DatatypeImplementation : XmlSchemaDatatype
	{
		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x000A0554 File Offset: 0x0009E754
		public unsafe static XmlSchemaSimpleType AnySimpleType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524893, XrefRangeEnd = 524897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_get_AnySimpleType_Internal_Static_get_XmlSchemaSimpleType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x000A059C File Offset: 0x0009E79C
		public unsafe static XmlSchemaSimpleType UntypedAtomicType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524897, XrefRangeEnd = 524901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_get_UntypedAtomicType_Internal_Static_get_XmlSchemaSimpleType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x000A05E4 File Offset: 0x0009E7E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 524905, RefRangeEnd = 524908, XrefRangeStart = 524901, XrefRangeEnd = 524905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static DatatypeImplementation FromXmlTokenizedType(XmlTokenizedType token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_FromXmlTokenizedType_Internal_Static_DatatypeImplementation_XmlTokenizedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
			}
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000A0640 File Offset: 0x0009E840
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 524912, RefRangeEnd = 524913, XrefRangeStart = 524908, XrefRangeEnd = 524912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static DatatypeImplementation FromXmlTokenizedTypeXsd(XmlTokenizedType token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_FromXmlTokenizedTypeXsd_Internal_Static_DatatypeImplementation_XmlTokenizedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
			}
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000A069C File Offset: 0x0009E89C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 524918, RefRangeEnd = 524923, XrefRangeStart = 524913, XrefRangeEnd = 524918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static DatatypeImplementation FromXdrName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_FromXdrName_Internal_Static_DatatypeImplementation_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
			}
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x000A06FC File Offset: 0x0009E8FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 524928, RefRangeEnd = 524930, XrefRangeStart = 524923, XrefRangeEnd = 524928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DatatypeImplementation FromTypeName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_FromTypeName_Private_Static_DatatypeImplementation_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
			}
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x000A075C File Offset: 0x0009E95C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 524943, RefRangeEnd = 524949, XrefRangeStart = 524930, XrefRangeEnd = 524943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaSimpleType StartBuiltinType(XmlQualifiedName qname, XmlSchemaDatatype dataType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_StartBuiltinType_Internal_Static_XmlSchemaSimpleType_XmlQualifiedName_XmlSchemaDatatype_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x000A07D4 File Offset: 0x0009E9D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 524976, RefRangeEnd = 524980, XrefRangeStart = 524949, XrefRangeEnd = 524976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FinishBuiltinType(XmlSchemaSimpleType derivedType, XmlSchemaSimpleType baseType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(derivedType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_FinishBuiltinType_Internal_Static_Void_XmlSchemaSimpleType_XmlSchemaSimpleType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000A0838 File Offset: 0x0009EA38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524980, XrefRangeEnd = 525175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateBuiltinTypes()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_CreateBuiltinTypes_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x000A086C File Offset: 0x0009EA6C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 525179, RefRangeEnd = 525186, XrefRangeStart = 525175, XrefRangeEnd = 525179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaSimpleType GetSimpleTypeFromTypeCode(XmlTypeCode typeCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetSimpleTypeFromTypeCode_Internal_Static_XmlSchemaSimpleType_XmlTypeCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x000A08C8 File Offset: 0x0009EAC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 525192, RefRangeEnd = 525195, XrefRangeStart = 525186, XrefRangeEnd = 525192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaSimpleType GetSimpleTypeFromXsdType(XmlQualifiedName qname)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetSimpleTypeFromXsdType_Internal_Static_XmlSchemaSimpleType_XmlQualifiedName_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x000A0928 File Offset: 0x0009EB28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525195, XrefRangeEnd = 525223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaSimpleType GetNormalizedStringTypeV1Compat()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetNormalizedStringTypeV1Compat_Internal_Static_XmlSchemaSimpleType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x000A0970 File Offset: 0x0009EB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525223, XrefRangeEnd = 525251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaSimpleType GetTokenTypeV1Compat()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetTokenTypeV1Compat_Internal_Static_XmlSchemaSimpleType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x000A09B8 File Offset: 0x0009EBB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525251, XrefRangeEnd = 525255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<XmlSchemaSimpleType> GetBuiltInTypes()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetBuiltInTypes_Internal_Static_Il2CppReferenceArray_1_XmlSchemaSimpleType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSchemaSimpleType>>(intPtr3) : null;
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x000A0A00 File Offset: 0x0009EC00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 525271, RefRangeEnd = 525273, XrefRangeStart = 525255, XrefRangeEnd = 525271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlTypeCode GetPrimitiveTypeCode(XmlTypeCode typeCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetPrimitiveTypeCode_Internal_Static_XmlTypeCode_XmlTypeCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x000A0A54 File Offset: 0x0009EC54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525273, XrefRangeEnd = 525281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override XmlSchemaDatatype DeriveByRestriction(XmlSchemaObjectCollection facets, XmlNameTable nameTable, XmlSchemaType schemaType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(facets);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_DeriveByRestriction_Internal_Virtual_XmlSchemaDatatype_XmlSchemaObjectCollection_XmlNameTable_XmlSchemaType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr3) : null;
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x000A0AFC File Offset: 0x0009ECFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525281, XrefRangeEnd = 525282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override XmlSchemaDatatype DeriveByList(XmlSchemaType schemaType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_DeriveByList_Internal_Virtual_XmlSchemaDatatype_XmlSchemaType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr3) : null;
			}
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x000A0B74 File Offset: 0x0009ED74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 525303, RefRangeEnd = 525304, XrefRangeStart = 525282, XrefRangeEnd = 525303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaDatatype DeriveByList(int minSize, XmlSchemaType schemaType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_DeriveByList_Internal_XmlSchemaDatatype_Int32_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr3) : null;
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x000A0BF4 File Offset: 0x0009EDF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 525321, RefRangeEnd = 525322, XrefRangeStart = 525304, XrefRangeEnd = 525321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static DatatypeImplementation DeriveByUnion(Il2CppReferenceArray<XmlSchemaSimpleType> types, XmlSchemaType schemaType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_DeriveByUnion_Internal_Static_DatatypeImplementation_Il2CppReferenceArray_1_XmlSchemaSimpleType_XmlSchemaType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x000A0C6C File Offset: 0x0009EE6C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(notations);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caller);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_VerifySchemaValid_Internal_Virtual_Void_XmlSchemaObjectTable_XmlSchemaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x000A0CE8 File Offset: 0x0009EEE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525322, XrefRangeEnd = 525328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDerivedFrom(XmlSchemaDatatype datatype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(datatype);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_IsDerivedFrom_Public_Virtual_Boolean_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x000A0D5C File Offset: 0x0009EF5C
		[CallerCount(0)]
		public unsafe override bool IsEqual(Object o1, Object o2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_IsEqual_Internal_Virtual_Boolean_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x000A0DE8 File Offset: 0x0009EFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525328, XrefRangeEnd = 525333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsComparable(XmlSchemaDatatype dtype)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtype);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_IsComparable_Internal_Virtual_Boolean_XmlSchemaDatatype_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x000A0E5C File Offset: 0x0009F05C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_CreateValueConverter_Internal_Virtual_New_XmlValueConverter_XmlSchemaType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlValueConverter>(intPtr3) : null;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x000A0ED4 File Offset: 0x0009F0D4
		public unsafe override FacetsChecker FacetsChecker
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525333, XrefRangeEnd = 525337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_FacetsChecker_Internal_Virtual_get_FacetsChecker_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr3) : null;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000A0F38 File Offset: 0x0009F138
		public unsafe override XmlValueConverter ValueConverter
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525337, XrefRangeEnd = 525338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_ValueConverter_Internal_Virtual_get_XmlValueConverter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlValueConverter>(intPtr3) : null;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x000A0F9C File Offset: 0x0009F19C
		public unsafe override XmlTokenizedType TokenizedType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_TokenizedType_Public_Virtual_get_XmlTokenizedType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x000A0FF8 File Offset: 0x0009F1F8
		public unsafe override Type ValueType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525338, XrefRangeEnd = 525344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000A105C File Offset: 0x0009F25C
		public unsafe override XmlSchemaDatatypeVariety Variety
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_Variety_Public_Virtual_get_XmlSchemaDatatypeVariety_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x000A10B8 File Offset: 0x0009F2B8
		public unsafe override XmlTypeCode TypeCode
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000A1114 File Offset: 0x0009F314
		public unsafe override RestrictionFacets Restriction
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_Restriction_Internal_Virtual_get_RestrictionFacets_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RestrictionFacets>(intPtr3) : null;
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000A1178 File Offset: 0x0009F378
		public unsafe override bool HasLexicalFacets
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_HasLexicalFacets_Internal_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x000A11D4 File Offset: 0x0009F3D4
		public unsafe override bool HasValueFacets
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_HasValueFacets_Internal_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x000A1230 File Offset: 0x0009F430
		public unsafe DatatypeImplementation Base
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_get_Base_Protected_get_DatatypeImplementation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x000A1288 File Offset: 0x0009F488
		public unsafe virtual Type ListValueType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_ListValueType_Internal_Abstract_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001D3E RID: 7486 RVA: 0x000A12EC File Offset: 0x0009F4EC
		public unsafe virtual RestrictionFlags ValidRestrictionFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_ValidRestrictionFlags_Internal_Abstract_Virtual_New_get_RestrictionFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x000A1348 File Offset: 0x0009F548
		public unsafe override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_get_BuiltInWhitespaceFacet_Internal_Virtual_get_XmlSchemaWhiteSpace_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000A13A4 File Offset: 0x0009F5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525344, XrefRangeEnd = 525345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_ParseValue_Public_Virtual_Object_String_XmlNameTable_IXmlNamespaceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x000A144C File Offset: 0x0009F64C
		[CallerCount(0)]
		public unsafe override Object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, bool createAtomicValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createAtomicValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_ParseValue_Internal_Virtual_Object_String_XmlNameTable_IXmlNamespaceResolver_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x000A1508 File Offset: 0x0009F708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525345, XrefRangeEnd = 525364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Exception TryParseValue(Object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out Object typedValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(namespaceResolver);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DatatypeImplementation.NativeMethodInfoPtr_TryParseValue_Internal_Virtual_Exception_Object_XmlNameTable_IXmlNamespaceResolver_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			typedValue = ((intPtr4 == 0) ? null : new Object(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr5) : null;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000A15E0 File Offset: 0x0009F7E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 525364, XrefRangeEnd = 525368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTypeName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_GetTypeName_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x000A162C File Offset: 0x0009F82C
		[CallerCount(0)]
		public unsafe int Compare(Il2CppStructArray<byte> value1, Il2CppStructArray<byte> value2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr_Compare_Protected_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x000A16AC File Offset: 0x0009F8AC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DatatypeImplementation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x000A16F8 File Offset: 0x0009F8F8
		// Note: this type is marked as 'beforefieldinit'.
		static DatatypeImplementation()
		{
			Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "DatatypeImplementation");
			DatatypeImplementation.NativeFieldInfoPtr_variety = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "variety");
			DatatypeImplementation.NativeFieldInfoPtr_restriction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "restriction");
			DatatypeImplementation.NativeFieldInfoPtr_baseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "baseType");
			DatatypeImplementation.NativeFieldInfoPtr_valueConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "valueConverter");
			DatatypeImplementation.NativeFieldInfoPtr_parentSchemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "parentSchemaType");
			DatatypeImplementation.NativeFieldInfoPtr_builtinTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "builtinTypes");
			DatatypeImplementation.NativeFieldInfoPtr_enumToTypeCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "enumToTypeCode");
			DatatypeImplementation.NativeFieldInfoPtr_anySimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "anySimpleType");
			DatatypeImplementation.NativeFieldInfoPtr_anyAtomicType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "anyAtomicType");
			DatatypeImplementation.NativeFieldInfoPtr_untypedAtomicType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "untypedAtomicType");
			DatatypeImplementation.NativeFieldInfoPtr_yearMonthDurationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "yearMonthDurationType");
			DatatypeImplementation.NativeFieldInfoPtr_dayTimeDurationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "dayTimeDurationType");
			DatatypeImplementation.NativeFieldInfoPtr_normalizedStringTypeV1Compat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "normalizedStringTypeV1Compat");
			DatatypeImplementation.NativeFieldInfoPtr_tokenTypeV1Compat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "tokenTypeV1Compat");
			DatatypeImplementation.NativeFieldInfoPtr_QnAnySimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "QnAnySimpleType");
			DatatypeImplementation.NativeFieldInfoPtr_QnAnyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "QnAnyType");
			DatatypeImplementation.NativeFieldInfoPtr_stringFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "stringFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_miscFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "miscFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_numeric2FacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "numeric2FacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_binaryFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "binaryFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_dateTimeFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "dateTimeFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_durationFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "durationFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_listFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "listFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_qnameFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "qnameFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_unionFacetsChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "unionFacetsChecker");
			DatatypeImplementation.NativeFieldInfoPtr_c_anySimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_anySimpleType");
			DatatypeImplementation.NativeFieldInfoPtr_c_anyURI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_anyURI");
			DatatypeImplementation.NativeFieldInfoPtr_c_base64Binary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_base64Binary");
			DatatypeImplementation.NativeFieldInfoPtr_c_boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_boolean");
			DatatypeImplementation.NativeFieldInfoPtr_c_byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_byte");
			DatatypeImplementation.NativeFieldInfoPtr_c_char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_char");
			DatatypeImplementation.NativeFieldInfoPtr_c_date = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_date");
			DatatypeImplementation.NativeFieldInfoPtr_c_dateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_dateTime");
			DatatypeImplementation.NativeFieldInfoPtr_c_dateTimeNoTz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_dateTimeNoTz");
			DatatypeImplementation.NativeFieldInfoPtr_c_dateTimeTz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_dateTimeTz");
			DatatypeImplementation.NativeFieldInfoPtr_c_day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_day");
			DatatypeImplementation.NativeFieldInfoPtr_c_decimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_decimal");
			DatatypeImplementation.NativeFieldInfoPtr_c_double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_double");
			DatatypeImplementation.NativeFieldInfoPtr_c_doubleXdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_doubleXdr");
			DatatypeImplementation.NativeFieldInfoPtr_c_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_duration");
			DatatypeImplementation.NativeFieldInfoPtr_c_ENTITY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_ENTITY");
			DatatypeImplementation.NativeFieldInfoPtr_c_ENTITIES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_ENTITIES");
			DatatypeImplementation.NativeFieldInfoPtr_c_ENUMERATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_ENUMERATION");
			DatatypeImplementation.NativeFieldInfoPtr_c_fixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_fixed");
			DatatypeImplementation.NativeFieldInfoPtr_c_float = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_float");
			DatatypeImplementation.NativeFieldInfoPtr_c_floatXdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_floatXdr");
			DatatypeImplementation.NativeFieldInfoPtr_c_hexBinary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_hexBinary");
			DatatypeImplementation.NativeFieldInfoPtr_c_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_ID");
			DatatypeImplementation.NativeFieldInfoPtr_c_IDREF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_IDREF");
			DatatypeImplementation.NativeFieldInfoPtr_c_IDREFS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_IDREFS");
			DatatypeImplementation.NativeFieldInfoPtr_c_int = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_int");
			DatatypeImplementation.NativeFieldInfoPtr_c_integer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_integer");
			DatatypeImplementation.NativeFieldInfoPtr_c_language = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_language");
			DatatypeImplementation.NativeFieldInfoPtr_c_long = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_long");
			DatatypeImplementation.NativeFieldInfoPtr_c_month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_month");
			DatatypeImplementation.NativeFieldInfoPtr_c_monthDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_monthDay");
			DatatypeImplementation.NativeFieldInfoPtr_c_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_Name");
			DatatypeImplementation.NativeFieldInfoPtr_c_NCName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_NCName");
			DatatypeImplementation.NativeFieldInfoPtr_c_negativeInteger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_negativeInteger");
			DatatypeImplementation.NativeFieldInfoPtr_c_NMTOKEN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_NMTOKEN");
			DatatypeImplementation.NativeFieldInfoPtr_c_NMTOKENS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_NMTOKENS");
			DatatypeImplementation.NativeFieldInfoPtr_c_nonNegativeInteger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_nonNegativeInteger");
			DatatypeImplementation.NativeFieldInfoPtr_c_nonPositiveInteger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_nonPositiveInteger");
			DatatypeImplementation.NativeFieldInfoPtr_c_normalizedString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_normalizedString");
			DatatypeImplementation.NativeFieldInfoPtr_c_NOTATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_NOTATION");
			DatatypeImplementation.NativeFieldInfoPtr_c_positiveInteger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_positiveInteger");
			DatatypeImplementation.NativeFieldInfoPtr_c_QName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_QName");
			DatatypeImplementation.NativeFieldInfoPtr_c_QNameXdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_QNameXdr");
			DatatypeImplementation.NativeFieldInfoPtr_c_short = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_short");
			DatatypeImplementation.NativeFieldInfoPtr_c_string = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_string");
			DatatypeImplementation.NativeFieldInfoPtr_c_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_time");
			DatatypeImplementation.NativeFieldInfoPtr_c_timeNoTz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_timeNoTz");
			DatatypeImplementation.NativeFieldInfoPtr_c_timeTz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_timeTz");
			DatatypeImplementation.NativeFieldInfoPtr_c_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_token");
			DatatypeImplementation.NativeFieldInfoPtr_c_unsignedByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_unsignedByte");
			DatatypeImplementation.NativeFieldInfoPtr_c_unsignedInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_unsignedInt");
			DatatypeImplementation.NativeFieldInfoPtr_c_unsignedLong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_unsignedLong");
			DatatypeImplementation.NativeFieldInfoPtr_c_unsignedShort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_unsignedShort");
			DatatypeImplementation.NativeFieldInfoPtr_c_uuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_uuid");
			DatatypeImplementation.NativeFieldInfoPtr_c_year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_year");
			DatatypeImplementation.NativeFieldInfoPtr_c_yearMonth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_yearMonth");
			DatatypeImplementation.NativeFieldInfoPtr_c_normalizedStringV1Compat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_normalizedStringV1Compat");
			DatatypeImplementation.NativeFieldInfoPtr_c_tokenV1Compat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_tokenV1Compat");
			DatatypeImplementation.NativeFieldInfoPtr_c_anyAtomicType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_anyAtomicType");
			DatatypeImplementation.NativeFieldInfoPtr_c_dayTimeDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_dayTimeDuration");
			DatatypeImplementation.NativeFieldInfoPtr_c_untypedAtomicType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_untypedAtomicType");
			DatatypeImplementation.NativeFieldInfoPtr_c_yearMonthDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_yearMonthDuration");
			DatatypeImplementation.NativeFieldInfoPtr_c_tokenizedTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_tokenizedTypes");
			DatatypeImplementation.NativeFieldInfoPtr_c_tokenizedTypesXsd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_tokenizedTypesXsd");
			DatatypeImplementation.NativeFieldInfoPtr_c_XdrTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_XdrTypes");
			DatatypeImplementation.NativeFieldInfoPtr_c_XsdTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "c_XsdTypes");
			DatatypeImplementation.NativeMethodInfoPtr_get_AnySimpleType_Internal_Static_get_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667302);
			DatatypeImplementation.NativeMethodInfoPtr_get_UntypedAtomicType_Internal_Static_get_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667303);
			DatatypeImplementation.NativeMethodInfoPtr_FromXmlTokenizedType_Internal_Static_DatatypeImplementation_XmlTokenizedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667304);
			DatatypeImplementation.NativeMethodInfoPtr_FromXmlTokenizedTypeXsd_Internal_Static_DatatypeImplementation_XmlTokenizedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667305);
			DatatypeImplementation.NativeMethodInfoPtr_FromXdrName_Internal_Static_DatatypeImplementation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667306);
			DatatypeImplementation.NativeMethodInfoPtr_FromTypeName_Private_Static_DatatypeImplementation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667307);
			DatatypeImplementation.NativeMethodInfoPtr_StartBuiltinType_Internal_Static_XmlSchemaSimpleType_XmlQualifiedName_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667308);
			DatatypeImplementation.NativeMethodInfoPtr_FinishBuiltinType_Internal_Static_Void_XmlSchemaSimpleType_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667309);
			DatatypeImplementation.NativeMethodInfoPtr_CreateBuiltinTypes_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667310);
			DatatypeImplementation.NativeMethodInfoPtr_GetSimpleTypeFromTypeCode_Internal_Static_XmlSchemaSimpleType_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667311);
			DatatypeImplementation.NativeMethodInfoPtr_GetSimpleTypeFromXsdType_Internal_Static_XmlSchemaSimpleType_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667312);
			DatatypeImplementation.NativeMethodInfoPtr_GetNormalizedStringTypeV1Compat_Internal_Static_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667313);
			DatatypeImplementation.NativeMethodInfoPtr_GetTokenTypeV1Compat_Internal_Static_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667314);
			DatatypeImplementation.NativeMethodInfoPtr_GetBuiltInTypes_Internal_Static_Il2CppReferenceArray_1_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667315);
			DatatypeImplementation.NativeMethodInfoPtr_GetPrimitiveTypeCode_Internal_Static_XmlTypeCode_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667316);
			DatatypeImplementation.NativeMethodInfoPtr_DeriveByRestriction_Internal_Virtual_XmlSchemaDatatype_XmlSchemaObjectCollection_XmlNameTable_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667317);
			DatatypeImplementation.NativeMethodInfoPtr_DeriveByList_Internal_Virtual_XmlSchemaDatatype_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667318);
			DatatypeImplementation.NativeMethodInfoPtr_DeriveByList_Internal_XmlSchemaDatatype_Int32_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667319);
			DatatypeImplementation.NativeMethodInfoPtr_DeriveByUnion_Internal_Static_DatatypeImplementation_Il2CppReferenceArray_1_XmlSchemaSimpleType_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667320);
			DatatypeImplementation.NativeMethodInfoPtr_VerifySchemaValid_Internal_Virtual_Void_XmlSchemaObjectTable_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667321);
			DatatypeImplementation.NativeMethodInfoPtr_IsDerivedFrom_Public_Virtual_Boolean_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667322);
			DatatypeImplementation.NativeMethodInfoPtr_IsEqual_Internal_Virtual_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667323);
			DatatypeImplementation.NativeMethodInfoPtr_IsComparable_Internal_Virtual_Boolean_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667324);
			DatatypeImplementation.NativeMethodInfoPtr_CreateValueConverter_Internal_Virtual_New_XmlValueConverter_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667325);
			DatatypeImplementation.NativeMethodInfoPtr_get_FacetsChecker_Internal_Virtual_get_FacetsChecker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667326);
			DatatypeImplementation.NativeMethodInfoPtr_get_ValueConverter_Internal_Virtual_get_XmlValueConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667327);
			DatatypeImplementation.NativeMethodInfoPtr_get_TokenizedType_Public_Virtual_get_XmlTokenizedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667328);
			DatatypeImplementation.NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667329);
			DatatypeImplementation.NativeMethodInfoPtr_get_Variety_Public_Virtual_get_XmlSchemaDatatypeVariety_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667330);
			DatatypeImplementation.NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667331);
			DatatypeImplementation.NativeMethodInfoPtr_get_Restriction_Internal_Virtual_get_RestrictionFacets_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667332);
			DatatypeImplementation.NativeMethodInfoPtr_get_HasLexicalFacets_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667333);
			DatatypeImplementation.NativeMethodInfoPtr_get_HasValueFacets_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667334);
			DatatypeImplementation.NativeMethodInfoPtr_get_Base_Protected_get_DatatypeImplementation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667335);
			DatatypeImplementation.NativeMethodInfoPtr_get_ListValueType_Internal_Abstract_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667336);
			DatatypeImplementation.NativeMethodInfoPtr_get_ValidRestrictionFlags_Internal_Abstract_Virtual_New_get_RestrictionFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667337);
			DatatypeImplementation.NativeMethodInfoPtr_get_BuiltInWhitespaceFacet_Internal_Virtual_get_XmlSchemaWhiteSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667338);
			DatatypeImplementation.NativeMethodInfoPtr_ParseValue_Public_Virtual_Object_String_XmlNameTable_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667339);
			DatatypeImplementation.NativeMethodInfoPtr_ParseValue_Internal_Virtual_Object_String_XmlNameTable_IXmlNamespaceResolver_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667340);
			DatatypeImplementation.NativeMethodInfoPtr_TryParseValue_Internal_Virtual_Exception_Object_XmlNameTable_IXmlNamespaceResolver_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667341);
			DatatypeImplementation.NativeMethodInfoPtr_GetTypeName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667342);
			DatatypeImplementation.NativeMethodInfoPtr_Compare_Protected_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667343);
			DatatypeImplementation.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, 100667344);
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x000A2196 File Offset: 0x000A0396
		public DatatypeImplementation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000A21A0 File Offset: 0x000A03A0
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x000A21C8 File Offset: 0x000A03C8
		public unsafe XmlSchemaDatatypeVariety variety
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_variety);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_variety)) = value;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000A21EC File Offset: 0x000A03EC
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x000A2220 File Offset: 0x000A0420
		public unsafe RestrictionFacets restriction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_restriction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RestrictionFacets>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_restriction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x000A2248 File Offset: 0x000A0448
		// (set) Token: 0x06001D4D RID: 7501 RVA: 0x000A227C File Offset: 0x000A047C
		public unsafe DatatypeImplementation baseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_baseType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_baseType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x000A22A4 File Offset: 0x000A04A4
		// (set) Token: 0x06001D4F RID: 7503 RVA: 0x000A22D8 File Offset: 0x000A04D8
		public unsafe XmlValueConverter valueConverter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_valueConverter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlValueConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_valueConverter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x000A2300 File Offset: 0x000A0500
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x000A2334 File Offset: 0x000A0534
		public unsafe XmlSchemaType parentSchemaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_parentSchemaType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.NativeFieldInfoPtr_parentSchemaType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x000A235C File Offset: 0x000A055C
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x000A2387 File Offset: 0x000A0587
		public unsafe static Hashtable builtinTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_builtinTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_builtinTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x000A239C File Offset: 0x000A059C
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x000A23C7 File Offset: 0x000A05C7
		public unsafe static Il2CppReferenceArray<XmlSchemaSimpleType> enumToTypeCode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_enumToTypeCode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSchemaSimpleType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_enumToTypeCode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x000A23DC File Offset: 0x000A05DC
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x000A2407 File Offset: 0x000A0607
		public unsafe static XmlSchemaSimpleType anySimpleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_anySimpleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_anySimpleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000A241C File Offset: 0x000A061C
		// (set) Token: 0x06001D59 RID: 7513 RVA: 0x000A2447 File Offset: 0x000A0647
		public unsafe static XmlSchemaSimpleType anyAtomicType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_anyAtomicType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_anyAtomicType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x000A245C File Offset: 0x000A065C
		// (set) Token: 0x06001D5B RID: 7515 RVA: 0x000A2487 File Offset: 0x000A0687
		public unsafe static XmlSchemaSimpleType untypedAtomicType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_untypedAtomicType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_untypedAtomicType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000A249C File Offset: 0x000A069C
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x000A24C7 File Offset: 0x000A06C7
		public unsafe static XmlSchemaSimpleType yearMonthDurationType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_yearMonthDurationType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_yearMonthDurationType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000A24DC File Offset: 0x000A06DC
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x000A2507 File Offset: 0x000A0707
		public unsafe static XmlSchemaSimpleType dayTimeDurationType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_dayTimeDurationType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_dayTimeDurationType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000A251C File Offset: 0x000A071C
		// (set) Token: 0x06001D61 RID: 7521 RVA: 0x000A2547 File Offset: 0x000A0747
		public unsafe static XmlSchemaSimpleType normalizedStringTypeV1Compat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_normalizedStringTypeV1Compat, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_normalizedStringTypeV1Compat, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x000A255C File Offset: 0x000A075C
		// (set) Token: 0x06001D63 RID: 7523 RVA: 0x000A2587 File Offset: 0x000A0787
		public unsafe static XmlSchemaSimpleType tokenTypeV1Compat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_tokenTypeV1Compat, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_tokenTypeV1Compat, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000A259C File Offset: 0x000A079C
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x000A25C7 File Offset: 0x000A07C7
		public unsafe static XmlQualifiedName QnAnySimpleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_QnAnySimpleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_QnAnySimpleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x000A25DC File Offset: 0x000A07DC
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x000A2607 File Offset: 0x000A0807
		public unsafe static XmlQualifiedName QnAnyType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_QnAnyType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_QnAnyType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x000A261C File Offset: 0x000A081C
		// (set) Token: 0x06001D69 RID: 7529 RVA: 0x000A2647 File Offset: 0x000A0847
		public unsafe static FacetsChecker stringFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_stringFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_stringFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x000A265C File Offset: 0x000A085C
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x000A2687 File Offset: 0x000A0887
		public unsafe static FacetsChecker miscFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_miscFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_miscFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x000A269C File Offset: 0x000A089C
		// (set) Token: 0x06001D6D RID: 7533 RVA: 0x000A26C7 File Offset: 0x000A08C7
		public unsafe static FacetsChecker numeric2FacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_numeric2FacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_numeric2FacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x000A26DC File Offset: 0x000A08DC
		// (set) Token: 0x06001D6F RID: 7535 RVA: 0x000A2707 File Offset: 0x000A0907
		public unsafe static FacetsChecker binaryFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_binaryFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_binaryFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001D70 RID: 7536 RVA: 0x000A271C File Offset: 0x000A091C
		// (set) Token: 0x06001D71 RID: 7537 RVA: 0x000A2747 File Offset: 0x000A0947
		public unsafe static FacetsChecker dateTimeFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_dateTimeFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_dateTimeFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x000A275C File Offset: 0x000A095C
		// (set) Token: 0x06001D73 RID: 7539 RVA: 0x000A2787 File Offset: 0x000A0987
		public unsafe static FacetsChecker durationFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_durationFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_durationFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x000A279C File Offset: 0x000A099C
		// (set) Token: 0x06001D75 RID: 7541 RVA: 0x000A27C7 File Offset: 0x000A09C7
		public unsafe static FacetsChecker listFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_listFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_listFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x000A27DC File Offset: 0x000A09DC
		// (set) Token: 0x06001D77 RID: 7543 RVA: 0x000A2807 File Offset: 0x000A0A07
		public unsafe static FacetsChecker qnameFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_qnameFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_qnameFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x000A281C File Offset: 0x000A0A1C
		// (set) Token: 0x06001D79 RID: 7545 RVA: 0x000A2847 File Offset: 0x000A0A47
		public unsafe static FacetsChecker unionFacetsChecker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_unionFacetsChecker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FacetsChecker>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_unionFacetsChecker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000A285C File Offset: 0x000A0A5C
		// (set) Token: 0x06001D7B RID: 7547 RVA: 0x000A2887 File Offset: 0x000A0A87
		public unsafe static DatatypeImplementation c_anySimpleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_anySimpleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_anySimpleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x000A289C File Offset: 0x000A0A9C
		// (set) Token: 0x06001D7D RID: 7549 RVA: 0x000A28C7 File Offset: 0x000A0AC7
		public unsafe static DatatypeImplementation c_anyURI
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_anyURI, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_anyURI, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x000A28DC File Offset: 0x000A0ADC
		// (set) Token: 0x06001D7F RID: 7551 RVA: 0x000A2907 File Offset: 0x000A0B07
		public unsafe static DatatypeImplementation c_base64Binary
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_base64Binary, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_base64Binary, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001D80 RID: 7552 RVA: 0x000A291C File Offset: 0x000A0B1C
		// (set) Token: 0x06001D81 RID: 7553 RVA: 0x000A2947 File Offset: 0x000A0B47
		public unsafe static DatatypeImplementation c_boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000A295C File Offset: 0x000A0B5C
		// (set) Token: 0x06001D83 RID: 7555 RVA: 0x000A2987 File Offset: 0x000A0B87
		public unsafe static DatatypeImplementation c_byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x000A299C File Offset: 0x000A0B9C
		// (set) Token: 0x06001D85 RID: 7557 RVA: 0x000A29C7 File Offset: 0x000A0BC7
		public unsafe static DatatypeImplementation c_char
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_char, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_char, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x000A29DC File Offset: 0x000A0BDC
		// (set) Token: 0x06001D87 RID: 7559 RVA: 0x000A2A07 File Offset: 0x000A0C07
		public unsafe static DatatypeImplementation c_date
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_date, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_date, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001D88 RID: 7560 RVA: 0x000A2A1C File Offset: 0x000A0C1C
		// (set) Token: 0x06001D89 RID: 7561 RVA: 0x000A2A47 File Offset: 0x000A0C47
		public unsafe static DatatypeImplementation c_dateTime
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_dateTime, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_dateTime, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001D8A RID: 7562 RVA: 0x000A2A5C File Offset: 0x000A0C5C
		// (set) Token: 0x06001D8B RID: 7563 RVA: 0x000A2A87 File Offset: 0x000A0C87
		public unsafe static DatatypeImplementation c_dateTimeNoTz
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_dateTimeNoTz, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_dateTimeNoTz, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x000A2A9C File Offset: 0x000A0C9C
		// (set) Token: 0x06001D8D RID: 7565 RVA: 0x000A2AC7 File Offset: 0x000A0CC7
		public unsafe static DatatypeImplementation c_dateTimeTz
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_dateTimeTz, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_dateTimeTz, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06001D8E RID: 7566 RVA: 0x000A2ADC File Offset: 0x000A0CDC
		// (set) Token: 0x06001D8F RID: 7567 RVA: 0x000A2B07 File Offset: 0x000A0D07
		public unsafe static DatatypeImplementation c_day
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_day, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_day, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06001D90 RID: 7568 RVA: 0x000A2B1C File Offset: 0x000A0D1C
		// (set) Token: 0x06001D91 RID: 7569 RVA: 0x000A2B47 File Offset: 0x000A0D47
		public unsafe static DatatypeImplementation c_decimal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_decimal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_decimal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x000A2B5C File Offset: 0x000A0D5C
		// (set) Token: 0x06001D93 RID: 7571 RVA: 0x000A2B87 File Offset: 0x000A0D87
		public unsafe static DatatypeImplementation c_double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x000A2B9C File Offset: 0x000A0D9C
		// (set) Token: 0x06001D95 RID: 7573 RVA: 0x000A2BC7 File Offset: 0x000A0DC7
		public unsafe static DatatypeImplementation c_doubleXdr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_doubleXdr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_doubleXdr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001D96 RID: 7574 RVA: 0x000A2BDC File Offset: 0x000A0DDC
		// (set) Token: 0x06001D97 RID: 7575 RVA: 0x000A2C07 File Offset: 0x000A0E07
		public unsafe static DatatypeImplementation c_duration
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_duration, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_duration, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x000A2C1C File Offset: 0x000A0E1C
		// (set) Token: 0x06001D99 RID: 7577 RVA: 0x000A2C47 File Offset: 0x000A0E47
		public unsafe static DatatypeImplementation c_ENTITY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_ENTITY, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_ENTITY, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001D9A RID: 7578 RVA: 0x000A2C5C File Offset: 0x000A0E5C
		// (set) Token: 0x06001D9B RID: 7579 RVA: 0x000A2C87 File Offset: 0x000A0E87
		public unsafe static DatatypeImplementation c_ENTITIES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_ENTITIES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_ENTITIES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001D9C RID: 7580 RVA: 0x000A2C9C File Offset: 0x000A0E9C
		// (set) Token: 0x06001D9D RID: 7581 RVA: 0x000A2CC7 File Offset: 0x000A0EC7
		public unsafe static DatatypeImplementation c_ENUMERATION
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_ENUMERATION, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_ENUMERATION, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001D9E RID: 7582 RVA: 0x000A2CDC File Offset: 0x000A0EDC
		// (set) Token: 0x06001D9F RID: 7583 RVA: 0x000A2D07 File Offset: 0x000A0F07
		public unsafe static DatatypeImplementation c_fixed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_fixed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_fixed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x000A2D1C File Offset: 0x000A0F1C
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x000A2D47 File Offset: 0x000A0F47
		public unsafe static DatatypeImplementation c_float
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_float, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_float, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x000A2D5C File Offset: 0x000A0F5C
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x000A2D87 File Offset: 0x000A0F87
		public unsafe static DatatypeImplementation c_floatXdr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_floatXdr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_floatXdr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x000A2D9C File Offset: 0x000A0F9C
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x000A2DC7 File Offset: 0x000A0FC7
		public unsafe static DatatypeImplementation c_hexBinary
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_hexBinary, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_hexBinary, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x000A2DDC File Offset: 0x000A0FDC
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x000A2E07 File Offset: 0x000A1007
		public unsafe static DatatypeImplementation c_ID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_ID, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_ID, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x000A2E1C File Offset: 0x000A101C
		// (set) Token: 0x06001DA9 RID: 7593 RVA: 0x000A2E47 File Offset: 0x000A1047
		public unsafe static DatatypeImplementation c_IDREF
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_IDREF, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_IDREF, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x000A2E5C File Offset: 0x000A105C
		// (set) Token: 0x06001DAB RID: 7595 RVA: 0x000A2E87 File Offset: 0x000A1087
		public unsafe static DatatypeImplementation c_IDREFS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_IDREFS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_IDREFS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x000A2E9C File Offset: 0x000A109C
		// (set) Token: 0x06001DAD RID: 7597 RVA: 0x000A2EC7 File Offset: 0x000A10C7
		public unsafe static DatatypeImplementation c_int
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_int, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_int, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x000A2EDC File Offset: 0x000A10DC
		// (set) Token: 0x06001DAF RID: 7599 RVA: 0x000A2F07 File Offset: 0x000A1107
		public unsafe static DatatypeImplementation c_integer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_integer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_integer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x000A2F1C File Offset: 0x000A111C
		// (set) Token: 0x06001DB1 RID: 7601 RVA: 0x000A2F47 File Offset: 0x000A1147
		public unsafe static DatatypeImplementation c_language
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_language, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_language, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x000A2F5C File Offset: 0x000A115C
		// (set) Token: 0x06001DB3 RID: 7603 RVA: 0x000A2F87 File Offset: 0x000A1187
		public unsafe static DatatypeImplementation c_long
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_long, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_long, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x000A2F9C File Offset: 0x000A119C
		// (set) Token: 0x06001DB5 RID: 7605 RVA: 0x000A2FC7 File Offset: 0x000A11C7
		public unsafe static DatatypeImplementation c_month
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_month, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_month, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x000A2FDC File Offset: 0x000A11DC
		// (set) Token: 0x06001DB7 RID: 7607 RVA: 0x000A3007 File Offset: 0x000A1207
		public unsafe static DatatypeImplementation c_monthDay
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_monthDay, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_monthDay, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x000A301C File Offset: 0x000A121C
		// (set) Token: 0x06001DB9 RID: 7609 RVA: 0x000A3047 File Offset: 0x000A1247
		public unsafe static DatatypeImplementation c_Name
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_Name, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_Name, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x000A305C File Offset: 0x000A125C
		// (set) Token: 0x06001DBB RID: 7611 RVA: 0x000A3087 File Offset: 0x000A1287
		public unsafe static DatatypeImplementation c_NCName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_NCName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_NCName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x000A309C File Offset: 0x000A129C
		// (set) Token: 0x06001DBD RID: 7613 RVA: 0x000A30C7 File Offset: 0x000A12C7
		public unsafe static DatatypeImplementation c_negativeInteger
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_negativeInteger, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_negativeInteger, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x000A30DC File Offset: 0x000A12DC
		// (set) Token: 0x06001DBF RID: 7615 RVA: 0x000A3107 File Offset: 0x000A1307
		public unsafe static DatatypeImplementation c_NMTOKEN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_NMTOKEN, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_NMTOKEN, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x000A311C File Offset: 0x000A131C
		// (set) Token: 0x06001DC1 RID: 7617 RVA: 0x000A3147 File Offset: 0x000A1347
		public unsafe static DatatypeImplementation c_NMTOKENS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_NMTOKENS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_NMTOKENS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x000A315C File Offset: 0x000A135C
		// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x000A3187 File Offset: 0x000A1387
		public unsafe static DatatypeImplementation c_nonNegativeInteger
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_nonNegativeInteger, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_nonNegativeInteger, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x000A319C File Offset: 0x000A139C
		// (set) Token: 0x06001DC5 RID: 7621 RVA: 0x000A31C7 File Offset: 0x000A13C7
		public unsafe static DatatypeImplementation c_nonPositiveInteger
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_nonPositiveInteger, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_nonPositiveInteger, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x000A31DC File Offset: 0x000A13DC
		// (set) Token: 0x06001DC7 RID: 7623 RVA: 0x000A3207 File Offset: 0x000A1407
		public unsafe static DatatypeImplementation c_normalizedString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_normalizedString, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_normalizedString, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x000A321C File Offset: 0x000A141C
		// (set) Token: 0x06001DC9 RID: 7625 RVA: 0x000A3247 File Offset: 0x000A1447
		public unsafe static DatatypeImplementation c_NOTATION
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_NOTATION, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_NOTATION, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x000A325C File Offset: 0x000A145C
		// (set) Token: 0x06001DCB RID: 7627 RVA: 0x000A3287 File Offset: 0x000A1487
		public unsafe static DatatypeImplementation c_positiveInteger
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_positiveInteger, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_positiveInteger, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x000A329C File Offset: 0x000A149C
		// (set) Token: 0x06001DCD RID: 7629 RVA: 0x000A32C7 File Offset: 0x000A14C7
		public unsafe static DatatypeImplementation c_QName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_QName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_QName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x000A32DC File Offset: 0x000A14DC
		// (set) Token: 0x06001DCF RID: 7631 RVA: 0x000A3307 File Offset: 0x000A1507
		public unsafe static DatatypeImplementation c_QNameXdr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_QNameXdr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_QNameXdr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x000A331C File Offset: 0x000A151C
		// (set) Token: 0x06001DD1 RID: 7633 RVA: 0x000A3347 File Offset: 0x000A1547
		public unsafe static DatatypeImplementation c_short
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_short, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_short, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x000A335C File Offset: 0x000A155C
		// (set) Token: 0x06001DD3 RID: 7635 RVA: 0x000A3387 File Offset: 0x000A1587
		public unsafe static DatatypeImplementation c_string
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_string, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_string, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x000A339C File Offset: 0x000A159C
		// (set) Token: 0x06001DD5 RID: 7637 RVA: 0x000A33C7 File Offset: 0x000A15C7
		public unsafe static DatatypeImplementation c_time
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_time, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_time, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x000A33DC File Offset: 0x000A15DC
		// (set) Token: 0x06001DD7 RID: 7639 RVA: 0x000A3407 File Offset: 0x000A1607
		public unsafe static DatatypeImplementation c_timeNoTz
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_timeNoTz, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_timeNoTz, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x000A341C File Offset: 0x000A161C
		// (set) Token: 0x06001DD9 RID: 7641 RVA: 0x000A3447 File Offset: 0x000A1647
		public unsafe static DatatypeImplementation c_timeTz
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_timeTz, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_timeTz, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x000A345C File Offset: 0x000A165C
		// (set) Token: 0x06001DDB RID: 7643 RVA: 0x000A3487 File Offset: 0x000A1687
		public unsafe static DatatypeImplementation c_token
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_token, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_token, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x000A349C File Offset: 0x000A169C
		// (set) Token: 0x06001DDD RID: 7645 RVA: 0x000A34C7 File Offset: 0x000A16C7
		public unsafe static DatatypeImplementation c_unsignedByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x000A34DC File Offset: 0x000A16DC
		// (set) Token: 0x06001DDF RID: 7647 RVA: 0x000A3507 File Offset: 0x000A1707
		public unsafe static DatatypeImplementation c_unsignedInt
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedInt, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedInt, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x000A351C File Offset: 0x000A171C
		// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x000A3547 File Offset: 0x000A1747
		public unsafe static DatatypeImplementation c_unsignedLong
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedLong, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedLong, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x000A355C File Offset: 0x000A175C
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x000A3587 File Offset: 0x000A1787
		public unsafe static DatatypeImplementation c_unsignedShort
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedShort, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_unsignedShort, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x000A359C File Offset: 0x000A179C
		// (set) Token: 0x06001DE5 RID: 7653 RVA: 0x000A35C7 File Offset: 0x000A17C7
		public unsafe static DatatypeImplementation c_uuid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_uuid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_uuid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06001DE6 RID: 7654 RVA: 0x000A35DC File Offset: 0x000A17DC
		// (set) Token: 0x06001DE7 RID: 7655 RVA: 0x000A3607 File Offset: 0x000A1807
		public unsafe static DatatypeImplementation c_year
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_year, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_year, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06001DE8 RID: 7656 RVA: 0x000A361C File Offset: 0x000A181C
		// (set) Token: 0x06001DE9 RID: 7657 RVA: 0x000A3647 File Offset: 0x000A1847
		public unsafe static DatatypeImplementation c_yearMonth
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_yearMonth, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_yearMonth, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x000A365C File Offset: 0x000A185C
		// (set) Token: 0x06001DEB RID: 7659 RVA: 0x000A3687 File Offset: 0x000A1887
		public unsafe static DatatypeImplementation c_normalizedStringV1Compat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_normalizedStringV1Compat, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_normalizedStringV1Compat, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x000A369C File Offset: 0x000A189C
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x000A36C7 File Offset: 0x000A18C7
		public unsafe static DatatypeImplementation c_tokenV1Compat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_tokenV1Compat, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_tokenV1Compat, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x000A36DC File Offset: 0x000A18DC
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x000A3707 File Offset: 0x000A1907
		public unsafe static DatatypeImplementation c_anyAtomicType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_anyAtomicType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_anyAtomicType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x000A371C File Offset: 0x000A191C
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x000A3747 File Offset: 0x000A1947
		public unsafe static DatatypeImplementation c_dayTimeDuration
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_dayTimeDuration, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_dayTimeDuration, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x000A375C File Offset: 0x000A195C
		// (set) Token: 0x06001DF3 RID: 7667 RVA: 0x000A3787 File Offset: 0x000A1987
		public unsafe static DatatypeImplementation c_untypedAtomicType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_untypedAtomicType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_untypedAtomicType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x000A379C File Offset: 0x000A199C
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x000A37C7 File Offset: 0x000A19C7
		public unsafe static DatatypeImplementation c_yearMonthDuration
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_yearMonthDuration, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_yearMonthDuration, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x000A37DC File Offset: 0x000A19DC
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x000A3807 File Offset: 0x000A1A07
		public unsafe static Il2CppReferenceArray<DatatypeImplementation> c_tokenizedTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_tokenizedTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DatatypeImplementation>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_tokenizedTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x000A381C File Offset: 0x000A1A1C
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x000A3847 File Offset: 0x000A1A47
		public unsafe static Il2CppReferenceArray<DatatypeImplementation> c_tokenizedTypesXsd
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_tokenizedTypesXsd, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DatatypeImplementation>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_tokenizedTypesXsd, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x000A385C File Offset: 0x000A1A5C
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x000A3887 File Offset: 0x000A1A87
		public unsafe static Il2CppReferenceArray<DatatypeImplementation.SchemaDatatypeMap> c_XdrTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_XdrTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DatatypeImplementation.SchemaDatatypeMap>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_XdrTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x000A389C File Offset: 0x000A1A9C
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x000A38C7 File Offset: 0x000A1AC7
		public unsafe static Il2CppReferenceArray<DatatypeImplementation.SchemaDatatypeMap> c_XsdTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DatatypeImplementation.NativeFieldInfoPtr_c_XsdTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DatatypeImplementation.SchemaDatatypeMap>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DatatypeImplementation.NativeFieldInfoPtr_c_XsdTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400174E RID: 5966
		private static readonly IntPtr NativeFieldInfoPtr_variety;

		// Token: 0x0400174F RID: 5967
		private static readonly IntPtr NativeFieldInfoPtr_restriction;

		// Token: 0x04001750 RID: 5968
		private static readonly IntPtr NativeFieldInfoPtr_baseType;

		// Token: 0x04001751 RID: 5969
		private static readonly IntPtr NativeFieldInfoPtr_valueConverter;

		// Token: 0x04001752 RID: 5970
		private static readonly IntPtr NativeFieldInfoPtr_parentSchemaType;

		// Token: 0x04001753 RID: 5971
		private static readonly IntPtr NativeFieldInfoPtr_builtinTypes;

		// Token: 0x04001754 RID: 5972
		private static readonly IntPtr NativeFieldInfoPtr_enumToTypeCode;

		// Token: 0x04001755 RID: 5973
		private static readonly IntPtr NativeFieldInfoPtr_anySimpleType;

		// Token: 0x04001756 RID: 5974
		private static readonly IntPtr NativeFieldInfoPtr_anyAtomicType;

		// Token: 0x04001757 RID: 5975
		private static readonly IntPtr NativeFieldInfoPtr_untypedAtomicType;

		// Token: 0x04001758 RID: 5976
		private static readonly IntPtr NativeFieldInfoPtr_yearMonthDurationType;

		// Token: 0x04001759 RID: 5977
		private static readonly IntPtr NativeFieldInfoPtr_dayTimeDurationType;

		// Token: 0x0400175A RID: 5978
		private static readonly IntPtr NativeFieldInfoPtr_normalizedStringTypeV1Compat;

		// Token: 0x0400175B RID: 5979
		private static readonly IntPtr NativeFieldInfoPtr_tokenTypeV1Compat;

		// Token: 0x0400175C RID: 5980
		private static readonly IntPtr NativeFieldInfoPtr_QnAnySimpleType;

		// Token: 0x0400175D RID: 5981
		private static readonly IntPtr NativeFieldInfoPtr_QnAnyType;

		// Token: 0x0400175E RID: 5982
		private static readonly IntPtr NativeFieldInfoPtr_stringFacetsChecker;

		// Token: 0x0400175F RID: 5983
		private static readonly IntPtr NativeFieldInfoPtr_miscFacetsChecker;

		// Token: 0x04001760 RID: 5984
		private static readonly IntPtr NativeFieldInfoPtr_numeric2FacetsChecker;

		// Token: 0x04001761 RID: 5985
		private static readonly IntPtr NativeFieldInfoPtr_binaryFacetsChecker;

		// Token: 0x04001762 RID: 5986
		private static readonly IntPtr NativeFieldInfoPtr_dateTimeFacetsChecker;

		// Token: 0x04001763 RID: 5987
		private static readonly IntPtr NativeFieldInfoPtr_durationFacetsChecker;

		// Token: 0x04001764 RID: 5988
		private static readonly IntPtr NativeFieldInfoPtr_listFacetsChecker;

		// Token: 0x04001765 RID: 5989
		private static readonly IntPtr NativeFieldInfoPtr_qnameFacetsChecker;

		// Token: 0x04001766 RID: 5990
		private static readonly IntPtr NativeFieldInfoPtr_unionFacetsChecker;

		// Token: 0x04001767 RID: 5991
		private static readonly IntPtr NativeFieldInfoPtr_c_anySimpleType;

		// Token: 0x04001768 RID: 5992
		private static readonly IntPtr NativeFieldInfoPtr_c_anyURI;

		// Token: 0x04001769 RID: 5993
		private static readonly IntPtr NativeFieldInfoPtr_c_base64Binary;

		// Token: 0x0400176A RID: 5994
		private static readonly IntPtr NativeFieldInfoPtr_c_boolean;

		// Token: 0x0400176B RID: 5995
		private static readonly IntPtr NativeFieldInfoPtr_c_byte;

		// Token: 0x0400176C RID: 5996
		private static readonly IntPtr NativeFieldInfoPtr_c_char;

		// Token: 0x0400176D RID: 5997
		private static readonly IntPtr NativeFieldInfoPtr_c_date;

		// Token: 0x0400176E RID: 5998
		private static readonly IntPtr NativeFieldInfoPtr_c_dateTime;

		// Token: 0x0400176F RID: 5999
		private static readonly IntPtr NativeFieldInfoPtr_c_dateTimeNoTz;

		// Token: 0x04001770 RID: 6000
		private static readonly IntPtr NativeFieldInfoPtr_c_dateTimeTz;

		// Token: 0x04001771 RID: 6001
		private static readonly IntPtr NativeFieldInfoPtr_c_day;

		// Token: 0x04001772 RID: 6002
		private static readonly IntPtr NativeFieldInfoPtr_c_decimal;

		// Token: 0x04001773 RID: 6003
		private static readonly IntPtr NativeFieldInfoPtr_c_double;

		// Token: 0x04001774 RID: 6004
		private static readonly IntPtr NativeFieldInfoPtr_c_doubleXdr;

		// Token: 0x04001775 RID: 6005
		private static readonly IntPtr NativeFieldInfoPtr_c_duration;

		// Token: 0x04001776 RID: 6006
		private static readonly IntPtr NativeFieldInfoPtr_c_ENTITY;

		// Token: 0x04001777 RID: 6007
		private static readonly IntPtr NativeFieldInfoPtr_c_ENTITIES;

		// Token: 0x04001778 RID: 6008
		private static readonly IntPtr NativeFieldInfoPtr_c_ENUMERATION;

		// Token: 0x04001779 RID: 6009
		private static readonly IntPtr NativeFieldInfoPtr_c_fixed;

		// Token: 0x0400177A RID: 6010
		private static readonly IntPtr NativeFieldInfoPtr_c_float;

		// Token: 0x0400177B RID: 6011
		private static readonly IntPtr NativeFieldInfoPtr_c_floatXdr;

		// Token: 0x0400177C RID: 6012
		private static readonly IntPtr NativeFieldInfoPtr_c_hexBinary;

		// Token: 0x0400177D RID: 6013
		private static readonly IntPtr NativeFieldInfoPtr_c_ID;

		// Token: 0x0400177E RID: 6014
		private static readonly IntPtr NativeFieldInfoPtr_c_IDREF;

		// Token: 0x0400177F RID: 6015
		private static readonly IntPtr NativeFieldInfoPtr_c_IDREFS;

		// Token: 0x04001780 RID: 6016
		private static readonly IntPtr NativeFieldInfoPtr_c_int;

		// Token: 0x04001781 RID: 6017
		private static readonly IntPtr NativeFieldInfoPtr_c_integer;

		// Token: 0x04001782 RID: 6018
		private static readonly IntPtr NativeFieldInfoPtr_c_language;

		// Token: 0x04001783 RID: 6019
		private static readonly IntPtr NativeFieldInfoPtr_c_long;

		// Token: 0x04001784 RID: 6020
		private static readonly IntPtr NativeFieldInfoPtr_c_month;

		// Token: 0x04001785 RID: 6021
		private static readonly IntPtr NativeFieldInfoPtr_c_monthDay;

		// Token: 0x04001786 RID: 6022
		private static readonly IntPtr NativeFieldInfoPtr_c_Name;

		// Token: 0x04001787 RID: 6023
		private static readonly IntPtr NativeFieldInfoPtr_c_NCName;

		// Token: 0x04001788 RID: 6024
		private static readonly IntPtr NativeFieldInfoPtr_c_negativeInteger;

		// Token: 0x04001789 RID: 6025
		private static readonly IntPtr NativeFieldInfoPtr_c_NMTOKEN;

		// Token: 0x0400178A RID: 6026
		private static readonly IntPtr NativeFieldInfoPtr_c_NMTOKENS;

		// Token: 0x0400178B RID: 6027
		private static readonly IntPtr NativeFieldInfoPtr_c_nonNegativeInteger;

		// Token: 0x0400178C RID: 6028
		private static readonly IntPtr NativeFieldInfoPtr_c_nonPositiveInteger;

		// Token: 0x0400178D RID: 6029
		private static readonly IntPtr NativeFieldInfoPtr_c_normalizedString;

		// Token: 0x0400178E RID: 6030
		private static readonly IntPtr NativeFieldInfoPtr_c_NOTATION;

		// Token: 0x0400178F RID: 6031
		private static readonly IntPtr NativeFieldInfoPtr_c_positiveInteger;

		// Token: 0x04001790 RID: 6032
		private static readonly IntPtr NativeFieldInfoPtr_c_QName;

		// Token: 0x04001791 RID: 6033
		private static readonly IntPtr NativeFieldInfoPtr_c_QNameXdr;

		// Token: 0x04001792 RID: 6034
		private static readonly IntPtr NativeFieldInfoPtr_c_short;

		// Token: 0x04001793 RID: 6035
		private static readonly IntPtr NativeFieldInfoPtr_c_string;

		// Token: 0x04001794 RID: 6036
		private static readonly IntPtr NativeFieldInfoPtr_c_time;

		// Token: 0x04001795 RID: 6037
		private static readonly IntPtr NativeFieldInfoPtr_c_timeNoTz;

		// Token: 0x04001796 RID: 6038
		private static readonly IntPtr NativeFieldInfoPtr_c_timeTz;

		// Token: 0x04001797 RID: 6039
		private static readonly IntPtr NativeFieldInfoPtr_c_token;

		// Token: 0x04001798 RID: 6040
		private static readonly IntPtr NativeFieldInfoPtr_c_unsignedByte;

		// Token: 0x04001799 RID: 6041
		private static readonly IntPtr NativeFieldInfoPtr_c_unsignedInt;

		// Token: 0x0400179A RID: 6042
		private static readonly IntPtr NativeFieldInfoPtr_c_unsignedLong;

		// Token: 0x0400179B RID: 6043
		private static readonly IntPtr NativeFieldInfoPtr_c_unsignedShort;

		// Token: 0x0400179C RID: 6044
		private static readonly IntPtr NativeFieldInfoPtr_c_uuid;

		// Token: 0x0400179D RID: 6045
		private static readonly IntPtr NativeFieldInfoPtr_c_year;

		// Token: 0x0400179E RID: 6046
		private static readonly IntPtr NativeFieldInfoPtr_c_yearMonth;

		// Token: 0x0400179F RID: 6047
		private static readonly IntPtr NativeFieldInfoPtr_c_normalizedStringV1Compat;

		// Token: 0x040017A0 RID: 6048
		private static readonly IntPtr NativeFieldInfoPtr_c_tokenV1Compat;

		// Token: 0x040017A1 RID: 6049
		private static readonly IntPtr NativeFieldInfoPtr_c_anyAtomicType;

		// Token: 0x040017A2 RID: 6050
		private static readonly IntPtr NativeFieldInfoPtr_c_dayTimeDuration;

		// Token: 0x040017A3 RID: 6051
		private static readonly IntPtr NativeFieldInfoPtr_c_untypedAtomicType;

		// Token: 0x040017A4 RID: 6052
		private static readonly IntPtr NativeFieldInfoPtr_c_yearMonthDuration;

		// Token: 0x040017A5 RID: 6053
		private static readonly IntPtr NativeFieldInfoPtr_c_tokenizedTypes;

		// Token: 0x040017A6 RID: 6054
		private static readonly IntPtr NativeFieldInfoPtr_c_tokenizedTypesXsd;

		// Token: 0x040017A7 RID: 6055
		private static readonly IntPtr NativeFieldInfoPtr_c_XdrTypes;

		// Token: 0x040017A8 RID: 6056
		private static readonly IntPtr NativeFieldInfoPtr_c_XsdTypes;

		// Token: 0x040017A9 RID: 6057
		private static readonly IntPtr NativeMethodInfoPtr_get_AnySimpleType_Internal_Static_get_XmlSchemaSimpleType_0;

		// Token: 0x040017AA RID: 6058
		private static readonly IntPtr NativeMethodInfoPtr_get_UntypedAtomicType_Internal_Static_get_XmlSchemaSimpleType_0;

		// Token: 0x040017AB RID: 6059
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlTokenizedType_Internal_Static_DatatypeImplementation_XmlTokenizedType_0;

		// Token: 0x040017AC RID: 6060
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlTokenizedTypeXsd_Internal_Static_DatatypeImplementation_XmlTokenizedType_0;

		// Token: 0x040017AD RID: 6061
		private static readonly IntPtr NativeMethodInfoPtr_FromXdrName_Internal_Static_DatatypeImplementation_String_0;

		// Token: 0x040017AE RID: 6062
		private static readonly IntPtr NativeMethodInfoPtr_FromTypeName_Private_Static_DatatypeImplementation_String_0;

		// Token: 0x040017AF RID: 6063
		private static readonly IntPtr NativeMethodInfoPtr_StartBuiltinType_Internal_Static_XmlSchemaSimpleType_XmlQualifiedName_XmlSchemaDatatype_0;

		// Token: 0x040017B0 RID: 6064
		private static readonly IntPtr NativeMethodInfoPtr_FinishBuiltinType_Internal_Static_Void_XmlSchemaSimpleType_XmlSchemaSimpleType_0;

		// Token: 0x040017B1 RID: 6065
		private static readonly IntPtr NativeMethodInfoPtr_CreateBuiltinTypes_Internal_Static_Void_0;

		// Token: 0x040017B2 RID: 6066
		private static readonly IntPtr NativeMethodInfoPtr_GetSimpleTypeFromTypeCode_Internal_Static_XmlSchemaSimpleType_XmlTypeCode_0;

		// Token: 0x040017B3 RID: 6067
		private static readonly IntPtr NativeMethodInfoPtr_GetSimpleTypeFromXsdType_Internal_Static_XmlSchemaSimpleType_XmlQualifiedName_0;

		// Token: 0x040017B4 RID: 6068
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalizedStringTypeV1Compat_Internal_Static_XmlSchemaSimpleType_0;

		// Token: 0x040017B5 RID: 6069
		private static readonly IntPtr NativeMethodInfoPtr_GetTokenTypeV1Compat_Internal_Static_XmlSchemaSimpleType_0;

		// Token: 0x040017B6 RID: 6070
		private static readonly IntPtr NativeMethodInfoPtr_GetBuiltInTypes_Internal_Static_Il2CppReferenceArray_1_XmlSchemaSimpleType_0;

		// Token: 0x040017B7 RID: 6071
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimitiveTypeCode_Internal_Static_XmlTypeCode_XmlTypeCode_0;

		// Token: 0x040017B8 RID: 6072
		private static readonly IntPtr NativeMethodInfoPtr_DeriveByRestriction_Internal_Virtual_XmlSchemaDatatype_XmlSchemaObjectCollection_XmlNameTable_XmlSchemaType_0;

		// Token: 0x040017B9 RID: 6073
		private static readonly IntPtr NativeMethodInfoPtr_DeriveByList_Internal_Virtual_XmlSchemaDatatype_XmlSchemaType_0;

		// Token: 0x040017BA RID: 6074
		private static readonly IntPtr NativeMethodInfoPtr_DeriveByList_Internal_XmlSchemaDatatype_Int32_XmlSchemaType_0;

		// Token: 0x040017BB RID: 6075
		private static readonly IntPtr NativeMethodInfoPtr_DeriveByUnion_Internal_Static_DatatypeImplementation_Il2CppReferenceArray_1_XmlSchemaSimpleType_XmlSchemaType_0;

		// Token: 0x040017BC RID: 6076
		private static readonly IntPtr NativeMethodInfoPtr_VerifySchemaValid_Internal_Virtual_Void_XmlSchemaObjectTable_XmlSchemaObject_0;

		// Token: 0x040017BD RID: 6077
		private static readonly IntPtr NativeMethodInfoPtr_IsDerivedFrom_Public_Virtual_Boolean_XmlSchemaDatatype_0;

		// Token: 0x040017BE RID: 6078
		private static readonly IntPtr NativeMethodInfoPtr_IsEqual_Internal_Virtual_Boolean_Object_Object_0;

		// Token: 0x040017BF RID: 6079
		private static readonly IntPtr NativeMethodInfoPtr_IsComparable_Internal_Virtual_Boolean_XmlSchemaDatatype_0;

		// Token: 0x040017C0 RID: 6080
		private static readonly IntPtr NativeMethodInfoPtr_CreateValueConverter_Internal_Virtual_New_XmlValueConverter_XmlSchemaType_0;

		// Token: 0x040017C1 RID: 6081
		private static readonly IntPtr NativeMethodInfoPtr_get_FacetsChecker_Internal_Virtual_get_FacetsChecker_0;

		// Token: 0x040017C2 RID: 6082
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueConverter_Internal_Virtual_get_XmlValueConverter_0;

		// Token: 0x040017C3 RID: 6083
		private static readonly IntPtr NativeMethodInfoPtr_get_TokenizedType_Public_Virtual_get_XmlTokenizedType_0;

		// Token: 0x040017C4 RID: 6084
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueType_Public_Virtual_get_Type_0;

		// Token: 0x040017C5 RID: 6085
		private static readonly IntPtr NativeMethodInfoPtr_get_Variety_Public_Virtual_get_XmlSchemaDatatypeVariety_0;

		// Token: 0x040017C6 RID: 6086
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeCode_Public_Virtual_get_XmlTypeCode_0;

		// Token: 0x040017C7 RID: 6087
		private static readonly IntPtr NativeMethodInfoPtr_get_Restriction_Internal_Virtual_get_RestrictionFacets_0;

		// Token: 0x040017C8 RID: 6088
		private static readonly IntPtr NativeMethodInfoPtr_get_HasLexicalFacets_Internal_Virtual_get_Boolean_0;

		// Token: 0x040017C9 RID: 6089
		private static readonly IntPtr NativeMethodInfoPtr_get_HasValueFacets_Internal_Virtual_get_Boolean_0;

		// Token: 0x040017CA RID: 6090
		private static readonly IntPtr NativeMethodInfoPtr_get_Base_Protected_get_DatatypeImplementation_0;

		// Token: 0x040017CB RID: 6091
		private static readonly IntPtr NativeMethodInfoPtr_get_ListValueType_Internal_Abstract_Virtual_New_get_Type_0;

		// Token: 0x040017CC RID: 6092
		private static readonly IntPtr NativeMethodInfoPtr_get_ValidRestrictionFlags_Internal_Abstract_Virtual_New_get_RestrictionFlags_0;

		// Token: 0x040017CD RID: 6093
		private static readonly IntPtr NativeMethodInfoPtr_get_BuiltInWhitespaceFacet_Internal_Virtual_get_XmlSchemaWhiteSpace_0;

		// Token: 0x040017CE RID: 6094
		private static readonly IntPtr NativeMethodInfoPtr_ParseValue_Public_Virtual_Object_String_XmlNameTable_IXmlNamespaceResolver_0;

		// Token: 0x040017CF RID: 6095
		private static readonly IntPtr NativeMethodInfoPtr_ParseValue_Internal_Virtual_Object_String_XmlNameTable_IXmlNamespaceResolver_Boolean_0;

		// Token: 0x040017D0 RID: 6096
		private static readonly IntPtr NativeMethodInfoPtr_TryParseValue_Internal_Virtual_Exception_Object_XmlNameTable_IXmlNamespaceResolver_byref_Object_0;

		// Token: 0x040017D1 RID: 6097
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeName_Internal_String_0;

		// Token: 0x040017D2 RID: 6098
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Protected_Int32_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040017D3 RID: 6099
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200017C RID: 380
		public class SchemaDatatypeMap : Object
		{
			// Token: 0x06001DFE RID: 7678 RVA: 0x000A38DC File Offset: 0x000A1ADC
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SchemaDatatypeMap(string name, DatatypeImplementation type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr__ctor_Internal_Void_String_DatatypeImplementation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001DFF RID: 7679 RVA: 0x000A3958 File Offset: 0x000A1B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524844, XrefRangeEnd = 524847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SchemaDatatypeMap(string name, DatatypeImplementation type, int parentIndex)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr__ctor_Internal_Void_String_DatatypeImplementation_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E00 RID: 7680 RVA: 0x000A39E8 File Offset: 0x000A1BE8
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 524847, RefRangeEnd = 524889, XrefRangeStart = 524847, XrefRangeEnd = 524847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static explicit operator DatatypeImplementation(DatatypeImplementation.SchemaDatatypeMap sdm)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sdm);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_op_Explicit_Public_Static_DatatypeImplementation_SchemaDatatypeMap_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr3) : null;
				}
			}

			// Token: 0x170009D2 RID: 2514
			// (get) Token: 0x06001E01 RID: 7681 RVA: 0x000A3A48 File Offset: 0x000A1C48
			public unsafe string Name
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170009D3 RID: 2515
			// (get) Token: 0x06001E02 RID: 7682 RVA: 0x000A3A94 File Offset: 0x000A1C94
			public unsafe int ParentIndex
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_get_ParentIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001E03 RID: 7683 RVA: 0x000A3AE4 File Offset: 0x000A1CE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524889, XrefRangeEnd = 524893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int CompareTo(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001E04 RID: 7684 RVA: 0x000A3B4C File Offset: 0x000A1D4C
			// Note: this type is marked as 'beforefieldinit'.
			static SchemaDatatypeMap()
			{
				Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DatatypeImplementation>.NativeClassPtr, "SchemaDatatypeMap");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr);
				DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, "name");
				DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, "type");
				DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_parentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, "parentIndex");
				DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr__ctor_Internal_Void_String_DatatypeImplementation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, 100667345);
				DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr__ctor_Internal_Void_String_DatatypeImplementation_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, 100667346);
				DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_op_Explicit_Public_Static_DatatypeImplementation_SchemaDatatypeMap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, 100667347);
				DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, 100667348);
				DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_get_ParentIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, 100667349);
				DatatypeImplementation.SchemaDatatypeMap.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DatatypeImplementation.SchemaDatatypeMap>.NativeClassPtr, 100667350);
			}

			// Token: 0x06001E05 RID: 7685 RVA: 0x000021EC File Offset: 0x000003EC
			public SchemaDatatypeMap(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170009CF RID: 2511
			// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000A3C2C File Offset: 0x000A1E2C
			// (set) Token: 0x06001E07 RID: 7687 RVA: 0x000A3C55 File Offset: 0x000A1E55
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170009D0 RID: 2512
			// (get) Token: 0x06001E08 RID: 7688 RVA: 0x000A3C7C File Offset: 0x000A1E7C
			// (set) Token: 0x06001E09 RID: 7689 RVA: 0x000A3CB0 File Offset: 0x000A1EB0
			public unsafe DatatypeImplementation type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DatatypeImplementation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009D1 RID: 2513
			// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000A3CD8 File Offset: 0x000A1ED8
			// (set) Token: 0x06001E0B RID: 7691 RVA: 0x000A3D00 File Offset: 0x000A1F00
			public unsafe int parentIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_parentIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DatatypeImplementation.SchemaDatatypeMap.NativeFieldInfoPtr_parentIndex)) = value;
				}
			}

			// Token: 0x040017D4 RID: 6100
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040017D5 RID: 6101
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040017D6 RID: 6102
			private static readonly IntPtr NativeFieldInfoPtr_parentIndex;

			// Token: 0x040017D7 RID: 6103
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_DatatypeImplementation_0;

			// Token: 0x040017D8 RID: 6104
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_DatatypeImplementation_Int32_0;

			// Token: 0x040017D9 RID: 6105
			private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_DatatypeImplementation_SchemaDatatypeMap_0;

			// Token: 0x040017DA RID: 6106
			private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

			// Token: 0x040017DB RID: 6107
			private static readonly IntPtr NativeMethodInfoPtr_get_ParentIndex_Public_get_Int32_0;

			// Token: 0x040017DC RID: 6108
			private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;
		}
	}
}
