using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Data.Common;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.Data
{
	// Token: 0x02000057 RID: 87
	public class BinaryNode : ExpressionNode
	{
		// Token: 0x06000803 RID: 2051 RVA: 0x0003022C File Offset: 0x0002E42C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693028, XrefRangeEnd = 693032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryNode(DataTable table, int op, ExpressionNode left, ExpressionNode right)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Int32_ExpressionNode_ExpressionNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x000302D4 File Offset: 0x0002E4D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693032, XrefRangeEnd = 693034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Bind(DataTable table, List<DataColumn> list)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_Bind_Internal_Virtual_Void_DataTable_List_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00030350 File Offset: 0x0002E550
		[CallerCount(0)]
		public unsafe override Object Eval()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_Eval_Internal_Virtual_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000303B4 File Offset: 0x0002E5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693034, XrefRangeEnd = 693035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object Eval(DataRow row, DataRowVersion version)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_Eval_Internal_Virtual_Object_DataRow_DataRowVersion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00030440 File Offset: 0x0002E640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693035, XrefRangeEnd = 693036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object Eval(Il2CppStructArray<int> recordNos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recordNos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_Eval_Internal_Virtual_Object_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x000304B8 File Offset: 0x0002E6B8
		[CallerCount(0)]
		public unsafe override bool IsConstant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_IsConstant_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00030514 File Offset: 0x0002E714
		[CallerCount(0)]
		public unsafe override bool IsTableConstant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_IsTableConstant_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00030570 File Offset: 0x0002E770
		[CallerCount(0)]
		public unsafe override bool HasLocalAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_HasLocalAggregate_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000305CC File Offset: 0x0002E7CC
		[CallerCount(0)]
		public unsafe override bool HasRemoteAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_HasRemoteAggregate_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00030628 File Offset: 0x0002E828
		[CallerCount(0)]
		public unsafe override bool DependsOn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_DependsOn_Internal_Virtual_Boolean_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0003069C File Offset: 0x0002E89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693036, XrefRangeEnd = 693055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ExpressionNode Optimize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryNode.NativeMethodInfoPtr_Optimize_Internal_Virtual_ExpressionNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr3) : null;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00030700 File Offset: 0x0002E900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693055, XrefRangeEnd = 693058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTypeMismatchError(int op, Type left, Type right)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_SetTypeMismatchError_Internal_Void_Int32_Type_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00030784 File Offset: 0x0002E984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693058, XrefRangeEnd = 693059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Eval(ExpressionNode expr, DataRow row, DataRowVersion version, Il2CppStructArray<int> recordNos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(recordNos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_Eval_Private_Static_Object_ExpressionNode_DataRow_DataRowVersion_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00030828 File Offset: 0x0002EA28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693059, XrefRangeEnd = 693060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int BinaryCompare(Object vLeft, Object vRight, StorageType resultType, int op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vLeft);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vRight);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resultType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_BinaryCompare_Internal_Int32_Object_Object_StorageType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x000308D0 File Offset: 0x0002EAD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 693267, RefRangeEnd = 693268, XrefRangeStart = 693060, XrefRangeEnd = 693267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int BinaryCompare(Object vLeft, Object vRight, StorageType resultType, int op, CompareInfo comparer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vLeft);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vRight);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resultType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_BinaryCompare_Internal_Int32_Object_Object_StorageType_Int32_CompareInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00030990 File Offset: 0x0002EB90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 693315, RefRangeEnd = 693317, XrefRangeStart = 693268, XrefRangeEnd = 693315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object EvalBinaryOp(int op, ExpressionNode left, ExpressionNode right, DataRow row, DataRowVersion version, Il2CppStructArray<int> recordNos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(recordNos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_EvalBinaryOp_Private_Object_Int32_ExpressionNode_ExpressionNode_DataRow_DataRowVersion_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00030A6C File Offset: 0x0002EC6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 693317, RefRangeEnd = 693321, XrefRangeStart = 693317, XrefRangeEnd = 693317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryNode.DataTypePrecedence GetPrecedence(StorageType storageType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref storageType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_GetPrecedence_Private_DataTypePrecedence_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00030AD0 File Offset: 0x0002ECD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 693321, RefRangeEnd = 693323, XrefRangeStart = 693321, XrefRangeEnd = 693321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StorageType GetPrecedenceType(BinaryNode.DataTypePrecedence code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_GetPrecedenceType_Private_Static_StorageType_DataTypePrecedence_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00030B24 File Offset: 0x0002ED24
		[CallerCount(0)]
		public unsafe bool IsMixed(StorageType left, StorageType right)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_IsMixed_Private_Boolean_StorageType_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00030B9C File Offset: 0x0002ED9C
		[CallerCount(0)]
		public unsafe bool IsMixedSql(StorageType left, StorageType right)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_IsMixedSql_Private_Boolean_StorageType_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00030C14 File Offset: 0x0002EE14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693323, XrefRangeEnd = 693351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StorageType ResultType(StorageType left, StorageType right, bool lc, bool rc, int op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lc;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rc;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_ResultType_Internal_StorageType_StorageType_StorageType_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00030CC4 File Offset: 0x0002EEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693351, XrefRangeEnd = 693360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StorageType ResultSqlType(StorageType left, StorageType right, bool lc, bool rc, int op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref left;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref right;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lc;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rc;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_ResultSqlType_Internal_StorageType_StorageType_StorageType_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00030D74 File Offset: 0x0002EF74
		[CallerCount(0)]
		public unsafe int SqlResultType(int typeCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryNode.NativeMethodInfoPtr_SqlResultType_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00030DD8 File Offset: 0x0002EFD8
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryNode()
		{
			Il2CppClassPointerStore<BinaryNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "BinaryNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr);
			BinaryNode.NativeFieldInfoPtr__op = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, "_op");
			BinaryNode.NativeFieldInfoPtr__left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, "_left");
			BinaryNode.NativeFieldInfoPtr__right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, "_right");
			BinaryNode.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Int32_ExpressionNode_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664570);
			BinaryNode.NativeMethodInfoPtr_Bind_Internal_Virtual_Void_DataTable_List_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664571);
			BinaryNode.NativeMethodInfoPtr_Eval_Internal_Virtual_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664572);
			BinaryNode.NativeMethodInfoPtr_Eval_Internal_Virtual_Object_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664573);
			BinaryNode.NativeMethodInfoPtr_Eval_Internal_Virtual_Object_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664574);
			BinaryNode.NativeMethodInfoPtr_IsConstant_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664575);
			BinaryNode.NativeMethodInfoPtr_IsTableConstant_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664576);
			BinaryNode.NativeMethodInfoPtr_HasLocalAggregate_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664577);
			BinaryNode.NativeMethodInfoPtr_HasRemoteAggregate_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664578);
			BinaryNode.NativeMethodInfoPtr_DependsOn_Internal_Virtual_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664579);
			BinaryNode.NativeMethodInfoPtr_Optimize_Internal_Virtual_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664580);
			BinaryNode.NativeMethodInfoPtr_SetTypeMismatchError_Internal_Void_Int32_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664581);
			BinaryNode.NativeMethodInfoPtr_Eval_Private_Static_Object_ExpressionNode_DataRow_DataRowVersion_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664582);
			BinaryNode.NativeMethodInfoPtr_BinaryCompare_Internal_Int32_Object_Object_StorageType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664583);
			BinaryNode.NativeMethodInfoPtr_BinaryCompare_Internal_Int32_Object_Object_StorageType_Int32_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664584);
			BinaryNode.NativeMethodInfoPtr_EvalBinaryOp_Private_Object_Int32_ExpressionNode_ExpressionNode_DataRow_DataRowVersion_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664585);
			BinaryNode.NativeMethodInfoPtr_GetPrecedence_Private_DataTypePrecedence_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664586);
			BinaryNode.NativeMethodInfoPtr_GetPrecedenceType_Private_Static_StorageType_DataTypePrecedence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664587);
			BinaryNode.NativeMethodInfoPtr_IsMixed_Private_Boolean_StorageType_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664588);
			BinaryNode.NativeMethodInfoPtr_IsMixedSql_Private_Boolean_StorageType_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664589);
			BinaryNode.NativeMethodInfoPtr_ResultType_Internal_StorageType_StorageType_StorageType_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664590);
			BinaryNode.NativeMethodInfoPtr_ResultSqlType_Internal_StorageType_StorageType_StorageType_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664591);
			BinaryNode.NativeMethodInfoPtr_SqlResultType_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryNode>.NativeClassPtr, 100664592);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0002FF88 File Offset: 0x0002E188
		public BinaryNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00031010 File Offset: 0x0002F210
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x00031038 File Offset: 0x0002F238
		public unsafe int _op
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryNode.NativeFieldInfoPtr__op);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryNode.NativeFieldInfoPtr__op)) = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0003105C File Offset: 0x0002F25C
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00031090 File Offset: 0x0002F290
		public unsafe ExpressionNode _left
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryNode.NativeFieldInfoPtr__left);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryNode.NativeFieldInfoPtr__left), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x000310B8 File Offset: 0x0002F2B8
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x000310EC File Offset: 0x0002F2EC
		public unsafe ExpressionNode _right
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryNode.NativeFieldInfoPtr__right);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryNode.NativeFieldInfoPtr__right), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeFieldInfoPtr__op;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeFieldInfoPtr__left;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeFieldInfoPtr__right;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Int32_ExpressionNode_ExpressionNode_0;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Internal_Virtual_Void_DataTable_List_1_DataColumn_0;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Internal_Virtual_Object_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Internal_Virtual_Object_DataRow_DataRowVersion_0;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Internal_Virtual_Object_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeMethodInfoPtr_IsConstant_Internal_Virtual_Boolean_0;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr_IsTableConstant_Internal_Virtual_Boolean_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_HasLocalAggregate_Internal_Virtual_Boolean_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_HasRemoteAggregate_Internal_Virtual_Boolean_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_DependsOn_Internal_Virtual_Boolean_DataColumn_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_Optimize_Internal_Virtual_ExpressionNode_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_SetTypeMismatchError_Internal_Void_Int32_Type_Type_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_Eval_Private_Static_Object_ExpressionNode_DataRow_DataRowVersion_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_BinaryCompare_Internal_Int32_Object_Object_StorageType_Int32_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_BinaryCompare_Internal_Int32_Object_Object_StorageType_Int32_CompareInfo_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_EvalBinaryOp_Private_Object_Int32_ExpressionNode_ExpressionNode_DataRow_DataRowVersion_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_GetPrecedence_Private_DataTypePrecedence_StorageType_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_GetPrecedenceType_Private_Static_StorageType_DataTypePrecedence_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_IsMixed_Private_Boolean_StorageType_StorageType_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_IsMixedSql_Private_Boolean_StorageType_StorageType_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_ResultType_Internal_StorageType_StorageType_StorageType_Boolean_Boolean_Int32_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_ResultSqlType_Internal_StorageType_StorageType_StorageType_Boolean_Boolean_Int32_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_SqlResultType_Private_Int32_Int32_0;

		// Token: 0x02000058 RID: 88
		public enum DataTypePrecedence
		{
			// Token: 0x0400068A RID: 1674
			SqlDateTime = 25,
			// Token: 0x0400068B RID: 1675
			DateTimeOffset = 24,
			// Token: 0x0400068C RID: 1676
			DateTime = 23,
			// Token: 0x0400068D RID: 1677
			TimeSpan = 20,
			// Token: 0x0400068E RID: 1678
			SqlDouble = 19,
			// Token: 0x0400068F RID: 1679
			Double = 18,
			// Token: 0x04000690 RID: 1680
			SqlSingle = 17,
			// Token: 0x04000691 RID: 1681
			Single = 16,
			// Token: 0x04000692 RID: 1682
			SqlDecimal = 15,
			// Token: 0x04000693 RID: 1683
			Decimal = 14,
			// Token: 0x04000694 RID: 1684
			SqlMoney = 13,
			// Token: 0x04000695 RID: 1685
			UInt64 = 12,
			// Token: 0x04000696 RID: 1686
			SqlInt64 = 11,
			// Token: 0x04000697 RID: 1687
			Int64 = 10,
			// Token: 0x04000698 RID: 1688
			UInt32 = 9,
			// Token: 0x04000699 RID: 1689
			SqlInt32 = 8,
			// Token: 0x0400069A RID: 1690
			Int32 = 7,
			// Token: 0x0400069B RID: 1691
			UInt16 = 6,
			// Token: 0x0400069C RID: 1692
			SqlInt16 = 5,
			// Token: 0x0400069D RID: 1693
			Int16 = 4,
			// Token: 0x0400069E RID: 1694
			Byte = 3,
			// Token: 0x0400069F RID: 1695
			SqlByte = 2,
			// Token: 0x040006A0 RID: 1696
			SByte = 1,
			// Token: 0x040006A1 RID: 1697
			Error = 0,
			// Token: 0x040006A2 RID: 1698
			SqlBoolean = -1,
			// Token: 0x040006A3 RID: 1699
			Boolean = -2,
			// Token: 0x040006A4 RID: 1700
			SqlGuid = -3,
			// Token: 0x040006A5 RID: 1701
			SqlString = -4,
			// Token: 0x040006A6 RID: 1702
			String = -5,
			// Token: 0x040006A7 RID: 1703
			SqlXml = -6,
			// Token: 0x040006A8 RID: 1704
			SqlChars = -7,
			// Token: 0x040006A9 RID: 1705
			Char = -8,
			// Token: 0x040006AA RID: 1706
			SqlBytes = -9,
			// Token: 0x040006AB RID: 1707
			SqlBinary = -10
		}
	}
}
