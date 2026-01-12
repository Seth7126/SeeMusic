using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000133 RID: 307
	public sealed class UnaryExpression : Expression
	{
		// Token: 0x06000B89 RID: 2953 RVA: 0x00049750 File Offset: 0x00047950
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 860582, RefRangeEnd = 860601, XrefRangeStart = 860575, XrefRangeEnd = 860582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnaryExpression(ExpressionType nodeType, Expression expression, Type type, MethodInfo method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Type_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x000497F8 File Offset: 0x000479F8
		public unsafe override Type Type
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00049850 File Offset: 0x00047A50
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x000498A0 File Offset: 0x00047AA0
		public unsafe Expression Operand
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_Operand_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x000498F8 File Offset: 0x00047AF8
		public unsafe MethodInfo Method
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00049950 File Offset: 0x00047B50
		public unsafe bool IsLifted
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 860608, RefRangeEnd = 860612, XrefRangeStart = 860601, XrefRangeEnd = 860608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_IsLifted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x000499A0 File Offset: 0x00047BA0
		public unsafe bool IsLiftedToNull
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 860614, RefRangeEnd = 860615, XrefRangeStart = 860612, XrefRangeEnd = 860614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_IsLiftedToNull_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000499F0 File Offset: 0x00047BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860615, XrefRangeEnd = 860616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression Accept(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00049A60 File Offset: 0x00047C60
		public unsafe override bool CanReduce
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_CanReduce_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00049AB0 File Offset: 0x00047CB0
		[CallerCount(0)]
		public unsafe override Expression Reduce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_Reduce_Public_Virtual_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00049B08 File Offset: 0x00047D08
		public unsafe bool IsPrefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_get_IsPrefix_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00049B58 File Offset: 0x00047D58
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 860626, RefRangeEnd = 860631, XrefRangeStart = 860616, XrefRangeEnd = 860626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnaryExpression FunctionalOp(Expression operand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operand);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_FunctionalOp_Private_UnaryExpression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00049BC8 File Offset: 0x00047DC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860631, XrefRangeEnd = 860679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceVariable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_ReduceVariable_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x00049C20 File Offset: 0x00047E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860679, XrefRangeEnd = 860724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceMember()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_ReduceMember_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00049C78 File Offset: 0x00047E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860724, XrefRangeEnd = 860825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_ReduceIndex_Private_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00049CD0 File Offset: 0x00047ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860825, XrefRangeEnd = 860829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnaryExpression Update(Expression operand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operand);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryExpression.NativeMethodInfoPtr_Update_Public_UnaryExpression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00049D40 File Offset: 0x00047F40
		// Note: this type is marked as 'beforefieldinit'.
		static UnaryExpression()
		{
			Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "UnaryExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr);
			UnaryExpression.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, "<Type>k__BackingField");
			UnaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, "<NodeType>k__BackingField");
			UnaryExpression.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, "<Operand>k__BackingField");
			UnaryExpression.NativeFieldInfoPtr_field_Private_MethodInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, "<Method>k__BackingField");
			UnaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664868);
			UnaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664869);
			UnaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664870);
			UnaryExpression.NativeMethodInfoPtr_get_Operand_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664871);
			UnaryExpression.NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664872);
			UnaryExpression.NativeMethodInfoPtr_get_IsLifted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664873);
			UnaryExpression.NativeMethodInfoPtr_get_IsLiftedToNull_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664874);
			UnaryExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664875);
			UnaryExpression.NativeMethodInfoPtr_get_CanReduce_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664876);
			UnaryExpression.NativeMethodInfoPtr_Reduce_Public_Virtual_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664877);
			UnaryExpression.NativeMethodInfoPtr_get_IsPrefix_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664878);
			UnaryExpression.NativeMethodInfoPtr_FunctionalOp_Private_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664879);
			UnaryExpression.NativeMethodInfoPtr_ReduceVariable_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664880);
			UnaryExpression.NativeMethodInfoPtr_ReduceMember_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664881);
			UnaryExpression.NativeMethodInfoPtr_ReduceIndex_Private_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664882);
			UnaryExpression.NativeMethodInfoPtr_Update_Public_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryExpression>.NativeClassPtr, 100664883);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public UnaryExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00049F00 File Offset: 0x00048100
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00049F34 File Offset: 0x00048134
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00049F5C File Offset: 0x0004815C
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00049F84 File Offset: 0x00048184
		public unsafe ExpressionType field_Private_ExpressionType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0)) = value;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00049FA8 File Offset: 0x000481A8
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x00049FDC File Offset: 0x000481DC
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x0004A004 File Offset: 0x00048204
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x0004A038 File Offset: 0x00048238
		public unsafe MethodInfo field_Private_MethodInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_MethodInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryExpression.NativeFieldInfoPtr_field_Private_MethodInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExpressionType_0;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodInfo_0;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ExpressionType_Expression_Type_MethodInfo_0;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeMethodInfoPtr_get_Operand_Public_get_Expression_0;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_get_MethodInfo_0;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLifted_Public_get_Boolean_0;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeMethodInfoPtr_get_IsLiftedToNull_Public_get_Boolean_0;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeMethodInfoPtr_get_CanReduce_Public_Virtual_get_Boolean_0;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeMethodInfoPtr_Reduce_Public_Virtual_Expression_0;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPrefix_Private_get_Boolean_0;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeMethodInfoPtr_FunctionalOp_Private_UnaryExpression_Expression_0;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeMethodInfoPtr_ReduceVariable_Private_Expression_0;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_ReduceMember_Private_Expression_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr_ReduceIndex_Private_Expression_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_UnaryExpression_Expression_0;
	}
}
