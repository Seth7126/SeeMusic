using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000096 RID: 150
	public class BinaryExpression : Expression
	{
		// Token: 0x06000495 RID: 1173 RVA: 0x0001EA04 File Offset: 0x0001CC04
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 850943, RefRangeEnd = 850961, XrefRangeStart = 850937, XrefRangeEnd = 850943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryExpression(Expression left, Expression right)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001EA80 File Offset: 0x0001CC80
		public unsafe override bool CanReduce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryExpression.NativeMethodInfoPtr_get_CanReduce_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001EADC File Offset: 0x0001CCDC
		[CallerCount(0)]
		public unsafe static bool IsOpAssignment(ExpressionType op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_IsOpAssignment_Private_Static_Boolean_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0001EB30 File Offset: 0x0001CD30
		public unsafe Expression Right
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_Right_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0001EB88 File Offset: 0x0001CD88
		public unsafe Expression Left
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_Left_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001EBE0 File Offset: 0x0001CDE0
		public unsafe MethodInfo Method
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 850980, RefRangeEnd = 851007, XrefRangeStart = 850961, XrefRangeEnd = 850980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001EC38 File Offset: 0x0001CE38
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual MethodInfo GetMethod()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryExpression.NativeMethodInfoPtr_GetMethod_Internal_Virtual_New_MethodInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001EC9C File Offset: 0x0001CE9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 851008, RefRangeEnd = 851009, XrefRangeStart = 851007, XrefRangeEnd = 851008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryExpression Update(Expression left, LambdaExpression conversion, Expression right)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_Update_Public_BinaryExpression_Expression_LambdaExpression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001ED3C File Offset: 0x0001CF3C
		[CallerCount(0)]
		public unsafe override Expression Reduce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryExpression.NativeMethodInfoPtr_Reduce_Public_Virtual_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 851009, RefRangeEnd = 851012, XrefRangeStart = 851009, XrefRangeEnd = 851009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExpressionType GetBinaryOpFromAssignmentOp(ExpressionType op)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_GetBinaryOpFromAssignmentOp_Private_Static_ExpressionType_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001EDF4 File Offset: 0x0001CFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851012, XrefRangeEnd = 851023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceVariable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_ReduceVariable_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001EE4C File Offset: 0x0001D04C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851023, XrefRangeEnd = 851079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceMember()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_ReduceMember_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001EEA4 File Offset: 0x0001D0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851079, XrefRangeEnd = 851172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_ReduceIndex_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001EEFC File Offset: 0x0001D0FC
		public unsafe LambdaExpression Conversion
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 851172, RefRangeEnd = 851177, XrefRangeStart = 851172, XrefRangeEnd = 851172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_Conversion_Public_get_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001EF54 File Offset: 0x0001D154
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual LambdaExpression GetConversion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryExpression.NativeMethodInfoPtr_GetConversion_Internal_Virtual_New_LambdaExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
		public unsafe bool IsLifted
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 851182, RefRangeEnd = 851183, XrefRangeStart = 851177, XrefRangeEnd = 851182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_IsLifted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001F008 File Offset: 0x0001D208
		public unsafe bool IsLiftedToNull
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 851185, RefRangeEnd = 851189, XrefRangeStart = 851183, XrefRangeEnd = 851185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_IsLiftedToNull_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001F058 File Offset: 0x0001D258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851189, XrefRangeEnd = 851190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression Accept(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001F0D0 File Offset: 0x0001D2D0
		public unsafe bool IsLiftedLogical
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 851202, RefRangeEnd = 851203, XrefRangeStart = 851190, XrefRangeEnd = 851202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_IsLiftedLogical_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0001F120 File Offset: 0x0001D320
		public unsafe bool IsReferenceComparison
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851203, XrefRangeEnd = 851206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_get_IsReferenceComparison_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001F170 File Offset: 0x0001D370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851206, XrefRangeEnd = 851355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceUserdefinedLifted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryExpression.NativeMethodInfoPtr_ReduceUserdefinedLifted_Internal_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001F1C8 File Offset: 0x0001D3C8
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryExpression()
		{
			Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "BinaryExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr);
			BinaryExpression.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, "<Right>k__BackingField");
			BinaryExpression.NativeFieldInfoPtr_field_Private_Expression_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, "<Left>k__BackingField");
			BinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663746);
			BinaryExpression.NativeMethodInfoPtr_get_CanReduce_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663747);
			BinaryExpression.NativeMethodInfoPtr_IsOpAssignment_Private_Static_Boolean_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663748);
			BinaryExpression.NativeMethodInfoPtr_get_Right_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663749);
			BinaryExpression.NativeMethodInfoPtr_get_Left_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663750);
			BinaryExpression.NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663751);
			BinaryExpression.NativeMethodInfoPtr_GetMethod_Internal_Virtual_New_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663752);
			BinaryExpression.NativeMethodInfoPtr_Update_Public_BinaryExpression_Expression_LambdaExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663753);
			BinaryExpression.NativeMethodInfoPtr_Reduce_Public_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663754);
			BinaryExpression.NativeMethodInfoPtr_GetBinaryOpFromAssignmentOp_Private_Static_ExpressionType_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663755);
			BinaryExpression.NativeMethodInfoPtr_ReduceVariable_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663756);
			BinaryExpression.NativeMethodInfoPtr_ReduceMember_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663757);
			BinaryExpression.NativeMethodInfoPtr_ReduceIndex_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663758);
			BinaryExpression.NativeMethodInfoPtr_get_Conversion_Public_get_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663759);
			BinaryExpression.NativeMethodInfoPtr_GetConversion_Internal_Virtual_New_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663760);
			BinaryExpression.NativeMethodInfoPtr_get_IsLifted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663761);
			BinaryExpression.NativeMethodInfoPtr_get_IsLiftedToNull_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663762);
			BinaryExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663763);
			BinaryExpression.NativeMethodInfoPtr_get_IsLiftedLogical_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663764);
			BinaryExpression.NativeMethodInfoPtr_get_IsReferenceComparison_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663765);
			BinaryExpression.NativeMethodInfoPtr_ReduceUserdefinedLifted_Internal_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryExpression>.NativeClassPtr, 100663766);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public BinaryExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0001F3D0 File Offset: 0x0001D5D0
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0001F404 File Offset: 0x0001D604
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryExpression.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryExpression.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0001F42C File Offset: 0x0001D62C
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0001F460 File Offset: 0x0001D660
		public unsafe Expression field_Private_Expression_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryExpression.NativeFieldInfoPtr_field_Private_Expression_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryExpression.NativeFieldInfoPtr_field_Private_Expression_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_1;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Expression_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_get_CanReduce_Public_Virtual_get_Boolean_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_IsOpAssignment_Private_Static_Boolean_ExpressionType_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_get_Right_Public_get_Expression_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_get_Left_Public_get_Expression_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_GetMethod_Internal_Virtual_New_MethodInfo_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_BinaryExpression_Expression_LambdaExpression_Expression_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_Reduce_Public_Virtual_Expression_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryOpFromAssignmentOp_Private_Static_ExpressionType_ExpressionType_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_ReduceVariable_Private_Expression_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_ReduceMember_Private_Expression_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_ReduceIndex_Private_Expression_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_get_Conversion_Public_get_LambdaExpression_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_GetConversion_Internal_Virtual_New_LambdaExpression_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLifted_Public_get_Boolean_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLiftedToNull_Public_get_Boolean_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLiftedLogical_Internal_get_Boolean_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceComparison_Internal_get_Boolean_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_ReduceUserdefinedLifted_Internal_Expression_0;
	}
}
