using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;
using Il2CppSystem.Text;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000E5 RID: 229
	public sealed class ExpressionStringBuilder : ExpressionVisitor
	{
		// Token: 0x06000834 RID: 2100 RVA: 0x00036CCC File Offset: 0x00034ECC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 858533, RefRangeEnd = 858536, XrefRangeStart = 858526, XrefRangeEnd = 858533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionStringBuilder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00036D18 File Offset: 0x00034F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858536, XrefRangeEnd = 858537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00036D64 File Offset: 0x00034F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858537, XrefRangeEnd = 858538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLabelId(LabelTarget label)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_GetLabelId_Private_Int32_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00036DCC File Offset: 0x00034FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetParamId(ParameterExpression p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_GetParamId_Private_Int32_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00036E34 File Offset: 0x00035034
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 858554, RefRangeEnd = 858558, XrefRangeStart = 858538, XrefRangeEnd = 858554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetId(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_GetId_Private_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00036E9C File Offset: 0x0003509C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 858560, RefRangeEnd = 858564, XrefRangeStart = 858558, XrefRangeEnd = 858560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Out(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_Out_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00036EF8 File Offset: 0x000350F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 858566, RefRangeEnd = 858570, XrefRangeStart = 858564, XrefRangeEnd = 858566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Out(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_Out_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00036F4C File Offset: 0x0003514C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 858575, RefRangeEnd = 858576, XrefRangeStart = 858570, XrefRangeEnd = 858575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ExpressionToString(Expression node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_ExpressionToString_Internal_Static_String_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00036FA0 File Offset: 0x000351A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CatchBlockToString(CatchBlock node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_CatchBlockToString_Internal_Static_String_CatchBlock_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00036FF4 File Offset: 0x000351F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 858578, RefRangeEnd = 858579, XrefRangeStart = 858576, XrefRangeEnd = 858578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VisitExpressions<T>(char open, ReadOnlyCollection<T> expressions, char close) where T : Expression
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref open;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref close;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.MethodInfoStoreGeneric_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00037074 File Offset: 0x00035274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858579, XrefRangeEnd = 858596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VisitExpressions<T>(char open, ReadOnlyCollection<T> expressions, char close, string seperator) where T : Expression
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref open;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref close;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(seperator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.MethodInfoStoreGeneric_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0003710C File Offset: 0x0003530C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858596, XrefRangeEnd = 858710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitBinary(BinaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitBinary_FamOrAssem_Virtual_Expression_BinaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0003717C File Offset: 0x0003537C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858710, XrefRangeEnd = 858720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitParameter(ParameterExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000371EC File Offset: 0x000353EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858720, XrefRangeEnd = 858731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitLambda<T>(Expression<T> node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0003725C File Offset: 0x0003545C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858731, XrefRangeEnd = 858740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitConditional(ConditionalExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitConditional_FamOrAssem_Virtual_Expression_ConditionalExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000372CC File Offset: 0x000354CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858740, XrefRangeEnd = 858745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitConstant(ConstantExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitConstant_FamOrAssem_Virtual_Expression_ConstantExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0003733C File Offset: 0x0003553C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858745, XrefRangeEnd = 858750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OutMember(Expression instance, MemberInfo member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_OutMember_Private_Void_Expression_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x000373B0 File Offset: 0x000355B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858750, XrefRangeEnd = 858754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitMember(MemberExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitMember_FamOrAssem_Virtual_Expression_MemberExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00037420 File Offset: 0x00035620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858754, XrefRangeEnd = 858761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitInvocation(InvocationExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitInvocation_FamOrAssem_Virtual_Expression_InvocationExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00037490 File Offset: 0x00035690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858761, XrefRangeEnd = 858775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitMethodCall(MethodCallExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitMethodCall_FamOrAssem_Virtual_Expression_MethodCallExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00037500 File Offset: 0x00035700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858775, XrefRangeEnd = 858786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitNewArray(NewArrayExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitNewArray_FamOrAssem_Virtual_Expression_NewArrayExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00037570 File Offset: 0x00035770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858786, XrefRangeEnd = 858807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitNew(NewExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitNew_FamOrAssem_Virtual_Expression_NewExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x000375E0 File Offset: 0x000357E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858807, XrefRangeEnd = 858816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitTypeBinary(TypeBinaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitTypeBinary_FamOrAssem_Virtual_Expression_TypeBinaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00037650 File Offset: 0x00035850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858816, XrefRangeEnd = 858870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitUnary(UnaryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitUnary_FamOrAssem_Virtual_Expression_UnaryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x000376C0 File Offset: 0x000358C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858870, XrefRangeEnd = 858894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitBlock(BlockExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00037730 File Offset: 0x00035930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858894, XrefRangeEnd = 858899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitDefault(DefaultExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitDefault_FamOrAssem_Virtual_Expression_DefaultExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000377A0 File Offset: 0x000359A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858899, XrefRangeEnd = 858904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitLabel(LabelExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitLabel_FamOrAssem_Virtual_Expression_LabelExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00037810 File Offset: 0x00035A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858904, XrefRangeEnd = 858924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitGoto(GotoExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitGoto_FamOrAssem_Virtual_Expression_GotoExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00037880 File Offset: 0x00035A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858924, XrefRangeEnd = 858927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitLoop(LoopExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitLoop_FamOrAssem_Virtual_Expression_LoopExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000378F0 File Offset: 0x00035AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858927, XrefRangeEnd = 858937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override CatchBlock VisitCatchBlock(CatchBlock node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatchBlock>(intPtr3) : null;
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00037960 File Offset: 0x00035B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858937, XrefRangeEnd = 858940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitTry(TryExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitTry_FamOrAssem_Virtual_Expression_TryExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x000379D0 File Offset: 0x00035BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858940, XrefRangeEnd = 858954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitIndex(IndexExpression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitIndex_FamOrAssem_Virtual_Expression_IndexExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00037A40 File Offset: 0x00035C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 858954, XrefRangeEnd = 858969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression VisitExtension(Expression node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_VisitExtension_FamOrAssem_Virtual_Expression_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00037AB0 File Offset: 0x00035CB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 858976, RefRangeEnd = 858978, XrefRangeStart = 858969, XrefRangeEnd = 858976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DumpLabel(LabelTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_DumpLabel_Private_Void_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00037B0C File Offset: 0x00035D0C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 858986, RefRangeEnd = 858990, XrefRangeStart = 858978, XrefRangeEnd = 858986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBool(Expression node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionStringBuilder.NativeMethodInfoPtr_IsBool_Private_Static_Boolean_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00037B64 File Offset: 0x00035D64
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionStringBuilder()
		{
			Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ExpressionStringBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr);
			ExpressionStringBuilder.NativeFieldInfoPtr__out = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, "_out");
			ExpressionStringBuilder.NativeFieldInfoPtr__ids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, "_ids");
			ExpressionStringBuilder.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664370);
			ExpressionStringBuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664371);
			ExpressionStringBuilder.NativeMethodInfoPtr_GetLabelId_Private_Int32_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664372);
			ExpressionStringBuilder.NativeMethodInfoPtr_GetParamId_Private_Int32_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664373);
			ExpressionStringBuilder.NativeMethodInfoPtr_GetId_Private_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664374);
			ExpressionStringBuilder.NativeMethodInfoPtr_Out_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664375);
			ExpressionStringBuilder.NativeMethodInfoPtr_Out_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664376);
			ExpressionStringBuilder.NativeMethodInfoPtr_ExpressionToString_Internal_Static_String_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664377);
			ExpressionStringBuilder.NativeMethodInfoPtr_CatchBlockToString_Internal_Static_String_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664378);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664379);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664380);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitBinary_FamOrAssem_Virtual_Expression_BinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664381);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664382);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664383);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitConditional_FamOrAssem_Virtual_Expression_ConditionalExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664384);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitConstant_FamOrAssem_Virtual_Expression_ConstantExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664385);
			ExpressionStringBuilder.NativeMethodInfoPtr_OutMember_Private_Void_Expression_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664386);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitMember_FamOrAssem_Virtual_Expression_MemberExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664387);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitInvocation_FamOrAssem_Virtual_Expression_InvocationExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664388);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitMethodCall_FamOrAssem_Virtual_Expression_MethodCallExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664389);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitNewArray_FamOrAssem_Virtual_Expression_NewArrayExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664390);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitNew_FamOrAssem_Virtual_Expression_NewExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664391);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitTypeBinary_FamOrAssem_Virtual_Expression_TypeBinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664392);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitUnary_FamOrAssem_Virtual_Expression_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664393);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664394);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitDefault_FamOrAssem_Virtual_Expression_DefaultExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664395);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitLabel_FamOrAssem_Virtual_Expression_LabelExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664396);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitGoto_FamOrAssem_Virtual_Expression_GotoExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664397);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitLoop_FamOrAssem_Virtual_Expression_LoopExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664398);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664399);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitTry_FamOrAssem_Virtual_Expression_TryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664400);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitIndex_FamOrAssem_Virtual_Expression_IndexExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664401);
			ExpressionStringBuilder.NativeMethodInfoPtr_VisitExtension_FamOrAssem_Virtual_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664402);
			ExpressionStringBuilder.NativeMethodInfoPtr_DumpLabel_Private_Void_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664403);
			ExpressionStringBuilder.NativeMethodInfoPtr_IsBool_Private_Static_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr, 100664404);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00031D91 File Offset: 0x0002FF91
		public ExpressionStringBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00037E78 File Offset: 0x00036078
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x00037EAC File Offset: 0x000360AC
		public unsafe StringBuilder _out
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionStringBuilder.NativeFieldInfoPtr__out);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionStringBuilder.NativeFieldInfoPtr__out), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00037ED4 File Offset: 0x000360D4
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00037F08 File Offset: 0x00036108
		public unsafe Dictionary<Object, int> _ids
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionStringBuilder.NativeFieldInfoPtr__ids);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Object, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionStringBuilder.NativeFieldInfoPtr__ids), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeFieldInfoPtr__out;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeFieldInfoPtr__ids;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeMethodInfoPtr_GetLabelId_Private_Int32_LabelTarget_0;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeMethodInfoPtr_GetParamId_Private_Int32_ParameterExpression_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeMethodInfoPtr_GetId_Private_Int32_Object_0;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeMethodInfoPtr_Out_Private_Void_String_0;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeMethodInfoPtr_Out_Private_Void_Char_0;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeMethodInfoPtr_ExpressionToString_Internal_Static_String_Expression_0;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeMethodInfoPtr_CatchBlockToString_Internal_Static_String_CatchBlock_0;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeMethodInfoPtr_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_0;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeMethodInfoPtr_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_String_0;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeMethodInfoPtr_VisitBinary_FamOrAssem_Virtual_Expression_BinaryExpression_0;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeMethodInfoPtr_VisitParameter_FamOrAssem_Virtual_Expression_ParameterExpression_0;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeMethodInfoPtr_VisitConditional_FamOrAssem_Virtual_Expression_ConditionalExpression_0;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeMethodInfoPtr_VisitConstant_FamOrAssem_Virtual_Expression_ConstantExpression_0;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_OutMember_Private_Void_Expression_MemberInfo_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_VisitMember_FamOrAssem_Virtual_Expression_MemberExpression_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_VisitInvocation_FamOrAssem_Virtual_Expression_InvocationExpression_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_VisitMethodCall_FamOrAssem_Virtual_Expression_MethodCallExpression_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_VisitNewArray_FamOrAssem_Virtual_Expression_NewArrayExpression_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_VisitNew_FamOrAssem_Virtual_Expression_NewExpression_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_VisitTypeBinary_FamOrAssem_Virtual_Expression_TypeBinaryExpression_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_VisitUnary_FamOrAssem_Virtual_Expression_UnaryExpression_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_VisitBlock_FamOrAssem_Virtual_Expression_BlockExpression_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_VisitDefault_FamOrAssem_Virtual_Expression_DefaultExpression_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_VisitLabel_FamOrAssem_Virtual_Expression_LabelExpression_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_VisitGoto_FamOrAssem_Virtual_Expression_GotoExpression_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_VisitLoop_FamOrAssem_Virtual_Expression_LoopExpression_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_VisitCatchBlock_Protected_Virtual_CatchBlock_CatchBlock_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_VisitTry_FamOrAssem_Virtual_Expression_TryExpression_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_VisitIndex_FamOrAssem_Virtual_Expression_IndexExpression_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_VisitExtension_FamOrAssem_Virtual_Expression_Expression_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_DumpLabel_Private_Void_LabelTarget_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_IsBool_Private_Static_Boolean_Expression_0;

		// Token: 0x020000E6 RID: 230
		private sealed class MethodInfoStoreGeneric_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_0<T>
		{
			// Token: 0x040005F8 RID: 1528
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionStringBuilder.NativeMethodInfoPtr_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_0, Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E7 RID: 231
		private sealed class MethodInfoStoreGeneric_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_String_0<T>
		{
			// Token: 0x040005F9 RID: 1529
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionStringBuilder.NativeMethodInfoPtr_VisitExpressions_Private_Void_Char_ReadOnlyCollection_1_T_Char_String_0, Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000E8 RID: 232
		private sealed class MethodInfoStoreGeneric_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0<T>
		{
			// Token: 0x040005FA RID: 1530
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionStringBuilder.NativeMethodInfoPtr_VisitLambda_FamOrAssem_Virtual_Expression_Expression_1_T_0, Il2CppClassPointerStore<ExpressionStringBuilder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
