using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x02000094 RID: 148
	public sealed class XMLDiffLoader : Object
	{
		// Token: 0x06000C01 RID: 3073 RVA: 0x00046B78 File Offset: 0x00044D78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698648, RefRangeEnd = 698649, XrefRangeStart = 698631, XrefRangeEnd = 698648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadDiffGram(DataSet ds, XmlReader dataTextReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataTextReader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_LoadDiffGram_Internal_Void_DataSet_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00046BEC File Offset: 0x00044DEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698671, RefRangeEnd = 698673, XrefRangeStart = 698649, XrefRangeEnd = 698671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTablesHierarchy(DataTable dt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x00046C48 File Offset: 0x00044E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698696, RefRangeEnd = 698697, XrefRangeStart = 698673, XrefRangeEnd = 698696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadDiffGram(DataTable dt, XmlReader dataTextReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataTextReader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_LoadDiffGram_Internal_Void_DataTable_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00046CBC File Offset: 0x00044EBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698720, RefRangeEnd = 698721, XrefRangeStart = 698697, XrefRangeEnd = 698720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessDiffs(DataSet ds, XmlReader ssync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ssync);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_ProcessDiffs_Internal_Void_DataSet_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00046D30 File Offset: 0x00044F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698743, RefRangeEnd = 698744, XrefRangeStart = 698721, XrefRangeEnd = 698743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessDiffs(ArrayList tableList, XmlReader ssync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tableList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ssync);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_ProcessDiffs_Internal_Void_ArrayList_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00046DA4 File Offset: 0x00044FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698770, RefRangeEnd = 698771, XrefRangeStart = 698744, XrefRangeEnd = 698770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessErrors(DataSet ds, XmlReader ssync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ssync);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_ProcessErrors_Internal_Void_DataSet_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00046E18 File Offset: 0x00045018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 698803, RefRangeEnd = 698804, XrefRangeStart = 698771, XrefRangeEnd = 698803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessErrors(ArrayList dt, XmlReader ssync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ssync);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_ProcessErrors_Internal_Void_ArrayList_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00046E8C File Offset: 0x0004508C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698810, RefRangeEnd = 698812, XrefRangeStart = 698804, XrefRangeEnd = 698810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable GetTable(string tableName, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tableName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_GetTable_Private_DataTable_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00046F14 File Offset: 0x00045114
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698946, RefRangeEnd = 698948, XrefRangeStart = 698812, XrefRangeEnd = 698946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadOldRowData(DataSet ds, ref DataTable table, ref int pos, XmlReader row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(table);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_ReadOldRowData_Private_Int32_DataSet_byref_DataTable_byref_Int32_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			table = ((intPtr4 == 0) ? null : new DataTable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00046FE0 File Offset: 0x000451E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698948, XrefRangeEnd = 698949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipWhitespaces(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr_SkipWhitespaces_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0004703C File Offset: 0x0004523C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XMLDiffLoader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XMLDiffLoader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00047088 File Offset: 0x00045288
		// Note: this type is marked as 'beforefieldinit'.
		static XMLDiffLoader()
		{
			Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XMLDiffLoader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr);
			XMLDiffLoader.NativeFieldInfoPtr__tables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, "_tables");
			XMLDiffLoader.NativeFieldInfoPtr__dataSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, "_dataSet");
			XMLDiffLoader.NativeFieldInfoPtr__dataTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, "_dataTable");
			XMLDiffLoader.NativeMethodInfoPtr_LoadDiffGram_Internal_Void_DataSet_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665142);
			XMLDiffLoader.NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665143);
			XMLDiffLoader.NativeMethodInfoPtr_LoadDiffGram_Internal_Void_DataTable_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665144);
			XMLDiffLoader.NativeMethodInfoPtr_ProcessDiffs_Internal_Void_DataSet_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665145);
			XMLDiffLoader.NativeMethodInfoPtr_ProcessDiffs_Internal_Void_ArrayList_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665146);
			XMLDiffLoader.NativeMethodInfoPtr_ProcessErrors_Internal_Void_DataSet_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665147);
			XMLDiffLoader.NativeMethodInfoPtr_ProcessErrors_Internal_Void_ArrayList_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665148);
			XMLDiffLoader.NativeMethodInfoPtr_GetTable_Private_DataTable_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665149);
			XMLDiffLoader.NativeMethodInfoPtr_ReadOldRowData_Private_Int32_DataSet_byref_DataTable_byref_Int32_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665150);
			XMLDiffLoader.NativeMethodInfoPtr_SkipWhitespaces_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665151);
			XMLDiffLoader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XMLDiffLoader>.NativeClassPtr, 100665152);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x000022B0 File Offset: 0x000004B0
		public XMLDiffLoader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x000471D0 File Offset: 0x000453D0
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x00047204 File Offset: 0x00045404
		public unsafe ArrayList _tables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XMLDiffLoader.NativeFieldInfoPtr__tables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XMLDiffLoader.NativeFieldInfoPtr__tables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0004722C File Offset: 0x0004542C
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x00047260 File Offset: 0x00045460
		public unsafe DataSet _dataSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XMLDiffLoader.NativeFieldInfoPtr__dataSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XMLDiffLoader.NativeFieldInfoPtr__dataSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x00047288 File Offset: 0x00045488
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x000472BC File Offset: 0x000454BC
		public unsafe DataTable _dataTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XMLDiffLoader.NativeFieldInfoPtr__dataTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XMLDiffLoader.NativeFieldInfoPtr__dataTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeFieldInfoPtr__tables;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeFieldInfoPtr__dataSet;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeFieldInfoPtr__dataTable;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr_LoadDiffGram_Internal_Void_DataSet_XmlReader_0;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeMethodInfoPtr_CreateTablesHierarchy_Private_Void_DataTable_0;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr_LoadDiffGram_Internal_Void_DataTable_XmlReader_0;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDiffs_Internal_Void_DataSet_XmlReader_0;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDiffs_Internal_Void_ArrayList_XmlReader_0;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeMethodInfoPtr_ProcessErrors_Internal_Void_DataSet_XmlReader_0;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeMethodInfoPtr_ProcessErrors_Internal_Void_ArrayList_XmlReader_0;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeMethodInfoPtr_GetTable_Private_DataTable_String_String_0;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeMethodInfoPtr_ReadOldRowData_Private_Int32_DataSet_byref_DataTable_byref_Int32_XmlReader_0;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhitespaces_Internal_Void_XmlReader_0;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
