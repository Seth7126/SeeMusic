using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x02000005 RID: 5
	public static class BinderHelper : Object
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002998 File Offset: 0x00000B98
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 959817, RefRangeEnd = 959827, XrefRangeStart = 959645, XrefRangeEnd = 959817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicMetaObject Bind(ICSharpBinder action, RuntimeBinder binder, Il2CppReferenceArray<DynamicMetaObject> args, IEnumerable<CSharpArgumentInfo> arginfos, DynamicMetaObject onBindingError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(binder));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arginfos);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onBindingError);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_Bind_Internal_Static_DynamicMetaObject_ICSharpBinder_RuntimeBinder_Il2CppReferenceArray_1_DynamicMetaObject_IEnumerable_1_CSharpArgumentInfo_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002A5C File Offset: 0x00000C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959827, XrefRangeEnd = 959828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateBindArgument(DynamicMetaObject argument, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(argument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_ValidateBindArgument_Public_Static_Void_DynamicMetaObject_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 959836, RefRangeEnd = 959841, XrefRangeStart = 959828, XrefRangeEnd = 959836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateBindArgument(Il2CppReferenceArray<DynamicMetaObject> arguments, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_ValidateBindArgument_Public_Static_Void_Il2CppReferenceArray_1_DynamicMetaObject_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002B24 File Offset: 0x00000D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959841, XrefRangeEnd = 959844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTypeOfStaticCall(int parameterIndex, ICSharpInvokeOrInvokeMemberBinder callPayload)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref parameterIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_IsTypeOfStaticCall_Private_Static_Boolean_Int32_ICSharpInvokeOrInvokeMemberBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002B90 File Offset: 0x00000D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959844, XrefRangeEnd = 959845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsComObject(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_IsComObject_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002BE8 File Offset: 0x00000DE8
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTransparentProxy(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_IsTransparentProxy_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002C40 File Offset: 0x00000E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959845, XrefRangeEnd = 959850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDynamicallyTypedRuntimeProxy(DynamicMetaObject argument, CSharpArgumentInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(argument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_IsDynamicallyTypedRuntimeProxy_Private_Static_Boolean_DynamicMetaObject_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002CB0 File Offset: 0x00000EB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 959865, RefRangeEnd = 959866, XrefRangeStart = 959850, XrefRangeEnd = 959865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BindingRestrictions DeduceArgumentRestriction(int parameterIndex, ICSharpInvokeOrInvokeMemberBinder callPayload, DynamicMetaObject argument, CSharpArgumentInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref parameterIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callPayload);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argument);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_DeduceArgumentRestriction_Private_Static_BindingRestrictions_Int32_ICSharpInvokeOrInvokeMemberBinder_DynamicMetaObject_CSharpArgumentInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002D54 File Offset: 0x00000F54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 959887, RefRangeEnd = 959889, XrefRangeStart = 959866, XrefRangeEnd = 959887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression ConvertResult(Expression binding, ICSharpBinder action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binding);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_ConvertResult_Private_Static_Expression_Expression_ICSharpBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002DCC File Offset: 0x00000FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 959897, RefRangeEnd = 959898, XrefRangeStart = 959889, XrefRangeEnd = 959897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeForErrorMetaObject(ICSharpBinder action, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_GetTypeForErrorMetaObject_Private_Static_Type_ICSharpBinder_Il2CppReferenceArray_1_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002E44 File Offset: 0x00001044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 959898, XrefRangeEnd = 959900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIncrementOrDecrementActionOnLocal(ICSharpBinder action)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_IsIncrementOrDecrementActionOnLocal_Private_Static_Boolean_ICSharpBinder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002E9C File Offset: 0x0000109C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 959903, RefRangeEnd = 959907, XrefRangeStart = 959900, XrefRangeEnd = 959903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Cons<T>(T sourceHead, Il2CppArrayBase<T> sourceTail)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = sourceHead;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref sourceHead;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceTail);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BinderHelper.MethodInfoStoreGeneric_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr2);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002F48 File Offset: 0x00001148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 959911, RefRangeEnd = 959912, XrefRangeStart = 959907, XrefRangeEnd = 959911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> Cons<T>(T sourceHead, Il2CppArrayBase<T> sourceMiddle, T sourceLast)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = sourceHead;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref sourceHead;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceMiddle);
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = sourceLast;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref sourceLast;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(BinderHelper.MethodInfoStoreGeneric_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr3);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003048 File Offset: 0x00001248
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 959912, RefRangeEnd = 959926, XrefRangeStart = 959912, XrefRangeEnd = 959912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> ToArray<T>(IEnumerable<T> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.MethodInfoStoreGeneric_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000309C File Offset: 0x0000129C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 959944, RefRangeEnd = 959951, XrefRangeStart = 959926, XrefRangeEnd = 959944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CallInfo CreateCallInfo(ref IEnumerable<CSharpArgumentInfo> argInfos, int discard)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(argInfos);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref discard;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_CreateCallInfo_Internal_Static_CallInfo_byref_IEnumerable_1_CSharpArgumentInfo_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			argInfos = ((intPtr4 == 0) ? null : new IEnumerable(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<CallInfo>(intPtr5) : null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003130 File Offset: 0x00001330
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 959976, RefRangeEnd = 959978, XrefRangeStart = 959951, XrefRangeEnd = 959976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCLROperatorName(this ExpressionType p)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinderHelper.NativeMethodInfoPtr_GetCLROperatorName_Internal_Static_String_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003180 File Offset: 0x00001380
		// Note: this type is marked as 'beforefieldinit'.
		static BinderHelper()
		{
			Il2CppClassPointerStore<BinderHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "BinderHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr);
			BinderHelper.NativeFieldInfoPtr_s_DoubleIsNaN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, "s_DoubleIsNaN");
			BinderHelper.NativeFieldInfoPtr_s_SingleIsNaN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, "s_SingleIsNaN");
			BinderHelper.NativeMethodInfoPtr_Bind_Internal_Static_DynamicMetaObject_ICSharpBinder_RuntimeBinder_Il2CppReferenceArray_1_DynamicMetaObject_IEnumerable_1_CSharpArgumentInfo_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663308);
			BinderHelper.NativeMethodInfoPtr_ValidateBindArgument_Public_Static_Void_DynamicMetaObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663309);
			BinderHelper.NativeMethodInfoPtr_ValidateBindArgument_Public_Static_Void_Il2CppReferenceArray_1_DynamicMetaObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663310);
			BinderHelper.NativeMethodInfoPtr_IsTypeOfStaticCall_Private_Static_Boolean_Int32_ICSharpInvokeOrInvokeMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663311);
			BinderHelper.NativeMethodInfoPtr_IsComObject_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663312);
			BinderHelper.NativeMethodInfoPtr_IsTransparentProxy_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663313);
			BinderHelper.NativeMethodInfoPtr_IsDynamicallyTypedRuntimeProxy_Private_Static_Boolean_DynamicMetaObject_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663314);
			BinderHelper.NativeMethodInfoPtr_DeduceArgumentRestriction_Private_Static_BindingRestrictions_Int32_ICSharpInvokeOrInvokeMemberBinder_DynamicMetaObject_CSharpArgumentInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663315);
			BinderHelper.NativeMethodInfoPtr_ConvertResult_Private_Static_Expression_Expression_ICSharpBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663316);
			BinderHelper.NativeMethodInfoPtr_GetTypeForErrorMetaObject_Private_Static_Type_ICSharpBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663317);
			BinderHelper.NativeMethodInfoPtr_IsIncrementOrDecrementActionOnLocal_Private_Static_Boolean_ICSharpBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663318);
			BinderHelper.NativeMethodInfoPtr_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663319);
			BinderHelper.NativeMethodInfoPtr_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663320);
			BinderHelper.NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663321);
			BinderHelper.NativeMethodInfoPtr_CreateCallInfo_Internal_Static_CallInfo_byref_IEnumerable_1_CSharpArgumentInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663322);
			BinderHelper.NativeMethodInfoPtr_GetCLROperatorName_Internal_Static_String_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinderHelper>.NativeClassPtr, 100663323);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000020F4 File Offset: 0x000002F4
		public BinderHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00003318 File Offset: 0x00001518
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00003343 File Offset: 0x00001543
		public unsafe static MethodInfo s_DoubleIsNaN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BinderHelper.NativeFieldInfoPtr_s_DoubleIsNaN, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinderHelper.NativeFieldInfoPtr_s_DoubleIsNaN, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00003358 File Offset: 0x00001558
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00003383 File Offset: 0x00001583
		public unsafe static MethodInfo s_SingleIsNaN
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BinderHelper.NativeFieldInfoPtr_s_SingleIsNaN, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinderHelper.NativeFieldInfoPtr_s_SingleIsNaN, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_s_DoubleIsNaN;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_s_SingleIsNaN;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Internal_Static_DynamicMetaObject_ICSharpBinder_RuntimeBinder_Il2CppReferenceArray_1_DynamicMetaObject_IEnumerable_1_CSharpArgumentInfo_DynamicMetaObject_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_ValidateBindArgument_Public_Static_Void_DynamicMetaObject_String_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_ValidateBindArgument_Public_Static_Void_Il2CppReferenceArray_1_DynamicMetaObject_String_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeOfStaticCall_Private_Static_Boolean_Int32_ICSharpInvokeOrInvokeMemberBinder_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_IsComObject_Private_Static_Boolean_Object_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_IsTransparentProxy_Private_Static_Boolean_Object_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_IsDynamicallyTypedRuntimeProxy_Private_Static_Boolean_DynamicMetaObject_CSharpArgumentInfo_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_DeduceArgumentRestriction_Private_Static_BindingRestrictions_Int32_ICSharpInvokeOrInvokeMemberBinder_DynamicMetaObject_CSharpArgumentInfo_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_ConvertResult_Private_Static_Expression_Expression_ICSharpBinder_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeForErrorMetaObject_Private_Static_Type_ICSharpBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_IsIncrementOrDecrementActionOnLocal_Private_Static_Boolean_ICSharpBinder_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_T_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_CreateCallInfo_Internal_Static_CallInfo_byref_IEnumerable_1_CSharpArgumentInfo_Int32_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_GetCLROperatorName_Internal_Static_String_ExpressionType_0;

		// Token: 0x02000006 RID: 6
		private sealed class MethodInfoStoreGeneric_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x04000021 RID: 33
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(BinderHelper.NativeMethodInfoPtr_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<BinderHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000007 RID: 7
		private sealed class MethodInfoStoreGeneric_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_T_0<T>
		{
			// Token: 0x04000022 RID: 34
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(BinderHelper.NativeMethodInfoPtr_Cons_Internal_Static_Il2CppArrayBase_1_T_T_Il2CppArrayBase_1_T_T_0, Il2CppClassPointerStore<BinderHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000008 RID: 8
		private sealed class MethodInfoStoreGeneric_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000023 RID: 35
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(BinderHelper.NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<BinderHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
