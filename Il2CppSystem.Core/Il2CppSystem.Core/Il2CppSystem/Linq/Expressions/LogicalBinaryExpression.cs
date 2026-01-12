using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000097 RID: 151
	public sealed class LogicalBinaryExpression : BinaryExpression
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x0001F488 File Offset: 0x0001D688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851355, XrefRangeEnd = 851356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LogicalBinaryExpression(ExpressionType nodeType, Expression left, Expression right)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0001F518 File Offset: 0x0001D718
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851356, XrefRangeEnd = 851362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalBinaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001F570 File Offset: 0x0001D770
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LogicalBinaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001F5C0 File Offset: 0x0001D7C0
		// Note: this type is marked as 'beforefieldinit'.
		static LogicalBinaryExpression()
		{
			Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "LogicalBinaryExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr);
			LogicalBinaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr, "<NodeType>k__BackingField");
			LogicalBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr, 100663767);
			LogicalBinaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr, 100663768);
			LogicalBinaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LogicalBinaryExpression>.NativeClassPtr, 100663769);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001F640 File Offset: 0x0001D840
		public LogicalBinaryExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0001F64C File Offset: 0x0001D84C
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x0001F674 File Offset: 0x0001D874
		public unsafe ExpressionType field_Private_ExpressionType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalBinaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LogicalBinaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0)) = value;
			}
		}

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExpressionType_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Expression_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;
	}
}
