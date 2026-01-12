using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001DD RID: 477
	public sealed class SchemaElementDecl : SchemaDeclBase
	{
		// Token: 0x06002327 RID: 8999 RVA: 0x000C0A8C File Offset: 0x000BEC8C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 536201, RefRangeEnd = 536206, XrefRangeStart = 536180, XrefRangeEnd = 536201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000C0AD8 File Offset: 0x000BECD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 536233, RefRangeEnd = 536236, XrefRangeStart = 536206, XrefRangeEnd = 536233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl(XmlSchemaDatatype dtype)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtype);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000C0B3C File Offset: 0x000BED3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 536258, RefRangeEnd = 536261, XrefRangeStart = 536236, XrefRangeEnd = 536258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl(XmlQualifiedName name, string prefix)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr__ctor_Internal_Void_XmlQualifiedName_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000C0BB8 File Offset: 0x000BEDB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536273, RefRangeEnd = 536274, XrefRangeStart = 536261, XrefRangeEnd = 536273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SchemaElementDecl CreateAnyTypeElementDecl()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_CreateAnyTypeElementDecl_Internal_Static_SchemaElementDecl_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr3) : null;
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x0600232B RID: 9003 RVA: 0x000C0C00 File Offset: 0x000BEE00
		public unsafe bool System.Xml.IDtdAttributeListInfo.HasNonCDataAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_get_HasNonCDataAttributes_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000C0C50 File Offset: 0x000BEE50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536274, XrefRangeEnd = 536281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDtdAttributeInfo System_Xml_IDtdAttributeListInfo_LookupAttribute(string prefix, string localName)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_LookupAttribute_Private_Virtual_Final_New_IDtdAttributeInfo_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdAttributeInfo>(intPtr3) : null;
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000C0CD8 File Offset: 0x000BEED8
		[CallerCount(0)]
		public unsafe IEnumerable<IDtdDefaultAttributeInfo> System_Xml_IDtdAttributeListInfo_LookupDefaultAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_LookupDefaultAttributes_Private_Virtual_Final_New_IEnumerable_1_IDtdDefaultAttributeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IDtdDefaultAttributeInfo>>(intPtr3) : null;
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x0600232E RID: 9006 RVA: 0x000C0D30 File Offset: 0x000BEF30
		// (set) Token: 0x0600232F RID: 9007 RVA: 0x000C0D80 File Offset: 0x000BEF80
		public unsafe bool IsIdDeclared
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_IsIdDeclared_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_IsIdDeclared_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x000C0DD4 File Offset: 0x000BEFD4
		// (set) Token: 0x06002331 RID: 9009 RVA: 0x000C0E24 File Offset: 0x000BF024
		public unsafe bool HasNonCDataAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_HasNonCDataAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_HasNonCDataAttribute_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000C0E78 File Offset: 0x000BF078
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 536284, RefRangeEnd = 536295, XrefRangeStart = 536281, XrefRangeEnd = 536284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaElementDecl Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_Clone_Internal_SchemaElementDecl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr3) : null;
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06002333 RID: 9011 RVA: 0x000C0ED0 File Offset: 0x000BF0D0
		// (set) Token: 0x06002334 RID: 9012 RVA: 0x000C0F20 File Offset: 0x000BF120
		public unsafe bool IsAbstract
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_IsAbstract_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_IsAbstract_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06002335 RID: 9013 RVA: 0x000C0F74 File Offset: 0x000BF174
		// (set) Token: 0x06002336 RID: 9014 RVA: 0x000C0FC4 File Offset: 0x000BF1C4
		public unsafe bool IsNillable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_IsNillable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_IsNillable_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x000C1018 File Offset: 0x000BF218
		// (set) Token: 0x06002338 RID: 9016 RVA: 0x000C1068 File Offset: 0x000BF268
		public unsafe XmlSchemaDerivationMethod Block
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_Block_Internal_get_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_Block_Internal_set_Void_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x000C10BC File Offset: 0x000BF2BC
		// (set) Token: 0x0600233A RID: 9018 RVA: 0x000C110C File Offset: 0x000BF30C
		public unsafe bool IsNotationDeclared
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_IsNotationDeclared_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_IsNotationDeclared_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x000C1160 File Offset: 0x000BF360
		public unsafe bool HasDefaultAttribute
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 536307, RefRangeEnd = 536310, XrefRangeStart = 536307, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_HasDefaultAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x000C11B0 File Offset: 0x000BF3B0
		public unsafe bool HasRequiredAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_HasRequiredAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x0600233D RID: 9021 RVA: 0x000C1200 File Offset: 0x000BF400
		// (set) Token: 0x0600233E RID: 9022 RVA: 0x000C1258 File Offset: 0x000BF458
		public unsafe ContentValidator ContentValidator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_ContentValidator_Internal_get_ContentValidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_ContentValidator_Internal_set_Void_ContentValidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x0600233F RID: 9023 RVA: 0x000C12B4 File Offset: 0x000BF4B4
		// (set) Token: 0x06002340 RID: 9024 RVA: 0x000C130C File Offset: 0x000BF50C
		public unsafe XmlSchemaAnyAttribute AnyAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_AnyAttribute_Internal_get_XmlSchemaAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_AnyAttribute_Internal_set_Void_XmlSchemaAnyAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x000C1368 File Offset: 0x000BF568
		// (set) Token: 0x06002342 RID: 9026 RVA: 0x000C13C0 File Offset: 0x000BF5C0
		public unsafe Il2CppReferenceArray<CompiledIdentityConstraint> Constraints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_Constraints_Internal_get_Il2CppReferenceArray_1_CompiledIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CompiledIdentityConstraint>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_Constraints_Internal_set_Void_Il2CppReferenceArray_1_CompiledIdentityConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x000C141C File Offset: 0x000BF61C
		// (set) Token: 0x06002344 RID: 9028 RVA: 0x000C1474 File Offset: 0x000BF674
		public unsafe XmlSchemaElement SchemaElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_SchemaElement_Internal_get_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_set_SchemaElement_Internal_set_Void_XmlSchemaElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x000C14D0 File Offset: 0x000BF6D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 536323, RefRangeEnd = 536327, XrefRangeStart = 536310, XrefRangeEnd = 536323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAttDef(SchemaAttDef attdef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attdef);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_AddAttDef_Internal_Void_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x000C152C File Offset: 0x000BF72C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 536330, RefRangeEnd = 536334, XrefRangeStart = 536327, XrefRangeEnd = 536330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaAttDef GetAttDef(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_GetAttDef_Internal_SchemaAttDef_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr3) : null;
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x000C159C File Offset: 0x000BF79C
		public unsafe IList<IDtdDefaultAttributeInfo> DefaultAttDefs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_DefaultAttDefs_Internal_get_IList_1_IDtdDefaultAttributeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<IDtdDefaultAttributeInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x000C15F4 File Offset: 0x000BF7F4
		public unsafe Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_AttDefs_Internal_get_Dictionary_2_XmlQualifiedName_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaAttDef>>(intPtr3) : null;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x000C164C File Offset: 0x000BF84C
		public unsafe Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_get_ProhibitedAttributes_Internal_get_Dictionary_2_XmlQualifiedName_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, XmlQualifiedName>>(intPtr3) : null;
			}
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000C16A4 File Offset: 0x000BF8A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 536351, RefRangeEnd = 536354, XrefRangeStart = 536334, XrefRangeEnd = 536351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAttributes(Hashtable presence, bool standalone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(presence);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standalone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaElementDecl.NativeMethodInfoPtr_CheckAttributes_Internal_Void_Hashtable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x000C1710 File Offset: 0x000BF910
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaElementDecl()
		{
			Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SchemaElementDecl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr);
			SchemaElementDecl.NativeFieldInfoPtr_attdefs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "attdefs");
			SchemaElementDecl.NativeFieldInfoPtr_defaultAttdefs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "defaultAttdefs");
			SchemaElementDecl.NativeFieldInfoPtr_isIdDeclared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "isIdDeclared");
			SchemaElementDecl.NativeFieldInfoPtr_hasNonCDataAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "hasNonCDataAttribute");
			SchemaElementDecl.NativeFieldInfoPtr_isAbstract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "isAbstract");
			SchemaElementDecl.NativeFieldInfoPtr_isNillable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "isNillable");
			SchemaElementDecl.NativeFieldInfoPtr_hasRequiredAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "hasRequiredAttribute");
			SchemaElementDecl.NativeFieldInfoPtr_isNotationDeclared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "isNotationDeclared");
			SchemaElementDecl.NativeFieldInfoPtr_prohibitedAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "prohibitedAttributes");
			SchemaElementDecl.NativeFieldInfoPtr_contentValidator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "contentValidator");
			SchemaElementDecl.NativeFieldInfoPtr_anyAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "anyAttribute");
			SchemaElementDecl.NativeFieldInfoPtr_block = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "block");
			SchemaElementDecl.NativeFieldInfoPtr_constraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "constraints");
			SchemaElementDecl.NativeFieldInfoPtr_schemaElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "schemaElement");
			SchemaElementDecl.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, "Empty");
			SchemaElementDecl.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668111);
			SchemaElementDecl.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668112);
			SchemaElementDecl.NativeMethodInfoPtr__ctor_Internal_Void_XmlQualifiedName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668113);
			SchemaElementDecl.NativeMethodInfoPtr_CreateAnyTypeElementDecl_Internal_Static_SchemaElementDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668114);
			SchemaElementDecl.NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_get_HasNonCDataAttributes_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668115);
			SchemaElementDecl.NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_LookupAttribute_Private_Virtual_Final_New_IDtdAttributeInfo_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668116);
			SchemaElementDecl.NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_LookupDefaultAttributes_Private_Virtual_Final_New_IEnumerable_1_IDtdDefaultAttributeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668117);
			SchemaElementDecl.NativeMethodInfoPtr_get_IsIdDeclared_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668118);
			SchemaElementDecl.NativeMethodInfoPtr_set_IsIdDeclared_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668119);
			SchemaElementDecl.NativeMethodInfoPtr_get_HasNonCDataAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668120);
			SchemaElementDecl.NativeMethodInfoPtr_set_HasNonCDataAttribute_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668121);
			SchemaElementDecl.NativeMethodInfoPtr_Clone_Internal_SchemaElementDecl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668122);
			SchemaElementDecl.NativeMethodInfoPtr_get_IsAbstract_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668123);
			SchemaElementDecl.NativeMethodInfoPtr_set_IsAbstract_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668124);
			SchemaElementDecl.NativeMethodInfoPtr_get_IsNillable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668125);
			SchemaElementDecl.NativeMethodInfoPtr_set_IsNillable_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668126);
			SchemaElementDecl.NativeMethodInfoPtr_get_Block_Internal_get_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668127);
			SchemaElementDecl.NativeMethodInfoPtr_set_Block_Internal_set_Void_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668128);
			SchemaElementDecl.NativeMethodInfoPtr_get_IsNotationDeclared_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668129);
			SchemaElementDecl.NativeMethodInfoPtr_set_IsNotationDeclared_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668130);
			SchemaElementDecl.NativeMethodInfoPtr_get_HasDefaultAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668131);
			SchemaElementDecl.NativeMethodInfoPtr_get_HasRequiredAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668132);
			SchemaElementDecl.NativeMethodInfoPtr_get_ContentValidator_Internal_get_ContentValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668133);
			SchemaElementDecl.NativeMethodInfoPtr_set_ContentValidator_Internal_set_Void_ContentValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668134);
			SchemaElementDecl.NativeMethodInfoPtr_get_AnyAttribute_Internal_get_XmlSchemaAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668135);
			SchemaElementDecl.NativeMethodInfoPtr_set_AnyAttribute_Internal_set_Void_XmlSchemaAnyAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668136);
			SchemaElementDecl.NativeMethodInfoPtr_get_Constraints_Internal_get_Il2CppReferenceArray_1_CompiledIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668137);
			SchemaElementDecl.NativeMethodInfoPtr_set_Constraints_Internal_set_Void_Il2CppReferenceArray_1_CompiledIdentityConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668138);
			SchemaElementDecl.NativeMethodInfoPtr_get_SchemaElement_Internal_get_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668139);
			SchemaElementDecl.NativeMethodInfoPtr_set_SchemaElement_Internal_set_Void_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668140);
			SchemaElementDecl.NativeMethodInfoPtr_AddAttDef_Internal_Void_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668141);
			SchemaElementDecl.NativeMethodInfoPtr_GetAttDef_Internal_SchemaAttDef_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668142);
			SchemaElementDecl.NativeMethodInfoPtr_get_DefaultAttDefs_Internal_get_IList_1_IDtdDefaultAttributeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668143);
			SchemaElementDecl.NativeMethodInfoPtr_get_AttDefs_Internal_get_Dictionary_2_XmlQualifiedName_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668144);
			SchemaElementDecl.NativeMethodInfoPtr_get_ProhibitedAttributes_Internal_get_Dictionary_2_XmlQualifiedName_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668145);
			SchemaElementDecl.NativeMethodInfoPtr_CheckAttributes_Internal_Void_Hashtable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaElementDecl>.NativeClassPtr, 100668146);
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x000BBA84 File Offset: 0x000B9C84
		public SchemaElementDecl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x000C1B3C File Offset: 0x000BFD3C
		// (set) Token: 0x0600234E RID: 9038 RVA: 0x000C1B70 File Offset: 0x000BFD70
		public unsafe Dictionary<XmlQualifiedName, SchemaAttDef> attdefs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_attdefs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, SchemaAttDef>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_attdefs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x0600234F RID: 9039 RVA: 0x000C1B98 File Offset: 0x000BFD98
		// (set) Token: 0x06002350 RID: 9040 RVA: 0x000C1BCC File Offset: 0x000BFDCC
		public unsafe List<IDtdDefaultAttributeInfo> defaultAttdefs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_defaultAttdefs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IDtdDefaultAttributeInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_defaultAttdefs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002351 RID: 9041 RVA: 0x000C1BF4 File Offset: 0x000BFDF4
		// (set) Token: 0x06002352 RID: 9042 RVA: 0x000C1C1C File Offset: 0x000BFE1C
		public unsafe bool isIdDeclared
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isIdDeclared);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isIdDeclared)) = value;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002353 RID: 9043 RVA: 0x000C1C40 File Offset: 0x000BFE40
		// (set) Token: 0x06002354 RID: 9044 RVA: 0x000C1C68 File Offset: 0x000BFE68
		public unsafe bool hasNonCDataAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_hasNonCDataAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_hasNonCDataAttribute)) = value;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002355 RID: 9045 RVA: 0x000C1C8C File Offset: 0x000BFE8C
		// (set) Token: 0x06002356 RID: 9046 RVA: 0x000C1CB4 File Offset: 0x000BFEB4
		public unsafe bool isAbstract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isAbstract);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isAbstract)) = value;
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002357 RID: 9047 RVA: 0x000C1CD8 File Offset: 0x000BFED8
		// (set) Token: 0x06002358 RID: 9048 RVA: 0x000C1D00 File Offset: 0x000BFF00
		public unsafe bool isNillable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isNillable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isNillable)) = value;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x000C1D24 File Offset: 0x000BFF24
		// (set) Token: 0x0600235A RID: 9050 RVA: 0x000C1D4C File Offset: 0x000BFF4C
		public unsafe bool hasRequiredAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_hasRequiredAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_hasRequiredAttribute)) = value;
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x000C1D70 File Offset: 0x000BFF70
		// (set) Token: 0x0600235C RID: 9052 RVA: 0x000C1D98 File Offset: 0x000BFF98
		public unsafe bool isNotationDeclared
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isNotationDeclared);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_isNotationDeclared)) = value;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600235D RID: 9053 RVA: 0x000C1DBC File Offset: 0x000BFFBC
		// (set) Token: 0x0600235E RID: 9054 RVA: 0x000C1DF0 File Offset: 0x000BFFF0
		public unsafe Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_prohibitedAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<XmlQualifiedName, XmlQualifiedName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_prohibitedAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x000C1E18 File Offset: 0x000C0018
		// (set) Token: 0x06002360 RID: 9056 RVA: 0x000C1E4C File Offset: 0x000C004C
		public unsafe ContentValidator contentValidator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_contentValidator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContentValidator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_contentValidator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x000C1E74 File Offset: 0x000C0074
		// (set) Token: 0x06002362 RID: 9058 RVA: 0x000C1EA8 File Offset: 0x000C00A8
		public unsafe XmlSchemaAnyAttribute anyAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_anyAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaAnyAttribute>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_anyAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06002363 RID: 9059 RVA: 0x000C1ED0 File Offset: 0x000C00D0
		// (set) Token: 0x06002364 RID: 9060 RVA: 0x000C1EF8 File Offset: 0x000C00F8
		public unsafe XmlSchemaDerivationMethod block
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_block);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_block)) = value;
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06002365 RID: 9061 RVA: 0x000C1F1C File Offset: 0x000C011C
		// (set) Token: 0x06002366 RID: 9062 RVA: 0x000C1F50 File Offset: 0x000C0150
		public unsafe Il2CppReferenceArray<CompiledIdentityConstraint> constraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_constraints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CompiledIdentityConstraint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_constraints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x000C1F78 File Offset: 0x000C0178
		// (set) Token: 0x06002368 RID: 9064 RVA: 0x000C1FAC File Offset: 0x000C01AC
		public unsafe XmlSchemaElement schemaElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_schemaElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaElementDecl.NativeFieldInfoPtr_schemaElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x000C1FD4 File Offset: 0x000C01D4
		// (set) Token: 0x0600236A RID: 9066 RVA: 0x000C1FFF File Offset: 0x000C01FF
		public unsafe static SchemaElementDecl Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SchemaElementDecl.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SchemaElementDecl.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B95 RID: 7061
		private static readonly IntPtr NativeFieldInfoPtr_attdefs;

		// Token: 0x04001B96 RID: 7062
		private static readonly IntPtr NativeFieldInfoPtr_defaultAttdefs;

		// Token: 0x04001B97 RID: 7063
		private static readonly IntPtr NativeFieldInfoPtr_isIdDeclared;

		// Token: 0x04001B98 RID: 7064
		private static readonly IntPtr NativeFieldInfoPtr_hasNonCDataAttribute;

		// Token: 0x04001B99 RID: 7065
		private static readonly IntPtr NativeFieldInfoPtr_isAbstract;

		// Token: 0x04001B9A RID: 7066
		private static readonly IntPtr NativeFieldInfoPtr_isNillable;

		// Token: 0x04001B9B RID: 7067
		private static readonly IntPtr NativeFieldInfoPtr_hasRequiredAttribute;

		// Token: 0x04001B9C RID: 7068
		private static readonly IntPtr NativeFieldInfoPtr_isNotationDeclared;

		// Token: 0x04001B9D RID: 7069
		private static readonly IntPtr NativeFieldInfoPtr_prohibitedAttributes;

		// Token: 0x04001B9E RID: 7070
		private static readonly IntPtr NativeFieldInfoPtr_contentValidator;

		// Token: 0x04001B9F RID: 7071
		private static readonly IntPtr NativeFieldInfoPtr_anyAttribute;

		// Token: 0x04001BA0 RID: 7072
		private static readonly IntPtr NativeFieldInfoPtr_block;

		// Token: 0x04001BA1 RID: 7073
		private static readonly IntPtr NativeFieldInfoPtr_constraints;

		// Token: 0x04001BA2 RID: 7074
		private static readonly IntPtr NativeFieldInfoPtr_schemaElement;

		// Token: 0x04001BA3 RID: 7075
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x04001BA4 RID: 7076
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04001BA5 RID: 7077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaDatatype_0;

		// Token: 0x04001BA6 RID: 7078
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlQualifiedName_String_0;

		// Token: 0x04001BA7 RID: 7079
		private static readonly IntPtr NativeMethodInfoPtr_CreateAnyTypeElementDecl_Internal_Static_SchemaElementDecl_0;

		// Token: 0x04001BA8 RID: 7080
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_get_HasNonCDataAttributes_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001BA9 RID: 7081
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_LookupAttribute_Private_Virtual_Final_New_IDtdAttributeInfo_String_String_0;

		// Token: 0x04001BAA RID: 7082
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdAttributeListInfo_LookupDefaultAttributes_Private_Virtual_Final_New_IEnumerable_1_IDtdDefaultAttributeInfo_0;

		// Token: 0x04001BAB RID: 7083
		private static readonly IntPtr NativeMethodInfoPtr_get_IsIdDeclared_Internal_get_Boolean_0;

		// Token: 0x04001BAC RID: 7084
		private static readonly IntPtr NativeMethodInfoPtr_set_IsIdDeclared_Internal_set_Void_Boolean_0;

		// Token: 0x04001BAD RID: 7085
		private static readonly IntPtr NativeMethodInfoPtr_get_HasNonCDataAttribute_Internal_get_Boolean_0;

		// Token: 0x04001BAE RID: 7086
		private static readonly IntPtr NativeMethodInfoPtr_set_HasNonCDataAttribute_Internal_set_Void_Boolean_0;

		// Token: 0x04001BAF RID: 7087
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_SchemaElementDecl_0;

		// Token: 0x04001BB0 RID: 7088
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAbstract_Internal_get_Boolean_0;

		// Token: 0x04001BB1 RID: 7089
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAbstract_Internal_set_Void_Boolean_0;

		// Token: 0x04001BB2 RID: 7090
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNillable_Internal_get_Boolean_0;

		// Token: 0x04001BB3 RID: 7091
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNillable_Internal_set_Void_Boolean_0;

		// Token: 0x04001BB4 RID: 7092
		private static readonly IntPtr NativeMethodInfoPtr_get_Block_Internal_get_XmlSchemaDerivationMethod_0;

		// Token: 0x04001BB5 RID: 7093
		private static readonly IntPtr NativeMethodInfoPtr_set_Block_Internal_set_Void_XmlSchemaDerivationMethod_0;

		// Token: 0x04001BB6 RID: 7094
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNotationDeclared_Internal_get_Boolean_0;

		// Token: 0x04001BB7 RID: 7095
		private static readonly IntPtr NativeMethodInfoPtr_set_IsNotationDeclared_Internal_set_Void_Boolean_0;

		// Token: 0x04001BB8 RID: 7096
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDefaultAttribute_Internal_get_Boolean_0;

		// Token: 0x04001BB9 RID: 7097
		private static readonly IntPtr NativeMethodInfoPtr_get_HasRequiredAttribute_Internal_get_Boolean_0;

		// Token: 0x04001BBA RID: 7098
		private static readonly IntPtr NativeMethodInfoPtr_get_ContentValidator_Internal_get_ContentValidator_0;

		// Token: 0x04001BBB RID: 7099
		private static readonly IntPtr NativeMethodInfoPtr_set_ContentValidator_Internal_set_Void_ContentValidator_0;

		// Token: 0x04001BBC RID: 7100
		private static readonly IntPtr NativeMethodInfoPtr_get_AnyAttribute_Internal_get_XmlSchemaAnyAttribute_0;

		// Token: 0x04001BBD RID: 7101
		private static readonly IntPtr NativeMethodInfoPtr_set_AnyAttribute_Internal_set_Void_XmlSchemaAnyAttribute_0;

		// Token: 0x04001BBE RID: 7102
		private static readonly IntPtr NativeMethodInfoPtr_get_Constraints_Internal_get_Il2CppReferenceArray_1_CompiledIdentityConstraint_0;

		// Token: 0x04001BBF RID: 7103
		private static readonly IntPtr NativeMethodInfoPtr_set_Constraints_Internal_set_Void_Il2CppReferenceArray_1_CompiledIdentityConstraint_0;

		// Token: 0x04001BC0 RID: 7104
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaElement_Internal_get_XmlSchemaElement_0;

		// Token: 0x04001BC1 RID: 7105
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaElement_Internal_set_Void_XmlSchemaElement_0;

		// Token: 0x04001BC2 RID: 7106
		private static readonly IntPtr NativeMethodInfoPtr_AddAttDef_Internal_Void_SchemaAttDef_0;

		// Token: 0x04001BC3 RID: 7107
		private static readonly IntPtr NativeMethodInfoPtr_GetAttDef_Internal_SchemaAttDef_XmlQualifiedName_0;

		// Token: 0x04001BC4 RID: 7108
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultAttDefs_Internal_get_IList_1_IDtdDefaultAttributeInfo_0;

		// Token: 0x04001BC5 RID: 7109
		private static readonly IntPtr NativeMethodInfoPtr_get_AttDefs_Internal_get_Dictionary_2_XmlQualifiedName_SchemaAttDef_0;

		// Token: 0x04001BC6 RID: 7110
		private static readonly IntPtr NativeMethodInfoPtr_get_ProhibitedAttributes_Internal_get_Dictionary_2_XmlQualifiedName_XmlQualifiedName_0;

		// Token: 0x04001BC7 RID: 7111
		private static readonly IntPtr NativeMethodInfoPtr_CheckAttributes_Internal_Void_Hashtable_Boolean_0;
	}
}
