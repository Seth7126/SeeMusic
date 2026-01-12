using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x02000132 RID: 306
	public sealed class TypeBinaryExpression : Expression
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x0004928C File Offset: 0x0004748C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 860560, RefRangeEnd = 860562, XrefRangeStart = 860554, XrefRangeEnd = 860560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeBinaryExpression(Expression expression, Type typeOperand, ExpressionType nodeType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeOperand);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Type_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0004931C File Offset: 0x0004751C
		public unsafe override Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860562, XrefRangeEnd = 860568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00049374 File Offset: 0x00047574
		public unsafe override ExpressionType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x000493C4 File Offset: 0x000475C4
		public unsafe Expression Expression
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr_get_Expression_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0004941C File Offset: 0x0004761C
		public unsafe Type TypeOperand
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr_get_TypeOperand_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00049474 File Offset: 0x00047674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860568, XrefRangeEnd = 860569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression Accept(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x000494E4 File Offset: 0x000476E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 860569, XrefRangeEnd = 860575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeBinaryExpression Update(Expression expression)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBinaryExpression.NativeMethodInfoPtr_Update_Public_TypeBinaryExpression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeBinaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00049554 File Offset: 0x00047754
		// Note: this type is marked as 'beforefieldinit'.
		static TypeBinaryExpression()
		{
			Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "TypeBinaryExpression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr);
			TypeBinaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, "<NodeType>k__BackingField");
			TypeBinaryExpression.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, "<Expression>k__BackingField");
			TypeBinaryExpression.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, "<TypeOperand>k__BackingField");
			TypeBinaryExpression.NativeMethodInfoPtr__ctor_Internal_Void_Expression_Type_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664861);
			TypeBinaryExpression.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664862);
			TypeBinaryExpression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664863);
			TypeBinaryExpression.NativeMethodInfoPtr_get_Expression_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664864);
			TypeBinaryExpression.NativeMethodInfoPtr_get_TypeOperand_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664865);
			TypeBinaryExpression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664866);
			TypeBinaryExpression.NativeMethodInfoPtr_Update_Public_TypeBinaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBinaryExpression>.NativeClassPtr, 100664867);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0001F3C4 File Offset: 0x0001D5C4
		public TypeBinaryExpression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0004964C File Offset: 0x0004784C
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00049674 File Offset: 0x00047874
		public unsafe ExpressionType field_Private_ExpressionType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeBinaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeBinaryExpression.NativeFieldInfoPtr_field_Private_ExpressionType_0)) = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00049698 File Offset: 0x00047898
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x000496CC File Offset: 0x000478CC
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeBinaryExpression.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeBinaryExpression.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x000496F4 File Offset: 0x000478F4
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00049728 File Offset: 0x00047928
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeBinaryExpression.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeBinaryExpression.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExpressionType_0;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_Type_ExpressionType_0;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_get_Type_0;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_get_ExpressionType_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeMethodInfoPtr_get_Expression_Public_get_Expression_0;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeOperand_Public_get_Type_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_Expression_ExpressionVisitor_0;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_TypeBinaryExpression_Expression_0;
	}
}
