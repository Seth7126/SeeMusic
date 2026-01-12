using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002E8 RID: 744
	public class TaskFactory<TResult> : Object
	{
		// Token: 0x06002400 RID: 9216 RVA: 0x000CEB54 File Offset: 0x000CCD54
		[CallerCount(0)]
		public unsafe TaskFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x000CEBA0 File Offset: 0x000CCDA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298548, XrefRangeEnd = 1298553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskFactory(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_TaskCreationOptions_TaskContinuationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x000CEC48 File Offset: 0x000CCE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298553, XrefRangeEnd = 1298557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> StartNew(Func<Object, TResult> function, Object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x000CED18 File Offset: 0x000CCF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298557, XrefRangeEnd = 1298568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FromAsyncCoreLogic(IAsyncResult iar, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, Task<TResult> promise, bool requiresSynchronization)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endFunction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endAction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(promise);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiresSynchronization;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncCoreLogic_Private_Static_Void_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_Task_1_TResult_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x000CEDC0 File Offset: 0x000CCFC0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1298568, RefRangeEnd = 1298573, XrefRangeStart = 1298568, XrefRangeEnd = 1298568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> FromAsync(Func<AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beginMethod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endMethod);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr_FromAsync_Public_Task_1_TResult_Func_3_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x000CEE60 File Offset: 0x000CD060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298573, XrefRangeEnd = 1298610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromAsyncImpl(Func<AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, Object state, TaskCreationOptions creationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beginMethod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endFunction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endAction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_3_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_Object_TaskCreationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x000CEF1C File Offset: 0x000CD11C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298610, RefRangeEnd = 1298611, XrefRangeStart = 1298610, XrefRangeEnd = 1298610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> FromAsync<TArg1>(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endMethod, TArg1 arg1, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beginMethod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endMethod);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TArg1).IsValueType)
			{
				TArg1 targ = arg1;
				intPtr = ((targ is string) ? IL2CPP.ManagedStringToIl2Cpp(targ as string) : IL2CPP.Il2CppObjectBaseToPtr(targ as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg1;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TArg1>.MethodInfoStoreGeneric_FromAsync_Public_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_TArg1_Object_0.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr4) : null;
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x000CF010 File Offset: 0x000CD210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298611, XrefRangeEnd = 1298644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromAsyncImpl<TArg1>(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, TArg1 arg1, Object state, TaskCreationOptions creationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beginMethod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endFunction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endAction);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TArg1).IsValueType)
			{
				TArg1 targ = arg1;
				intPtr = ((targ is string) ? IL2CPP.ManagedStringToIl2Cpp(targ as string) : IL2CPP.Il2CppObjectBaseToPtr(targ as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg1;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TArg1>.MethodInfoStoreGeneric_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr4) : null;
		}

		// Token: 0x06002408 RID: 9224 RVA: 0x000CF120 File Offset: 0x000CD320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298644, XrefRangeEnd = 1298677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromAsyncImpl<TArg1, TArg2>(Func<TArg1, TArg2, AsyncCallback, Object, IAsyncResult> beginMethod, Func<IAsyncResult, TResult> endFunction, Action<IAsyncResult> endAction, TArg1 arg1, TArg2 arg2, Object state, TaskCreationOptions creationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(beginMethod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endFunction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endAction);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TArg1).IsValueType)
			{
				TArg1 targ = arg1;
				intPtr = ((targ is string) ? IL2CPP.ManagedStringToIl2Cpp(targ as string) : IL2CPP.Il2CppObjectBaseToPtr(targ as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg1;
			}
			ptr2 = intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TArg2).IsValueType)
			{
				TArg2 targ2 = arg2;
				intPtr2 = ((targ2 is string) ? IL2CPP.ManagedStringToIl2Cpp(targ2 as string) : IL2CPP.Il2CppObjectBaseToPtr(targ2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref arg2;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TArg1>.MethodInfoStoreGeneric_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0<TArg2>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr3;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr5) : null;
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x000CF288 File Offset: 0x000CD488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298685, RefRangeEnd = 1298686, XrefRangeStart = 1298677, XrefRangeEnd = 1298685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromAsyncTrim<TInstance, TArgs>(TInstance thisRef, TArgs args, Func<TInstance, TArgs, AsyncCallback, Object, IAsyncResult> beginMethod, Func<TInstance, IAsyncResult, TResult> endMethod) where TInstance : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TInstance).IsValueType)
				{
					TInstance tinstance = thisRef;
					intPtr = ((tinstance is string) ? IL2CPP.ManagedStringToIl2Cpp(tinstance as string) : IL2CPP.Il2CppObjectBaseToPtr(tinstance as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref thisRef;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TArgs).IsValueType)
			{
				TArgs targs = args;
				intPtr2 = ((targs is string) ? IL2CPP.ManagedStringToIl2Cpp(targs as string) : IL2CPP.Il2CppObjectBaseToPtr(targs as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref args;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(beginMethod);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endMethod);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TInstance>.MethodInfoStoreGeneric_FromAsyncTrim_Internal_Static_Task_1_TResult_TInstance_TArgs_Func_5_TInstance_TArgs_AsyncCallback_Object_IAsyncResult_Func_3_TInstance_IAsyncResult_TResult_0<TArgs>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr3;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr5) : null;
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x000CF3AC File Offset: 0x000CD5AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298686, XrefRangeEnd = 1298695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> CreateCanceledTask(TaskContinuationOptions continuationOptions, CancellationToken ct)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continuationOptions;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ct));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.NativeMethodInfoPtr_CreateCanceledTask_Private_Static_Task_1_TResult_TaskContinuationOptions_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x000CF424 File Offset: 0x000CD624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298695, XrefRangeEnd = 1298702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> ContinueWhenAllImpl<TAntecedentResult>(Il2CppReferenceArray<Task<TAntecedentResult>> tasks, Func<Il2CppReferenceArray<Task<TAntecedentResult>>, TResult> continuationFunction, TaskContinuationOptions continuationOptions, CancellationToken cancellationToken, TaskScheduler scheduler)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuationFunction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TAntecedentResult>.MethodInfoStoreGeneric_ContinueWhenAllImpl_Internal_Static_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_TaskContinuationOptions_CancellationToken_TaskScheduler_0.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x000CF4E4 File Offset: 0x000CD6E4
		// Note: this type is marked as 'beforefieldinit'.
		static TaskFactory()
		{
			Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskFactory`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr);
			TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultCancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "m_defaultCancellationToken");
			TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultScheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "m_defaultScheduler");
			TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultCreationOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "m_defaultCreationOptions");
			TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultContinuationOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "m_defaultContinuationOptions");
			TaskFactory<TResult>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668550);
			TaskFactory<TResult>.NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_TaskCreationOptions_TaskContinuationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668551);
			TaskFactory<TResult>.NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668552);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncCoreLogic_Private_Static_Void_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_Task_1_TResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668553);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsync_Public_Task_1_TResult_Func_3_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668554);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_3_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_Object_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668555);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsync_Public_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_TArg1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668556);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668557);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668558);
			TaskFactory<TResult>.NativeMethodInfoPtr_FromAsyncTrim_Internal_Static_Task_1_TResult_TInstance_TArgs_Func_5_TInstance_TArgs_AsyncCallback_Object_IAsyncResult_Func_3_TInstance_IAsyncResult_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668559);
			TaskFactory<TResult>.NativeMethodInfoPtr_CreateCanceledTask_Private_Static_Task_1_TResult_TaskContinuationOptions_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668560);
			TaskFactory<TResult>.NativeMethodInfoPtr_ContinueWhenAllImpl_Internal_Static_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_TaskContinuationOptions_CancellationToken_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, 100668561);
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x000CF690 File Offset: 0x000CD890
		// (set) Token: 0x0600240F RID: 9231 RVA: 0x000CF6C2 File Offset: 0x000CD8C2
		public CancellationToken m_defaultCancellationToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultCancellationToken);
				return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultCancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x000CF6F8 File Offset: 0x000CD8F8
		// (set) Token: 0x06002411 RID: 9233 RVA: 0x000CF72C File Offset: 0x000CD92C
		public unsafe TaskScheduler m_defaultScheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultScheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultScheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002412 RID: 9234 RVA: 0x000CF754 File Offset: 0x000CD954
		// (set) Token: 0x06002413 RID: 9235 RVA: 0x000CF77C File Offset: 0x000CD97C
		public unsafe TaskCreationOptions m_defaultCreationOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultCreationOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultCreationOptions)) = value;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x000CF7A0 File Offset: 0x000CD9A0
		// (set) Token: 0x06002415 RID: 9237 RVA: 0x000CF7C8 File Offset: 0x000CD9C8
		public unsafe TaskContinuationOptions m_defaultContinuationOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultContinuationOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.NativeFieldInfoPtr_m_defaultContinuationOptions)) = value;
			}
		}

		// Token: 0x04002126 RID: 8486
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultCancellationToken;

		// Token: 0x04002127 RID: 8487
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultScheduler;

		// Token: 0x04002128 RID: 8488
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultCreationOptions;

		// Token: 0x04002129 RID: 8489
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultContinuationOptions;

		// Token: 0x0400212A RID: 8490
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400212B RID: 8491
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_TaskCreationOptions_TaskContinuationOptions_TaskScheduler_0;

		// Token: 0x0400212C RID: 8492
		private static readonly IntPtr NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0;

		// Token: 0x0400212D RID: 8493
		private static readonly IntPtr NativeMethodInfoPtr_FromAsyncCoreLogic_Private_Static_Void_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_Task_1_TResult_Boolean_0;

		// Token: 0x0400212E RID: 8494
		private static readonly IntPtr NativeMethodInfoPtr_FromAsync_Public_Task_1_TResult_Func_3_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Object_0;

		// Token: 0x0400212F RID: 8495
		private static readonly IntPtr NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_3_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_Object_TaskCreationOptions_0;

		// Token: 0x04002130 RID: 8496
		private static readonly IntPtr NativeMethodInfoPtr_FromAsync_Public_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_TArg1_Object_0;

		// Token: 0x04002131 RID: 8497
		private static readonly IntPtr NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0;

		// Token: 0x04002132 RID: 8498
		private static readonly IntPtr NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0;

		// Token: 0x04002133 RID: 8499
		private static readonly IntPtr NativeMethodInfoPtr_FromAsyncTrim_Internal_Static_Task_1_TResult_TInstance_TArgs_Func_5_TInstance_TArgs_AsyncCallback_Object_IAsyncResult_Func_3_TInstance_IAsyncResult_TResult_0;

		// Token: 0x04002134 RID: 8500
		private static readonly IntPtr NativeMethodInfoPtr_CreateCanceledTask_Private_Static_Task_1_TResult_TaskContinuationOptions_CancellationToken_0;

		// Token: 0x04002135 RID: 8501
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWhenAllImpl_Internal_Static_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_TaskContinuationOptions_CancellationToken_TaskScheduler_0;

		// Token: 0x020002E9 RID: 745
		public sealed class FromAsyncTrimPromise<TInstance> : Task<TResult> where TInstance : class
		{
			// Token: 0x06002416 RID: 9238 RVA: 0x000CF7EC File Offset: 0x000CD9EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298524, XrefRangeEnd = 1298526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FromAsyncTrimPromise(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TInstance).IsValueType)
					{
						TInstance tinstance = thisRef;
						intPtr = ((tinstance is string) ? IL2CPP.ManagedStringToIl2Cpp(tinstance as string) : IL2CPP.Il2CppObjectBaseToPtr(tinstance as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref thisRef;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endMethod);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeMethodInfoPtr__ctor_Internal_Void_TInstance_Func_3_TInstance_IAsyncResult_TResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x06002417 RID: 9239 RVA: 0x000CF8A4 File Offset: 0x000CDAA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298526, XrefRangeEnd = 1298536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void CompleteFromAsyncResult(IAsyncResult asyncResult)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeMethodInfoPtr_CompleteFromAsyncResult_Internal_Static_Void_IAsyncResult_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002418 RID: 9240 RVA: 0x000CF8F0 File Offset: 0x000CDAF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298536, XrefRangeEnd = 1298539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Complete(TInstance thisRef, Func<TInstance, IAsyncResult, TResult> endMethod, IAsyncResult asyncResult, bool requiresSynchronization)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TInstance).IsValueType)
					{
						TInstance tinstance = thisRef;
						intPtr = ((tinstance is string) ? IL2CPP.ManagedStringToIl2Cpp(tinstance as string) : IL2CPP.Il2CppObjectBaseToPtr(tinstance as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref thisRef;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(endMethod);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asyncResult);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiresSynchronization;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeMethodInfoPtr_Complete_Internal_Void_TInstance_Func_3_TInstance_IAsyncResult_TResult_IAsyncResult_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x06002419 RID: 9241 RVA: 0x000CF9CC File Offset: 0x000CDBCC
			// Note: this type is marked as 'beforefieldinit'.
			static FromAsyncTrimPromise()
			{
				Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "FromAsyncTrimPromise`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInstance>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr);
				TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_s_completeFromAsyncResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr, "s_completeFromAsyncResult");
				TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_m_thisRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr, "m_thisRef");
				TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_m_endMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr, "m_endMethod");
				TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeMethodInfoPtr__ctor_Internal_Void_TInstance_Func_3_TInstance_IAsyncResult_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr, 100668562);
				TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeMethodInfoPtr_CompleteFromAsyncResult_Internal_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr, 100668563);
				TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeMethodInfoPtr_Complete_Internal_Void_TInstance_Func_3_TInstance_IAsyncResult_TResult_IAsyncResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>>.NativeClassPtr, 100668564);
			}

			// Token: 0x0600241A RID: 9242 RVA: 0x000C8C9A File Offset: 0x000C6E9A
			public FromAsyncTrimPromise(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x0600241B RID: 9243 RVA: 0x000CFABC File Offset: 0x000CDCBC
			// (set) Token: 0x0600241C RID: 9244 RVA: 0x000CFAE7 File Offset: 0x000CDCE7
			public unsafe static AsyncCallback s_completeFromAsyncResult
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_s_completeFromAsyncResult, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_s_completeFromAsyncResult, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x0600241D RID: 9245 RVA: 0x000CFAFC File Offset: 0x000CDCFC
			// (set) Token: 0x0600241E RID: 9246 RVA: 0x000CFB28 File Offset: 0x000CDD28
			public unsafe TInstance m_thisRef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_m_thisRef);
					return IL2CPP.PointerToValueGeneric<TInstance>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_m_thisRef);
					Type typeFromHandle = typeof(TInstance);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x1700071A RID: 1818
			// (get) Token: 0x0600241F RID: 9247 RVA: 0x000CFBE4 File Offset: 0x000CDDE4
			// (set) Token: 0x06002420 RID: 9248 RVA: 0x000CFC18 File Offset: 0x000CDE18
			public unsafe Func<TInstance, IAsyncResult, TResult> m_endMethod
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_m_endMethod);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TInstance, IAsyncResult, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.FromAsyncTrimPromise<TInstance>.NativeFieldInfoPtr_m_endMethod), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002136 RID: 8502
			private static readonly IntPtr NativeFieldInfoPtr_s_completeFromAsyncResult;

			// Token: 0x04002137 RID: 8503
			private static readonly IntPtr NativeFieldInfoPtr_m_thisRef;

			// Token: 0x04002138 RID: 8504
			private static readonly IntPtr NativeFieldInfoPtr_m_endMethod;

			// Token: 0x04002139 RID: 8505
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TInstance_Func_3_TInstance_IAsyncResult_TResult_0;

			// Token: 0x0400213A RID: 8506
			private static readonly IntPtr NativeMethodInfoPtr_CompleteFromAsyncResult_Internal_Static_Void_IAsyncResult_0;

			// Token: 0x0400213B RID: 8507
			private static readonly IntPtr NativeMethodInfoPtr_Complete_Internal_Void_TInstance_Func_3_TInstance_IAsyncResult_TResult_IAsyncResult_Boolean_0;
		}

		// Token: 0x020002EA RID: 746
		[ObfuscatedName("System.Threading.Tasks.TaskFactory`1/<>c__DisplayClass35_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique : Object
		{
			// Token: 0x06002421 RID: 9249 RVA: 0x000CFC40 File Offset: 0x000CDE40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002422 RID: 9250 RVA: 0x000CFC8C File Offset: 0x000CDE8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298539, XrefRangeEnd = 1298542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FromAsyncImpl_b__0(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002423 RID: 9251 RVA: 0x000CFCE8 File Offset: 0x000CDEE8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique()
			{
				Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "<>c__DisplayClass35_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr);
				TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_endFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr, "endFunction");
				TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_endAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr, "endAction");
				TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_promise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr, "promise");
				TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr, 100668566);
				TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique>.NativeClassPtr, 100668567);
			}

			// Token: 0x06002424 RID: 9252 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700071B RID: 1819
			// (get) Token: 0x06002425 RID: 9253 RVA: 0x000CFDB4 File Offset: 0x000CDFB4
			// (set) Token: 0x06002426 RID: 9254 RVA: 0x000CFDE8 File Offset: 0x000CDFE8
			public unsafe Func<IAsyncResult, TResult> endFunction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_endFunction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAsyncResult, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_endFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700071C RID: 1820
			// (get) Token: 0x06002427 RID: 9255 RVA: 0x000CFE10 File Offset: 0x000CE010
			// (set) Token: 0x06002428 RID: 9256 RVA: 0x000CFE44 File Offset: 0x000CE044
			public unsafe Action<IAsyncResult> endAction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_endAction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_endAction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700071D RID: 1821
			// (get) Token: 0x06002429 RID: 9257 RVA: 0x000CFE6C File Offset: 0x000CE06C
			// (set) Token: 0x0600242A RID: 9258 RVA: 0x000CFEA0 File Offset: 0x000CE0A0
			public unsafe Task<TResult> promise
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_promise);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.ObjectCompilerGeneratedNPrivateSealedFu2IATRenAc1TaIAenUnique.NativeFieldInfoPtr_promise), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400213C RID: 8508
			private static readonly IntPtr NativeFieldInfoPtr_endFunction;

			// Token: 0x0400213D RID: 8509
			private static readonly IntPtr NativeFieldInfoPtr_endAction;

			// Token: 0x0400213E RID: 8510
			private static readonly IntPtr NativeFieldInfoPtr_promise;

			// Token: 0x0400213F RID: 8511
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002140 RID: 8512
			private static readonly IntPtr NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0;
		}

		// Token: 0x020002EB RID: 747
		[ObfuscatedName("System.Threading.Tasks.TaskFactory`1/<>c__DisplayClass38_0`1")]
		public sealed class __c__DisplayClass38_0<TArg1> : Object
		{
			// Token: 0x0600242B RID: 9259 RVA: 0x000CFEC8 File Offset: 0x000CE0C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass38_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600242C RID: 9260 RVA: 0x000CFF14 File Offset: 0x000CE114
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298542, XrefRangeEnd = 1298545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FromAsyncImpl_b__0(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600242D RID: 9261 RVA: 0x000CFF70 File Offset: 0x000CE170
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass38_0()
			{
				Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "<>c__DisplayClass38_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr);
				TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_endFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr, "endFunction");
				TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_endAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr, "endAction");
				TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_promise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr, "promise");
				TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr, 100668568);
				TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>>.NativeClassPtr, 100668569);
			}

			// Token: 0x0600242E RID: 9262 RVA: 0x0000215C File Offset: 0x0000035C
			public __c__DisplayClass38_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700071E RID: 1822
			// (get) Token: 0x0600242F RID: 9263 RVA: 0x000D004C File Offset: 0x000CE24C
			// (set) Token: 0x06002430 RID: 9264 RVA: 0x000D0080 File Offset: 0x000CE280
			public unsafe Func<IAsyncResult, TResult> endFunction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_endFunction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAsyncResult, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_endFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700071F RID: 1823
			// (get) Token: 0x06002431 RID: 9265 RVA: 0x000D00A8 File Offset: 0x000CE2A8
			// (set) Token: 0x06002432 RID: 9266 RVA: 0x000D00DC File Offset: 0x000CE2DC
			public unsafe Action<IAsyncResult> endAction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_endAction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_endAction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000720 RID: 1824
			// (get) Token: 0x06002433 RID: 9267 RVA: 0x000D0104 File Offset: 0x000CE304
			// (set) Token: 0x06002434 RID: 9268 RVA: 0x000D0138 File Offset: 0x000CE338
			public unsafe Task<TResult> promise
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_promise);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass38_0<TArg1>.NativeFieldInfoPtr_promise), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002141 RID: 8513
			private static readonly IntPtr NativeFieldInfoPtr_endFunction;

			// Token: 0x04002142 RID: 8514
			private static readonly IntPtr NativeFieldInfoPtr_endAction;

			// Token: 0x04002143 RID: 8515
			private static readonly IntPtr NativeFieldInfoPtr_promise;

			// Token: 0x04002144 RID: 8516
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002145 RID: 8517
			private static readonly IntPtr NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0;
		}

		// Token: 0x020002EC RID: 748
		[ObfuscatedName("System.Threading.Tasks.TaskFactory`1/<>c__DisplayClass41_0`2")]
		public sealed class __c__DisplayClass41_0<TArg1, TArg2> : Object
		{
			// Token: 0x06002435 RID: 9269 RVA: 0x000D0160 File Offset: 0x000CE360
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass41_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002436 RID: 9270 RVA: 0x000D01AC File Offset: 0x000CE3AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298545, XrefRangeEnd = 1298548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FromAsyncImpl_b__0(IAsyncResult iar)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(iar);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002437 RID: 9271 RVA: 0x000D0208 File Offset: 0x000CE408
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass41_0()
			{
				Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskFactory<TResult>>.NativeClassPtr, "<>c__DisplayClass41_0`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg2>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr);
				TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_endFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr, "endFunction");
				TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_endAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr, "endAction");
				TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_promise = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr, "promise");
				TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr, 100668570);
				TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>>.NativeClassPtr, 100668571);
			}

			// Token: 0x06002438 RID: 9272 RVA: 0x0000215C File Offset: 0x0000035C
			public __c__DisplayClass41_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000721 RID: 1825
			// (get) Token: 0x06002439 RID: 9273 RVA: 0x000D02F8 File Offset: 0x000CE4F8
			// (set) Token: 0x0600243A RID: 9274 RVA: 0x000D032C File Offset: 0x000CE52C
			public unsafe Func<IAsyncResult, TResult> endFunction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_endFunction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IAsyncResult, TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_endFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000722 RID: 1826
			// (get) Token: 0x0600243B RID: 9275 RVA: 0x000D0354 File Offset: 0x000CE554
			// (set) Token: 0x0600243C RID: 9276 RVA: 0x000D0388 File Offset: 0x000CE588
			public unsafe Action<IAsyncResult> endAction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_endAction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IAsyncResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_endAction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000723 RID: 1827
			// (get) Token: 0x0600243D RID: 9277 RVA: 0x000D03B0 File Offset: 0x000CE5B0
			// (set) Token: 0x0600243E RID: 9278 RVA: 0x000D03E4 File Offset: 0x000CE5E4
			public unsafe Task<TResult> promise
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_promise);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory<TResult>.__c__DisplayClass41_0<TArg1, TArg2>.NativeFieldInfoPtr_promise), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002146 RID: 8518
			private static readonly IntPtr NativeFieldInfoPtr_endFunction;

			// Token: 0x04002147 RID: 8519
			private static readonly IntPtr NativeFieldInfoPtr_endAction;

			// Token: 0x04002148 RID: 8520
			private static readonly IntPtr NativeFieldInfoPtr_promise;

			// Token: 0x04002149 RID: 8521
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400214A RID: 8522
			private static readonly IntPtr NativeMethodInfoPtr__FromAsyncImpl_b__0_Internal_Void_IAsyncResult_0;
		}

		// Token: 0x020002ED RID: 749
		private sealed class MethodInfoStoreGeneric_FromAsync_Public_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_TArg1_Object_0
		{
			// Token: 0x0400214B RID: 8523
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory<TArg1>.NativeMethodInfoPtr_FromAsync_Public_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_TArg1_Object_0, Il2CppClassPointerStore<TaskFactory<TArg1>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)) }))));
		}

		// Token: 0x020002EE RID: 750
		private sealed class MethodInfoStoreGeneric_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0
		{
			// Token: 0x0400214C RID: 8524
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory<TArg1>.NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0, Il2CppClassPointerStore<TaskFactory<TArg1>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)) }))));
		}

		// Token: 0x020002EF RID: 751
		private sealed class MethodInfoStoreGeneric_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0<TArg2>
		{
			// Token: 0x0400214D RID: 8525
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory<TArg1>.NativeMethodInfoPtr_FromAsyncImpl_Internal_Static_Task_1_TResult_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Func_2_IAsyncResult_TResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0, Il2CppClassPointerStore<TaskFactory<TArg1>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg2>.NativeClassPtr))
			}))));
		}

		// Token: 0x020002F0 RID: 752
		private sealed class MethodInfoStoreGeneric_FromAsyncTrim_Internal_Static_Task_1_TResult_TInstance_TArgs_Func_5_TInstance_TArgs_AsyncCallback_Object_IAsyncResult_Func_3_TInstance_IAsyncResult_TResult_0<TArgs>
		{
			// Token: 0x0400214E RID: 8526
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory<TInstance>.NativeMethodInfoPtr_FromAsyncTrim_Internal_Static_Task_1_TResult_TInstance_TArgs_Func_5_TInstance_TArgs_AsyncCallback_Object_IAsyncResult_Func_3_TInstance_IAsyncResult_TResult_0, Il2CppClassPointerStore<TaskFactory<TInstance>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TInstance>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArgs>.NativeClassPtr))
			}))));
		}

		// Token: 0x020002F1 RID: 753
		private sealed class MethodInfoStoreGeneric_ContinueWhenAllImpl_Internal_Static_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_TaskContinuationOptions_CancellationToken_TaskScheduler_0
		{
			// Token: 0x0400214F RID: 8527
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory<TAntecedentResult>.NativeMethodInfoPtr_ContinueWhenAllImpl_Internal_Static_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_TaskContinuationOptions_CancellationToken_TaskScheduler_0, Il2CppClassPointerStore<TaskFactory<TAntecedentResult>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAntecedentResult>.NativeClassPtr)) }))));
		}
	}
}
