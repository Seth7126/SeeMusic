using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x020000A2 RID: 162
	public sealed class XmlTreeGen : Object
	{
		// Token: 0x06000D14 RID: 3348 RVA: 0x0004CCB4 File Offset: 0x0004AEB4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 703259, RefRangeEnd = 703268, XrefRangeStart = 703249, XrefRangeEnd = 703259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTreeGen(SchemaFormat format)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr__ctor_Internal_Void_SchemaFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0004CD14 File Offset: 0x0004AF14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 703268, XrefRangeEnd = 703269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddExtendedProperties(PropertyCollection props, XmlElement node)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AddExtendedProperties_Internal_Static_Void_PropertyCollection_XmlElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0004CD78 File Offset: 0x0004AF78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 703365, RefRangeEnd = 703370, XrefRangeStart = 703269, XrefRangeEnd = 703365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddExtendedProperties(PropertyCollection props, XmlElement node, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AddExtendedProperties_Internal_Static_Void_PropertyCollection_XmlElement_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0004CDF4 File Offset: 0x0004AFF4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 703384, RefRangeEnd = 703388, XrefRangeStart = 703370, XrefRangeEnd = 703384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddXdoProperties(Object instance, XmlElement root, XmlDocument xd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AddXdoProperties_Internal_Void_Object_XmlElement_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0004CE80 File Offset: 0x0004B080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 703491, RefRangeEnd = 703492, XrefRangeStart = 703388, XrefRangeEnd = 703491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddXdoProperty(PropertyDescriptor pd, Object instance, XmlElement root, XmlDocument xd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AddXdoProperty_Internal_Void_PropertyDescriptor_Object_XmlElement_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0004CF24 File Offset: 0x0004B124
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 703742, RefRangeEnd = 703745, XrefRangeStart = 703492, XrefRangeEnd = 703742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string XmlDataTypeName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_XmlDataTypeName_Internal_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0004CF78 File Offset: 0x0004B178
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 703779, RefRangeEnd = 703783, XrefRangeStart = 703745, XrefRangeEnd = 703779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateConstraintNames(DataTable table, bool fromTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromTable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0004CFE4 File Offset: 0x0004B1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 703783, XrefRangeEnd = 703788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateConstraintNames(ArrayList tables)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tables);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0004D040 File Offset: 0x0004B240
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 703809, RefRangeEnd = 703810, XrefRangeStart = 703788, XrefRangeEnd = 703809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateConstraintNames(DataSet ds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0004D09C File Offset: 0x0004B29C
		[CallerCount(0)]
		public unsafe static bool _PropsNotEmpty(PropertyCollection props)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr__PropsNotEmpty_Private_Static_Boolean_PropertyCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0004D0F4 File Offset: 0x0004B2F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 703815, RefRangeEnd = 703816, XrefRangeStart = 703810, XrefRangeEnd = 703815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HaveExtendedProperties(DataSet ds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HaveExtendedProperties_Private_Boolean_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0004D15C File Offset: 0x0004B35C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 703844, RefRangeEnd = 703847, XrefRangeStart = 703816, XrefRangeEnd = 703844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSchemaRoot(XmlDocument xd, XmlElement rootSchema, string targetNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rootSchema);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetNamespace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_WriteSchemaRoot_Internal_Void_XmlDocument_XmlElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0004D1E8 File Offset: 0x0004B3E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 703851, RefRangeEnd = 703855, XrefRangeStart = 703847, XrefRangeEnd = 703851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateColumnMapping(Type columnType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columnType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_ValidateColumnMapping_Internal_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0004D234 File Offset: 0x0004B434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 703876, RefRangeEnd = 703877, XrefRangeStart = 703855, XrefRangeEnd = 703876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupAutoGenerated(DataSet ds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0004D290 File Offset: 0x0004B490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 703877, XrefRangeEnd = 703883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupAutoGenerated(ArrayList dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0004D2EC File Offset: 0x0004B4EC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 703958, RefRangeEnd = 703962, XrefRangeStart = 703883, XrefRangeEnd = 703958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupAutoGenerated(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x0004D348 File Offset: 0x0004B548
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 703984, RefRangeEnd = 703986, XrefRangeStart = 703962, XrefRangeEnd = 703984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTablesHierarchy(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0004D3A4 File Offset: 0x0004B5A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 704008, RefRangeEnd = 704010, XrefRangeStart = 703986, XrefRangeEnd = 704008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRelations(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_CreateRelations_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0004D400 File Offset: 0x0004B600
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704026, RefRangeEnd = 704027, XrefRangeStart = 704010, XrefRangeEnd = 704026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataTable> CreateToplevelTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_CreateToplevelTables_Private_Il2CppReferenceArray_1_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataTable>>(intPtr3) : null;
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0004D458 File Offset: 0x0004B658
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 704370, RefRangeEnd = 704374, XrefRangeStart = 704027, XrefRangeEnd = 704370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SchemaTree(XmlDocument xd, XmlWriter xmlWriter, DataSet ds, DataTable dt, bool writeHierarchy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ds);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SchemaTree_Internal_Void_XmlDocument_XmlWriter_DataSet_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0004D50C File Offset: 0x0004B70C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704430, RefRangeEnd = 704431, XrefRangeStart = 704374, XrefRangeEnd = 704430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement SchemaTree(XmlDocument xd, DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SchemaTree_Internal_XmlElement_XmlDocument_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0004D594 File Offset: 0x0004B794
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 704519, RefRangeEnd = 704522, XrefRangeStart = 704431, XrefRangeEnd = 704519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement FillDataSetElement(XmlDocument xd, DataSet ds, DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ds);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_FillDataSetElement_Internal_XmlElement_XmlDocument_DataSet_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0004D634 File Offset: 0x0004B834
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 704546, RefRangeEnd = 704551, XrefRangeStart = 704522, XrefRangeEnd = 704546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPath(XmlWriter xw)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xw);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SetPath_Internal_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0004D690 File Offset: 0x0004B890
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 704567, RefRangeEnd = 704570, XrefRangeStart = 704551, XrefRangeEnd = 704567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(DataSet ds, XmlWriter xw)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xw);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x0004D704 File Offset: 0x0004B904
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 704577, RefRangeEnd = 704579, XrefRangeStart = 704570, XrefRangeEnd = 704577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(DataTable dt, XmlWriter xw)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xw);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataTable_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x0004D778 File Offset: 0x0004B978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 704579, XrefRangeEnd = 704595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(DataSet ds, DataTable dt, XmlWriter xw)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xw);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0004D804 File Offset: 0x0004BA04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 704611, RefRangeEnd = 704613, XrefRangeStart = 704595, XrefRangeEnd = 704611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(DataSet ds, DataTable dt, XmlWriter xw, bool writeHierarchy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xw);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0004D8A0 File Offset: 0x0004BAA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704630, RefRangeEnd = 704631, XrefRangeStart = 704613, XrefRangeEnd = 704630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Save(DataSet ds, DataTable dt, XmlWriter xw, bool writeHierarchy, Converter<Type, string> multipleTargetConverter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xw);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(multipleTargetConverter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_Boolean_Converter_2_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0004D954 File Offset: 0x0004BB54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704703, RefRangeEnd = 704704, XrefRangeStart = 704631, XrefRangeEnd = 704703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement HandleRelation(DataRelation rel, XmlDocument dc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HandleRelation_Internal_XmlElement_DataRelation_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0004D9DC File Offset: 0x0004BBDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 704704, XrefRangeEnd = 704709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlElement FindSimpleType(XmlElement schema, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_FindSimpleType_Private_Static_XmlElement_XmlElement_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0004DA54 File Offset: 0x0004BC54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 704736, RefRangeEnd = 704739, XrefRangeStart = 704709, XrefRangeEnd = 704736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement GetSchema(string NamespaceURI)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(NamespaceURI);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_GetSchema_Internal_XmlElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0004DAC4 File Offset: 0x0004BCC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704757, RefRangeEnd = 704758, XrefRangeStart = 704739, XrefRangeEnd = 704757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleColumnType(DataColumn col, XmlDocument dc, XmlElement root, XmlElement schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HandleColumnType_Internal_Void_DataColumn_XmlDocument_XmlElement_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0004DB68 File Offset: 0x0004BD68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704850, RefRangeEnd = 704851, XrefRangeStart = 704758, XrefRangeEnd = 704850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddColumnProperties(DataColumn col, XmlElement root)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(root);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AddColumnProperties_Internal_Void_DataColumn_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0004DBDC File Offset: 0x0004BDDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 704857, RefRangeEnd = 704858, XrefRangeStart = 704851, XrefRangeEnd = 704857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string FindTargetNamespace(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_FindTargetNamespace_Private_String_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0004DC40 File Offset: 0x0004BE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 704858, XrefRangeEnd = 705018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement HandleColumn(DataColumn col, XmlDocument dc, XmlElement schema, bool fWriteOrdinal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fWriteOrdinal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HandleColumn_Internal_XmlElement_DataColumn_XmlDocument_XmlElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0004DCF0 File Offset: 0x0004BEF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705018, XrefRangeEnd = 705021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TranslateAcceptRejectRule(AcceptRejectRule rule)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rule;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_TranslateAcceptRejectRule_Internal_Static_String_AcceptRejectRule_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0004DD40 File Offset: 0x0004BF40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705021, XrefRangeEnd = 705025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TranslateRule(Rule rule)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rule;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_TranslateRule_Internal_Static_String_Rule_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0004DD90 File Offset: 0x0004BF90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705029, RefRangeEnd = 705030, XrefRangeStart = 705025, XrefRangeEnd = 705029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendChildWithoutRef(XmlElement node, string Namespace, XmlElement el, string refString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(Namespace);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(el);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(refString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AppendChildWithoutRef_Internal_Void_XmlElement_String_XmlElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0004DE34 File Offset: 0x0004C034
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 705052, RefRangeEnd = 705054, XrefRangeStart = 705030, XrefRangeEnd = 705052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement FindTypeNode(XmlElement node, string strType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_FindTypeNode_Internal_XmlElement_XmlElement_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0004DEBC File Offset: 0x0004C0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705054, XrefRangeEnd = 705055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement HandleTable(DataTable table, XmlDocument dc, XmlElement schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HandleTable_Internal_XmlElement_DataTable_XmlDocument_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0004DF5C File Offset: 0x0004C15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705055, XrefRangeEnd = 705069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasMixedColumns(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HasMixedColumns_Private_Boolean_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0004DFC4 File Offset: 0x0004C1C4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 705115, RefRangeEnd = 705121, XrefRangeStart = 705069, XrefRangeEnd = 705115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AutoGenerated(DataColumn col)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_DataColumn_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0004E01C File Offset: 0x0004C21C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705126, RefRangeEnd = 705127, XrefRangeStart = 705121, XrefRangeEnd = 705126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AutoGenerated(DataRelation rel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_DataRelation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0004E074 File Offset: 0x0004C274
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 705132, RefRangeEnd = 705135, XrefRangeStart = 705127, XrefRangeEnd = 705132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AutoGenerated(UniqueConstraint unique)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unique);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_UniqueConstraint_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0004E0CC File Offset: 0x0004C2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 705135, XrefRangeEnd = 705136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AutoGenerated(ForeignKeyConstraint fk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Private_Boolean_ForeignKeyConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0004E134 File Offset: 0x0004C334
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 705147, RefRangeEnd = 705151, XrefRangeStart = 705136, XrefRangeEnd = 705147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AutoGenerated(ForeignKeyConstraint fk, bool checkRelation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkRelation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_ForeignKeyConstraint_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0004E1A0 File Offset: 0x0004C3A0
		[CallerCount(0)]
		public unsafe bool IsAutoGenerated(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_IsAutoGenerated_Private_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0004E208 File Offset: 0x0004C408
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 705257, RefRangeEnd = 705260, XrefRangeStart = 705151, XrefRangeEnd = 705257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlElement HandleTable(DataTable table, XmlDocument dc, XmlElement schema, bool genNested)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref genNested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_HandleTable_Internal_XmlElement_DataTable_XmlDocument_XmlElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr3) : null;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0004E2B8 File Offset: 0x0004C4B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 705278, RefRangeEnd = 705279, XrefRangeStart = 705260, XrefRangeEnd = 705278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMSDataAttribute(XmlElement root, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTreeGen.NativeMethodInfoPtr_SetMSDataAttribute_Private_Void_XmlElement_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0004E32C File Offset: 0x0004C52C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTreeGen()
		{
			Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XmlTreeGen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr);
			XmlTreeGen.NativeFieldInfoPtr__constraintNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_constraintNames");
			XmlTreeGen.NativeFieldInfoPtr__namespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_namespaces");
			XmlTreeGen.NativeFieldInfoPtr__autogenerated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_autogenerated");
			XmlTreeGen.NativeFieldInfoPtr__prefixes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_prefixes");
			XmlTreeGen.NativeFieldInfoPtr__ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_ds");
			XmlTreeGen.NativeFieldInfoPtr__tables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_tables");
			XmlTreeGen.NativeFieldInfoPtr__relations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_relations");
			XmlTreeGen.NativeFieldInfoPtr__dc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_dc");
			XmlTreeGen.NativeFieldInfoPtr__sRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_sRoot");
			XmlTreeGen.NativeFieldInfoPtr__prefixCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_prefixCount");
			XmlTreeGen.NativeFieldInfoPtr__schFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_schFormat");
			XmlTreeGen.NativeFieldInfoPtr__filePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_filePath");
			XmlTreeGen.NativeFieldInfoPtr__fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_fileName");
			XmlTreeGen.NativeFieldInfoPtr__fileExt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_fileExt");
			XmlTreeGen.NativeFieldInfoPtr__dsElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_dsElement");
			XmlTreeGen.NativeFieldInfoPtr__constraintSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_constraintSeparator");
			XmlTreeGen.NativeFieldInfoPtr__targetConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, "_targetConverter");
			XmlTreeGen.NativeMethodInfoPtr__ctor_Internal_Void_SchemaFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665276);
			XmlTreeGen.NativeMethodInfoPtr_AddExtendedProperties_Internal_Static_Void_PropertyCollection_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665277);
			XmlTreeGen.NativeMethodInfoPtr_AddExtendedProperties_Internal_Static_Void_PropertyCollection_XmlElement_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665278);
			XmlTreeGen.NativeMethodInfoPtr_AddXdoProperties_Internal_Void_Object_XmlElement_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665279);
			XmlTreeGen.NativeMethodInfoPtr_AddXdoProperty_Internal_Void_PropertyDescriptor_Object_XmlElement_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665280);
			XmlTreeGen.NativeMethodInfoPtr_XmlDataTypeName_Internal_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665281);
			XmlTreeGen.NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665282);
			XmlTreeGen.NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665283);
			XmlTreeGen.NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665284);
			XmlTreeGen.NativeMethodInfoPtr__PropsNotEmpty_Private_Static_Boolean_PropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665285);
			XmlTreeGen.NativeMethodInfoPtr_HaveExtendedProperties_Private_Boolean_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665286);
			XmlTreeGen.NativeMethodInfoPtr_WriteSchemaRoot_Internal_Void_XmlDocument_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665287);
			XmlTreeGen.NativeMethodInfoPtr_ValidateColumnMapping_Internal_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665288);
			XmlTreeGen.NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665289);
			XmlTreeGen.NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665290);
			XmlTreeGen.NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665291);
			XmlTreeGen.NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665292);
			XmlTreeGen.NativeMethodInfoPtr_CreateRelations_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665293);
			XmlTreeGen.NativeMethodInfoPtr_CreateToplevelTables_Private_Il2CppReferenceArray_1_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665294);
			XmlTreeGen.NativeMethodInfoPtr_SchemaTree_Internal_Void_XmlDocument_XmlWriter_DataSet_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665295);
			XmlTreeGen.NativeMethodInfoPtr_SchemaTree_Internal_XmlElement_XmlDocument_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665296);
			XmlTreeGen.NativeMethodInfoPtr_FillDataSetElement_Internal_XmlElement_XmlDocument_DataSet_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665297);
			XmlTreeGen.NativeMethodInfoPtr_SetPath_Internal_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665298);
			XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665299);
			XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataTable_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665300);
			XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665301);
			XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665302);
			XmlTreeGen.NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_Boolean_Converter_2_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665303);
			XmlTreeGen.NativeMethodInfoPtr_HandleRelation_Internal_XmlElement_DataRelation_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665304);
			XmlTreeGen.NativeMethodInfoPtr_FindSimpleType_Private_Static_XmlElement_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665305);
			XmlTreeGen.NativeMethodInfoPtr_GetSchema_Internal_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665306);
			XmlTreeGen.NativeMethodInfoPtr_HandleColumnType_Internal_Void_DataColumn_XmlDocument_XmlElement_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665307);
			XmlTreeGen.NativeMethodInfoPtr_AddColumnProperties_Internal_Void_DataColumn_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665308);
			XmlTreeGen.NativeMethodInfoPtr_FindTargetNamespace_Private_String_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665309);
			XmlTreeGen.NativeMethodInfoPtr_HandleColumn_Internal_XmlElement_DataColumn_XmlDocument_XmlElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665310);
			XmlTreeGen.NativeMethodInfoPtr_TranslateAcceptRejectRule_Internal_Static_String_AcceptRejectRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665311);
			XmlTreeGen.NativeMethodInfoPtr_TranslateRule_Internal_Static_String_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665312);
			XmlTreeGen.NativeMethodInfoPtr_AppendChildWithoutRef_Internal_Void_XmlElement_String_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665313);
			XmlTreeGen.NativeMethodInfoPtr_FindTypeNode_Internal_XmlElement_XmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665314);
			XmlTreeGen.NativeMethodInfoPtr_HandleTable_Internal_XmlElement_DataTable_XmlDocument_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665315);
			XmlTreeGen.NativeMethodInfoPtr_HasMixedColumns_Private_Boolean_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665316);
			XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665317);
			XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665318);
			XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_UniqueConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665319);
			XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Private_Boolean_ForeignKeyConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665320);
			XmlTreeGen.NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_ForeignKeyConstraint_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665321);
			XmlTreeGen.NativeMethodInfoPtr_IsAutoGenerated_Private_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665322);
			XmlTreeGen.NativeMethodInfoPtr_HandleTable_Internal_XmlElement_DataTable_XmlDocument_XmlElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665323);
			XmlTreeGen.NativeMethodInfoPtr_SetMSDataAttribute_Private_Void_XmlElement_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTreeGen>.NativeClassPtr, 100665324);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x000022B0 File Offset: 0x000004B0
		public XmlTreeGen(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0004E884 File Offset: 0x0004CA84
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x0004E8B8 File Offset: 0x0004CAB8
		public unsafe ArrayList _constraintNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__constraintNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__constraintNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0004E8E0 File Offset: 0x0004CAE0
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x0004E914 File Offset: 0x0004CB14
		public unsafe Hashtable _namespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__namespaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__namespaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0004E93C File Offset: 0x0004CB3C
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x0004E970 File Offset: 0x0004CB70
		public unsafe Hashtable _autogenerated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__autogenerated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__autogenerated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0004E998 File Offset: 0x0004CB98
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x0004E9CC File Offset: 0x0004CBCC
		public unsafe Hashtable _prefixes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__prefixes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__prefixes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0004E9F4 File Offset: 0x0004CBF4
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0004EA28 File Offset: 0x0004CC28
		public unsafe DataSet _ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__ds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__ds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0004EA50 File Offset: 0x0004CC50
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0004EA84 File Offset: 0x0004CC84
		public unsafe ArrayList _tables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__tables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__tables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0004EAAC File Offset: 0x0004CCAC
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0004EAE0 File Offset: 0x0004CCE0
		public unsafe ArrayList _relations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__relations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__relations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0004EB08 File Offset: 0x0004CD08
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x0004EB3C File Offset: 0x0004CD3C
		public unsafe XmlDocument _dc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__dc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__dc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x0004EB64 File Offset: 0x0004CD64
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x0004EB98 File Offset: 0x0004CD98
		public unsafe XmlElement _sRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__sRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__sRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x0004EBC0 File Offset: 0x0004CDC0
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x0004EBE8 File Offset: 0x0004CDE8
		public unsafe int _prefixCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__prefixCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__prefixCount)) = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x0004EC0C File Offset: 0x0004CE0C
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x0004EC34 File Offset: 0x0004CE34
		public unsafe SchemaFormat _schFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__schFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__schFormat)) = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x0004EC58 File Offset: 0x0004CE58
		// (set) Token: 0x06000D5E RID: 3422 RVA: 0x0004EC81 File Offset: 0x0004CE81
		public unsafe string _filePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__filePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__filePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0004ECA8 File Offset: 0x0004CEA8
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x0004ECD1 File Offset: 0x0004CED1
		public unsafe string _fileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__fileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__fileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0004ECF8 File Offset: 0x0004CEF8
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x0004ED21 File Offset: 0x0004CF21
		public unsafe string _fileExt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__fileExt);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__fileExt), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0004ED48 File Offset: 0x0004CF48
		// (set) Token: 0x06000D64 RID: 3428 RVA: 0x0004ED7C File Offset: 0x0004CF7C
		public unsafe XmlElement _dsElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__dsElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__dsElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x0004EDA4 File Offset: 0x0004CFA4
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x0004EDD8 File Offset: 0x0004CFD8
		public unsafe XmlElement _constraintSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__constraintSeparator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__constraintSeparator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x0004EE00 File Offset: 0x0004D000
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x0004EE34 File Offset: 0x0004D034
		public unsafe Converter<Type, string> _targetConverter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__targetConverter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Converter<Type, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTreeGen.NativeFieldInfoPtr__targetConverter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeFieldInfoPtr__constraintNames;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeFieldInfoPtr__namespaces;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeFieldInfoPtr__autogenerated;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeFieldInfoPtr__prefixes;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeFieldInfoPtr__ds;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeFieldInfoPtr__tables;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeFieldInfoPtr__relations;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeFieldInfoPtr__dc;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeFieldInfoPtr__sRoot;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeFieldInfoPtr__prefixCount;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeFieldInfoPtr__schFormat;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeFieldInfoPtr__filePath;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeFieldInfoPtr__fileName;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeFieldInfoPtr__fileExt;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeFieldInfoPtr__dsElement;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeFieldInfoPtr__constraintSeparator;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeFieldInfoPtr__targetConverter;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SchemaFormat_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_AddExtendedProperties_Internal_Static_Void_PropertyCollection_XmlElement_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_AddExtendedProperties_Internal_Static_Void_PropertyCollection_XmlElement_Type_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_AddXdoProperties_Internal_Void_Object_XmlElement_XmlDocument_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_AddXdoProperty_Internal_Void_PropertyDescriptor_Object_XmlElement_XmlDocument_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_XmlDataTypeName_Internal_Static_String_Type_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_DataTable_Boolean_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_ArrayList_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConstraintNames_Private_Void_DataSet_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr__PropsNotEmpty_Private_Static_Boolean_PropertyCollection_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_HaveExtendedProperties_Private_Boolean_DataSet_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_WriteSchemaRoot_Internal_Void_XmlDocument_XmlElement_String_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_ValidateColumnMapping_Internal_Static_Void_Type_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_DataSet_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_ArrayList_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_SetupAutoGenerated_Internal_Void_DataTable_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_CreateRelations_Private_Void_DataTable_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_CreateToplevelTables_Private_Il2CppReferenceArray_1_DataTable_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr_SchemaTree_Internal_Void_XmlDocument_XmlWriter_DataSet_DataTable_Boolean_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr_SchemaTree_Internal_XmlElement_XmlDocument_DataTable_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr_FillDataSetElement_Internal_XmlElement_XmlDocument_DataSet_DataTable_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr_SetPath_Internal_Void_XmlWriter_0;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_DataSet_XmlWriter_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_DataTable_XmlWriter_0;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_0;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_Boolean_0;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeMethodInfoPtr_Save_Internal_Void_DataSet_DataTable_XmlWriter_Boolean_Converter_2_Type_String_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_HandleRelation_Internal_XmlElement_DataRelation_XmlDocument_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_FindSimpleType_Private_Static_XmlElement_XmlElement_String_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr_GetSchema_Internal_XmlElement_String_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr_HandleColumnType_Internal_Void_DataColumn_XmlDocument_XmlElement_XmlElement_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr_AddColumnProperties_Internal_Void_DataColumn_XmlElement_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_FindTargetNamespace_Private_String_DataTable_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_HandleColumn_Internal_XmlElement_DataColumn_XmlDocument_XmlElement_Boolean_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_TranslateAcceptRejectRule_Internal_Static_String_AcceptRejectRule_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_TranslateRule_Internal_Static_String_Rule_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_AppendChildWithoutRef_Internal_Void_XmlElement_String_XmlElement_String_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_FindTypeNode_Internal_XmlElement_XmlElement_String_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_HandleTable_Internal_XmlElement_DataTable_XmlDocument_XmlElement_0;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeMethodInfoPtr_HasMixedColumns_Private_Boolean_DataTable_0;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_DataColumn_0;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_DataRelation_0;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_UniqueConstraint_0;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeMethodInfoPtr_AutoGenerated_Private_Boolean_ForeignKeyConstraint_0;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_AutoGenerated_Internal_Static_Boolean_ForeignKeyConstraint_Boolean_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_IsAutoGenerated_Private_Boolean_Object_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_HandleTable_Internal_XmlElement_DataTable_XmlDocument_XmlElement_Boolean_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr_SetMSDataAttribute_Private_Void_XmlElement_Type_0;
	}
}
