using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000598 RID: 1432
	public static class AsyncTaskCache : Object
	{
		// Token: 0x0600441A RID: 17434 RVA: 0x0016F64C File Offset: 0x0016D84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338045, XrefRangeEnd = 1338057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Task<int>> CreateInt32Tasks()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncTaskCache.NativeMethodInfoPtr_CreateInt32Tasks_Private_Static_Il2CppReferenceArray_1_Task_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task<int>>>(intPtr3) : null;
		}

		// Token: 0x0600441B RID: 17435 RVA: 0x0016F694 File Offset: 0x0016D894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338057, XrefRangeEnd = 1338059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> CreateCacheableTask<TResult>(TResult result)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TResult).IsValueType)
				{
					TResult tresult = result;
					intPtr = ((tresult is string) ? IL2CPP.ManagedStringToIl2Cpp(tresult as string) : IL2CPP.Il2CppObjectBaseToPtr(tresult as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref result;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AsyncTaskCache.MethodInfoStoreGeneric_CreateCacheableTask_Internal_Static_Task_1_TResult_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr4) : null;
			}
		}

		// Token: 0x0600441C RID: 17436 RVA: 0x0016F730 File Offset: 0x0016D930
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncTaskCache()
		{
			Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "AsyncTaskCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr);
			AsyncTaskCache.NativeFieldInfoPtr_TrueTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr, "TrueTask");
			AsyncTaskCache.NativeFieldInfoPtr_FalseTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr, "FalseTask");
			AsyncTaskCache.NativeFieldInfoPtr_Int32Tasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr, "Int32Tasks");
			AsyncTaskCache.NativeMethodInfoPtr_CreateInt32Tasks_Private_Static_Il2CppReferenceArray_1_Task_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr, 100672322);
			AsyncTaskCache.NativeMethodInfoPtr_CreateCacheableTask_Internal_Static_Task_1_TResult_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr, 100672323);
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x0000215C File Offset: 0x0000035C
		public AsyncTaskCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x0016F7C4 File Offset: 0x0016D9C4
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x0016F7EF File Offset: 0x0016D9EF
		public unsafe static Task<bool> TrueTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncTaskCache.NativeFieldInfoPtr_TrueTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncTaskCache.NativeFieldInfoPtr_TrueTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x0016F804 File Offset: 0x0016DA04
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x0016F82F File Offset: 0x0016DA2F
		public unsafe static Task<bool> FalseTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncTaskCache.NativeFieldInfoPtr_FalseTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncTaskCache.NativeFieldInfoPtr_FalseTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x0016F844 File Offset: 0x0016DA44
		// (set) Token: 0x06004423 RID: 17443 RVA: 0x0016F86F File Offset: 0x0016DA6F
		public unsafe static Il2CppReferenceArray<Task<int>> Int32Tasks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AsyncTaskCache.NativeFieldInfoPtr_Int32Tasks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task<int>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncTaskCache.NativeFieldInfoPtr_Int32Tasks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040038C3 RID: 14531
		private static readonly IntPtr NativeFieldInfoPtr_TrueTask;

		// Token: 0x040038C4 RID: 14532
		private static readonly IntPtr NativeFieldInfoPtr_FalseTask;

		// Token: 0x040038C5 RID: 14533
		private static readonly IntPtr NativeFieldInfoPtr_Int32Tasks;

		// Token: 0x040038C6 RID: 14534
		private static readonly IntPtr NativeMethodInfoPtr_CreateInt32Tasks_Private_Static_Il2CppReferenceArray_1_Task_1_Int32_0;

		// Token: 0x040038C7 RID: 14535
		private static readonly IntPtr NativeMethodInfoPtr_CreateCacheableTask_Internal_Static_Task_1_TResult_TResult_0;

		// Token: 0x02000599 RID: 1433
		private sealed class MethodInfoStoreGeneric_CreateCacheableTask_Internal_Static_Task_1_TResult_TResult_0<TResult>
		{
			// Token: 0x040038C8 RID: 14536
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AsyncTaskCache.NativeMethodInfoPtr_CreateCacheableTask_Internal_Static_Task_1_TResult_TResult_0, Il2CppClassPointerStore<AsyncTaskCache>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}
	}
}
