using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000241 RID: 577
	public class XmlSchemaSet : Object
	{
		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06002BB2 RID: 11186 RVA: 0x000E9D1C File Offset: 0x000E7F1C
		public unsafe Object InternalSyncObject
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 546195, RefRangeEnd = 546202, XrefRangeStart = 546190, XrefRangeEnd = 546195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_InternalSyncObject_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000E9D74 File Offset: 0x000E7F74
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 546208, RefRangeEnd = 546212, XrefRangeStart = 546202, XrefRangeEnd = 546208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000E9DC0 File Offset: 0x000E7FC0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 546262, RefRangeEnd = 546267, XrefRangeStart = 546212, XrefRangeEnd = 546262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSet(XmlNameTable nameTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000E9E24 File Offset: 0x000E8024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546267, XrefRangeEnd = 546279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ValidationEventHandler(ValidationEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_add_ValidationEventHandler_Public_add_Void_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000E9E80 File Offset: 0x000E8080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546279, XrefRangeEnd = 546286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ValidationEventHandler(ValidationEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_remove_ValidationEventHandler_Public_rem_Void_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06002BB7 RID: 11191 RVA: 0x000E9EDC File Offset: 0x000E80DC
		public unsafe bool IsCompiled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_IsCompiled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (set) Token: 0x06002BB8 RID: 11192 RVA: 0x000E9F2C File Offset: 0x000E812C
		public unsafe XmlResolver XmlResolver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546286, XrefRangeEnd = 546288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_set_XmlResolver_Public_set_Void_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000E9F88 File Offset: 0x000E8188
		// (set) Token: 0x06002BBA RID: 11194 RVA: 0x000E9FE0 File Offset: 0x000E81E0
		public unsafe XmlSchemaCompilationSettings CompilationSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_CompilationSettings_Public_get_XmlSchemaCompilationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaCompilationSettings>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_set_CompilationSettings_Public_set_Void_XmlSchemaCompilationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000EA03C File Offset: 0x000E823C
		public unsafe int Count
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 546289, RefRangeEnd = 546291, XrefRangeStart = 546288, XrefRangeEnd = 546289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06002BBC RID: 11196 RVA: 0x000EA08C File Offset: 0x000E828C
		public unsafe XmlSchemaObjectTable GlobalElements
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 546296, RefRangeEnd = 546300, XrefRangeStart = 546291, XrefRangeEnd = 546296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_GlobalElements_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000EA0E4 File Offset: 0x000E82E4
		public unsafe XmlSchemaObjectTable GlobalAttributes
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 546305, RefRangeEnd = 546308, XrefRangeStart = 546300, XrefRangeEnd = 546305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_GlobalAttributes_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000EA13C File Offset: 0x000E833C
		public unsafe XmlSchemaObjectTable GlobalTypes
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 546313, RefRangeEnd = 546319, XrefRangeStart = 546308, XrefRangeEnd = 546313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_GlobalTypes_Public_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x000EA194 File Offset: 0x000E8394
		public unsafe XmlSchemaObjectTable SubstitutionGroups
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 546324, RefRangeEnd = 546329, XrefRangeStart = 546319, XrefRangeEnd = 546324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_SubstitutionGroups_Internal_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x000EA1EC File Offset: 0x000E83EC
		public unsafe Hashtable SchemaLocations
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_SchemaLocations_Internal_get_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06002BC1 RID: 11201 RVA: 0x000EA244 File Offset: 0x000E8444
		public unsafe XmlSchemaObjectTable TypeExtensions
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546329, XrefRangeEnd = 546334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_TypeExtensions_Internal_get_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr3) : null;
			}
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000EA29C File Offset: 0x000E849C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 546443, RefRangeEnd = 546446, XrefRangeStart = 546334, XrefRangeEnd = 546443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(XmlSchemaSet schemas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemas);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Add_Public_Void_XmlSchemaSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x000EA2F8 File Offset: 0x000E84F8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 546459, RefRangeEnd = 546467, XrefRangeStart = 546446, XrefRangeEnd = 546459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema Add(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Add_Public_XmlSchema_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
			}
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x000EA368 File Offset: 0x000E8568
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 546543, RefRangeEnd = 546544, XrefRangeStart = 546467, XrefRangeEnd = 546543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveRecursive(XmlSchema schemaToRemove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaToRemove);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_RemoveRecursive_Public_Boolean_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000EA3D0 File Offset: 0x000E85D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 546546, RefRangeEnd = 546548, XrefRangeStart = 546544, XrefRangeEnd = 546546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(string targetNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Contains_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000EA438 File Offset: 0x000E8638
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 546609, RefRangeEnd = 546617, XrefRangeStart = 546548, XrefRangeEnd = 546609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Compile()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Compile_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000EA47C File Offset: 0x000E867C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 546674, RefRangeEnd = 546675, XrefRangeStart = 546617, XrefRangeEnd = 546674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema Reprocess(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Reprocess_Public_XmlSchema_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
			}
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000EA4EC File Offset: 0x000E86EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 546694, RefRangeEnd = 546695, XrefRangeStart = 546675, XrefRangeEnd = 546694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<XmlSchema> schemas, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_XmlSchema_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x000EA558 File Offset: 0x000E8758
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 546696, RefRangeEnd = 546701, XrefRangeStart = 546695, XrefRangeEnd = 546696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICollection Schemas()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Schemas_Public_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x000EA5B0 File Offset: 0x000E87B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 546714, RefRangeEnd = 546719, XrefRangeStart = 546701, XrefRangeEnd = 546714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ICollection Schemas(string targetNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Schemas_Public_ICollection_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x000EA620 File Offset: 0x000E8820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546719, XrefRangeEnd = 546721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema Add(string targetNamespace, XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Add_Private_XmlSchema_String_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x000EA6A8 File Offset: 0x000E88A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 546746, RefRangeEnd = 546747, XrefRangeStart = 546721, XrefRangeEnd = 546746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string targetNamespace, XmlReader reader, Hashtable validatedNamespaces)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(validatedNamespaces);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Add_Internal_Void_String_XmlReader_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x000EA734 File Offset: 0x000E8934
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 546769, RefRangeEnd = 546775, XrefRangeStart = 546747, XrefRangeEnd = 546769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema FindSchemaByNSAndUrl(Uri schemaUri, string ns, Il2CppReferenceArray<DictionaryEntry> locationsTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locationsTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_FindSchemaByNSAndUrl_Internal_XmlSchema_Uri_String_Il2CppReferenceArray_1_DictionaryEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x000EA7D4 File Offset: 0x000E89D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 546812, RefRangeEnd = 546815, XrefRangeStart = 546775, XrefRangeEnd = 546812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddSchemaToSet(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_AddSchemaToSet_Private_Void_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000EA830 File Offset: 0x000E8A30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 546869, RefRangeEnd = 546871, XrefRangeStart = 546815, XrefRangeEnd = 546869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessNewSubstitutionGroups(XmlSchemaObjectTable substitutionGroupsTable, bool resolve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(substitutionGroupsTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolve;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_ProcessNewSubstitutionGroups_Private_Void_XmlSchemaObjectTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000EA89C File Offset: 0x000E8A9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 546898, RefRangeEnd = 546900, XrefRangeStart = 546871, XrefRangeEnd = 546898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResolveSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup, XmlSchemaObjectTable substTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(substitutionGroup);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(substTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_ResolveSubstitutionGroup_Private_Void_XmlSchemaSubstitutionGroup_XmlSchemaObjectTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000EA910 File Offset: 0x000E8B10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 546924, RefRangeEnd = 546927, XrefRangeStart = 546900, XrefRangeEnd = 546924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema Remove(XmlSchema schema, bool forceCompile)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceCompile;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_Remove_Internal_XmlSchema_XmlSchema_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000EA990 File Offset: 0x000E8B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 546927, XrefRangeEnd = 546942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_ClearTables_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000EA9D4 File Offset: 0x000E8BD4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 546954, RefRangeEnd = 546960, XrefRangeStart = 546942, XrefRangeEnd = 546954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PreprocessSchema(ref XmlSchema schema, string targetNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_PreprocessSchema_Internal_Boolean_byref_XmlSchema_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			schema = ((intPtr4 == 0) ? null : new XmlSchema(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000EAA74 File Offset: 0x000E8C74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 546968, RefRangeEnd = 546969, XrefRangeStart = 546960, XrefRangeEnd = 546968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema ParseSchema(string targetNamespace, XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_ParseSchema_Internal_XmlSchema_String_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000EAAFC File Offset: 0x000E8CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 547333, RefRangeEnd = 547334, XrefRangeStart = 546969, XrefRangeEnd = 547333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFromCompiledSet(XmlSchemaSet otherSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_CopyFromCompiledSet_Internal_Void_XmlSchemaSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x000EAB58 File Offset: 0x000E8D58
		public unsafe SchemaInfo CompiledInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_CompiledInfo_Internal_get_SchemaInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x000EABB0 File Offset: 0x000E8DB0
		public unsafe XmlReaderSettings ReaderSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_ReaderSettings_Internal_get_XmlReaderSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlReaderSettings>(intPtr3) : null;
			}
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000EAC08 File Offset: 0x000E8E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547334, XrefRangeEnd = 547336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlResolver GetResolver()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_GetResolver_Internal_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr3) : null;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000EAC60 File Offset: 0x000E8E60
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationEventHandler GetEventHandler()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_GetEventHandler_Internal_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValidationEventHandler>(intPtr3) : null;
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000EACB8 File Offset: 0x000E8EB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 547341, RefRangeEnd = 547344, XrefRangeStart = 547336, XrefRangeEnd = 547341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaNames GetSchemaNames(XmlNameTable nt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_GetSchemaNames_Internal_SchemaNames_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SchemaNames>(intPtr3) : null;
			}
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000EAD28 File Offset: 0x000E8F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 547463, RefRangeEnd = 547464, XrefRangeStart = 547344, XrefRangeEnd = 547463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSchemaLoaded(Uri schemaUri, string targetNamespace, out XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_IsSchemaLoaded_Internal_Boolean_Uri_String_byref_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			schema = ((intPtr4 == 0) ? null : new XmlSchema(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000EADD8 File Offset: 0x000E8FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547464, XrefRangeEnd = 547476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetSchemaByUri(Uri schemaUri, out XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaUri);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_GetSchemaByUri_Internal_Boolean_Uri_byref_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			schema = ((intPtr4 == 0) ? null : new XmlSchema(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000EAE70 File Offset: 0x000E9070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547476, XrefRangeEnd = 547478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTargetNamespace(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_GetTargetNamespace_Internal_String_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x000EAED4 File Offset: 0x000E90D4
		public unsafe SortedList SortedSchemas
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_get_SortedSchemas_Internal_get_SortedList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedList>(intPtr3) : null;
			}
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000EAF2C File Offset: 0x000E912C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 547529, RefRangeEnd = 547531, XrefRangeStart = 547478, XrefRangeEnd = 547529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSchemaFromCaches(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_RemoveSchemaFromCaches_Private_Void_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000EAF88 File Offset: 0x000E9188
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 547623, RefRangeEnd = 547625, XrefRangeStart = 547531, XrefRangeEnd = 547623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSchemaFromGlobalTables(XmlSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_RemoveSchemaFromGlobalTables_Private_Void_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000EAFE4 File Offset: 0x000E91E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 547638, RefRangeEnd = 547639, XrefRangeStart = 547625, XrefRangeEnd = 547638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(qname);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(item);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_AddToTable_Private_Boolean_XmlSchemaObjectTable_XmlQualifiedName_XmlSchemaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000EB07C File Offset: 0x000E927C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 547656, RefRangeEnd = 547658, XrefRangeStart = 547639, XrefRangeEnd = 547656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VerifyTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_VerifyTables_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000EB0C0 File Offset: 0x000E92C0
		[CallerCount(0)]
		public unsafe void InternalValidationCallback(Object sender, ValidationEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_InternalValidationCallback_Private_Void_Object_ValidationEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000EB134 File Offset: 0x000E9334
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 547665, RefRangeEnd = 547671, XrefRangeStart = 547658, XrefRangeEnd = 547665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSet.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000EB1A0 File Offset: 0x000E93A0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaSet()
		{
			Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr);
			XmlSchemaSet.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "nameTable");
			XmlSchemaSet.NativeFieldInfoPtr_schemaNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "schemaNames");
			XmlSchemaSet.NativeFieldInfoPtr_schemas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "schemas");
			XmlSchemaSet.NativeFieldInfoPtr_internalEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "internalEventHandler");
			XmlSchemaSet.NativeFieldInfoPtr_eventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "eventHandler");
			XmlSchemaSet.NativeFieldInfoPtr_isCompiled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "isCompiled");
			XmlSchemaSet.NativeFieldInfoPtr_schemaLocations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "schemaLocations");
			XmlSchemaSet.NativeFieldInfoPtr_chameleonSchemas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "chameleonSchemas");
			XmlSchemaSet.NativeFieldInfoPtr_targetNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "targetNamespaces");
			XmlSchemaSet.NativeFieldInfoPtr_compileAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "compileAll");
			XmlSchemaSet.NativeFieldInfoPtr_cachedCompiledInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "cachedCompiledInfo");
			XmlSchemaSet.NativeFieldInfoPtr_readerSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "readerSettings");
			XmlSchemaSet.NativeFieldInfoPtr_schemaForSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "schemaForSchema");
			XmlSchemaSet.NativeFieldInfoPtr_compilationSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "compilationSettings");
			XmlSchemaSet.NativeFieldInfoPtr_elements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "elements");
			XmlSchemaSet.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "attributes");
			XmlSchemaSet.NativeFieldInfoPtr_schemaTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "schemaTypes");
			XmlSchemaSet.NativeFieldInfoPtr_substitutionGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "substitutionGroups");
			XmlSchemaSet.NativeFieldInfoPtr_typeExtensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "typeExtensions");
			XmlSchemaSet.NativeFieldInfoPtr_internalSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, "internalSyncObject");
			XmlSchemaSet.NativeMethodInfoPtr_get_InternalSyncObject_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669046);
			XmlSchemaSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669047);
			XmlSchemaSet.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669048);
			XmlSchemaSet.NativeMethodInfoPtr_add_ValidationEventHandler_Public_add_Void_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669049);
			XmlSchemaSet.NativeMethodInfoPtr_remove_ValidationEventHandler_Public_rem_Void_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669050);
			XmlSchemaSet.NativeMethodInfoPtr_get_IsCompiled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669051);
			XmlSchemaSet.NativeMethodInfoPtr_set_XmlResolver_Public_set_Void_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669052);
			XmlSchemaSet.NativeMethodInfoPtr_get_CompilationSettings_Public_get_XmlSchemaCompilationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669053);
			XmlSchemaSet.NativeMethodInfoPtr_set_CompilationSettings_Public_set_Void_XmlSchemaCompilationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669054);
			XmlSchemaSet.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669055);
			XmlSchemaSet.NativeMethodInfoPtr_get_GlobalElements_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669056);
			XmlSchemaSet.NativeMethodInfoPtr_get_GlobalAttributes_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669057);
			XmlSchemaSet.NativeMethodInfoPtr_get_GlobalTypes_Public_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669058);
			XmlSchemaSet.NativeMethodInfoPtr_get_SubstitutionGroups_Internal_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669059);
			XmlSchemaSet.NativeMethodInfoPtr_get_SchemaLocations_Internal_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669060);
			XmlSchemaSet.NativeMethodInfoPtr_get_TypeExtensions_Internal_get_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669061);
			XmlSchemaSet.NativeMethodInfoPtr_Add_Public_Void_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669062);
			XmlSchemaSet.NativeMethodInfoPtr_Add_Public_XmlSchema_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669063);
			XmlSchemaSet.NativeMethodInfoPtr_RemoveRecursive_Public_Boolean_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669064);
			XmlSchemaSet.NativeMethodInfoPtr_Contains_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669065);
			XmlSchemaSet.NativeMethodInfoPtr_Compile_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669066);
			XmlSchemaSet.NativeMethodInfoPtr_Reprocess_Public_XmlSchema_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669067);
			XmlSchemaSet.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_XmlSchema_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669068);
			XmlSchemaSet.NativeMethodInfoPtr_Schemas_Public_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669069);
			XmlSchemaSet.NativeMethodInfoPtr_Schemas_Public_ICollection_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669070);
			XmlSchemaSet.NativeMethodInfoPtr_Add_Private_XmlSchema_String_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669071);
			XmlSchemaSet.NativeMethodInfoPtr_Add_Internal_Void_String_XmlReader_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669072);
			XmlSchemaSet.NativeMethodInfoPtr_FindSchemaByNSAndUrl_Internal_XmlSchema_Uri_String_Il2CppReferenceArray_1_DictionaryEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669073);
			XmlSchemaSet.NativeMethodInfoPtr_AddSchemaToSet_Private_Void_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669074);
			XmlSchemaSet.NativeMethodInfoPtr_ProcessNewSubstitutionGroups_Private_Void_XmlSchemaObjectTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669075);
			XmlSchemaSet.NativeMethodInfoPtr_ResolveSubstitutionGroup_Private_Void_XmlSchemaSubstitutionGroup_XmlSchemaObjectTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669076);
			XmlSchemaSet.NativeMethodInfoPtr_Remove_Internal_XmlSchema_XmlSchema_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669077);
			XmlSchemaSet.NativeMethodInfoPtr_ClearTables_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669078);
			XmlSchemaSet.NativeMethodInfoPtr_PreprocessSchema_Internal_Boolean_byref_XmlSchema_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669079);
			XmlSchemaSet.NativeMethodInfoPtr_ParseSchema_Internal_XmlSchema_String_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669080);
			XmlSchemaSet.NativeMethodInfoPtr_CopyFromCompiledSet_Internal_Void_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669081);
			XmlSchemaSet.NativeMethodInfoPtr_get_CompiledInfo_Internal_get_SchemaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669082);
			XmlSchemaSet.NativeMethodInfoPtr_get_ReaderSettings_Internal_get_XmlReaderSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669083);
			XmlSchemaSet.NativeMethodInfoPtr_GetResolver_Internal_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669084);
			XmlSchemaSet.NativeMethodInfoPtr_GetEventHandler_Internal_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669085);
			XmlSchemaSet.NativeMethodInfoPtr_GetSchemaNames_Internal_SchemaNames_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669086);
			XmlSchemaSet.NativeMethodInfoPtr_IsSchemaLoaded_Internal_Boolean_Uri_String_byref_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669087);
			XmlSchemaSet.NativeMethodInfoPtr_GetSchemaByUri_Internal_Boolean_Uri_byref_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669088);
			XmlSchemaSet.NativeMethodInfoPtr_GetTargetNamespace_Internal_String_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669089);
			XmlSchemaSet.NativeMethodInfoPtr_get_SortedSchemas_Internal_get_SortedList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669090);
			XmlSchemaSet.NativeMethodInfoPtr_RemoveSchemaFromCaches_Private_Void_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669091);
			XmlSchemaSet.NativeMethodInfoPtr_RemoveSchemaFromGlobalTables_Private_Void_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669092);
			XmlSchemaSet.NativeMethodInfoPtr_AddToTable_Private_Boolean_XmlSchemaObjectTable_XmlQualifiedName_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669093);
			XmlSchemaSet.NativeMethodInfoPtr_VerifyTables_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669094);
			XmlSchemaSet.NativeMethodInfoPtr_InternalValidationCallback_Private_Void_Object_ValidationEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669095);
			XmlSchemaSet.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSet>.NativeClassPtr, 100669096);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlSchemaSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x000EB75C File Offset: 0x000E995C
		// (set) Token: 0x06002BE8 RID: 11240 RVA: 0x000EB790 File Offset: 0x000E9990
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x000EB7B8 File Offset: 0x000E99B8
		// (set) Token: 0x06002BEA RID: 11242 RVA: 0x000EB7EC File Offset: 0x000E99EC
		public unsafe SchemaNames schemaNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaNames>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x000EB814 File Offset: 0x000E9A14
		// (set) Token: 0x06002BEC RID: 11244 RVA: 0x000EB848 File Offset: 0x000E9A48
		public unsafe SortedList schemas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x000EB870 File Offset: 0x000E9A70
		// (set) Token: 0x06002BEE RID: 11246 RVA: 0x000EB8A4 File Offset: 0x000E9AA4
		public unsafe ValidationEventHandler internalEventHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_internalEventHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValidationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_internalEventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06002BEF RID: 11247 RVA: 0x000EB8CC File Offset: 0x000E9ACC
		// (set) Token: 0x06002BF0 RID: 11248 RVA: 0x000EB900 File Offset: 0x000E9B00
		public unsafe ValidationEventHandler eventHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_eventHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValidationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_eventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06002BF1 RID: 11249 RVA: 0x000EB928 File Offset: 0x000E9B28
		// (set) Token: 0x06002BF2 RID: 11250 RVA: 0x000EB950 File Offset: 0x000E9B50
		public unsafe bool isCompiled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_isCompiled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_isCompiled)) = value;
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000EB974 File Offset: 0x000E9B74
		// (set) Token: 0x06002BF4 RID: 11252 RVA: 0x000EB9A8 File Offset: 0x000E9BA8
		public unsafe Hashtable schemaLocations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaLocations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaLocations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x000EB9D0 File Offset: 0x000E9BD0
		// (set) Token: 0x06002BF6 RID: 11254 RVA: 0x000EBA04 File Offset: 0x000E9C04
		public unsafe Hashtable chameleonSchemas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_chameleonSchemas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_chameleonSchemas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x000EBA2C File Offset: 0x000E9C2C
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x000EBA60 File Offset: 0x000E9C60
		public unsafe Hashtable targetNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_targetNamespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_targetNamespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x000EBA88 File Offset: 0x000E9C88
		// (set) Token: 0x06002BFA RID: 11258 RVA: 0x000EBAB0 File Offset: 0x000E9CB0
		public unsafe bool compileAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_compileAll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_compileAll)) = value;
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x000EBAD4 File Offset: 0x000E9CD4
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x000EBB08 File Offset: 0x000E9D08
		public unsafe SchemaInfo cachedCompiledInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_cachedCompiledInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_cachedCompiledInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x000EBB30 File Offset: 0x000E9D30
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x000EBB64 File Offset: 0x000E9D64
		public unsafe XmlReaderSettings readerSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_readerSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReaderSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_readerSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x000EBB8C File Offset: 0x000E9D8C
		// (set) Token: 0x06002C00 RID: 11264 RVA: 0x000EBBC0 File Offset: 0x000E9DC0
		public unsafe XmlSchema schemaForSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaForSchema);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaForSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x000EBBE8 File Offset: 0x000E9DE8
		// (set) Token: 0x06002C02 RID: 11266 RVA: 0x000EBC1C File Offset: 0x000E9E1C
		public unsafe XmlSchemaCompilationSettings compilationSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_compilationSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaCompilationSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_compilationSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x000EBC44 File Offset: 0x000E9E44
		// (set) Token: 0x06002C04 RID: 11268 RVA: 0x000EBC78 File Offset: 0x000E9E78
		public unsafe XmlSchemaObjectTable elements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_elements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_elements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x000EBCA0 File Offset: 0x000E9EA0
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x000EBCD4 File Offset: 0x000E9ED4
		public unsafe XmlSchemaObjectTable attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x000EBCFC File Offset: 0x000E9EFC
		// (set) Token: 0x06002C08 RID: 11272 RVA: 0x000EBD30 File Offset: 0x000E9F30
		public unsafe XmlSchemaObjectTable schemaTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_schemaTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x000EBD58 File Offset: 0x000E9F58
		// (set) Token: 0x06002C0A RID: 11274 RVA: 0x000EBD8C File Offset: 0x000E9F8C
		public unsafe XmlSchemaObjectTable substitutionGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_substitutionGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_substitutionGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06002C0B RID: 11275 RVA: 0x000EBDB4 File Offset: 0x000E9FB4
		// (set) Token: 0x06002C0C RID: 11276 RVA: 0x000EBDE8 File Offset: 0x000E9FE8
		public unsafe XmlSchemaObjectTable typeExtensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_typeExtensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_typeExtensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06002C0D RID: 11277 RVA: 0x000EBE10 File Offset: 0x000EA010
		// (set) Token: 0x06002C0E RID: 11278 RVA: 0x000EBE44 File Offset: 0x000EA044
		public unsafe Object internalSyncObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_internalSyncObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSet.NativeFieldInfoPtr_internalSyncObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002214 RID: 8724
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x04002215 RID: 8725
		private static readonly IntPtr NativeFieldInfoPtr_schemaNames;

		// Token: 0x04002216 RID: 8726
		private static readonly IntPtr NativeFieldInfoPtr_schemas;

		// Token: 0x04002217 RID: 8727
		private static readonly IntPtr NativeFieldInfoPtr_internalEventHandler;

		// Token: 0x04002218 RID: 8728
		private static readonly IntPtr NativeFieldInfoPtr_eventHandler;

		// Token: 0x04002219 RID: 8729
		private static readonly IntPtr NativeFieldInfoPtr_isCompiled;

		// Token: 0x0400221A RID: 8730
		private static readonly IntPtr NativeFieldInfoPtr_schemaLocations;

		// Token: 0x0400221B RID: 8731
		private static readonly IntPtr NativeFieldInfoPtr_chameleonSchemas;

		// Token: 0x0400221C RID: 8732
		private static readonly IntPtr NativeFieldInfoPtr_targetNamespaces;

		// Token: 0x0400221D RID: 8733
		private static readonly IntPtr NativeFieldInfoPtr_compileAll;

		// Token: 0x0400221E RID: 8734
		private static readonly IntPtr NativeFieldInfoPtr_cachedCompiledInfo;

		// Token: 0x0400221F RID: 8735
		private static readonly IntPtr NativeFieldInfoPtr_readerSettings;

		// Token: 0x04002220 RID: 8736
		private static readonly IntPtr NativeFieldInfoPtr_schemaForSchema;

		// Token: 0x04002221 RID: 8737
		private static readonly IntPtr NativeFieldInfoPtr_compilationSettings;

		// Token: 0x04002222 RID: 8738
		private static readonly IntPtr NativeFieldInfoPtr_elements;

		// Token: 0x04002223 RID: 8739
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x04002224 RID: 8740
		private static readonly IntPtr NativeFieldInfoPtr_schemaTypes;

		// Token: 0x04002225 RID: 8741
		private static readonly IntPtr NativeFieldInfoPtr_substitutionGroups;

		// Token: 0x04002226 RID: 8742
		private static readonly IntPtr NativeFieldInfoPtr_typeExtensions;

		// Token: 0x04002227 RID: 8743
		private static readonly IntPtr NativeFieldInfoPtr_internalSyncObject;

		// Token: 0x04002228 RID: 8744
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSyncObject_Internal_get_Object_0;

		// Token: 0x04002229 RID: 8745
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400222A RID: 8746
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_0;

		// Token: 0x0400222B RID: 8747
		private static readonly IntPtr NativeMethodInfoPtr_add_ValidationEventHandler_Public_add_Void_ValidationEventHandler_0;

		// Token: 0x0400222C RID: 8748
		private static readonly IntPtr NativeMethodInfoPtr_remove_ValidationEventHandler_Public_rem_Void_ValidationEventHandler_0;

		// Token: 0x0400222D RID: 8749
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompiled_Public_get_Boolean_0;

		// Token: 0x0400222E RID: 8750
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlResolver_Public_set_Void_XmlResolver_0;

		// Token: 0x0400222F RID: 8751
		private static readonly IntPtr NativeMethodInfoPtr_get_CompilationSettings_Public_get_XmlSchemaCompilationSettings_0;

		// Token: 0x04002230 RID: 8752
		private static readonly IntPtr NativeMethodInfoPtr_set_CompilationSettings_Public_set_Void_XmlSchemaCompilationSettings_0;

		// Token: 0x04002231 RID: 8753
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04002232 RID: 8754
		private static readonly IntPtr NativeMethodInfoPtr_get_GlobalElements_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04002233 RID: 8755
		private static readonly IntPtr NativeMethodInfoPtr_get_GlobalAttributes_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04002234 RID: 8756
		private static readonly IntPtr NativeMethodInfoPtr_get_GlobalTypes_Public_get_XmlSchemaObjectTable_0;

		// Token: 0x04002235 RID: 8757
		private static readonly IntPtr NativeMethodInfoPtr_get_SubstitutionGroups_Internal_get_XmlSchemaObjectTable_0;

		// Token: 0x04002236 RID: 8758
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaLocations_Internal_get_Hashtable_0;

		// Token: 0x04002237 RID: 8759
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeExtensions_Internal_get_XmlSchemaObjectTable_0;

		// Token: 0x04002238 RID: 8760
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_XmlSchemaSet_0;

		// Token: 0x04002239 RID: 8761
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_XmlSchema_XmlSchema_0;

		// Token: 0x0400223A RID: 8762
		private static readonly IntPtr NativeMethodInfoPtr_RemoveRecursive_Public_Boolean_XmlSchema_0;

		// Token: 0x0400223B RID: 8763
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_String_0;

		// Token: 0x0400223C RID: 8764
		private static readonly IntPtr NativeMethodInfoPtr_Compile_Public_Void_0;

		// Token: 0x0400223D RID: 8765
		private static readonly IntPtr NativeMethodInfoPtr_Reprocess_Public_XmlSchema_XmlSchema_0;

		// Token: 0x0400223E RID: 8766
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_XmlSchema_Int32_0;

		// Token: 0x0400223F RID: 8767
		private static readonly IntPtr NativeMethodInfoPtr_Schemas_Public_ICollection_0;

		// Token: 0x04002240 RID: 8768
		private static readonly IntPtr NativeMethodInfoPtr_Schemas_Public_ICollection_String_0;

		// Token: 0x04002241 RID: 8769
		private static readonly IntPtr NativeMethodInfoPtr_Add_Private_XmlSchema_String_XmlSchema_0;

		// Token: 0x04002242 RID: 8770
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_String_XmlReader_Hashtable_0;

		// Token: 0x04002243 RID: 8771
		private static readonly IntPtr NativeMethodInfoPtr_FindSchemaByNSAndUrl_Internal_XmlSchema_Uri_String_Il2CppReferenceArray_1_DictionaryEntry_0;

		// Token: 0x04002244 RID: 8772
		private static readonly IntPtr NativeMethodInfoPtr_AddSchemaToSet_Private_Void_XmlSchema_0;

		// Token: 0x04002245 RID: 8773
		private static readonly IntPtr NativeMethodInfoPtr_ProcessNewSubstitutionGroups_Private_Void_XmlSchemaObjectTable_Boolean_0;

		// Token: 0x04002246 RID: 8774
		private static readonly IntPtr NativeMethodInfoPtr_ResolveSubstitutionGroup_Private_Void_XmlSchemaSubstitutionGroup_XmlSchemaObjectTable_0;

		// Token: 0x04002247 RID: 8775
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Internal_XmlSchema_XmlSchema_Boolean_0;

		// Token: 0x04002248 RID: 8776
		private static readonly IntPtr NativeMethodInfoPtr_ClearTables_Private_Void_0;

		// Token: 0x04002249 RID: 8777
		private static readonly IntPtr NativeMethodInfoPtr_PreprocessSchema_Internal_Boolean_byref_XmlSchema_String_0;

		// Token: 0x0400224A RID: 8778
		private static readonly IntPtr NativeMethodInfoPtr_ParseSchema_Internal_XmlSchema_String_XmlReader_0;

		// Token: 0x0400224B RID: 8779
		private static readonly IntPtr NativeMethodInfoPtr_CopyFromCompiledSet_Internal_Void_XmlSchemaSet_0;

		// Token: 0x0400224C RID: 8780
		private static readonly IntPtr NativeMethodInfoPtr_get_CompiledInfo_Internal_get_SchemaInfo_0;

		// Token: 0x0400224D RID: 8781
		private static readonly IntPtr NativeMethodInfoPtr_get_ReaderSettings_Internal_get_XmlReaderSettings_0;

		// Token: 0x0400224E RID: 8782
		private static readonly IntPtr NativeMethodInfoPtr_GetResolver_Internal_XmlResolver_0;

		// Token: 0x0400224F RID: 8783
		private static readonly IntPtr NativeMethodInfoPtr_GetEventHandler_Internal_ValidationEventHandler_0;

		// Token: 0x04002250 RID: 8784
		private static readonly IntPtr NativeMethodInfoPtr_GetSchemaNames_Internal_SchemaNames_XmlNameTable_0;

		// Token: 0x04002251 RID: 8785
		private static readonly IntPtr NativeMethodInfoPtr_IsSchemaLoaded_Internal_Boolean_Uri_String_byref_XmlSchema_0;

		// Token: 0x04002252 RID: 8786
		private static readonly IntPtr NativeMethodInfoPtr_GetSchemaByUri_Internal_Boolean_Uri_byref_XmlSchema_0;

		// Token: 0x04002253 RID: 8787
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetNamespace_Internal_String_XmlSchema_0;

		// Token: 0x04002254 RID: 8788
		private static readonly IntPtr NativeMethodInfoPtr_get_SortedSchemas_Internal_get_SortedList_0;

		// Token: 0x04002255 RID: 8789
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSchemaFromCaches_Private_Void_XmlSchema_0;

		// Token: 0x04002256 RID: 8790
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSchemaFromGlobalTables_Private_Void_XmlSchema_0;

		// Token: 0x04002257 RID: 8791
		private static readonly IntPtr NativeMethodInfoPtr_AddToTable_Private_Boolean_XmlSchemaObjectTable_XmlQualifiedName_XmlSchemaObject_0;

		// Token: 0x04002258 RID: 8792
		private static readonly IntPtr NativeMethodInfoPtr_VerifyTables_Private_Void_0;

		// Token: 0x04002259 RID: 8793
		private static readonly IntPtr NativeMethodInfoPtr_InternalValidationCallback_Private_Void_Object_ValidationEventArgs_0;

		// Token: 0x0400225A RID: 8794
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0;
	}
}
