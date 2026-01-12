using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001DB RID: 475
	public class SchemaDeclBase : Object
	{
		// Token: 0x060022F4 RID: 8948 RVA: 0x000BFA70 File Offset: 0x000BDC70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 536114, RefRangeEnd = 536117, XrefRangeStart = 536106, XrefRangeEnd = 536114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaDeclBase(XmlQualifiedName name, string prefix)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr__ctor_Protected_Void_XmlQualifiedName_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x000BFAEC File Offset: 0x000BDCEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536123, RefRangeEnd = 536124, XrefRangeStart = 536117, XrefRangeEnd = 536123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaDeclBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x060022F6 RID: 8950 RVA: 0x000BFB38 File Offset: 0x000BDD38
		// (set) Token: 0x060022F7 RID: 8951 RVA: 0x000BFB90 File Offset: 0x000BDD90
		public unsafe XmlQualifiedName Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_Name_Internal_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_Name_Internal_set_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x000BFBEC File Offset: 0x000BDDEC
		// (set) Token: 0x060022F9 RID: 8953 RVA: 0x000BFC38 File Offset: 0x000BDE38
		public unsafe string Prefix
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536126, RefRangeEnd = 536138, XrefRangeStart = 536124, XrefRangeEnd = 536126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_Prefix_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_Prefix_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x000BFC94 File Offset: 0x000BDE94
		// (set) Token: 0x060022FB RID: 8955 RVA: 0x000BFCE4 File Offset: 0x000BDEE4
		public unsafe bool IsDeclaredInExternal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_IsDeclaredInExternal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_IsDeclaredInExternal_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x000BFD38 File Offset: 0x000BDF38
		// (set) Token: 0x060022FD RID: 8957 RVA: 0x000BFD88 File Offset: 0x000BDF88
		public unsafe SchemaDeclBase.Use Presence
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_Presence_Internal_get_Use_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_Presence_Internal_set_Void_Use_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x000BFDDC File Offset: 0x000BDFDC
		// (set) Token: 0x060022FF RID: 8959 RVA: 0x000BFE2C File Offset: 0x000BE02C
		public unsafe long MaxLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_MaxLength_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_MaxLength_Internal_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002300 RID: 8960 RVA: 0x000BFE80 File Offset: 0x000BE080
		// (set) Token: 0x06002301 RID: 8961 RVA: 0x000BFED0 File Offset: 0x000BE0D0
		public unsafe long MinLength
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_MinLength_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_MinLength_Internal_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x000BFF24 File Offset: 0x000BE124
		// (set) Token: 0x06002303 RID: 8963 RVA: 0x000BFF7C File Offset: 0x000BE17C
		public unsafe XmlSchemaType SchemaType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_SchemaType_Internal_get_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_SchemaType_Internal_set_Void_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002304 RID: 8964 RVA: 0x000BFFD8 File Offset: 0x000BE1D8
		// (set) Token: 0x06002305 RID: 8965 RVA: 0x000C0030 File Offset: 0x000BE230
		public unsafe XmlSchemaDatatype Datatype
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_Datatype_Internal_get_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_Datatype_Internal_set_Void_XmlSchemaDatatype_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000C008C File Offset: 0x000BE28C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 536149, RefRangeEnd = 536151, XrefRangeStart = 536138, XrefRangeEnd = 536149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_AddValue_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002307 RID: 8967 RVA: 0x000C00E8 File Offset: 0x000BE2E8
		// (set) Token: 0x06002308 RID: 8968 RVA: 0x000C0140 File Offset: 0x000BE340
		public unsafe List<string> Values
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_Values_Internal_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_Values_Internal_set_Void_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06002309 RID: 8969 RVA: 0x000C019C File Offset: 0x000BE39C
		// (set) Token: 0x0600230A RID: 8970 RVA: 0x000C01E8 File Offset: 0x000BE3E8
		public unsafe string DefaultValueRaw
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 536153, RefRangeEnd = 536169, XrefRangeStart = 536151, XrefRangeEnd = 536153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_DefaultValueRaw_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_DefaultValueRaw_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x0600230B RID: 8971 RVA: 0x000C0244 File Offset: 0x000BE444
		// (set) Token: 0x0600230C RID: 8972 RVA: 0x000C029C File Offset: 0x000BE49C
		public unsafe Object DefaultValueTyped
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_get_DefaultValueTyped_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_set_DefaultValueTyped_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x000C02F8 File Offset: 0x000BE4F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 536170, RefRangeEnd = 536174, XrefRangeStart = 536169, XrefRangeEnd = 536170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckEnumeration(Object pVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pVal);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_CheckEnumeration_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x000C0360 File Offset: 0x000BE560
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 536174, RefRangeEnd = 536180, XrefRangeStart = 536174, XrefRangeEnd = 536174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckValue(Object pVal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pVal);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaDeclBase.NativeMethodInfoPtr_CheckValue_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x000C03C8 File Offset: 0x000BE5C8
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaDeclBase()
		{
			Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SchemaDeclBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr);
			SchemaDeclBase.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "name");
			SchemaDeclBase.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "prefix");
			SchemaDeclBase.NativeFieldInfoPtr_isDeclaredInExternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "isDeclaredInExternal");
			SchemaDeclBase.NativeFieldInfoPtr_presence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "presence");
			SchemaDeclBase.NativeFieldInfoPtr_schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "schemaType");
			SchemaDeclBase.NativeFieldInfoPtr_datatype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "datatype");
			SchemaDeclBase.NativeFieldInfoPtr_defaultValueRaw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "defaultValueRaw");
			SchemaDeclBase.NativeFieldInfoPtr_defaultValueTyped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "defaultValueTyped");
			SchemaDeclBase.NativeFieldInfoPtr_maxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "maxLength");
			SchemaDeclBase.NativeFieldInfoPtr_minLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "minLength");
			SchemaDeclBase.NativeFieldInfoPtr_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, "values");
			SchemaDeclBase.NativeMethodInfoPtr__ctor_Protected_Void_XmlQualifiedName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668084);
			SchemaDeclBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668085);
			SchemaDeclBase.NativeMethodInfoPtr_get_Name_Internal_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668086);
			SchemaDeclBase.NativeMethodInfoPtr_set_Name_Internal_set_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668087);
			SchemaDeclBase.NativeMethodInfoPtr_get_Prefix_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668088);
			SchemaDeclBase.NativeMethodInfoPtr_set_Prefix_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668089);
			SchemaDeclBase.NativeMethodInfoPtr_get_IsDeclaredInExternal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668090);
			SchemaDeclBase.NativeMethodInfoPtr_set_IsDeclaredInExternal_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668091);
			SchemaDeclBase.NativeMethodInfoPtr_get_Presence_Internal_get_Use_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668092);
			SchemaDeclBase.NativeMethodInfoPtr_set_Presence_Internal_set_Void_Use_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668093);
			SchemaDeclBase.NativeMethodInfoPtr_get_MaxLength_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668094);
			SchemaDeclBase.NativeMethodInfoPtr_set_MaxLength_Internal_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668095);
			SchemaDeclBase.NativeMethodInfoPtr_get_MinLength_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668096);
			SchemaDeclBase.NativeMethodInfoPtr_set_MinLength_Internal_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668097);
			SchemaDeclBase.NativeMethodInfoPtr_get_SchemaType_Internal_get_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668098);
			SchemaDeclBase.NativeMethodInfoPtr_set_SchemaType_Internal_set_Void_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668099);
			SchemaDeclBase.NativeMethodInfoPtr_get_Datatype_Internal_get_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668100);
			SchemaDeclBase.NativeMethodInfoPtr_set_Datatype_Internal_set_Void_XmlSchemaDatatype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668101);
			SchemaDeclBase.NativeMethodInfoPtr_AddValue_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668102);
			SchemaDeclBase.NativeMethodInfoPtr_get_Values_Internal_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668103);
			SchemaDeclBase.NativeMethodInfoPtr_set_Values_Internal_set_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668104);
			SchemaDeclBase.NativeMethodInfoPtr_get_DefaultValueRaw_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668105);
			SchemaDeclBase.NativeMethodInfoPtr_set_DefaultValueRaw_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668106);
			SchemaDeclBase.NativeMethodInfoPtr_get_DefaultValueTyped_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668107);
			SchemaDeclBase.NativeMethodInfoPtr_set_DefaultValueTyped_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668108);
			SchemaDeclBase.NativeMethodInfoPtr_CheckEnumeration_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668109);
			SchemaDeclBase.NativeMethodInfoPtr_CheckValue_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaDeclBase>.NativeClassPtr, 100668110);
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x000021EC File Offset: 0x000003EC
		public SchemaDeclBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002311 RID: 8977 RVA: 0x000C06F0 File Offset: 0x000BE8F0
		// (set) Token: 0x06002312 RID: 8978 RVA: 0x000C0724 File Offset: 0x000BE924
		public unsafe XmlQualifiedName name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x000C074C File Offset: 0x000BE94C
		// (set) Token: 0x06002314 RID: 8980 RVA: 0x000C0775 File Offset: 0x000BE975
		public unsafe string prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x000C079C File Offset: 0x000BE99C
		// (set) Token: 0x06002316 RID: 8982 RVA: 0x000C07C4 File Offset: 0x000BE9C4
		public unsafe bool isDeclaredInExternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_isDeclaredInExternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_isDeclaredInExternal)) = value;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002317 RID: 8983 RVA: 0x000C07E8 File Offset: 0x000BE9E8
		// (set) Token: 0x06002318 RID: 8984 RVA: 0x000C0810 File Offset: 0x000BEA10
		public unsafe SchemaDeclBase.Use presence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_presence);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_presence)) = value;
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000C0834 File Offset: 0x000BEA34
		// (set) Token: 0x0600231A RID: 8986 RVA: 0x000C0868 File Offset: 0x000BEA68
		public unsafe XmlSchemaType schemaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_schemaType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_schemaType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x000C0890 File Offset: 0x000BEA90
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x000C08C4 File Offset: 0x000BEAC4
		public unsafe XmlSchemaDatatype datatype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_datatype);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_datatype), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x000C08EC File Offset: 0x000BEAEC
		// (set) Token: 0x0600231E RID: 8990 RVA: 0x000C0915 File Offset: 0x000BEB15
		public unsafe string defaultValueRaw
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_defaultValueRaw);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_defaultValueRaw), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x000C093C File Offset: 0x000BEB3C
		// (set) Token: 0x06002320 RID: 8992 RVA: 0x000C0970 File Offset: 0x000BEB70
		public unsafe Object defaultValueTyped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_defaultValueTyped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_defaultValueTyped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x000C0998 File Offset: 0x000BEB98
		// (set) Token: 0x06002322 RID: 8994 RVA: 0x000C09C0 File Offset: 0x000BEBC0
		public unsafe long maxLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_maxLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_maxLength)) = value;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002323 RID: 8995 RVA: 0x000C09E4 File Offset: 0x000BEBE4
		// (set) Token: 0x06002324 RID: 8996 RVA: 0x000C0A0C File Offset: 0x000BEC0C
		public unsafe long minLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_minLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_minLength)) = value;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002325 RID: 8997 RVA: 0x000C0A30 File Offset: 0x000BEC30
		// (set) Token: 0x06002326 RID: 8998 RVA: 0x000C0A64 File Offset: 0x000BEC64
		public unsafe List<string> values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaDeclBase.NativeFieldInfoPtr_values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B69 RID: 7017
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04001B6A RID: 7018
		private static readonly IntPtr NativeFieldInfoPtr_prefix;

		// Token: 0x04001B6B RID: 7019
		private static readonly IntPtr NativeFieldInfoPtr_isDeclaredInExternal;

		// Token: 0x04001B6C RID: 7020
		private static readonly IntPtr NativeFieldInfoPtr_presence;

		// Token: 0x04001B6D RID: 7021
		private static readonly IntPtr NativeFieldInfoPtr_schemaType;

		// Token: 0x04001B6E RID: 7022
		private static readonly IntPtr NativeFieldInfoPtr_datatype;

		// Token: 0x04001B6F RID: 7023
		private static readonly IntPtr NativeFieldInfoPtr_defaultValueRaw;

		// Token: 0x04001B70 RID: 7024
		private static readonly IntPtr NativeFieldInfoPtr_defaultValueTyped;

		// Token: 0x04001B71 RID: 7025
		private static readonly IntPtr NativeFieldInfoPtr_maxLength;

		// Token: 0x04001B72 RID: 7026
		private static readonly IntPtr NativeFieldInfoPtr_minLength;

		// Token: 0x04001B73 RID: 7027
		private static readonly IntPtr NativeFieldInfoPtr_values;

		// Token: 0x04001B74 RID: 7028
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlQualifiedName_String_0;

		// Token: 0x04001B75 RID: 7029
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001B76 RID: 7030
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_XmlQualifiedName_0;

		// Token: 0x04001B77 RID: 7031
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Internal_set_Void_XmlQualifiedName_0;

		// Token: 0x04001B78 RID: 7032
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Internal_get_String_0;

		// Token: 0x04001B79 RID: 7033
		private static readonly IntPtr NativeMethodInfoPtr_set_Prefix_Internal_set_Void_String_0;

		// Token: 0x04001B7A RID: 7034
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDeclaredInExternal_Internal_get_Boolean_0;

		// Token: 0x04001B7B RID: 7035
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDeclaredInExternal_Internal_set_Void_Boolean_0;

		// Token: 0x04001B7C RID: 7036
		private static readonly IntPtr NativeMethodInfoPtr_get_Presence_Internal_get_Use_0;

		// Token: 0x04001B7D RID: 7037
		private static readonly IntPtr NativeMethodInfoPtr_set_Presence_Internal_set_Void_Use_0;

		// Token: 0x04001B7E RID: 7038
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxLength_Internal_get_Int64_0;

		// Token: 0x04001B7F RID: 7039
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxLength_Internal_set_Void_Int64_0;

		// Token: 0x04001B80 RID: 7040
		private static readonly IntPtr NativeMethodInfoPtr_get_MinLength_Internal_get_Int64_0;

		// Token: 0x04001B81 RID: 7041
		private static readonly IntPtr NativeMethodInfoPtr_set_MinLength_Internal_set_Void_Int64_0;

		// Token: 0x04001B82 RID: 7042
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Internal_get_XmlSchemaType_0;

		// Token: 0x04001B83 RID: 7043
		private static readonly IntPtr NativeMethodInfoPtr_set_SchemaType_Internal_set_Void_XmlSchemaType_0;

		// Token: 0x04001B84 RID: 7044
		private static readonly IntPtr NativeMethodInfoPtr_get_Datatype_Internal_get_XmlSchemaDatatype_0;

		// Token: 0x04001B85 RID: 7045
		private static readonly IntPtr NativeMethodInfoPtr_set_Datatype_Internal_set_Void_XmlSchemaDatatype_0;

		// Token: 0x04001B86 RID: 7046
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Internal_Void_String_0;

		// Token: 0x04001B87 RID: 7047
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Internal_get_List_1_String_0;

		// Token: 0x04001B88 RID: 7048
		private static readonly IntPtr NativeMethodInfoPtr_set_Values_Internal_set_Void_List_1_String_0;

		// Token: 0x04001B89 RID: 7049
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueRaw_Internal_get_String_0;

		// Token: 0x04001B8A RID: 7050
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueRaw_Internal_set_Void_String_0;

		// Token: 0x04001B8B RID: 7051
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueTyped_Internal_get_Object_0;

		// Token: 0x04001B8C RID: 7052
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValueTyped_Internal_set_Void_Object_0;

		// Token: 0x04001B8D RID: 7053
		private static readonly IntPtr NativeMethodInfoPtr_CheckEnumeration_Internal_Boolean_Object_0;

		// Token: 0x04001B8E RID: 7054
		private static readonly IntPtr NativeMethodInfoPtr_CheckValue_Internal_Boolean_Object_0;

		// Token: 0x020001DC RID: 476
		public enum Use
		{
			// Token: 0x04001B90 RID: 7056
			Default,
			// Token: 0x04001B91 RID: 7057
			Required,
			// Token: 0x04001B92 RID: 7058
			Implied,
			// Token: 0x04001B93 RID: 7059
			Fixed,
			// Token: 0x04001B94 RID: 7060
			RequiredFixed
		}
	}
}
