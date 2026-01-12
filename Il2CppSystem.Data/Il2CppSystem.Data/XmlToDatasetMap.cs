using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x0200009C RID: 156
	public sealed class XmlToDatasetMap : Object
	{
		// Token: 0x06000CE2 RID: 3298 RVA: 0x0004B9B4 File Offset: 0x00049BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702698, XrefRangeEnd = 702700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlToDatasetMap(DataSet dataSet, XmlNameTable nameTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_DataSet_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0004BA30 File Offset: 0x00049C30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702702, RefRangeEnd = 702703, XrefRangeStart = 702700, XrefRangeEnd = 702702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlToDatasetMap(XmlNameTable nameTable, DataSet dataSet)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0004BAAC File Offset: 0x00049CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702703, XrefRangeEnd = 702705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlToDatasetMap(DataTable dataTable, XmlNameTable nameTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_DataTable_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0004BB28 File Offset: 0x00049D28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702707, RefRangeEnd = 702708, XrefRangeStart = 702705, XrefRangeEnd = 702707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlToDatasetMap(XmlNameTable nameTable, DataTable dataTable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0004BBA4 File Offset: 0x00049DA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702708, RefRangeEnd = 702709, XrefRangeStart = 702708, XrefRangeEnd = 702708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMappedColumn(DataColumn c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_IsMappedColumn_Internal_Static_Boolean_DataColumn_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0004BBFC File Offset: 0x00049DFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702721, RefRangeEnd = 702722, XrefRangeStart = 702709, XrefRangeEnd = 702721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlToDatasetMap.TableSchemaInfo AddTableSchema(DataTable table, XmlNameTable nameTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_AddTableSchema_Private_TableSchemaInfo_DataTable_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap.TableSchemaInfo>(intPtr3) : null;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0004BC84 File Offset: 0x00049E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702722, XrefRangeEnd = 702738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlToDatasetMap.TableSchemaInfo AddTableSchema(XmlNameTable nameTable, DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_AddTableSchema_Private_TableSchemaInfo_XmlNameTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap.TableSchemaInfo>(intPtr3) : null;
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0004BD0C File Offset: 0x00049F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702738, XrefRangeEnd = 702750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddColumnSchema(DataColumn col, XmlNameTable nameTable, XmlToDatasetMap.XmlNodeIdHashtable columns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_AddColumnSchema_Private_Boolean_DataColumn_XmlNameTable_XmlNodeIdHashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0004BDA4 File Offset: 0x00049FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702750, XrefRangeEnd = 702769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddColumnSchema(XmlNameTable nameTable, DataColumn col, XmlToDatasetMap.XmlNodeIdHashtable columns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(col);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_AddColumnSchema_Private_Boolean_XmlNameTable_DataColumn_XmlNodeIdHashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0004BE3C File Offset: 0x0004A03C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 702853, RefRangeEnd = 702855, XrefRangeStart = 702769, XrefRangeEnd = 702853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildIdentityMap(DataSet dataSet, XmlNameTable nameTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_DataSet_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0004BEB0 File Offset: 0x0004A0B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 702978, RefRangeEnd = 702980, XrefRangeStart = 702855, XrefRangeEnd = 702978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildIdentityMap(XmlNameTable nameTable, DataSet dataSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_XmlNameTable_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0004BF24 File Offset: 0x0004A124
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 703032, RefRangeEnd = 703034, XrefRangeStart = 702980, XrefRangeEnd = 703032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildIdentityMap(DataTable dataTable, XmlNameTable nameTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_DataTable_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0004BF98 File Offset: 0x0004A198
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 703157, RefRangeEnd = 703159, XrefRangeStart = 703034, XrefRangeEnd = 703157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildIdentityMap(XmlNameTable nameTable, DataTable dataTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_XmlNameTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0004C00C File Offset: 0x0004A20C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 703185, RefRangeEnd = 703186, XrefRangeStart = 703159, XrefRangeEnd = 703185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayList GetSelfAndDescendants(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_GetSelfAndDescendants_Private_ArrayList_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0004C07C File Offset: 0x0004A27C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 703196, RefRangeEnd = 703199, XrefRangeStart = 703186, XrefRangeEnd = 703196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetColumnSchema(XmlNode node, bool fIgnoreNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fIgnoreNamespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_GetColumnSchema_Public_Object_XmlNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0004C0FC File Offset: 0x0004A2FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 703212, RefRangeEnd = 703216, XrefRangeStart = 703199, XrefRangeEnd = 703212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetColumnSchema(DataTable table, XmlReader dataReader, bool fIgnoreNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataReader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fIgnoreNamespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_GetColumnSchema_Public_Object_DataTable_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0004C194 File Offset: 0x0004A394
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 703221, RefRangeEnd = 703223, XrefRangeStart = 703216, XrefRangeEnd = 703221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetSchemaForNode(XmlNode node, bool fIgnoreNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fIgnoreNamespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_GetSchemaForNode_Public_Object_XmlNode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0004C214 File Offset: 0x0004A414
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 703229, RefRangeEnd = 703232, XrefRangeStart = 703223, XrefRangeEnd = 703229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable GetTableForNode(XmlReader node, bool fIgnoreNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fIgnoreNamespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_GetTableForNode_Public_DataTable_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0004C294 File Offset: 0x0004A494
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 703247, RefRangeEnd = 703249, XrefRangeStart = 703232, XrefRangeEnd = 703247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSpecialColumn(DataColumn col, XmlNameTable nameTable, XmlToDatasetMap.XmlNodeIdHashtable columns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.NativeMethodInfoPtr_HandleSpecialColumn_Private_Void_DataColumn_XmlNameTable_XmlNodeIdHashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0004C320 File Offset: 0x0004A520
		// Note: this type is marked as 'beforefieldinit'.
		static XmlToDatasetMap()
		{
			Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XmlToDatasetMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr);
			XmlToDatasetMap.NativeFieldInfoPtr__tableSchemaMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, "_tableSchemaMap");
			XmlToDatasetMap.NativeFieldInfoPtr__lastTableSchemaInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, "_lastTableSchemaInfo");
			XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_DataSet_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665248);
			XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665249);
			XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_DataTable_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665250);
			XmlToDatasetMap.NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665251);
			XmlToDatasetMap.NativeMethodInfoPtr_IsMappedColumn_Internal_Static_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665252);
			XmlToDatasetMap.NativeMethodInfoPtr_AddTableSchema_Private_TableSchemaInfo_DataTable_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665253);
			XmlToDatasetMap.NativeMethodInfoPtr_AddTableSchema_Private_TableSchemaInfo_XmlNameTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665254);
			XmlToDatasetMap.NativeMethodInfoPtr_AddColumnSchema_Private_Boolean_DataColumn_XmlNameTable_XmlNodeIdHashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665255);
			XmlToDatasetMap.NativeMethodInfoPtr_AddColumnSchema_Private_Boolean_XmlNameTable_DataColumn_XmlNodeIdHashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665256);
			XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_DataSet_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665257);
			XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_XmlNameTable_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665258);
			XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_DataTable_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665259);
			XmlToDatasetMap.NativeMethodInfoPtr_BuildIdentityMap_Private_Void_XmlNameTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665260);
			XmlToDatasetMap.NativeMethodInfoPtr_GetSelfAndDescendants_Private_ArrayList_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665261);
			XmlToDatasetMap.NativeMethodInfoPtr_GetColumnSchema_Public_Object_XmlNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665262);
			XmlToDatasetMap.NativeMethodInfoPtr_GetColumnSchema_Public_Object_DataTable_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665263);
			XmlToDatasetMap.NativeMethodInfoPtr_GetSchemaForNode_Public_Object_XmlNode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665264);
			XmlToDatasetMap.NativeMethodInfoPtr_GetTableForNode_Public_DataTable_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665265);
			XmlToDatasetMap.NativeMethodInfoPtr_HandleSpecialColumn_Private_Void_DataColumn_XmlNameTable_XmlNodeIdHashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, 100665266);
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000022B0 File Offset: 0x000004B0
		public XmlToDatasetMap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x0004C4F4 File Offset: 0x0004A6F4
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x0004C528 File Offset: 0x0004A728
		public unsafe XmlToDatasetMap.XmlNodeIdHashtable _tableSchemaMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.NativeFieldInfoPtr__tableSchemaMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap.XmlNodeIdHashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.NativeFieldInfoPtr__tableSchemaMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x0004C550 File Offset: 0x0004A750
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x0004C584 File Offset: 0x0004A784
		public unsafe XmlToDatasetMap.TableSchemaInfo _lastTableSchemaInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.NativeFieldInfoPtr__lastTableSchemaInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap.TableSchemaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.NativeFieldInfoPtr__lastTableSchemaInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AA0 RID: 2720
		private static readonly IntPtr NativeFieldInfoPtr__tableSchemaMap;

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeFieldInfoPtr__lastTableSchemaInfo;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataSet_XmlNameTable_0;

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_DataSet_0;

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_XmlNameTable_0;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNameTable_DataTable_0;

		// Token: 0x04000AA6 RID: 2726
		private static readonly IntPtr NativeMethodInfoPtr_IsMappedColumn_Internal_Static_Boolean_DataColumn_0;

		// Token: 0x04000AA7 RID: 2727
		private static readonly IntPtr NativeMethodInfoPtr_AddTableSchema_Private_TableSchemaInfo_DataTable_XmlNameTable_0;

		// Token: 0x04000AA8 RID: 2728
		private static readonly IntPtr NativeMethodInfoPtr_AddTableSchema_Private_TableSchemaInfo_XmlNameTable_DataTable_0;

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeMethodInfoPtr_AddColumnSchema_Private_Boolean_DataColumn_XmlNameTable_XmlNodeIdHashtable_0;

		// Token: 0x04000AAA RID: 2730
		private static readonly IntPtr NativeMethodInfoPtr_AddColumnSchema_Private_Boolean_XmlNameTable_DataColumn_XmlNodeIdHashtable_0;

		// Token: 0x04000AAB RID: 2731
		private static readonly IntPtr NativeMethodInfoPtr_BuildIdentityMap_Private_Void_DataSet_XmlNameTable_0;

		// Token: 0x04000AAC RID: 2732
		private static readonly IntPtr NativeMethodInfoPtr_BuildIdentityMap_Private_Void_XmlNameTable_DataSet_0;

		// Token: 0x04000AAD RID: 2733
		private static readonly IntPtr NativeMethodInfoPtr_BuildIdentityMap_Private_Void_DataTable_XmlNameTable_0;

		// Token: 0x04000AAE RID: 2734
		private static readonly IntPtr NativeMethodInfoPtr_BuildIdentityMap_Private_Void_XmlNameTable_DataTable_0;

		// Token: 0x04000AAF RID: 2735
		private static readonly IntPtr NativeMethodInfoPtr_GetSelfAndDescendants_Private_ArrayList_DataTable_0;

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnSchema_Public_Object_XmlNode_Boolean_0;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnSchema_Public_Object_DataTable_XmlReader_Boolean_0;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr_GetSchemaForNode_Public_Object_XmlNode_Boolean_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr_GetTableForNode_Public_DataTable_XmlReader_Boolean_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr_HandleSpecialColumn_Private_Void_DataColumn_XmlNameTable_XmlNodeIdHashtable_0;

		// Token: 0x0200009D RID: 157
		public sealed class XmlNodeIdentety : Object
		{
			// Token: 0x06000CFB RID: 3323 RVA: 0x0004C5AC File Offset: 0x0004A7AC
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlNodeIdentety(string localName, string namespaceURI)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceURI);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdentety.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CFC RID: 3324 RVA: 0x0004C628 File Offset: 0x0004A828
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdentety.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000CFD RID: 3325 RVA: 0x0004C678 File Offset: 0x0004A878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702631, XrefRangeEnd = 702634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdentety.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000CFE RID: 3326 RVA: 0x0004C6E0 File Offset: 0x0004A8E0
			// Note: this type is marked as 'beforefieldinit'.
			static XmlNodeIdentety()
			{
				Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, "XmlNodeIdentety");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr);
				XmlToDatasetMap.XmlNodeIdentety.NativeFieldInfoPtr_LocalName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr, "LocalName");
				XmlToDatasetMap.XmlNodeIdentety.NativeFieldInfoPtr_NamespaceURI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr, "NamespaceURI");
				XmlToDatasetMap.XmlNodeIdentety.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr, 100665267);
				XmlToDatasetMap.XmlNodeIdentety.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr, 100665268);
				XmlToDatasetMap.XmlNodeIdentety.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdentety>.NativeClassPtr, 100665269);
			}

			// Token: 0x06000CFF RID: 3327 RVA: 0x000022B0 File Offset: 0x000004B0
			public XmlNodeIdentety(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0004C770 File Offset: 0x0004A970
			// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0004C799 File Offset: 0x0004A999
			public unsafe string LocalName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.XmlNodeIdentety.NativeFieldInfoPtr_LocalName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.XmlNodeIdentety.NativeFieldInfoPtr_LocalName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0004C7C0 File Offset: 0x0004A9C0
			// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0004C7E9 File Offset: 0x0004A9E9
			public unsafe string NamespaceURI
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.XmlNodeIdentety.NativeFieldInfoPtr_NamespaceURI);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.XmlNodeIdentety.NativeFieldInfoPtr_NamespaceURI), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000AB5 RID: 2741
			private static readonly IntPtr NativeFieldInfoPtr_LocalName;

			// Token: 0x04000AB6 RID: 2742
			private static readonly IntPtr NativeFieldInfoPtr_NamespaceURI;

			// Token: 0x04000AB7 RID: 2743
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

			// Token: 0x04000AB8 RID: 2744
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x04000AB9 RID: 2745
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;
		}

		// Token: 0x0200009E RID: 158
		public sealed class XmlNodeIdHashtable : Hashtable
		{
			// Token: 0x06000D04 RID: 3332 RVA: 0x0004C810 File Offset: 0x0004AA10
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 702645, RefRangeEnd = 702653, XrefRangeStart = 702634, XrefRangeEnd = 702645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlNodeIdHashtable(int capacity)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref capacity;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000336 RID: 822
			public unsafe Object this[XmlNode node]
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 702656, RefRangeEnd = 702658, XrefRangeStart = 702653, XrefRangeEnd = 702656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x17000337 RID: 823
			public unsafe Object this[XmlReader dataReader]
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 702661, RefRangeEnd = 702663, XrefRangeStart = 702658, XrefRangeEnd = 702661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataReader);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x17000338 RID: 824
			public unsafe Object this[DataTable table]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702663, XrefRangeEnd = 702668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x17000339 RID: 825
			public unsafe Object this[string name]
			{
				[CallerCount(15)]
				[CachedScanResults(RefRangeStart = 702673, RefRangeEnd = 702688, XrefRangeStart = 702668, XrefRangeEnd = 702673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x06000D09 RID: 3337 RVA: 0x0004CA30 File Offset: 0x0004AC30
			// Note: this type is marked as 'beforefieldinit'.
			static XmlNodeIdHashtable()
			{
				Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, "XmlNodeIdHashtable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr);
				XmlToDatasetMap.XmlNodeIdHashtable.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr, "_id");
				XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr, 100665270);
				XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr, 100665271);
				XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr, 100665272);
				XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr, 100665273);
				XmlToDatasetMap.XmlNodeIdHashtable.NativeMethodInfoPtr_get_Item_Public_get_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.XmlNodeIdHashtable>.NativeClassPtr, 100665274);
			}

			// Token: 0x06000D0A RID: 3338 RVA: 0x0003B7CC File Offset: 0x000399CC
			public XmlNodeIdHashtable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000335 RID: 821
			// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0004CAD4 File Offset: 0x0004ACD4
			// (set) Token: 0x06000D0C RID: 3340 RVA: 0x0004CB08 File Offset: 0x0004AD08
			public unsafe XmlToDatasetMap.XmlNodeIdentety _id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.XmlNodeIdHashtable.NativeFieldInfoPtr__id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap.XmlNodeIdentety>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.XmlNodeIdHashtable.NativeFieldInfoPtr__id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000ABA RID: 2746
			private static readonly IntPtr NativeFieldInfoPtr__id;

			// Token: 0x04000ABB RID: 2747
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000ABC RID: 2748
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_XmlNode_0;

			// Token: 0x04000ABD RID: 2749
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_XmlReader_0;

			// Token: 0x04000ABE RID: 2750
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_DataTable_0;

			// Token: 0x04000ABF RID: 2751
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_String_0;
		}

		// Token: 0x0200009F RID: 159
		public sealed class TableSchemaInfo : Object
		{
			// Token: 0x06000D0D RID: 3341 RVA: 0x0004CB30 File Offset: 0x0004AD30
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 702696, RefRangeEnd = 702698, XrefRangeStart = 702688, XrefRangeEnd = 702696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TableSchemaInfo(DataTable tableSchema)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlToDatasetMap.TableSchemaInfo>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tableSchema);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlToDatasetMap.TableSchemaInfo.NativeMethodInfoPtr__ctor_Public_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000D0E RID: 3342 RVA: 0x0004CB94 File Offset: 0x0004AD94
			// Note: this type is marked as 'beforefieldinit'.
			static TableSchemaInfo()
			{
				Il2CppClassPointerStore<XmlToDatasetMap.TableSchemaInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlToDatasetMap>.NativeClassPtr, "TableSchemaInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlToDatasetMap.TableSchemaInfo>.NativeClassPtr);
				XmlToDatasetMap.TableSchemaInfo.NativeFieldInfoPtr_TableSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap.TableSchemaInfo>.NativeClassPtr, "TableSchema");
				XmlToDatasetMap.TableSchemaInfo.NativeFieldInfoPtr_ColumnsSchemaMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlToDatasetMap.TableSchemaInfo>.NativeClassPtr, "ColumnsSchemaMap");
				XmlToDatasetMap.TableSchemaInfo.NativeMethodInfoPtr__ctor_Public_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlToDatasetMap.TableSchemaInfo>.NativeClassPtr, 100665275);
			}

			// Token: 0x06000D0F RID: 3343 RVA: 0x000022B0 File Offset: 0x000004B0
			public TableSchemaInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0004CBFC File Offset: 0x0004ADFC
			// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0004CC30 File Offset: 0x0004AE30
			public unsafe DataTable TableSchema
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.TableSchemaInfo.NativeFieldInfoPtr_TableSchema);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.TableSchemaInfo.NativeFieldInfoPtr_TableSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700033B RID: 827
			// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0004CC58 File Offset: 0x0004AE58
			// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0004CC8C File Offset: 0x0004AE8C
			public unsafe XmlToDatasetMap.XmlNodeIdHashtable ColumnsSchemaMap
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.TableSchemaInfo.NativeFieldInfoPtr_ColumnsSchemaMap);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap.XmlNodeIdHashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlToDatasetMap.TableSchemaInfo.NativeFieldInfoPtr_ColumnsSchemaMap), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000AC0 RID: 2752
			private static readonly IntPtr NativeFieldInfoPtr_TableSchema;

			// Token: 0x04000AC1 RID: 2753
			private static readonly IntPtr NativeFieldInfoPtr_ColumnsSchemaMap;

			// Token: 0x04000AC2 RID: 2754
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_0;
		}
	}
}
