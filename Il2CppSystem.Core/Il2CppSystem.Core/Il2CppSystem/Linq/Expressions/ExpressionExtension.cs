using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000E1 RID: 225
	public static class ExpressionExtension : Object
	{
		// Token: 0x06000781 RID: 1921 RVA: 0x00031730 File Offset: 0x0002F930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857093, XrefRangeEnd = 857094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Il2CppReferenceArray<Expression> arguments = null)
		{
			if (arguments == null)
			{
				arguments = new Il2CppReferenceArray<Expression>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000317D4 File Offset: 0x0002F9D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 857142, RefRangeEnd = 857144, XrefRangeStart = 857094, XrefRangeEnd = 857142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, IEnumerable<Expression> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_IEnumerable_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00031864 File Offset: 0x0002FA64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 857187, RefRangeEnd = 857188, XrefRangeStart = 857144, XrefRangeEnd = 857187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000318F4 File Offset: 0x0002FAF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 857239, RefRangeEnd = 857240, XrefRangeStart = 857188, XrefRangeEnd = 857239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0003199C File Offset: 0x0002FB9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 857299, RefRangeEnd = 857300, XrefRangeStart = 857240, XrefRangeEnd = 857299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00031A5C File Offset: 0x0002FC5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 857367, RefRangeEnd = 857368, XrefRangeStart = 857300, XrefRangeEnd = 857367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2, Expression arg3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_Expression_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicExpression>(intPtr3) : null;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00031B34 File Offset: 0x0002FD34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 857383, RefRangeEnd = 857388, XrefRangeStart = 857368, XrefRangeEnd = 857383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetValidMethodForDynamic(Type delegateType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_GetValidMethodForDynamic_Private_Static_MethodInfo_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00031B94 File Offset: 0x0002FD94
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 857404, RefRangeEnd = 857414, XrefRangeStart = 857388, XrefRangeEnd = 857404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateDynamicArgument(Expression arg, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_ValidateDynamicArgument_Private_Static_Void_Expression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00031BF8 File Offset: 0x0002FDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 857414, XrefRangeEnd = 857430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateDynamicArgument(Expression arg, string paramName, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionExtension.NativeMethodInfoPtr_ValidateDynamicArgument_Private_Static_Void_Expression_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00031C6D File Offset: 0x0002FE6D
		public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, params Expression[] arguments)
		{
			return ExpressionExtension.MakeDynamic(delegateType, binder, new Il2CppReferenceArray<Expression>(arguments));
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00031C88 File Offset: 0x0002FE88
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionExtension()
		{
			Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ExpressionExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr);
			ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664204);
			ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_IEnumerable_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664205);
			ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664206);
			ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664207);
			ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664208);
			ExpressionExtension.NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_Expression_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664209);
			ExpressionExtension.NativeMethodInfoPtr_GetValidMethodForDynamic_Private_Static_MethodInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664210);
			ExpressionExtension.NativeMethodInfoPtr_ValidateDynamicArgument_Private_Static_Void_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664211);
			ExpressionExtension.NativeMethodInfoPtr_ValidateDynamicArgument_Private_Static_Void_Expression_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionExtension>.NativeClassPtr, 100664212);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00002075 File Offset: 0x00000275
		public ExpressionExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_IEnumerable_1_Expression_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_Expression_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_MakeDynamic_Public_Static_DynamicExpression_Type_CallSiteBinder_Expression_Expression_Expression_Expression_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_GetValidMethodForDynamic_Private_Static_MethodInfo_Type_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_ValidateDynamicArgument_Private_Static_Void_Expression_String_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_ValidateDynamicArgument_Private_Static_Void_Expression_String_Int32_0;
	}
}
