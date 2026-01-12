using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000357 RID: 855
	public static class ExpressionUtils : Object
	{
		// Token: 0x06001C2B RID: 7211 RVA: 0x0009DC70 File Offset: 0x0009BE70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 874938, RefRangeEnd = 874941, XrefRangeStart = 874920, XrefRangeEnd = 874938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlyCollection<ParameterExpression> ReturnReadOnly(IParameterProvider provider, ref Object collection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_ParameterExpression_IParameterProvider_byref_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			collection = ((intPtr4 == 0) ? null : new Object(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr5) : null;
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x0009DD08 File Offset: 0x0009BF08
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 874944, RefRangeEnd = 874955, XrefRangeStart = 874941, XrefRangeEnd = 874944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlyCollection<T> ReturnReadOnly<T>(ref IReadOnlyList<T> collection)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.MethodInfoStoreGeneric_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_T_byref_IReadOnlyList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				collection = ((intPtr4 == 0) ? null : new IReadOnlyList(intPtr4));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<T>>(intPtr5) : null;
			}
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x0009DD88 File Offset: 0x0009BF88
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 874973, RefRangeEnd = 874985, XrefRangeStart = 874955, XrefRangeEnd = 874973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlyCollection<Expression> ReturnReadOnly(IArgumentProvider provider, ref Object collection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_Expression_IArgumentProvider_byref_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			collection = ((intPtr4 == 0) ? null : new Object(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<Expression>>(intPtr5) : null;
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x0009DE20 File Offset: 0x0009C020
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 874992, RefRangeEnd = 875020, XrefRangeStart = 874985, XrefRangeEnd = 874992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T ReturnObject<T>(Object collectionOrT) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collectionOrT);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.MethodInfoStoreGeneric_ReturnObject_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0009DE78 File Offset: 0x0009C078
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 875057, RefRangeEnd = 875063, XrefRangeStart = 875020, XrefRangeEnd = 875057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_ValidateArgumentTypes_Public_Static_Void_MethodBase_ExpressionType_byref_ReadOnlyCollection_1_Expression_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			arguments = ((intPtr4 == 0) ? null : new ReadOnlyCollection(intPtr4));
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x0009DF28 File Offset: 0x0009C128
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 875065, RefRangeEnd = 875090, XrefRangeStart = 875063, XrefRangeEnd = 875065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_ValidateArgumentCount_Public_Static_Void_MethodBase_ExpressionType_Int32_Il2CppReferenceArray_1_ParameterInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x0009DFB0 File Offset: 0x0009C1B0
		[CallerCount(53)]
		[CachedScanResults(RefRangeStart = 875100, RefRangeEnd = 875153, XrefRangeStart = 875090, XrefRangeEnd = 875100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arguments, ParameterInfo pi, string methodParamName, string argumentParamName, int index = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeKind;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pi);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodParamName);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(argumentParamName);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_ValidateOneArgument_Public_Static_Expression_MethodBase_ExpressionType_Expression_ParameterInfo_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x0009E094 File Offset: 0x0009C294
		[CallerCount(149)]
		[CachedScanResults(RefRangeStart = 875154, RefRangeEnd = 875303, XrefRangeStart = 875153, XrefRangeEnd = 875154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresCanRead(Expression expression, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_RequiresCanRead_Public_Static_Void_Expression_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x0009E0F8 File Offset: 0x0009C2F8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 875315, RefRangeEnd = 875325, XrefRangeStart = 875303, XrefRangeEnd = 875315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresCanRead(Expression expression, string paramName, int idx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_RequiresCanRead_Public_Static_Void_Expression_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x0009E170 File Offset: 0x0009C370
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 875346, RefRangeEnd = 875355, XrefRangeStart = 875325, XrefRangeEnd = 875346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_TryQuote_Public_Static_Boolean_Type_byref_Expression_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			argument = ((intPtr4 == 0) ? null : new Expression(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0009E200 File Offset: 0x0009C400
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 875362, RefRangeEnd = 875372, XrefRangeStart = 875355, XrefRangeEnd = 875362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_GetParametersForValidation_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterInfo>>(intPtr3) : null;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x0009E274 File Offset: 0x0009C474
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 875379, RefRangeEnd = 875385, XrefRangeStart = 875372, XrefRangeEnd = 875379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameElements<T>(ref IEnumerable<T> replacement, IReadOnlyList<T> current) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(replacement);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(current);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.MethodInfoStoreGeneric_SameElements_Internal_Static_Boolean_byref_IEnumerable_1_T_IReadOnlyList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			replacement = ((intPtr4 == 0) ? null : new IEnumerable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0009E304 File Offset: 0x0009C504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875385, XrefRangeEnd = 875408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameElementsInCollection<T>(ICollection<T> replacement, IReadOnlyList<T> current) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(replacement);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(current);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.MethodInfoStoreGeneric_SameElementsInCollection_Private_Static_Boolean_ICollection_1_T_IReadOnlyList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x0009E374 File Offset: 0x0009C574
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 875411, RefRangeEnd = 875412, XrefRangeStart = 875408, XrefRangeEnd = 875411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateArgumentCount(this LambdaExpression lambda)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lambda);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionUtils.NativeMethodInfoPtr_ValidateArgumentCount_Public_Static_Void_LambdaExpression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x0009E3C0 File Offset: 0x0009C5C0
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionUtils()
		{
			Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "ExpressionUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr);
			ExpressionUtils.NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_ParameterExpression_IParameterProvider_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666763);
			ExpressionUtils.NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_T_byref_IReadOnlyList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666764);
			ExpressionUtils.NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_Expression_IArgumentProvider_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666765);
			ExpressionUtils.NativeMethodInfoPtr_ReturnObject_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666766);
			ExpressionUtils.NativeMethodInfoPtr_ValidateArgumentTypes_Public_Static_Void_MethodBase_ExpressionType_byref_ReadOnlyCollection_1_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666767);
			ExpressionUtils.NativeMethodInfoPtr_ValidateArgumentCount_Public_Static_Void_MethodBase_ExpressionType_Int32_Il2CppReferenceArray_1_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666768);
			ExpressionUtils.NativeMethodInfoPtr_ValidateOneArgument_Public_Static_Expression_MethodBase_ExpressionType_Expression_ParameterInfo_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666769);
			ExpressionUtils.NativeMethodInfoPtr_RequiresCanRead_Public_Static_Void_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666770);
			ExpressionUtils.NativeMethodInfoPtr_RequiresCanRead_Public_Static_Void_Expression_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666771);
			ExpressionUtils.NativeMethodInfoPtr_TryQuote_Public_Static_Boolean_Type_byref_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666772);
			ExpressionUtils.NativeMethodInfoPtr_GetParametersForValidation_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666773);
			ExpressionUtils.NativeMethodInfoPtr_SameElements_Internal_Static_Boolean_byref_IEnumerable_1_T_IReadOnlyList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666774);
			ExpressionUtils.NativeMethodInfoPtr_SameElementsInCollection_Private_Static_Boolean_ICollection_1_T_IReadOnlyList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666775);
			ExpressionUtils.NativeMethodInfoPtr_ValidateArgumentCount_Public_Static_Void_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr, 100666776);
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x00002075 File Offset: 0x00000275
		public ExpressionUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012F9 RID: 4857
		private static readonly IntPtr NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_ParameterExpression_IParameterProvider_byref_Object_0;

		// Token: 0x040012FA RID: 4858
		private static readonly IntPtr NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_T_byref_IReadOnlyList_1_T_0;

		// Token: 0x040012FB RID: 4859
		private static readonly IntPtr NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_Expression_IArgumentProvider_byref_Object_0;

		// Token: 0x040012FC RID: 4860
		private static readonly IntPtr NativeMethodInfoPtr_ReturnObject_Public_Static_T_Object_0;

		// Token: 0x040012FD RID: 4861
		private static readonly IntPtr NativeMethodInfoPtr_ValidateArgumentTypes_Public_Static_Void_MethodBase_ExpressionType_byref_ReadOnlyCollection_1_Expression_String_0;

		// Token: 0x040012FE RID: 4862
		private static readonly IntPtr NativeMethodInfoPtr_ValidateArgumentCount_Public_Static_Void_MethodBase_ExpressionType_Int32_Il2CppReferenceArray_1_ParameterInfo_0;

		// Token: 0x040012FF RID: 4863
		private static readonly IntPtr NativeMethodInfoPtr_ValidateOneArgument_Public_Static_Expression_MethodBase_ExpressionType_Expression_ParameterInfo_String_String_Int32_0;

		// Token: 0x04001300 RID: 4864
		private static readonly IntPtr NativeMethodInfoPtr_RequiresCanRead_Public_Static_Void_Expression_String_0;

		// Token: 0x04001301 RID: 4865
		private static readonly IntPtr NativeMethodInfoPtr_RequiresCanRead_Public_Static_Void_Expression_String_Int32_0;

		// Token: 0x04001302 RID: 4866
		private static readonly IntPtr NativeMethodInfoPtr_TryQuote_Public_Static_Boolean_Type_byref_Expression_0;

		// Token: 0x04001303 RID: 4867
		private static readonly IntPtr NativeMethodInfoPtr_GetParametersForValidation_Internal_Static_Il2CppReferenceArray_1_ParameterInfo_MethodBase_ExpressionType_0;

		// Token: 0x04001304 RID: 4868
		private static readonly IntPtr NativeMethodInfoPtr_SameElements_Internal_Static_Boolean_byref_IEnumerable_1_T_IReadOnlyList_1_T_0;

		// Token: 0x04001305 RID: 4869
		private static readonly IntPtr NativeMethodInfoPtr_SameElementsInCollection_Private_Static_Boolean_ICollection_1_T_IReadOnlyList_1_T_0;

		// Token: 0x04001306 RID: 4870
		private static readonly IntPtr NativeMethodInfoPtr_ValidateArgumentCount_Public_Static_Void_LambdaExpression_0;

		// Token: 0x02000358 RID: 856
		private sealed class MethodInfoStoreGeneric_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_T_byref_IReadOnlyList_1_T_0<T>
		{
			// Token: 0x04001307 RID: 4871
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionUtils.NativeMethodInfoPtr_ReturnReadOnly_Public_Static_ReadOnlyCollection_1_T_byref_IReadOnlyList_1_T_0, Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000359 RID: 857
		private sealed class MethodInfoStoreGeneric_ReturnObject_Public_Static_T_Object_0<T>
		{
			// Token: 0x04001308 RID: 4872
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionUtils.NativeMethodInfoPtr_ReturnObject_Public_Static_T_Object_0, Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200035A RID: 858
		private sealed class MethodInfoStoreGeneric_SameElements_Internal_Static_Boolean_byref_IEnumerable_1_T_IReadOnlyList_1_T_0<T>
		{
			// Token: 0x04001309 RID: 4873
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionUtils.NativeMethodInfoPtr_SameElements_Internal_Static_Boolean_byref_IEnumerable_1_T_IReadOnlyList_1_T_0, Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200035B RID: 859
		private sealed class MethodInfoStoreGeneric_SameElementsInCollection_Private_Static_Boolean_ICollection_1_T_IReadOnlyList_1_T_0<T>
		{
			// Token: 0x0400130A RID: 4874
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ExpressionUtils.NativeMethodInfoPtr_SameElementsInCollection_Private_Static_Boolean_ICollection_1_T_IReadOnlyList_1_T_0, Il2CppClassPointerStore<ExpressionUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
