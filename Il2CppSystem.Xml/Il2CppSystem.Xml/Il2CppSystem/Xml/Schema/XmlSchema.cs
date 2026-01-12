using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001FA RID: 506
	public class XmlSchema : XmlSchemaObject
	{
		// Token: 0x0600275B RID: 10075 RVA: 0x000D422C File Offset: 0x000D242C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 543320, RefRangeEnd = 543326, XrefRangeStart = 543279, XrefRangeEnd = 543320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x000D4278 File Offset: 0x000D2478
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 543335, RefRangeEnd = 543339, XrefRangeStart = 543326, XrefRangeEnd = 543335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchema Read(XmlReader reader, ValidationEventHandler validationEventHandler)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(validationEventHandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_Read_Public_Static_XmlSchema_XmlReader_ValidationEventHandler_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x0600275D RID: 10077 RVA: 0x000D42F0 File Offset: 0x000D24F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 543356, RefRangeEnd = 543358, XrefRangeStart = 543339, XrefRangeEnd = 543356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xsc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resolver);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(validationEventHandler);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref CompileContentModel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_CompileSchema_Internal_Boolean_XmlSchemaCollection_XmlResolver_SchemaInfo_String_ValidationEventHandler_XmlNameTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600275E RID: 10078 RVA: 0x000D43E4 File Offset: 0x000D25E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 543364, RefRangeEnd = 543365, XrefRangeStart = 543358, XrefRangeEnd = 543364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventHandler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compilationSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_CompileSchemaInSet_Internal_Void_XmlNameTable_ValidationEventHandler_XmlSchemaCompilationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x000D4470 File Offset: 0x000D2670
		// (set) Token: 0x06002760 RID: 10080 RVA: 0x000D44C0 File Offset: 0x000D26C0
		public unsafe XmlSchemaForm AttributeFormDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_AttributeFormDefault_Public_get_XmlSchemaForm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_AttributeFormDefault_Public_set_Void_XmlSchemaForm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06002761 RID: 10081 RVA: 0x000D4514 File Offset: 0x000D2714
		// (set) Token: 0x06002762 RID: 10082 RVA: 0x000D4564 File Offset: 0x000D2764
		public unsafe XmlSchemaDerivationMethod BlockDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_BlockDefault_Public_get_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_BlockDefault_Public_set_Void_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x000D45B8 File Offset: 0x000D27B8
		// (set) Token: 0x06002764 RID: 10084 RVA: 0x000D4608 File Offset: 0x000D2808
		public unsafe XmlSchemaDerivationMethod FinalDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_FinalDefault_Public_get_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_FinalDefault_Public_set_Void_XmlSchemaDerivationMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x000D465C File Offset: 0x000D285C
		// (set) Token: 0x06002766 RID: 10086 RVA: 0x000D46AC File Offset: 0x000D28AC
		public unsafe XmlSchemaForm ElementFormDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_ElementFormDefault_Public_get_XmlSchemaForm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_ElementFormDefault_Public_set_Void_XmlSchemaForm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x000D4700 File Offset: 0x000D2900
		// (set) Token: 0x06002768 RID: 10088 RVA: 0x000D474C File Offset: 0x000D294C
		public unsafe string TargetNamespace
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_TargetNamespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_TargetNamespace_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x000D47A8 File Offset: 0x000D29A8
		// (set) Token: 0x0600276A RID: 10090 RVA: 0x000D47F4 File Offset: 0x000D29F4
		public unsafe string Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Version_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_Version_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000D4850 File Offset: 0x000D2A50
		public unsafe XmlSchemaObjectCollection Includes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Includes_Public_get_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x000D48A8 File Offset: 0x000D2AA8
		public unsafe XmlSchemaObjectCollection Items
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Items_Public_get_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x000D4900 File Offset: 0x000D2B00
		// (set) Token: 0x0600276E RID: 10094 RVA: 0x000D4950 File Offset: 0x000D2B50
		public unsafe bool IsCompiledBySet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_IsCompiledBySet_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_IsCompiledBySet_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x000D49A4 File Offset: 0x000D2BA4
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x000D49F4 File Offset: 0x000D2BF4
		public unsafe bool IsPreprocessed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_IsPreprocessed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_IsPreprocessed_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x000D4A48 File Offset: 0x000D2C48
		// (set) Token: 0x06002772 RID: 10098 RVA: 0x000D4A98 File Offset: 0x000D2C98
		public unsafe bool IsRedefined
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_IsRedefined_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_IsRedefined_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002773 RID: 10099 RVA: 0x000D4AEC File Offset: 0x000D2CEC
		public unsafe XmlSchemaObjectTable Attributes
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 543370, RefRangeEnd = 543389, XrefRangeStart = 543365, XrefRangeEnd = 543370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Attributes_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x000D4B44 File Offset: 0x000D2D44
		public unsafe XmlSchemaObjectTable AttributeGroups
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 543394, RefRangeEnd = 543413, XrefRangeStart = 543389, XrefRangeEnd = 543394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_AttributeGroups_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06002775 RID: 10101 RVA: 0x000D4B9C File Offset: 0x000D2D9C
		public unsafe XmlSchemaObjectTable SchemaTypes
		{
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 543418, RefRangeEnd = 543460, XrefRangeStart = 543413, XrefRangeEnd = 543418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_SchemaTypes_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x000D4BF4 File Offset: 0x000D2DF4
		public unsafe XmlSchemaObjectTable Elements
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 543465, RefRangeEnd = 543486, XrefRangeStart = 543460, XrefRangeEnd = 543465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Elements_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x000D4C4C File Offset: 0x000D2E4C
		// (set) Token: 0x06002778 RID: 10104 RVA: 0x000D4C98 File Offset: 0x000D2E98
		public unsafe string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Id_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_Id_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06002779 RID: 10105 RVA: 0x000D4CF4 File Offset: 0x000D2EF4
		public unsafe XmlSchemaObjectTable Groups
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Groups_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x0600277A RID: 10106 RVA: 0x000D4D4C File Offset: 0x000D2F4C
		public unsafe XmlSchemaObjectTable Notations
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Notations_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x0600277B RID: 10107 RVA: 0x000D4DA4 File Offset: 0x000D2FA4
		public unsafe XmlSchemaObjectTable IdentityConstraints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_IdentityConstraints_Internal_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x0600277C RID: 10108 RVA: 0x000D4DFC File Offset: 0x000D2FFC
		// (set) Token: 0x0600277D RID: 10109 RVA: 0x000D4E54 File Offset: 0x000D3054
		public unsafe Uri BaseUri
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_BaseUri_Internal_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543486, XrefRangeEnd = 543487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_BaseUri_Internal_set_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x000D4EB0 File Offset: 0x000D30B0
		public unsafe int SchemaId
		{
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 543492, RefRangeEnd = 543520, XrefRangeStart = 543487, XrefRangeEnd = 543492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_SchemaId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x0600277F RID: 10111 RVA: 0x000D4F00 File Offset: 0x000D3100
		// (set) Token: 0x06002780 RID: 10112 RVA: 0x000D4F50 File Offset: 0x000D3150
		public unsafe bool IsChameleon
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_IsChameleon_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_IsChameleon_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002781 RID: 10113 RVA: 0x000D4FA4 File Offset: 0x000D31A4
		public unsafe Hashtable Ids
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Ids_Internal_get_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x000D4FFC File Offset: 0x000D31FC
		public unsafe XmlDocument Document
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543520, XrefRangeEnd = 543525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_Document_Internal_get_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr3) : null;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002783 RID: 10115 RVA: 0x000D5054 File Offset: 0x000D3254
		// (set) Token: 0x06002784 RID: 10116 RVA: 0x000D50A4 File Offset: 0x000D32A4
		public unsafe int ErrorCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_ErrorCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_set_ErrorCount_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x000D50F8 File Offset: 0x000D32F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 543537, RefRangeEnd = 543538, XrefRangeStart = 543525, XrefRangeEnd = 543537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe XmlSchema Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_Clone_Internal_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x000D5150 File Offset: 0x000D3350
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 543575, RefRangeEnd = 543576, XrefRangeStart = 543538, XrefRangeEnd = 543575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema DeepClone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_DeepClone_Internal_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002787 RID: 10119 RVA: 0x000D51A8 File Offset: 0x000D33A8
		// (set) Token: 0x06002788 RID: 10120 RVA: 0x000D5200 File Offset: 0x000D3400
		public unsafe override string IdAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchema.NativeMethodInfoPtr_get_IdAttribute_Internal_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchema.NativeMethodInfoPtr_set_IdAttribute_Internal_Virtual_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000D5264 File Offset: 0x000D3464
		[CallerCount(0)]
		public unsafe void SetIsCompiled(bool isCompiled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isCompiled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_SetIsCompiled_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000D52B8 File Offset: 0x000D34B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetUnhandledAttributes(Il2CppReferenceArray<XmlAttribute> moreAttributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(moreAttributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchema.NativeMethodInfoPtr_SetUnhandledAttributes_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x000D531C File Offset: 0x000D351C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 543576, XrefRangeEnd = 543581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(annotation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchema.NativeMethodInfoPtr_AddAnnotation_Internal_Virtual_Void_XmlSchemaAnnotation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x000D5380 File Offset: 0x000D3580
		public unsafe ArrayList ImportedSchemas
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 543586, RefRangeEnd = 543606, XrefRangeStart = 543581, XrefRangeEnd = 543586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_ImportedSchemas_Internal_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x0600278D RID: 10125 RVA: 0x000D53D8 File Offset: 0x000D35D8
		public unsafe ArrayList ImportedNamespaces
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 543611, RefRangeEnd = 543620, XrefRangeStart = 543606, XrefRangeEnd = 543611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_get_ImportedNamespaces_Internal_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000D5430 File Offset: 0x000D3630
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 543631, RefRangeEnd = 543633, XrefRangeStart = 543620, XrefRangeEnd = 543631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetExternalSchemasList(IList extList, XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchema.NativeMethodInfoPtr_GetExternalSchemasList_Internal_Void_IList_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000D54A4 File Offset: 0x000D36A4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchema()
		{
			Il2CppClassPointerStore<XmlSchema>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchema");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr);
			XmlSchema.NativeFieldInfoPtr_attributeFormDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "attributeFormDefault");
			XmlSchema.NativeFieldInfoPtr_elementFormDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "elementFormDefault");
			XmlSchema.NativeFieldInfoPtr_blockDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "blockDefault");
			XmlSchema.NativeFieldInfoPtr_finalDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "finalDefault");
			XmlSchema.NativeFieldInfoPtr_targetNs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "targetNs");
			XmlSchema.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "version");
			XmlSchema.NativeFieldInfoPtr_includes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "includes");
			XmlSchema.NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "items");
			XmlSchema.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "id");
			XmlSchema.NativeFieldInfoPtr_moreAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "moreAttributes");
			XmlSchema.NativeFieldInfoPtr_isCompiled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "isCompiled");
			XmlSchema.NativeFieldInfoPtr_isCompiledBySet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "isCompiledBySet");
			XmlSchema.NativeFieldInfoPtr_isPreprocessed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "isPreprocessed");
			XmlSchema.NativeFieldInfoPtr_isRedefined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "isRedefined");
			XmlSchema.NativeFieldInfoPtr_errorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "errorCount");
			XmlSchema.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "attributes");
			XmlSchema.NativeFieldInfoPtr_attributeGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "attributeGroups");
			XmlSchema.NativeFieldInfoPtr_elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "elements");
			XmlSchema.NativeFieldInfoPtr_types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "types");
			XmlSchema.NativeFieldInfoPtr_groups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "groups");
			XmlSchema.NativeFieldInfoPtr_notations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "notations");
			XmlSchema.NativeFieldInfoPtr_identityConstraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "identityConstraints");
			XmlSchema.NativeFieldInfoPtr_globalIdCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "globalIdCounter");
			XmlSchema.NativeFieldInfoPtr_importedSchemas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "importedSchemas");
			XmlSchema.NativeFieldInfoPtr_importedNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "importedNamespaces");
			XmlSchema.NativeFieldInfoPtr_schemaId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "schemaId");
			XmlSchema.NativeFieldInfoPtr_baseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "baseUri");
			XmlSchema.NativeFieldInfoPtr_isChameleon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "isChameleon");
			XmlSchema.NativeFieldInfoPtr_ids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "ids");
			XmlSchema.NativeFieldInfoPtr_document = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, "document");
			XmlSchema.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668470);
			XmlSchema.NativeMethodInfoPtr_Read_Public_Static_XmlSchema_XmlReader_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668471);
			XmlSchema.NativeMethodInfoPtr_CompileSchema_Internal_Boolean_XmlSchemaCollection_XmlResolver_SchemaInfo_String_ValidationEventHandler_XmlNameTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668472);
			XmlSchema.NativeMethodInfoPtr_CompileSchemaInSet_Internal_Void_XmlNameTable_ValidationEventHandler_XmlSchemaCompilationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668473);
			XmlSchema.NativeMethodInfoPtr_get_AttributeFormDefault_Public_get_XmlSchemaForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668474);
			XmlSchema.NativeMethodInfoPtr_set_AttributeFormDefault_Public_set_Void_XmlSchemaForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668475);
			XmlSchema.NativeMethodInfoPtr_get_BlockDefault_Public_get_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668476);
			XmlSchema.NativeMethodInfoPtr_set_BlockDefault_Public_set_Void_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668477);
			XmlSchema.NativeMethodInfoPtr_get_FinalDefault_Public_get_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668478);
			XmlSchema.NativeMethodInfoPtr_set_FinalDefault_Public_set_Void_XmlSchemaDerivationMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668479);
			XmlSchema.NativeMethodInfoPtr_get_ElementFormDefault_Public_get_XmlSchemaForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668480);
			XmlSchema.NativeMethodInfoPtr_set_ElementFormDefault_Public_set_Void_XmlSchemaForm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668481);
			XmlSchema.NativeMethodInfoPtr_get_TargetNamespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668482);
			XmlSchema.NativeMethodInfoPtr_set_TargetNamespace_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668483);
			XmlSchema.NativeMethodInfoPtr_get_Version_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668484);
			XmlSchema.NativeMethodInfoPtr_set_Version_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668485);
			XmlSchema.NativeMethodInfoPtr_get_Includes_Public_get_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668486);
			XmlSchema.NativeMethodInfoPtr_get_Items_Public_get_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668487);
			XmlSchema.NativeMethodInfoPtr_get_IsCompiledBySet_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668488);
			XmlSchema.NativeMethodInfoPtr_set_IsCompiledBySet_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668489);
			XmlSchema.NativeMethodInfoPtr_get_IsPreprocessed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668490);
			XmlSchema.NativeMethodInfoPtr_set_IsPreprocessed_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668491);
			XmlSchema.NativeMethodInfoPtr_get_IsRedefined_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668492);
			XmlSchema.NativeMethodInfoPtr_set_IsRedefined_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668493);
			XmlSchema.NativeMethodInfoPtr_get_Attributes_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668494);
			XmlSchema.NativeMethodInfoPtr_get_AttributeGroups_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668495);
			XmlSchema.NativeMethodInfoPtr_get_SchemaTypes_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668496);
			XmlSchema.NativeMethodInfoPtr_get_Elements_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668497);
			XmlSchema.NativeMethodInfoPtr_get_Id_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668498);
			XmlSchema.NativeMethodInfoPtr_set_Id_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668499);
			XmlSchema.NativeMethodInfoPtr_get_Groups_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668500);
			XmlSchema.NativeMethodInfoPtr_get_Notations_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668501);
			XmlSchema.NativeMethodInfoPtr_get_IdentityConstraints_Internal_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668502);
			XmlSchema.NativeMethodInfoPtr_get_BaseUri_Internal_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668503);
			XmlSchema.NativeMethodInfoPtr_set_BaseUri_Internal_set_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668504);
			XmlSchema.NativeMethodInfoPtr_get_SchemaId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668505);
			XmlSchema.NativeMethodInfoPtr_get_IsChameleon_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668506);
			XmlSchema.NativeMethodInfoPtr_set_IsChameleon_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668507);
			XmlSchema.NativeMethodInfoPtr_get_Ids_Internal_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668508);
			XmlSchema.NativeMethodInfoPtr_get_Document_Internal_get_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668509);
			XmlSchema.NativeMethodInfoPtr_get_ErrorCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668510);
			XmlSchema.NativeMethodInfoPtr_set_ErrorCount_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668511);
			XmlSchema.NativeMethodInfoPtr_Clone_Internal_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668512);
			XmlSchema.NativeMethodInfoPtr_DeepClone_Internal_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668513);
			XmlSchema.NativeMethodInfoPtr_get_IdAttribute_Internal_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668514);
			XmlSchema.NativeMethodInfoPtr_set_IdAttribute_Internal_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668515);
			XmlSchema.NativeMethodInfoPtr_SetIsCompiled_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668516);
			XmlSchema.NativeMethodInfoPtr_SetUnhandledAttributes_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668517);
			XmlSchema.NativeMethodInfoPtr_AddAnnotation_Internal_Virtual_Void_XmlSchemaAnnotation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668518);
			XmlSchema.NativeMethodInfoPtr_get_ImportedSchemas_Internal_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668519);
			XmlSchema.NativeMethodInfoPtr_get_ImportedNamespaces_Internal_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668520);
			XmlSchema.NativeMethodInfoPtr_GetExternalSchemasList_Internal_Void_IList_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchema>.NativeClassPtr, 100668521);
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000D5B3C File Offset: 0x000D3D3C
		public XmlSchema(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06002791 RID: 10129 RVA: 0x000D5B48 File Offset: 0x000D3D48
		// (set) Token: 0x06002792 RID: 10130 RVA: 0x000D5B70 File Offset: 0x000D3D70
		public unsafe XmlSchemaForm attributeFormDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_attributeFormDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_attributeFormDefault)) = value;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06002793 RID: 10131 RVA: 0x000D5B94 File Offset: 0x000D3D94
		// (set) Token: 0x06002794 RID: 10132 RVA: 0x000D5BBC File Offset: 0x000D3DBC
		public unsafe XmlSchemaForm elementFormDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_elementFormDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_elementFormDefault)) = value;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002795 RID: 10133 RVA: 0x000D5BE0 File Offset: 0x000D3DE0
		// (set) Token: 0x06002796 RID: 10134 RVA: 0x000D5C08 File Offset: 0x000D3E08
		public unsafe XmlSchemaDerivationMethod blockDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_blockDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_blockDefault)) = value;
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002797 RID: 10135 RVA: 0x000D5C2C File Offset: 0x000D3E2C
		// (set) Token: 0x06002798 RID: 10136 RVA: 0x000D5C54 File Offset: 0x000D3E54
		public unsafe XmlSchemaDerivationMethod finalDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_finalDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_finalDefault)) = value;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002799 RID: 10137 RVA: 0x000D5C78 File Offset: 0x000D3E78
		// (set) Token: 0x0600279A RID: 10138 RVA: 0x000D5CA1 File Offset: 0x000D3EA1
		public unsafe string targetNs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_targetNs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_targetNs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x0600279B RID: 10139 RVA: 0x000D5CC8 File Offset: 0x000D3EC8
		// (set) Token: 0x0600279C RID: 10140 RVA: 0x000D5CF1 File Offset: 0x000D3EF1
		public unsafe string version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x0600279D RID: 10141 RVA: 0x000D5D18 File Offset: 0x000D3F18
		// (set) Token: 0x0600279E RID: 10142 RVA: 0x000D5D4C File Offset: 0x000D3F4C
		public unsafe XmlSchemaObjectCollection includes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_includes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_includes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x0600279F RID: 10143 RVA: 0x000D5D74 File Offset: 0x000D3F74
		// (set) Token: 0x060027A0 RID: 10144 RVA: 0x000D5DA8 File Offset: 0x000D3FA8
		public unsafe XmlSchemaObjectCollection items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x000D5DD0 File Offset: 0x000D3FD0
		// (set) Token: 0x060027A2 RID: 10146 RVA: 0x000D5DF9 File Offset: 0x000D3FF9
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x000D5E20 File Offset: 0x000D4020
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x000D5E54 File Offset: 0x000D4054
		public unsafe Il2CppReferenceArray<XmlAttribute> moreAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_moreAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlAttribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_moreAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x000D5E7C File Offset: 0x000D407C
		// (set) Token: 0x060027A6 RID: 10150 RVA: 0x000D5EA4 File Offset: 0x000D40A4
		public unsafe bool isCompiled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isCompiled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isCompiled)) = value;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x000D5EC8 File Offset: 0x000D40C8
		// (set) Token: 0x060027A8 RID: 10152 RVA: 0x000D5EF0 File Offset: 0x000D40F0
		public unsafe bool isCompiledBySet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isCompiledBySet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isCompiledBySet)) = value;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x000D5F14 File Offset: 0x000D4114
		// (set) Token: 0x060027AA RID: 10154 RVA: 0x000D5F3C File Offset: 0x000D413C
		public unsafe bool isPreprocessed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isPreprocessed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isPreprocessed)) = value;
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x000D5F60 File Offset: 0x000D4160
		// (set) Token: 0x060027AC RID: 10156 RVA: 0x000D5F88 File Offset: 0x000D4188
		public unsafe bool isRedefined
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isRedefined);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isRedefined)) = value;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x000D5FAC File Offset: 0x000D41AC
		// (set) Token: 0x060027AE RID: 10158 RVA: 0x000D5FD4 File Offset: 0x000D41D4
		public unsafe int errorCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_errorCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_errorCount)) = value;
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x060027AF RID: 10159 RVA: 0x000D5FF8 File Offset: 0x000D41F8
		// (set) Token: 0x060027B0 RID: 10160 RVA: 0x000D602C File Offset: 0x000D422C
		public unsafe XmlSchemaObjectTable attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x060027B1 RID: 10161 RVA: 0x000D6054 File Offset: 0x000D4254
		// (set) Token: 0x060027B2 RID: 10162 RVA: 0x000D6088 File Offset: 0x000D4288
		public unsafe XmlSchemaObjectTable attributeGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_attributeGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_attributeGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x060027B3 RID: 10163 RVA: 0x000D60B0 File Offset: 0x000D42B0
		// (set) Token: 0x060027B4 RID: 10164 RVA: 0x000D60E4 File Offset: 0x000D42E4
		public unsafe XmlSchemaObjectTable elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x000D610C File Offset: 0x000D430C
		// (set) Token: 0x060027B6 RID: 10166 RVA: 0x000D6140 File Offset: 0x000D4340
		public unsafe XmlSchemaObjectTable types
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_types);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_types), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x000D6168 File Offset: 0x000D4368
		// (set) Token: 0x060027B8 RID: 10168 RVA: 0x000D619C File Offset: 0x000D439C
		public unsafe XmlSchemaObjectTable groups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_groups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_groups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x000D61C4 File Offset: 0x000D43C4
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x000D61F8 File Offset: 0x000D43F8
		public unsafe XmlSchemaObjectTable notations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_notations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_notations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x000D6220 File Offset: 0x000D4420
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x000D6254 File Offset: 0x000D4454
		public unsafe XmlSchemaObjectTable identityConstraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_identityConstraints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_identityConstraints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x000D627C File Offset: 0x000D447C
		// (set) Token: 0x060027BE RID: 10174 RVA: 0x000D629A File Offset: 0x000D449A
		public unsafe static int globalIdCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XmlSchema.NativeFieldInfoPtr_globalIdCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchema.NativeFieldInfoPtr_globalIdCounter, (void*)(&value));
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x000D62AC File Offset: 0x000D44AC
		// (set) Token: 0x060027C0 RID: 10176 RVA: 0x000D62E0 File Offset: 0x000D44E0
		public unsafe ArrayList importedSchemas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_importedSchemas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_importedSchemas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x060027C1 RID: 10177 RVA: 0x000D6308 File Offset: 0x000D4508
		// (set) Token: 0x060027C2 RID: 10178 RVA: 0x000D633C File Offset: 0x000D453C
		public unsafe ArrayList importedNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_importedNamespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_importedNamespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x000D6364 File Offset: 0x000D4564
		// (set) Token: 0x060027C4 RID: 10180 RVA: 0x000D638C File Offset: 0x000D458C
		public unsafe int schemaId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_schemaId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_schemaId)) = value;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x060027C5 RID: 10181 RVA: 0x000D63B0 File Offset: 0x000D45B0
		// (set) Token: 0x060027C6 RID: 10182 RVA: 0x000D63E4 File Offset: 0x000D45E4
		public unsafe Uri baseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_baseUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_baseUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x060027C7 RID: 10183 RVA: 0x000D640C File Offset: 0x000D460C
		// (set) Token: 0x060027C8 RID: 10184 RVA: 0x000D6434 File Offset: 0x000D4634
		public unsafe bool isChameleon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isChameleon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_isChameleon)) = value;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x060027C9 RID: 10185 RVA: 0x000D6458 File Offset: 0x000D4658
		// (set) Token: 0x060027CA RID: 10186 RVA: 0x000D648C File Offset: 0x000D468C
		public unsafe Hashtable ids
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_ids);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_ids), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x000D64B4 File Offset: 0x000D46B4
		// (set) Token: 0x060027CC RID: 10188 RVA: 0x000D64E8 File Offset: 0x000D46E8
		public unsafe XmlDocument document
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_document);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchema.NativeFieldInfoPtr_document), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001EDE RID: 7902
		private static readonly IntPtr NativeFieldInfoPtr_attributeFormDefault;

		// Token: 0x04001EDF RID: 7903
		private static readonly IntPtr NativeFieldInfoPtr_elementFormDefault;

		// Token: 0x04001EE0 RID: 7904
		private static readonly IntPtr NativeFieldInfoPtr_blockDefault;

		// Token: 0x04001EE1 RID: 7905
		private static readonly IntPtr NativeFieldInfoPtr_finalDefault;

		// Token: 0x04001EE2 RID: 7906
		private static readonly IntPtr NativeFieldInfoPtr_targetNs;

		// Token: 0x04001EE3 RID: 7907
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x04001EE4 RID: 7908
		private static readonly IntPtr NativeFieldInfoPtr_includes;

		// Token: 0x04001EE5 RID: 7909
		private static readonly IntPtr NativeFieldInfoPtr_items;

		// Token: 0x04001EE6 RID: 7910
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04001EE7 RID: 7911
		private static readonly IntPtr NativeFieldInfoPtr_moreAttributes;

		// Token: 0x04001EE8 RID: 7912
		private static readonly IntPtr NativeFieldInfoPtr_isCompiled;

		// Token: 0x04001EE9 RID: 7913
		private static readonly IntPtr NativeFieldInfoPtr_isCompiledBySet;

		// Token: 0x04001EEA RID: 7914
		private static readonly IntPtr NativeFieldInfoPtr_isPreprocessed;

		// Token: 0x04001EEB RID: 7915
		private static readonly IntPtr NativeFieldInfoPtr_isRedefined;

		// Token: 0x04001EEC RID: 7916
		private static readonly IntPtr NativeFieldInfoPtr_errorCount;

		// Token: 0x04001EED RID: 7917
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x04001EEE RID: 7918
		private static readonly IntPtr NativeFieldInfoPtr_attributeGroups;

		// Token: 0x04001EEF RID: 7919
		private static readonly IntPtr NativeFieldInfoPtr_elements;

		// Token: 0x04001EF0 RID: 7920
		private static readonly IntPtr NativeFieldInfoPtr_types;

		// Token: 0x04001EF1 RID: 7921
		private static readonly IntPtr NativeFieldInfoPtr_groups;

		// Token: 0x04001EF2 RID: 7922
		private static readonly IntPtr NativeFieldInfoPtr_notations;

		// Token: 0x04001EF3 RID: 7923
		private static readonly IntPtr NativeFieldInfoPtr_identityConstraints;

		// Token: 0x04001EF4 RID: 7924
		private static readonly IntPtr NativeFieldInfoPtr_globalIdCounter;

		// Token: 0x04001EF5 RID: 7925
		private static readonly IntPtr NativeFieldInfoPtr_importedSchemas;

		// Token: 0x04001EF6 RID: 7926
		private static readonly IntPtr NativeFieldInfoPtr_importedNamespaces;

		// Token: 0x04001EF7 RID: 7927
		private static readonly IntPtr NativeFieldInfoPtr_schemaId;

		// Token: 0x04001EF8 RID: 7928
		private static readonly IntPtr NativeFieldInfoPtr_baseUri;

		// Token: 0x04001EF9 RID: 7929
		private static readonly IntPtr NativeFieldInfoPtr_isChameleon;

		// Token: 0x04001EFA RID: 7930
		private static readonly IntPtr NativeFieldInfoPtr_ids;

		// Token: 0x04001EFB RID: 7931
		private static readonly IntPtr NativeFieldInfoPtr_document;

		// Token: 0x04001EFC RID: 7932
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001EFD RID: 7933
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Static_XmlSchema_XmlReader_ValidationEventHandler_0;

		// Token: 0x04001EFE RID: 7934
		private static readonly IntPtr NativeMethodInfoPtr_CompileSchema_Internal_Boolean_XmlSchemaCollection_XmlResolver_SchemaInfo_String_ValidationEventHandler_XmlNameTable_Boolean_0;

		// Token: 0x04001EFF RID: 7935
		private static readonly IntPtr NativeMethodInfoPtr_CompileSchemaInSet_Internal_Void_XmlNameTable_ValidationEventHandler_XmlSchemaCompilationSettings_0;

		// Token: 0x04001F00 RID: 7936
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeFormDefault_Public_get_XmlSchemaForm_0;

		// Token: 0x04001F01 RID: 7937
		private static readonly IntPtr NativeMethodInfoPtr_set_AttributeFormDefault_Public_set_Void_XmlSchemaForm_0;

		// Token: 0x04001F02 RID: 7938
		private static readonly IntPtr NativeMethodInfoPtr_get_BlockDefault_Public_get_XmlSchemaDerivationMethod_0;

		// Token: 0x04001F03 RID: 7939
		private static readonly IntPtr NativeMethodInfoPtr_set_BlockDefault_Public_set_Void_XmlSchemaDerivationMethod_0;

		// Token: 0x04001F04 RID: 7940
		private static readonly IntPtr NativeMethodInfoPtr_get_FinalDefault_Public_get_XmlSchemaDerivationMethod_0;

		// Token: 0x04001F05 RID: 7941
		private static readonly IntPtr NativeMethodInfoPtr_set_FinalDefault_Public_set_Void_XmlSchemaDerivationMethod_0;

		// Token: 0x04001F06 RID: 7942
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementFormDefault_Public_get_XmlSchemaForm_0;

		// Token: 0x04001F07 RID: 7943
		private static readonly IntPtr NativeMethodInfoPtr_set_ElementFormDefault_Public_set_Void_XmlSchemaForm_0;

		// Token: 0x04001F08 RID: 7944
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetNamespace_Public_get_String_0;

		// Token: 0x04001F09 RID: 7945
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetNamespace_Public_set_Void_String_0;

		// Token: 0x04001F0A RID: 7946
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_get_String_0;

		// Token: 0x04001F0B RID: 7947
		private static readonly IntPtr NativeMethodInfoPtr_set_Version_Public_set_Void_String_0;

		// Token: 0x04001F0C RID: 7948
		private static readonly IntPtr NativeMethodInfoPtr_get_Includes_Public_get_XmlSchemaObjectCollection_0;

		// Token: 0x04001F0D RID: 7949
		private static readonly IntPtr NativeMethodInfoPtr_get_Items_Public_get_XmlSchemaObjectCollection_0;

		// Token: 0x04001F0E RID: 7950
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompiledBySet_Internal_get_Boolean_0;

		// Token: 0x04001F0F RID: 7951
		private static readonly IntPtr NativeMethodInfoPtr_set_IsCompiledBySet_Internal_set_Void_Boolean_0;

		// Token: 0x04001F10 RID: 7952
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPreprocessed_Internal_get_Boolean_0;

		// Token: 0x04001F11 RID: 7953
		private static readonly IntPtr NativeMethodInfoPtr_set_IsPreprocessed_Internal_set_Void_Boolean_0;

		// Token: 0x04001F12 RID: 7954
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRedefined_Internal_get_Boolean_0;

		// Token: 0x04001F13 RID: 7955
		private static readonly IntPtr NativeMethodInfoPtr_set_IsRedefined_Internal_set_Void_Boolean_0;

		// Token: 0x04001F14 RID: 7956
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F15 RID: 7957
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeGroups_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F16 RID: 7958
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaTypes_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F17 RID: 7959
		private static readonly IntPtr NativeMethodInfoPtr_get_Elements_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F18 RID: 7960
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_String_0;

		// Token: 0x04001F19 RID: 7961
		private static readonly IntPtr NativeMethodInfoPtr_set_Id_Public_set_Void_String_0;

		// Token: 0x04001F1A RID: 7962
		private static readonly IntPtr NativeMethodInfoPtr_get_Groups_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F1B RID: 7963
		private static readonly IntPtr NativeMethodInfoPtr_get_Notations_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F1C RID: 7964
		private static readonly IntPtr NativeMethodInfoPtr_get_IdentityConstraints_Internal_get_XmlSchemaObjectTable_0;

		// Token: 0x04001F1D RID: 7965
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseUri_Internal_get_Uri_0;

		// Token: 0x04001F1E RID: 7966
		private static readonly IntPtr NativeMethodInfoPtr_set_BaseUri_Internal_set_Void_Uri_0;

		// Token: 0x04001F1F RID: 7967
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaId_Internal_get_Int32_0;

		// Token: 0x04001F20 RID: 7968
		private static readonly IntPtr NativeMethodInfoPtr_get_IsChameleon_Internal_get_Boolean_0;

		// Token: 0x04001F21 RID: 7969
		private static readonly IntPtr NativeMethodInfoPtr_set_IsChameleon_Internal_set_Void_Boolean_0;

		// Token: 0x04001F22 RID: 7970
		private static readonly IntPtr NativeMethodInfoPtr_get_Ids_Internal_get_Hashtable_0;

		// Token: 0x04001F23 RID: 7971
		private static readonly IntPtr NativeMethodInfoPtr_get_Document_Internal_get_XmlDocument_0;

		// Token: 0x04001F24 RID: 7972
		private static readonly IntPtr NativeMethodInfoPtr_get_ErrorCount_Internal_get_Int32_0;

		// Token: 0x04001F25 RID: 7973
		private static readonly IntPtr NativeMethodInfoPtr_set_ErrorCount_Internal_set_Void_Int32_0;

		// Token: 0x04001F26 RID: 7974
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_XmlSchema_0;

		// Token: 0x04001F27 RID: 7975
		private static readonly IntPtr NativeMethodInfoPtr_DeepClone_Internal_XmlSchema_0;

		// Token: 0x04001F28 RID: 7976
		private static readonly IntPtr NativeMethodInfoPtr_get_IdAttribute_Internal_Virtual_get_String_0;

		// Token: 0x04001F29 RID: 7977
		private static readonly IntPtr NativeMethodInfoPtr_set_IdAttribute_Internal_Virtual_set_Void_String_0;

		// Token: 0x04001F2A RID: 7978
		private static readonly IntPtr NativeMethodInfoPtr_SetIsCompiled_Internal_Void_Boolean_0;

		// Token: 0x04001F2B RID: 7979
		private static readonly IntPtr NativeMethodInfoPtr_SetUnhandledAttributes_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlAttribute_0;

		// Token: 0x04001F2C RID: 7980
		private static readonly IntPtr NativeMethodInfoPtr_AddAnnotation_Internal_Virtual_Void_XmlSchemaAnnotation_0;

		// Token: 0x04001F2D RID: 7981
		private static readonly IntPtr NativeMethodInfoPtr_get_ImportedSchemas_Internal_get_ArrayList_0;

		// Token: 0x04001F2E RID: 7982
		private static readonly IntPtr NativeMethodInfoPtr_get_ImportedNamespaces_Internal_get_ArrayList_0;

		// Token: 0x04001F2F RID: 7983
		private static readonly IntPtr NativeMethodInfoPtr_GetExternalSchemasList_Internal_Void_IList_XmlSchema_0;
	}
}
