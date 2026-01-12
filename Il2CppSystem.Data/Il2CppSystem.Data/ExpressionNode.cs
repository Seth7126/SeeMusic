using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Data.Common;

namespace Il2CppSystem.Data
{
	// Token: 0x0200005C RID: 92
	public class ExpressionNode : Object
	{
		// Token: 0x0600085D RID: 2141 RVA: 0x00032540 File Offset: 0x00030740
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionNode(DataTable table)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr__ctor_Protected_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000325A4 File Offset: 0x000307A4
		public unsafe IFormatProvider FormatProvider
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 693706, RefRangeEnd = 693724, XrefRangeStart = 693701, XrefRangeEnd = 693706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr3) : null;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x000325FC File Offset: 0x000307FC
		public unsafe virtual bool IsSqlColumn
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_get_IsSqlColumn_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00032658 File Offset: 0x00030858
		public unsafe DataTable table
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_get_table_Protected_get_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x000326B0 File Offset: 0x000308B0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_BindTable_Protected_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0003270C File Offset: 0x0003090C
		[CallerCount(0)]
		public unsafe virtual void Bind(DataTable table, List<DataColumn> list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_Bind_Internal_Abstract_Virtual_New_Void_DataTable_List_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00032788 File Offset: 0x00030988
		[CallerCount(0)]
		public unsafe virtual Object Eval()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000327EC File Offset: 0x000309EC
		[CallerCount(0)]
		public unsafe virtual Object Eval(DataRow row, DataRowVersion version)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_DataRow_DataRowVersion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00032878 File Offset: 0x00030A78
		[CallerCount(0)]
		public unsafe virtual Object Eval(Il2CppStructArray<int> recordNos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recordNos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000328F0 File Offset: 0x00030AF0
		[CallerCount(0)]
		public unsafe virtual bool IsConstant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_IsConstant_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0003294C File Offset: 0x00030B4C
		[CallerCount(0)]
		public unsafe virtual bool IsTableConstant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_IsTableConstant_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x000329A8 File Offset: 0x00030BA8
		[CallerCount(0)]
		public unsafe virtual bool HasLocalAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_HasLocalAggregate_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00032A04 File Offset: 0x00030C04
		[CallerCount(0)]
		public unsafe virtual bool HasRemoteAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_HasRemoteAggregate_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00032A60 File Offset: 0x00030C60
		[CallerCount(0)]
		public unsafe virtual ExpressionNode Optimize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_Optimize_Internal_Abstract_Virtual_New_ExpressionNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr3) : null;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00032AC4 File Offset: 0x00030CC4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool DependsOn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExpressionNode.NativeMethodInfoPtr_DependsOn_Internal_Virtual_New_Boolean_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00032B38 File Offset: 0x00030D38
		[CallerCount(0)]
		public unsafe static bool IsInteger(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsInteger_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00032B8C File Offset: 0x00030D8C
		[CallerCount(0)]
		public unsafe static bool IsIntegerSql(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsIntegerSql_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00032BE0 File Offset: 0x00030DE0
		[CallerCount(0)]
		public unsafe static bool IsSigned(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsSigned_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00032C34 File Offset: 0x00030E34
		[CallerCount(0)]
		public unsafe static bool IsSignedSql(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsSignedSql_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00032C88 File Offset: 0x00030E88
		[CallerCount(0)]
		public unsafe static bool IsUnsigned(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsUnsigned_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00032CDC File Offset: 0x00030EDC
		[CallerCount(0)]
		public unsafe static bool IsUnsignedSql(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsUnsignedSql_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00032D30 File Offset: 0x00030F30
		[CallerCount(0)]
		public unsafe static bool IsNumeric(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsNumeric_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00032D84 File Offset: 0x00030F84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 693724, RefRangeEnd = 693726, XrefRangeStart = 693724, XrefRangeEnd = 693724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNumericSql(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsNumericSql_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00032DD8 File Offset: 0x00030FD8
		[CallerCount(0)]
		public unsafe static bool IsFloat(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsFloat_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00032E2C File Offset: 0x0003102C
		[CallerCount(0)]
		public unsafe static bool IsFloatSql(StorageType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionNode.NativeMethodInfoPtr_IsFloatSql_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00032E80 File Offset: 0x00031080
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionNode()
		{
			Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ExpressionNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr);
			ExpressionNode.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, "_table");
			ExpressionNode.NativeMethodInfoPtr__ctor_Protected_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664624);
			ExpressionNode.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664625);
			ExpressionNode.NativeMethodInfoPtr_get_IsSqlColumn_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664626);
			ExpressionNode.NativeMethodInfoPtr_get_table_Protected_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664627);
			ExpressionNode.NativeMethodInfoPtr_BindTable_Protected_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664628);
			ExpressionNode.NativeMethodInfoPtr_Bind_Internal_Abstract_Virtual_New_Void_DataTable_List_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664629);
			ExpressionNode.NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664630);
			ExpressionNode.NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664631);
			ExpressionNode.NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664632);
			ExpressionNode.NativeMethodInfoPtr_IsConstant_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664633);
			ExpressionNode.NativeMethodInfoPtr_IsTableConstant_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664634);
			ExpressionNode.NativeMethodInfoPtr_HasLocalAggregate_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664635);
			ExpressionNode.NativeMethodInfoPtr_HasRemoteAggregate_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664636);
			ExpressionNode.NativeMethodInfoPtr_Optimize_Internal_Abstract_Virtual_New_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664637);
			ExpressionNode.NativeMethodInfoPtr_DependsOn_Internal_Virtual_New_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664638);
			ExpressionNode.NativeMethodInfoPtr_IsInteger_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664639);
			ExpressionNode.NativeMethodInfoPtr_IsIntegerSql_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664640);
			ExpressionNode.NativeMethodInfoPtr_IsSigned_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664641);
			ExpressionNode.NativeMethodInfoPtr_IsSignedSql_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664642);
			ExpressionNode.NativeMethodInfoPtr_IsUnsigned_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664643);
			ExpressionNode.NativeMethodInfoPtr_IsUnsignedSql_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664644);
			ExpressionNode.NativeMethodInfoPtr_IsNumeric_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664645);
			ExpressionNode.NativeMethodInfoPtr_IsNumericSql_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664646);
			ExpressionNode.NativeMethodInfoPtr_IsFloat_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664647);
			ExpressionNode.NativeMethodInfoPtr_IsFloatSql_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionNode>.NativeClassPtr, 100664648);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x000022B0 File Offset: 0x000004B0
		public ExpressionNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x000330B8 File Offset: 0x000312B8
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x000330EC File Offset: 0x000312EC
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionNode.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionNode.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006D6 RID: 1750
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040006D7 RID: 1751
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_DataTable_0;

		// Token: 0x040006D8 RID: 1752
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0;

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSqlColumn_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeMethodInfoPtr_get_table_Protected_get_DataTable_0;

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeMethodInfoPtr_BindTable_Protected_Void_DataTable_0;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Internal_Abstract_Virtual_New_Void_DataTable_List_1_DataColumn_0;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_0;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_DataRow_DataRowVersion_0;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Internal_Abstract_Virtual_New_Object_Il2CppStructArray_1_Int32_0;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeMethodInfoPtr_IsConstant_Internal_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr_IsTableConstant_Internal_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_HasLocalAggregate_Internal_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_HasRemoteAggregate_Internal_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_Optimize_Internal_Abstract_Virtual_New_ExpressionNode_0;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeMethodInfoPtr_DependsOn_Internal_Virtual_New_Boolean_DataColumn_0;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeMethodInfoPtr_IsInteger_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr_IsIntegerSql_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_IsSigned_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_IsSignedSql_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeMethodInfoPtr_IsUnsigned_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeMethodInfoPtr_IsUnsignedSql_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeMethodInfoPtr_IsNumeric_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr_IsNumericSql_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_IsFloat_Internal_Static_Boolean_StorageType_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_IsFloatSql_Internal_Static_Boolean_StorageType_0;
	}
}
