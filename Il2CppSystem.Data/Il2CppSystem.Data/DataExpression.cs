using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Data.Common;

namespace Il2CppSystem.Data
{
	// Token: 0x0200005B RID: 91
	public sealed class DataExpression : Object
	{
		// Token: 0x0600083C RID: 2108 RVA: 0x00031AE4 File Offset: 0x0002FCE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 693575, RefRangeEnd = 693576, XrefRangeStart = 693574, XrefRangeEnd = 693575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataExpression(DataTable table, string expression)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00031B60 File Offset: 0x0002FD60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 693627, RefRangeEnd = 693629, XrefRangeStart = 693576, XrefRangeEnd = 693627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataExpression(DataTable table, string expression, Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x00031BF4 File Offset: 0x0002FDF4
		public unsafe string Expression
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 693631, RefRangeEnd = 693632, XrefRangeStart = 693629, XrefRangeEnd = 693631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_get_Expression_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00031C40 File Offset: 0x0002FE40
		public unsafe bool HasValue
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 568318, RefRangeEnd = 568328, XrefRangeStart = 568318, XrefRangeEnd = 568328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_get_HasValue_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00031C90 File Offset: 0x0002FE90
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 693645, RefRangeEnd = 693648, XrefRangeStart = 693632, XrefRangeEnd = 693645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Bind(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_Bind_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00031CEC File Offset: 0x0002FEEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 693648, RefRangeEnd = 693651, XrefRangeStart = 693648, XrefRangeEnd = 693648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DependsOn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_DependsOn_Internal_Boolean_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00031D54 File Offset: 0x0002FF54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 693652, RefRangeEnd = 693653, XrefRangeStart = 693651, XrefRangeEnd = 693652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Evaluate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_Evaluate_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00031DAC File Offset: 0x0002FFAC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 693661, RefRangeEnd = 693672, XrefRangeStart = 693653, XrefRangeEnd = 693661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Evaluate(DataRow row, DataRowVersion version)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_Evaluate_Internal_Object_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00031E2C File Offset: 0x0003002C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693672, XrefRangeEnd = 693673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Invoke(DataRow row, DataRowVersion version)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Boolean_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00031EA8 File Offset: 0x000300A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataColumn> GetDependency()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_GetDependency_Internal_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00031F00 File Offset: 0x00030100
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 693673, RefRangeEnd = 693675, XrefRangeStart = 693673, XrefRangeEnd = 693673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTableAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_IsTableAggregate_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00031F50 File Offset: 0x00030150
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 693679, RefRangeEnd = 693680, XrefRangeStart = 693675, XrefRangeEnd = 693679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUnknown(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_IsUnknown_Internal_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00031FA8 File Offset: 0x000301A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 693680, RefRangeEnd = 693683, XrefRangeStart = 693680, XrefRangeEnd = 693680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasLocalAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_HasLocalAggregate_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00031FF8 File Offset: 0x000301F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 693683, RefRangeEnd = 693684, XrefRangeStart = 693683, XrefRangeEnd = 693683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasRemoteAggregate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_HasRemoteAggregate_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00032048 File Offset: 0x00030248
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 693697, RefRangeEnd = 693701, XrefRangeStart = 693684, XrefRangeEnd = 693697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataExpression.NativeMethodInfoPtr_ToBoolean_Internal_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x000320A0 File Offset: 0x000302A0
		// Note: this type is marked as 'beforefieldinit'.
		static DataExpression()
		{
			Il2CppClassPointerStore<DataExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataExpression>.NativeClassPtr);
			DataExpression.NativeFieldInfoPtr__originalExpression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_originalExpression");
			DataExpression.NativeFieldInfoPtr__parsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_parsed");
			DataExpression.NativeFieldInfoPtr__bound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_bound");
			DataExpression.NativeFieldInfoPtr__expr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_expr");
			DataExpression.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_table");
			DataExpression.NativeFieldInfoPtr__storageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_storageType");
			DataExpression.NativeFieldInfoPtr__dataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_dataType");
			DataExpression.NativeFieldInfoPtr__dependency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, "_dependency");
			DataExpression.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664609);
			DataExpression.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664610);
			DataExpression.NativeMethodInfoPtr_get_Expression_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664611);
			DataExpression.NativeMethodInfoPtr_get_HasValue_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664612);
			DataExpression.NativeMethodInfoPtr_Bind_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664613);
			DataExpression.NativeMethodInfoPtr_DependsOn_Internal_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664614);
			DataExpression.NativeMethodInfoPtr_Evaluate_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664615);
			DataExpression.NativeMethodInfoPtr_Evaluate_Internal_Object_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664616);
			DataExpression.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Boolean_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664617);
			DataExpression.NativeMethodInfoPtr_GetDependency_Internal_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664618);
			DataExpression.NativeMethodInfoPtr_IsTableAggregate_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664619);
			DataExpression.NativeMethodInfoPtr_IsUnknown_Internal_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664620);
			DataExpression.NativeMethodInfoPtr_HasLocalAggregate_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664621);
			DataExpression.NativeMethodInfoPtr_HasRemoteAggregate_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664622);
			DataExpression.NativeMethodInfoPtr_ToBoolean_Internal_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataExpression>.NativeClassPtr, 100664623);
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0003229C File Offset: 0x0003049C
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x000322C5 File Offset: 0x000304C5
		public unsafe string _originalExpression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__originalExpression);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__originalExpression), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x000322EC File Offset: 0x000304EC
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00032314 File Offset: 0x00030514
		public unsafe bool _parsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__parsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__parsed)) = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00032338 File Offset: 0x00030538
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x00032360 File Offset: 0x00030560
		public unsafe bool _bound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__bound);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__bound)) = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00032384 File Offset: 0x00030584
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x000323B8 File Offset: 0x000305B8
		public unsafe ExpressionNode _expr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__expr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__expr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x000323E0 File Offset: 0x000305E0
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x00032414 File Offset: 0x00030614
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0003243C File Offset: 0x0003063C
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00032464 File Offset: 0x00030664
		public unsafe StorageType _storageType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__storageType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__storageType)) = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00032488 File Offset: 0x00030688
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x000324BC File Offset: 0x000306BC
		public unsafe Type _dataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__dataType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__dataType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x000324E4 File Offset: 0x000306E4
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00032518 File Offset: 0x00030718
		public unsafe Il2CppReferenceArray<DataColumn> _dependency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__dependency);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataExpression.NativeFieldInfoPtr__dependency), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006BF RID: 1727
		private static readonly IntPtr NativeFieldInfoPtr__originalExpression;

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeFieldInfoPtr__parsed;

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeFieldInfoPtr__bound;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeFieldInfoPtr__expr;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeFieldInfoPtr__storageType;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeFieldInfoPtr__dataType;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeFieldInfoPtr__dependency;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_String_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_String_Type_0;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeMethodInfoPtr_get_Expression_Internal_get_String_0;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeMethodInfoPtr_get_HasValue_Internal_get_Boolean_0;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Internal_Void_DataTable_0;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeMethodInfoPtr_DependsOn_Internal_Boolean_DataColumn_0;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeMethodInfoPtr_Evaluate_Internal_Object_0;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeMethodInfoPtr_Evaluate_Internal_Object_DataRow_DataRowVersion_0;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Boolean_DataRow_DataRowVersion_0;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeMethodInfoPtr_GetDependency_Internal_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeMethodInfoPtr_IsTableAggregate_Internal_Boolean_0;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeMethodInfoPtr_IsUnknown_Internal_Static_Boolean_Object_0;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeMethodInfoPtr_HasLocalAggregate_Internal_Boolean_0;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeMethodInfoPtr_HasRemoteAggregate_Internal_Boolean_0;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Internal_Static_Boolean_Object_0;
	}
}
