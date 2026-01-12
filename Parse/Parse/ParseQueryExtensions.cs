using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace Parse
{
	// Token: 0x02000084 RID: 132
	public static class ParseQueryExtensions : Object
	{
		// Token: 0x060004E5 RID: 1253 RVA: 0x0001BE64 File Offset: 0x0001A064
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1015732, RefRangeEnd = 1015743, XrefRangeStart = 1015730, XrefRangeEnd = 1015732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodInfo GetMethod<T>(Expression<Action<T>> expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_GetMethod_Private_Static_MethodInfo_Expression_1_Action_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001BEC4 File Offset: 0x0001A0C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015743, XrefRangeEnd = 1015750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsStub<T>(Object collection, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_ContainsStub_Private_Static_Boolean_Object_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001BF74 File Offset: 0x0001A174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015750, XrefRangeEnd = 1015757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NotContainsStub<T>(Object collection, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_NotContainsStub_Private_Static_Boolean_Object_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001C024 File Offset: 0x0001A224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015757, XrefRangeEnd = 1015764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsKeyStub(ParseObject obj, string key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.NativeMethodInfoPtr_ContainsKeyStub_Private_Static_Boolean_ParseObject_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001C094 File Offset: 0x0001A294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015764, XrefRangeEnd = 1016223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NotContainsKeyStub(ParseObject obj, string key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.NativeMethodInfoPtr_NotContainsKeyStub_Private_Static_Boolean_ParseObject_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001C104 File Offset: 0x0001A304
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1016246, RefRangeEnd = 1016259, XrefRangeStart = 1016223, XrefRangeEnd = 1016246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetValue(Expression exp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.NativeMethodInfoPtr_GetValue_Private_Static_Object_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001C164 File Offset: 0x0001A364
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1016274, RefRangeEnd = 1016281, XrefRangeStart = 1016259, XrefRangeEnd = 1016274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsParseObjectGet(MethodCallExpression node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.NativeMethodInfoPtr_IsParseObjectGet_Private_Static_Boolean_MethodCallExpression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001C1BC File Offset: 0x0001A3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016281, XrefRangeEnd = 1016397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<T> WhereMethodCall<T>(this ParseQuery<T> source, Expression<Func<T, bool>> expression, MethodCallExpression node) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_WhereMethodCall_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_MethodCallExpression_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001C24C File Offset: 0x0001A44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016397, XrefRangeEnd = 1016452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<T> WhereBinaryExpression<T>(this ParseQuery<T> source, Expression<Func<T, bool>> expression, BinaryExpression node) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_WhereBinaryExpression_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_BinaryExpression_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<T>>(intPtr3) : null;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001C2DC File Offset: 0x0001A4DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016452, XrefRangeEnd = 1016489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<TSource> Where<TSource>(this ParseQuery<TSource> source, Expression<Func<TSource, bool>> predicate) where TSource : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_Where_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_Boolean_0<TSource>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<TSource>>(intPtr3) : null;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001C354 File Offset: 0x0001A554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016489, XrefRangeEnd = 1016515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetOrderByPath<TSource, TSelector>(Expression<Func<TSource, TSelector>> keySelector)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_GetOrderByPath_Private_Static_String_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016515, XrefRangeEnd = 1016519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<TSource> OrderBy<TSource, TSelector>(this ParseQuery<TSource> source, Expression<Func<TSource, TSelector>> keySelector) where TSource : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_OrderBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<TSource>>(intPtr3) : null;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001C420 File Offset: 0x0001A620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016519, XrefRangeEnd = 1016523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<TSource> OrderByDescending<TSource, TSelector>(this ParseQuery<TSource> source, Expression<Func<TSource, TSelector>> keySelector) where TSource : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_OrderByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<TSource>>(intPtr3) : null;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001C498 File Offset: 0x0001A698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016523, XrefRangeEnd = 1016527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<TSource> ThenBy<TSource, TSelector>(this ParseQuery<TSource> source, Expression<Func<TSource, TSelector>> keySelector) where TSource : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_ThenBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<TSource>>(intPtr3) : null;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001C510 File Offset: 0x0001A710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016527, XrefRangeEnd = 1016531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<TSource> ThenByDescending<TSource, TSelector>(this ParseQuery<TSource> source, Expression<Func<TSource, TSelector>> keySelector) where TSource : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keySelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_ThenByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<TSource>>(intPtr3) : null;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001C588 File Offset: 0x0001A788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016531, XrefRangeEnd = 1016587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseQuery<TResult> Join<TOuter, TInner, TKey, TResult>(this ParseQuery<TOuter> outer, ParseQuery<TInner> inner, Expression<Func<TOuter, TKey>> outerKeySelector, Expression<Func<TInner, TKey>> innerKeySelector, Expression<Func<TOuter, TInner, TResult>> resultSelector) where TOuter : ParseObject where TInner : ParseObject where TResult : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outerKeySelector);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerKeySelector);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultSelector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.MethodInfoStoreGeneric_Join_Public_Static_ParseQuery_1_TResult_ParseQuery_1_TOuter_ParseQuery_1_TInner_Expression_1_Func_2_TOuter_TKey_Expression_1_Func_2_TInner_TKey_Expression_1_Func_3_TOuter_TInner_TResult_0<TOuter, TInner, TKey, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<TResult>>(intPtr3) : null;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001C648 File Offset: 0x0001A848
		// Note: this type is marked as 'beforefieldinit'.
		static ParseQueryExtensions()
		{
			Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseQueryExtensions");
			ParseQueryExtensions.NativeFieldInfoPtr_getMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "getMethod");
			ParseQueryExtensions.NativeFieldInfoPtr_stringContains = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "stringContains");
			ParseQueryExtensions.NativeFieldInfoPtr_stringStartsWith = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "stringStartsWith");
			ParseQueryExtensions.NativeFieldInfoPtr_stringEndsWith = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "stringEndsWith");
			ParseQueryExtensions.NativeFieldInfoPtr_containsMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "containsMethod");
			ParseQueryExtensions.NativeFieldInfoPtr_notContainsMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "notContainsMethod");
			ParseQueryExtensions.NativeFieldInfoPtr_containsKeyMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "containsKeyMethod");
			ParseQueryExtensions.NativeFieldInfoPtr_notContainsKeyMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "notContainsKeyMethod");
			ParseQueryExtensions.NativeFieldInfoPtr_functionMappings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "functionMappings");
			ParseQueryExtensions.NativeMethodInfoPtr_GetMethod_Private_Static_MethodInfo_Expression_1_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663914);
			ParseQueryExtensions.NativeMethodInfoPtr_ContainsStub_Private_Static_Boolean_Object_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663915);
			ParseQueryExtensions.NativeMethodInfoPtr_NotContainsStub_Private_Static_Boolean_Object_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663916);
			ParseQueryExtensions.NativeMethodInfoPtr_ContainsKeyStub_Private_Static_Boolean_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663917);
			ParseQueryExtensions.NativeMethodInfoPtr_NotContainsKeyStub_Private_Static_Boolean_ParseObject_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663918);
			ParseQueryExtensions.NativeMethodInfoPtr_GetValue_Private_Static_Object_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663919);
			ParseQueryExtensions.NativeMethodInfoPtr_IsParseObjectGet_Private_Static_Boolean_MethodCallExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663920);
			ParseQueryExtensions.NativeMethodInfoPtr_WhereMethodCall_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_MethodCallExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663921);
			ParseQueryExtensions.NativeMethodInfoPtr_WhereBinaryExpression_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_BinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663922);
			ParseQueryExtensions.NativeMethodInfoPtr_Where_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663923);
			ParseQueryExtensions.NativeMethodInfoPtr_GetOrderByPath_Private_Static_String_Expression_1_Func_2_TSource_TSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663924);
			ParseQueryExtensions.NativeMethodInfoPtr_OrderBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663925);
			ParseQueryExtensions.NativeMethodInfoPtr_OrderByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663926);
			ParseQueryExtensions.NativeMethodInfoPtr_ThenBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663927);
			ParseQueryExtensions.NativeMethodInfoPtr_ThenByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663928);
			ParseQueryExtensions.NativeMethodInfoPtr_Join_Public_Static_ParseQuery_1_TResult_ParseQuery_1_TOuter_ParseQuery_1_TInner_Expression_1_Func_2_TOuter_TKey_Expression_1_Func_2_TInner_TKey_Expression_1_Func_3_TOuter_TInner_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, 100663929);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00002409 File Offset: 0x00000609
		public ParseQueryExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001C864 File Offset: 0x0001AA64
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001C88F File Offset: 0x0001AA8F
		public unsafe static MethodInfo getMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_getMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_getMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001C8A4 File Offset: 0x0001AAA4
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001C8CF File Offset: 0x0001AACF
		public unsafe static MethodInfo stringContains
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_stringContains, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_stringContains, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001C90F File Offset: 0x0001AB0F
		public unsafe static MethodInfo stringStartsWith
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_stringStartsWith, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_stringStartsWith, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001C924 File Offset: 0x0001AB24
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001C94F File Offset: 0x0001AB4F
		public unsafe static MethodInfo stringEndsWith
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_stringEndsWith, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_stringEndsWith, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001C964 File Offset: 0x0001AB64
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001C98F File Offset: 0x0001AB8F
		public unsafe static MethodInfo containsMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_containsMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_containsMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001C9CF File Offset: 0x0001ABCF
		public unsafe static MethodInfo notContainsMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_notContainsMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_notContainsMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001C9E4 File Offset: 0x0001ABE4
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0001CA0F File Offset: 0x0001AC0F
		public unsafe static MethodInfo containsKeyMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_containsKeyMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_containsKeyMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001CA24 File Offset: 0x0001AC24
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0001CA4F File Offset: 0x0001AC4F
		public unsafe static MethodInfo notContainsKeyMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_notContainsKeyMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_notContainsKeyMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001CA64 File Offset: 0x0001AC64
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001CA8F File Offset: 0x0001AC8F
		public unsafe static Dictionary<MethodInfo, MethodInfo> functionMappings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.NativeFieldInfoPtr_functionMappings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<MethodInfo, MethodInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.NativeFieldInfoPtr_functionMappings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeFieldInfoPtr_getMethod;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeFieldInfoPtr_stringContains;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeFieldInfoPtr_stringStartsWith;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeFieldInfoPtr_stringEndsWith;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeFieldInfoPtr_containsMethod;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeFieldInfoPtr_notContainsMethod;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeFieldInfoPtr_containsKeyMethod;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeFieldInfoPtr_notContainsKeyMethod;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeFieldInfoPtr_functionMappings;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_GetMethod_Private_Static_MethodInfo_Expression_1_Action_1_T_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_ContainsStub_Private_Static_Boolean_Object_T_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_NotContainsStub_Private_Static_Boolean_Object_T_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_ContainsKeyStub_Private_Static_Boolean_ParseObject_String_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_NotContainsKeyStub_Private_Static_Boolean_ParseObject_String_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Private_Static_Object_Expression_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_IsParseObjectGet_Private_Static_Boolean_MethodCallExpression_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_WhereMethodCall_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_MethodCallExpression_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_WhereBinaryExpression_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_BinaryExpression_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_Where_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_Boolean_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_GetOrderByPath_Private_Static_String_Expression_1_Func_2_TSource_TSelector_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_OrderBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_OrderByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_ThenBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_ThenByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_ParseQuery_1_TResult_ParseQuery_1_TOuter_ParseQuery_1_TInner_Expression_1_Func_2_TOuter_TKey_Expression_1_Func_2_TInner_TKey_Expression_1_Func_3_TOuter_TInner_TResult_0;

		// Token: 0x02000085 RID: 133
		public class ObjectNormalizer : ExpressionVisitor
		{
			// Token: 0x06000509 RID: 1289 RVA: 0x0001CAA4 File Offset: 0x0001ACA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015353, XrefRangeEnd = 1015418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitIndex(IndexExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitIndex_Protected_Virtual_Expression_IndexExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x0600050A RID: 1290 RVA: 0x0001CB1C File Offset: 0x0001AD1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015418, XrefRangeEnd = 1015454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitMember(MemberExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitMember_Protected_Virtual_Expression_MemberExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x0600050B RID: 1291 RVA: 0x0001CB94 File Offset: 0x0001AD94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015454, XrefRangeEnd = 1015490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitUnary(UnaryExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitUnary_Protected_Virtual_Expression_UnaryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x0001CC0C File Offset: 0x0001AE0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015490, XrefRangeEnd = 1015534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitMethodCall(MethodCallExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitMethodCall_Protected_Virtual_Expression_MethodCallExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x0600050D RID: 1293 RVA: 0x0001CC84 File Offset: 0x0001AE84
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNormalizer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600050E RID: 1294 RVA: 0x0001CCD0 File Offset: 0x0001AED0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNormalizer()
			{
				Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "ObjectNormalizer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr);
				ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitIndex_Protected_Virtual_Expression_IndexExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr, 100663930);
				ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitMember_Protected_Virtual_Expression_MemberExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr, 100663931);
				ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitUnary_Protected_Virtual_Expression_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr, 100663932);
				ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr_VisitMethodCall_Protected_Virtual_Expression_MethodCallExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr, 100663933);
				ParseQueryExtensions.ObjectNormalizer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.ObjectNormalizer>.NativeClassPtr, 100663934);
			}

			// Token: 0x0600050F RID: 1295 RVA: 0x0001CD5F File Offset: 0x0001AF5F
			public ObjectNormalizer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003B2 RID: 946
			private static readonly IntPtr NativeMethodInfoPtr_VisitIndex_Protected_Virtual_Expression_IndexExpression_0;

			// Token: 0x040003B3 RID: 947
			private static readonly IntPtr NativeMethodInfoPtr_VisitMember_Protected_Virtual_Expression_MemberExpression_0;

			// Token: 0x040003B4 RID: 948
			private static readonly IntPtr NativeMethodInfoPtr_VisitUnary_Protected_Virtual_Expression_UnaryExpression_0;

			// Token: 0x040003B5 RID: 949
			private static readonly IntPtr NativeMethodInfoPtr_VisitMethodCall_Protected_Virtual_Expression_MethodCallExpression_0;

			// Token: 0x040003B6 RID: 950
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000086 RID: 134
		public class WhereNormalizer : ExpressionVisitor
		{
			// Token: 0x06000510 RID: 1296 RVA: 0x0001CD68 File Offset: 0x0001AF68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015534, XrefRangeEnd = 1015584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitBinary(BinaryExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr_VisitBinary_Protected_Virtual_Expression_BinaryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06000511 RID: 1297 RVA: 0x0001CDE0 File Offset: 0x0001AFE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015584, XrefRangeEnd = 1015593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitUnary(UnaryExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr_VisitUnary_Protected_Virtual_Expression_UnaryExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06000512 RID: 1298 RVA: 0x0001CE58 File Offset: 0x0001B058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1015593, XrefRangeEnd = 1015730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Expression VisitMethodCall(MethodCallExpression node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr_VisitMethodCall_Protected_Virtual_Expression_MethodCallExpression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06000513 RID: 1299 RVA: 0x0001CED0 File Offset: 0x0001B0D0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhereNormalizer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000514 RID: 1300 RVA: 0x0001CF1C File Offset: 0x0001B11C
			// Note: this type is marked as 'beforefieldinit'.
			static WhereNormalizer()
			{
				Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "WhereNormalizer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr);
				ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr_VisitBinary_Protected_Virtual_Expression_BinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr, 100663935);
				ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr_VisitUnary_Protected_Virtual_Expression_UnaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr, 100663936);
				ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr_VisitMethodCall_Protected_Virtual_Expression_MethodCallExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr, 100663937);
				ParseQueryExtensions.WhereNormalizer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.WhereNormalizer>.NativeClassPtr, 100663938);
			}

			// Token: 0x06000515 RID: 1301 RVA: 0x0001CD5F File Offset: 0x0001AF5F
			public WhereNormalizer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040003B7 RID: 951
			private static readonly IntPtr NativeMethodInfoPtr_VisitBinary_Protected_Virtual_Expression_BinaryExpression_0;

			// Token: 0x040003B8 RID: 952
			private static readonly IntPtr NativeMethodInfoPtr_VisitUnary_Protected_Virtual_Expression_UnaryExpression_0;

			// Token: 0x040003B9 RID: 953
			private static readonly IntPtr NativeMethodInfoPtr_VisitMethodCall_Protected_Virtual_Expression_MethodCallExpression_0;

			// Token: 0x040003BA RID: 954
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000087 RID: 135
		[ObfuscatedName("Parse.ParseQueryExtensions/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000516 RID: 1302 RVA: 0x0001CF98 File Offset: 0x0001B198
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000517 RID: 1303 RVA: 0x0001CFE4 File Offset: 0x0001B1E4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663940);
			}

			// Token: 0x06000518 RID: 1304 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001D038 File Offset: 0x0001B238
			// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001D063 File Offset: 0x0001B263
			public unsafe static ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003BB RID: 955
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003BC RID: 956
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000088 RID: 136
		[ObfuscatedName("Parse.ParseQueryExtensions/<>c__19`1")]
		[Serializable]
		public sealed class __c__19<T> : Object where T : ParseObject
		{
			// Token: 0x0600051B RID: 1307 RVA: 0x0001D078 File Offset: 0x0001B278
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__19()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.__c__19<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600051C RID: 1308 RVA: 0x0001D0C4 File Offset: 0x0001B2C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type _WhereMethodCall_b__19_0(ParameterInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.__c__19<T>.NativeMethodInfoPtr__WhereMethodCall_b__19_0_Internal_Type_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x0600051D RID: 1309 RVA: 0x0001D134 File Offset: 0x0001B334
			// Note: this type is marked as 'beforefieldinit'.
			static __c__19()
			{
				Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "<>c__19`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr);
				ParseQueryExtensions.__c__19<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr, "<>9");
				ParseQueryExtensions.__c__19<T>.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr, "<>9__19_0");
				ParseQueryExtensions.__c__19<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr, 100663942);
				ParseQueryExtensions.__c__19<T>.NativeMethodInfoPtr__WhereMethodCall_b__19_0_Internal_Type_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.__c__19<T>>.NativeClassPtr, 100663943);
			}

			// Token: 0x0600051E RID: 1310 RVA: 0x00002409 File Offset: 0x00000609
			public __c__19(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001D1EC File Offset: 0x0001B3EC
			// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001D217 File Offset: 0x0001B417
			public unsafe static ParseQueryExtensions.__c__19<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.__c__19<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryExtensions.__c__19<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.__c__19<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000153 RID: 339
			// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001D22C File Offset: 0x0001B42C
			// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001D257 File Offset: 0x0001B457
			public unsafe static Func<ParameterInfo, Type> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.__c__19<T>.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParameterInfo, Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.__c__19<T>.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003BD RID: 957
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003BE RID: 958
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x040003BF RID: 959
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003C0 RID: 960
			private static readonly IntPtr NativeMethodInfoPtr__WhereMethodCall_b__19_0_Internal_Type_ParameterInfo_0;
		}

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("Parse.ParseQueryExtensions/<>c__27`4")]
		[Serializable]
		public sealed class __c__27<TOuter, TInner, TKey, TResult> : Object where TOuter : ParseObject where TInner : ParseObject where TResult : ParseObject
		{
			// Token: 0x06000523 RID: 1315 RVA: 0x0001D26C File Offset: 0x0001B46C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__27()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000524 RID: 1316 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__27()
			{
				Il2CppClassPointerStore<ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr, "<>c__27`4"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOuter>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInner>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>>.NativeClassPtr);
				ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>>.NativeClassPtr, "<>9");
				ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>>.NativeClassPtr, 100663945);
			}

			// Token: 0x06000525 RID: 1317 RVA: 0x00002409 File Offset: 0x00000609
			public __c__27(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001D37C File Offset: 0x0001B57C
			// (set) Token: 0x06000527 RID: 1319 RVA: 0x0001D3A7 File Offset: 0x0001B5A7
			public unsafe static ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseQueryExtensions.__c__27<TOuter, TInner, TKey, TResult>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003C1 RID: 961
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003C2 RID: 962
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200008A RID: 138
		private sealed class MethodInfoStoreGeneric_GetMethod_Private_Static_MethodInfo_Expression_1_Action_1_T_0<T>
		{
			// Token: 0x040003C3 RID: 963
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_GetMethod_Private_Static_MethodInfo_Expression_1_Action_1_T_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008B RID: 139
		private sealed class MethodInfoStoreGeneric_ContainsStub_Private_Static_Boolean_Object_T_0<T>
		{
			// Token: 0x040003C4 RID: 964
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_ContainsStub_Private_Static_Boolean_Object_T_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008C RID: 140
		private sealed class MethodInfoStoreGeneric_NotContainsStub_Private_Static_Boolean_Object_T_0<T>
		{
			// Token: 0x040003C5 RID: 965
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_NotContainsStub_Private_Static_Boolean_Object_T_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008D RID: 141
		private sealed class MethodInfoStoreGeneric_WhereMethodCall_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_MethodCallExpression_0<T>
		{
			// Token: 0x040003C6 RID: 966
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_WhereMethodCall_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_MethodCallExpression_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008E RID: 142
		private sealed class MethodInfoStoreGeneric_WhereBinaryExpression_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_BinaryExpression_0<T>
		{
			// Token: 0x040003C7 RID: 967
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_WhereBinaryExpression_Private_Static_ParseQuery_1_T_ParseQuery_1_T_Expression_1_Func_2_T_Boolean_BinaryExpression_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008F RID: 143
		private sealed class MethodInfoStoreGeneric_Where_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_Boolean_0<TSource>
		{
			// Token: 0x040003C8 RID: 968
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_Where_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_Boolean_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)) }))));
		}

		// Token: 0x02000090 RID: 144
		private sealed class MethodInfoStoreGeneric_GetOrderByPath_Private_Static_String_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>
		{
			// Token: 0x040003C9 RID: 969
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_GetOrderByPath_Private_Static_String_Expression_1_Func_2_TSource_TSelector_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSelector>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000091 RID: 145
		private sealed class MethodInfoStoreGeneric_OrderBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>
		{
			// Token: 0x040003CA RID: 970
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_OrderBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSelector>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000092 RID: 146
		private sealed class MethodInfoStoreGeneric_OrderByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>
		{
			// Token: 0x040003CB RID: 971
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_OrderByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSelector>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000093 RID: 147
		private sealed class MethodInfoStoreGeneric_ThenBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>
		{
			// Token: 0x040003CC RID: 972
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_ThenBy_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSelector>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000094 RID: 148
		private sealed class MethodInfoStoreGeneric_ThenByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0<TSource, TSelector>
		{
			// Token: 0x040003CD RID: 973
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_ThenByDescending_Public_Static_ParseQuery_1_TSource_ParseQuery_1_TSource_Expression_1_Func_2_TSource_TSelector_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSource>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSelector>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000095 RID: 149
		private sealed class MethodInfoStoreGeneric_Join_Public_Static_ParseQuery_1_TResult_ParseQuery_1_TOuter_ParseQuery_1_TInner_Expression_1_Func_2_TOuter_TKey_Expression_1_Func_2_TInner_TKey_Expression_1_Func_3_TOuter_TInner_TResult_0<TOuter, TInner, TKey, TResult>
		{
			// Token: 0x040003CE RID: 974
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseQueryExtensions.NativeMethodInfoPtr_Join_Public_Static_ParseQuery_1_TResult_ParseQuery_1_TOuter_ParseQuery_1_TInner_Expression_1_Func_2_TOuter_TKey_Expression_1_Func_2_TInner_TKey_Expression_1_Func_3_TOuter_TInner_TResult_0, Il2CppClassPointerStore<ParseQueryExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TOuter>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInner>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}
	}
}
