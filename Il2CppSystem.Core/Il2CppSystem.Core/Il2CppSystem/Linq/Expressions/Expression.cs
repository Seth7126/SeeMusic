using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Dynamic.Utils;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x0200009D RID: 157
	public class Expression : Object
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x00020134 File Offset: 0x0001E334
		[CallerCount(48)]
		[CachedScanResults(RefRangeStart = 851397, RefRangeEnd = 851445, XrefRangeStart = 851376, XrefRangeEnd = 851397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Assign(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Assign_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000201AC File Offset: 0x0001E3AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 851488, RefRangeEnd = 851489, XrefRangeStart = 851445, XrefRangeEnd = 851488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetUserDefinedBinaryOperator(ExpressionType binaryType, string name, Expression left, Expression right, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedBinaryOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00020260 File Offset: 0x0001E460
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 851516, RefRangeEnd = 851537, XrefRangeStart = 851489, XrefRangeEnd = 851516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetMethodBasedBinaryOperator(ExpressionType binaryType, Expression left, Expression right, MethodInfo method, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetMethodBasedBinaryOperator_Private_Static_BinaryExpression_ExpressionType_Expression_Expression_MethodInfo_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00020314 File Offset: 0x0001E514
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 851556, RefRangeEnd = 851570, XrefRangeStart = 851537, XrefRangeEnd = 851556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetMethodBasedAssignOperator(ExpressionType binaryType, Expression left, Expression right, MethodInfo method, LambdaExpression conversion, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetMethodBasedAssignOperator_Private_Static_BinaryExpression_ExpressionType_Expression_Expression_MethodInfo_LambdaExpression_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x000203E0 File Offset: 0x0001E5E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 851582, RefRangeEnd = 851583, XrefRangeStart = 851570, XrefRangeEnd = 851582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetUserDefinedBinaryOperatorOrThrow(ExpressionType binaryType, string name, Expression left, Expression right, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedBinaryOperatorOrThrow_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00020494 File Offset: 0x0001E694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851583, XrefRangeEnd = 851602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetUserDefinedAssignOperatorOrThrow(ExpressionType binaryType, string name, Expression left, Expression right, LambdaExpression conversion, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedAssignOperatorOrThrow_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_LambdaExpression_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00020560 File Offset: 0x0001E760
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 851639, RefRangeEnd = 851642, XrefRangeStart = 851602, XrefRangeEnd = 851639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetUserDefinedBinaryOperator(ExpressionType binaryType, Type leftType, Type rightType, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(leftType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rightType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedBinaryOperator_Private_Static_MethodInfo_ExpressionType_Type_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00020604 File Offset: 0x0001E804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851642, XrefRangeEnd = 851652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLiftingConditionalLogicalOperator(Type left, Type right, MethodInfo method, ExpressionType binaryType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref binaryType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsLiftingConditionalLogicalOperator_Private_Static_Boolean_Type_Type_MethodInfo_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000206A0 File Offset: 0x0001E8A0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 851658, RefRangeEnd = 851671, XrefRangeStart = 851652, XrefRangeEnd = 851658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParameterIsAssignable(ParameterInfo pi, Type argType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ParameterIsAssignable_Internal_Static_Boolean_ParameterInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00020710 File Offset: 0x0001E910
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 851678, RefRangeEnd = 851684, XrefRangeStart = 851671, XrefRangeEnd = 851678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateParamswithOperandsOrThrow(Type paramType, Type operandType, ExpressionType exprType, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paramType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operandType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exprType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateParamswithOperandsOrThrow_Private_Static_Void_Type_Type_ExpressionType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x000207A0 File Offset: 0x0001E9A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 851697, RefRangeEnd = 851701, XrefRangeStart = 851684, XrefRangeEnd = 851697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateOperator(MethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateOperator_Private_Static_Void_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000207EC File Offset: 0x0001E9EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 851701, RefRangeEnd = 851704, XrefRangeStart = 851701, XrefRangeEnd = 851701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateMethodInfo(MethodInfo method, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateMethodInfo_Private_Static_Void_MethodInfo_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00020850 File Offset: 0x0001EA50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851704, XrefRangeEnd = 851724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullComparison(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsNullComparison_Private_Static_Boolean_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000208C0 File Offset: 0x0001EAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851724, XrefRangeEnd = 851726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullConstant(Expression e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsNullConstant_Private_Static_Boolean_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00020918 File Offset: 0x0001EB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851726, XrefRangeEnd = 851861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateUserDefinedConditionalLogicOperator(ExpressionType nodeType, Type left, Type right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateUserDefinedConditionalLogicOperator_Private_Static_Void_ExpressionType_Type_Type_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000209A8 File Offset: 0x0001EBA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 851879, RefRangeEnd = 851881, XrefRangeStart = 851861, XrefRangeEnd = 851879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void VerifyOpTrueFalse(ExpressionType nodeType, Type left, MethodInfo opTrue, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(opTrue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_VerifyOpTrueFalse_Private_Static_Void_ExpressionType_Type_MethodInfo_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00020A38 File Offset: 0x0001EC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851881, XrefRangeEnd = 851892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidLiftedConditionalLogicalOperator(Type left, Type right, Il2CppReferenceArray<ParameterInfo> pms)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pms);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsValidLiftedConditionalLogicalOperator_Private_Static_Boolean_Type_Type_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00020AC0 File Offset: 0x0001ECC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851892, XrefRangeEnd = 851896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00020B4C File Offset: 0x0001ED4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 851900, RefRangeEnd = 851902, XrefRangeStart = 851896, XrefRangeEnd = 851900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00020C00 File Offset: 0x0001EE00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 851906, RefRangeEnd = 851909, XrefRangeStart = 851902, XrefRangeEnd = 851906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right, bool liftToNull, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_Boolean_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00020CCC File Offset: 0x0001EECC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 851913, RefRangeEnd = 851920, XrefRangeStart = 851909, XrefRangeEnd = 851913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Equal(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Equal_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00020D44 File Offset: 0x0001EF44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 851936, RefRangeEnd = 851937, XrefRangeStart = 851920, XrefRangeEnd = 851936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Equal(Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Equal_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00020DE8 File Offset: 0x0001EFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851937, XrefRangeEnd = 851951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ReferenceEqual(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ReferenceEqual_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00020E60 File Offset: 0x0001F060
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 851955, RefRangeEnd = 851960, XrefRangeStart = 851951, XrefRangeEnd = 851955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression NotEqual(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NotEqual_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00020ED8 File Offset: 0x0001F0D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 851976, RefRangeEnd = 851977, XrefRangeStart = 851960, XrefRangeEnd = 851976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression NotEqual(Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NotEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00020F7C File Offset: 0x0001F17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 851977, XrefRangeEnd = 851991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ReferenceNotEqual(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ReferenceNotEqual_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00020FF4 File Offset: 0x0001F1F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852026, RefRangeEnd = 852028, XrefRangeStart = 851991, XrefRangeEnd = 852026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetEqualityComparisonOperator(ExpressionType binaryType, string opName, Expression left, Expression right, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(opName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetEqualityComparisonOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000210A8 File Offset: 0x0001F2A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852032, RefRangeEnd = 852034, XrefRangeStart = 852028, XrefRangeEnd = 852032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GreaterThan(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GreaterThan_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00021120 File Offset: 0x0001F320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852050, RefRangeEnd = 852051, XrefRangeStart = 852034, XrefRangeEnd = 852050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GreaterThan(Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GreaterThan_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000211C4 File Offset: 0x0001F3C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852055, RefRangeEnd = 852057, XrefRangeStart = 852051, XrefRangeEnd = 852055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LessThan(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LessThan_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0002123C File Offset: 0x0001F43C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852073, RefRangeEnd = 852074, XrefRangeStart = 852057, XrefRangeEnd = 852073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LessThan(Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LessThan_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000212E0 File Offset: 0x0001F4E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 852078, RefRangeEnd = 852081, XrefRangeStart = 852074, XrefRangeEnd = 852078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GreaterThanOrEqual(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GreaterThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00021358 File Offset: 0x0001F558
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852097, RefRangeEnd = 852099, XrefRangeStart = 852081, XrefRangeEnd = 852097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GreaterThanOrEqual(Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GreaterThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000213FC File Offset: 0x0001F5FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852103, RefRangeEnd = 852105, XrefRangeStart = 852099, XrefRangeEnd = 852103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LessThanOrEqual(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LessThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00021474 File Offset: 0x0001F674
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852121, RefRangeEnd = 852122, XrefRangeStart = 852105, XrefRangeEnd = 852121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LessThanOrEqual(Expression left, Expression right, bool liftToNull, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LessThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00021518 File Offset: 0x0001F718
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 852140, RefRangeEnd = 852144, XrefRangeStart = 852122, XrefRangeEnd = 852140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression GetComparisonOperator(ExpressionType binaryType, string opName, Expression left, Expression right, bool liftToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(opName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetComparisonOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000215CC File Offset: 0x0001F7CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 852148, RefRangeEnd = 852153, XrefRangeStart = 852144, XrefRangeEnd = 852148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AndAlso(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AndAlso_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00021644 File Offset: 0x0001F844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852189, RefRangeEnd = 852190, XrefRangeStart = 852153, XrefRangeEnd = 852189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AndAlso(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AndAlso_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000216D4 File Offset: 0x0001F8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852190, XrefRangeEnd = 852194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression OrElse(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_OrElse_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0002174C File Offset: 0x0001F94C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852230, RefRangeEnd = 852231, XrefRangeStart = 852194, XrefRangeEnd = 852230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression OrElse(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_OrElse_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000217DC File Offset: 0x0001F9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852231, XrefRangeEnd = 852275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Coalesce(Expression left, Expression right, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Coalesce_Public_Static_BinaryExpression_Expression_Expression_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0002186C File Offset: 0x0001FA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852275, XrefRangeEnd = 852289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type ValidateCoalesceArgTypes(Type left, Type right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateCoalesceArgTypes_Private_Static_Type_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000218E4 File Offset: 0x0001FAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852289, XrefRangeEnd = 852293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Add(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Add_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0002195C File Offset: 0x0001FB5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852308, RefRangeEnd = 852310, XrefRangeStart = 852293, XrefRangeEnd = 852308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Add(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Add_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000219EC File Offset: 0x0001FBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852310, XrefRangeEnd = 852329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AddAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AddAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00021A94 File Offset: 0x0001FC94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852343, RefRangeEnd = 852345, XrefRangeStart = 852329, XrefRangeEnd = 852343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateOpAssignConversionLambda(LambdaExpression conversion, Expression left, MethodInfo method, ExpressionType nodeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateOpAssignConversionLambda_Private_Static_Void_LambdaExpression_Expression_MethodInfo_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00021B24 File Offset: 0x0001FD24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852345, XrefRangeEnd = 852364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AddAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AddAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00021BCC File Offset: 0x0001FDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852364, XrefRangeEnd = 852368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AddChecked(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AddChecked_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00021C44 File Offset: 0x0001FE44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852383, RefRangeEnd = 852384, XrefRangeStart = 852368, XrefRangeEnd = 852383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AddChecked(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AddChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00021CD4 File Offset: 0x0001FED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852384, XrefRangeEnd = 852388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Subtract(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Subtract_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00021D4C File Offset: 0x0001FF4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852403, RefRangeEnd = 852404, XrefRangeStart = 852388, XrefRangeEnd = 852403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Subtract(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Subtract_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00021DDC File Offset: 0x0001FFDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852404, XrefRangeEnd = 852423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression SubtractAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_SubtractAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00021E84 File Offset: 0x00020084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852423, XrefRangeEnd = 852442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression SubtractAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_SubtractAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00021F2C File Offset: 0x0002012C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852442, XrefRangeEnd = 852446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression SubtractChecked(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_SubtractChecked_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00021FA4 File Offset: 0x000201A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852461, RefRangeEnd = 852462, XrefRangeStart = 852446, XrefRangeEnd = 852461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression SubtractChecked(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_SubtractChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00022034 File Offset: 0x00020234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852462, XrefRangeEnd = 852466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Divide(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Divide_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x000220AC File Offset: 0x000202AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852481, RefRangeEnd = 852482, XrefRangeStart = 852466, XrefRangeEnd = 852481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Divide(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Divide_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0002213C File Offset: 0x0002033C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852482, XrefRangeEnd = 852501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression DivideAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_DivideAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000221E4 File Offset: 0x000203E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852501, XrefRangeEnd = 852505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Modulo(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Modulo_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0002225C File Offset: 0x0002045C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852520, RefRangeEnd = 852521, XrefRangeStart = 852505, XrefRangeEnd = 852520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Modulo(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Modulo_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000222EC File Offset: 0x000204EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852521, XrefRangeEnd = 852540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ModuloAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ModuloAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00022394 File Offset: 0x00020594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852540, XrefRangeEnd = 852544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Multiply(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Multiply_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0002240C File Offset: 0x0002060C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852559, RefRangeEnd = 852560, XrefRangeStart = 852544, XrefRangeEnd = 852559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Multiply(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Multiply_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0002249C File Offset: 0x0002069C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852560, XrefRangeEnd = 852579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MultiplyAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MultiplyAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00022544 File Offset: 0x00020744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852579, XrefRangeEnd = 852598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MultiplyAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MultiplyAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000225EC File Offset: 0x000207EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852598, XrefRangeEnd = 852602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MultiplyChecked(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MultiplyChecked_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00022664 File Offset: 0x00020864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852617, RefRangeEnd = 852618, XrefRangeStart = 852602, XrefRangeEnd = 852617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression MultiplyChecked(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MultiplyChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000226F4 File Offset: 0x000208F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852618, XrefRangeEnd = 852624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSimpleShift(Type left, Type right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsSimpleShift_Private_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00022764 File Offset: 0x00020964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852624, XrefRangeEnd = 852642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetResultTypeOfShift(Type left, Type right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetResultTypeOfShift_Private_Static_Type_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000227DC File Offset: 0x000209DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852642, XrefRangeEnd = 852646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LeftShift(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LeftShift_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00022854 File Offset: 0x00020A54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852659, RefRangeEnd = 852660, XrefRangeStart = 852646, XrefRangeEnd = 852659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LeftShift(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LeftShift_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000228E4 File Offset: 0x00020AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852660, XrefRangeEnd = 852677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression LeftShiftAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_LeftShiftAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0002298C File Offset: 0x00020B8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852677, XrefRangeEnd = 852681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression RightShift(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_RightShift_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00022A04 File Offset: 0x00020C04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852694, RefRangeEnd = 852695, XrefRangeStart = 852681, XrefRangeEnd = 852694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression RightShift(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_RightShift_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00022A94 File Offset: 0x00020C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852695, XrefRangeEnd = 852712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression RightShiftAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_RightShiftAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00022B3C File Offset: 0x00020D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852712, XrefRangeEnd = 852716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression And(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_And_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00022BB4 File Offset: 0x00020DB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852731, RefRangeEnd = 852732, XrefRangeStart = 852716, XrefRangeEnd = 852731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression And(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_And_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00022C44 File Offset: 0x00020E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852732, XrefRangeEnd = 852751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression AndAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_AndAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00022CEC File Offset: 0x00020EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852751, XrefRangeEnd = 852755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Or(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Or_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00022D64 File Offset: 0x00020F64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852770, RefRangeEnd = 852771, XrefRangeStart = 852755, XrefRangeEnd = 852770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Or(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Or_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00022DF4 File Offset: 0x00020FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852771, XrefRangeEnd = 852790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression OrAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_OrAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00022E9C File Offset: 0x0002109C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852790, XrefRangeEnd = 852794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ExclusiveOr(Expression left, Expression right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ExclusiveOr_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00022F14 File Offset: 0x00021114
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852809, RefRangeEnd = 852810, XrefRangeStart = 852794, XrefRangeEnd = 852809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ExclusiveOr(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ExclusiveOr_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00022FA4 File Offset: 0x000211A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852810, XrefRangeEnd = 852829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ExclusiveOrAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ExclusiveOrAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0002304C File Offset: 0x0002124C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852829, XrefRangeEnd = 852852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression Power(Expression left, Expression right, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Power_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000230DC File Offset: 0x000212DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852852, XrefRangeEnd = 852869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression PowerAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(conversion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_PowerAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00023184 File Offset: 0x00021384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 852869, XrefRangeEnd = 852888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BinaryExpression ArrayIndex(Expression array, Expression index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(index);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ArrayIndex_Public_Static_BinaryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BinaryExpression>(intPtr3) : null;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000231FC File Offset: 0x000213FC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 852898, RefRangeEnd = 852904, XrefRangeStart = 852888, XrefRangeEnd = 852898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Expression arg0, Expression arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00023274 File Offset: 0x00021474
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852917, RefRangeEnd = 852919, XrefRangeStart = 852904, XrefRangeEnd = 852917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00023304 File Offset: 0x00021504
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 852935, RefRangeEnd = 852937, XrefRangeStart = 852919, XrefRangeEnd = 852935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x000233AC File Offset: 0x000215AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852956, RefRangeEnd = 852957, XrefRangeStart = 852937, XrefRangeEnd = 852956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0002346C File Offset: 0x0002166C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852965, RefRangeEnd = 852966, XrefRangeStart = 852957, XrefRangeEnd = 852965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(IEnumerable<Expression> expressions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expressions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000234CC File Offset: 0x000216CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852980, RefRangeEnd = 852981, XrefRangeStart = 852966, XrefRangeEnd = 852980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Type type, Il2CppReferenceArray<Expression> expressions = null)
		{
			if (expressions == null)
			{
				expressions = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00023558 File Offset: 0x00021758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 852989, RefRangeEnd = 852990, XrefRangeStart = 852981, XrefRangeEnd = 852989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Type type, IEnumerable<Expression> expressions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000235D0 File Offset: 0x000217D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 852994, RefRangeEnd = 852997, XrefRangeStart = 852990, XrefRangeEnd = 852994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(IEnumerable<ParameterExpression> variables, Il2CppReferenceArray<Expression> expressions = null)
		{
			if (expressions == null)
			{
				expressions = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variables);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_ParameterExpression_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0002365C File Offset: 0x0002185C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853001, RefRangeEnd = 853002, XrefRangeStart = 852997, XrefRangeEnd = 853001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, Il2CppReferenceArray<Expression> expressions = null)
		{
			if (expressions == null)
			{
				expressions = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variables);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_ParameterExpression_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00023700 File Offset: 0x00021900
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 853031, RefRangeEnd = 853043, XrefRangeStart = 853002, XrefRangeEnd = 853031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(IEnumerable<ParameterExpression> variables, IEnumerable<Expression> expressions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(variables);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_ParameterExpression_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00023778 File Offset: 0x00021978
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853082, RefRangeEnd = 853085, XrefRangeStart = 853043, XrefRangeEnd = 853082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, IEnumerable<Expression> expressions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variables);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_ParameterExpression_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00023808 File Offset: 0x00021A08
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853137, RefRangeEnd = 853140, XrefRangeStart = 853085, XrefRangeEnd = 853137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression BlockCore(Type type, ReadOnlyCollection<ParameterExpression> variables, ReadOnlyCollection<Expression> expressions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variables);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expressions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_BlockCore_Private_Static_BlockExpression_Type_ReadOnlyCollection_1_ParameterExpression_ReadOnlyCollection_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00023898 File Offset: 0x00021A98
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 853157, RefRangeEnd = 853163, XrefRangeStart = 853140, XrefRangeEnd = 853157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateVariables(ReadOnlyCollection<ParameterExpression> varList, string collectionName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(varList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(collectionName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateVariables_Internal_Static_Void_ReadOnlyCollection_1_ParameterExpression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000238FC File Offset: 0x00021AFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 853200, RefRangeEnd = 853202, XrefRangeStart = 853163, XrefRangeEnd = 853200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BlockExpression GetOptimizedBlockExpression(IReadOnlyList<Expression> expressions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expressions);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetOptimizedBlockExpression_Private_Static_BlockExpression_IReadOnlyList_1_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BlockExpression>(intPtr3) : null;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0002395C File Offset: 0x00021B5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 853238, RefRangeEnd = 853240, XrefRangeStart = 853202, XrefRangeEnd = 853238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CatchBlock MakeCatchBlock(Type type, ParameterExpression variable, Expression body, Expression filter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(variable);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeCatchBlock_Public_Static_CatchBlock_Type_ParameterExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatchBlock>(intPtr3) : null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00023A04 File Offset: 0x00021C04
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 853261, RefRangeEnd = 853267, XrefRangeStart = 853240, XrefRangeEnd = 853261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConditionalExpression Condition(Expression test, Expression ifTrue, Expression ifFalse)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(test);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifTrue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifFalse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Condition_Public_Static_ConditionalExpression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConditionalExpression>(intPtr3) : null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00023A94 File Offset: 0x00021C94
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 853308, RefRangeEnd = 853315, XrefRangeStart = 853267, XrefRangeEnd = 853308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConditionalExpression Condition(Expression test, Expression ifTrue, Expression ifFalse, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(test);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifTrue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifFalse);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Condition_Public_Static_ConditionalExpression_Expression_Expression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConditionalExpression>(intPtr3) : null;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00023B3C File Offset: 0x00021D3C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 853335, RefRangeEnd = 853344, XrefRangeStart = 853315, XrefRangeEnd = 853335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConditionalExpression IfThen(Expression test, Expression ifTrue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(test);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ifTrue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IfThen_Public_Static_ConditionalExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConditionalExpression>(intPtr3) : null;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00023BB4 File Offset: 0x00021DB4
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 853348, RefRangeEnd = 853362, XrefRangeStart = 853344, XrefRangeEnd = 853348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstantExpression Constant(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00023C14 File Offset: 0x00021E14
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 853381, RefRangeEnd = 853419, XrefRangeStart = 853362, XrefRangeEnd = 853381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstantExpression Constant(Object value, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Object_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr3) : null;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00023C8C File Offset: 0x00021E8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853429, RefRangeEnd = 853430, XrefRangeStart = 853419, XrefRangeEnd = 853429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DefaultExpression Empty()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Empty_Public_Static_DefaultExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultExpression>(intPtr3) : null;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00023CD4 File Offset: 0x00021ED4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853442, RefRangeEnd = 853445, XrefRangeStart = 853430, XrefRangeEnd = 853442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DefaultExpression Default(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Default_Public_Static_DefaultExpression_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00023D34 File Offset: 0x00021F34
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Expression>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00023D80 File Offset: 0x00021F80
		public unsafe virtual ExpressionType NodeType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853445, XrefRangeEnd = 853454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_New_get_ExpressionType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00023DDC File Offset: 0x00021FDC
		public unsafe virtual Type Type
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853454, XrefRangeEnd = 853463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_get_Type_Public_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00023E40 File Offset: 0x00022040
		public unsafe virtual bool CanReduce
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_get_CanReduce_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00023E9C File Offset: 0x0002209C
		[CallerCount(0)]
		public unsafe virtual Expression Reduce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_Reduce_Public_Virtual_New_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00023F00 File Offset: 0x00022100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853463, XrefRangeEnd = 853491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression VisitChildren(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_VisitChildren_FamOrAssem_Virtual_New_Expression_ExpressionVisitor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00023F78 File Offset: 0x00022178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853491, XrefRangeEnd = 853492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expression Accept(ExpressionVisitor visitor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_New_Expression_ExpressionVisitor_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00023FF0 File Offset: 0x000221F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853492, XrefRangeEnd = 853496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ReduceAndCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ReduceAndCheck_Public_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00024048 File Offset: 0x00022248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853496, XrefRangeEnd = 853497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Expression.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000240A0 File Offset: 0x000222A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853504, RefRangeEnd = 853507, XrefRangeStart = 853497, XrefRangeEnd = 853504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresCanRead(IReadOnlyList<Expression> items, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_RequiresCanRead_Private_Static_Void_IReadOnlyList_1_Expression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00024104 File Offset: 0x00022304
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 853520, RefRangeEnd = 853536, XrefRangeStart = 853507, XrefRangeEnd = 853520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresCanWrite(Expression expression, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_RequiresCanWrite_Private_Static_Void_Expression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00024168 File Offset: 0x00022368
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853546, RefRangeEnd = 853547, XrefRangeStart = 853536, XrefRangeEnd = 853546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoExpression Break(LabelTarget target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Break_Public_Static_GotoExpression_LabelTarget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000241C8 File Offset: 0x000223C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 853557, RefRangeEnd = 853559, XrefRangeStart = 853547, XrefRangeEnd = 853557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoExpression Return(LabelTarget target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Return_Public_Static_GotoExpression_LabelTarget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00024228 File Offset: 0x00022428
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853569, RefRangeEnd = 853572, XrefRangeStart = 853559, XrefRangeEnd = 853569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoExpression Return(LabelTarget target, Expression value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Return_Public_Static_GotoExpression_LabelTarget_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000242A0 File Offset: 0x000224A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853576, RefRangeEnd = 853577, XrefRangeStart = 853572, XrefRangeEnd = 853576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoExpression Goto(LabelTarget target, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Goto_Public_Static_GotoExpression_LabelTarget_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00024318 File Offset: 0x00022518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853577, XrefRangeEnd = 853587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoExpression Goto(LabelTarget target, Expression value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Goto_Public_Static_GotoExpression_LabelTarget_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00024390 File Offset: 0x00022590
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 853599, RefRangeEnd = 853605, XrefRangeStart = 853587, XrefRangeEnd = 853599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GotoExpression MakeGoto(GotoExpressionKind kind, LabelTarget target, Expression value, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeGoto_Public_Static_GotoExpression_GotoExpressionKind_LabelTarget_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GotoExpression>(intPtr3) : null;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00024434 File Offset: 0x00022634
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853642, RefRangeEnd = 853645, XrefRangeStart = 853605, XrefRangeEnd = 853642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateGoto(LabelTarget target, ref Expression value, string targetParameter, string valueParameter, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetParameter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(valueParameter);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateGoto_Private_Static_Void_LabelTarget_byref_Expression_String_String_Type_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Expression(intPtr4));
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00024500 File Offset: 0x00022700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853645, XrefRangeEnd = 853661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateGotoType(Type expectedType, ref Expression value, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expectedType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateGotoType_Private_Static_Void_Type_byref_Expression_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Expression(intPtr4));
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0002459C File Offset: 0x0002279C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 853668, RefRangeEnd = 853670, XrefRangeStart = 853661, XrefRangeEnd = 853668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexExpression MakeIndex(Expression instance, PropertyInfo indexer, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeIndex_Public_Static_IndexExpression_Expression_PropertyInfo_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexExpression>(intPtr3) : null;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0002462C File Offset: 0x0002282C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853674, RefRangeEnd = 853677, XrefRangeStart = 853670, XrefRangeEnd = 853674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexExpression ArrayAccess(Expression array, Il2CppReferenceArray<Expression> indexes = null)
		{
			if (indexes == null)
			{
				indexes = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ArrayAccess_Public_Static_IndexExpression_Expression_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexExpression>(intPtr3) : null;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000246B8 File Offset: 0x000228B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 853718, RefRangeEnd = 853722, XrefRangeStart = 853677, XrefRangeEnd = 853718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexExpression ArrayAccess(Expression array, IEnumerable<Expression> indexes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ArrayAccess_Public_Static_IndexExpression_Expression_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexExpression>(intPtr3) : null;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00024730 File Offset: 0x00022930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853726, RefRangeEnd = 853727, XrefRangeStart = 853722, XrefRangeEnd = 853726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexExpression Property(Expression instance, PropertyInfo indexer, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Property_Public_Static_IndexExpression_Expression_PropertyInfo_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexExpression>(intPtr3) : null;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000247D4 File Offset: 0x000229D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 853743, RefRangeEnd = 853746, XrefRangeStart = 853727, XrefRangeEnd = 853743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexExpression Property(Expression instance, PropertyInfo indexer, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Property_Public_Static_IndexExpression_Expression_PropertyInfo_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexExpression>(intPtr3) : null;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00024864 File Offset: 0x00022A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 853746, XrefRangeEnd = 853754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexExpression MakeIndexProperty(Expression instance, PropertyInfo indexer, string paramName, ReadOnlyCollection<Expression> argList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeIndexProperty_Private_Static_IndexExpression_Expression_PropertyInfo_String_ReadOnlyCollection_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexExpression>(intPtr3) : null;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0002490C File Offset: 0x00022B0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 853797, RefRangeEnd = 853799, XrefRangeStart = 853754, XrefRangeEnd = 853797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateIndexedProperty(Expression instance, PropertyInfo indexer, string paramName, ref ReadOnlyCollection<Expression> argList)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(argList);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateIndexedProperty_Private_Static_Void_Expression_PropertyInfo_String_byref_ReadOnlyCollection_1_Expression_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			argList = ((intPtr4 == 0) ? null : new ReadOnlyCollection(intPtr4));
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000249C0 File Offset: 0x00022BC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 853837, RefRangeEnd = 853839, XrefRangeStart = 853799, XrefRangeEnd = 853837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateAccessor(Expression instance, MethodInfo method, Il2CppReferenceArray<ParameterInfo> indexes, ref ReadOnlyCollection<Expression> arguments, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateAccessor_Private_Static_Void_Expression_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_byref_ReadOnlyCollection_1_Expression_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			arguments = ((intPtr4 == 0) ? null : new ReadOnlyCollection(intPtr4));
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00024A8C File Offset: 0x00022C8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853883, RefRangeEnd = 853884, XrefRangeStart = 853839, XrefRangeEnd = 853883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateAccessorArgumentTypes(MethodInfo method, Il2CppReferenceArray<ParameterInfo> indexes, ref ReadOnlyCollection<Expression> arguments, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateAccessorArgumentTypes_Private_Static_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_byref_ReadOnlyCollection_1_Expression_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			arguments = ((intPtr4 == 0) ? null : new ReadOnlyCollection(intPtr4));
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00024B40 File Offset: 0x00022D40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853897, RefRangeEnd = 853898, XrefRangeStart = 853884, XrefRangeEnd = 853897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00024BA0 File Offset: 0x00022DA0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 853915, RefRangeEnd = 853922, XrefRangeStart = 853898, XrefRangeEnd = 853915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, Expression arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00024C18 File Offset: 0x00022E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853943, RefRangeEnd = 853944, XrefRangeStart = 853922, XrefRangeEnd = 853943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00024CA8 File Offset: 0x00022EA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853969, RefRangeEnd = 853970, XrefRangeStart = 853944, XrefRangeEnd = 853969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00024D50 File Offset: 0x00022F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 853999, RefRangeEnd = 854000, XrefRangeStart = 853970, XrefRangeEnd = 853999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00024E10 File Offset: 0x00023010
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854033, RefRangeEnd = 854034, XrefRangeStart = 854000, XrefRangeEnd = 854033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00024EE8 File Offset: 0x000230E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854038, RefRangeEnd = 854040, XrefRangeStart = 854034, XrefRangeEnd = 854038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Public_Static_InvocationExpression_Expression_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00024F74 File Offset: 0x00023174
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 854101, RefRangeEnd = 854106, XrefRangeStart = 854040, XrefRangeEnd = 854101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InvocationExpression Invoke(Expression expression, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Invoke_Public_Static_InvocationExpression_Expression_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InvocationExpression>(intPtr3) : null;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00024FEC File Offset: 0x000231EC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 854133, RefRangeEnd = 854141, XrefRangeStart = 854106, XrefRangeEnd = 854133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetInvokeMethod(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetInvokeMethod_Internal_Static_MethodInfo_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002504C File Offset: 0x0002324C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854156, RefRangeEnd = 854157, XrefRangeStart = 854141, XrefRangeEnd = 854156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LabelExpression Label(LabelTarget target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Label_Public_Static_LabelExpression_LabelTarget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelExpression>(intPtr3) : null;
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x000250AC File Offset: 0x000232AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854169, RefRangeEnd = 854172, XrefRangeStart = 854157, XrefRangeEnd = 854169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LabelExpression Label(LabelTarget target, Expression defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Label_Public_Static_LabelExpression_LabelTarget_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelExpression>(intPtr3) : null;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00025124 File Offset: 0x00023324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854182, RefRangeEnd = 854183, XrefRangeStart = 854172, XrefRangeEnd = 854182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LabelTarget Label()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002516C File Offset: 0x0002336C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854193, RefRangeEnd = 854194, XrefRangeStart = 854183, XrefRangeEnd = 854193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LabelTarget Label(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000251CC File Offset: 0x000233CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854198, RefRangeEnd = 854200, XrefRangeStart = 854194, XrefRangeEnd = 854198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LabelTarget Label(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0002522C File Offset: 0x0002342C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854212, RefRangeEnd = 854215, XrefRangeStart = 854200, XrefRangeEnd = 854212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LabelTarget Label(Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000252A4 File Offset: 0x000234A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854263, RefRangeEnd = 854266, XrefRangeStart = 854215, XrefRangeEnd = 854263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LambdaExpression CreateLambda(Type delegateType, Expression body, string name, bool tailCall, ReadOnlyCollection<ParameterExpression> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailCall;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_CreateLambda_Internal_Static_LambdaExpression_Type_Expression_String_Boolean_ReadOnlyCollection_1_ParameterExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00025360 File Offset: 0x00023560
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 854269, RefRangeEnd = 854282, XrefRangeStart = 854266, XrefRangeEnd = 854269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression<!!0> Lambda(Expression body, Il2CppReferenceArray<ParameterExpression> parameters = null)
		{
			if (parameters == null)
			{
				parameters = new Il2CppReferenceArray<ParameterExpression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_Il2CppReferenceArray_1_ParameterExpression_0<!!0>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression<!!0>>(intPtr3) : null;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x000253EC File Offset: 0x000235EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 854282, XrefRangeEnd = 854285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression<TDelegate> Lambda<TDelegate>(Expression body, IEnumerable<ParameterExpression> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_IEnumerable_1_ParameterExpression_0<TDelegate>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression<TDelegate>>(intPtr3) : null;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00025464 File Offset: 0x00023664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 854285, XrefRangeEnd = 854288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression<TDelegate> Lambda<TDelegate>(Expression body, bool tailCall, IEnumerable<ParameterExpression> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailCall;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_Boolean_IEnumerable_1_ParameterExpression_0<TDelegate>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression<TDelegate>>(intPtr3) : null;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000254F0 File Offset: 0x000236F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 854288, XrefRangeEnd = 854304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression<TDelegate> Lambda<TDelegate>(Expression body, string name, bool tailCall, IEnumerable<ParameterExpression> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailCall;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0<TDelegate>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression<TDelegate>>(intPtr3) : null;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00025594 File Offset: 0x00023794
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854317, RefRangeEnd = 854319, XrefRangeStart = 854304, XrefRangeEnd = 854317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LambdaExpression Lambda(Type delegateType, Expression body, Il2CppReferenceArray<ParameterExpression> parameters = null)
		{
			if (parameters == null)
			{
				parameters = new Il2CppReferenceArray<ParameterExpression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Lambda_Public_Static_LambdaExpression_Type_Expression_Il2CppReferenceArray_1_ParameterExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00025638 File Offset: 0x00023838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 854319, XrefRangeEnd = 854329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LambdaExpression Lambda(Type delegateType, Expression body, string name, bool tailCall, IEnumerable<ParameterExpression> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailCall;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Lambda_Public_Static_LambdaExpression_Type_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr3) : null;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x000256F4 File Offset: 0x000238F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854405, RefRangeEnd = 854408, XrefRangeStart = 854329, XrefRangeEnd = 854405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateLambdaArgs(Type delegateType, ref Expression body, ReadOnlyCollection<ParameterExpression> parameters, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateLambdaArgs_Private_Static_Void_Type_byref_Expression_ReadOnlyCollection_1_ParameterExpression_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			body = ((intPtr4 == 0) ? null : new Expression(intPtr4));
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x000257A8 File Offset: 0x000239A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854424, RefRangeEnd = 854426, XrefRangeStart = 854408, XrefRangeEnd = 854424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression.TryGetFuncActionArgsResult ValidateTryGetFuncActionArgs(Il2CppReferenceArray<Type> typeArgs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateTryGetFuncActionArgs_Private_Static_TryGetFuncActionArgsResult_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00025800 File Offset: 0x00023A00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854438, RefRangeEnd = 854439, XrefRangeStart = 854426, XrefRangeEnd = 854438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetFuncType(Il2CppReferenceArray<Type> typeArgs = null)
		{
			if (typeArgs == null)
			{
				typeArgs = new Il2CppReferenceArray<Type>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetFuncType_Public_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00025874 File Offset: 0x00023A74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854451, RefRangeEnd = 854452, XrefRangeStart = 854439, XrefRangeEnd = 854451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetActionType(Il2CppReferenceArray<Type> typeArgs = null)
		{
			if (typeArgs == null)
			{
				typeArgs = new Il2CppReferenceArray<Type>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetActionType_Public_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x000258E8 File Offset: 0x00023AE8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 854466, RefRangeEnd = 854471, XrefRangeStart = 854452, XrefRangeEnd = 854466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LoopExpression Loop(Expression body, LabelTarget @break, LabelTarget @continue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@break);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@continue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Loop_Public_Static_LoopExpression_Expression_LabelTarget_LabelTarget_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LoopExpression>(intPtr3) : null;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00025978 File Offset: 0x00023B78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 854502, RefRangeEnd = 854507, XrefRangeStart = 854471, XrefRangeEnd = 854502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberExpression Field(Expression expression, FieldInfo field)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Field_Public_Static_MemberExpression_Expression_FieldInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberExpression>(intPtr3) : null;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000259F0 File Offset: 0x00023BF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854524, RefRangeEnd = 854527, XrefRangeStart = 854507, XrefRangeEnd = 854524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberExpression Field(Expression expression, string fieldName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Field_Public_Static_MemberExpression_Expression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberExpression>(intPtr3) : null;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00025A68 File Offset: 0x00023C68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854547, RefRangeEnd = 854550, XrefRangeStart = 854527, XrefRangeEnd = 854547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberExpression Property(Expression expression, string propertyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Property_Public_Static_MemberExpression_Expression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberExpression>(intPtr3) : null;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00025AE0 File Offset: 0x00023CE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 854605, RefRangeEnd = 854609, XrefRangeStart = 854550, XrefRangeEnd = 854605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberExpression Property(Expression expression, PropertyInfo property)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Property_Public_Static_MemberExpression_Expression_PropertyInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberExpression>(intPtr3) : null;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00025B58 File Offset: 0x00023D58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 854609, XrefRangeEnd = 854622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo GetProperty(MethodInfo mi, string paramName, int index = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetProperty_Private_Static_PropertyInfo_MethodInfo_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00025BE4 File Offset: 0x00023DE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854626, RefRangeEnd = 854628, XrefRangeStart = 854622, XrefRangeEnd = 854626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckMethod(MethodInfo method, MethodInfo propertyMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_CheckMethod_Private_Static_Boolean_MethodInfo_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00025C54 File Offset: 0x00023E54
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 854671, RefRangeEnd = 854676, XrefRangeStart = 854628, XrefRangeEnd = 854671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberExpression MakeMemberAccess(Expression expression, MemberInfo member)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeMemberAccess_Public_Static_MemberExpression_Expression_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberExpression>(intPtr3) : null;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00025CCC File Offset: 0x00023ECC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854688, RefRangeEnd = 854689, XrefRangeStart = 854676, XrefRangeEnd = 854688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Internal_Static_MethodCallExpression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00025D2C File Offset: 0x00023F2C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 854707, RefRangeEnd = 854716, XrefRangeStart = 854689, XrefRangeEnd = 854707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, Expression arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00025DA4 File Offset: 0x00023FA4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 854740, RefRangeEnd = 854745, XrefRangeStart = 854716, XrefRangeEnd = 854740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00025E34 File Offset: 0x00024034
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854775, RefRangeEnd = 854778, XrefRangeStart = 854745, XrefRangeEnd = 854775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00025EDC File Offset: 0x000240DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854814, RefRangeEnd = 854816, XrefRangeStart = 854778, XrefRangeEnd = 854814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00025F9C File Offset: 0x0002419C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 854858, RefRangeEnd = 854861, XrefRangeStart = 854816, XrefRangeEnd = 854858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00026074 File Offset: 0x00024274
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854868, RefRangeEnd = 854870, XrefRangeStart = 854861, XrefRangeEnd = 854868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00026100 File Offset: 0x00024300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854874, RefRangeEnd = 854875, XrefRangeStart = 854870, XrefRangeEnd = 854874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(MethodInfo method, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00026178 File Offset: 0x00024378
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854888, RefRangeEnd = 854889, XrefRangeStart = 854875, XrefRangeEnd = 854888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000261F0 File Offset: 0x000243F0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 854893, RefRangeEnd = 854911, XrefRangeStart = 854889, XrefRangeEnd = 854893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, MethodInfo method, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00026294 File Offset: 0x00024494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 854930, RefRangeEnd = 854931, XrefRangeStart = 854911, XrefRangeEnd = 854930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Internal_Static_MethodCallExpression_Expression_MethodInfo_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00026324 File Offset: 0x00024524
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854956, RefRangeEnd = 854958, XrefRangeStart = 854931, XrefRangeEnd = 854956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0, Expression arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000263CC File Offset: 0x000245CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 854989, RefRangeEnd = 854991, XrefRangeStart = 854958, XrefRangeEnd = 854989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0, Expression arg1, Expression arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0002648C File Offset: 0x0002468C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 855009, RefRangeEnd = 855012, XrefRangeStart = 854991, XrefRangeEnd = 855009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, string methodName, Il2CppReferenceArray<Type> typeArguments, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_String_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00026548 File Offset: 0x00024748
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 855078, RefRangeEnd = 855087, XrefRangeStart = 855012, XrefRangeEnd = 855078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodCallExpression Call(Expression instance, MethodInfo method, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCallExpression>(intPtr3) : null;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x000265D8 File Offset: 0x000247D8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 855116, RefRangeEnd = 855128, XrefRangeStart = 855087, XrefRangeEnd = 855116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterInfo> ValidateMethodAndGetParameters(Expression instance, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateMethodAndGetParameters_Private_Static_Il2CppReferenceArray_1_ParameterInfo_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterInfo>>(intPtr3) : null;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00026650 File Offset: 0x00024850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855128, XrefRangeEnd = 855136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateStaticOrInstanceMethod(Expression instance, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateStaticOrInstanceMethod_Private_Static_Void_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x000266B4 File Offset: 0x000248B4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 855140, RefRangeEnd = 855144, XrefRangeStart = 855136, XrefRangeEnd = 855140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateCallInstanceType(Type instanceType, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instanceType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateCallInstanceType_Private_Static_Void_Type_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00026718 File Offset: 0x00024918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855144, XrefRangeEnd = 855145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateArgumentTypes(MethodBase method, ExpressionType nodeKind, ref ReadOnlyCollection<Expression> arguments, string methodParamName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeKind;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodParamName);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateArgumentTypes_Private_Static_Void_MethodBase_ExpressionType_byref_ReadOnlyCollection_1_Expression_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			arguments = ((intPtr4 == 0) ? null : new ReadOnlyCollection(intPtr4));
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000267C8 File Offset: 0x000249C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855145, XrefRangeEnd = 855146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterInfo> GetParametersForValidation(MethodBase method, ExpressionType nodeKind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetParametersForValidation_Private_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterInfo>>(intPtr3) : null;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0002683C File Offset: 0x00024A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855146, XrefRangeEnd = 855147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateArgumentCount(MethodBase method, ExpressionType nodeKind, int count, Il2CppReferenceArray<ParameterInfo> pis)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeKind;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pis);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateArgumentCount_Private_Static_Void_MethodBase_ExpressionType_Int32_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000268C4 File Offset: 0x00024AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855147, XrefRangeEnd = 855148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arg, ParameterInfo pi, string methodParamName, string argumentParamName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeKind;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pi);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodParamName);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(argumentParamName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateOneArgument_Private_Static_Expression_MethodBase_ExpressionType_Expression_ParameterInfo_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00026998 File Offset: 0x00024B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855148, XrefRangeEnd = 855149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryQuote(Type parameterType, ref Expression argument)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameterType);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(argument);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_TryQuote_Private_Static_Boolean_Type_byref_Expression_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			argument = ((intPtr4 == 0) ? null : new Expression(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00026A28 File Offset: 0x00024C28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855165, RefRangeEnd = 855166, XrefRangeStart = 855149, XrefRangeEnd = 855165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo FindMethod(Type type, string methodName, Il2CppReferenceArray<Type> typeArgs, Il2CppReferenceArray<Expression> args, BindingFlags flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_FindMethod_Private_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Expression_BindingFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00026AE4 File Offset: 0x00024CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855189, RefRangeEnd = 855190, XrefRangeStart = 855166, XrefRangeEnd = 855189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCompatible(MethodBase m, Il2CppReferenceArray<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsCompatible_Private_Static_Boolean_MethodBase_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00026B54 File Offset: 0x00024D54
		[CallerCount(0)]
		public unsafe static MethodInfo ApplyTypeArgs(MethodInfo m, Il2CppReferenceArray<Type> typeArgs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ApplyTypeArgs_Private_Static_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00026BCC File Offset: 0x00024DCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855194, RefRangeEnd = 855195, XrefRangeStart = 855190, XrefRangeEnd = 855194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NewArrayExpression NewArrayInit(Type type, Il2CppReferenceArray<Expression> initializers = null)
		{
			if (initializers == null)
			{
				initializers = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(initializers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NewArrayInit_Public_Static_NewArrayExpression_Type_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewArrayExpression>(intPtr3) : null;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00026C58 File Offset: 0x00024E58
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 855249, RefRangeEnd = 855255, XrefRangeStart = 855195, XrefRangeEnd = 855249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NewArrayExpression NewArrayInit(Type type, IEnumerable<Expression> initializers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(initializers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NewArrayInit_Public_Static_NewArrayExpression_Type_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewArrayExpression>(intPtr3) : null;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00026CD0 File Offset: 0x00024ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855255, XrefRangeEnd = 855302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NewArrayExpression NewArrayBounds(Type type, IEnumerable<Expression> bounds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bounds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NewArrayBounds_Public_Static_NewArrayExpression_Type_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewArrayExpression>(intPtr3) : null;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00026D48 File Offset: 0x00024F48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 855330, RefRangeEnd = 855332, XrefRangeStart = 855302, XrefRangeEnd = 855330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NewExpression New(ConstructorInfo constructor, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr3) : null;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00026DD4 File Offset: 0x00024FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855332, XrefRangeEnd = 855357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NewExpression New(ConstructorInfo constructor, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr3) : null;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00026E4C File Offset: 0x0002504C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 855384, RefRangeEnd = 855386, XrefRangeStart = 855357, XrefRangeEnd = 855384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NewExpression New(ConstructorInfo constructor, IEnumerable<Expression> arguments, IEnumerable<MemberInfo> members)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(members);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_IEnumerable_1_Expression_IEnumerable_1_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NewExpression>(intPtr3) : null;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00026EDC File Offset: 0x000250DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855481, RefRangeEnd = 855482, XrefRangeStart = 855386, XrefRangeEnd = 855481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateNewArgs(ConstructorInfo constructor, ref ReadOnlyCollection<Expression> arguments, ref ReadOnlyCollection<MemberInfo> members)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(members);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateNewArgs_Private_Static_Void_ConstructorInfo_byref_ReadOnlyCollection_1_Expression_byref_ReadOnlyCollection_1_MemberInfo_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			arguments = ((intPtr5 == 0) ? null : new ReadOnlyCollection(intPtr5));
			IntPtr intPtr6 = intPtr2;
			members = ((intPtr6 == 0) ? null : new ReadOnlyCollection(intPtr6));
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00026F98 File Offset: 0x00025198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855551, RefRangeEnd = 855552, XrefRangeStart = 855482, XrefRangeEnd = 855551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateAnonymousTypeMember(ref MemberInfo member, out Type memberType, string paramName, int index)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(member);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateAnonymousTypeMember_Private_Static_Void_byref_MemberInfo_byref_Type_String_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			member = ((intPtr5 == 0) ? null : new MemberInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			memberType = ((intPtr6 == 0) ? null : new Type(intPtr6));
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0002705C File Offset: 0x0002525C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855552, XrefRangeEnd = 855553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateConstructor(ConstructorInfo constructor, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateConstructor_Private_Static_Void_ConstructorInfo_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000270C0 File Offset: 0x000252C0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 855563, RefRangeEnd = 855573, XrefRangeStart = 855553, XrefRangeEnd = 855563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterExpression Parameter(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Parameter_Public_Static_ParameterExpression_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00027120 File Offset: 0x00025320
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 855580, RefRangeEnd = 855613, XrefRangeStart = 855573, XrefRangeEnd = 855580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterExpression Parameter(Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Parameter_Public_Static_ParameterExpression_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00027198 File Offset: 0x00025398
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 855618, RefRangeEnd = 855630, XrefRangeStart = 855613, XrefRangeEnd = 855618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterExpression Variable(Type type, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Variable_Public_Static_ParameterExpression_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00027210 File Offset: 0x00025410
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 855645, RefRangeEnd = 855651, XrefRangeStart = 855630, XrefRangeEnd = 855645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Validate(Type type, bool allowByRef)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowByRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Validate_Private_Static_Void_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00027270 File Offset: 0x00025470
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 855655, RefRangeEnd = 855658, XrefRangeStart = 855651, XrefRangeEnd = 855655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TryExpression TryFinally(Expression body, Expression @finally)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(body);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@finally);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_TryFinally_Public_Static_TryExpression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TryExpression>(intPtr3) : null;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000272E8 File Offset: 0x000254E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 855689, RefRangeEnd = 855691, XrefRangeStart = 855658, XrefRangeEnd = 855689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TryExpression MakeTry(Type type, Expression body, Expression @finally, Expression fault, IEnumerable<CatchBlock> handlers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@finally);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fault);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handlers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeTry_Public_Static_TryExpression_Type_Expression_Expression_Expression_IEnumerable_1_CatchBlock_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TryExpression>(intPtr3) : null;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x000273A8 File Offset: 0x000255A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855762, RefRangeEnd = 855763, XrefRangeStart = 855691, XrefRangeEnd = 855762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateTryAndCatchHaveSameType(Type type, Expression tryBody, ReadOnlyCollection<CatchBlock> handlers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tryBody);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handlers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ValidateTryAndCatchHaveSameType_Private_Static_Void_Type_Expression_ReadOnlyCollection_1_CatchBlock_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00027424 File Offset: 0x00025624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 855774, RefRangeEnd = 855775, XrefRangeStart = 855763, XrefRangeEnd = 855774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeBinaryExpression TypeIs(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_TypeIs_Public_Static_TypeBinaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeBinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002749C File Offset: 0x0002569C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 855786, RefRangeEnd = 855789, XrefRangeStart = 855775, XrefRangeEnd = 855786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeBinaryExpression TypeEqual(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_TypeEqual_Public_Static_TypeBinaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeBinaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00027514 File Offset: 0x00025714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855789, XrefRangeEnd = 855793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression MakeUnary(ExpressionType unaryType, Expression operand, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeUnary_Public_Static_UnaryExpression_ExpressionType_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000275A0 File Offset: 0x000257A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 855869, RefRangeEnd = 855872, XrefRangeStart = 855793, XrefRangeEnd = 855869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression MakeUnary(ExpressionType unaryType, Expression operand, Type type, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeUnary_Public_Static_UnaryExpression_ExpressionType_Expression_Type_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00027644 File Offset: 0x00025844
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 855883, RefRangeEnd = 855892, XrefRangeStart = 855872, XrefRangeEnd = 855883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression GetUserDefinedUnaryOperatorOrThrow(ExpressionType unaryType, string name, Expression operand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedUnaryOperatorOrThrow_Private_Static_UnaryExpression_ExpressionType_String_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000276D0 File Offset: 0x000258D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 855926, RefRangeEnd = 855928, XrefRangeStart = 855892, XrefRangeEnd = 855926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression GetUserDefinedUnaryOperator(ExpressionType unaryType, string name, Expression operand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedUnaryOperator_Private_Static_UnaryExpression_ExpressionType_String_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0002775C File Offset: 0x0002595C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 855966, RefRangeEnd = 855977, XrefRangeStart = 855928, XrefRangeEnd = 855966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression GetMethodBasedUnaryOperator(ExpressionType unaryType, Expression operand, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetMethodBasedUnaryOperator_Private_Static_UnaryExpression_ExpressionType_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000277E8 File Offset: 0x000259E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855977, XrefRangeEnd = 855989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression GetUserDefinedCoercionOrThrow(ExpressionType coercionType, Expression expression, Type convertToType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref coercionType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(convertToType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedCoercionOrThrow_Private_Static_UnaryExpression_ExpressionType_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00027874 File Offset: 0x00025A74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 855989, XrefRangeEnd = 855995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression GetUserDefinedCoercion(ExpressionType coercionType, Expression expression, Type convertToType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref coercionType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(convertToType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetUserDefinedCoercion_Private_Static_UnaryExpression_ExpressionType_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00027900 File Offset: 0x00025B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 856014, RefRangeEnd = 856016, XrefRangeStart = 855995, XrefRangeEnd = 856014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression GetMethodBasedCoercionOperator(ExpressionType unaryType, Expression operand, Type convertToType, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unaryType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(convertToType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_GetMethodBasedCoercionOperator_Private_Static_UnaryExpression_ExpressionType_Expression_Type_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000279A4 File Offset: 0x00025BA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856020, RefRangeEnd = 856021, XrefRangeStart = 856016, XrefRangeEnd = 856020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Negate(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Negate_Public_Static_UnaryExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00027A04 File Offset: 0x00025C04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856041, RefRangeEnd = 856042, XrefRangeStart = 856021, XrefRangeEnd = 856041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Negate(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Negate_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00027A7C File Offset: 0x00025C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856042, XrefRangeEnd = 856063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression UnaryPlus(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_UnaryPlus_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00027AF4 File Offset: 0x00025CF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856067, RefRangeEnd = 856068, XrefRangeStart = 856063, XrefRangeEnd = 856067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression NegateChecked(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NegateChecked_Public_Static_UnaryExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00027B54 File Offset: 0x00025D54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856088, RefRangeEnd = 856089, XrefRangeStart = 856068, XrefRangeEnd = 856088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression NegateChecked(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_NegateChecked_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00027BCC File Offset: 0x00025DCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 856093, RefRangeEnd = 856095, XrefRangeStart = 856089, XrefRangeEnd = 856093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Not(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Not_Public_Static_UnaryExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00027C2C File Offset: 0x00025E2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 856118, RefRangeEnd = 856120, XrefRangeStart = 856095, XrefRangeEnd = 856118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Not(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Not_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00027CA4 File Offset: 0x00025EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856120, XrefRangeEnd = 856141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression IsFalse(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsFalse_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00027D1C File Offset: 0x00025F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856141, XrefRangeEnd = 856162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression IsTrue(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_IsTrue_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00027D94 File Offset: 0x00025F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856162, XrefRangeEnd = 856183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression OnesComplement(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_OnesComplement_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00027E0C File Offset: 0x0002600C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856183, XrefRangeEnd = 856202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression TypeAs(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_TypeAs_Public_Static_UnaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00027E84 File Offset: 0x00026084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856226, RefRangeEnd = 856227, XrefRangeStart = 856202, XrefRangeEnd = 856226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Unbox(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Unbox_Public_Static_UnaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00027EFC File Offset: 0x000260FC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 856231, RefRangeEnd = 856253, XrefRangeStart = 856227, XrefRangeEnd = 856231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Convert(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Convert_Public_Static_UnaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00027F74 File Offset: 0x00026174
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 856270, RefRangeEnd = 856272, XrefRangeStart = 856253, XrefRangeEnd = 856270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Convert(Expression expression, Type type, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Convert_Public_Static_UnaryExpression_Expression_Type_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00028004 File Offset: 0x00026204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856276, RefRangeEnd = 856277, XrefRangeStart = 856272, XrefRangeEnd = 856276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression ConvertChecked(Expression expression, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ConvertChecked_Public_Static_UnaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002807C File Offset: 0x0002627C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856294, RefRangeEnd = 856295, XrefRangeStart = 856277, XrefRangeEnd = 856294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression ConvertChecked(Expression expression, Type type, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ConvertChecked_Public_Static_UnaryExpression_Expression_Type_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002810C File Offset: 0x0002630C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 856308, RefRangeEnd = 856310, XrefRangeStart = 856295, XrefRangeEnd = 856308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression ArrayLength(Expression array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_ArrayLength_Public_Static_UnaryExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0002816C File Offset: 0x0002636C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856319, RefRangeEnd = 856320, XrefRangeStart = 856310, XrefRangeEnd = 856319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Quote(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Quote_Public_Static_UnaryExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000281CC File Offset: 0x000263CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856336, RefRangeEnd = 856337, XrefRangeStart = 856320, XrefRangeEnd = 856336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Throw(Expression value, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Throw_Public_Static_UnaryExpression_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00028244 File Offset: 0x00026444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856337, XrefRangeEnd = 856358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Increment(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Increment_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x000282BC File Offset: 0x000264BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856358, XrefRangeEnd = 856379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression Decrement(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_Decrement_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00028334 File Offset: 0x00026534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856383, RefRangeEnd = 856384, XrefRangeStart = 856379, XrefRangeEnd = 856383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression PreIncrementAssign(Expression expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_PreIncrementAssign_Public_Static_UnaryExpression_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00028394 File Offset: 0x00026594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856384, XrefRangeEnd = 856388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression PreIncrementAssign(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_PreIncrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002840C File Offset: 0x0002660C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856388, XrefRangeEnd = 856392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression PreDecrementAssign(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_PreDecrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00028484 File Offset: 0x00026684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856392, XrefRangeEnd = 856396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression PostIncrementAssign(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_PostIncrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000284FC File Offset: 0x000266FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 856396, XrefRangeEnd = 856400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression PostDecrementAssign(Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_PostDecrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00028574 File Offset: 0x00026774
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 856432, RefRangeEnd = 856441, XrefRangeStart = 856400, XrefRangeEnd = 856432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnaryExpression MakeOpAssignUnary(ExpressionType kind, Expression expression, MethodInfo method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Expression.NativeMethodInfoPtr_MakeOpAssignUnary_Private_Static_UnaryExpression_ExpressionType_Expression_MethodInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnaryExpression>(intPtr3) : null;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x000285FD File Offset: 0x000267FD
		public static BlockExpression Block(Type type, params Expression[] expressions)
		{
			return Expression.Block(type, new Il2CppReferenceArray<Expression>(expressions));
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00028611 File Offset: 0x00026811
		public static BlockExpression Block(IEnumerable<ParameterExpression> variables, params Expression[] expressions)
		{
			return Expression.Block(variables, new Il2CppReferenceArray<Expression>(expressions));
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00028625 File Offset: 0x00026825
		public static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, params Expression[] expressions)
		{
			return Expression.Block(type, variables, new Il2CppReferenceArray<Expression>(expressions));
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0002863D File Offset: 0x0002683D
		public static IndexExpression ArrayAccess(Expression array, params Expression[] indexes)
		{
			return Expression.ArrayAccess(array, new Il2CppReferenceArray<Expression>(indexes));
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00028651 File Offset: 0x00026851
		public static IndexExpression Property(Expression instance, PropertyInfo indexer, params Expression[] arguments)
		{
			return Expression.Property(instance, indexer, new Il2CppReferenceArray<Expression>(arguments));
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00028669 File Offset: 0x00026869
		public static Expression<TDelegate> Lambda<TDelegate, TDelegate>(Expression body, params ParameterExpression[] parameters)
		{
			return Expression.Lambda(body, new Il2CppReferenceArray<ParameterExpression>(parameters));
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0002867D File Offset: 0x0002687D
		public static LambdaExpression Lambda(Type delegateType, Expression body, params ParameterExpression[] parameters)
		{
			return Expression.Lambda(delegateType, body, new Il2CppReferenceArray<ParameterExpression>(parameters));
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00028695 File Offset: 0x00026895
		public static Type GetFuncType(params Type[] typeArgs)
		{
			return Expression.GetFuncType(new Il2CppReferenceArray<Type>(typeArgs));
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000286A5 File Offset: 0x000268A5
		public static Type GetActionType(params Type[] typeArgs)
		{
			return Expression.GetActionType(new Il2CppReferenceArray<Type>(typeArgs));
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000286B5 File Offset: 0x000268B5
		public static MethodCallExpression Call(MethodInfo method, params Expression[] arguments)
		{
			return Expression.Call(method, new Il2CppReferenceArray<Expression>(arguments));
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000286C9 File Offset: 0x000268C9
		public static MethodCallExpression Call(Expression instance, MethodInfo method, params Expression[] arguments)
		{
			return Expression.Call(instance, method, new Il2CppReferenceArray<Expression>(arguments));
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000286E1 File Offset: 0x000268E1
		public static MethodCallExpression Call(Expression instance, string methodName, Il2CppReferenceArray<Type> typeArguments, params Expression[] arguments)
		{
			return Expression.Call(instance, methodName, typeArguments, new Il2CppReferenceArray<Expression>(arguments));
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000286FD File Offset: 0x000268FD
		public static NewArrayExpression NewArrayInit(Type type, params Expression[] initializers)
		{
			return Expression.NewArrayInit(type, new Il2CppReferenceArray<Expression>(initializers));
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00028711 File Offset: 0x00026911
		public static NewExpression New(ConstructorInfo constructor, params Expression[] arguments)
		{
			return Expression.New(constructor, new Il2CppReferenceArray<Expression>(arguments));
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00028728 File Offset: 0x00026928
		// Note: this type is marked as 'beforefieldinit'.
		static Expression()
		{
			Il2CppClassPointerStore<Expression>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "Expression");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression>.NativeClassPtr);
			Expression.NativeFieldInfoPtr_s_lambdaDelegateCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "s_lambdaDelegateCache");
			Expression.NativeFieldInfoPtr_s_lambdaFactories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "s_lambdaFactories");
			Expression.NativeFieldInfoPtr_s_legacyCtorSupportTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression>.NativeClassPtr, "s_legacyCtorSupportTable");
			Expression.NativeMethodInfoPtr_Assign_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663784);
			Expression.NativeMethodInfoPtr_GetUserDefinedBinaryOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663785);
			Expression.NativeMethodInfoPtr_GetMethodBasedBinaryOperator_Private_Static_BinaryExpression_ExpressionType_Expression_Expression_MethodInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663786);
			Expression.NativeMethodInfoPtr_GetMethodBasedAssignOperator_Private_Static_BinaryExpression_ExpressionType_Expression_Expression_MethodInfo_LambdaExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663787);
			Expression.NativeMethodInfoPtr_GetUserDefinedBinaryOperatorOrThrow_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663788);
			Expression.NativeMethodInfoPtr_GetUserDefinedAssignOperatorOrThrow_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_LambdaExpression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663789);
			Expression.NativeMethodInfoPtr_GetUserDefinedBinaryOperator_Private_Static_MethodInfo_ExpressionType_Type_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663790);
			Expression.NativeMethodInfoPtr_IsLiftingConditionalLogicalOperator_Private_Static_Boolean_Type_Type_MethodInfo_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663791);
			Expression.NativeMethodInfoPtr_ParameterIsAssignable_Internal_Static_Boolean_ParameterInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663792);
			Expression.NativeMethodInfoPtr_ValidateParamswithOperandsOrThrow_Private_Static_Void_Type_Type_ExpressionType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663793);
			Expression.NativeMethodInfoPtr_ValidateOperator_Private_Static_Void_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663794);
			Expression.NativeMethodInfoPtr_ValidateMethodInfo_Private_Static_Void_MethodInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663795);
			Expression.NativeMethodInfoPtr_IsNullComparison_Private_Static_Boolean_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663796);
			Expression.NativeMethodInfoPtr_IsNullConstant_Private_Static_Boolean_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663797);
			Expression.NativeMethodInfoPtr_ValidateUserDefinedConditionalLogicOperator_Private_Static_Void_ExpressionType_Type_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663798);
			Expression.NativeMethodInfoPtr_VerifyOpTrueFalse_Private_Static_Void_ExpressionType_Type_MethodInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663799);
			Expression.NativeMethodInfoPtr_IsValidLiftedConditionalLogicalOperator_Private_Static_Boolean_Type_Type_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663800);
			Expression.NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663801);
			Expression.NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663802);
			Expression.NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_Boolean_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663803);
			Expression.NativeMethodInfoPtr_Equal_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663804);
			Expression.NativeMethodInfoPtr_Equal_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663805);
			Expression.NativeMethodInfoPtr_ReferenceEqual_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663806);
			Expression.NativeMethodInfoPtr_NotEqual_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663807);
			Expression.NativeMethodInfoPtr_NotEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663808);
			Expression.NativeMethodInfoPtr_ReferenceNotEqual_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663809);
			Expression.NativeMethodInfoPtr_GetEqualityComparisonOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663810);
			Expression.NativeMethodInfoPtr_GreaterThan_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663811);
			Expression.NativeMethodInfoPtr_GreaterThan_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663812);
			Expression.NativeMethodInfoPtr_LessThan_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663813);
			Expression.NativeMethodInfoPtr_LessThan_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663814);
			Expression.NativeMethodInfoPtr_GreaterThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663815);
			Expression.NativeMethodInfoPtr_GreaterThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663816);
			Expression.NativeMethodInfoPtr_LessThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663817);
			Expression.NativeMethodInfoPtr_LessThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663818);
			Expression.NativeMethodInfoPtr_GetComparisonOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663819);
			Expression.NativeMethodInfoPtr_AndAlso_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663820);
			Expression.NativeMethodInfoPtr_AndAlso_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663821);
			Expression.NativeMethodInfoPtr_OrElse_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663822);
			Expression.NativeMethodInfoPtr_OrElse_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663823);
			Expression.NativeMethodInfoPtr_Coalesce_Public_Static_BinaryExpression_Expression_Expression_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663824);
			Expression.NativeMethodInfoPtr_ValidateCoalesceArgTypes_Private_Static_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663825);
			Expression.NativeMethodInfoPtr_Add_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663826);
			Expression.NativeMethodInfoPtr_Add_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663827);
			Expression.NativeMethodInfoPtr_AddAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663828);
			Expression.NativeMethodInfoPtr_ValidateOpAssignConversionLambda_Private_Static_Void_LambdaExpression_Expression_MethodInfo_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663829);
			Expression.NativeMethodInfoPtr_AddAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663830);
			Expression.NativeMethodInfoPtr_AddChecked_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663831);
			Expression.NativeMethodInfoPtr_AddChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663832);
			Expression.NativeMethodInfoPtr_Subtract_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663833);
			Expression.NativeMethodInfoPtr_Subtract_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663834);
			Expression.NativeMethodInfoPtr_SubtractAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663835);
			Expression.NativeMethodInfoPtr_SubtractAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663836);
			Expression.NativeMethodInfoPtr_SubtractChecked_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663837);
			Expression.NativeMethodInfoPtr_SubtractChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663838);
			Expression.NativeMethodInfoPtr_Divide_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663839);
			Expression.NativeMethodInfoPtr_Divide_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663840);
			Expression.NativeMethodInfoPtr_DivideAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663841);
			Expression.NativeMethodInfoPtr_Modulo_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663842);
			Expression.NativeMethodInfoPtr_Modulo_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663843);
			Expression.NativeMethodInfoPtr_ModuloAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663844);
			Expression.NativeMethodInfoPtr_Multiply_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663845);
			Expression.NativeMethodInfoPtr_Multiply_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663846);
			Expression.NativeMethodInfoPtr_MultiplyAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663847);
			Expression.NativeMethodInfoPtr_MultiplyAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663848);
			Expression.NativeMethodInfoPtr_MultiplyChecked_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663849);
			Expression.NativeMethodInfoPtr_MultiplyChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663850);
			Expression.NativeMethodInfoPtr_IsSimpleShift_Private_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663851);
			Expression.NativeMethodInfoPtr_GetResultTypeOfShift_Private_Static_Type_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663852);
			Expression.NativeMethodInfoPtr_LeftShift_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663853);
			Expression.NativeMethodInfoPtr_LeftShift_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663854);
			Expression.NativeMethodInfoPtr_LeftShiftAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663855);
			Expression.NativeMethodInfoPtr_RightShift_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663856);
			Expression.NativeMethodInfoPtr_RightShift_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663857);
			Expression.NativeMethodInfoPtr_RightShiftAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663858);
			Expression.NativeMethodInfoPtr_And_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663859);
			Expression.NativeMethodInfoPtr_And_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663860);
			Expression.NativeMethodInfoPtr_AndAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663861);
			Expression.NativeMethodInfoPtr_Or_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663862);
			Expression.NativeMethodInfoPtr_Or_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663863);
			Expression.NativeMethodInfoPtr_OrAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663864);
			Expression.NativeMethodInfoPtr_ExclusiveOr_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663865);
			Expression.NativeMethodInfoPtr_ExclusiveOr_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663866);
			Expression.NativeMethodInfoPtr_ExclusiveOrAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663867);
			Expression.NativeMethodInfoPtr_Power_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663868);
			Expression.NativeMethodInfoPtr_PowerAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663869);
			Expression.NativeMethodInfoPtr_ArrayIndex_Public_Static_BinaryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663870);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663871);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663872);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663873);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663874);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663875);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663876);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663877);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_ParameterExpression_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663878);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_ParameterExpression_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663879);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_ParameterExpression_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663880);
			Expression.NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_ParameterExpression_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663881);
			Expression.NativeMethodInfoPtr_BlockCore_Private_Static_BlockExpression_Type_ReadOnlyCollection_1_ParameterExpression_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663882);
			Expression.NativeMethodInfoPtr_ValidateVariables_Internal_Static_Void_ReadOnlyCollection_1_ParameterExpression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663883);
			Expression.NativeMethodInfoPtr_GetOptimizedBlockExpression_Private_Static_BlockExpression_IReadOnlyList_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663884);
			Expression.NativeMethodInfoPtr_MakeCatchBlock_Public_Static_CatchBlock_Type_ParameterExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663885);
			Expression.NativeMethodInfoPtr_Condition_Public_Static_ConditionalExpression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663886);
			Expression.NativeMethodInfoPtr_Condition_Public_Static_ConditionalExpression_Expression_Expression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663887);
			Expression.NativeMethodInfoPtr_IfThen_Public_Static_ConditionalExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663888);
			Expression.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663889);
			Expression.NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663890);
			Expression.NativeMethodInfoPtr_Empty_Public_Static_DefaultExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663891);
			Expression.NativeMethodInfoPtr_Default_Public_Static_DefaultExpression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663892);
			Expression.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663893);
			Expression.NativeMethodInfoPtr_get_NodeType_Public_Virtual_New_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663894);
			Expression.NativeMethodInfoPtr_get_Type_Public_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663895);
			Expression.NativeMethodInfoPtr_get_CanReduce_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663896);
			Expression.NativeMethodInfoPtr_Reduce_Public_Virtual_New_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663897);
			Expression.NativeMethodInfoPtr_VisitChildren_FamOrAssem_Virtual_New_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663898);
			Expression.NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_New_Expression_ExpressionVisitor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663899);
			Expression.NativeMethodInfoPtr_ReduceAndCheck_Public_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663900);
			Expression.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663901);
			Expression.NativeMethodInfoPtr_RequiresCanRead_Private_Static_Void_IReadOnlyList_1_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663902);
			Expression.NativeMethodInfoPtr_RequiresCanWrite_Private_Static_Void_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663903);
			Expression.NativeMethodInfoPtr_Break_Public_Static_GotoExpression_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663904);
			Expression.NativeMethodInfoPtr_Return_Public_Static_GotoExpression_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663905);
			Expression.NativeMethodInfoPtr_Return_Public_Static_GotoExpression_LabelTarget_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663906);
			Expression.NativeMethodInfoPtr_Goto_Public_Static_GotoExpression_LabelTarget_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663907);
			Expression.NativeMethodInfoPtr_Goto_Public_Static_GotoExpression_LabelTarget_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663908);
			Expression.NativeMethodInfoPtr_MakeGoto_Public_Static_GotoExpression_GotoExpressionKind_LabelTarget_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663909);
			Expression.NativeMethodInfoPtr_ValidateGoto_Private_Static_Void_LabelTarget_byref_Expression_String_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663910);
			Expression.NativeMethodInfoPtr_ValidateGotoType_Private_Static_Void_Type_byref_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663911);
			Expression.NativeMethodInfoPtr_MakeIndex_Public_Static_IndexExpression_Expression_PropertyInfo_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663912);
			Expression.NativeMethodInfoPtr_ArrayAccess_Public_Static_IndexExpression_Expression_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663913);
			Expression.NativeMethodInfoPtr_ArrayAccess_Public_Static_IndexExpression_Expression_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663914);
			Expression.NativeMethodInfoPtr_Property_Public_Static_IndexExpression_Expression_PropertyInfo_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663915);
			Expression.NativeMethodInfoPtr_Property_Public_Static_IndexExpression_Expression_PropertyInfo_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663916);
			Expression.NativeMethodInfoPtr_MakeIndexProperty_Private_Static_IndexExpression_Expression_PropertyInfo_String_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663917);
			Expression.NativeMethodInfoPtr_ValidateIndexedProperty_Private_Static_Void_Expression_PropertyInfo_String_byref_ReadOnlyCollection_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663918);
			Expression.NativeMethodInfoPtr_ValidateAccessor_Private_Static_Void_Expression_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_byref_ReadOnlyCollection_1_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663919);
			Expression.NativeMethodInfoPtr_ValidateAccessorArgumentTypes_Private_Static_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_byref_ReadOnlyCollection_1_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663920);
			Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663921);
			Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663922);
			Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663923);
			Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663924);
			Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663925);
			Expression.NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663926);
			Expression.NativeMethodInfoPtr_Invoke_Public_Static_InvocationExpression_Expression_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663927);
			Expression.NativeMethodInfoPtr_Invoke_Public_Static_InvocationExpression_Expression_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663928);
			Expression.NativeMethodInfoPtr_GetInvokeMethod_Internal_Static_MethodInfo_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663929);
			Expression.NativeMethodInfoPtr_Label_Public_Static_LabelExpression_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663930);
			Expression.NativeMethodInfoPtr_Label_Public_Static_LabelExpression_LabelTarget_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663931);
			Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663932);
			Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663933);
			Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663934);
			Expression.NativeMethodInfoPtr_Label_Public_Static_LabelTarget_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663935);
			Expression.NativeMethodInfoPtr_CreateLambda_Internal_Static_LambdaExpression_Type_Expression_String_Boolean_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663936);
			Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_Il2CppReferenceArray_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663937);
			Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_IEnumerable_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663938);
			Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_Boolean_IEnumerable_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663939);
			Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663940);
			Expression.NativeMethodInfoPtr_Lambda_Public_Static_LambdaExpression_Type_Expression_Il2CppReferenceArray_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663941);
			Expression.NativeMethodInfoPtr_Lambda_Public_Static_LambdaExpression_Type_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663942);
			Expression.NativeMethodInfoPtr_ValidateLambdaArgs_Private_Static_Void_Type_byref_Expression_ReadOnlyCollection_1_ParameterExpression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663943);
			Expression.NativeMethodInfoPtr_ValidateTryGetFuncActionArgs_Private_Static_TryGetFuncActionArgsResult_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663944);
			Expression.NativeMethodInfoPtr_GetFuncType_Public_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663945);
			Expression.NativeMethodInfoPtr_GetActionType_Public_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663946);
			Expression.NativeMethodInfoPtr_Loop_Public_Static_LoopExpression_Expression_LabelTarget_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663947);
			Expression.NativeMethodInfoPtr_Field_Public_Static_MemberExpression_Expression_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663948);
			Expression.NativeMethodInfoPtr_Field_Public_Static_MemberExpression_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663949);
			Expression.NativeMethodInfoPtr_Property_Public_Static_MemberExpression_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663950);
			Expression.NativeMethodInfoPtr_Property_Public_Static_MemberExpression_Expression_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663951);
			Expression.NativeMethodInfoPtr_GetProperty_Private_Static_PropertyInfo_MethodInfo_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663952);
			Expression.NativeMethodInfoPtr_CheckMethod_Private_Static_Boolean_MethodInfo_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663953);
			Expression.NativeMethodInfoPtr_MakeMemberAccess_Public_Static_MemberExpression_Expression_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663954);
			Expression.NativeMethodInfoPtr_Call_Internal_Static_MethodCallExpression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663955);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663956);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663957);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663958);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663959);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663960);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663961);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663962);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663963);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663964);
			Expression.NativeMethodInfoPtr_Call_Internal_Static_MethodCallExpression_Expression_MethodInfo_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663965);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663966);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663967);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_String_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663968);
			Expression.NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663969);
			Expression.NativeMethodInfoPtr_ValidateMethodAndGetParameters_Private_Static_Il2CppReferenceArray_1_ParameterInfo_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663970);
			Expression.NativeMethodInfoPtr_ValidateStaticOrInstanceMethod_Private_Static_Void_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663971);
			Expression.NativeMethodInfoPtr_ValidateCallInstanceType_Private_Static_Void_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663972);
			Expression.NativeMethodInfoPtr_ValidateArgumentTypes_Private_Static_Void_MethodBase_ExpressionType_byref_ReadOnlyCollection_1_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663973);
			Expression.NativeMethodInfoPtr_GetParametersForValidation_Private_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663974);
			Expression.NativeMethodInfoPtr_ValidateArgumentCount_Private_Static_Void_MethodBase_ExpressionType_Int32_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663975);
			Expression.NativeMethodInfoPtr_ValidateOneArgument_Private_Static_Expression_MethodBase_ExpressionType_Expression_ParameterInfo_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663976);
			Expression.NativeMethodInfoPtr_TryQuote_Private_Static_Boolean_Type_byref_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663977);
			Expression.NativeMethodInfoPtr_FindMethod_Private_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Expression_BindingFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663978);
			Expression.NativeMethodInfoPtr_IsCompatible_Private_Static_Boolean_MethodBase_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663979);
			Expression.NativeMethodInfoPtr_ApplyTypeArgs_Private_Static_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663980);
			Expression.NativeMethodInfoPtr_NewArrayInit_Public_Static_NewArrayExpression_Type_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663981);
			Expression.NativeMethodInfoPtr_NewArrayInit_Public_Static_NewArrayExpression_Type_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663982);
			Expression.NativeMethodInfoPtr_NewArrayBounds_Public_Static_NewArrayExpression_Type_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663983);
			Expression.NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663984);
			Expression.NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663985);
			Expression.NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_IEnumerable_1_Expression_IEnumerable_1_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663986);
			Expression.NativeMethodInfoPtr_ValidateNewArgs_Private_Static_Void_ConstructorInfo_byref_ReadOnlyCollection_1_Expression_byref_ReadOnlyCollection_1_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663987);
			Expression.NativeMethodInfoPtr_ValidateAnonymousTypeMember_Private_Static_Void_byref_MemberInfo_byref_Type_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663988);
			Expression.NativeMethodInfoPtr_ValidateConstructor_Private_Static_Void_ConstructorInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663989);
			Expression.NativeMethodInfoPtr_Parameter_Public_Static_ParameterExpression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663990);
			Expression.NativeMethodInfoPtr_Parameter_Public_Static_ParameterExpression_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663991);
			Expression.NativeMethodInfoPtr_Variable_Public_Static_ParameterExpression_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663992);
			Expression.NativeMethodInfoPtr_Validate_Private_Static_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663993);
			Expression.NativeMethodInfoPtr_TryFinally_Public_Static_TryExpression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663994);
			Expression.NativeMethodInfoPtr_MakeTry_Public_Static_TryExpression_Type_Expression_Expression_Expression_IEnumerable_1_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663995);
			Expression.NativeMethodInfoPtr_ValidateTryAndCatchHaveSameType_Private_Static_Void_Type_Expression_ReadOnlyCollection_1_CatchBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663996);
			Expression.NativeMethodInfoPtr_TypeIs_Public_Static_TypeBinaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663997);
			Expression.NativeMethodInfoPtr_TypeEqual_Public_Static_TypeBinaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663998);
			Expression.NativeMethodInfoPtr_MakeUnary_Public_Static_UnaryExpression_ExpressionType_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100663999);
			Expression.NativeMethodInfoPtr_MakeUnary_Public_Static_UnaryExpression_ExpressionType_Expression_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664000);
			Expression.NativeMethodInfoPtr_GetUserDefinedUnaryOperatorOrThrow_Private_Static_UnaryExpression_ExpressionType_String_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664001);
			Expression.NativeMethodInfoPtr_GetUserDefinedUnaryOperator_Private_Static_UnaryExpression_ExpressionType_String_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664002);
			Expression.NativeMethodInfoPtr_GetMethodBasedUnaryOperator_Private_Static_UnaryExpression_ExpressionType_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664003);
			Expression.NativeMethodInfoPtr_GetUserDefinedCoercionOrThrow_Private_Static_UnaryExpression_ExpressionType_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664004);
			Expression.NativeMethodInfoPtr_GetUserDefinedCoercion_Private_Static_UnaryExpression_ExpressionType_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664005);
			Expression.NativeMethodInfoPtr_GetMethodBasedCoercionOperator_Private_Static_UnaryExpression_ExpressionType_Expression_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664006);
			Expression.NativeMethodInfoPtr_Negate_Public_Static_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664007);
			Expression.NativeMethodInfoPtr_Negate_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664008);
			Expression.NativeMethodInfoPtr_UnaryPlus_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664009);
			Expression.NativeMethodInfoPtr_NegateChecked_Public_Static_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664010);
			Expression.NativeMethodInfoPtr_NegateChecked_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664011);
			Expression.NativeMethodInfoPtr_Not_Public_Static_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664012);
			Expression.NativeMethodInfoPtr_Not_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664013);
			Expression.NativeMethodInfoPtr_IsFalse_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664014);
			Expression.NativeMethodInfoPtr_IsTrue_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664015);
			Expression.NativeMethodInfoPtr_OnesComplement_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664016);
			Expression.NativeMethodInfoPtr_TypeAs_Public_Static_UnaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664017);
			Expression.NativeMethodInfoPtr_Unbox_Public_Static_UnaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664018);
			Expression.NativeMethodInfoPtr_Convert_Public_Static_UnaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664019);
			Expression.NativeMethodInfoPtr_Convert_Public_Static_UnaryExpression_Expression_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664020);
			Expression.NativeMethodInfoPtr_ConvertChecked_Public_Static_UnaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664021);
			Expression.NativeMethodInfoPtr_ConvertChecked_Public_Static_UnaryExpression_Expression_Type_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664022);
			Expression.NativeMethodInfoPtr_ArrayLength_Public_Static_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664023);
			Expression.NativeMethodInfoPtr_Quote_Public_Static_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664024);
			Expression.NativeMethodInfoPtr_Throw_Public_Static_UnaryExpression_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664025);
			Expression.NativeMethodInfoPtr_Increment_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664026);
			Expression.NativeMethodInfoPtr_Decrement_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664027);
			Expression.NativeMethodInfoPtr_PreIncrementAssign_Public_Static_UnaryExpression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664028);
			Expression.NativeMethodInfoPtr_PreIncrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664029);
			Expression.NativeMethodInfoPtr_PreDecrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664030);
			Expression.NativeMethodInfoPtr_PostIncrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664031);
			Expression.NativeMethodInfoPtr_PostDecrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664032);
			Expression.NativeMethodInfoPtr_MakeOpAssignUnary_Private_Static_UnaryExpression_ExpressionType_Expression_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Expression>.NativeClassPtr, 100664033);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00002075 File Offset: 0x00000275
		public Expression(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00029B1C File Offset: 0x00027D1C
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00029B47 File Offset: 0x00027D47
		public unsafe static CacheDict<Type, MethodInfo> s_lambdaDelegateCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Expression.NativeFieldInfoPtr_s_lambdaDelegateCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CacheDict<Type, MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Expression.NativeFieldInfoPtr_s_lambdaDelegateCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00029B5C File Offset: 0x00027D5C
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00029B87 File Offset: 0x00027D87
		public unsafe static CacheDict<Type, Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>> s_lambdaFactories
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Expression.NativeFieldInfoPtr_s_lambdaFactories, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CacheDict<Type, Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Expression.NativeFieldInfoPtr_s_lambdaFactories, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00029B9C File Offset: 0x00027D9C
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00029BC7 File Offset: 0x00027DC7
		public unsafe static ConditionalWeakTable<Expression, Expression.ExtensionInfo> s_legacyCtorSupportTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Expression.NativeFieldInfoPtr_s_legacyCtorSupportTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Expression, Expression.ExtensionInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Expression.NativeFieldInfoPtr_s_legacyCtorSupportTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeFieldInfoPtr_s_lambdaDelegateCache;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeFieldInfoPtr_s_lambdaFactories;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeFieldInfoPtr_s_legacyCtorSupportTable;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_Assign_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedBinaryOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodBasedBinaryOperator_Private_Static_BinaryExpression_ExpressionType_Expression_Expression_MethodInfo_Boolean_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodBasedAssignOperator_Private_Static_BinaryExpression_ExpressionType_Expression_Expression_MethodInfo_LambdaExpression_Boolean_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedBinaryOperatorOrThrow_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedAssignOperatorOrThrow_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_LambdaExpression_Boolean_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedBinaryOperator_Private_Static_MethodInfo_ExpressionType_Type_Type_String_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_IsLiftingConditionalLogicalOperator_Private_Static_Boolean_Type_Type_MethodInfo_ExpressionType_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_ParameterIsAssignable_Internal_Static_Boolean_ParameterInfo_Type_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_ValidateParamswithOperandsOrThrow_Private_Static_Void_Type_Type_ExpressionType_String_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_ValidateOperator_Private_Static_Void_MethodInfo_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_ValidateMethodInfo_Private_Static_Void_MethodInfo_String_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_IsNullComparison_Private_Static_Boolean_Expression_Expression_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_IsNullConstant_Private_Static_Boolean_Expression_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_ValidateUserDefinedConditionalLogicOperator_Private_Static_Void_ExpressionType_Type_Type_MethodInfo_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_VerifyOpTrueFalse_Private_Static_Void_ExpressionType_Type_MethodInfo_String_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_IsValidLiftedConditionalLogicalOperator_Private_Static_Boolean_Type_Type_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_MakeBinary_Public_Static_BinaryExpression_ExpressionType_Expression_Expression_Boolean_MethodInfo_LambdaExpression_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_Equal_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_Equal_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_ReferenceEqual_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_NotEqual_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_NotEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_ReferenceNotEqual_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_GetEqualityComparisonOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_LessThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_LessThanOrEqual_Public_Static_BinaryExpression_Expression_Expression_Boolean_MethodInfo_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_GetComparisonOperator_Private_Static_BinaryExpression_ExpressionType_String_Expression_Expression_Boolean_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_AndAlso_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_AndAlso_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_OrElse_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_OrElse_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_Coalesce_Public_Static_BinaryExpression_Expression_Expression_LambdaExpression_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCoalesceArgTypes_Private_Static_Type_Type_Type_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_AddAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_ValidateOpAssignConversionLambda_Private_Static_Void_LambdaExpression_Expression_MethodInfo_ExpressionType_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_AddAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_AddChecked_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_AddChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_Subtract_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_SubtractAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_SubtractAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_SubtractChecked_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_SubtractChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_Divide_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_Divide_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_DivideAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_Modulo_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_Modulo_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_ModuloAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyAssignChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyChecked_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_MultiplyChecked_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_IsSimpleShift_Private_Static_Boolean_Type_Type_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_GetResultTypeOfShift_Private_Static_Type_Type_Type_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_LeftShift_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_LeftShift_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_LeftShiftAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_RightShift_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_RightShift_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_RightShiftAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_And_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_And_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_AndAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_Or_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_Or_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_OrAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_ExclusiveOr_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_ExclusiveOr_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_ExclusiveOrAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_Power_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_PowerAssign_Public_Static_BinaryExpression_Expression_Expression_MethodInfo_LambdaExpression_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_ArrayIndex_Public_Static_BinaryExpression_Expression_Expression_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_Expression_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Expression_Expression_Expression_Expression_Expression_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_Expression_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_Expression_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_ParameterExpression_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_ParameterExpression_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_IEnumerable_1_ParameterExpression_IEnumerable_1_Expression_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_Block_Public_Static_BlockExpression_Type_IEnumerable_1_ParameterExpression_IEnumerable_1_Expression_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_BlockCore_Private_Static_BlockExpression_Type_ReadOnlyCollection_1_ParameterExpression_ReadOnlyCollection_1_Expression_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_ValidateVariables_Internal_Static_Void_ReadOnlyCollection_1_ParameterExpression_String_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_GetOptimizedBlockExpression_Private_Static_BlockExpression_IReadOnlyList_1_Expression_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_MakeCatchBlock_Public_Static_CatchBlock_Type_ParameterExpression_Expression_Expression_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_Condition_Public_Static_ConditionalExpression_Expression_Expression_Expression_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_Condition_Public_Static_ConditionalExpression_Expression_Expression_Expression_Type_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_IfThen_Public_Static_ConditionalExpression_Expression_Expression_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Object_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_Constant_Public_Static_ConstantExpression_Object_Type_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_Empty_Public_Static_DefaultExpression_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_Default_Public_Static_DefaultExpression_Type_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_New_get_ExpressionType_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_New_get_Type_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_get_CanReduce_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_Reduce_Public_Virtual_New_Expression_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_VisitChildren_FamOrAssem_Virtual_New_Expression_ExpressionVisitor_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_Accept_FamOrAssem_Virtual_New_Expression_ExpressionVisitor_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_ReduceAndCheck_Public_Expression_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_RequiresCanRead_Private_Static_Void_IReadOnlyList_1_Expression_String_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_RequiresCanWrite_Private_Static_Void_Expression_String_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_Break_Public_Static_GotoExpression_LabelTarget_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_Return_Public_Static_GotoExpression_LabelTarget_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_Return_Public_Static_GotoExpression_LabelTarget_Expression_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_Goto_Public_Static_GotoExpression_LabelTarget_Type_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_Goto_Public_Static_GotoExpression_LabelTarget_Expression_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_MakeGoto_Public_Static_GotoExpression_GotoExpressionKind_LabelTarget_Expression_Type_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_ValidateGoto_Private_Static_Void_LabelTarget_byref_Expression_String_String_Type_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_ValidateGotoType_Private_Static_Void_Type_byref_Expression_String_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndex_Public_Static_IndexExpression_Expression_PropertyInfo_IEnumerable_1_Expression_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_ArrayAccess_Public_Static_IndexExpression_Expression_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_ArrayAccess_Public_Static_IndexExpression_Expression_IEnumerable_1_Expression_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_Property_Public_Static_IndexExpression_Expression_PropertyInfo_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_Property_Public_Static_IndexExpression_Expression_PropertyInfo_IEnumerable_1_Expression_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_MakeIndexProperty_Private_Static_IndexExpression_Expression_PropertyInfo_String_ReadOnlyCollection_1_Expression_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_ValidateIndexedProperty_Private_Static_Void_Expression_PropertyInfo_String_byref_ReadOnlyCollection_1_Expression_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAccessor_Private_Static_Void_Expression_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_byref_ReadOnlyCollection_1_Expression_String_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAccessorArgumentTypes_Private_Static_Void_MethodInfo_Il2CppReferenceArray_1_ParameterInfo_byref_ReadOnlyCollection_1_Expression_String_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_Expression_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Internal_Static_InvocationExpression_Expression_Expression_Expression_Expression_Expression_Expression_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Static_InvocationExpression_Expression_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Static_InvocationExpression_Expression_IEnumerable_1_Expression_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_GetInvokeMethod_Internal_Static_MethodInfo_Expression_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_LabelExpression_LabelTarget_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_LabelExpression_LabelTarget_Expression_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_LabelTarget_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_LabelTarget_String_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_LabelTarget_Type_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_Label_Public_Static_LabelTarget_Type_String_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_CreateLambda_Internal_Static_LambdaExpression_Type_Expression_String_Boolean_ReadOnlyCollection_1_ParameterExpression_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_Il2CppReferenceArray_1_ParameterExpression_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_IEnumerable_1_ParameterExpression_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_Boolean_IEnumerable_1_ParameterExpression_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_Lambda_Public_Static_LambdaExpression_Type_Expression_Il2CppReferenceArray_1_ParameterExpression_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_Lambda_Public_Static_LambdaExpression_Type_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_ValidateLambdaArgs_Private_Static_Void_Type_byref_Expression_ReadOnlyCollection_1_ParameterExpression_String_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_ValidateTryGetFuncActionArgs_Private_Static_TryGetFuncActionArgsResult_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_GetFuncType_Public_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_GetActionType_Public_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_Loop_Public_Static_LoopExpression_Expression_LabelTarget_LabelTarget_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_Field_Public_Static_MemberExpression_Expression_FieldInfo_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_Field_Public_Static_MemberExpression_Expression_String_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_Property_Public_Static_MemberExpression_Expression_String_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_Property_Public_Static_MemberExpression_Expression_PropertyInfo_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_GetProperty_Private_Static_PropertyInfo_MethodInfo_String_Int32_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr_CheckMethod_Private_Static_Boolean_MethodInfo_MethodInfo_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_MakeMemberAccess_Public_Static_MemberExpression_Expression_MemberInfo_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_Call_Internal_Static_MethodCallExpression_MethodInfo_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_Expression_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Expression_Expression_Expression_Expression_Expression_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_MethodInfo_IEnumerable_1_Expression_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_Call_Internal_Static_MethodCallExpression_Expression_MethodInfo_Expression_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Expression_Expression_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_Expression_Expression_Expression_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_String_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_Call_Public_Static_MethodCallExpression_Expression_MethodInfo_IEnumerable_1_Expression_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_ValidateMethodAndGetParameters_Private_Static_Il2CppReferenceArray_1_ParameterInfo_Expression_MethodInfo_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_ValidateStaticOrInstanceMethod_Private_Static_Void_Expression_MethodInfo_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCallInstanceType_Private_Static_Void_Type_MethodInfo_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_ValidateArgumentTypes_Private_Static_Void_MethodBase_ExpressionType_byref_ReadOnlyCollection_1_Expression_String_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_GetParametersForValidation_Private_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_ExpressionType_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_ValidateArgumentCount_Private_Static_Void_MethodBase_ExpressionType_Int32_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_ValidateOneArgument_Private_Static_Expression_MethodBase_ExpressionType_Expression_ParameterInfo_String_String_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_TryQuote_Private_Static_Boolean_Type_byref_Expression_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_FindMethod_Private_Static_MethodInfo_Type_String_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Expression_BindingFlags_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_IsCompatible_Private_Static_Boolean_MethodBase_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTypeArgs_Private_Static_MethodInfo_MethodInfo_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_NewArrayInit_Public_Static_NewArrayExpression_Type_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_NewArrayInit_Public_Static_NewArrayExpression_Type_IEnumerable_1_Expression_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_NewArrayBounds_Public_Static_NewArrayExpression_Type_IEnumerable_1_Expression_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_IEnumerable_1_Expression_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_New_Public_Static_NewExpression_ConstructorInfo_IEnumerable_1_Expression_IEnumerable_1_MemberInfo_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_ValidateNewArgs_Private_Static_Void_ConstructorInfo_byref_ReadOnlyCollection_1_Expression_byref_ReadOnlyCollection_1_MemberInfo_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAnonymousTypeMember_Private_Static_Void_byref_MemberInfo_byref_Type_String_Int32_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_ValidateConstructor_Private_Static_Void_ConstructorInfo_String_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_Parameter_Public_Static_ParameterExpression_Type_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_Parameter_Public_Static_ParameterExpression_Type_String_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_Variable_Public_Static_ParameterExpression_Type_String_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Private_Static_Void_Type_Boolean_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_TryFinally_Public_Static_TryExpression_Expression_Expression_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_MakeTry_Public_Static_TryExpression_Type_Expression_Expression_Expression_IEnumerable_1_CatchBlock_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_ValidateTryAndCatchHaveSameType_Private_Static_Void_Type_Expression_ReadOnlyCollection_1_CatchBlock_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_TypeIs_Public_Static_TypeBinaryExpression_Expression_Type_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_TypeEqual_Public_Static_TypeBinaryExpression_Expression_Type_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_MakeUnary_Public_Static_UnaryExpression_ExpressionType_Expression_Type_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_MakeUnary_Public_Static_UnaryExpression_ExpressionType_Expression_Type_MethodInfo_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedUnaryOperatorOrThrow_Private_Static_UnaryExpression_ExpressionType_String_Expression_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedUnaryOperator_Private_Static_UnaryExpression_ExpressionType_String_Expression_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodBasedUnaryOperator_Private_Static_UnaryExpression_ExpressionType_Expression_MethodInfo_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedCoercionOrThrow_Private_Static_UnaryExpression_ExpressionType_Expression_Type_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_GetUserDefinedCoercion_Private_Static_UnaryExpression_ExpressionType_Expression_Type_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodBasedCoercionOperator_Private_Static_UnaryExpression_ExpressionType_Expression_Type_MethodInfo_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_Negate_Public_Static_UnaryExpression_Expression_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_Negate_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_UnaryPlus_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_NegateChecked_Public_Static_UnaryExpression_Expression_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_NegateChecked_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_Not_Public_Static_UnaryExpression_Expression_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_Not_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_IsFalse_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_IsTrue_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_OnesComplement_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_TypeAs_Public_Static_UnaryExpression_Expression_Type_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_Unbox_Public_Static_UnaryExpression_Expression_Type_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Public_Static_UnaryExpression_Expression_Type_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Public_Static_UnaryExpression_Expression_Type_MethodInfo_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_ConvertChecked_Public_Static_UnaryExpression_Expression_Type_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_ConvertChecked_Public_Static_UnaryExpression_Expression_Type_MethodInfo_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_ArrayLength_Public_Static_UnaryExpression_Expression_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_Quote_Public_Static_UnaryExpression_Expression_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Public_Static_UnaryExpression_Expression_Type_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_PreIncrementAssign_Public_Static_UnaryExpression_Expression_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_PreIncrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_PreDecrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_PostIncrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_PostDecrementAssign_Public_Static_UnaryExpression_Expression_MethodInfo_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_MakeOpAssignUnary_Private_Static_UnaryExpression_ExpressionType_Expression_MethodInfo_0;

		// Token: 0x0200009E RID: 158
		public class BinaryExpressionProxy : Object
		{
			// Token: 0x060005E9 RID: 1513 RVA: 0x00029BDC File Offset: 0x00027DDC
			// Note: this type is marked as 'beforefieldinit'.
			static BinaryExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.BinaryExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "BinaryExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.BinaryExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005EA RID: 1514 RVA: 0x00002075 File Offset: 0x00000275
			public BinaryExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x0200009F RID: 159
		public class BlockExpressionProxy : Object
		{
			// Token: 0x060005EB RID: 1515 RVA: 0x00029BFC File Offset: 0x00027DFC
			// Note: this type is marked as 'beforefieldinit'.
			static BlockExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.BlockExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "BlockExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.BlockExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005EC RID: 1516 RVA: 0x00002075 File Offset: 0x00000275
			public BlockExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A0 RID: 160
		public class CatchBlockProxy : Object
		{
			// Token: 0x060005ED RID: 1517 RVA: 0x00029C1C File Offset: 0x00027E1C
			// Note: this type is marked as 'beforefieldinit'.
			static CatchBlockProxy()
			{
				Il2CppClassPointerStore<Expression.CatchBlockProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "CatchBlockProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.CatchBlockProxy>.NativeClassPtr);
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x00002075 File Offset: 0x00000275
			public CatchBlockProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A1 RID: 161
		public class ConditionalExpressionProxy : Object
		{
			// Token: 0x060005EF RID: 1519 RVA: 0x00029C3C File Offset: 0x00027E3C
			// Note: this type is marked as 'beforefieldinit'.
			static ConditionalExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.ConditionalExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "ConditionalExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.ConditionalExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005F0 RID: 1520 RVA: 0x00002075 File Offset: 0x00000275
			public ConditionalExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A2 RID: 162
		public class ConstantExpressionProxy : Object
		{
			// Token: 0x060005F1 RID: 1521 RVA: 0x00029C5C File Offset: 0x00027E5C
			// Note: this type is marked as 'beforefieldinit'.
			static ConstantExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.ConstantExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "ConstantExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.ConstantExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005F2 RID: 1522 RVA: 0x00002075 File Offset: 0x00000275
			public ConstantExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A3 RID: 163
		public class DebugInfoExpressionProxy : Object
		{
			// Token: 0x060005F3 RID: 1523 RVA: 0x00029C7C File Offset: 0x00027E7C
			// Note: this type is marked as 'beforefieldinit'.
			static DebugInfoExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.DebugInfoExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "DebugInfoExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.DebugInfoExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005F4 RID: 1524 RVA: 0x00002075 File Offset: 0x00000275
			public DebugInfoExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A4 RID: 164
		public class DefaultExpressionProxy : Object
		{
			// Token: 0x060005F5 RID: 1525 RVA: 0x00029C9C File Offset: 0x00027E9C
			// Note: this type is marked as 'beforefieldinit'.
			static DefaultExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.DefaultExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "DefaultExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.DefaultExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005F6 RID: 1526 RVA: 0x00002075 File Offset: 0x00000275
			public DefaultExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A5 RID: 165
		public class GotoExpressionProxy : Object
		{
			// Token: 0x060005F7 RID: 1527 RVA: 0x00029CBC File Offset: 0x00027EBC
			// Note: this type is marked as 'beforefieldinit'.
			static GotoExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.GotoExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "GotoExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.GotoExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005F8 RID: 1528 RVA: 0x00002075 File Offset: 0x00000275
			public GotoExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A6 RID: 166
		public class IndexExpressionProxy : Object
		{
			// Token: 0x060005F9 RID: 1529 RVA: 0x00029CDC File Offset: 0x00027EDC
			// Note: this type is marked as 'beforefieldinit'.
			static IndexExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.IndexExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "IndexExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.IndexExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005FA RID: 1530 RVA: 0x00002075 File Offset: 0x00000275
			public IndexExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A7 RID: 167
		public class InvocationExpressionProxy : Object
		{
			// Token: 0x060005FB RID: 1531 RVA: 0x00029CFC File Offset: 0x00027EFC
			// Note: this type is marked as 'beforefieldinit'.
			static InvocationExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.InvocationExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "InvocationExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.InvocationExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005FC RID: 1532 RVA: 0x00002075 File Offset: 0x00000275
			public InvocationExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A8 RID: 168
		public class LabelExpressionProxy : Object
		{
			// Token: 0x060005FD RID: 1533 RVA: 0x00029D1C File Offset: 0x00027F1C
			// Note: this type is marked as 'beforefieldinit'.
			static LabelExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.LabelExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "LabelExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.LabelExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x060005FE RID: 1534 RVA: 0x00002075 File Offset: 0x00000275
			public LabelExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000A9 RID: 169
		public class LambdaExpressionProxy : Object
		{
			// Token: 0x060005FF RID: 1535 RVA: 0x00029D3C File Offset: 0x00027F3C
			// Note: this type is marked as 'beforefieldinit'.
			static LambdaExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.LambdaExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "LambdaExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.LambdaExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000600 RID: 1536 RVA: 0x00002075 File Offset: 0x00000275
			public LambdaExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000AA RID: 170
		public class ListInitExpressionProxy : Object
		{
			// Token: 0x06000601 RID: 1537 RVA: 0x00029D5C File Offset: 0x00027F5C
			// Note: this type is marked as 'beforefieldinit'.
			static ListInitExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.ListInitExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "ListInitExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.ListInitExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000602 RID: 1538 RVA: 0x00002075 File Offset: 0x00000275
			public ListInitExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000AB RID: 171
		public class LoopExpressionProxy : Object
		{
			// Token: 0x06000603 RID: 1539 RVA: 0x00029D7C File Offset: 0x00027F7C
			// Note: this type is marked as 'beforefieldinit'.
			static LoopExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.LoopExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "LoopExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.LoopExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000604 RID: 1540 RVA: 0x00002075 File Offset: 0x00000275
			public LoopExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000AC RID: 172
		public class MemberExpressionProxy : Object
		{
			// Token: 0x06000605 RID: 1541 RVA: 0x00029D9C File Offset: 0x00027F9C
			// Note: this type is marked as 'beforefieldinit'.
			static MemberExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.MemberExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "MemberExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.MemberExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000606 RID: 1542 RVA: 0x00002075 File Offset: 0x00000275
			public MemberExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000AD RID: 173
		public class MemberInitExpressionProxy : Object
		{
			// Token: 0x06000607 RID: 1543 RVA: 0x00029DBC File Offset: 0x00027FBC
			// Note: this type is marked as 'beforefieldinit'.
			static MemberInitExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.MemberInitExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "MemberInitExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.MemberInitExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000608 RID: 1544 RVA: 0x00002075 File Offset: 0x00000275
			public MemberInitExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000AE RID: 174
		public class MethodCallExpressionProxy : Object
		{
			// Token: 0x06000609 RID: 1545 RVA: 0x00029DDC File Offset: 0x00027FDC
			// Note: this type is marked as 'beforefieldinit'.
			static MethodCallExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.MethodCallExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "MethodCallExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.MethodCallExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x0600060A RID: 1546 RVA: 0x00002075 File Offset: 0x00000275
			public MethodCallExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000AF RID: 175
		public class NewArrayExpressionProxy : Object
		{
			// Token: 0x0600060B RID: 1547 RVA: 0x00029DFC File Offset: 0x00027FFC
			// Note: this type is marked as 'beforefieldinit'.
			static NewArrayExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.NewArrayExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "NewArrayExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.NewArrayExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x0600060C RID: 1548 RVA: 0x00002075 File Offset: 0x00000275
			public NewArrayExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B0 RID: 176
		public class NewExpressionProxy : Object
		{
			// Token: 0x0600060D RID: 1549 RVA: 0x00029E1C File Offset: 0x0002801C
			// Note: this type is marked as 'beforefieldinit'.
			static NewExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.NewExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "NewExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.NewExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x0600060E RID: 1550 RVA: 0x00002075 File Offset: 0x00000275
			public NewExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B1 RID: 177
		public class ParameterExpressionProxy : Object
		{
			// Token: 0x0600060F RID: 1551 RVA: 0x00029E3C File Offset: 0x0002803C
			// Note: this type is marked as 'beforefieldinit'.
			static ParameterExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.ParameterExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "ParameterExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.ParameterExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000610 RID: 1552 RVA: 0x00002075 File Offset: 0x00000275
			public ParameterExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B2 RID: 178
		public class RuntimeVariablesExpressionProxy : Object
		{
			// Token: 0x06000611 RID: 1553 RVA: 0x00029E5C File Offset: 0x0002805C
			// Note: this type is marked as 'beforefieldinit'.
			static RuntimeVariablesExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.RuntimeVariablesExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "RuntimeVariablesExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.RuntimeVariablesExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000612 RID: 1554 RVA: 0x00002075 File Offset: 0x00000275
			public RuntimeVariablesExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B3 RID: 179
		public class SwitchCaseProxy : Object
		{
			// Token: 0x06000613 RID: 1555 RVA: 0x00029E7C File Offset: 0x0002807C
			// Note: this type is marked as 'beforefieldinit'.
			static SwitchCaseProxy()
			{
				Il2CppClassPointerStore<Expression.SwitchCaseProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "SwitchCaseProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.SwitchCaseProxy>.NativeClassPtr);
			}

			// Token: 0x06000614 RID: 1556 RVA: 0x00002075 File Offset: 0x00000275
			public SwitchCaseProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B4 RID: 180
		public class SwitchExpressionProxy : Object
		{
			// Token: 0x06000615 RID: 1557 RVA: 0x00029E9C File Offset: 0x0002809C
			// Note: this type is marked as 'beforefieldinit'.
			static SwitchExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.SwitchExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "SwitchExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.SwitchExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000616 RID: 1558 RVA: 0x00002075 File Offset: 0x00000275
			public SwitchExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B5 RID: 181
		public class TryExpressionProxy : Object
		{
			// Token: 0x06000617 RID: 1559 RVA: 0x00029EBC File Offset: 0x000280BC
			// Note: this type is marked as 'beforefieldinit'.
			static TryExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.TryExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "TryExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.TryExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x06000618 RID: 1560 RVA: 0x00002075 File Offset: 0x00000275
			public TryExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B6 RID: 182
		public class TypeBinaryExpressionProxy : Object
		{
			// Token: 0x06000619 RID: 1561 RVA: 0x00029EDC File Offset: 0x000280DC
			// Note: this type is marked as 'beforefieldinit'.
			static TypeBinaryExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.TypeBinaryExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "TypeBinaryExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.TypeBinaryExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x0600061A RID: 1562 RVA: 0x00002075 File Offset: 0x00000275
			public TypeBinaryExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B7 RID: 183
		public class UnaryExpressionProxy : Object
		{
			// Token: 0x0600061B RID: 1563 RVA: 0x00029EFC File Offset: 0x000280FC
			// Note: this type is marked as 'beforefieldinit'.
			static UnaryExpressionProxy()
			{
				Il2CppClassPointerStore<Expression.UnaryExpressionProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "UnaryExpressionProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.UnaryExpressionProxy>.NativeClassPtr);
			}

			// Token: 0x0600061C RID: 1564 RVA: 0x00002075 File Offset: 0x00000275
			public UnaryExpressionProxy(IntPtr pointer)
				: base(pointer)
			{
			}
		}

		// Token: 0x020000B8 RID: 184
		public class ExtensionInfo : Object
		{
			// Token: 0x0600061D RID: 1565 RVA: 0x00029F1C File Offset: 0x0002811C
			// Note: this type is marked as 'beforefieldinit'.
			static ExtensionInfo()
			{
				Il2CppClassPointerStore<Expression.ExtensionInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Expression>.NativeClassPtr, "ExtensionInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Expression.ExtensionInfo>.NativeClassPtr);
				Expression.ExtensionInfo.NativeFieldInfoPtr_NodeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression.ExtensionInfo>.NativeClassPtr, "NodeType");
				Expression.ExtensionInfo.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Expression.ExtensionInfo>.NativeClassPtr, "Type");
			}

			// Token: 0x0600061E RID: 1566 RVA: 0x00002075 File Offset: 0x00000275
			public ExtensionInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x0600061F RID: 1567 RVA: 0x00029F70 File Offset: 0x00028170
			// (set) Token: 0x06000620 RID: 1568 RVA: 0x00029F98 File Offset: 0x00028198
			public unsafe ExpressionType NodeType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.ExtensionInfo.NativeFieldInfoPtr_NodeType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.ExtensionInfo.NativeFieldInfoPtr_NodeType)) = value;
				}
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x06000621 RID: 1569 RVA: 0x00029FBC File Offset: 0x000281BC
			// (set) Token: 0x06000622 RID: 1570 RVA: 0x00029FF0 File Offset: 0x000281F0
			public unsafe Type Type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.ExtensionInfo.NativeFieldInfoPtr_Type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Expression.ExtensionInfo.NativeFieldInfoPtr_Type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400043A RID: 1082
			private static readonly IntPtr NativeFieldInfoPtr_NodeType;

			// Token: 0x0400043B RID: 1083
			private static readonly IntPtr NativeFieldInfoPtr_Type;
		}

		// Token: 0x020000B9 RID: 185
		public enum TryGetFuncActionArgsResult
		{
			// Token: 0x0400043D RID: 1085
			Valid,
			// Token: 0x0400043E RID: 1086
			ArgumentNull,
			// Token: 0x0400043F RID: 1087
			ByRef,
			// Token: 0x04000440 RID: 1088
			PointerOrVoid
		}

		// Token: 0x020000BA RID: 186
		private sealed class MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_Il2CppReferenceArray_1_ParameterExpression_0<TDelegate>
		{
			// Token: 0x04000441 RID: 1089
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_Il2CppReferenceArray_1_ParameterExpression_0, Il2CppClassPointerStore<Expression>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDelegate>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BB RID: 187
		private sealed class MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_IEnumerable_1_ParameterExpression_0<TDelegate>
		{
			// Token: 0x04000442 RID: 1090
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_IEnumerable_1_ParameterExpression_0, Il2CppClassPointerStore<Expression>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDelegate>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BC RID: 188
		private sealed class MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_Boolean_IEnumerable_1_ParameterExpression_0<TDelegate>
		{
			// Token: 0x04000443 RID: 1091
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_Boolean_IEnumerable_1_ParameterExpression_0, Il2CppClassPointerStore<Expression>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDelegate>.NativeClassPtr)) }))));
		}

		// Token: 0x020000BD RID: 189
		private sealed class MethodInfoStoreGeneric_Lambda_Public_Static_Expression_1_TDelegate_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0<TDelegate>
		{
			// Token: 0x04000444 RID: 1092
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Expression.NativeMethodInfoPtr_Lambda_Public_Static_Expression_1_TDelegate_Expression_String_Boolean_IEnumerable_1_ParameterExpression_0, Il2CppClassPointerStore<Expression>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TDelegate>.NativeClassPtr)) }))));
		}
	}
}
