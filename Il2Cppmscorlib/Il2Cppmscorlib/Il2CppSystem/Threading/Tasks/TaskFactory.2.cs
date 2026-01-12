using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000322 RID: 802
	public class TaskFactory : Object
	{
		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x000DA7E0 File Offset: 0x000D89E0
		public unsafe TaskScheduler DefaultScheduler
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1302135, RefRangeEnd = 1302136, XrefRangeStart = 1302131, XrefRangeEnd = 1302135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_get_DefaultScheduler_Private_get_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x000DA838 File Offset: 0x000D8A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302136, XrefRangeEnd = 1302139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x000DA884 File Offset: 0x000D8A84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302142, RefRangeEnd = 1302143, XrefRangeStart = 1302139, XrefRangeEnd = 1302142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskFactory(CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_TaskCreationOptions_TaskContinuationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x000DA92C File Offset: 0x000D8B2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302143, RefRangeEnd = 1302144, XrefRangeStart = 1302143, XrefRangeEnd = 1302143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckCreationOptions(TaskCreationOptions creationOptions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref creationOptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_CheckCreationOptions_Internal_Static_Void_TaskCreationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x000DA974 File Offset: 0x000D8B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302144, XrefRangeEnd = 1302155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task StartNew(Action action, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_Action_CancellationToken_TaskCreationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000DAA2C File Offset: 0x000D8C2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1302166, RefRangeEnd = 1302169, XrefRangeStart = 1302155, XrefRangeEnd = 1302166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task StartNew(Action<Object> action, Object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_Action_1_Object_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x000DAAFC File Offset: 0x000D8CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302173, RefRangeEnd = 1302174, XrefRangeStart = 1302169, XrefRangeEnd = 1302173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> StartNew<TResult>(Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_StartNew_Public_Task_1_TResult_Func_1_TResult_CancellationToken_TaskCreationOptions_TaskScheduler_0<TResult>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000DABB4 File Offset: 0x000D8DB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302178, RefRangeEnd = 1302179, XrefRangeStart = 1302174, XrefRangeEnd = 1302178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> StartNew<TResult>(Func<Object, TResult> function, Object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, TaskScheduler scheduler)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0<TResult>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000DAC84 File Offset: 0x000D8E84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302179, RefRangeEnd = 1302180, XrefRangeStart = 1302179, XrefRangeEnd = 1302179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FromAsync<TArg1>(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, Object state)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_0<TArg1>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task>(intPtr4) : null;
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x000DAD78 File Offset: 0x000D8F78
		[CallerCount(0)]
		public unsafe Task FromAsync<TArg1>(Func<TArg1, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, Object state, TaskCreationOptions creationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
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
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0<TArg1>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task>(intPtr4) : null;
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x000DAE80 File Offset: 0x000D9080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302180, RefRangeEnd = 1302181, XrefRangeStart = 1302180, XrefRangeEnd = 1302180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FromAsync<TArg1, TArg2>(Func<TArg1, TArg2, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg2 arg2, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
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
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_0<TArg1, TArg2>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr3;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Task>(intPtr5) : null;
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000DAFCC File Offset: 0x000D91CC
		[CallerCount(0)]
		public unsafe Task FromAsync<TArg1, TArg2>(Func<TArg1, TArg2, AsyncCallback, Object, IAsyncResult> beginMethod, Action<IAsyncResult> endMethod, TArg1 arg1, TArg2 arg2, Object state, TaskCreationOptions creationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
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
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0<TArg1, TArg2>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr3;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Task>(intPtr5) : null;
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x000DB128 File Offset: 0x000D9328
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1302181, RefRangeEnd = 1302184, XrefRangeStart = 1302181, XrefRangeEnd = 1302181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckFromAsyncOptions(TaskCreationOptions creationOptions, bool hasBeginMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref creationOptions;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasBeginMethod;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_CheckFromAsyncOptions_Internal_Static_Void_TaskCreationOptions_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x000DB180 File Offset: 0x000D9380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302184, XrefRangeEnd = 1302190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppReferenceArray<Task<T>>> CommonCWAllLogic<T>(Il2CppReferenceArray<Task<T>> tasksCopy)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasksCopy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_CommonCWAllLogic_Internal_Static_Task_1_Il2CppReferenceArray_1_Task_1_T_Il2CppReferenceArray_1_Task_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<Task<T>>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x000DB1E0 File Offset: 0x000D93E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1302191, RefRangeEnd = 1302192, XrefRangeStart = 1302190, XrefRangeEnd = 1302191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> ContinueWhenAll<TAntecedentResult, TResult>(Il2CppReferenceArray<Task<TAntecedentResult>> tasks, Func<Il2CppReferenceArray<Task<TAntecedentResult>>, TResult> continuationFunction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuationFunction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_ContinueWhenAll_Public_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_0<TAntecedentResult, TResult>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x000DB268 File Offset: 0x000D9468
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1302213, RefRangeEnd = 1302215, XrefRangeStart = 1302192, XrefRangeEnd = 1302213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Task> CommonCWAnyLogic(IList<Task> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_CommonCWAnyLogic_Internal_Static_Task_1_Task_IList_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task>>(intPtr3) : null;
			}
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000DB2C8 File Offset: 0x000D94C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302215, XrefRangeEnd = 1302220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Task<TResult>> CheckMultiContinuationTasksAndCopy<TResult>(Il2CppReferenceArray<Task<TResult>> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.MethodInfoStoreGeneric_CheckMultiContinuationTasksAndCopy_Internal_Static_Il2CppReferenceArray_1_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task<TResult>>>(intPtr3) : null;
			}
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x000DB328 File Offset: 0x000D9528
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1302220, RefRangeEnd = 1302222, XrefRangeStart = 1302220, XrefRangeEnd = 1302220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckMultiTaskContinuationOptions(TaskContinuationOptions continuationOptions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continuationOptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.NativeMethodInfoPtr_CheckMultiTaskContinuationOptions_Internal_Static_Void_TaskContinuationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x000DB370 File Offset: 0x000D9570
		// Note: this type is marked as 'beforefieldinit'.
		static TaskFactory()
		{
			Il2CppClassPointerStore<TaskFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "TaskFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr);
			TaskFactory.NativeFieldInfoPtr_m_defaultCancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, "m_defaultCancellationToken");
			TaskFactory.NativeFieldInfoPtr_m_defaultScheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, "m_defaultScheduler");
			TaskFactory.NativeFieldInfoPtr_m_defaultCreationOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, "m_defaultCreationOptions");
			TaskFactory.NativeFieldInfoPtr_m_defaultContinuationOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, "m_defaultContinuationOptions");
			TaskFactory.NativeMethodInfoPtr_get_DefaultScheduler_Private_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668828);
			TaskFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668829);
			TaskFactory.NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_TaskCreationOptions_TaskContinuationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668830);
			TaskFactory.NativeMethodInfoPtr_CheckCreationOptions_Internal_Static_Void_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668831);
			TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_Action_CancellationToken_TaskCreationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668832);
			TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_Action_1_Object_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668833);
			TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_1_TResult_CancellationToken_TaskCreationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668834);
			TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668835);
			TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668836);
			TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668837);
			TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668838);
			TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668839);
			TaskFactory.NativeMethodInfoPtr_CheckFromAsyncOptions_Internal_Static_Void_TaskCreationOptions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668840);
			TaskFactory.NativeMethodInfoPtr_CommonCWAllLogic_Internal_Static_Task_1_Il2CppReferenceArray_1_Task_1_T_Il2CppReferenceArray_1_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668841);
			TaskFactory.NativeMethodInfoPtr_ContinueWhenAll_Public_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668842);
			TaskFactory.NativeMethodInfoPtr_CommonCWAnyLogic_Internal_Static_Task_1_Task_IList_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668843);
			TaskFactory.NativeMethodInfoPtr_CheckMultiContinuationTasksAndCopy_Internal_Static_Il2CppReferenceArray_1_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668844);
			TaskFactory.NativeMethodInfoPtr_CheckMultiTaskContinuationOptions_Internal_Static_Void_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, 100668845);
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x0000215C File Offset: 0x0000035C
		public TaskFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x000DB558 File Offset: 0x000D9758
		// (set) Token: 0x06002655 RID: 9813 RVA: 0x000DB58A File Offset: 0x000D978A
		public CancellationToken m_defaultCancellationToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultCancellationToken);
				return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultCancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x000DB5C0 File Offset: 0x000D97C0
		// (set) Token: 0x06002657 RID: 9815 RVA: 0x000DB5F4 File Offset: 0x000D97F4
		public unsafe TaskScheduler m_defaultScheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultScheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultScheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x000DB61C File Offset: 0x000D981C
		// (set) Token: 0x06002659 RID: 9817 RVA: 0x000DB644 File Offset: 0x000D9844
		public unsafe TaskCreationOptions m_defaultCreationOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultCreationOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultCreationOptions)) = value;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x000DB668 File Offset: 0x000D9868
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x000DB690 File Offset: 0x000D9890
		public unsafe TaskContinuationOptions m_defaultContinuationOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultContinuationOptions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.NativeFieldInfoPtr_m_defaultContinuationOptions)) = value;
			}
		}

		// Token: 0x040022DB RID: 8923
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultCancellationToken;

		// Token: 0x040022DC RID: 8924
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultScheduler;

		// Token: 0x040022DD RID: 8925
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultCreationOptions;

		// Token: 0x040022DE RID: 8926
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultContinuationOptions;

		// Token: 0x040022DF RID: 8927
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultScheduler_Private_get_TaskScheduler_0;

		// Token: 0x040022E0 RID: 8928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040022E1 RID: 8929
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CancellationToken_TaskCreationOptions_TaskContinuationOptions_TaskScheduler_0;

		// Token: 0x040022E2 RID: 8930
		private static readonly IntPtr NativeMethodInfoPtr_CheckCreationOptions_Internal_Static_Void_TaskCreationOptions_0;

		// Token: 0x040022E3 RID: 8931
		private static readonly IntPtr NativeMethodInfoPtr_StartNew_Public_Task_Action_CancellationToken_TaskCreationOptions_TaskScheduler_0;

		// Token: 0x040022E4 RID: 8932
		private static readonly IntPtr NativeMethodInfoPtr_StartNew_Public_Task_Action_1_Object_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0;

		// Token: 0x040022E5 RID: 8933
		private static readonly IntPtr NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_1_TResult_CancellationToken_TaskCreationOptions_TaskScheduler_0;

		// Token: 0x040022E6 RID: 8934
		private static readonly IntPtr NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0;

		// Token: 0x040022E7 RID: 8935
		private static readonly IntPtr NativeMethodInfoPtr_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_0;

		// Token: 0x040022E8 RID: 8936
		private static readonly IntPtr NativeMethodInfoPtr_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0;

		// Token: 0x040022E9 RID: 8937
		private static readonly IntPtr NativeMethodInfoPtr_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_0;

		// Token: 0x040022EA RID: 8938
		private static readonly IntPtr NativeMethodInfoPtr_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0;

		// Token: 0x040022EB RID: 8939
		private static readonly IntPtr NativeMethodInfoPtr_CheckFromAsyncOptions_Internal_Static_Void_TaskCreationOptions_Boolean_0;

		// Token: 0x040022EC RID: 8940
		private static readonly IntPtr NativeMethodInfoPtr_CommonCWAllLogic_Internal_Static_Task_1_Il2CppReferenceArray_1_Task_1_T_Il2CppReferenceArray_1_Task_1_T_0;

		// Token: 0x040022ED RID: 8941
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWhenAll_Public_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_0;

		// Token: 0x040022EE RID: 8942
		private static readonly IntPtr NativeMethodInfoPtr_CommonCWAnyLogic_Internal_Static_Task_1_Task_IList_1_Task_0;

		// Token: 0x040022EF RID: 8943
		private static readonly IntPtr NativeMethodInfoPtr_CheckMultiContinuationTasksAndCopy_Internal_Static_Il2CppReferenceArray_1_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0;

		// Token: 0x040022F0 RID: 8944
		private static readonly IntPtr NativeMethodInfoPtr_CheckMultiTaskContinuationOptions_Internal_Static_Void_TaskContinuationOptions_0;

		// Token: 0x02000323 RID: 803
		public sealed class CompleteOnCountdownPromise<T> : Task<Il2CppReferenceArray<Task<T>>>
		{
			// Token: 0x0600265C RID: 9820 RVA: 0x000DB6B4 File Offset: 0x000D98B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302041, XrefRangeEnd = 1302055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CompleteOnCountdownPromise(Il2CppReferenceArray<Task<T>> tasksCopy)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasksCopy);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600265D RID: 9821 RVA: 0x000DB718 File Offset: 0x000D9918
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302055, XrefRangeEnd = 1302074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke(Task completingTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170007AE RID: 1966
			// (get) Token: 0x0600265E RID: 9822 RVA: 0x000DB774 File Offset: 0x000D9974
			public unsafe bool InvokeMayRunArbitraryCode
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170007AF RID: 1967
			// (get) Token: 0x0600265F RID: 9823 RVA: 0x000DB7C4 File Offset: 0x000D99C4
			public unsafe override bool ShouldNotifyDebuggerOfWaitCompletion
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1302074, XrefRangeEnd = 1302076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002660 RID: 9824 RVA: 0x000DB814 File Offset: 0x000D9A14
			// Note: this type is marked as 'beforefieldinit'.
			static CompleteOnCountdownPromise()
			{
				Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, "CompleteOnCountdownPromise`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr);
				TaskFactory.CompleteOnCountdownPromise<T>.NativeFieldInfoPtr__tasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr, "_tasks");
				TaskFactory.CompleteOnCountdownPromise<T>.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr, "_count");
				TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr, 100668846);
				TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr, 100668847);
				TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr, 100668848);
				TaskFactory.CompleteOnCountdownPromise<T>.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnCountdownPromise<T>>.NativeClassPtr, 100668849);
			}

			// Token: 0x06002661 RID: 9825 RVA: 0x000DB8F2 File Offset: 0x000D9AF2
			public CompleteOnCountdownPromise(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007AC RID: 1964
			// (get) Token: 0x06002662 RID: 9826 RVA: 0x000DB8FC File Offset: 0x000D9AFC
			// (set) Token: 0x06002663 RID: 9827 RVA: 0x000DB930 File Offset: 0x000D9B30
			public unsafe Il2CppReferenceArray<Task<T>> _tasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.CompleteOnCountdownPromise<T>.NativeFieldInfoPtr__tasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task<T>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.CompleteOnCountdownPromise<T>.NativeFieldInfoPtr__tasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170007AD RID: 1965
			// (get) Token: 0x06002664 RID: 9828 RVA: 0x000DB958 File Offset: 0x000D9B58
			// (set) Token: 0x06002665 RID: 9829 RVA: 0x000DB980 File Offset: 0x000D9B80
			public unsafe int _count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.CompleteOnCountdownPromise<T>.NativeFieldInfoPtr__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.CompleteOnCountdownPromise<T>.NativeFieldInfoPtr__count)) = value;
				}
			}

			// Token: 0x040022F1 RID: 8945
			private static readonly IntPtr NativeFieldInfoPtr__tasks;

			// Token: 0x040022F2 RID: 8946
			private static readonly IntPtr NativeFieldInfoPtr__count;

			// Token: 0x040022F3 RID: 8947
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_1_T_0;

			// Token: 0x040022F4 RID: 8948
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

			// Token: 0x040022F5 RID: 8949
			private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040022F6 RID: 8950
			private static readonly IntPtr NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0;
		}

		// Token: 0x02000324 RID: 804
		public sealed class CompleteOnInvokePromise : Task<Task>
		{
			// Token: 0x06002666 RID: 9830 RVA: 0x000DB9A4 File Offset: 0x000D9BA4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1302099, RefRangeEnd = 1302100, XrefRangeStart = 1302076, XrefRangeEnd = 1302099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CompleteOnInvokePromise(IList<Task> tasks)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnInvokePromise.NativeMethodInfoPtr__ctor_Public_Void_IList_1_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002667 RID: 9831 RVA: 0x000DBA08 File Offset: 0x000D9C08
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1302130, RefRangeEnd = 1302131, XrefRangeStart = 1302100, XrefRangeEnd = 1302130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke(Task completingTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnInvokePromise.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170007B1 RID: 1969
			// (get) Token: 0x06002668 RID: 9832 RVA: 0x000DBA64 File Offset: 0x000D9C64
			public unsafe bool InvokeMayRunArbitraryCode
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TaskFactory.CompleteOnInvokePromise.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002669 RID: 9833 RVA: 0x000DBAB4 File Offset: 0x000D9CB4
			// Note: this type is marked as 'beforefieldinit'.
			static CompleteOnInvokePromise()
			{
				Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TaskFactory>.NativeClassPtr, "CompleteOnInvokePromise");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr);
				TaskFactory.CompleteOnInvokePromise.NativeFieldInfoPtr__tasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr, "_tasks");
				TaskFactory.CompleteOnInvokePromise.NativeMethodInfoPtr__ctor_Public_Void_IList_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr, 100668850);
				TaskFactory.CompleteOnInvokePromise.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr, 100668851);
				TaskFactory.CompleteOnInvokePromise.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TaskFactory.CompleteOnInvokePromise>.NativeClassPtr, 100668852);
			}

			// Token: 0x0600266A RID: 9834 RVA: 0x000DBB2F File Offset: 0x000D9D2F
			public CompleteOnInvokePromise(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170007B0 RID: 1968
			// (get) Token: 0x0600266B RID: 9835 RVA: 0x000DBB38 File Offset: 0x000D9D38
			// (set) Token: 0x0600266C RID: 9836 RVA: 0x000DBB6C File Offset: 0x000D9D6C
			public unsafe IList<Task> _tasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.CompleteOnInvokePromise.NativeFieldInfoPtr__tasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TaskFactory.CompleteOnInvokePromise.NativeFieldInfoPtr__tasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040022F7 RID: 8951
			private static readonly IntPtr NativeFieldInfoPtr__tasks;

			// Token: 0x040022F8 RID: 8952
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IList_1_Task_0;

			// Token: 0x040022F9 RID: 8953
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

			// Token: 0x040022FA RID: 8954
			private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x02000325 RID: 805
		private sealed class MethodInfoStoreGeneric_StartNew_Public_Task_1_TResult_Func_1_TResult_CancellationToken_TaskCreationOptions_TaskScheduler_0<TResult>
		{
			// Token: 0x040022FB RID: 8955
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_1_TResult_CancellationToken_TaskCreationOptions_TaskScheduler_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000326 RID: 806
		private sealed class MethodInfoStoreGeneric_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0<TResult>
		{
			// Token: 0x040022FC RID: 8956
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_StartNew_Public_Task_1_TResult_Func_2_Object_TResult_Object_CancellationToken_TaskCreationOptions_TaskScheduler_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000327 RID: 807
		private sealed class MethodInfoStoreGeneric_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_0<TArg1>
		{
			// Token: 0x040022FD RID: 8957
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)) }))));
		}

		// Token: 0x02000328 RID: 808
		private sealed class MethodInfoStoreGeneric_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0<TArg1>
		{
			// Token: 0x040022FE RID: 8958
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_4_TArg1_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_Object_TaskCreationOptions_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)) }))));
		}

		// Token: 0x02000329 RID: 809
		private sealed class MethodInfoStoreGeneric_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_0<TArg1, TArg2>
		{
			// Token: 0x040022FF RID: 8959
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg2>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200032A RID: 810
		private sealed class MethodInfoStoreGeneric_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0<TArg1, TArg2>
		{
			// Token: 0x04002300 RID: 8960
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_FromAsync_Public_Task_Func_5_TArg1_TArg2_AsyncCallback_Object_IAsyncResult_Action_1_IAsyncResult_TArg1_TArg2_Object_TaskCreationOptions_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg1>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg2>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200032B RID: 811
		private sealed class MethodInfoStoreGeneric_CommonCWAllLogic_Internal_Static_Task_1_Il2CppReferenceArray_1_Task_1_T_Il2CppReferenceArray_1_Task_1_T_0<T>
		{
			// Token: 0x04002301 RID: 8961
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_CommonCWAllLogic_Internal_Static_Task_1_Il2CppReferenceArray_1_Task_1_T_Il2CppReferenceArray_1_Task_1_T_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200032C RID: 812
		private sealed class MethodInfoStoreGeneric_ContinueWhenAll_Public_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_0<TAntecedentResult, TResult>
		{
			// Token: 0x04002302 RID: 8962
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_ContinueWhenAll_Public_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TAntecedentResult_Func_2_Il2CppReferenceArray_1_Task_1_TAntecedentResult_TResult_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAntecedentResult>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200032D RID: 813
		private sealed class MethodInfoStoreGeneric_CheckMultiContinuationTasksAndCopy_Internal_Static_Il2CppReferenceArray_1_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0<TResult>
		{
			// Token: 0x04002303 RID: 8963
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TaskFactory.NativeMethodInfoPtr_CheckMultiContinuationTasksAndCopy_Internal_Static_Il2CppReferenceArray_1_Task_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0, Il2CppClassPointerStore<TaskFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}
	}
}
