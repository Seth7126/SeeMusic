using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Threading;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class DataTable : MarshalByValueComponent
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x00021F2C File Offset: 0x0002012C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 687555, RefRangeEnd = 687560, XrefRangeStart = 687460, XrefRangeEnd = 687555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00021F78 File Offset: 0x00020178
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 687565, RefRangeEnd = 687571, XrefRangeStart = 687560, XrefRangeEnd = 687565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable(string tableName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTable>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(tableName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00021FDC File Offset: 0x000201DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687571, XrefRangeEnd = 687593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0002205C File Offset: 0x0002025C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687593, XrefRangeEnd = 687603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000220E0 File Offset: 0x000202E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 687623, RefRangeEnd = 687624, XrefRangeStart = 687603, XrefRangeEnd = 687623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSingleTable;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remotingFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SerializeDataTable_Private_Void_SerializationInfo_StreamingContext_Boolean_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002217C File Offset: 0x0002037C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 687669, RefRangeEnd = 687670, XrefRangeStart = 687624, XrefRangeEnd = 687669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSingleTable;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref remotingFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DeserializeDataTable_Internal_Void_SerializationInfo_StreamingContext_Boolean_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00022218 File Offset: 0x00020418
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 687877, RefRangeEnd = 687878, XrefRangeStart = 687670, XrefRangeEnd = 687877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSingleTable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SerializeTableSchema_Internal_Void_SerializationInfo_StreamingContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x000222A4 File Offset: 0x000204A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687878, XrefRangeEnd = 688137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSingleTable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DeserializeTableSchema_Internal_Void_SerializationInfo_StreamingContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00022330 File Offset: 0x00020530
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 688193, RefRangeEnd = 688194, XrefRangeStart = 688137, XrefRangeEnd = 688193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allConstraints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SerializeConstraints_Internal_Void_SerializationInfo_StreamingContext_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000223CC File Offset: 0x000205CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 688294, RefRangeEnd = 688295, XrefRangeStart = 688194, XrefRangeEnd = 688294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allConstraints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DeserializeConstraints_Internal_Void_SerializationInfo_StreamingContext_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00022468 File Offset: 0x00020668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688295, XrefRangeEnd = 688310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SerializeExpressionColumns_Internal_Void_SerializationInfo_StreamingContext_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x000224F4 File Offset: 0x000206F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688310, XrefRangeEnd = 688325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DeserializeExpressionColumns_Internal_Void_SerializationInfo_StreamingContext_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00022580 File Offset: 0x00020780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 688406, RefRangeEnd = 688407, XrefRangeStart = 688325, XrefRangeEnd = 688406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SerializeTableData(SerializationInfo info, StreamingContext context, int serIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SerializeTableData_Internal_Void_SerializationInfo_StreamingContext_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0002260C File Offset: 0x0002080C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688407, XrefRangeEnd = 688532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeTableData(SerializationInfo info, StreamingContext context, int serIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DeserializeTableData_Internal_Void_SerializationInfo_StreamingContext_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00022698 File Offset: 0x00020898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688532, XrefRangeEnd = 688534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowState ConvertToRowState(BitArray bitStates, int bitIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitStates);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ConvertToRowState_Private_DataRowState_BitArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00022714 File Offset: 0x00020914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 688557, RefRangeEnd = 688558, XrefRangeStart = 688534, XrefRangeEnd = 688557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetRowAndColumnErrors(int rowIndex, Hashtable rowErrors, Hashtable colErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rowIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowErrors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colErrors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetRowAndColumnErrors_Internal_Void_Int32_Hashtable_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00022798 File Offset: 0x00020998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688558, XrefRangeEnd = 688583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConvertToRowError(int rowIndex, Hashtable rowErrors, Hashtable colErrors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rowIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowErrors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colErrors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ConvertToRowError_Private_Void_Int32_Hashtable_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0002281C File Offset: 0x00020A1C
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0002286C File Offset: 0x00020A6C
		public unsafe bool CaseSensitive
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_CaseSensitive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 688585, RefRangeEnd = 688587, XrefRangeStart = 688583, XrefRangeEnd = 688585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_CaseSensitive_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000228C0 File Offset: 0x00020AC0
		public unsafe bool AreIndexEventsSuspended
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 688587, RefRangeEnd = 688593, XrefRangeStart = 688587, XrefRangeEnd = 688587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_AreIndexEventsSuspended_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00022910 File Offset: 0x00020B10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 688623, RefRangeEnd = 688625, XrefRangeStart = 688593, XrefRangeEnd = 688623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreIndexEvents(bool forceReset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forceReset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RestoreIndexEvents_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00022964 File Offset: 0x00020B64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 688634, RefRangeEnd = 688635, XrefRangeStart = 688625, XrefRangeEnd = 688634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SuspendIndexEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SuspendIndexEvents_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x000229A8 File Offset: 0x00020BA8
		public unsafe bool IsTypedDataTable
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 688643, RefRangeEnd = 688655, XrefRangeStart = 688635, XrefRangeEnd = 688643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_IsTypedDataTable_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000229F8 File Offset: 0x00020BF8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 688678, RefRangeEnd = 688682, XrefRangeStart = 688655, XrefRangeEnd = 688678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isCaseSensitive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userSet;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetIndexes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetCaseSensitiveValue_Internal_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00022A80 File Offset: 0x00020C80
		[CallerCount(0)]
		public unsafe bool ShouldSerializeCaseSensitive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ShouldSerializeCaseSensitive_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00022AD0 File Offset: 0x00020CD0
		public unsafe bool SelfNested
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 688695, RefRangeEnd = 688697, XrefRangeStart = 688682, XrefRangeEnd = 688695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_SelfNested_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00022B20 File Offset: 0x00020D20
		public unsafe List<Index> LiveIndexes
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 688702, RefRangeEnd = 688713, XrefRangeStart = 688697, XrefRangeEnd = 688702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_LiveIndexes_Internal_get_List_1_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Index>>(intPtr3) : null;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00022B78 File Offset: 0x00020D78
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00022BC8 File Offset: 0x00020DC8
		public unsafe SerializationFormat RemotingFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_RemotingFormat_Public_get_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 688713, RefRangeEnd = 688715, XrefRangeStart = 688713, XrefRangeEnd = 688713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_RemotingFormat_Public_set_Void_SerializationFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00022C1C File Offset: 0x00020E1C
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00022C6C File Offset: 0x00020E6C
		public unsafe int UKColumnPositionForInference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_UKColumnPositionForInference_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_UKColumnPositionForInference_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00022CC0 File Offset: 0x00020EC0
		public unsafe DataRelationCollection ChildRelations
		{
			[CallerCount(39)]
			[CachedScanResults(RefRangeStart = 688720, RefRangeEnd = 688759, XrefRangeStart = 688715, XrefRangeEnd = 688720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_ChildRelations_Public_get_DataRelationCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelationCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x00022D18 File Offset: 0x00020F18
		public unsafe DataColumnCollection Columns
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_Columns_Public_get_DataColumnCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumnCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00022D70 File Offset: 0x00020F70
		public unsafe CompareInfo CompareInfo
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 688760, RefRangeEnd = 688762, XrefRangeStart = 688759, XrefRangeEnd = 688760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_CompareInfo_Private_get_CompareInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00022DC8 File Offset: 0x00020FC8
		public unsafe ConstraintCollection Constraints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_Constraints_Public_get_ConstraintCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstraintCollection>(intPtr3) : null;
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00022E20 File Offset: 0x00021020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688762, XrefRangeEnd = 688764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ResetConstraints_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00022E64 File Offset: 0x00021064
		public unsafe DataSet DataSet
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_DataSet_Public_get_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr3) : null;
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00022EBC File Offset: 0x000210BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 688769, RefRangeEnd = 688771, XrefRangeStart = 688764, XrefRangeEnd = 688769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDataSet(DataSet dataSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetDataSet_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00022F18 File Offset: 0x00021118
		public unsafe string DisplayExpressionInternal
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688771, XrefRangeEnd = 688774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_DisplayExpressionInternal_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00022F64 File Offset: 0x00021164
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x00022FB4 File Offset: 0x000211B4
		public unsafe bool EnforceConstraints
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 688774, RefRangeEnd = 688781, XrefRangeStart = 688774, XrefRangeEnd = 688774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_EnforceConstraints_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 688782, RefRangeEnd = 688784, XrefRangeStart = 688781, XrefRangeEnd = 688782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_EnforceConstraints_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00023008 File Offset: 0x00021208
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00023058 File Offset: 0x00021258
		public unsafe bool SuspendEnforceConstraints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_SuspendEnforceConstraints_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_SuspendEnforceConstraints_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000230AC File Offset: 0x000212AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 688826, RefRangeEnd = 688831, XrefRangeStart = 688784, XrefRangeEnd = 688826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableConstraints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_EnableConstraints_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000230F0 File Offset: 0x000212F0
		public unsafe PropertyCollection ExtendedProperties
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 688836, RefRangeEnd = 688841, XrefRangeStart = 688831, XrefRangeEnd = 688836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00023148 File Offset: 0x00021348
		public unsafe IFormatProvider FormatProvider
		{
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 688846, RefRangeEnd = 688874, XrefRangeStart = 688841, XrefRangeEnd = 688846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr3) : null;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000231A0 File Offset: 0x000213A0
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x000231F8 File Offset: 0x000213F8
		public unsafe CultureInfo Locale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_Locale_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 688900, RefRangeEnd = 688901, XrefRangeStart = 688874, XrefRangeEnd = 688900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_Locale_Public_set_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00023254 File Offset: 0x00021454
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 688905, RefRangeEnd = 688912, XrefRangeStart = 688901, XrefRangeEnd = 688905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetLocaleValue(CultureInfo culture, bool userSet, bool resetIndexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userSet;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetIndexes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetLocaleValue_Internal_Boolean_CultureInfo_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000232E4 File Offset: 0x000214E4
		[CallerCount(0)]
		public unsafe bool ShouldSerializeLocale()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ShouldSerializeLocale_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00023334 File Offset: 0x00021534
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x00023384 File Offset: 0x00021584
		public unsafe int MinimumCapacity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_MinimumCapacity_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 688912, XrefRangeEnd = 688913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_MinimumCapacity_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x000233D8 File Offset: 0x000215D8
		public unsafe int RecordCapacity
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 688913, RefRangeEnd = 688918, XrefRangeStart = 688913, XrefRangeEnd = 688913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_RecordCapacity_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00023428 File Offset: 0x00021628
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00023478 File Offset: 0x00021678
		public unsafe int ElementColumnCount
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_ElementColumnCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 688918, RefRangeEnd = 688926, XrefRangeStart = 688918, XrefRangeEnd = 688918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_ElementColumnCount_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x000234CC File Offset: 0x000216CC
		public unsafe DataRelationCollection ParentRelations
		{
			[CallerCount(36)]
			[CachedScanResults(RefRangeStart = 688931, RefRangeEnd = 688967, XrefRangeStart = 688926, XrefRangeEnd = 688931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_ParentRelations_Public_get_DataRelationCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelationCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x00023524 File Offset: 0x00021724
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x00023574 File Offset: 0x00021774
		public unsafe bool MergingData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_MergingData_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_MergingData_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000235C8 File Offset: 0x000217C8
		public unsafe Il2CppReferenceArray<DataRelation> NestedParentRelations
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_NestedParentRelations_Internal_get_Il2CppReferenceArray_1_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRelation>>(intPtr3) : null;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00023620 File Offset: 0x00021820
		public unsafe bool SchemaLoading
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_SchemaLoading_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00023670 File Offset: 0x00021870
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 688969, RefRangeEnd = 688973, XrefRangeStart = 688967, XrefRangeEnd = 688969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CacheNestedParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CacheNestedParent_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000236B4 File Offset: 0x000218B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689009, RefRangeEnd = 689010, XrefRangeStart = 688973, XrefRangeEnd = 689009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRelation> FindNestedParentRelations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_FindNestedParentRelations_Private_Il2CppReferenceArray_1_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRelation>>(intPtr3) : null;
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0002370C File Offset: 0x0002190C
		public unsafe int NestedParentsCount
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 689031, RefRangeEnd = 689036, XrefRangeStart = 689010, XrefRangeEnd = 689031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_NestedParentsCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0002375C File Offset: 0x0002195C
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000237B4 File Offset: 0x000219B4
		public unsafe Il2CppReferenceArray<DataColumn> PrimaryKey
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 689039, RefRangeEnd = 689041, XrefRangeStart = 689036, XrefRangeEnd = 689039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_PrimaryKey_Public_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 689045, RefRangeEnd = 689056, XrefRangeStart = 689041, XrefRangeEnd = 689045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_PrimaryKey_Public_set_Void_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00023810 File Offset: 0x00021A10
		public unsafe DataRowCollection Rows
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_Rows_Public_get_DataRowCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00023868 File Offset: 0x00021A68
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x000238B4 File Offset: 0x00021AB4
		public unsafe string TableName
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_TableName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 689104, RefRangeEnd = 689107, XrefRangeStart = 689056, XrefRangeEnd = 689104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_TableName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00023910 File Offset: 0x00021B10
		public unsafe string EncodedTableName
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 689112, RefRangeEnd = 689134, XrefRangeStart = 689107, XrefRangeEnd = 689112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_EncodedTableName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0002395C File Offset: 0x00021B5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 689138, RefRangeEnd = 689142, XrefRangeStart = 689134, XrefRangeEnd = 689138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetInheritedNamespace(List<DataTable> visitedTables)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitedTables);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetInheritedNamespace_Private_String_List_1_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000239C0 File Offset: 0x00021BC0
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x00023A0C File Offset: 0x00021C0C
		public unsafe string Namespace
		{
			[CallerCount(122)]
			[CachedScanResults(RefRangeStart = 689149, RefRangeEnd = 689271, XrefRangeStart = 689142, XrefRangeEnd = 689149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_Namespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 689305, RefRangeEnd = 689315, XrefRangeStart = 689271, XrefRangeEnd = 689305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00023A68 File Offset: 0x00021C68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689315, RefRangeEnd = 689316, XrefRangeStart = 689315, XrefRangeEnd = 689315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNamespaceInherited()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_IsNamespaceInherited_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00023AB8 File Offset: 0x00021CB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689337, RefRangeEnd = 689340, XrefRangeStart = 689316, XrefRangeEnd = 689337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckCascadingNamespaceConflict(string realNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(realNamespace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CheckCascadingNamespaceConflict_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00023B14 File Offset: 0x00021D14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689377, RefRangeEnd = 689378, XrefRangeStart = 689340, XrefRangeEnd = 689377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNamespaceValidityForNestedRelations(string realNamespace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(realNamespace);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CheckNamespaceValidityForNestedRelations_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00023B70 File Offset: 0x00021D70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689399, RefRangeEnd = 689402, XrefRangeStart = 689378, XrefRangeEnd = 689399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNamespaceValidityForNestedParentRelations(string ns, DataTable parentTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CheckNamespaceValidityForNestedParentRelations_Internal_Void_String_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00023BE4 File Offset: 0x00021DE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689452, RefRangeEnd = 689455, XrefRangeStart = 689402, XrefRangeEnd = 689452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoRaiseNamespaceChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DoRaiseNamespaceChange_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00023C28 File Offset: 0x00021E28
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00023C74 File Offset: 0x00021E74
		public unsafe string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 689480, RefRangeEnd = 689483, XrefRangeStart = 689455, XrefRangeEnd = 689480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00023CD0 File Offset: 0x00021ED0
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00023D28 File Offset: 0x00021F28
		public unsafe DataColumn XmlText
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_XmlText_Internal_get_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 689488, RefRangeEnd = 689490, XrefRangeStart = 689483, XrefRangeEnd = 689488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_XmlText_Internal_set_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00023D84 File Offset: 0x00021F84
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x00023DD4 File Offset: 0x00021FD4
		public unsafe Decimal MaxOccurs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_MaxOccurs_Internal_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_MaxOccurs_Internal_set_Void_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00023E28 File Offset: 0x00022028
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x00023E78 File Offset: 0x00022078
		public unsafe Decimal MinOccurs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_MinOccurs_Internal_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_MinOccurs_Internal_set_Void_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00023ECC File Offset: 0x000220CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689492, RefRangeEnd = 689493, XrefRangeStart = 689490, XrefRangeEnd = 689492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetKeyValues(DataKey key, Il2CppReferenceArray<Object> keyValues, int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyValues);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetKeyValues_Internal_Void_DataKey_Il2CppReferenceArray_1_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00023F58 File Offset: 0x00022158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689493, XrefRangeEnd = 689495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow FindByIndex(Index ndx, Il2CppReferenceArray<Object> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ndx);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_FindByIndex_Internal_DataRow_Index_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00023FE0 File Offset: 0x000221E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689502, RefRangeEnd = 689503, XrefRangeStart = 689495, XrefRangeEnd = 689502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow FindMergeTarget(DataRow row, DataKey key, Index ndx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ndx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_FindMergeTarget_Internal_DataRow_DataRow_DataKey_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00024084 File Offset: 0x00022284
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 689508, RefRangeEnd = 689512, XrefRangeStart = 689503, XrefRangeEnd = 689508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMergeRecords(DataRow row, int newRecord, int oldRecord, DataRowAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newRecord;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldRecord;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetMergeRecords_Private_Void_DataRow_Int32_Int32_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00024118 File Offset: 0x00022318
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689545, RefRangeEnd = 689546, XrefRangeStart = 689512, XrefRangeEnd = 689545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow MergeRow(DataRow row, DataRow targetRow, bool preserveChanges, Index idxSearch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetRow);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveChanges;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(idxSearch);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_MergeRow_Internal_DataRow_DataRow_DataRow_Boolean_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000241C8 File Offset: 0x000223C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689546, XrefRangeEnd = 689550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DataTable CreateInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_CreateInstance_Protected_Virtual_New_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002422C File Offset: 0x0002242C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689550, XrefRangeEnd = 689551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DataTable Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_Clone_Public_Virtual_New_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00024290 File Offset: 0x00022490
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689571, RefRangeEnd = 689574, XrefRangeStart = 689551, XrefRangeEnd = 689571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable Clone(DataSet cloneDS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloneDS);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Clone_Internal_DataTable_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00024300 File Offset: 0x00022500
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689597, RefRangeEnd = 689598, XrefRangeStart = 689574, XrefRangeEnd = 689597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable IncrementalCloneTo(DataTable sourceTable, DataTable targetTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_IncrementalCloneTo_Private_DataTable_DataTable_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00024388 File Offset: 0x00022588
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689634, RefRangeEnd = 689636, XrefRangeStart = 689598, XrefRangeEnd = 689634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable CloneHierarchy(DataTable sourceTable, DataSet ds, Hashtable visitedMap)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ds);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visitedMap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CloneHierarchy_Private_DataTable_DataTable_DataSet_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00024428 File Offset: 0x00022628
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 689747, RefRangeEnd = 689751, XrefRangeStart = 689636, XrefRangeEnd = 689747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTable CloneTo(DataTable clone, DataSet cloneDS, bool skipExpressionColumns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clone);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cloneDS);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipExpressionColumns;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CloneTo_Private_DataTable_DataTable_DataSet_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000244C0 File Offset: 0x000226C0
		public unsafe override ISite Site
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_get_Site_Public_Virtual_get_ISite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr3) : null;
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00024524 File Offset: 0x00022724
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689752, RefRangeEnd = 689755, XrefRangeStart = 689751, XrefRangeEnd = 689752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRow(DataRow row, int proposedID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_AddRow_Internal_Void_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00024590 File Offset: 0x00022790
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689756, RefRangeEnd = 689757, XrefRangeStart = 689755, XrefRangeEnd = 689756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertRow(DataRow row, int proposedID, int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00024610 File Offset: 0x00022810
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689770, RefRangeEnd = 689772, XrefRangeStart = 689757, XrefRangeEnd = 689770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertRow(DataRow row, long proposedID, int pos, bool fireEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int64_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000246A4 File Offset: 0x000228A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689772, XrefRangeEnd = 689773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNotModifying(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CheckNotModifying_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00024700 File Offset: 0x00022900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689774, RefRangeEnd = 689775, XrefRangeStart = 689773, XrefRangeEnd = 689774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00024744 File Offset: 0x00022944
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689852, RefRangeEnd = 689854, XrefRangeStart = 689775, XrefRangeEnd = 689852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool clearAll)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearAll;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00024798 File Offset: 0x00022998
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689862, RefRangeEnd = 689864, XrefRangeStart = 689854, XrefRangeEnd = 689862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CascadeAll(DataRow row, DataRowAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CascadeAll_Internal_Void_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00024804 File Offset: 0x00022A04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689876, RefRangeEnd = 689877, XrefRangeStart = 689864, XrefRangeEnd = 689876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitRow(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CommitRow_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00024860 File Offset: 0x00022A60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689885, RefRangeEnd = 689888, XrefRangeStart = 689877, XrefRangeEnd = 689885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(string s1, string s2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Compare_Internal_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000248E0 File Offset: 0x00022AE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689894, RefRangeEnd = 689895, XrefRangeStart = 689888, XrefRangeEnd = 689894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(string s1, string s2, CompareInfo comparer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Compare_Internal_Int32_String_String_CompareInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00024978 File Offset: 0x00022B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689895, XrefRangeEnd = 689897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string s1, string s2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_IndexOf_Internal_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000249F8 File Offset: 0x00022BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689897, XrefRangeEnd = 689899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSuffix(string s1, string s2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_IsSuffix_Internal_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00024A78 File Offset: 0x00022C78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689900, RefRangeEnd = 689903, XrefRangeStart = 689899, XrefRangeEnd = 689900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRow(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_DeleteRow_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00024AD4 File Offset: 0x00022CD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689918, RefRangeEnd = 689920, XrefRangeStart = 689903, XrefRangeEnd = 689918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string FormatSortString(Il2CppReferenceArray<IndexField> indexDesc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexDesc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_FormatSortString_Internal_String_Il2CppReferenceArray_1_IndexField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00024B38 File Offset: 0x00022D38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689922, RefRangeEnd = 689923, XrefRangeStart = 689920, XrefRangeEnd = 689922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeRecord(ref int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_FreeRecord_Internal_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00024B90 File Offset: 0x00022D90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689925, RefRangeEnd = 689926, XrefRangeStart = 689923, XrefRangeEnd = 689925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index GetIndex(string sort, DataViewRowState recordStates, IFilter rowFilter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sort);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordStates;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetIndex_Internal_Index_String_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Index>(intPtr3) : null;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00024C28 File Offset: 0x00022E28
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 689934, RefRangeEnd = 689940, XrefRangeStart = 689926, XrefRangeEnd = 689934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index GetIndex(Il2CppReferenceArray<IndexField> indexDesc, DataViewRowState recordStates, IFilter rowFilter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexDesc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordStates;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetIndex_Internal_Index_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Index>(intPtr3) : null;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00024CC0 File Offset: 0x00022EC0
		[CallerCount(0)]
		public unsafe List<DataViewListener> GetListeners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetListeners_Internal_List_1_DataViewListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DataViewListener>>(intPtr3) : null;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00024D18 File Offset: 0x00022F18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689943, RefRangeEnd = 689945, XrefRangeStart = 689940, XrefRangeEnd = 689943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSpecialHashCode(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetSpecialHashCode_Internal_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00024D80 File Offset: 0x00022F80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 689978, RefRangeEnd = 689979, XrefRangeStart = 689945, XrefRangeEnd = 689978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertRow(DataRow row, long proposedID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00024DEC File Offset: 0x00022FEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689980, RefRangeEnd = 689982, XrefRangeStart = 689979, XrefRangeEnd = 689980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int NewRecord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewRecord_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00024E3C File Offset: 0x0002303C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689984, RefRangeEnd = 689986, XrefRangeStart = 689982, XrefRangeEnd = 689984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int NewUninitializedRecord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewUninitializedRecord_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00024E8C File Offset: 0x0002308C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 689992, RefRangeEnd = 689995, XrefRangeStart = 689986, XrefRangeEnd = 689992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int NewRecord(int sourceRecord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sourceRecord;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewRecord_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00024EF0 File Offset: 0x000230F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 689996, RefRangeEnd = 689998, XrefRangeStart = 689995, XrefRangeEnd = 689996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow NewEmptyRow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewEmptyRow_Internal_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00024F48 File Offset: 0x00023148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 689998, XrefRangeEnd = 690001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow NewUninitializedRow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewUninitializedRow_Private_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00024FA0 File Offset: 0x000231A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690008, RefRangeEnd = 690010, XrefRangeStart = 690001, XrefRangeEnd = 690008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow NewRow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewRow_Public_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00024FF8 File Offset: 0x000231F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690045, RefRangeEnd = 690046, XrefRangeStart = 690010, XrefRangeEnd = 690045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow CreateEmptyRow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CreateEmptyRow_Internal_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00025050 File Offset: 0x00023250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690046, XrefRangeEnd = 690050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NewRowCreated(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewRowCreated_Private_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000250AC File Offset: 0x000232AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 690053, RefRangeEnd = 690057, XrefRangeStart = 690050, XrefRangeEnd = 690053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow NewRow(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewRow_Internal_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00025114 File Offset: 0x00023314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690057, XrefRangeEnd = 690061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_NewRowFromBuilder_Protected_Virtual_New_DataRow_DataRowBuilder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0002518C File Offset: 0x0002338C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690061, XrefRangeEnd = 690067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Type GetRowType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_GetRowType_Protected_Virtual_New_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000251F0 File Offset: 0x000233F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690076, RefRangeEnd = 690078, XrefRangeStart = 690067, XrefRangeEnd = 690076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> NewRowArray(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_NewRowArray_FamOrAssem_Il2CppReferenceArray_1_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00025258 File Offset: 0x00023458
		public unsafe bool NeedColumnChangeEvents
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 690079, RefRangeEnd = 690081, XrefRangeStart = 690078, XrefRangeEnd = 690079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_NeedColumnChangeEvents_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000252A8 File Offset: 0x000234A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690081, XrefRangeEnd = 690090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnColumnChanging(DataColumnChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnColumnChanging_FamOrAssem_Virtual_New_Void_DataColumnChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0002530C File Offset: 0x0002350C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690090, XrefRangeEnd = 690099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnColumnChanged(DataColumnChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnColumnChanged_FamOrAssem_Virtual_New_Void_DataColumnChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00025370 File Offset: 0x00023570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690099, XrefRangeEnd = 690108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000253D4 File Offset: 0x000235D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690108, RefRangeEnd = 690109, XrefRangeStart = 690108, XrefRangeEnd = 690108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRemoveColumnInternal(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_OnRemoveColumnInternal_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00025430 File Offset: 0x00023630
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRemoveColumn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnRemoveColumn_Protected_Virtual_New_Void_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00025494 File Offset: 0x00023694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690109, XrefRangeEnd = 690114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventArgs OnRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eRow);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_OnRowChanged_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventArgs>(intPtr3) : null;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0002552C File Offset: 0x0002372C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690114, XrefRangeEnd = 690119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventArgs OnRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eRow);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_OnRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventArgs>(intPtr3) : null;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000255C4 File Offset: 0x000237C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690119, XrefRangeEnd = 690128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRowChanged(DataRowChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnRowChanged_Protected_Virtual_New_Void_DataRowChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00025628 File Offset: 0x00023828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690128, XrefRangeEnd = 690137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRowChanging(DataRowChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnRowChanging_Protected_Virtual_New_Void_DataRowChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0002568C File Offset: 0x0002388C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690137, XrefRangeEnd = 690146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRowDeleting(DataRowChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnRowDeleting_Protected_Virtual_New_Void_DataRowChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000256F0 File Offset: 0x000238F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690146, XrefRangeEnd = 690155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnRowDeleted(DataRowChangeEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnRowDeleted_Protected_Virtual_New_Void_DataRowChangeEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00025754 File Offset: 0x00023954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690155, XrefRangeEnd = 690164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTableCleared(DataTableClearEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnTableCleared_Protected_Virtual_New_Void_DataTableClearEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000257B8 File Offset: 0x000239B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690164, XrefRangeEnd = 690173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTableClearing(DataTableClearEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnTableClearing_Protected_Virtual_New_Void_DataTableClearEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0002581C File Offset: 0x00023A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690173, XrefRangeEnd = 690182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTableNewRow(DataTableNewRowEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_OnTableNewRow_Protected_Virtual_New_Void_DataTableNewRowEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00025880 File Offset: 0x00023A80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690213, RefRangeEnd = 690214, XrefRangeStart = 690182, XrefRangeEnd = 690213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<IndexField> ParseSortString(string sortString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sortString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ParseSortString_Internal_Il2CppReferenceArray_1_IndexField_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexField>>(intPtr3) : null;
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x000258F0 File Offset: 0x00023AF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 690219, RefRangeEnd = 690222, XrefRangeStart = 690214, XrefRangeEnd = 690219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaisePropertyChanging(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RaisePropertyChanging_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0002594C File Offset: 0x00023B4C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 690234, RefRangeEnd = 690244, XrefRangeStart = 690222, XrefRangeEnd = 690234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordChanged(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RecordChanged_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000259A0 File Offset: 0x00023BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690256, RefRangeEnd = 690257, XrefRangeStart = 690244, XrefRangeEnd = 690256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordChanged(Il2CppStructArray<int> oldIndex, Il2CppStructArray<int> newIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldIndex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newIndex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RecordChanged_Internal_Void_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00025A14 File Offset: 0x00023C14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690269, RefRangeEnd = 690270, XrefRangeStart = 690257, XrefRangeEnd = 690269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldState;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RecordStateChanged_Internal_Void_Int32_DataViewRowState_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00025A90 File Offset: 0x00023C90
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 690286, RefRangeEnd = 690289, XrefRangeStart = 690270, XrefRangeEnd = 690286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordStateChanged(int record1, DataViewRowState oldState1, DataViewRowState newState1, int record2, DataViewRowState oldState2, DataViewRowState newState2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldState1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldState2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RecordStateChanged_Internal_Void_Int32_DataViewRowState_DataViewRowState_Int32_DataViewRowState_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00025B44 File Offset: 0x00023D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690307, RefRangeEnd = 690308, XrefRangeStart = 690289, XrefRangeEnd = 690307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> RemoveRecordFromIndexes(DataRow row, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RemoveRecordFromIndexes_Internal_Il2CppStructArray_1_Int32_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00025BC4 File Offset: 0x00023DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690308, XrefRangeEnd = 690323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<int> InsertRecordToIndexes(DataRow row, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_InsertRecordToIndexes_Internal_Il2CppStructArray_1_Int32_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00025C44 File Offset: 0x00023E44
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 690353, RefRangeEnd = 690358, XrefRangeStart = 690323, XrefRangeEnd = 690353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SilentlySetValue(DataRow dr, DataColumn dc, DataRowVersion version, Object newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SilentlySetValue_Internal_Void_DataRow_DataColumn_DataRowVersion_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00025CE0 File Offset: 0x00023EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690358, XrefRangeEnd = 690373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveRow(DataRow row, bool check)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref check;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RemoveRow_Internal_Void_DataRow_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00025D4C File Offset: 0x00023F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690373, XrefRangeEnd = 690406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00025D9C File Offset: 0x00023F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690407, RefRangeEnd = 690408, XrefRangeStart = 690406, XrefRangeEnd = 690407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetIndexes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ResetIndexes_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00025DE0 File Offset: 0x00023FE0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 690423, RefRangeEnd = 690430, XrefRangeStart = 690408, XrefRangeEnd = 690423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetInternalIndexes(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ResetInternalIndexes_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00025E3C File Offset: 0x0002403C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690432, RefRangeEnd = 690433, XrefRangeStart = 690430, XrefRangeEnd = 690432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RollbackRow(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RollbackRow_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00025E98 File Offset: 0x00024098
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690452, RefRangeEnd = 690454, XrefRangeStart = 690433, XrefRangeEnd = 690452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventArgs RaiseRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eRow);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RaiseRowChanged_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventArgs>(intPtr3) : null;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00025F30 File Offset: 0x00024130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690467, RefRangeEnd = 690468, XrefRangeStart = 690454, XrefRangeEnd = 690467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eRow);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RaiseRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventArgs>(intPtr3) : null;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00025FC8 File Offset: 0x000241C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690475, RefRangeEnd = 690477, XrefRangeStart = 690468, XrefRangeEnd = 690475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction, bool fireEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eRow);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RaiseRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventArgs>(intPtr3) : null;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00026074 File Offset: 0x00024274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690478, RefRangeEnd = 690479, XrefRangeStart = 690477, XrefRangeEnd = 690478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNewRecord(DataRow row, int proposedRecord, DataRowAction action = DataRowAction.Change, bool isInMerge = false, bool fireEvent = true, bool suppressEnsurePropertyChanged = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedRecord;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInMerge;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref suppressEnsurePropertyChanged;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetNewRecord_Internal_Void_DataRow_Int32_DataRowAction_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0002612C File Offset: 0x0002432C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 690491, RefRangeEnd = 690497, XrefRangeStart = 690479, XrefRangeEnd = 690491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNewRecordWorker(DataRow row, int proposedRecord, DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, out Exception deferredException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedRecord;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInMerge;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref suppressEnsurePropertyChanged;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetNewRecordWorker_Private_Void_DataRow_Int32_DataRowAction_Boolean_Boolean_Int32_Boolean_byref_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			deferredException = ((intPtr4 == 0) ? null : new Exception(intPtr4));
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00026228 File Offset: 0x00024428
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 690514, RefRangeEnd = 690517, XrefRangeStart = 690497, XrefRangeEnd = 690514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOldRecord(DataRow row, int proposedRecord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proposedRecord;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetOldRecord_Internal_Void_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00026294 File Offset: 0x00024494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690517, XrefRangeEnd = 690518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreShadowIndexes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RestoreShadowIndexes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x000262D8 File Offset: 0x000244D8
		[CallerCount(0)]
		public unsafe void SetShadowIndexes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_SetShadowIndexes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0002631C File Offset: 0x0002451C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690525, RefRangeEnd = 690527, XrefRangeStart = 690518, XrefRangeEnd = 690525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShadowIndexCopy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ShadowIndexCopy_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00026360 File Offset: 0x00024560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690527, XrefRangeEnd = 690528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000263B8 File Offset: 0x000245B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690528, RefRangeEnd = 690529, XrefRangeStart = 690528, XrefRangeEnd = 690528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdatingCurrent(DataRow row, DataRowAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_UpdatingCurrent_Internal_Boolean_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00026434 File Offset: 0x00024634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690565, RefRangeEnd = 690567, XrefRangeStart = 690529, XrefRangeEnd = 690565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn AddUniqueKey(int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_AddUniqueKey_Internal_DataColumn_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0002649C File Offset: 0x0002469C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690568, RefRangeEnd = 690570, XrefRangeStart = 690567, XrefRangeEnd = 690568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn AddUniqueKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_AddUniqueKey_Internal_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000264F4 File Offset: 0x000246F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690576, RefRangeEnd = 690578, XrefRangeStart = 690570, XrefRangeEnd = 690576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn AddForeignKey(DataColumn parentKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_AddForeignKey_Internal_DataColumn_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00026564 File Offset: 0x00024764
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 690579, RefRangeEnd = 690589, XrefRangeStart = 690578, XrefRangeEnd = 690579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdatePropertyDescriptorCollectionCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_UpdatePropertyDescriptorCollectionCache_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000265A8 File Offset: 0x000247A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690616, RefRangeEnd = 690617, XrefRangeStart = 690589, XrefRangeEnd = 690616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyDescriptorCollection GetPropertyDescriptorCollection(Il2CppReferenceArray<Attribute> attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetPropertyDescriptorCollection_Internal_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00026618 File Offset: 0x00024818
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00026670 File Offset: 0x00024870
		public unsafe XmlQualifiedName TypeName
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 690621, RefRangeEnd = 690625, XrefRangeStart = 690617, XrefRangeEnd = 690621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_TypeName_Internal_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_set_TypeName_Internal_set_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x000266CC File Offset: 0x000248CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690625, XrefRangeEnd = 690626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Merge(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Merge_Public_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00026728 File Offset: 0x00024928
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690650, RefRangeEnd = 690652, XrefRangeStart = 690626, XrefRangeEnd = 690650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveChanges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref missingSchemaAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_Merge_Public_Void_DataTable_Boolean_MissingSchemaAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000267A8 File Offset: 0x000249A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690706, RefRangeEnd = 690707, XrefRangeStart = 690652, XrefRangeEnd = 690706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_WriteXml_Public_Void_XmlWriter_XmlWriteMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00026828 File Offset: 0x00024A28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 690707, XrefRangeEnd = 690719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForClosureOnExpressions(DataTable dt, bool writeHierarchy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CheckForClosureOnExpressions_Private_Boolean_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x000268A4 File Offset: 0x00024AA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 690746, RefRangeEnd = 690749, XrefRangeStart = 690719, XrefRangeEnd = 690746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForClosureOnExpressionTables(List<DataTable> tableList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tableList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CheckForClosureOnExpressionTables_Private_Boolean_List_1_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0002690C File Offset: 0x00024B0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690795, RefRangeEnd = 690796, XrefRangeStart = 690749, XrefRangeEnd = 690795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteXmlSchema(XmlWriter writer, bool writeHierarchy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeHierarchy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_WriteXmlSchema_Public_Void_XmlWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00026978 File Offset: 0x00024B78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 690797, RefRangeEnd = 690801, XrefRangeStart = 690796, XrefRangeEnd = 690797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreConstraint(bool originalEnforceConstraint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref originalEnforceConstraint;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RestoreConstraint_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000269CC File Offset: 0x00024BCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690816, RefRangeEnd = 690817, XrefRangeStart = 690801, XrefRangeEnd = 690816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmptyXml(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_IsEmptyXml_Private_Boolean_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00026A34 File Offset: 0x00024C34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 690922, RefRangeEnd = 690923, XrefRangeStart = 690817, XrefRangeEnd = 690922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_XmlReadMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00026AC4 File Offset: 0x00024CC4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 686463, RefRangeEnd = 686473, XrefRangeStart = 686463, XrefRangeEnd = 686473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadEndElement(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ReadEndElement_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00026B20 File Offset: 0x00024D20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 690928, RefRangeEnd = 690930, XrefRangeStart = 690923, XrefRangeEnd = 690928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXDRSchema(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ReadXDRSchema_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00026B7C File Offset: 0x00024D7C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 686451, RefRangeEnd = 686460, XrefRangeStart = 686451, XrefRangeEnd = 686460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToElement(XmlReader reader, int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_MoveToElement_Internal_Boolean_XmlReader_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00026BF8 File Offset: 0x00024DF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 691017, RefRangeEnd = 691019, XrefRangeStart = 690930, XrefRangeEnd = 691017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXmlDiffgram(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ReadXmlDiffgram_Private_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00026C54 File Offset: 0x00024E54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 691044, RefRangeEnd = 691045, XrefRangeStart = 691019, XrefRangeEnd = 691044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXSDSchema(XmlReader reader, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ReadXSDSchema_Internal_Void_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x00026CC0 File Offset: 0x00024EC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 691228, RefRangeEnd = 691230, XrefRangeStart = 691045, XrefRangeEnd = 691228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadXmlSchema(XmlReader reader, bool denyResolving)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denyResolving;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_ReadXmlSchema_Internal_Void_XmlReader_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00026D2C File Offset: 0x00024F2C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 691258, RefRangeEnd = 691263, XrefRangeStart = 691230, XrefRangeEnd = 691258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTableList(DataTable currentTable, List<DataTable> tableList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentTable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tableList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CreateTableList_Private_Void_DataTable_List_1_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00026DA0 File Offset: 0x00024FA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 691305, RefRangeEnd = 691306, XrefRangeStart = 691263, XrefRangeEnd = 691305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRelationList(List<DataTable> tableList, List<DataRelation> relationList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tableList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(relationList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_CreateRelationList_Private_Void_List_1_DataTable_List_1_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00026E14 File Offset: 0x00025014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 691306, XrefRangeEnd = 691339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlSchemaComplexType GetDataTableSchema(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_GetDataTableSchema_Public_Static_XmlSchemaComplexType_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaComplexType>(intPtr3) : null;
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00026E74 File Offset: 0x00025074
		[CallerCount(0)]
		public unsafe virtual XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00026ECC File Offset: 0x000250CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 691339, XrefRangeEnd = 691368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlSchema GetSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_GetSchema_Protected_Virtual_New_XmlSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00026F30 File Offset: 0x00025130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 691368, XrefRangeEnd = 691377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00026F8C File Offset: 0x0002518C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 691377, XrefRangeEnd = 691379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00026FE8 File Offset: 0x000251E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 691379, XrefRangeEnd = 691380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ReadXmlSerializable(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataTable.NativeMethodInfoPtr_ReadXmlSerializable_Protected_Virtual_New_Void_XmlReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0002704C File Offset: 0x0002524C
		public unsafe Hashtable RowDiffId
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 691385, RefRangeEnd = 691393, XrefRangeStart = 691380, XrefRangeEnd = 691385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_RowDiffId_Internal_get_Hashtable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr3) : null;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x000270A4 File Offset: 0x000252A4
		public unsafe int ObjectID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x000270F4 File Offset: 0x000252F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 691406, RefRangeEnd = 691410, XrefRangeStart = 691393, XrefRangeEnd = 691406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDependentColumn(DataColumn expressionColumn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expressionColumn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_AddDependentColumn_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00027150 File Offset: 0x00025350
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 691416, RefRangeEnd = 691420, XrefRangeStart = 691410, XrefRangeEnd = 691416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveDependentColumn(DataColumn expressionColumn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expressionColumn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_RemoveDependentColumn_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000271AC File Offset: 0x000253AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 691444, RefRangeEnd = 691446, XrefRangeStart = 691420, XrefRangeEnd = 691444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateExpressions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000271F0 File Offset: 0x000253F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 691495, RefRangeEnd = 691496, XrefRangeStart = 691446, XrefRangeEnd = 691495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateExpressions(DataRow row, DataRowAction action, List<DataRow> cachedRows)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedRows);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_DataRow_DataRowAction_List_1_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00027274 File Offset: 0x00025474
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 691513, RefRangeEnd = 691516, XrefRangeStart = 691496, XrefRangeEnd = 691513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateExpressions(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000272D0 File Offset: 0x000254D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 691531, RefRangeEnd = 691535, XrefRangeStart = 691516, XrefRangeEnd = 691531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateDependentExpressions(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_EvaluateDependentExpressions_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0002732C File Offset: 0x0002552C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 691598, RefRangeEnd = 691611, XrefRangeStart = 691535, XrefRangeEnd = 691598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EvaluateDependentExpressions(List<DataColumn> columns, DataRow row, DataRowVersion version, List<DataRow> cachedRows)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedRows);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.NativeMethodInfoPtr_EvaluateDependentExpressions_Internal_Void_List_1_DataColumn_DataRow_DataRowVersion_List_1_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000273C8 File Offset: 0x000255C8
		// Note: this type is marked as 'beforefieldinit'.
		static DataTable()
		{
			Il2CppClassPointerStore<DataTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataTable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataTable>.NativeClassPtr);
			DataTable.NativeFieldInfoPtr__dataSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_dataSet");
			DataTable.NativeFieldInfoPtr__defaultView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_defaultView");
			DataTable.NativeFieldInfoPtr__nextRowID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_nextRowID");
			DataTable.NativeFieldInfoPtr__rowCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_rowCollection");
			DataTable.NativeFieldInfoPtr__columnCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_columnCollection");
			DataTable.NativeFieldInfoPtr__constraintCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_constraintCollection");
			DataTable.NativeFieldInfoPtr__elementColumnCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_elementColumnCount");
			DataTable.NativeFieldInfoPtr__parentRelationsCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_parentRelationsCollection");
			DataTable.NativeFieldInfoPtr__childRelationsCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_childRelationsCollection");
			DataTable.NativeFieldInfoPtr__recordManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_recordManager");
			DataTable.NativeFieldInfoPtr__indexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_indexes");
			DataTable.NativeFieldInfoPtr__shadowIndexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_shadowIndexes");
			DataTable.NativeFieldInfoPtr__shadowCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_shadowCount");
			DataTable.NativeFieldInfoPtr__extendedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_extendedProperties");
			DataTable.NativeFieldInfoPtr__tableName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_tableName");
			DataTable.NativeFieldInfoPtr__tableNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_tableNamespace");
			DataTable.NativeFieldInfoPtr__tablePrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_tablePrefix");
			DataTable.NativeFieldInfoPtr__displayExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_displayExpression");
			DataTable.NativeFieldInfoPtr__fNestedInDataset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_fNestedInDataset");
			DataTable.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_culture");
			DataTable.NativeFieldInfoPtr__cultureUserSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_cultureUserSet");
			DataTable.NativeFieldInfoPtr__compareInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_compareInfo");
			DataTable.NativeFieldInfoPtr__compareFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_compareFlags");
			DataTable.NativeFieldInfoPtr__formatProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_formatProvider");
			DataTable.NativeFieldInfoPtr__hashCodeProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_hashCodeProvider");
			DataTable.NativeFieldInfoPtr__caseSensitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_caseSensitive");
			DataTable.NativeFieldInfoPtr__caseSensitiveUserSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_caseSensitiveUserSet");
			DataTable.NativeFieldInfoPtr__encodedTableName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_encodedTableName");
			DataTable.NativeFieldInfoPtr__xmlText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_xmlText");
			DataTable.NativeFieldInfoPtr__colUnique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_colUnique");
			DataTable.NativeFieldInfoPtr__minOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_minOccurs");
			DataTable.NativeFieldInfoPtr__maxOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_maxOccurs");
			DataTable.NativeFieldInfoPtr__repeatableElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_repeatableElement");
			DataTable.NativeFieldInfoPtr__typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_typeName");
			DataTable.NativeFieldInfoPtr__primaryKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_primaryKey");
			DataTable.NativeFieldInfoPtr__primaryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_primaryIndex");
			DataTable.NativeFieldInfoPtr__delayedSetPrimaryKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_delayedSetPrimaryKey");
			DataTable.NativeFieldInfoPtr__loadIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_loadIndex");
			DataTable.NativeFieldInfoPtr__loadIndexwithOriginalAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_loadIndexwithOriginalAdded");
			DataTable.NativeFieldInfoPtr__loadIndexwithCurrentDeleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_loadIndexwithCurrentDeleted");
			DataTable.NativeFieldInfoPtr__suspendIndexEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_suspendIndexEvents");
			DataTable.NativeFieldInfoPtr__inDataLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_inDataLoad");
			DataTable.NativeFieldInfoPtr__schemaLoading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_schemaLoading");
			DataTable.NativeFieldInfoPtr__enforceConstraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_enforceConstraints");
			DataTable.NativeFieldInfoPtr__suspendEnforceConstraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_suspendEnforceConstraints");
			DataTable.NativeFieldInfoPtr_fInitInProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "fInitInProgress");
			DataTable.NativeFieldInfoPtr__inLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_inLoad");
			DataTable.NativeFieldInfoPtr__fInLoadDiffgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_fInLoadDiffgram");
			DataTable.NativeFieldInfoPtr__isTypedDataTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_isTypedDataTable");
			DataTable.NativeFieldInfoPtr__emptyDataRowArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_emptyDataRowArray");
			DataTable.NativeFieldInfoPtr__propertyDescriptorCollectionCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_propertyDescriptorCollectionCache");
			DataTable.NativeFieldInfoPtr__nestedParentRelations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_nestedParentRelations");
			DataTable.NativeFieldInfoPtr__dependentColumns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_dependentColumns");
			DataTable.NativeFieldInfoPtr__mergingData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_mergingData");
			DataTable.NativeFieldInfoPtr__onRowChangedDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onRowChangedDelegate");
			DataTable.NativeFieldInfoPtr__onRowChangingDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onRowChangingDelegate");
			DataTable.NativeFieldInfoPtr__onRowDeletingDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onRowDeletingDelegate");
			DataTable.NativeFieldInfoPtr__onRowDeletedDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onRowDeletedDelegate");
			DataTable.NativeFieldInfoPtr__onColumnChangedDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onColumnChangedDelegate");
			DataTable.NativeFieldInfoPtr__onColumnChangingDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onColumnChangingDelegate");
			DataTable.NativeFieldInfoPtr__onTableClearingDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onTableClearingDelegate");
			DataTable.NativeFieldInfoPtr__onTableClearedDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onTableClearedDelegate");
			DataTable.NativeFieldInfoPtr__onTableNewRowDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onTableNewRowDelegate");
			DataTable.NativeFieldInfoPtr__onPropertyChangingDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_onPropertyChangingDelegate");
			DataTable.NativeFieldInfoPtr__rowBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_rowBuilder");
			DataTable.NativeFieldInfoPtr__delayedViews = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_delayedViews");
			DataTable.NativeFieldInfoPtr__dataViewListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_dataViewListeners");
			DataTable.NativeFieldInfoPtr__rowDiffId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_rowDiffId");
			DataTable.NativeFieldInfoPtr__indexesLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_indexesLock");
			DataTable.NativeFieldInfoPtr__ukColumnPositionForInference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_ukColumnPositionForInference");
			DataTable.NativeFieldInfoPtr__remotingFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_remotingFormat");
			DataTable.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "s_objectTypeCount");
			DataTable.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "_objectID");
			DataTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664216);
			DataTable.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664217);
			DataTable.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664218);
			DataTable.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664219);
			DataTable.NativeMethodInfoPtr_SerializeDataTable_Private_Void_SerializationInfo_StreamingContext_Boolean_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664220);
			DataTable.NativeMethodInfoPtr_DeserializeDataTable_Internal_Void_SerializationInfo_StreamingContext_Boolean_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664221);
			DataTable.NativeMethodInfoPtr_SerializeTableSchema_Internal_Void_SerializationInfo_StreamingContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664222);
			DataTable.NativeMethodInfoPtr_DeserializeTableSchema_Internal_Void_SerializationInfo_StreamingContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664223);
			DataTable.NativeMethodInfoPtr_SerializeConstraints_Internal_Void_SerializationInfo_StreamingContext_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664224);
			DataTable.NativeMethodInfoPtr_DeserializeConstraints_Internal_Void_SerializationInfo_StreamingContext_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664225);
			DataTable.NativeMethodInfoPtr_SerializeExpressionColumns_Internal_Void_SerializationInfo_StreamingContext_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664226);
			DataTable.NativeMethodInfoPtr_DeserializeExpressionColumns_Internal_Void_SerializationInfo_StreamingContext_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664227);
			DataTable.NativeMethodInfoPtr_SerializeTableData_Internal_Void_SerializationInfo_StreamingContext_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664228);
			DataTable.NativeMethodInfoPtr_DeserializeTableData_Internal_Void_SerializationInfo_StreamingContext_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664229);
			DataTable.NativeMethodInfoPtr_ConvertToRowState_Private_DataRowState_BitArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664230);
			DataTable.NativeMethodInfoPtr_GetRowAndColumnErrors_Internal_Void_Int32_Hashtable_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664231);
			DataTable.NativeMethodInfoPtr_ConvertToRowError_Private_Void_Int32_Hashtable_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664232);
			DataTable.NativeMethodInfoPtr_get_CaseSensitive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664233);
			DataTable.NativeMethodInfoPtr_set_CaseSensitive_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664234);
			DataTable.NativeMethodInfoPtr_get_AreIndexEventsSuspended_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664235);
			DataTable.NativeMethodInfoPtr_RestoreIndexEvents_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664236);
			DataTable.NativeMethodInfoPtr_SuspendIndexEvents_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664237);
			DataTable.NativeMethodInfoPtr_get_IsTypedDataTable_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664238);
			DataTable.NativeMethodInfoPtr_SetCaseSensitiveValue_Internal_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664239);
			DataTable.NativeMethodInfoPtr_ShouldSerializeCaseSensitive_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664240);
			DataTable.NativeMethodInfoPtr_get_SelfNested_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664241);
			DataTable.NativeMethodInfoPtr_get_LiveIndexes_Internal_get_List_1_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664242);
			DataTable.NativeMethodInfoPtr_get_RemotingFormat_Public_get_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664243);
			DataTable.NativeMethodInfoPtr_set_RemotingFormat_Public_set_Void_SerializationFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664244);
			DataTable.NativeMethodInfoPtr_get_UKColumnPositionForInference_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664245);
			DataTable.NativeMethodInfoPtr_set_UKColumnPositionForInference_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664246);
			DataTable.NativeMethodInfoPtr_get_ChildRelations_Public_get_DataRelationCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664247);
			DataTable.NativeMethodInfoPtr_get_Columns_Public_get_DataColumnCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664248);
			DataTable.NativeMethodInfoPtr_get_CompareInfo_Private_get_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664249);
			DataTable.NativeMethodInfoPtr_get_Constraints_Public_get_ConstraintCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664250);
			DataTable.NativeMethodInfoPtr_ResetConstraints_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664251);
			DataTable.NativeMethodInfoPtr_get_DataSet_Public_get_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664252);
			DataTable.NativeMethodInfoPtr_SetDataSet_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664253);
			DataTable.NativeMethodInfoPtr_get_DisplayExpressionInternal_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664254);
			DataTable.NativeMethodInfoPtr_get_EnforceConstraints_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664255);
			DataTable.NativeMethodInfoPtr_set_EnforceConstraints_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664256);
			DataTable.NativeMethodInfoPtr_get_SuspendEnforceConstraints_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664257);
			DataTable.NativeMethodInfoPtr_set_SuspendEnforceConstraints_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664258);
			DataTable.NativeMethodInfoPtr_EnableConstraints_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664259);
			DataTable.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664260);
			DataTable.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664261);
			DataTable.NativeMethodInfoPtr_get_Locale_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664262);
			DataTable.NativeMethodInfoPtr_set_Locale_Public_set_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664263);
			DataTable.NativeMethodInfoPtr_SetLocaleValue_Internal_Boolean_CultureInfo_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664264);
			DataTable.NativeMethodInfoPtr_ShouldSerializeLocale_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664265);
			DataTable.NativeMethodInfoPtr_get_MinimumCapacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664266);
			DataTable.NativeMethodInfoPtr_set_MinimumCapacity_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664267);
			DataTable.NativeMethodInfoPtr_get_RecordCapacity_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664268);
			DataTable.NativeMethodInfoPtr_get_ElementColumnCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664269);
			DataTable.NativeMethodInfoPtr_set_ElementColumnCount_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664270);
			DataTable.NativeMethodInfoPtr_get_ParentRelations_Public_get_DataRelationCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664271);
			DataTable.NativeMethodInfoPtr_get_MergingData_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664272);
			DataTable.NativeMethodInfoPtr_set_MergingData_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664273);
			DataTable.NativeMethodInfoPtr_get_NestedParentRelations_Internal_get_Il2CppReferenceArray_1_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664274);
			DataTable.NativeMethodInfoPtr_get_SchemaLoading_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664275);
			DataTable.NativeMethodInfoPtr_CacheNestedParent_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664276);
			DataTable.NativeMethodInfoPtr_FindNestedParentRelations_Private_Il2CppReferenceArray_1_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664277);
			DataTable.NativeMethodInfoPtr_get_NestedParentsCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664278);
			DataTable.NativeMethodInfoPtr_get_PrimaryKey_Public_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664279);
			DataTable.NativeMethodInfoPtr_set_PrimaryKey_Public_set_Void_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664280);
			DataTable.NativeMethodInfoPtr_get_Rows_Public_get_DataRowCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664281);
			DataTable.NativeMethodInfoPtr_get_TableName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664282);
			DataTable.NativeMethodInfoPtr_set_TableName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664283);
			DataTable.NativeMethodInfoPtr_get_EncodedTableName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664284);
			DataTable.NativeMethodInfoPtr_GetInheritedNamespace_Private_String_List_1_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664285);
			DataTable.NativeMethodInfoPtr_get_Namespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664286);
			DataTable.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664287);
			DataTable.NativeMethodInfoPtr_IsNamespaceInherited_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664288);
			DataTable.NativeMethodInfoPtr_CheckCascadingNamespaceConflict_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664289);
			DataTable.NativeMethodInfoPtr_CheckNamespaceValidityForNestedRelations_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664290);
			DataTable.NativeMethodInfoPtr_CheckNamespaceValidityForNestedParentRelations_Internal_Void_String_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664291);
			DataTable.NativeMethodInfoPtr_DoRaiseNamespaceChange_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664292);
			DataTable.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664293);
			DataTable.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664294);
			DataTable.NativeMethodInfoPtr_get_XmlText_Internal_get_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664295);
			DataTable.NativeMethodInfoPtr_set_XmlText_Internal_set_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664296);
			DataTable.NativeMethodInfoPtr_get_MaxOccurs_Internal_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664297);
			DataTable.NativeMethodInfoPtr_set_MaxOccurs_Internal_set_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664298);
			DataTable.NativeMethodInfoPtr_get_MinOccurs_Internal_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664299);
			DataTable.NativeMethodInfoPtr_set_MinOccurs_Internal_set_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664300);
			DataTable.NativeMethodInfoPtr_SetKeyValues_Internal_Void_DataKey_Il2CppReferenceArray_1_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664301);
			DataTable.NativeMethodInfoPtr_FindByIndex_Internal_DataRow_Index_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664302);
			DataTable.NativeMethodInfoPtr_FindMergeTarget_Internal_DataRow_DataRow_DataKey_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664303);
			DataTable.NativeMethodInfoPtr_SetMergeRecords_Private_Void_DataRow_Int32_Int32_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664304);
			DataTable.NativeMethodInfoPtr_MergeRow_Internal_DataRow_DataRow_DataRow_Boolean_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664305);
			DataTable.NativeMethodInfoPtr_CreateInstance_Protected_Virtual_New_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664306);
			DataTable.NativeMethodInfoPtr_Clone_Public_Virtual_New_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664307);
			DataTable.NativeMethodInfoPtr_Clone_Internal_DataTable_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664308);
			DataTable.NativeMethodInfoPtr_IncrementalCloneTo_Private_DataTable_DataTable_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664309);
			DataTable.NativeMethodInfoPtr_CloneHierarchy_Private_DataTable_DataTable_DataSet_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664310);
			DataTable.NativeMethodInfoPtr_CloneTo_Private_DataTable_DataTable_DataSet_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664311);
			DataTable.NativeMethodInfoPtr_get_Site_Public_Virtual_get_ISite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664312);
			DataTable.NativeMethodInfoPtr_AddRow_Internal_Void_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664313);
			DataTable.NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664314);
			DataTable.NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int64_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664315);
			DataTable.NativeMethodInfoPtr_CheckNotModifying_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664316);
			DataTable.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664317);
			DataTable.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664318);
			DataTable.NativeMethodInfoPtr_CascadeAll_Internal_Void_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664319);
			DataTable.NativeMethodInfoPtr_CommitRow_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664320);
			DataTable.NativeMethodInfoPtr_Compare_Internal_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664321);
			DataTable.NativeMethodInfoPtr_Compare_Internal_Int32_String_String_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664322);
			DataTable.NativeMethodInfoPtr_IndexOf_Internal_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664323);
			DataTable.NativeMethodInfoPtr_IsSuffix_Internal_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664324);
			DataTable.NativeMethodInfoPtr_DeleteRow_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664325);
			DataTable.NativeMethodInfoPtr_FormatSortString_Internal_String_Il2CppReferenceArray_1_IndexField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664326);
			DataTable.NativeMethodInfoPtr_FreeRecord_Internal_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664327);
			DataTable.NativeMethodInfoPtr_GetIndex_Internal_Index_String_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664328);
			DataTable.NativeMethodInfoPtr_GetIndex_Internal_Index_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664329);
			DataTable.NativeMethodInfoPtr_GetListeners_Internal_List_1_DataViewListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664330);
			DataTable.NativeMethodInfoPtr_GetSpecialHashCode_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664331);
			DataTable.NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664332);
			DataTable.NativeMethodInfoPtr_NewRecord_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664333);
			DataTable.NativeMethodInfoPtr_NewUninitializedRecord_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664334);
			DataTable.NativeMethodInfoPtr_NewRecord_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664335);
			DataTable.NativeMethodInfoPtr_NewEmptyRow_Internal_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664336);
			DataTable.NativeMethodInfoPtr_NewUninitializedRow_Private_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664337);
			DataTable.NativeMethodInfoPtr_NewRow_Public_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664338);
			DataTable.NativeMethodInfoPtr_CreateEmptyRow_Internal_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664339);
			DataTable.NativeMethodInfoPtr_NewRowCreated_Private_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664340);
			DataTable.NativeMethodInfoPtr_NewRow_Internal_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664341);
			DataTable.NativeMethodInfoPtr_NewRowFromBuilder_Protected_Virtual_New_DataRow_DataRowBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664342);
			DataTable.NativeMethodInfoPtr_GetRowType_Protected_Virtual_New_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664343);
			DataTable.NativeMethodInfoPtr_NewRowArray_FamOrAssem_Il2CppReferenceArray_1_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664344);
			DataTable.NativeMethodInfoPtr_get_NeedColumnChangeEvents_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664345);
			DataTable.NativeMethodInfoPtr_OnColumnChanging_FamOrAssem_Virtual_New_Void_DataColumnChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664346);
			DataTable.NativeMethodInfoPtr_OnColumnChanged_FamOrAssem_Virtual_New_Void_DataColumnChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664347);
			DataTable.NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664348);
			DataTable.NativeMethodInfoPtr_OnRemoveColumnInternal_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664349);
			DataTable.NativeMethodInfoPtr_OnRemoveColumn_Protected_Virtual_New_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664350);
			DataTable.NativeMethodInfoPtr_OnRowChanged_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664351);
			DataTable.NativeMethodInfoPtr_OnRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664352);
			DataTable.NativeMethodInfoPtr_OnRowChanged_Protected_Virtual_New_Void_DataRowChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664353);
			DataTable.NativeMethodInfoPtr_OnRowChanging_Protected_Virtual_New_Void_DataRowChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664354);
			DataTable.NativeMethodInfoPtr_OnRowDeleting_Protected_Virtual_New_Void_DataRowChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664355);
			DataTable.NativeMethodInfoPtr_OnRowDeleted_Protected_Virtual_New_Void_DataRowChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664356);
			DataTable.NativeMethodInfoPtr_OnTableCleared_Protected_Virtual_New_Void_DataTableClearEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664357);
			DataTable.NativeMethodInfoPtr_OnTableClearing_Protected_Virtual_New_Void_DataTableClearEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664358);
			DataTable.NativeMethodInfoPtr_OnTableNewRow_Protected_Virtual_New_Void_DataTableNewRowEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664359);
			DataTable.NativeMethodInfoPtr_ParseSortString_Internal_Il2CppReferenceArray_1_IndexField_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664360);
			DataTable.NativeMethodInfoPtr_RaisePropertyChanging_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664361);
			DataTable.NativeMethodInfoPtr_RecordChanged_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664362);
			DataTable.NativeMethodInfoPtr_RecordChanged_Internal_Void_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664363);
			DataTable.NativeMethodInfoPtr_RecordStateChanged_Internal_Void_Int32_DataViewRowState_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664364);
			DataTable.NativeMethodInfoPtr_RecordStateChanged_Internal_Void_Int32_DataViewRowState_DataViewRowState_Int32_DataViewRowState_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664365);
			DataTable.NativeMethodInfoPtr_RemoveRecordFromIndexes_Internal_Il2CppStructArray_1_Int32_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664366);
			DataTable.NativeMethodInfoPtr_InsertRecordToIndexes_Internal_Il2CppStructArray_1_Int32_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664367);
			DataTable.NativeMethodInfoPtr_SilentlySetValue_Internal_Void_DataRow_DataColumn_DataRowVersion_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664368);
			DataTable.NativeMethodInfoPtr_RemoveRow_Internal_Void_DataRow_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664369);
			DataTable.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664370);
			DataTable.NativeMethodInfoPtr_ResetIndexes_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664371);
			DataTable.NativeMethodInfoPtr_ResetInternalIndexes_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664372);
			DataTable.NativeMethodInfoPtr_RollbackRow_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664373);
			DataTable.NativeMethodInfoPtr_RaiseRowChanged_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664374);
			DataTable.NativeMethodInfoPtr_RaiseRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664375);
			DataTable.NativeMethodInfoPtr_RaiseRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664376);
			DataTable.NativeMethodInfoPtr_SetNewRecord_Internal_Void_DataRow_Int32_DataRowAction_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664377);
			DataTable.NativeMethodInfoPtr_SetNewRecordWorker_Private_Void_DataRow_Int32_DataRowAction_Boolean_Boolean_Int32_Boolean_byref_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664378);
			DataTable.NativeMethodInfoPtr_SetOldRecord_Internal_Void_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664379);
			DataTable.NativeMethodInfoPtr_RestoreShadowIndexes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664380);
			DataTable.NativeMethodInfoPtr_SetShadowIndexes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664381);
			DataTable.NativeMethodInfoPtr_ShadowIndexCopy_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664382);
			DataTable.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664383);
			DataTable.NativeMethodInfoPtr_UpdatingCurrent_Internal_Boolean_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664384);
			DataTable.NativeMethodInfoPtr_AddUniqueKey_Internal_DataColumn_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664385);
			DataTable.NativeMethodInfoPtr_AddUniqueKey_Internal_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664386);
			DataTable.NativeMethodInfoPtr_AddForeignKey_Internal_DataColumn_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664387);
			DataTable.NativeMethodInfoPtr_UpdatePropertyDescriptorCollectionCache_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664388);
			DataTable.NativeMethodInfoPtr_GetPropertyDescriptorCollection_Internal_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664389);
			DataTable.NativeMethodInfoPtr_get_TypeName_Internal_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664390);
			DataTable.NativeMethodInfoPtr_set_TypeName_Internal_set_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664391);
			DataTable.NativeMethodInfoPtr_Merge_Public_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664392);
			DataTable.NativeMethodInfoPtr_Merge_Public_Void_DataTable_Boolean_MissingSchemaAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664393);
			DataTable.NativeMethodInfoPtr_WriteXml_Public_Void_XmlWriter_XmlWriteMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664394);
			DataTable.NativeMethodInfoPtr_CheckForClosureOnExpressions_Private_Boolean_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664395);
			DataTable.NativeMethodInfoPtr_CheckForClosureOnExpressionTables_Private_Boolean_List_1_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664396);
			DataTable.NativeMethodInfoPtr_WriteXmlSchema_Public_Void_XmlWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664397);
			DataTable.NativeMethodInfoPtr_RestoreConstraint_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664398);
			DataTable.NativeMethodInfoPtr_IsEmptyXml_Private_Boolean_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664399);
			DataTable.NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_XmlReadMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664400);
			DataTable.NativeMethodInfoPtr_ReadEndElement_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664401);
			DataTable.NativeMethodInfoPtr_ReadXDRSchema_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664402);
			DataTable.NativeMethodInfoPtr_MoveToElement_Internal_Boolean_XmlReader_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664403);
			DataTable.NativeMethodInfoPtr_ReadXmlDiffgram_Private_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664404);
			DataTable.NativeMethodInfoPtr_ReadXSDSchema_Internal_Void_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664405);
			DataTable.NativeMethodInfoPtr_ReadXmlSchema_Internal_Void_XmlReader_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664406);
			DataTable.NativeMethodInfoPtr_CreateTableList_Private_Void_DataTable_List_1_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664407);
			DataTable.NativeMethodInfoPtr_CreateRelationList_Private_Void_List_1_DataTable_List_1_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664408);
			DataTable.NativeMethodInfoPtr_GetDataTableSchema_Public_Static_XmlSchemaComplexType_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664409);
			DataTable.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664410);
			DataTable.NativeMethodInfoPtr_GetSchema_Protected_Virtual_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664411);
			DataTable.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664412);
			DataTable.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664413);
			DataTable.NativeMethodInfoPtr_ReadXmlSerializable_Protected_Virtual_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664414);
			DataTable.NativeMethodInfoPtr_get_RowDiffId_Internal_get_Hashtable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664415);
			DataTable.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664416);
			DataTable.NativeMethodInfoPtr_AddDependentColumn_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664417);
			DataTable.NativeMethodInfoPtr_RemoveDependentColumn_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664418);
			DataTable.NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664419);
			DataTable.NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_DataRow_DataRowAction_List_1_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664420);
			DataTable.NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664421);
			DataTable.NativeMethodInfoPtr_EvaluateDependentExpressions_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664422);
			DataTable.NativeMethodInfoPtr_EvaluateDependentExpressions_Internal_Void_List_1_DataColumn_DataRow_DataRowVersion_List_1_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable>.NativeClassPtr, 100664423);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00009EE4 File Offset: 0x000080E4
		public DataTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x000289EC File Offset: 0x00026BEC
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00028A20 File Offset: 0x00026C20
		public unsafe DataSet _dataSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__dataSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__dataSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00028A48 File Offset: 0x00026C48
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00028A7C File Offset: 0x00026C7C
		public unsafe DataView _defaultView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__defaultView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__defaultView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00028AA4 File Offset: 0x00026CA4
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00028ACC File Offset: 0x00026CCC
		public unsafe long _nextRowID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__nextRowID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__nextRowID)) = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00028AF0 File Offset: 0x00026CF0
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00028B24 File Offset: 0x00026D24
		public unsafe DataRowCollection _rowCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__rowCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__rowCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00028B4C File Offset: 0x00026D4C
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00028B80 File Offset: 0x00026D80
		public unsafe DataColumnCollection _columnCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__columnCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumnCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__columnCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00028BA8 File Offset: 0x00026DA8
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00028BDC File Offset: 0x00026DDC
		public unsafe ConstraintCollection _constraintCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__constraintCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstraintCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__constraintCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00028C04 File Offset: 0x00026E04
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x00028C2C File Offset: 0x00026E2C
		public unsafe int _elementColumnCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__elementColumnCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__elementColumnCount)) = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00028C50 File Offset: 0x00026E50
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x00028C84 File Offset: 0x00026E84
		public unsafe DataRelationCollection _parentRelationsCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__parentRelationsCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRelationCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__parentRelationsCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00028CAC File Offset: 0x00026EAC
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00028CE0 File Offset: 0x00026EE0
		public unsafe DataRelationCollection _childRelationsCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__childRelationsCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRelationCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__childRelationsCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00028D08 File Offset: 0x00026F08
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x00028D3C File Offset: 0x00026F3C
		public unsafe RecordManager _recordManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__recordManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RecordManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__recordManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00028D64 File Offset: 0x00026F64
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00028D98 File Offset: 0x00026F98
		public unsafe List<Index> _indexes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__indexes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Index>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__indexes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00028DC0 File Offset: 0x00026FC0
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00028DF4 File Offset: 0x00026FF4
		public unsafe List<Index> _shadowIndexes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__shadowIndexes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Index>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__shadowIndexes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00028E1C File Offset: 0x0002701C
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00028E44 File Offset: 0x00027044
		public unsafe int _shadowCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__shadowCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__shadowCount)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00028E68 File Offset: 0x00027068
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x00028E9C File Offset: 0x0002709C
		public unsafe PropertyCollection _extendedProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__extendedProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__extendedProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00028EC4 File Offset: 0x000270C4
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00028EED File Offset: 0x000270ED
		public unsafe string _tableName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__tableName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__tableName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00028F14 File Offset: 0x00027114
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00028F3D File Offset: 0x0002713D
		public unsafe string _tableNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__tableNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__tableNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00028F64 File Offset: 0x00027164
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00028F8D File Offset: 0x0002718D
		public unsafe string _tablePrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__tablePrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__tablePrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00028FB4 File Offset: 0x000271B4
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00028FE8 File Offset: 0x000271E8
		public unsafe DataExpression _displayExpression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__displayExpression);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__displayExpression), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00029010 File Offset: 0x00027210
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00029038 File Offset: 0x00027238
		public unsafe bool _fNestedInDataset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__fNestedInDataset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__fNestedInDataset)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0002905C File Offset: 0x0002725C
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00029090 File Offset: 0x00027290
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x000290B8 File Offset: 0x000272B8
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x000290E0 File Offset: 0x000272E0
		public unsafe bool _cultureUserSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__cultureUserSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__cultureUserSet)) = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00029104 File Offset: 0x00027304
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00029138 File Offset: 0x00027338
		public unsafe CompareInfo _compareInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__compareInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__compareInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00029160 File Offset: 0x00027360
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x00029188 File Offset: 0x00027388
		public unsafe CompareOptions _compareFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__compareFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__compareFlags)) = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x000291AC File Offset: 0x000273AC
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x000291E0 File Offset: 0x000273E0
		public unsafe IFormatProvider _formatProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__formatProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__formatProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00029208 File Offset: 0x00027408
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0002923C File Offset: 0x0002743C
		public unsafe StringComparer _hashCodeProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__hashCodeProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringComparer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__hashCodeProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00029264 File Offset: 0x00027464
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0002928C File Offset: 0x0002748C
		public unsafe bool _caseSensitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__caseSensitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__caseSensitive)) = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x000292B0 File Offset: 0x000274B0
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x000292D8 File Offset: 0x000274D8
		public unsafe bool _caseSensitiveUserSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__caseSensitiveUserSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__caseSensitiveUserSet)) = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x000292FC File Offset: 0x000274FC
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x00029325 File Offset: 0x00027525
		public unsafe string _encodedTableName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__encodedTableName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__encodedTableName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0002934C File Offset: 0x0002754C
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00029380 File Offset: 0x00027580
		public unsafe DataColumn _xmlText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__xmlText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__xmlText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x000293A8 File Offset: 0x000275A8
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x000293DC File Offset: 0x000275DC
		public unsafe DataColumn _colUnique
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__colUnique);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__colUnique), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00029404 File Offset: 0x00027604
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0002942C File Offset: 0x0002762C
		public unsafe Decimal _minOccurs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__minOccurs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__minOccurs)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00029450 File Offset: 0x00027650
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x00029478 File Offset: 0x00027678
		public unsafe Decimal _maxOccurs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__maxOccurs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__maxOccurs)) = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0002949C File Offset: 0x0002769C
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x000294C4 File Offset: 0x000276C4
		public unsafe bool _repeatableElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__repeatableElement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__repeatableElement)) = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x000294E8 File Offset: 0x000276E8
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0002951C File Offset: 0x0002771C
		public unsafe Object _typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__typeName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__typeName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00029544 File Offset: 0x00027744
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x00029578 File Offset: 0x00027778
		public unsafe UniqueConstraint _primaryKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__primaryKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniqueConstraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__primaryKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x000295A0 File Offset: 0x000277A0
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x000295D4 File Offset: 0x000277D4
		public unsafe Il2CppReferenceArray<IndexField> _primaryIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__primaryIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexField>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__primaryIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x000295FC File Offset: 0x000277FC
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00029630 File Offset: 0x00027830
		public unsafe Il2CppReferenceArray<DataColumn> _delayedSetPrimaryKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__delayedSetPrimaryKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__delayedSetPrimaryKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00029658 File Offset: 0x00027858
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0002968C File Offset: 0x0002788C
		public unsafe Index _loadIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__loadIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__loadIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x000296B4 File Offset: 0x000278B4
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x000296E8 File Offset: 0x000278E8
		public unsafe Index _loadIndexwithOriginalAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__loadIndexwithOriginalAdded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__loadIndexwithOriginalAdded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00029710 File Offset: 0x00027910
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x00029744 File Offset: 0x00027944
		public unsafe Index _loadIndexwithCurrentDeleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__loadIndexwithCurrentDeleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__loadIndexwithCurrentDeleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0002976C File Offset: 0x0002796C
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x00029794 File Offset: 0x00027994
		public unsafe int _suspendIndexEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__suspendIndexEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__suspendIndexEvents)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x000297B8 File Offset: 0x000279B8
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x000297E0 File Offset: 0x000279E0
		public unsafe bool _inDataLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__inDataLoad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__inDataLoad)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00029804 File Offset: 0x00027A04
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0002982C File Offset: 0x00027A2C
		public unsafe bool _schemaLoading
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__schemaLoading);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__schemaLoading)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00029850 File Offset: 0x00027A50
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x00029878 File Offset: 0x00027A78
		public unsafe bool _enforceConstraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__enforceConstraints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__enforceConstraints)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0002989C File Offset: 0x00027A9C
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x000298C4 File Offset: 0x00027AC4
		public unsafe bool _suspendEnforceConstraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__suspendEnforceConstraints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__suspendEnforceConstraints)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x000298E8 File Offset: 0x00027AE8
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x00029910 File Offset: 0x00027B10
		public unsafe bool fInitInProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr_fInitInProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr_fInitInProgress)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x00029934 File Offset: 0x00027B34
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0002995C File Offset: 0x00027B5C
		public unsafe bool _inLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__inLoad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__inLoad)) = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00029980 File Offset: 0x00027B80
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x000299A8 File Offset: 0x00027BA8
		public unsafe bool _fInLoadDiffgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__fInLoadDiffgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__fInLoadDiffgram)) = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x000299CC File Offset: 0x00027BCC
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x000299F4 File Offset: 0x00027BF4
		public unsafe byte _isTypedDataTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__isTypedDataTable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__isTypedDataTable)) = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00029A18 File Offset: 0x00027C18
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x00029A4C File Offset: 0x00027C4C
		public unsafe Il2CppReferenceArray<DataRow> _emptyDataRowArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__emptyDataRowArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__emptyDataRowArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00029A74 File Offset: 0x00027C74
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x00029AA8 File Offset: 0x00027CA8
		public unsafe PropertyDescriptorCollection _propertyDescriptorCollectionCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__propertyDescriptorCollectionCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__propertyDescriptorCollectionCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00029AD0 File Offset: 0x00027CD0
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00029B04 File Offset: 0x00027D04
		public unsafe Il2CppReferenceArray<DataRelation> _nestedParentRelations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__nestedParentRelations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRelation>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__nestedParentRelations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00029B2C File Offset: 0x00027D2C
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00029B60 File Offset: 0x00027D60
		public unsafe List<DataColumn> _dependentColumns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__dependentColumns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__dependentColumns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00029B88 File Offset: 0x00027D88
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00029BB0 File Offset: 0x00027DB0
		public unsafe bool _mergingData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__mergingData);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__mergingData)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00029BD4 File Offset: 0x00027DD4
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x00029C08 File Offset: 0x00027E08
		public unsafe DataRowChangeEventHandler _onRowChangedDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowChangedDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowChangedDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x00029C30 File Offset: 0x00027E30
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x00029C64 File Offset: 0x00027E64
		public unsafe DataRowChangeEventHandler _onRowChangingDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowChangingDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowChangingDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00029C8C File Offset: 0x00027E8C
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x00029CC0 File Offset: 0x00027EC0
		public unsafe DataRowChangeEventHandler _onRowDeletingDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowDeletingDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowDeletingDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00029CE8 File Offset: 0x00027EE8
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00029D1C File Offset: 0x00027F1C
		public unsafe DataRowChangeEventHandler _onRowDeletedDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowDeletedDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onRowDeletedDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x00029D44 File Offset: 0x00027F44
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00029D78 File Offset: 0x00027F78
		public unsafe DataColumnChangeEventHandler _onColumnChangedDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onColumnChangedDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumnChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onColumnChangedDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00029DA0 File Offset: 0x00027FA0
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00029DD4 File Offset: 0x00027FD4
		public unsafe DataColumnChangeEventHandler _onColumnChangingDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onColumnChangingDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumnChangeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onColumnChangingDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00029DFC File Offset: 0x00027FFC
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00029E30 File Offset: 0x00028030
		public unsafe DataTableClearEventHandler _onTableClearingDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onTableClearingDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTableClearEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onTableClearingDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00029E58 File Offset: 0x00028058
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00029E8C File Offset: 0x0002808C
		public unsafe DataTableClearEventHandler _onTableClearedDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onTableClearedDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTableClearEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onTableClearedDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00029EB4 File Offset: 0x000280B4
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00029EE8 File Offset: 0x000280E8
		public unsafe DataTableNewRowEventHandler _onTableNewRowDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onTableNewRowDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTableNewRowEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onTableNewRowDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00029F10 File Offset: 0x00028110
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x00029F44 File Offset: 0x00028144
		public unsafe PropertyChangedEventHandler _onPropertyChangingDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onPropertyChangingDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__onPropertyChangingDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00029F6C File Offset: 0x0002816C
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00029FA0 File Offset: 0x000281A0
		public unsafe DataRowBuilder _rowBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__rowBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataRowBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__rowBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00029FC8 File Offset: 0x000281C8
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00029FFC File Offset: 0x000281FC
		public unsafe List<DataView> _delayedViews
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__delayedViews);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DataView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__delayedViews), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0002A024 File Offset: 0x00028224
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x0002A058 File Offset: 0x00028258
		public unsafe List<DataViewListener> _dataViewListeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__dataViewListeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DataViewListener>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__dataViewListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0002A080 File Offset: 0x00028280
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x0002A0B4 File Offset: 0x000282B4
		public unsafe Hashtable _rowDiffId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__rowDiffId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__rowDiffId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0002A0DC File Offset: 0x000282DC
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0002A110 File Offset: 0x00028310
		public unsafe ReaderWriterLockSlim _indexesLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__indexesLock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterLockSlim>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__indexesLock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0002A138 File Offset: 0x00028338
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0002A160 File Offset: 0x00028360
		public unsafe int _ukColumnPositionForInference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__ukColumnPositionForInference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__ukColumnPositionForInference)) = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0002A184 File Offset: 0x00028384
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x0002A1AC File Offset: 0x000283AC
		public unsafe SerializationFormat _remotingFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__remotingFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__remotingFormat)) = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0002A1D0 File Offset: 0x000283D0
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x0002A1EE File Offset: 0x000283EE
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataTable.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataTable.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0002A200 File Offset: 0x00028400
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x0002A228 File Offset: 0x00028428
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeFieldInfoPtr__dataSet;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeFieldInfoPtr__defaultView;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeFieldInfoPtr__nextRowID;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeFieldInfoPtr__rowCollection;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeFieldInfoPtr__columnCollection;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeFieldInfoPtr__constraintCollection;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeFieldInfoPtr__elementColumnCount;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeFieldInfoPtr__parentRelationsCollection;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeFieldInfoPtr__childRelationsCollection;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeFieldInfoPtr__recordManager;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeFieldInfoPtr__indexes;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeFieldInfoPtr__shadowIndexes;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeFieldInfoPtr__shadowCount;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeFieldInfoPtr__extendedProperties;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeFieldInfoPtr__tableName;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeFieldInfoPtr__tableNamespace;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeFieldInfoPtr__tablePrefix;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeFieldInfoPtr__displayExpression;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeFieldInfoPtr__fNestedInDataset;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeFieldInfoPtr__cultureUserSet;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeFieldInfoPtr__compareInfo;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeFieldInfoPtr__compareFlags;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeFieldInfoPtr__formatProvider;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeFieldInfoPtr__hashCodeProvider;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeFieldInfoPtr__caseSensitive;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeFieldInfoPtr__caseSensitiveUserSet;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeFieldInfoPtr__encodedTableName;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeFieldInfoPtr__xmlText;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeFieldInfoPtr__colUnique;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeFieldInfoPtr__minOccurs;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeFieldInfoPtr__maxOccurs;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeFieldInfoPtr__repeatableElement;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeFieldInfoPtr__typeName;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeFieldInfoPtr__primaryKey;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeFieldInfoPtr__primaryIndex;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeFieldInfoPtr__delayedSetPrimaryKey;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeFieldInfoPtr__loadIndex;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeFieldInfoPtr__loadIndexwithOriginalAdded;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeFieldInfoPtr__loadIndexwithCurrentDeleted;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeFieldInfoPtr__suspendIndexEvents;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeFieldInfoPtr__inDataLoad;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeFieldInfoPtr__schemaLoading;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeFieldInfoPtr__enforceConstraints;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeFieldInfoPtr__suspendEnforceConstraints;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeFieldInfoPtr_fInitInProgress;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeFieldInfoPtr__inLoad;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeFieldInfoPtr__fInLoadDiffgram;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeFieldInfoPtr__isTypedDataTable;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeFieldInfoPtr__emptyDataRowArray;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeFieldInfoPtr__propertyDescriptorCollectionCache;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeFieldInfoPtr__nestedParentRelations;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeFieldInfoPtr__dependentColumns;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeFieldInfoPtr__mergingData;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeFieldInfoPtr__onRowChangedDelegate;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeFieldInfoPtr__onRowChangingDelegate;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeFieldInfoPtr__onRowDeletingDelegate;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeFieldInfoPtr__onRowDeletedDelegate;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeFieldInfoPtr__onColumnChangedDelegate;

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeFieldInfoPtr__onColumnChangingDelegate;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeFieldInfoPtr__onTableClearingDelegate;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeFieldInfoPtr__onTableClearedDelegate;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeFieldInfoPtr__onTableNewRowDelegate;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeFieldInfoPtr__onPropertyChangingDelegate;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeFieldInfoPtr__rowBuilder;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeFieldInfoPtr__delayedViews;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeFieldInfoPtr__dataViewListeners;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeFieldInfoPtr__rowDiffId;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeFieldInfoPtr__indexesLock;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeFieldInfoPtr__ukColumnPositionForInference;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeFieldInfoPtr__remotingFormat;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeMethodInfoPtr_SerializeDataTable_Private_Void_SerializationInfo_StreamingContext_Boolean_SerializationFormat_0;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeDataTable_Internal_Void_SerializationInfo_StreamingContext_Boolean_SerializationFormat_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_SerializeTableSchema_Internal_Void_SerializationInfo_StreamingContext_Boolean_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeTableSchema_Internal_Void_SerializationInfo_StreamingContext_Boolean_0;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeMethodInfoPtr_SerializeConstraints_Internal_Void_SerializationInfo_StreamingContext_Int32_Boolean_0;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeConstraints_Internal_Void_SerializationInfo_StreamingContext_Int32_Boolean_0;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeMethodInfoPtr_SerializeExpressionColumns_Internal_Void_SerializationInfo_StreamingContext_Int32_0;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeExpressionColumns_Internal_Void_SerializationInfo_StreamingContext_Int32_0;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeMethodInfoPtr_SerializeTableData_Internal_Void_SerializationInfo_StreamingContext_Int32_0;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeTableData_Internal_Void_SerializationInfo_StreamingContext_Int32_0;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToRowState_Private_DataRowState_BitArray_Int32_0;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeMethodInfoPtr_GetRowAndColumnErrors_Internal_Void_Int32_Hashtable_Hashtable_0;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToRowError_Private_Void_Int32_Hashtable_Hashtable_0;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeMethodInfoPtr_get_CaseSensitive_Public_get_Boolean_0;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeMethodInfoPtr_set_CaseSensitive_Public_set_Void_Boolean_0;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeMethodInfoPtr_get_AreIndexEventsSuspended_Internal_get_Boolean_0;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeMethodInfoPtr_RestoreIndexEvents_Internal_Void_Boolean_0;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeMethodInfoPtr_SuspendIndexEvents_Internal_Void_0;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTypedDataTable_Private_get_Boolean_0;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_SetCaseSensitiveValue_Internal_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeCaseSensitive_Internal_Boolean_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr_get_SelfNested_Internal_get_Boolean_0;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr_get_LiveIndexes_Internal_get_List_1_Index_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr_get_RemotingFormat_Public_get_SerializationFormat_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_set_RemotingFormat_Public_set_Void_SerializationFormat_0;

		// Token: 0x040004DD RID: 1245
		private static readonly IntPtr NativeMethodInfoPtr_get_UKColumnPositionForInference_Internal_get_Int32_0;

		// Token: 0x040004DE RID: 1246
		private static readonly IntPtr NativeMethodInfoPtr_set_UKColumnPositionForInference_Internal_set_Void_Int32_0;

		// Token: 0x040004DF RID: 1247
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildRelations_Public_get_DataRelationCollection_0;

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_get_Columns_Public_get_DataColumnCollection_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr_get_CompareInfo_Private_get_CompareInfo_0;

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_get_Constraints_Public_get_ConstraintCollection_0;

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeMethodInfoPtr_ResetConstraints_Private_Void_0;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeMethodInfoPtr_get_DataSet_Public_get_DataSet_0;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeMethodInfoPtr_SetDataSet_Internal_Void_DataSet_0;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayExpressionInternal_Internal_get_String_0;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeMethodInfoPtr_get_EnforceConstraints_Internal_get_Boolean_0;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr_set_EnforceConstraints_Internal_set_Void_Boolean_0;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_get_SuspendEnforceConstraints_Internal_get_Boolean_0;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeMethodInfoPtr_set_SuspendEnforceConstraints_Internal_set_Void_Boolean_0;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_EnableConstraints_Internal_Void_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_get_Locale_Public_get_CultureInfo_0;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_set_Locale_Public_set_Void_CultureInfo_0;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeMethodInfoPtr_SetLocaleValue_Internal_Boolean_CultureInfo_Boolean_Boolean_0;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeLocale_Internal_Boolean_0;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeMethodInfoPtr_get_MinimumCapacity_Public_get_Int32_0;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeMethodInfoPtr_set_MinimumCapacity_Public_set_Void_Int32_0;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeMethodInfoPtr_get_RecordCapacity_Internal_get_Int32_0;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementColumnCount_Internal_get_Int32_0;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeMethodInfoPtr_set_ElementColumnCount_Internal_set_Void_Int32_0;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentRelations_Public_get_DataRelationCollection_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_get_MergingData_Internal_get_Boolean_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_set_MergingData_Internal_set_Void_Boolean_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_get_NestedParentRelations_Internal_get_Il2CppReferenceArray_1_DataRelation_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaLoading_Internal_get_Boolean_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_CacheNestedParent_Internal_Void_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_FindNestedParentRelations_Private_Il2CppReferenceArray_1_DataRelation_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_get_NestedParentsCount_Internal_get_Int32_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryKey_Public_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_set_PrimaryKey_Public_set_Void_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_get_Rows_Public_get_DataRowCollection_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_get_TableName_Public_get_String_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_set_TableName_Public_set_Void_String_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_get_EncodedTableName_Internal_get_String_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_GetInheritedNamespace_Private_String_List_1_DataTable_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_String_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_IsNamespaceInherited_Internal_Boolean_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_CheckCascadingNamespaceConflict_Internal_Void_String_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_CheckNamespaceValidityForNestedRelations_Internal_Void_String_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_CheckNamespaceValidityForNestedParentRelations_Internal_Void_String_DataTable_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_DoRaiseNamespaceChange_Internal_Void_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlText_Internal_get_DataColumn_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlText_Internal_set_Void_DataColumn_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxOccurs_Internal_get_Decimal_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxOccurs_Internal_set_Void_Decimal_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_get_MinOccurs_Internal_get_Decimal_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_set_MinOccurs_Internal_set_Void_Decimal_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyValues_Internal_Void_DataKey_Il2CppReferenceArray_1_Object_Int32_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_FindByIndex_Internal_DataRow_Index_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_FindMergeTarget_Internal_DataRow_DataRow_DataKey_Index_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_SetMergeRecords_Private_Void_DataRow_Int32_Int32_DataRowAction_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_MergeRow_Internal_DataRow_DataRow_DataRow_Boolean_Index_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Protected_Virtual_New_DataTable_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_DataTable_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_DataTable_DataSet_0;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_IncrementalCloneTo_Private_DataTable_DataTable_DataTable_0;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_CloneHierarchy_Private_DataTable_DataTable_DataSet_Hashtable_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_CloneTo_Private_DataTable_DataTable_DataSet_Boolean_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_get_Site_Public_Virtual_get_ISite_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_AddRow_Internal_Void_DataRow_Int32_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int32_Int32_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int64_Int32_Boolean_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_CheckNotModifying_Internal_Void_DataRow_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_CascadeAll_Internal_Void_DataRow_DataRowAction_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_CommitRow_Internal_Void_DataRow_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Internal_Int32_String_String_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Internal_Int32_String_String_CompareInfo_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Internal_Int32_String_String_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_IsSuffix_Internal_Boolean_String_String_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRow_Internal_Void_DataRow_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_FormatSortString_Internal_String_Il2CppReferenceArray_1_IndexField_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_FreeRecord_Internal_Void_byref_Int32_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_GetIndex_Internal_Index_String_DataViewRowState_IFilter_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_GetIndex_Internal_Index_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_GetListeners_Internal_List_1_DataViewListener_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_GetSpecialHashCode_Internal_Int32_String_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_InsertRow_Internal_Void_DataRow_Int64_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_NewRecord_Internal_Int32_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_NewUninitializedRecord_Internal_Int32_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_NewRecord_Internal_Int32_Int32_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_NewEmptyRow_Internal_DataRow_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_NewUninitializedRow_Private_DataRow_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_NewRow_Public_DataRow_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_CreateEmptyRow_Internal_DataRow_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_NewRowCreated_Private_Void_DataRow_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_NewRow_Internal_DataRow_Int32_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_NewRowFromBuilder_Protected_Virtual_New_DataRow_DataRowBuilder_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr_GetRowType_Protected_Virtual_New_Type_0;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeMethodInfoPtr_NewRowArray_FamOrAssem_Il2CppReferenceArray_1_DataRow_Int32_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr_get_NeedColumnChangeEvents_Internal_get_Boolean_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_OnColumnChanging_FamOrAssem_Virtual_New_Void_DataColumnChangeEventArgs_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_OnColumnChanged_FamOrAssem_Virtual_New_Void_DataColumnChangeEventArgs_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoveColumnInternal_Internal_Void_DataColumn_0;

		// Token: 0x04000546 RID: 1350
		private static readonly IntPtr NativeMethodInfoPtr_OnRemoveColumn_Protected_Virtual_New_Void_DataColumn_0;

		// Token: 0x04000547 RID: 1351
		private static readonly IntPtr NativeMethodInfoPtr_OnRowChanged_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0;

		// Token: 0x04000548 RID: 1352
		private static readonly IntPtr NativeMethodInfoPtr_OnRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0;

		// Token: 0x04000549 RID: 1353
		private static readonly IntPtr NativeMethodInfoPtr_OnRowChanged_Protected_Virtual_New_Void_DataRowChangeEventArgs_0;

		// Token: 0x0400054A RID: 1354
		private static readonly IntPtr NativeMethodInfoPtr_OnRowChanging_Protected_Virtual_New_Void_DataRowChangeEventArgs_0;

		// Token: 0x0400054B RID: 1355
		private static readonly IntPtr NativeMethodInfoPtr_OnRowDeleting_Protected_Virtual_New_Void_DataRowChangeEventArgs_0;

		// Token: 0x0400054C RID: 1356
		private static readonly IntPtr NativeMethodInfoPtr_OnRowDeleted_Protected_Virtual_New_Void_DataRowChangeEventArgs_0;

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_OnTableCleared_Protected_Virtual_New_Void_DataTableClearEventArgs_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_OnTableClearing_Protected_Virtual_New_Void_DataTableClearEventArgs_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_OnTableNewRow_Protected_Virtual_New_Void_DataTableNewRowEventArgs_0;

		// Token: 0x04000550 RID: 1360
		private static readonly IntPtr NativeMethodInfoPtr_ParseSortString_Internal_Il2CppReferenceArray_1_IndexField_String_0;

		// Token: 0x04000551 RID: 1361
		private static readonly IntPtr NativeMethodInfoPtr_RaisePropertyChanging_Internal_Void_String_0;

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr_RecordChanged_Internal_Void_Int32_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_RecordChanged_Internal_Void_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr_RecordStateChanged_Internal_Void_Int32_DataViewRowState_DataViewRowState_0;

		// Token: 0x04000555 RID: 1365
		private static readonly IntPtr NativeMethodInfoPtr_RecordStateChanged_Internal_Void_Int32_DataViewRowState_DataViewRowState_Int32_DataViewRowState_DataViewRowState_0;

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeMethodInfoPtr_RemoveRecordFromIndexes_Internal_Il2CppStructArray_1_Int32_DataRow_DataRowVersion_0;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeMethodInfoPtr_InsertRecordToIndexes_Internal_Il2CppStructArray_1_Int32_DataRow_DataRowVersion_0;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeMethodInfoPtr_SilentlySetValue_Internal_Void_DataRow_DataColumn_DataRowVersion_Object_0;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeMethodInfoPtr_RemoveRow_Internal_Void_DataRow_Boolean_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_ResetIndexes_Internal_Void_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_ResetInternalIndexes_Internal_Void_DataColumn_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_RollbackRow_Internal_Void_DataRow_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRowChanged_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRowChanging_Private_DataRowChangeEventArgs_DataRowChangeEventArgs_DataRow_DataRowAction_Boolean_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_SetNewRecord_Internal_Void_DataRow_Int32_DataRowAction_Boolean_Boolean_Boolean_0;

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_SetNewRecordWorker_Private_Void_DataRow_Int32_DataRowAction_Boolean_Boolean_Int32_Boolean_byref_Exception_0;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeMethodInfoPtr_SetOldRecord_Internal_Void_DataRow_Int32_0;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr_RestoreShadowIndexes_Private_Void_0;

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr_SetShadowIndexes_Private_Void_0;

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeMethodInfoPtr_ShadowIndexCopy_Internal_Void_0;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeMethodInfoPtr_UpdatingCurrent_Internal_Boolean_DataRow_DataRowAction_0;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeMethodInfoPtr_AddUniqueKey_Internal_DataColumn_Int32_0;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeMethodInfoPtr_AddUniqueKey_Internal_DataColumn_0;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_AddForeignKey_Internal_DataColumn_DataColumn_0;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePropertyDescriptorCollectionCache_Internal_Void_0;

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyDescriptorCollection_Internal_PropertyDescriptorCollection_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Internal_get_XmlQualifiedName_0;

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeName_Internal_set_Void_XmlQualifiedName_0;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeMethodInfoPtr_Merge_Public_Void_DataTable_0;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr_Merge_Public_Void_DataTable_Boolean_MissingSchemaAction_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_WriteXml_Public_Void_XmlWriter_XmlWriteMode_Boolean_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_CheckForClosureOnExpressions_Private_Boolean_DataTable_Boolean_0;

		// Token: 0x04000574 RID: 1396
		private static readonly IntPtr NativeMethodInfoPtr_CheckForClosureOnExpressionTables_Private_Boolean_List_1_DataTable_0;

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_WriteXmlSchema_Public_Void_XmlWriter_Boolean_0;

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeMethodInfoPtr_RestoreConstraint_Private_Void_Boolean_0;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeMethodInfoPtr_IsEmptyXml_Private_Boolean_XmlReader_0;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeMethodInfoPtr_ReadXml_Internal_XmlReadMode_XmlReader_XmlReadMode_Boolean_0;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeMethodInfoPtr_ReadEndElement_Internal_Void_XmlReader_0;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_ReadXDRSchema_Internal_Void_XmlReader_0;

		// Token: 0x0400057B RID: 1403
		private static readonly IntPtr NativeMethodInfoPtr_MoveToElement_Internal_Boolean_XmlReader_Int32_0;

		// Token: 0x0400057C RID: 1404
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlDiffgram_Private_Void_XmlReader_0;

		// Token: 0x0400057D RID: 1405
		private static readonly IntPtr NativeMethodInfoPtr_ReadXSDSchema_Internal_Void_XmlReader_Boolean_0;

		// Token: 0x0400057E RID: 1406
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlSchema_Internal_Void_XmlReader_Boolean_0;

		// Token: 0x0400057F RID: 1407
		private static readonly IntPtr NativeMethodInfoPtr_CreateTableList_Private_Void_DataTable_List_1_DataTable_0;

		// Token: 0x04000580 RID: 1408
		private static readonly IntPtr NativeMethodInfoPtr_CreateRelationList_Private_Void_List_1_DataTable_List_1_DataRelation_0;

		// Token: 0x04000581 RID: 1409
		private static readonly IntPtr NativeMethodInfoPtr_GetDataTableSchema_Public_Static_XmlSchemaComplexType_XmlSchemaSet_0;

		// Token: 0x04000582 RID: 1410
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000583 RID: 1411
		private static readonly IntPtr NativeMethodInfoPtr_GetSchema_Protected_Virtual_New_XmlSchema_0;

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000585 RID: 1413
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000586 RID: 1414
		private static readonly IntPtr NativeMethodInfoPtr_ReadXmlSerializable_Protected_Virtual_New_Void_XmlReader_0;

		// Token: 0x04000587 RID: 1415
		private static readonly IntPtr NativeMethodInfoPtr_get_RowDiffId_Internal_get_Hashtable_0;

		// Token: 0x04000588 RID: 1416
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;

		// Token: 0x04000589 RID: 1417
		private static readonly IntPtr NativeMethodInfoPtr_AddDependentColumn_Internal_Void_DataColumn_0;

		// Token: 0x0400058A RID: 1418
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDependentColumn_Internal_Void_DataColumn_0;

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_DataRow_DataRowAction_List_1_DataRow_0;

		// Token: 0x0400058D RID: 1421
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateExpressions_Internal_Void_DataColumn_0;

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateDependentExpressions_Internal_Void_DataColumn_0;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateDependentExpressions_Internal_Void_List_1_DataColumn_DataRow_DataRowVersion_List_1_DataRow_0;

		// Token: 0x02000045 RID: 69
		public sealed class RowDiffIdUsageSection : ValueType
		{
			// Token: 0x060006D0 RID: 1744 RVA: 0x0002A24C File Offset: 0x0002844C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 687455, RefRangeEnd = 687456, XrefRangeStart = 687452, XrefRangeEnd = 687455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Prepare(DataTable table)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.RowDiffIdUsageSection.NativeMethodInfoPtr_Prepare_Internal_Void_DataTable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x0002A2AC File Offset: 0x000284AC
			// Note: this type is marked as 'beforefieldinit'.
			static RowDiffIdUsageSection()
			{
				Il2CppClassPointerStore<DataTable.RowDiffIdUsageSection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "RowDiffIdUsageSection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataTable.RowDiffIdUsageSection>.NativeClassPtr);
				DataTable.RowDiffIdUsageSection.NativeFieldInfoPtr__targetTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable.RowDiffIdUsageSection>.NativeClassPtr, "_targetTable");
				DataTable.RowDiffIdUsageSection.NativeMethodInfoPtr_Prepare_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable.RowDiffIdUsageSection>.NativeClassPtr, 100664424);
			}

			// Token: 0x060006D2 RID: 1746 RVA: 0x0000E777 File Offset: 0x0000C977
			public RowDiffIdUsageSection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x0002A2FF File Offset: 0x000284FF
			public RowDiffIdUsageSection()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTable.RowDiffIdUsageSection>.NativeClassPtr))
			{
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0002A314 File Offset: 0x00028514
			// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0002A348 File Offset: 0x00028548
			public unsafe DataTable _targetTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.RowDiffIdUsageSection.NativeFieldInfoPtr__targetTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.RowDiffIdUsageSection.NativeFieldInfoPtr__targetTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000590 RID: 1424
			private static readonly IntPtr NativeFieldInfoPtr__targetTable;

			// Token: 0x04000591 RID: 1425
			private static readonly IntPtr NativeMethodInfoPtr_Prepare_Internal_Void_DataTable_0;
		}

		// Token: 0x02000046 RID: 70
		public sealed class DSRowDiffIdUsageSection : ValueType
		{
			// Token: 0x060006D6 RID: 1750 RVA: 0x0002A370 File Offset: 0x00028570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 687456, XrefRangeEnd = 687460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Prepare(DataSet ds)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ds);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTable.DSRowDiffIdUsageSection.NativeMethodInfoPtr_Prepare_Internal_Void_DataSet_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x0002A3D0 File Offset: 0x000285D0
			// Note: this type is marked as 'beforefieldinit'.
			static DSRowDiffIdUsageSection()
			{
				Il2CppClassPointerStore<DataTable.DSRowDiffIdUsageSection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DataTable>.NativeClassPtr, "DSRowDiffIdUsageSection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataTable.DSRowDiffIdUsageSection>.NativeClassPtr);
				DataTable.DSRowDiffIdUsageSection.NativeFieldInfoPtr__targetDS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataTable.DSRowDiffIdUsageSection>.NativeClassPtr, "_targetDS");
				DataTable.DSRowDiffIdUsageSection.NativeMethodInfoPtr_Prepare_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTable.DSRowDiffIdUsageSection>.NativeClassPtr, 100664425);
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x0000E777 File Offset: 0x0000C977
			public DSRowDiffIdUsageSection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x0002A423 File Offset: 0x00028623
			public DSRowDiffIdUsageSection()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTable.DSRowDiffIdUsageSection>.NativeClassPtr))
			{
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x060006DA RID: 1754 RVA: 0x0002A438 File Offset: 0x00028638
			// (set) Token: 0x060006DB RID: 1755 RVA: 0x0002A46C File Offset: 0x0002866C
			public unsafe DataSet _targetDS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.DSRowDiffIdUsageSection.NativeFieldInfoPtr__targetDS);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataTable.DSRowDiffIdUsageSection.NativeFieldInfoPtr__targetDS), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000592 RID: 1426
			private static readonly IntPtr NativeFieldInfoPtr__targetDS;

			// Token: 0x04000593 RID: 1427
			private static readonly IntPtr NativeMethodInfoPtr_Prepare_Internal_Void_DataSet_0;
		}
	}
}
