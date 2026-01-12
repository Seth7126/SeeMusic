using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Common.Internal
{
	// Token: 0x020000E8 RID: 232
	public static class InternalExtensions : Object
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x0002EFEC File Offset: 0x0002D1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021380, XrefRangeEnd = 1021381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> Safe<T>(this Task<T> task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.MethodInfoStoreGeneric_Safe_Public_Static_Task_1_T_Task_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002F04C File Offset: 0x0002D24C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1021383, RefRangeEnd = 1021384, XrefRangeStart = 1021381, XrefRangeEnd = 1021383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Safe(this Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.NativeMethodInfoPtr_Safe_Public_Static_Task_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002F0AC File Offset: 0x0002D2AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1021386, RefRangeEnd = 1021388, XrefRangeStart = 1021384, XrefRangeEnd = 1021386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TValue GetOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> self, TKey key, TValue defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TKey).IsValueType)
			{
				TKey tkey = key;
				intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref key;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValue).IsValueType)
			{
				TValue tvalue = defaultValue;
				intPtr2 = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref defaultValue;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.MethodInfoStoreGeneric_GetOrDefault_Public_Static_TValue_IDictionary_2_TKey_TValue_TKey_TValue_0<TKey, TValue>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return IL2CPP.PointerToValueGeneric<TValue>(intPtr3, false, true);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002F1B0 File Offset: 0x0002D3B0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1021389, RefRangeEnd = 1021395, XrefRangeStart = 1021388, XrefRangeEnd = 1021389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CollectionsEqual<T>(this IEnumerable<T> a, IEnumerable<T> b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.MethodInfoStoreGeneric_CollectionsEqual_Public_Static_Boolean_IEnumerable_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002F220 File Offset: 0x0002D420
		[CallerCount(57)]
		[CachedScanResults(RefRangeStart = 1021401, RefRangeEnd = 1021458, XrefRangeStart = 1021395, XrefRangeEnd = 1021401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> OnSuccess<TIn, TResult>(this Task<TIn> task, Func<Task<TIn>, TResult> continuation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.MethodInfoStoreGeneric_OnSuccess_Public_Static_Task_1_TResult_Task_1_TIn_Func_2_Task_1_TIn_TResult_0<TIn, TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0002F298 File Offset: 0x0002D498
		[CallerCount(57)]
		[CachedScanResults(RefRangeStart = 1021401, RefRangeEnd = 1021458, XrefRangeStart = 1021401, XrefRangeEnd = 1021458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task OnSuccess<TIn>(this Task<TIn> task, Action<Task<TIn>> continuation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.MethodInfoStoreGeneric_OnSuccess_Public_Static_Task_Task_1_TIn_Action_1_Task_1_TIn_0<TIn>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0002F310 File Offset: 0x0002D510
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1021464, RefRangeEnd = 1021490, XrefRangeStart = 1021458, XrefRangeEnd = 1021464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> OnSuccess<TResult>(this Task task, Func<Task, TResult> continuation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.MethodInfoStoreGeneric_OnSuccess_Public_Static_Task_1_TResult_Task_Func_2_Task_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0002F388 File Offset: 0x0002D588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021490, XrefRangeEnd = 1021505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task OnSuccess(this Task task, Action<Task> continuation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_Task_Action_1_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002F400 File Offset: 0x0002D600
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1021520, RefRangeEnd = 1021521, XrefRangeStart = 1021505, XrefRangeEnd = 1021520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task WhileAsync(Func<Task<bool>> predicate, Func<Task> body)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(body);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.NativeMethodInfoPtr_WhileAsync_Public_Static_Task_Func_1_Task_1_Boolean_Func_1_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0002F478 File Offset: 0x0002D678
		// Note: this type is marked as 'beforefieldinit'.
		static InternalExtensions()
		{
			Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "InternalExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr);
			InternalExtensions.NativeMethodInfoPtr_Safe_Public_Static_Task_1_T_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664371);
			InternalExtensions.NativeMethodInfoPtr_Safe_Public_Static_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664372);
			InternalExtensions.NativeMethodInfoPtr_GetOrDefault_Public_Static_TValue_IDictionary_2_TKey_TValue_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664373);
			InternalExtensions.NativeMethodInfoPtr_CollectionsEqual_Public_Static_Boolean_IEnumerable_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664374);
			InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_1_TResult_Task_1_TIn_Func_2_Task_1_TIn_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664375);
			InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_Task_1_TIn_Action_1_Task_1_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664376);
			InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_1_TResult_Task_Func_2_Task_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664377);
			InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_Task_Action_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664378);
			InternalExtensions.NativeMethodInfoPtr_WhileAsync_Public_Static_Task_Func_1_Task_1_Boolean_Func_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, 100664379);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00002409 File Offset: 0x00000609
		public InternalExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_Safe_Public_Static_Task_1_T_Task_1_T_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_Safe_Public_Static_Task_Task_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_GetOrDefault_Public_Static_TValue_IDictionary_2_TKey_TValue_TKey_TValue_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_CollectionsEqual_Public_Static_Boolean_IEnumerable_1_T_IEnumerable_1_T_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_OnSuccess_Public_Static_Task_1_TResult_Task_1_TIn_Func_2_Task_1_TIn_TResult_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_OnSuccess_Public_Static_Task_Task_1_TIn_Action_1_Task_1_TIn_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_OnSuccess_Public_Static_Task_1_TResult_Task_Func_2_Task_TResult_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr_OnSuccess_Public_Static_Task_Task_Action_1_Task_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_WhileAsync_Public_Static_Task_Func_1_Task_1_Boolean_Func_1_Task_0;

		// Token: 0x020000E9 RID: 233
		public sealed class PartialAccessor<T> : MulticastDelegate
		{
			// Token: 0x060008D4 RID: 2260 RVA: 0x0002F55C File Offset: 0x0002D75C
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PartialAccessor(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalExtensions.PartialAccessor<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D5 RID: 2261 RVA: 0x0002F5D4 File Offset: 0x0002D7D4
			[CallerCount(0)]
			public unsafe void Invoke(ref T arg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(arg);
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr;
					arg = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				}
			}

			// Token: 0x060008D6 RID: 2262 RVA: 0x0002F650 File Offset: 0x0002D850
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021232, XrefRangeEnd = 1021233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ref T arg, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = IL2CPP.Il2CppObjectBaseToPtr(arg);
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_byref_T_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				arg = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr5) : null;
			}

			// Token: 0x060008D7 RID: 2263 RVA: 0x0002F710 File Offset: 0x0002D910
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021233, XrefRangeEnd = 1021234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(ref T arg, IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = IL2CPP.Il2CppObjectBaseToPtr(arg);
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_T_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				arg = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			}

			// Token: 0x060008D8 RID: 2264 RVA: 0x0002F7A4 File Offset: 0x0002D9A4
			// Note: this type is marked as 'beforefieldinit'.
			static PartialAccessor()
			{
				Il2CppClassPointerStore<InternalExtensions.PartialAccessor<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, "PartialAccessor`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.PartialAccessor<T>>.NativeClassPtr, 100664380);
				InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.PartialAccessor<T>>.NativeClassPtr, 100664381);
				InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_byref_T_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.PartialAccessor<T>>.NativeClassPtr, 100664382);
				InternalExtensions.PartialAccessor<T>.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_T_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.PartialAccessor<T>>.NativeClassPtr, 100664383);
			}

			// Token: 0x060008D9 RID: 2265 RVA: 0x0002F850 File Offset: 0x0002DA50
			public PartialAccessor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000622 RID: 1570
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000623 RID: 1571
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_byref_T_0;

			// Token: 0x04000624 RID: 1572
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_byref_T_AsyncCallback_Object_0;

			// Token: 0x04000625 RID: 1573
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_T_IAsyncResult_0;
		}

		// Token: 0x020000EA RID: 234
		[ObfuscatedName("Parse.Common.Internal.InternalExtensions/<>c__DisplayClass5_0`2")]
		public sealed class __c__DisplayClass5_0<TIn, TResult> : Object
		{
			// Token: 0x060008DA RID: 2266 RVA: 0x0002F85C File Offset: 0x0002DA5C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass5_0<TIn, TResult>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DB RID: 2267 RVA: 0x0002F8A8 File Offset: 0x0002DAA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021234, XrefRangeEnd = 1021237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TResult _OnSuccess_b__0(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeMethodInfoPtr__OnSuccess_b__0_Internal_TResult_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
				}
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x0002F90C File Offset: 0x0002DB0C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass5_0<TIn, TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, "<>c__DisplayClass5_0`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass5_0<TIn, TResult>>.NativeClassPtr);
				InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeFieldInfoPtr_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass5_0<TIn, TResult>>.NativeClassPtr, "continuation");
				InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass5_0<TIn, TResult>>.NativeClassPtr, 100664384);
				InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeMethodInfoPtr__OnSuccess_b__0_Internal_TResult_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass5_0<TIn, TResult>>.NativeClassPtr, 100664385);
			}

			// Token: 0x060008DD RID: 2269 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass5_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000266 RID: 614
			// (get) Token: 0x060008DE RID: 2270 RVA: 0x0002F9C0 File Offset: 0x0002DBC0
			// (set) Token: 0x060008DF RID: 2271 RVA: 0x0002F9F4 File Offset: 0x0002DBF4
			public unsafe Func<Task<TIn>, TResult> continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeFieldInfoPtr_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<TIn>, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.__c__DisplayClass5_0<TIn, TResult>.NativeFieldInfoPtr_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000626 RID: 1574
			private static readonly IntPtr NativeFieldInfoPtr_continuation;

			// Token: 0x04000627 RID: 1575
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000628 RID: 1576
			private static readonly IntPtr NativeMethodInfoPtr__OnSuccess_b__0_Internal_TResult_Task_0;
		}

		// Token: 0x020000EB RID: 235
		[ObfuscatedName("Parse.Common.Internal.InternalExtensions/<>c__DisplayClass6_0`1")]
		public sealed class __c__DisplayClass6_0<TIn> : Object
		{
			// Token: 0x060008E0 RID: 2272 RVA: 0x0002FA1C File Offset: 0x0002DC1C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass6_0<TIn>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.__c__DisplayClass6_0<TIn>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E1 RID: 2273 RVA: 0x0002FA68 File Offset: 0x0002DC68
			[CallerCount(0)]
			public unsafe Object _OnSuccess_b__0(Task<TIn> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.__c__DisplayClass6_0<TIn>.NativeMethodInfoPtr__OnSuccess_b__0_Internal_Object_Task_1_TIn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060008E2 RID: 2274 RVA: 0x0002FAD8 File Offset: 0x0002DCD8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass6_0<TIn>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, "<>c__DisplayClass6_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass6_0<TIn>>.NativeClassPtr);
				InternalExtensions.__c__DisplayClass6_0<TIn>.NativeFieldInfoPtr_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass6_0<TIn>>.NativeClassPtr, "continuation");
				InternalExtensions.__c__DisplayClass6_0<TIn>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass6_0<TIn>>.NativeClassPtr, 100664386);
				InternalExtensions.__c__DisplayClass6_0<TIn>.NativeMethodInfoPtr__OnSuccess_b__0_Internal_Object_Task_1_TIn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass6_0<TIn>>.NativeClassPtr, 100664387);
			}

			// Token: 0x060008E3 RID: 2275 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass6_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000267 RID: 615
			// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0002FB7C File Offset: 0x0002DD7C
			// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
			public unsafe Action<Task<TIn>> continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.__c__DisplayClass6_0<TIn>.NativeFieldInfoPtr_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task<TIn>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.__c__DisplayClass6_0<TIn>.NativeFieldInfoPtr_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000629 RID: 1577
			private static readonly IntPtr NativeFieldInfoPtr_continuation;

			// Token: 0x0400062A RID: 1578
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400062B RID: 1579
			private static readonly IntPtr NativeMethodInfoPtr__OnSuccess_b__0_Internal_Object_Task_1_TIn_0;
		}

		// Token: 0x020000EC RID: 236
		[ObfuscatedName("Parse.Common.Internal.InternalExtensions/<>c__DisplayClass7_0`1")]
		public sealed class __c__DisplayClass7_0<TResult> : Object
		{
			// Token: 0x060008E6 RID: 2278 RVA: 0x0002FBD8 File Offset: 0x0002DDD8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass7_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass7_0<TResult>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.__c__DisplayClass7_0<TResult>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E7 RID: 2279 RVA: 0x0002FC24 File Offset: 0x0002DE24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021237, XrefRangeEnd = 1021247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<TResult> _OnSuccess_b__0(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.__c__DisplayClass7_0<TResult>.NativeMethodInfoPtr__OnSuccess_b__0_Internal_Task_1_TResult_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
				}
			}

			// Token: 0x060008E8 RID: 2280 RVA: 0x0002FC94 File Offset: 0x0002DE94
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass7_0()
			{
				Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass7_0<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, "<>c__DisplayClass7_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass7_0<TResult>>.NativeClassPtr);
				InternalExtensions.__c__DisplayClass7_0<TResult>.NativeFieldInfoPtr_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass7_0<TResult>>.NativeClassPtr, "continuation");
				InternalExtensions.__c__DisplayClass7_0<TResult>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass7_0<TResult>>.NativeClassPtr, 100664388);
				InternalExtensions.__c__DisplayClass7_0<TResult>.NativeMethodInfoPtr__OnSuccess_b__0_Internal_Task_1_TResult_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.__c__DisplayClass7_0<TResult>>.NativeClassPtr, 100664389);
			}

			// Token: 0x060008E9 RID: 2281 RVA: 0x00002409 File Offset: 0x00000609
			public __c__DisplayClass7_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000268 RID: 616
			// (get) Token: 0x060008EA RID: 2282 RVA: 0x0002FD38 File Offset: 0x0002DF38
			// (set) Token: 0x060008EB RID: 2283 RVA: 0x0002FD6C File Offset: 0x0002DF6C
			public unsafe Func<Task, TResult> continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.__c__DisplayClass7_0<TResult>.NativeFieldInfoPtr_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.__c__DisplayClass7_0<TResult>.NativeFieldInfoPtr_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400062C RID: 1580
			private static readonly IntPtr NativeFieldInfoPtr_continuation;

			// Token: 0x0400062D RID: 1581
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400062E RID: 1582
			private static readonly IntPtr NativeMethodInfoPtr__OnSuccess_b__0_Internal_Task_1_TResult_Task_0;
		}

		// Token: 0x020000ED RID: 237
		[ObfuscatedName("Parse.Common.Internal.InternalExtensions/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique : Object
		{
			// Token: 0x060008EC RID: 2284 RVA: 0x0002FD94 File Offset: 0x0002DF94
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008ED RID: 2285 RVA: 0x0002FDE0 File Offset: 0x0002DFE0
			[CallerCount(0)]
			public unsafe Object _OnSuccess_b__0(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeMethodInfoPtr__OnSuccess_b__0_Internal_Object_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060008EE RID: 2286 RVA: 0x0002FE50 File Offset: 0x0002E050
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique()
			{
				Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique>.NativeClassPtr);
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeFieldInfoPtr_continuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique>.NativeClassPtr, "continuation");
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique>.NativeClassPtr, 100664390);
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeMethodInfoPtr__OnSuccess_b__0_Internal_Object_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique>.NativeClassPtr, 100664391);
			}

			// Token: 0x060008EF RID: 2287 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000269 RID: 617
			// (get) Token: 0x060008F0 RID: 2288 RVA: 0x0002FEB8 File Offset: 0x0002E0B8
			// (set) Token: 0x060008F1 RID: 2289 RVA: 0x0002FEEC File Offset: 0x0002E0EC
			public unsafe Action<Task> continuation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeFieldInfoPtr_continuation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedAc1TacoUnique.NativeFieldInfoPtr_continuation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400062F RID: 1583
			private static readonly IntPtr NativeFieldInfoPtr_continuation;

			// Token: 0x04000630 RID: 1584
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000631 RID: 1585
			private static readonly IntPtr NativeMethodInfoPtr__OnSuccess_b__0_Internal_Object_Task_0;
		}

		// Token: 0x020000EE RID: 238
		[ObfuscatedName("Parse.Common.Internal.InternalExtensions/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique : Object
		{
			// Token: 0x060008F2 RID: 2290 RVA: 0x0002FF14 File Offset: 0x0002E114
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F3 RID: 2291 RVA: 0x0002FF60 File Offset: 0x0002E160
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021247, XrefRangeEnd = 1021259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _WhileAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__WhileAsync_b__0_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}

			// Token: 0x060008F4 RID: 2292 RVA: 0x0002FFB8 File Offset: 0x0002E1B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021259, XrefRangeEnd = 1021275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _WhileAsync_b__1(Task<bool> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__WhileAsync_b__1_Internal_Task_Task_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060008F5 RID: 2293 RVA: 0x00030028 File Offset: 0x0002E228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1021275, XrefRangeEnd = 1021380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _WhileAsync_b__2(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__WhileAsync_b__2_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060008F6 RID: 2294 RVA: 0x00030098 File Offset: 0x0002E298
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique()
			{
				Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr);
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, "predicate");
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, "body");
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_iterate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, "iterate");
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, "<>9__2");
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, "<>9__1");
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, 100664392);
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__WhileAsync_b__0_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, 100664393);
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__WhileAsync_b__1_Internal_Task_Task_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, 100664394);
				InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeMethodInfoPtr__WhileAsync_b__2_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique>.NativeClassPtr, 100664395);
			}

			// Token: 0x060008F7 RID: 2295 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026A RID: 618
			// (get) Token: 0x060008F8 RID: 2296 RVA: 0x00030178 File Offset: 0x0002E378
			// (set) Token: 0x060008F9 RID: 2297 RVA: 0x000301AC File Offset: 0x0002E3AC
			public unsafe Func<Task<bool>> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<bool>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026B RID: 619
			// (get) Token: 0x060008FA RID: 2298 RVA: 0x000301D4 File Offset: 0x0002E3D4
			// (set) Token: 0x060008FB RID: 2299 RVA: 0x00030208 File Offset: 0x0002E408
			public unsafe Func<Task> body
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_body);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_body), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026C RID: 620
			// (get) Token: 0x060008FC RID: 2300 RVA: 0x00030230 File Offset: 0x0002E430
			// (set) Token: 0x060008FD RID: 2301 RVA: 0x00030264 File Offset: 0x0002E464
			public unsafe Func<Task> iterate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_iterate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr_iterate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026D RID: 621
			// (get) Token: 0x060008FE RID: 2302 RVA: 0x0003028C File Offset: 0x0002E48C
			// (set) Token: 0x060008FF RID: 2303 RVA: 0x000302C0 File Offset: 0x0002E4C0
			public unsafe Func<Task, Task> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task, Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026E RID: 622
			// (get) Token: 0x06000900 RID: 2304 RVA: 0x000302E8 File Offset: 0x0002E4E8
			// (set) Token: 0x06000901 RID: 2305 RVA: 0x0003031C File Offset: 0x0002E51C
			public unsafe Func<Task<bool>, Task> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<bool>, Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalExtensions.ObjectCompilerGeneratedNPrivateSealedFu1TaBo1prboFuTaitUnique.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000632 RID: 1586
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x04000633 RID: 1587
			private static readonly IntPtr NativeFieldInfoPtr_body;

			// Token: 0x04000634 RID: 1588
			private static readonly IntPtr NativeFieldInfoPtr_iterate;

			// Token: 0x04000635 RID: 1589
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x04000636 RID: 1590
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x04000637 RID: 1591
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000638 RID: 1592
			private static readonly IntPtr NativeMethodInfoPtr__WhileAsync_b__0_Internal_Task_0;

			// Token: 0x04000639 RID: 1593
			private static readonly IntPtr NativeMethodInfoPtr__WhileAsync_b__1_Internal_Task_Task_1_Boolean_0;

			// Token: 0x0400063A RID: 1594
			private static readonly IntPtr NativeMethodInfoPtr__WhileAsync_b__2_Internal_Task_Task_0;
		}

		// Token: 0x020000EF RID: 239
		private sealed class MethodInfoStoreGeneric_Safe_Public_Static_Task_1_T_Task_1_T_0<T>
		{
			// Token: 0x0400063B RID: 1595
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InternalExtensions.NativeMethodInfoPtr_Safe_Public_Static_Task_1_T_Task_1_T_0, Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F0 RID: 240
		private sealed class MethodInfoStoreGeneric_GetOrDefault_Public_Static_TValue_IDictionary_2_TKey_TValue_TKey_TValue_0<TKey, TValue>
		{
			// Token: 0x0400063C RID: 1596
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InternalExtensions.NativeMethodInfoPtr_GetOrDefault_Public_Static_TValue_IDictionary_2_TKey_TValue_TKey_TValue_0, Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			}))));
		}

		// Token: 0x020000F1 RID: 241
		private sealed class MethodInfoStoreGeneric_CollectionsEqual_Public_Static_Boolean_IEnumerable_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x0400063D RID: 1597
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InternalExtensions.NativeMethodInfoPtr_CollectionsEqual_Public_Static_Boolean_IEnumerable_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F2 RID: 242
		private sealed class MethodInfoStoreGeneric_OnSuccess_Public_Static_Task_1_TResult_Task_1_TIn_Func_2_Task_1_TIn_TResult_0<TIn, TResult>
		{
			// Token: 0x0400063E RID: 1598
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_1_TResult_Task_1_TIn_Func_2_Task_1_TIn_TResult_0, Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x020000F3 RID: 243
		private sealed class MethodInfoStoreGeneric_OnSuccess_Public_Static_Task_Task_1_TIn_Action_1_Task_1_TIn_0<TIn>
		{
			// Token: 0x0400063F RID: 1599
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_Task_1_TIn_Action_1_Task_1_TIn_0, Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TIn>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F4 RID: 244
		private sealed class MethodInfoStoreGeneric_OnSuccess_Public_Static_Task_1_TResult_Task_Func_2_Task_TResult_0<TResult>
		{
			// Token: 0x04000640 RID: 1600
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InternalExtensions.NativeMethodInfoPtr_OnSuccess_Public_Static_Task_1_TResult_Task_Func_2_Task_TResult_0, Il2CppClassPointerStore<InternalExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}
	}
}
