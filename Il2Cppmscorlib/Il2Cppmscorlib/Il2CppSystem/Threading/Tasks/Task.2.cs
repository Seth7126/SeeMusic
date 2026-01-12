using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.ExceptionServices;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002F5 RID: 757
	public class Task : Object
	{
		// Token: 0x06002457 RID: 9303 RVA: 0x000D0B0C File Offset: 0x000CED0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1298939, RefRangeEnd = 1298944, XrefRangeStart = 1298936, XrefRangeEnd = 1298939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task(bool canceled, TaskCreationOptions creationOptions, CancellationToken ct)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref canceled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ct));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_TaskCreationOptions_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x000D0B9C File Offset: 0x000CED9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1298946, RefRangeEnd = 1298950, XrefRangeStart = 1298944, XrefRangeEnd = 1298946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x000D0BE8 File Offset: 0x000CEDE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298961, RefRangeEnd = 1298962, XrefRangeStart = 1298950, XrefRangeEnd = 1298961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task(Object state, TaskCreationOptions creationOptions, bool promiseStyle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref promiseStyle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Internal_Void_Object_TaskCreationOptions_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000D0C70 File Offset: 0x000CEE70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1298969, RefRangeEnd = 1298970, XrefRangeStart = 1298962, XrefRangeEnd = 1298969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task(Action action, CancellationToken cancellationToken, TaskCreationOptions creationOptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Public_Void_Action_CancellationToken_TaskCreationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x000D0D04 File Offset: 0x000CEF04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298970, XrefRangeEnd = 1298972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task(Action<Object> action, Object state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Public_Void_Action_1_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000D0D80 File Offset: 0x000CEF80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298972, XrefRangeEnd = 1298979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task(Action<Object> action, Object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Public_Void_Action_1_Object_Object_CancellationToken_TaskCreationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000D0E2C File Offset: 0x000CF02C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1298982, RefRangeEnd = 1298997, XrefRangeStart = 1298979, XrefRangeEnd = 1298982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task(Delegate action, Object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref internalOptions;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr__ctor_Internal_Void_Delegate_Object_Task_CancellationToken_TaskCreationOptions_InternalTaskOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x000D0F1C File Offset: 0x000CF11C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1299024, RefRangeEnd = 1299042, XrefRangeStart = 1298997, XrefRangeEnd = 1299024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TaskConstructorCore(Delegate action, Object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref creationOptions;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref internalOptions;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_TaskConstructorCore_Internal_Void_Delegate_Object_CancellationToken_TaskCreationOptions_InternalTaskOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000D0FE8 File Offset: 0x000CF1E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299077, RefRangeEnd = 1299080, XrefRangeStart = 1299042, XrefRangeEnd = 1299077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignCancellationToken(CancellationToken cancellationToken, Task antecedent, TaskContinuation continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(antecedent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(continuation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AssignCancellationToken_Private_Void_CancellationToken_Task_TaskContinuation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000D1078 File Offset: 0x000CF278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299080, XrefRangeEnd = 1299090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TaskCancelCallback(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_TaskCancelCallback_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000D10C4 File Offset: 0x000CF2C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1299091, RefRangeEnd = 1299093, XrefRangeStart = 1299090, XrefRangeEnd = 1299091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetCanceled(CancellationToken tokenToRecord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tokenToRecord));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_TrySetCanceled_Internal_Boolean_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x000D1130 File Offset: 0x000CF330
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1299104, RefRangeEnd = 1299114, XrefRangeStart = 1299093, XrefRangeEnd = 1299104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetCanceled(CancellationToken tokenToRecord, Object cancellationException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tokenToRecord));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cancellationException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_TrySetCanceled_Internal_Boolean_CancellationToken_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000D11B4 File Offset: 0x000CF3B4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1299118, RefRangeEnd = 1299124, XrefRangeStart = 1299114, XrefRangeEnd = 1299118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetException(Object exceptionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_TrySetException_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x000D121C File Offset: 0x000CF41C
		public unsafe TaskCreationOptions Options
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1299128, RefRangeEnd = 1299131, XrefRangeStart = 1299124, XrefRangeEnd = 1299128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_Options_Internal_get_TaskCreationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x000D126C File Offset: 0x000CF46C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1221151, RefRangeEnd = 1221157, XrefRangeStart = 1221151, XrefRangeEnd = 1221157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TaskCreationOptions OptionsMethod(int flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_OptionsMethod_Internal_Static_TaskCreationOptions_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000D12C0 File Offset: 0x000CF4C0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1299139, RefRangeEnd = 1299150, XrefRangeStart = 1299131, XrefRangeEnd = 1299139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AtomicStateUpdate(int newBits, int illegalBits)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newBits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref illegalBits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AtomicStateUpdate_Internal_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000D1338 File Offset: 0x000CF538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299150, XrefRangeEnd = 1299158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AtomicStateUpdate(int newBits, int illegalBits, ref int oldFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newBits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref illegalBits;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &oldFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AtomicStateUpdate_Internal_Boolean_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000D13C4 File Offset: 0x000CF5C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299168, RefRangeEnd = 1299171, XrefRangeStart = 1299158, XrefRangeEnd = 1299168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNotificationForWaitCompletion(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_SetNotificationForWaitCompletion_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000D1418 File Offset: 0x000CF618
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1299173, RefRangeEnd = 1299183, XrefRangeStart = 1299171, XrefRangeEnd = 1299173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NotifyDebuggerOfWaitCompletionIfNecessary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_NotifyDebuggerOfWaitCompletionIfNecessary_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000D1468 File Offset: 0x000CF668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299183, XrefRangeEnd = 1299185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AnyTaskRequiresNotifyDebuggerOfWaitCompletion(Il2CppReferenceArray<Task> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AnyTaskRequiresNotifyDebuggerOfWaitCompletion_Internal_Static_Boolean_Il2CppReferenceArray_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x000D14C0 File Offset: 0x000CF6C0
		public unsafe bool IsWaitNotificationEnabledOrNotRanToCompletion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299185, XrefRangeEnd = 1299186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsWaitNotificationEnabledOrNotRanToCompletion_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x000D1510 File Offset: 0x000CF710
		public unsafe virtual bool ShouldNotifyDebuggerOfWaitCompletion
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1299187, RefRangeEnd = 1299193, XrefRangeStart = 1299186, XrefRangeEnd = 1299187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Task.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x000D156C File Offset: 0x000CF76C
		public unsafe bool IsWaitNotificationEnabled
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1299187, RefRangeEnd = 1299193, XrefRangeStart = 1299187, XrefRangeEnd = 1299193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsWaitNotificationEnabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x000D15BC File Offset: 0x000CF7BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299194, RefRangeEnd = 1299197, XrefRangeStart = 1299193, XrefRangeEnd = 1299194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyDebuggerOfWaitCompletion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_NotifyDebuggerOfWaitCompletion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x000D1600 File Offset: 0x000CF800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299197, XrefRangeEnd = 1299198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MarkStarted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_MarkStarted_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x000D1650 File Offset: 0x000CF850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299198, XrefRangeEnd = 1299204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNewChild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddNewChild_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000D1694 File Offset: 0x000CF894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299204, XrefRangeEnd = 1299208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisregardChild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_DisregardChild_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000D16D8 File Offset: 0x000CF8D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1299213, RefRangeEnd = 1299214, XrefRangeStart = 1299208, XrefRangeEnd = 1299213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000D171C File Offset: 0x000CF91C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299257, RefRangeEnd = 1299260, XrefRangeStart = 1299214, XrefRangeEnd = 1299257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start(TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Start_Public_Void_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x000D1778 File Offset: 0x000CF978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299260, XrefRangeEnd = 1299268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunSynchronously(TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_RunSynchronously_Public_Void_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000D17D4 File Offset: 0x000CF9D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299281, RefRangeEnd = 1299284, XrefRangeStart = 1299268, XrefRangeEnd = 1299281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalRunSynchronously(TaskScheduler scheduler, bool waitForCompletion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref waitForCompletion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_InternalRunSynchronously_Internal_Void_TaskScheduler_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x000D1840 File Offset: 0x000CFA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299284, XrefRangeEnd = 1299291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task InternalStartNew(Task creatingTask, Delegate action, Object state, CancellationToken cancellationToken, TaskScheduler scheduler, TaskCreationOptions options, InternalTaskOptions internalOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(creatingTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref internalOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_InternalStartNew_Internal_Static_Task_Task_Delegate_Object_CancellationToken_TaskScheduler_TaskCreationOptions_InternalTaskOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002477 RID: 9335 RVA: 0x000D192C File Offset: 0x000CFB2C
		public unsafe int Id
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 1299300, RefRangeEnd = 1299322, XrefRangeStart = 1299291, XrefRangeEnd = 1299300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_Id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x000D197C File Offset: 0x000CFB7C
		public unsafe static Nullable<int> CurrentId
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1299331, RefRangeEnd = 1299335, XrefRangeStart = 1299322, XrefRangeEnd = 1299331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CurrentId_Public_Static_get_Nullable_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002479 RID: 9337 RVA: 0x000D19B8 File Offset: 0x000CFBB8
		public unsafe static Task InternalCurrent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299335, XrefRangeEnd = 1299340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_InternalCurrent_Internal_Static_get_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x000D1A00 File Offset: 0x000CFC00
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1299348, RefRangeEnd = 1299372, XrefRangeStart = 1299340, XrefRangeEnd = 1299348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task InternalCurrentIfAttached(TaskCreationOptions creationOptions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref creationOptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_InternalCurrentIfAttached_Internal_Static_Task_TaskCreationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x000D1A5C File Offset: 0x000CFC5C
		public unsafe static StackGuard CurrentStackGuard
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1299388, RefRangeEnd = 1299389, XrefRangeStart = 1299372, XrefRangeEnd = 1299388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CurrentStackGuard_Internal_Static_get_StackGuard_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StackGuard>(intPtr3) : null;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x000D1AA4 File Offset: 0x000CFCA4
		public unsafe AggregateException Exception
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1299391, RefRangeEnd = 1299396, XrefRangeStart = 1299389, XrefRangeEnd = 1299391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_Exception_Public_get_AggregateException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateException>(intPtr3) : null;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600247D RID: 9341 RVA: 0x000D1AFC File Offset: 0x000CFCFC
		public unsafe TaskStatus Status
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1299397, RefRangeEnd = 1299404, XrefRangeStart = 1299396, XrefRangeEnd = 1299397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_Status_Public_get_TaskStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600247E RID: 9342 RVA: 0x000D1B4C File Offset: 0x000CFD4C
		public unsafe bool IsCanceled
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1299405, RefRangeEnd = 1299421, XrefRangeStart = 1299404, XrefRangeEnd = 1299405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsCanceled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x000D1B9C File Offset: 0x000CFD9C
		public unsafe bool IsCancellationRequested
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1299423, RefRangeEnd = 1299426, XrefRangeStart = 1299421, XrefRangeEnd = 1299423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsCancellationRequested_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x000D1BEC File Offset: 0x000CFDEC
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1299436, RefRangeEnd = 1299451, XrefRangeStart = 1299426, XrefRangeEnd = 1299436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task.ContingentProperties EnsureContingentPropertiesInitialized(bool needsProtection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needsProtection;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_EnsureContingentPropertiesInitialized_Internal_ContingentProperties_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task.ContingentProperties>(intPtr3) : null;
			}
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x000D1C54 File Offset: 0x000CFE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299451, XrefRangeEnd = 1299460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task.ContingentProperties EnsureContingentPropertiesInitializedCore(bool needsProtection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needsProtection;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_EnsureContingentPropertiesInitializedCore_Private_ContingentProperties_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task.ContingentProperties>(intPtr3) : null;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x000D1CBC File Offset: 0x000CFEBC
		public unsafe CancellationToken CancellationToken
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1299461, RefRangeEnd = 1299462, XrefRangeStart = 1299460, XrefRangeEnd = 1299461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CancellationToken_Internal_get_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationToken(intPtr);
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x000D1D08 File Offset: 0x000CFF08
		public unsafe bool IsCancellationAcknowledged
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299462, XrefRangeEnd = 1299463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsCancellationAcknowledged_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002484 RID: 9348 RVA: 0x000D1D58 File Offset: 0x000CFF58
		public unsafe virtual bool IsCompleted
		{
			[CallerCount(128)]
			[CachedScanResults(RefRangeStart = 1299467, RefRangeEnd = 1299595, XrefRangeStart = 1299463, XrefRangeEnd = 1299467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000D1DA8 File Offset: 0x000CFFA8
		[CallerCount(0)]
		public unsafe static bool IsCompletedMethod(int flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_IsCompletedMethod_Private_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002486 RID: 9350 RVA: 0x000D1DFC File Offset: 0x000CFFFC
		public unsafe bool IsCompletedSuccessfully
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1299596, RefRangeEnd = 1299604, XrefRangeStart = 1299595, XrefRangeEnd = 1299596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsCompletedSuccessfully_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x000D1E4C File Offset: 0x000D004C
		public unsafe TaskCreationOptions CreationOptions
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1299608, RefRangeEnd = 1299612, XrefRangeStart = 1299604, XrefRangeEnd = 1299608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CreationOptions_Public_get_TaskCreationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x000D1E9C File Offset: 0x000D009C
		public unsafe virtual WaitHandle System.IAsyncResult.AsyncWaitHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299612, XrefRangeEnd = 1299639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_System_IAsyncResult_get_AsyncWaitHandle_Private_Virtual_Final_New_get_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr3) : null;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x000D1EF4 File Offset: 0x000D00F4
		public unsafe virtual Object AsyncState
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x0600248A RID: 9354 RVA: 0x000D1F4C File Offset: 0x000D014C
		public unsafe virtual bool System.IAsyncResult.CompletedSynchronously
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_System_IAsyncResult_get_CompletedSynchronously_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x000D1F9C File Offset: 0x000D019C
		public unsafe TaskScheduler ExecutingTaskScheduler
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_ExecutingTaskScheduler_Internal_get_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600248C RID: 9356 RVA: 0x000D1FF4 File Offset: 0x000D01F4
		public unsafe static TaskFactory Factory
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299639, XrefRangeEnd = 1299643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_Factory_Public_Static_get_TaskFactory_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskFactory>(intPtr3) : null;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600248D RID: 9357 RVA: 0x000D203C File Offset: 0x000D023C
		public unsafe static Task CompletedTask
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299643, XrefRangeEnd = 1299647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CompletedTask_Public_Static_get_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600248E RID: 9358 RVA: 0x000D2084 File Offset: 0x000D0284
		public unsafe ManualResetEventSlim CompletedEvent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299647, XrefRangeEnd = 1299664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CompletedEvent_Internal_get_ManualResetEventSlim_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ManualResetEventSlim>(intPtr3) : null;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x000D20DC File Offset: 0x000D02DC
		public unsafe bool ExceptionRecorded
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299664, XrefRangeEnd = 1299668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_ExceptionRecorded_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002490 RID: 9360 RVA: 0x000D212C File Offset: 0x000D032C
		public unsafe bool IsFaulted
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1299669, RefRangeEnd = 1299685, XrefRangeStart = 1299668, XrefRangeEnd = 1299669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsFaulted_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x000D217C File Offset: 0x000D037C
		// (set) Token: 0x06002492 RID: 9362 RVA: 0x000D21D4 File Offset: 0x000D03D4
		public unsafe ExecutionContext CapturedContext
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299685, XrefRangeEnd = 1299690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_CapturedContext_Internal_get_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299690, XrefRangeEnd = 1299696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_set_CapturedContext_Internal_set_Void_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000D2230 File Offset: 0x000D0430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299696, XrefRangeEnd = 1299700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000D2274 File Offset: 0x000D0474
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299700, XrefRangeEnd = 1299718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Task.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000D22D4 File Offset: 0x000D04D4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1299727, RefRangeEnd = 1299738, XrefRangeStart = 1299718, XrefRangeEnd = 1299727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScheduleAndStart(bool needsProtection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needsProtection;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ScheduleAndStart_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000D2328 File Offset: 0x000D0528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299738, XrefRangeEnd = 1299739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddException(Object exceptionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddException_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000D2384 File Offset: 0x000D0584
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1299774, RefRangeEnd = 1299781, XrefRangeStart = 1299739, XrefRangeEnd = 1299774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddException(Object exceptionObject, bool representsCancellation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref representsCancellation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddException_Internal_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000D23F0 File Offset: 0x000D05F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1299799, RefRangeEnd = 1299805, XrefRangeStart = 1299781, XrefRangeEnd = 1299799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateException GetExceptions(bool includeTaskCanceledExceptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includeTaskCanceledExceptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_GetExceptions_Private_AggregateException_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateException>(intPtr3) : null;
			}
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000D2458 File Offset: 0x000D0658
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1299828, RefRangeEnd = 1299833, XrefRangeStart = 1299805, XrefRangeEnd = 1299828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_GetExceptionDispatchInfos_Internal_ReadOnlyCollection_1_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ExceptionDispatchInfo>>(intPtr3) : null;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000D24B0 File Offset: 0x000D06B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299835, RefRangeEnd = 1299838, XrefRangeStart = 1299833, XrefRangeEnd = 1299835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_GetCancellationExceptionDispatchInfo_Internal_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000D2508 File Offset: 0x000D0708
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1299839, RefRangeEnd = 1299840, XrefRangeStart = 1299838, XrefRangeEnd = 1299839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfExceptional(bool includeTaskCanceledExceptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includeTaskCanceledExceptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ThrowIfExceptional_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x000D255C File Offset: 0x000D075C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1299854, RefRangeEnd = 1299855, XrefRangeStart = 1299840, XrefRangeEnd = 1299854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateExceptionObservedStatus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_UpdateExceptionObservedStatus_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x000D25A0 File Offset: 0x000D07A0
		public unsafe bool IsExceptionObservedByParent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299855, XrefRangeEnd = 1299856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsExceptionObservedByParent_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x0600249E RID: 9374 RVA: 0x000D25F0 File Offset: 0x000D07F0
		public unsafe bool IsDelegateInvoked
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299856, XrefRangeEnd = 1299857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_get_IsDelegateInvoked_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x000D2640 File Offset: 0x000D0840
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299878, RefRangeEnd = 1299881, XrefRangeStart = 1299857, XrefRangeEnd = 1299878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Finish(bool bUserDelegateExecuted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bUserDelegateExecuted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Finish_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x000D2694 File Offset: 0x000D0894
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299904, RefRangeEnd = 1299907, XrefRangeStart = 1299881, XrefRangeEnd = 1299904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishStageTwo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_FinishStageTwo_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000D26D8 File Offset: 0x000D08D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1299916, RefRangeEnd = 1299919, XrefRangeStart = 1299907, XrefRangeEnd = 1299916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishStageThree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_FinishStageThree_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000D271C File Offset: 0x000D091C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1299943, RefRangeEnd = 1299944, XrefRangeStart = 1299919, XrefRangeEnd = 1299943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessChildCompletion(Task childTask)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(childTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ProcessChildCompletion_Internal_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000D2778 File Offset: 0x000D0978
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1299974, RefRangeEnd = 1299975, XrefRangeStart = 1299944, XrefRangeEnd = 1299974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddExceptionsFromChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddExceptionsFromChildren_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000D27BC File Offset: 0x000D09BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1299977, RefRangeEnd = 1299979, XrefRangeStart = 1299975, XrefRangeEnd = 1299977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Execute_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000D2800 File Offset: 0x000D0A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1299979, XrefRangeEnd = 1299980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Threading_IThreadPoolWorkItem_ExecuteWorkItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000D2844 File Offset: 0x000D0A44
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1299999, RefRangeEnd = 1300003, XrefRangeStart = 1299980, XrefRangeEnd = 1299999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ExecuteEntry(bool bPreventDoubleExecution)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bPreventDoubleExecution;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ExecuteEntry_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000D28A8 File Offset: 0x000D0AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300003, XrefRangeEnd = 1300007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExecutionContextCallback(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ExecutionContextCallback_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000D28F4 File Offset: 0x000D0AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300007, XrefRangeEnd = 1300012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InnerInvoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Task.NativeMethodInfoPtr_InnerInvoke_Internal_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000D2944 File Offset: 0x000D0B44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300025, RefRangeEnd = 1300026, XrefRangeStart = 1300012, XrefRangeEnd = 1300025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleException(Exception unhandledException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(unhandledException);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_HandleException_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000D29A0 File Offset: 0x000D0BA0
		[CallerCount(89)]
		[CachedScanResults(RefRangeStart = 969967, RefRangeEnd = 970056, XrefRangeStart = 969967, XrefRangeEnd = 970056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TaskAwaiter GetAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_GetAwaiter_Public_TaskAwaiter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new TaskAwaiter(intPtr);
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000D29EC File Offset: 0x000D0BEC
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 1300027, RefRangeEnd = 1300074, XrefRangeStart = 1300026, XrefRangeEnd = 1300027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredTaskAwaitable ConfigureAwait(bool continueOnCapturedContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continueOnCapturedContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredTaskAwaitable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConfiguredTaskAwaitable(intPtr);
			}
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000D2A4C File Offset: 0x000D0C4C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1300102, RefRangeEnd = 1300107, XrefRangeStart = 1300074, XrefRangeEnd = 1300102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetContinuationForAwait(Action continuationAction, bool continueOnCapturedContext, bool flowExecutionContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continueOnCapturedContext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flowExecutionContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_SetContinuationForAwait_Internal_Void_Action_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000D2ACC File Offset: 0x000D0CCC
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static YieldAwaitable Yield()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Yield_Public_Static_YieldAwaitable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000D2B10 File Offset: 0x000D0D10
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1300117, RefRangeEnd = 1300130, XrefRangeStart = 1300107, XrefRangeEnd = 1300117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Wait()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Wait_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000D2B54 File Offset: 0x000D0D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300130, XrefRangeEnd = 1300141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000D2BD4 File Offset: 0x000D0DD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300142, RefRangeEnd = 1300144, XrefRangeStart = 1300141, XrefRangeEnd = 1300142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WrappedTryRunInline()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WrappedTryRunInline_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000D2C24 File Offset: 0x000D0E24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1300216, RefRangeEnd = 1300221, XrefRangeStart = 1300144, XrefRangeEnd = 1300216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalWait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_InternalWait_Internal_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000D2CA4 File Offset: 0x000D0EA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300261, RefRangeEnd = 1300263, XrefRangeStart = 1300221, XrefRangeEnd = 1300261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SpinThenBlockingWait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_SpinThenBlockingWait_Private_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000D2D24 File Offset: 0x000D0F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300263, XrefRangeEnd = 1300281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SpinWait(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_SpinWait_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000D2D88 File Offset: 0x000D0F88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1300295, RefRangeEnd = 1300298, XrefRangeStart = 1300281, XrefRangeEnd = 1300295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalCancel(bool bCancelNonExecutingOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bCancelNonExecutingOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_InternalCancel_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000D2DEC File Offset: 0x000D0FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300298, XrefRangeEnd = 1300300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordInternalCancellationRequest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000D2E30 File Offset: 0x000D1030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300300, XrefRangeEnd = 1300308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordInternalCancellationRequest(CancellationToken tokenToRecord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tokenToRecord));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000D2E90 File Offset: 0x000D1090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300308, XrefRangeEnd = 1300317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordInternalCancellationRequest(CancellationToken tokenToRecord, Object cancellationException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tokenToRecord));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cancellationException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_CancellationToken_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x000D2F08 File Offset: 0x000D1108
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300331, RefRangeEnd = 1300333, XrefRangeStart = 1300317, XrefRangeEnd = 1300331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancellationCleanupLogic()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_CancellationCleanupLogic_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000D2F4C File Offset: 0x000D114C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300333, XrefRangeEnd = 1300335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCancellationAcknowledged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_SetCancellationAcknowledged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x000D2F90 File Offset: 0x000D1190
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300361, RefRangeEnd = 1300362, XrefRangeStart = 1300335, XrefRangeEnd = 1300361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishContinuations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_FinishContinuations_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x000D2FD4 File Offset: 0x000D11D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300362, XrefRangeEnd = 1300365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogFinishCompletionNotification()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_LogFinishCompletionNotification_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x000D3018 File Offset: 0x000D1218
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1300370, RefRangeEnd = 1300373, XrefRangeStart = 1300365, XrefRangeEnd = 1300370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task> continuationAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000D3088 File Offset: 0x000D1288
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300378, RefRangeEnd = 1300379, XrefRangeStart = 1300373, XrefRangeEnd = 1300378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task> continuationAction, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x000D3114 File Offset: 0x000D1314
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1300384, RefRangeEnd = 1300388, XrefRangeStart = 1300379, XrefRangeEnd = 1300384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task> continuationAction, TaskContinuationOptions continuationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_TaskContinuationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x000D3194 File Offset: 0x000D1394
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1300413, RefRangeEnd = 1300416, XrefRangeStart = 1300388, XrefRangeEnd = 1300413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Private_Task_Action_1_Task_TaskScheduler_CancellationToken_TaskContinuationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x000D324C File Offset: 0x000D144C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300421, RefRangeEnd = 1300423, XrefRangeStart = 1300416, XrefRangeEnd = 1300421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task, Object> continuationAction, Object state, TaskContinuationOptions continuationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_2_Task_Object_Object_TaskContinuationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x000D32E4 File Offset: 0x000D14E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300424, RefRangeEnd = 1300425, XrefRangeStart = 1300423, XrefRangeEnd = 1300424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task, Object> continuationAction, Object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_2_Task_Object_Object_CancellationToken_TaskContinuationOptions_TaskScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x000D33B4 File Offset: 0x000D15B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300450, RefRangeEnd = 1300452, XrefRangeStart = 1300425, XrefRangeEnd = 1300450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ContinueWith(Action<Task, Object> continuationAction, Object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWith_Private_Task_Action_2_Task_Object_Object_TaskScheduler_CancellationToken_TaskContinuationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000D3484 File Offset: 0x000D1684
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1300456, RefRangeEnd = 1300469, XrefRangeStart = 1300452, XrefRangeEnd = 1300456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationFunction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_ContinueWith_Public_Task_1_TResult_Func_2_Task_TResult_0<TResult>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x000D34F4 File Offset: 0x000D16F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300469, XrefRangeEnd = 1300476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> ContinueWith<TResult>(Func<Task, TResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationFunction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_ContinueWith_Private_Task_1_TResult_Func_2_Task_TResult_TaskScheduler_CancellationToken_TaskContinuationOptions_0<TResult>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000D35AC File Offset: 0x000D17AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1300476, RefRangeEnd = 1300484, XrefRangeStart = 1300476, XrefRangeEnd = 1300476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreationOptionsFromContinuationOptions(TaskContinuationOptions continuationOptions, out TaskCreationOptions creationOptions, out InternalTaskOptions internalOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continuationOptions;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &creationOptions;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &internalOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_CreationOptionsFromContinuationOptions_Internal_Static_Void_TaskContinuationOptions_byref_TaskCreationOptions_byref_InternalTaskOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000D361C File Offset: 0x000D181C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1300517, RefRangeEnd = 1300523, XrefRangeStart = 1300484, XrefRangeEnd = 1300517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ContinueWithCore(Task continuationTask, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ContinueWithCore_Internal_Void_Task_TaskScheduler_CancellationToken_TaskContinuationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x000D36C0 File Offset: 0x000D18C0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1300527, RefRangeEnd = 1300532, XrefRangeStart = 1300523, XrefRangeEnd = 1300527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCompletionAction(ITaskCompletionAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddCompletionAction_Internal_Void_ITaskCompletionAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x000D371C File Offset: 0x000D191C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300532, XrefRangeEnd = 1300536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCompletionAction(ITaskCompletionAction action, bool addBeforeOthers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addBeforeOthers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddCompletionAction_Private_Void_ITaskCompletionAction_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000D3788 File Offset: 0x000D1988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300536, XrefRangeEnd = 1300580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddTaskContinuationComplex(Object tc, bool addBeforeOthers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addBeforeOthers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddTaskContinuationComplex_Private_Boolean_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x000D3804 File Offset: 0x000D1A04
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1300587, RefRangeEnd = 1300596, XrefRangeStart = 1300580, XrefRangeEnd = 1300587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddTaskContinuation(Object tc, bool addBeforeOthers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addBeforeOthers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddTaskContinuation_Private_Boolean_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000D3880 File Offset: 0x000D1A80
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1300628, RefRangeEnd = 1300632, XrefRangeStart = 1300596, XrefRangeEnd = 1300628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveContinuation(Object continuationObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuationObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_RemoveContinuation_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x000D38DC File Offset: 0x000D1ADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300636, RefRangeEnd = 1300637, XrefRangeStart = 1300632, XrefRangeEnd = 1300636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WaitAll(Il2CppReferenceArray<Task> tasks = null)
		{
			if (tasks == null)
			{
				tasks = new Il2CppReferenceArray<Task>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WaitAll_Public_Static_Void_Il2CppReferenceArray_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x000D393C File Offset: 0x000D1B3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300642, RefRangeEnd = 1300643, XrefRangeStart = 1300637, XrefRangeEnd = 1300642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WaitAll(Il2CppReferenceArray<Task> tasks, int millisecondsTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WaitAll_Public_Static_Boolean_Il2CppReferenceArray_1_Task_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x000D39A8 File Offset: 0x000D1BA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300814, RefRangeEnd = 1300815, XrefRangeStart = 1300643, XrefRangeEnd = 1300814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WaitAll(Il2CppReferenceArray<Task> tasks, int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WaitAll_Public_Static_Boolean_Il2CppReferenceArray_1_Task_Int32_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x000D3A30 File Offset: 0x000D1C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300815, XrefRangeEnd = 1300819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddToList<T>(T item, ref LowLevelListWithIList<T> list, int initSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(list);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initSize;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_AddToList_Private_Static_Void_T_byref_LowLevelListWithIList_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr2;
			list = ((intPtr5 == 0) ? null : new LowLevelListWithIList(intPtr5));
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x000D3B04 File Offset: 0x000D1D04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300852, RefRangeEnd = 1300853, XrefRangeStart = 1300819, XrefRangeEnd = 1300852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WaitAllBlockingCore(LowLevelListWithIList<Task> tasks, int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WaitAllBlockingCore_Private_Static_Boolean_LowLevelListWithIList_1_Task_Int32_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x000D3B8C File Offset: 0x000D1D8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1300868, RefRangeEnd = 1300869, XrefRangeStart = 1300853, XrefRangeEnd = 1300868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddExceptionsForCompletedTask(ref LowLevelListWithIList<Exception> exceptions, Task t)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(exceptions);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddExceptionsForCompletedTask_Internal_Static_Void_byref_LowLevelListWithIList_1_Exception_Task_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			exceptions = ((intPtr4 == 0) ? null : new LowLevelListWithIList(intPtr4));
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000D3C10 File Offset: 0x000D1E10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300871, RefRangeEnd = 1300873, XrefRangeStart = 1300869, XrefRangeEnd = 1300871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromResult<TResult>(TResult result)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_FromResult_Public_Static_Task_1_TResult_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr4) : null;
			}
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x000D3CAC File Offset: 0x000D1EAC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1300879, RefRangeEnd = 1300888, XrefRangeStart = 1300873, XrefRangeEnd = 1300879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task FromException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_FromException_Public_Static_Task_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x000D3D0C File Offset: 0x000D1F0C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1300891, RefRangeEnd = 1300897, XrefRangeStart = 1300888, XrefRangeEnd = 1300891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromException<TResult>(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_FromException_Public_Static_Task_1_TResult_Exception_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000D3D6C File Offset: 0x000D1F6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300905, RefRangeEnd = 1300907, XrefRangeStart = 1300897, XrefRangeEnd = 1300905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task FromCancellation(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x000D3DD0 File Offset: 0x000D1FD0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1300911, RefRangeEnd = 1300921, XrefRangeStart = 1300907, XrefRangeEnd = 1300911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task FromCanceled(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_FromCanceled_Public_Static_Task_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x000D3E34 File Offset: 0x000D2034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300921, XrefRangeEnd = 1300927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromCancellation<TResult>(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_FromCancellation_Internal_Static_Task_1_TResult_CancellationToken_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000D3E98 File Offset: 0x000D2098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1300927, XrefRangeEnd = 1300939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromCanceled<TResult>(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_FromCanceled_Public_Static_Task_1_TResult_CancellationToken_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024D9 RID: 9433 RVA: 0x000D3EFC File Offset: 0x000D20FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300942, RefRangeEnd = 1300944, XrefRangeStart = 1300939, XrefRangeEnd = 1300942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> FromCancellation<TResult>(OperationCanceledException exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_FromCancellation_Internal_Static_Task_1_TResult_OperationCanceledException_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x000D3F5C File Offset: 0x000D215C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1300960, RefRangeEnd = 1300962, XrefRangeStart = 1300944, XrefRangeEnd = 1300960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Run(Action action)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Run_Public_Static_Task_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024DB RID: 9435 RVA: 0x000D3FBC File Offset: 0x000D21BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1300969, RefRangeEnd = 1300972, XrefRangeStart = 1300962, XrefRangeEnd = 1300969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> Run<TResult>(Func<TResult> function)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_Run_Public_Static_Task_1_TResult_Func_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000D401C File Offset: 0x000D221C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1300976, RefRangeEnd = 1300983, XrefRangeStart = 1300972, XrefRangeEnd = 1300976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Run(Func<Task> function)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Run_Public_Static_Task_Func_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x000D407C File Offset: 0x000D227C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301010, RefRangeEnd = 1301011, XrefRangeStart = 1300983, XrefRangeEnd = 1301010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Run(Func<Task> function, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Run_Public_Static_Task_Func_1_Task_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x000D40F8 File Offset: 0x000D22F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1301014, RefRangeEnd = 1301018, XrefRangeStart = 1301011, XrefRangeEnd = 1301014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> Run<TResult>(Func<Task<TResult>> function)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x000D4158 File Offset: 0x000D2358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301018, XrefRangeEnd = 1301038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> Run<TResult>(Func<Task<TResult>> function, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_CancellationToken_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x000D41D4 File Offset: 0x000D23D4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1301042, RefRangeEnd = 1301049, XrefRangeStart = 1301038, XrefRangeEnd = 1301042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Delay(int millisecondsDelay)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsDelay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Delay_Public_Static_Task_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000D4230 File Offset: 0x000D2430
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1301123, RefRangeEnd = 1301128, XrefRangeStart = 1301049, XrefRangeEnd = 1301123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task Delay(int millisecondsDelay, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsDelay;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Delay_Public_Static_Task_Int32_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x000D42A8 File Offset: 0x000D24A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1301166, RefRangeEnd = 1301168, XrefRangeStart = 1301128, XrefRangeEnd = 1301166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task WhenAll(IEnumerable<Task> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_IEnumerable_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x000D4308 File Offset: 0x000D2508
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1301199, RefRangeEnd = 1301202, XrefRangeStart = 1301168, XrefRangeEnd = 1301199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task WhenAll(Il2CppReferenceArray<Task> tasks = null)
		{
			if (tasks == null)
			{
				tasks = new Il2CppReferenceArray<Task>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_Il2CppReferenceArray_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x000D437C File Offset: 0x000D257C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1301210, RefRangeEnd = 1301213, XrefRangeStart = 1301202, XrefRangeEnd = 1301210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task InternalWhenAll(Il2CppReferenceArray<Task> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_InternalWhenAll_Private_Static_Task_Il2CppReferenceArray_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x000D43DC File Offset: 0x000D25DC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1301236, RefRangeEnd = 1301242, XrefRangeStart = 1301213, XrefRangeEnd = 1301236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppArrayBase<TResult>> WhenAll<TResult>(IEnumerable<Task<TResult>> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_IEnumerable_1_Task_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppArrayBase<TResult>>>(intPtr3) : null;
			}
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x000D443C File Offset: 0x000D263C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301270, RefRangeEnd = 1301271, XrefRangeStart = 1301242, XrefRangeEnd = 1301270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppArrayBase<!!0>> WhenAll(Il2CppReferenceArray<Task<!!0>> tasks = null)
		{
			if (tasks == null)
			{
				tasks = new Il2CppReferenceArray<Task<!!0>>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0<!!0>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppArrayBase<!!0>>>(intPtr3) : null;
			}
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x000D44B0 File Offset: 0x000D26B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1301271, XrefRangeEnd = 1301273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppArrayBase<TResult>> InternalWhenAll<TResult>(Il2CppReferenceArray<Task<TResult>> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_InternalWhenAll_Private_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppArrayBase<TResult>>>(intPtr3) : null;
			}
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x000D4510 File Offset: 0x000D2710
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1301306, RefRangeEnd = 1301310, XrefRangeStart = 1301273, XrefRangeEnd = 1301306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Task> WhenAny(Il2CppReferenceArray<Task> tasks = null)
		{
			if (tasks == null)
			{
				tasks = new Il2CppReferenceArray<Task>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WhenAny_Public_Static_Task_1_Task_Il2CppReferenceArray_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task>>(intPtr3) : null;
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x000D4584 File Offset: 0x000D2784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301337, RefRangeEnd = 1301338, XrefRangeStart = 1301310, XrefRangeEnd = 1301337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Task> WhenAny(IEnumerable<Task> tasks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_WhenAny_Public_Static_Task_1_Task_IEnumerable_1_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Task>>(intPtr3) : null;
			}
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x000D45E4 File Offset: 0x000D27E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301340, RefRangeEnd = 1301341, XrefRangeStart = 1301338, XrefRangeEnd = 1301340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TResult> CreateUnwrapPromise<TResult>(Task outerTask, bool lookForOce)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outerTask);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookForOce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.MethodInfoStoreGeneric_CreateUnwrapPromise_Public_Static_Task_1_TResult_Task_Boolean_0<TResult>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000D4658 File Offset: 0x000D2858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301356, RefRangeEnd = 1301357, XrefRangeStart = 1301341, XrefRangeEnd = 1301356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AddToActiveTasks(Task task)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_AddToActiveTasks_Internal_Static_Boolean_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000D46B0 File Offset: 0x000D28B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301371, RefRangeEnd = 1301372, XrefRangeStart = 1301357, XrefRangeEnd = 1301371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveFromActiveTasks(int taskId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref taskId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_RemoveFromActiveTasks_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x000D46F8 File Offset: 0x000D28F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MarkAborted(ThreadAbortException e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000D4754 File Offset: 0x000D2954
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1301405, RefRangeEnd = 1301406, XrefRangeStart = 1301372, XrefRangeEnd = 1301405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteWithThreadLocal(ref Task currentTaskSlot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(currentTaskSlot);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_ExecuteWithThreadLocal_Private_Void_byref_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				currentTaskSlot = ((intPtr4 == 0) ? null : new Task(intPtr4));
			}
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000D47CD File Offset: 0x000D29CD
		public static void WaitAll(params Task[] tasks)
		{
			Task.WaitAll(new Il2CppReferenceArray<Task>(tasks));
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000D47DD File Offset: 0x000D29DD
		public static Task WhenAll(params Task[] tasks)
		{
			return Task.WhenAll(new Il2CppReferenceArray<Task>(tasks));
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x000D47ED File Offset: 0x000D29ED
		public static Task<Il2CppArrayBase<TResult>> WhenAll<TResult, TResult>(params Task[] tasks)
		{
			return Task.WhenAll(new Il2CppReferenceArray<Task>(tasks));
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000D47FD File Offset: 0x000D29FD
		public static Task<Task> WhenAny(params Task[] tasks)
		{
			return Task.WhenAny(new Il2CppReferenceArray<Task>(tasks));
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000D4810 File Offset: 0x000D2A10
		// Note: this type is marked as 'beforefieldinit'.
		static Task()
		{
			Il2CppClassPointerStore<Task>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "Task");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task>.NativeClassPtr);
			Task.NativeFieldInfoPtr_s_taskIdCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_taskIdCounter");
			Task.NativeFieldInfoPtr_m_taskId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_taskId");
			Task.NativeFieldInfoPtr_m_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_action");
			Task.NativeFieldInfoPtr_m_stateObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_stateObject");
			Task.NativeFieldInfoPtr_m_taskScheduler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_taskScheduler");
			Task.NativeFieldInfoPtr_m_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_parent");
			Task.NativeFieldInfoPtr_m_stateFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_stateFlags");
			Task.NativeFieldInfoPtr_OptionsMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "OptionsMask");
			Task.NativeFieldInfoPtr_TASK_STATE_STARTED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_STARTED");
			Task.NativeFieldInfoPtr_TASK_STATE_DELEGATE_INVOKED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_DELEGATE_INVOKED");
			Task.NativeFieldInfoPtr_TASK_STATE_DISPOSED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_DISPOSED");
			Task.NativeFieldInfoPtr_TASK_STATE_EXCEPTIONOBSERVEDBYPARENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_EXCEPTIONOBSERVEDBYPARENT");
			Task.NativeFieldInfoPtr_TASK_STATE_CANCELLATIONACKNOWLEDGED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_CANCELLATIONACKNOWLEDGED");
			Task.NativeFieldInfoPtr_TASK_STATE_FAULTED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_FAULTED");
			Task.NativeFieldInfoPtr_TASK_STATE_CANCELED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_CANCELED");
			Task.NativeFieldInfoPtr_TASK_STATE_WAITING_ON_CHILDREN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_WAITING_ON_CHILDREN");
			Task.NativeFieldInfoPtr_TASK_STATE_RAN_TO_COMPLETION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_RAN_TO_COMPLETION");
			Task.NativeFieldInfoPtr_TASK_STATE_WAITINGFORACTIVATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_WAITINGFORACTIVATION");
			Task.NativeFieldInfoPtr_TASK_STATE_COMPLETION_RESERVED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_COMPLETION_RESERVED");
			Task.NativeFieldInfoPtr_TASK_STATE_THREAD_WAS_ABORTED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_THREAD_WAS_ABORTED");
			Task.NativeFieldInfoPtr_TASK_STATE_WAIT_COMPLETION_NOTIFICATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_WAIT_COMPLETION_NOTIFICATION");
			Task.NativeFieldInfoPtr_TASK_STATE_COMPLETED_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "TASK_STATE_COMPLETED_MASK");
			Task.NativeFieldInfoPtr_CANCELLATION_REQUESTED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "CANCELLATION_REQUESTED");
			Task.NativeFieldInfoPtr_m_continuationObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_continuationObject");
			Task.NativeFieldInfoPtr_s_taskCompletionSentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_taskCompletionSentinel");
			Task.NativeFieldInfoPtr_s_asyncDebuggingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_asyncDebuggingEnabled");
			Task.NativeFieldInfoPtr_m_contingentProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "m_contingentProperties");
			Task.NativeFieldInfoPtr_s_taskCancelCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_taskCancelCallback");
			Task.NativeFieldInfoPtr_t_currentTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "t_currentTask");
			Task.NativeFieldInfoPtr_t_stackGuard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "t_stackGuard");
			Task.NativeFieldInfoPtr_s_createContingentProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_createContingentProperties");
			Task.NativeFieldInfoPtr_field_Private_Static_TaskFactory_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "<Factory>k__BackingField");
			Task.NativeFieldInfoPtr_field_Private_Static_Task_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "<CompletedTask>k__BackingField");
			Task.NativeFieldInfoPtr_s_IsExceptionObservedByParentPredicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_IsExceptionObservedByParentPredicate");
			Task.NativeFieldInfoPtr_s_ecCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_ecCallback");
			Task.NativeFieldInfoPtr_s_IsTaskContinuationNullPredicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_IsTaskContinuationNullPredicate");
			Task.NativeFieldInfoPtr_s_currentActiveTasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_currentActiveTasks");
			Task.NativeFieldInfoPtr_s_activeTasksLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task>.NativeClassPtr, "s_activeTasksLock");
			Task.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_TaskCreationOptions_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668579);
			Task.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668580);
			Task.NativeMethodInfoPtr__ctor_Internal_Void_Object_TaskCreationOptions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668581);
			Task.NativeMethodInfoPtr__ctor_Public_Void_Action_CancellationToken_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668582);
			Task.NativeMethodInfoPtr__ctor_Public_Void_Action_1_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668583);
			Task.NativeMethodInfoPtr__ctor_Public_Void_Action_1_Object_Object_CancellationToken_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668584);
			Task.NativeMethodInfoPtr__ctor_Internal_Void_Delegate_Object_Task_CancellationToken_TaskCreationOptions_InternalTaskOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668585);
			Task.NativeMethodInfoPtr_TaskConstructorCore_Internal_Void_Delegate_Object_CancellationToken_TaskCreationOptions_InternalTaskOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668586);
			Task.NativeMethodInfoPtr_AssignCancellationToken_Private_Void_CancellationToken_Task_TaskContinuation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668587);
			Task.NativeMethodInfoPtr_TaskCancelCallback_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668588);
			Task.NativeMethodInfoPtr_TrySetCanceled_Internal_Boolean_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668589);
			Task.NativeMethodInfoPtr_TrySetCanceled_Internal_Boolean_CancellationToken_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668590);
			Task.NativeMethodInfoPtr_TrySetException_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668591);
			Task.NativeMethodInfoPtr_get_Options_Internal_get_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668592);
			Task.NativeMethodInfoPtr_OptionsMethod_Internal_Static_TaskCreationOptions_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668593);
			Task.NativeMethodInfoPtr_AtomicStateUpdate_Internal_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668594);
			Task.NativeMethodInfoPtr_AtomicStateUpdate_Internal_Boolean_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668595);
			Task.NativeMethodInfoPtr_SetNotificationForWaitCompletion_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668596);
			Task.NativeMethodInfoPtr_NotifyDebuggerOfWaitCompletionIfNecessary_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668597);
			Task.NativeMethodInfoPtr_AnyTaskRequiresNotifyDebuggerOfWaitCompletion_Internal_Static_Boolean_Il2CppReferenceArray_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668598);
			Task.NativeMethodInfoPtr_get_IsWaitNotificationEnabledOrNotRanToCompletion_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668599);
			Task.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668600);
			Task.NativeMethodInfoPtr_get_IsWaitNotificationEnabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668601);
			Task.NativeMethodInfoPtr_NotifyDebuggerOfWaitCompletion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668602);
			Task.NativeMethodInfoPtr_MarkStarted_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668603);
			Task.NativeMethodInfoPtr_AddNewChild_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668604);
			Task.NativeMethodInfoPtr_DisregardChild_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668605);
			Task.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668606);
			Task.NativeMethodInfoPtr_Start_Public_Void_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668607);
			Task.NativeMethodInfoPtr_RunSynchronously_Public_Void_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668608);
			Task.NativeMethodInfoPtr_InternalRunSynchronously_Internal_Void_TaskScheduler_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668609);
			Task.NativeMethodInfoPtr_InternalStartNew_Internal_Static_Task_Task_Delegate_Object_CancellationToken_TaskScheduler_TaskCreationOptions_InternalTaskOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668610);
			Task.NativeMethodInfoPtr_get_Id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668611);
			Task.NativeMethodInfoPtr_get_CurrentId_Public_Static_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668612);
			Task.NativeMethodInfoPtr_get_InternalCurrent_Internal_Static_get_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668613);
			Task.NativeMethodInfoPtr_InternalCurrentIfAttached_Internal_Static_Task_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668614);
			Task.NativeMethodInfoPtr_get_CurrentStackGuard_Internal_Static_get_StackGuard_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668615);
			Task.NativeMethodInfoPtr_get_Exception_Public_get_AggregateException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668616);
			Task.NativeMethodInfoPtr_get_Status_Public_get_TaskStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668617);
			Task.NativeMethodInfoPtr_get_IsCanceled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668618);
			Task.NativeMethodInfoPtr_get_IsCancellationRequested_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668619);
			Task.NativeMethodInfoPtr_EnsureContingentPropertiesInitialized_Internal_ContingentProperties_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668620);
			Task.NativeMethodInfoPtr_EnsureContingentPropertiesInitializedCore_Private_ContingentProperties_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668621);
			Task.NativeMethodInfoPtr_get_CancellationToken_Internal_get_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668622);
			Task.NativeMethodInfoPtr_get_IsCancellationAcknowledged_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668623);
			Task.NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668624);
			Task.NativeMethodInfoPtr_IsCompletedMethod_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668625);
			Task.NativeMethodInfoPtr_get_IsCompletedSuccessfully_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668626);
			Task.NativeMethodInfoPtr_get_CreationOptions_Public_get_TaskCreationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668627);
			Task.NativeMethodInfoPtr_System_IAsyncResult_get_AsyncWaitHandle_Private_Virtual_Final_New_get_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668628);
			Task.NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668629);
			Task.NativeMethodInfoPtr_System_IAsyncResult_get_CompletedSynchronously_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668630);
			Task.NativeMethodInfoPtr_get_ExecutingTaskScheduler_Internal_get_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668631);
			Task.NativeMethodInfoPtr_get_Factory_Public_Static_get_TaskFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668632);
			Task.NativeMethodInfoPtr_get_CompletedTask_Public_Static_get_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668633);
			Task.NativeMethodInfoPtr_get_CompletedEvent_Internal_get_ManualResetEventSlim_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668634);
			Task.NativeMethodInfoPtr_get_ExceptionRecorded_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668635);
			Task.NativeMethodInfoPtr_get_IsFaulted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668636);
			Task.NativeMethodInfoPtr_get_CapturedContext_Internal_get_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668637);
			Task.NativeMethodInfoPtr_set_CapturedContext_Internal_set_Void_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668638);
			Task.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668639);
			Task.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668640);
			Task.NativeMethodInfoPtr_ScheduleAndStart_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668641);
			Task.NativeMethodInfoPtr_AddException_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668642);
			Task.NativeMethodInfoPtr_AddException_Internal_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668643);
			Task.NativeMethodInfoPtr_GetExceptions_Private_AggregateException_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668644);
			Task.NativeMethodInfoPtr_GetExceptionDispatchInfos_Internal_ReadOnlyCollection_1_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668645);
			Task.NativeMethodInfoPtr_GetCancellationExceptionDispatchInfo_Internal_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668646);
			Task.NativeMethodInfoPtr_ThrowIfExceptional_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668647);
			Task.NativeMethodInfoPtr_UpdateExceptionObservedStatus_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668648);
			Task.NativeMethodInfoPtr_get_IsExceptionObservedByParent_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668649);
			Task.NativeMethodInfoPtr_get_IsDelegateInvoked_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668650);
			Task.NativeMethodInfoPtr_Finish_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668651);
			Task.NativeMethodInfoPtr_FinishStageTwo_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668652);
			Task.NativeMethodInfoPtr_FinishStageThree_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668653);
			Task.NativeMethodInfoPtr_ProcessChildCompletion_Internal_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668654);
			Task.NativeMethodInfoPtr_AddExceptionsFromChildren_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668655);
			Task.NativeMethodInfoPtr_Execute_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668656);
			Task.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668657);
			Task.NativeMethodInfoPtr_ExecuteEntry_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668658);
			Task.NativeMethodInfoPtr_ExecutionContextCallback_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668659);
			Task.NativeMethodInfoPtr_InnerInvoke_Internal_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668660);
			Task.NativeMethodInfoPtr_HandleException_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668661);
			Task.NativeMethodInfoPtr_GetAwaiter_Public_TaskAwaiter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668662);
			Task.NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredTaskAwaitable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668663);
			Task.NativeMethodInfoPtr_SetContinuationForAwait_Internal_Void_Action_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668664);
			Task.NativeMethodInfoPtr_Yield_Public_Static_YieldAwaitable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668665);
			Task.NativeMethodInfoPtr_Wait_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668666);
			Task.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668667);
			Task.NativeMethodInfoPtr_WrappedTryRunInline_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668668);
			Task.NativeMethodInfoPtr_InternalWait_Internal_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668669);
			Task.NativeMethodInfoPtr_SpinThenBlockingWait_Private_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668670);
			Task.NativeMethodInfoPtr_SpinWait_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668671);
			Task.NativeMethodInfoPtr_InternalCancel_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668672);
			Task.NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668673);
			Task.NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668674);
			Task.NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_CancellationToken_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668675);
			Task.NativeMethodInfoPtr_CancellationCleanupLogic_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668676);
			Task.NativeMethodInfoPtr_SetCancellationAcknowledged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668677);
			Task.NativeMethodInfoPtr_FinishContinuations_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668678);
			Task.NativeMethodInfoPtr_LogFinishCompletionNotification_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668679);
			Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668680);
			Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668681);
			Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668682);
			Task.NativeMethodInfoPtr_ContinueWith_Private_Task_Action_1_Task_TaskScheduler_CancellationToken_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668683);
			Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_2_Task_Object_Object_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668684);
			Task.NativeMethodInfoPtr_ContinueWith_Public_Task_Action_2_Task_Object_Object_CancellationToken_TaskContinuationOptions_TaskScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668685);
			Task.NativeMethodInfoPtr_ContinueWith_Private_Task_Action_2_Task_Object_Object_TaskScheduler_CancellationToken_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668686);
			Task.NativeMethodInfoPtr_ContinueWith_Public_Task_1_TResult_Func_2_Task_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668687);
			Task.NativeMethodInfoPtr_ContinueWith_Private_Task_1_TResult_Func_2_Task_TResult_TaskScheduler_CancellationToken_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668688);
			Task.NativeMethodInfoPtr_CreationOptionsFromContinuationOptions_Internal_Static_Void_TaskContinuationOptions_byref_TaskCreationOptions_byref_InternalTaskOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668689);
			Task.NativeMethodInfoPtr_ContinueWithCore_Internal_Void_Task_TaskScheduler_CancellationToken_TaskContinuationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668690);
			Task.NativeMethodInfoPtr_AddCompletionAction_Internal_Void_ITaskCompletionAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668691);
			Task.NativeMethodInfoPtr_AddCompletionAction_Private_Void_ITaskCompletionAction_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668692);
			Task.NativeMethodInfoPtr_AddTaskContinuationComplex_Private_Boolean_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668693);
			Task.NativeMethodInfoPtr_AddTaskContinuation_Private_Boolean_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668694);
			Task.NativeMethodInfoPtr_RemoveContinuation_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668695);
			Task.NativeMethodInfoPtr_WaitAll_Public_Static_Void_Il2CppReferenceArray_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668696);
			Task.NativeMethodInfoPtr_WaitAll_Public_Static_Boolean_Il2CppReferenceArray_1_Task_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668697);
			Task.NativeMethodInfoPtr_WaitAll_Public_Static_Boolean_Il2CppReferenceArray_1_Task_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668698);
			Task.NativeMethodInfoPtr_AddToList_Private_Static_Void_T_byref_LowLevelListWithIList_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668699);
			Task.NativeMethodInfoPtr_WaitAllBlockingCore_Private_Static_Boolean_LowLevelListWithIList_1_Task_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668700);
			Task.NativeMethodInfoPtr_AddExceptionsForCompletedTask_Internal_Static_Void_byref_LowLevelListWithIList_1_Exception_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668701);
			Task.NativeMethodInfoPtr_FromResult_Public_Static_Task_1_TResult_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668702);
			Task.NativeMethodInfoPtr_FromException_Public_Static_Task_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668703);
			Task.NativeMethodInfoPtr_FromException_Public_Static_Task_1_TResult_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668704);
			Task.NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668705);
			Task.NativeMethodInfoPtr_FromCanceled_Public_Static_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668706);
			Task.NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_1_TResult_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668707);
			Task.NativeMethodInfoPtr_FromCanceled_Public_Static_Task_1_TResult_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668708);
			Task.NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_1_TResult_OperationCanceledException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668709);
			Task.NativeMethodInfoPtr_Run_Public_Static_Task_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668710);
			Task.NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668711);
			Task.NativeMethodInfoPtr_Run_Public_Static_Task_Func_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668712);
			Task.NativeMethodInfoPtr_Run_Public_Static_Task_Func_1_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668713);
			Task.NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668714);
			Task.NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668715);
			Task.NativeMethodInfoPtr_Delay_Public_Static_Task_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668716);
			Task.NativeMethodInfoPtr_Delay_Public_Static_Task_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668717);
			Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_IEnumerable_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668718);
			Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_Il2CppReferenceArray_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668719);
			Task.NativeMethodInfoPtr_InternalWhenAll_Private_Static_Task_Il2CppReferenceArray_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668720);
			Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_IEnumerable_1_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668721);
			Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668722);
			Task.NativeMethodInfoPtr_InternalWhenAll_Private_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668723);
			Task.NativeMethodInfoPtr_WhenAny_Public_Static_Task_1_Task_Il2CppReferenceArray_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668724);
			Task.NativeMethodInfoPtr_WhenAny_Public_Static_Task_1_Task_IEnumerable_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668725);
			Task.NativeMethodInfoPtr_CreateUnwrapPromise_Public_Static_Task_1_TResult_Task_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668726);
			Task.NativeMethodInfoPtr_AddToActiveTasks_Internal_Static_Boolean_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668727);
			Task.NativeMethodInfoPtr_RemoveFromActiveTasks_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668728);
			Task.NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668729);
			Task.NativeMethodInfoPtr_ExecuteWithThreadLocal_Private_Void_byref_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100668730);
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0000215C File Offset: 0x0000035C
		public Task(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060024F5 RID: 9461 RVA: 0x000D5718 File Offset: 0x000D3918
		// (set) Token: 0x060024F6 RID: 9462 RVA: 0x000D5736 File Offset: 0x000D3936
		public unsafe static int s_taskIdCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_taskIdCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_taskIdCounter, (void*)(&value));
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x000D5748 File Offset: 0x000D3948
		// (set) Token: 0x060024F8 RID: 9464 RVA: 0x000D5770 File Offset: 0x000D3970
		public unsafe int m_taskId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_taskId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_taskId)) = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x000D5794 File Offset: 0x000D3994
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x000D57C8 File Offset: 0x000D39C8
		public unsafe Delegate m_action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_action);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_action), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x000D57F0 File Offset: 0x000D39F0
		// (set) Token: 0x060024FC RID: 9468 RVA: 0x000D5824 File Offset: 0x000D3A24
		public unsafe Object m_stateObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_stateObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_stateObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x000D584C File Offset: 0x000D3A4C
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x000D5880 File Offset: 0x000D3A80
		public unsafe TaskScheduler m_taskScheduler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_taskScheduler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_taskScheduler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x000D58A8 File Offset: 0x000D3AA8
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x000D58DC File Offset: 0x000D3ADC
		public unsafe Task m_parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x000D5904 File Offset: 0x000D3B04
		// (set) Token: 0x06002502 RID: 9474 RVA: 0x000D592C File Offset: 0x000D3B2C
		public unsafe int m_stateFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_stateFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_stateFlags)) = value;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x000D5950 File Offset: 0x000D3B50
		// (set) Token: 0x06002504 RID: 9476 RVA: 0x000D596E File Offset: 0x000D3B6E
		public unsafe static int OptionsMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_OptionsMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_OptionsMask, (void*)(&value));
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x000D5980 File Offset: 0x000D3B80
		// (set) Token: 0x06002506 RID: 9478 RVA: 0x000D599E File Offset: 0x000D3B9E
		public unsafe static int TASK_STATE_STARTED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_STARTED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_STARTED, (void*)(&value));
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x000D59B0 File Offset: 0x000D3BB0
		// (set) Token: 0x06002508 RID: 9480 RVA: 0x000D59CE File Offset: 0x000D3BCE
		public unsafe static int TASK_STATE_DELEGATE_INVOKED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_DELEGATE_INVOKED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_DELEGATE_INVOKED, (void*)(&value));
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x000D59E0 File Offset: 0x000D3BE0
		// (set) Token: 0x0600250A RID: 9482 RVA: 0x000D59FE File Offset: 0x000D3BFE
		public unsafe static int TASK_STATE_DISPOSED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_DISPOSED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_DISPOSED, (void*)(&value));
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600250B RID: 9483 RVA: 0x000D5A10 File Offset: 0x000D3C10
		// (set) Token: 0x0600250C RID: 9484 RVA: 0x000D5A2E File Offset: 0x000D3C2E
		public unsafe static int TASK_STATE_EXCEPTIONOBSERVEDBYPARENT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_EXCEPTIONOBSERVEDBYPARENT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_EXCEPTIONOBSERVEDBYPARENT, (void*)(&value));
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x000D5A40 File Offset: 0x000D3C40
		// (set) Token: 0x0600250E RID: 9486 RVA: 0x000D5A5E File Offset: 0x000D3C5E
		public unsafe static int TASK_STATE_CANCELLATIONACKNOWLEDGED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_CANCELLATIONACKNOWLEDGED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_CANCELLATIONACKNOWLEDGED, (void*)(&value));
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x0600250F RID: 9487 RVA: 0x000D5A70 File Offset: 0x000D3C70
		// (set) Token: 0x06002510 RID: 9488 RVA: 0x000D5A8E File Offset: 0x000D3C8E
		public unsafe static int TASK_STATE_FAULTED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_FAULTED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_FAULTED, (void*)(&value));
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x000D5AA0 File Offset: 0x000D3CA0
		// (set) Token: 0x06002512 RID: 9490 RVA: 0x000D5ABE File Offset: 0x000D3CBE
		public unsafe static int TASK_STATE_CANCELED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_CANCELED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_CANCELED, (void*)(&value));
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x000D5AD0 File Offset: 0x000D3CD0
		// (set) Token: 0x06002514 RID: 9492 RVA: 0x000D5AEE File Offset: 0x000D3CEE
		public unsafe static int TASK_STATE_WAITING_ON_CHILDREN
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_WAITING_ON_CHILDREN, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_WAITING_ON_CHILDREN, (void*)(&value));
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x000D5B00 File Offset: 0x000D3D00
		// (set) Token: 0x06002516 RID: 9494 RVA: 0x000D5B1E File Offset: 0x000D3D1E
		public unsafe static int TASK_STATE_RAN_TO_COMPLETION
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_RAN_TO_COMPLETION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_RAN_TO_COMPLETION, (void*)(&value));
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x000D5B30 File Offset: 0x000D3D30
		// (set) Token: 0x06002518 RID: 9496 RVA: 0x000D5B4E File Offset: 0x000D3D4E
		public unsafe static int TASK_STATE_WAITINGFORACTIVATION
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_WAITINGFORACTIVATION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_WAITINGFORACTIVATION, (void*)(&value));
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x000D5B60 File Offset: 0x000D3D60
		// (set) Token: 0x0600251A RID: 9498 RVA: 0x000D5B7E File Offset: 0x000D3D7E
		public unsafe static int TASK_STATE_COMPLETION_RESERVED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_COMPLETION_RESERVED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_COMPLETION_RESERVED, (void*)(&value));
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x000D5B90 File Offset: 0x000D3D90
		// (set) Token: 0x0600251C RID: 9500 RVA: 0x000D5BAE File Offset: 0x000D3DAE
		public unsafe static int TASK_STATE_THREAD_WAS_ABORTED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_THREAD_WAS_ABORTED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_THREAD_WAS_ABORTED, (void*)(&value));
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x000D5BC0 File Offset: 0x000D3DC0
		// (set) Token: 0x0600251E RID: 9502 RVA: 0x000D5BDE File Offset: 0x000D3DDE
		public unsafe static int TASK_STATE_WAIT_COMPLETION_NOTIFICATION
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_WAIT_COMPLETION_NOTIFICATION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_WAIT_COMPLETION_NOTIFICATION, (void*)(&value));
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x000D5BF0 File Offset: 0x000D3DF0
		// (set) Token: 0x06002520 RID: 9504 RVA: 0x000D5C0E File Offset: 0x000D3E0E
		public unsafe static int TASK_STATE_COMPLETED_MASK
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_TASK_STATE_COMPLETED_MASK, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_TASK_STATE_COMPLETED_MASK, (void*)(&value));
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x000D5C20 File Offset: 0x000D3E20
		// (set) Token: 0x06002522 RID: 9506 RVA: 0x000D5C3E File Offset: 0x000D3E3E
		public unsafe static int CANCELLATION_REQUESTED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_CANCELLATION_REQUESTED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_CANCELLATION_REQUESTED, (void*)(&value));
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002523 RID: 9507 RVA: 0x000D5C50 File Offset: 0x000D3E50
		// (set) Token: 0x06002524 RID: 9508 RVA: 0x000D5C84 File Offset: 0x000D3E84
		public unsafe Object m_continuationObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_continuationObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_continuationObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002525 RID: 9509 RVA: 0x000D5CAC File Offset: 0x000D3EAC
		// (set) Token: 0x06002526 RID: 9510 RVA: 0x000D5CD7 File Offset: 0x000D3ED7
		public unsafe static Object s_taskCompletionSentinel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_taskCompletionSentinel, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_taskCompletionSentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x000D5CEC File Offset: 0x000D3EEC
		// (set) Token: 0x06002528 RID: 9512 RVA: 0x000D5D0A File Offset: 0x000D3F0A
		public unsafe static bool s_asyncDebuggingEnabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_asyncDebuggingEnabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_asyncDebuggingEnabled, (void*)(&value));
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x000D5D1C File Offset: 0x000D3F1C
		// (set) Token: 0x0600252A RID: 9514 RVA: 0x000D5D50 File Offset: 0x000D3F50
		public unsafe Task.ContingentProperties m_contingentProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_contingentProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task.ContingentProperties>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.NativeFieldInfoPtr_m_contingentProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x000D5D78 File Offset: 0x000D3F78
		// (set) Token: 0x0600252C RID: 9516 RVA: 0x000D5DA3 File Offset: 0x000D3FA3
		public unsafe static Action<Object> s_taskCancelCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_taskCancelCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_taskCancelCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x000D5DB8 File Offset: 0x000D3FB8
		// (set) Token: 0x0600252E RID: 9518 RVA: 0x000D5DE3 File Offset: 0x000D3FE3
		public unsafe static Task t_currentTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_t_currentTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_t_currentTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x000D5DF8 File Offset: 0x000D3FF8
		// (set) Token: 0x06002530 RID: 9520 RVA: 0x000D5E23 File Offset: 0x000D4023
		public unsafe static StackGuard t_stackGuard
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_t_stackGuard, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StackGuard>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_t_stackGuard, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002531 RID: 9521 RVA: 0x000D5E38 File Offset: 0x000D4038
		// (set) Token: 0x06002532 RID: 9522 RVA: 0x000D5E63 File Offset: 0x000D4063
		public unsafe static Func<Task.ContingentProperties> s_createContingentProperties
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_createContingentProperties, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task.ContingentProperties>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_createContingentProperties, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002533 RID: 9523 RVA: 0x000D5E78 File Offset: 0x000D4078
		// (set) Token: 0x06002534 RID: 9524 RVA: 0x000D5EA3 File Offset: 0x000D40A3
		public unsafe static TaskFactory field_Private_Static_TaskFactory_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_field_Private_Static_TaskFactory_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskFactory>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_field_Private_Static_TaskFactory_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002535 RID: 9525 RVA: 0x000D5EB8 File Offset: 0x000D40B8
		// (set) Token: 0x06002536 RID: 9526 RVA: 0x000D5EE3 File Offset: 0x000D40E3
		public unsafe static Task field_Private_Static_Task_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_field_Private_Static_Task_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_field_Private_Static_Task_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x000D5EF8 File Offset: 0x000D40F8
		// (set) Token: 0x06002538 RID: 9528 RVA: 0x000D5F23 File Offset: 0x000D4123
		public unsafe static Predicate<Task> s_IsExceptionObservedByParentPredicate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_IsExceptionObservedByParentPredicate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Task>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_IsExceptionObservedByParentPredicate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002539 RID: 9529 RVA: 0x000D5F38 File Offset: 0x000D4138
		// (set) Token: 0x0600253A RID: 9530 RVA: 0x000D5F63 File Offset: 0x000D4163
		public unsafe static ContextCallback s_ecCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_ecCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_ecCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x000D5F78 File Offset: 0x000D4178
		// (set) Token: 0x0600253C RID: 9532 RVA: 0x000D5FA3 File Offset: 0x000D41A3
		public unsafe static Predicate<Object> s_IsTaskContinuationNullPredicate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_IsTaskContinuationNullPredicate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_IsTaskContinuationNullPredicate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600253D RID: 9533 RVA: 0x000D5FB8 File Offset: 0x000D41B8
		// (set) Token: 0x0600253E RID: 9534 RVA: 0x000D5FE3 File Offset: 0x000D41E3
		public unsafe static Dictionary<int, Task> s_currentActiveTasks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_currentActiveTasks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Task>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_currentActiveTasks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x000D5FF8 File Offset: 0x000D41F8
		// (set) Token: 0x06002540 RID: 9536 RVA: 0x000D6023 File Offset: 0x000D4223
		public unsafe static Object s_activeTasksLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Task.NativeFieldInfoPtr_s_activeTasksLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Task.NativeFieldInfoPtr_s_activeTasksLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002163 RID: 8547
		private static readonly IntPtr NativeFieldInfoPtr_s_taskIdCounter;

		// Token: 0x04002164 RID: 8548
		private static readonly IntPtr NativeFieldInfoPtr_m_taskId;

		// Token: 0x04002165 RID: 8549
		private static readonly IntPtr NativeFieldInfoPtr_m_action;

		// Token: 0x04002166 RID: 8550
		private static readonly IntPtr NativeFieldInfoPtr_m_stateObject;

		// Token: 0x04002167 RID: 8551
		private static readonly IntPtr NativeFieldInfoPtr_m_taskScheduler;

		// Token: 0x04002168 RID: 8552
		private static readonly IntPtr NativeFieldInfoPtr_m_parent;

		// Token: 0x04002169 RID: 8553
		private static readonly IntPtr NativeFieldInfoPtr_m_stateFlags;

		// Token: 0x0400216A RID: 8554
		private static readonly IntPtr NativeFieldInfoPtr_OptionsMask;

		// Token: 0x0400216B RID: 8555
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_STARTED;

		// Token: 0x0400216C RID: 8556
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_DELEGATE_INVOKED;

		// Token: 0x0400216D RID: 8557
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_DISPOSED;

		// Token: 0x0400216E RID: 8558
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_EXCEPTIONOBSERVEDBYPARENT;

		// Token: 0x0400216F RID: 8559
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_CANCELLATIONACKNOWLEDGED;

		// Token: 0x04002170 RID: 8560
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_FAULTED;

		// Token: 0x04002171 RID: 8561
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_CANCELED;

		// Token: 0x04002172 RID: 8562
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_WAITING_ON_CHILDREN;

		// Token: 0x04002173 RID: 8563
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_RAN_TO_COMPLETION;

		// Token: 0x04002174 RID: 8564
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_WAITINGFORACTIVATION;

		// Token: 0x04002175 RID: 8565
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_COMPLETION_RESERVED;

		// Token: 0x04002176 RID: 8566
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_THREAD_WAS_ABORTED;

		// Token: 0x04002177 RID: 8567
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_WAIT_COMPLETION_NOTIFICATION;

		// Token: 0x04002178 RID: 8568
		private static readonly IntPtr NativeFieldInfoPtr_TASK_STATE_COMPLETED_MASK;

		// Token: 0x04002179 RID: 8569
		private static readonly IntPtr NativeFieldInfoPtr_CANCELLATION_REQUESTED;

		// Token: 0x0400217A RID: 8570
		private static readonly IntPtr NativeFieldInfoPtr_m_continuationObject;

		// Token: 0x0400217B RID: 8571
		private static readonly IntPtr NativeFieldInfoPtr_s_taskCompletionSentinel;

		// Token: 0x0400217C RID: 8572
		private static readonly IntPtr NativeFieldInfoPtr_s_asyncDebuggingEnabled;

		// Token: 0x0400217D RID: 8573
		private static readonly IntPtr NativeFieldInfoPtr_m_contingentProperties;

		// Token: 0x0400217E RID: 8574
		private static readonly IntPtr NativeFieldInfoPtr_s_taskCancelCallback;

		// Token: 0x0400217F RID: 8575
		private static readonly IntPtr NativeFieldInfoPtr_t_currentTask;

		// Token: 0x04002180 RID: 8576
		private static readonly IntPtr NativeFieldInfoPtr_t_stackGuard;

		// Token: 0x04002181 RID: 8577
		private static readonly IntPtr NativeFieldInfoPtr_s_createContingentProperties;

		// Token: 0x04002182 RID: 8578
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_TaskFactory_0;

		// Token: 0x04002183 RID: 8579
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Task_0;

		// Token: 0x04002184 RID: 8580
		private static readonly IntPtr NativeFieldInfoPtr_s_IsExceptionObservedByParentPredicate;

		// Token: 0x04002185 RID: 8581
		private static readonly IntPtr NativeFieldInfoPtr_s_ecCallback;

		// Token: 0x04002186 RID: 8582
		private static readonly IntPtr NativeFieldInfoPtr_s_IsTaskContinuationNullPredicate;

		// Token: 0x04002187 RID: 8583
		private static readonly IntPtr NativeFieldInfoPtr_s_currentActiveTasks;

		// Token: 0x04002188 RID: 8584
		private static readonly IntPtr NativeFieldInfoPtr_s_activeTasksLock;

		// Token: 0x04002189 RID: 8585
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_TaskCreationOptions_CancellationToken_0;

		// Token: 0x0400218A RID: 8586
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400218B RID: 8587
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_TaskCreationOptions_Boolean_0;

		// Token: 0x0400218C RID: 8588
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_CancellationToken_TaskCreationOptions_0;

		// Token: 0x0400218D RID: 8589
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_1_Object_Object_0;

		// Token: 0x0400218E RID: 8590
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_1_Object_Object_CancellationToken_TaskCreationOptions_0;

		// Token: 0x0400218F RID: 8591
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Delegate_Object_Task_CancellationToken_TaskCreationOptions_InternalTaskOptions_TaskScheduler_0;

		// Token: 0x04002190 RID: 8592
		private static readonly IntPtr NativeMethodInfoPtr_TaskConstructorCore_Internal_Void_Delegate_Object_CancellationToken_TaskCreationOptions_InternalTaskOptions_TaskScheduler_0;

		// Token: 0x04002191 RID: 8593
		private static readonly IntPtr NativeMethodInfoPtr_AssignCancellationToken_Private_Void_CancellationToken_Task_TaskContinuation_0;

		// Token: 0x04002192 RID: 8594
		private static readonly IntPtr NativeMethodInfoPtr_TaskCancelCallback_Private_Static_Void_Object_0;

		// Token: 0x04002193 RID: 8595
		private static readonly IntPtr NativeMethodInfoPtr_TrySetCanceled_Internal_Boolean_CancellationToken_0;

		// Token: 0x04002194 RID: 8596
		private static readonly IntPtr NativeMethodInfoPtr_TrySetCanceled_Internal_Boolean_CancellationToken_Object_0;

		// Token: 0x04002195 RID: 8597
		private static readonly IntPtr NativeMethodInfoPtr_TrySetException_Internal_Boolean_Object_0;

		// Token: 0x04002196 RID: 8598
		private static readonly IntPtr NativeMethodInfoPtr_get_Options_Internal_get_TaskCreationOptions_0;

		// Token: 0x04002197 RID: 8599
		private static readonly IntPtr NativeMethodInfoPtr_OptionsMethod_Internal_Static_TaskCreationOptions_Int32_0;

		// Token: 0x04002198 RID: 8600
		private static readonly IntPtr NativeMethodInfoPtr_AtomicStateUpdate_Internal_Boolean_Int32_Int32_0;

		// Token: 0x04002199 RID: 8601
		private static readonly IntPtr NativeMethodInfoPtr_AtomicStateUpdate_Internal_Boolean_Int32_Int32_byref_Int32_0;

		// Token: 0x0400219A RID: 8602
		private static readonly IntPtr NativeMethodInfoPtr_SetNotificationForWaitCompletion_Internal_Void_Boolean_0;

		// Token: 0x0400219B RID: 8603
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDebuggerOfWaitCompletionIfNecessary_Internal_Boolean_0;

		// Token: 0x0400219C RID: 8604
		private static readonly IntPtr NativeMethodInfoPtr_AnyTaskRequiresNotifyDebuggerOfWaitCompletion_Internal_Static_Boolean_Il2CppReferenceArray_1_Task_0;

		// Token: 0x0400219D RID: 8605
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWaitNotificationEnabledOrNotRanToCompletion_Internal_get_Boolean_0;

		// Token: 0x0400219E RID: 8606
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x0400219F RID: 8607
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWaitNotificationEnabled_Internal_get_Boolean_0;

		// Token: 0x040021A0 RID: 8608
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDebuggerOfWaitCompletion_Private_Void_0;

		// Token: 0x040021A1 RID: 8609
		private static readonly IntPtr NativeMethodInfoPtr_MarkStarted_Internal_Boolean_0;

		// Token: 0x040021A2 RID: 8610
		private static readonly IntPtr NativeMethodInfoPtr_AddNewChild_Internal_Void_0;

		// Token: 0x040021A3 RID: 8611
		private static readonly IntPtr NativeMethodInfoPtr_DisregardChild_Internal_Void_0;

		// Token: 0x040021A4 RID: 8612
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040021A5 RID: 8613
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_TaskScheduler_0;

		// Token: 0x040021A6 RID: 8614
		private static readonly IntPtr NativeMethodInfoPtr_RunSynchronously_Public_Void_TaskScheduler_0;

		// Token: 0x040021A7 RID: 8615
		private static readonly IntPtr NativeMethodInfoPtr_InternalRunSynchronously_Internal_Void_TaskScheduler_Boolean_0;

		// Token: 0x040021A8 RID: 8616
		private static readonly IntPtr NativeMethodInfoPtr_InternalStartNew_Internal_Static_Task_Task_Delegate_Object_CancellationToken_TaskScheduler_TaskCreationOptions_InternalTaskOptions_0;

		// Token: 0x040021A9 RID: 8617
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_Int32_0;

		// Token: 0x040021AA RID: 8618
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentId_Public_Static_get_Nullable_1_Int32_0;

		// Token: 0x040021AB RID: 8619
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalCurrent_Internal_Static_get_Task_0;

		// Token: 0x040021AC RID: 8620
		private static readonly IntPtr NativeMethodInfoPtr_InternalCurrentIfAttached_Internal_Static_Task_TaskCreationOptions_0;

		// Token: 0x040021AD RID: 8621
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentStackGuard_Internal_Static_get_StackGuard_0;

		// Token: 0x040021AE RID: 8622
		private static readonly IntPtr NativeMethodInfoPtr_get_Exception_Public_get_AggregateException_0;

		// Token: 0x040021AF RID: 8623
		private static readonly IntPtr NativeMethodInfoPtr_get_Status_Public_get_TaskStatus_0;

		// Token: 0x040021B0 RID: 8624
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCanceled_Public_get_Boolean_0;

		// Token: 0x040021B1 RID: 8625
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCancellationRequested_Internal_get_Boolean_0;

		// Token: 0x040021B2 RID: 8626
		private static readonly IntPtr NativeMethodInfoPtr_EnsureContingentPropertiesInitialized_Internal_ContingentProperties_Boolean_0;

		// Token: 0x040021B3 RID: 8627
		private static readonly IntPtr NativeMethodInfoPtr_EnsureContingentPropertiesInitializedCore_Private_ContingentProperties_Boolean_0;

		// Token: 0x040021B4 RID: 8628
		private static readonly IntPtr NativeMethodInfoPtr_get_CancellationToken_Internal_get_CancellationToken_0;

		// Token: 0x040021B5 RID: 8629
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCancellationAcknowledged_Internal_get_Boolean_0;

		// Token: 0x040021B6 RID: 8630
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040021B7 RID: 8631
		private static readonly IntPtr NativeMethodInfoPtr_IsCompletedMethod_Private_Static_Boolean_Int32_0;

		// Token: 0x040021B8 RID: 8632
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompletedSuccessfully_Public_get_Boolean_0;

		// Token: 0x040021B9 RID: 8633
		private static readonly IntPtr NativeMethodInfoPtr_get_CreationOptions_Public_get_TaskCreationOptions_0;

		// Token: 0x040021BA RID: 8634
		private static readonly IntPtr NativeMethodInfoPtr_System_IAsyncResult_get_AsyncWaitHandle_Private_Virtual_Final_New_get_WaitHandle_0;

		// Token: 0x040021BB RID: 8635
		private static readonly IntPtr NativeMethodInfoPtr_get_AsyncState_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x040021BC RID: 8636
		private static readonly IntPtr NativeMethodInfoPtr_System_IAsyncResult_get_CompletedSynchronously_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040021BD RID: 8637
		private static readonly IntPtr NativeMethodInfoPtr_get_ExecutingTaskScheduler_Internal_get_TaskScheduler_0;

		// Token: 0x040021BE RID: 8638
		private static readonly IntPtr NativeMethodInfoPtr_get_Factory_Public_Static_get_TaskFactory_0;

		// Token: 0x040021BF RID: 8639
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedTask_Public_Static_get_Task_0;

		// Token: 0x040021C0 RID: 8640
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedEvent_Internal_get_ManualResetEventSlim_0;

		// Token: 0x040021C1 RID: 8641
		private static readonly IntPtr NativeMethodInfoPtr_get_ExceptionRecorded_Internal_get_Boolean_0;

		// Token: 0x040021C2 RID: 8642
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFaulted_Public_get_Boolean_0;

		// Token: 0x040021C3 RID: 8643
		private static readonly IntPtr NativeMethodInfoPtr_get_CapturedContext_Internal_get_ExecutionContext_0;

		// Token: 0x040021C4 RID: 8644
		private static readonly IntPtr NativeMethodInfoPtr_set_CapturedContext_Internal_set_Void_ExecutionContext_0;

		// Token: 0x040021C5 RID: 8645
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040021C6 RID: 8646
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x040021C7 RID: 8647
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleAndStart_Internal_Void_Boolean_0;

		// Token: 0x040021C8 RID: 8648
		private static readonly IntPtr NativeMethodInfoPtr_AddException_Internal_Void_Object_0;

		// Token: 0x040021C9 RID: 8649
		private static readonly IntPtr NativeMethodInfoPtr_AddException_Internal_Void_Object_Boolean_0;

		// Token: 0x040021CA RID: 8650
		private static readonly IntPtr NativeMethodInfoPtr_GetExceptions_Private_AggregateException_Boolean_0;

		// Token: 0x040021CB RID: 8651
		private static readonly IntPtr NativeMethodInfoPtr_GetExceptionDispatchInfos_Internal_ReadOnlyCollection_1_ExceptionDispatchInfo_0;

		// Token: 0x040021CC RID: 8652
		private static readonly IntPtr NativeMethodInfoPtr_GetCancellationExceptionDispatchInfo_Internal_ExceptionDispatchInfo_0;

		// Token: 0x040021CD RID: 8653
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfExceptional_Internal_Void_Boolean_0;

		// Token: 0x040021CE RID: 8654
		private static readonly IntPtr NativeMethodInfoPtr_UpdateExceptionObservedStatus_Internal_Void_0;

		// Token: 0x040021CF RID: 8655
		private static readonly IntPtr NativeMethodInfoPtr_get_IsExceptionObservedByParent_Internal_get_Boolean_0;

		// Token: 0x040021D0 RID: 8656
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDelegateInvoked_Internal_get_Boolean_0;

		// Token: 0x040021D1 RID: 8657
		private static readonly IntPtr NativeMethodInfoPtr_Finish_Internal_Void_Boolean_0;

		// Token: 0x040021D2 RID: 8658
		private static readonly IntPtr NativeMethodInfoPtr_FinishStageTwo_Internal_Void_0;

		// Token: 0x040021D3 RID: 8659
		private static readonly IntPtr NativeMethodInfoPtr_FinishStageThree_Internal_Void_0;

		// Token: 0x040021D4 RID: 8660
		private static readonly IntPtr NativeMethodInfoPtr_ProcessChildCompletion_Internal_Void_Task_0;

		// Token: 0x040021D5 RID: 8661
		private static readonly IntPtr NativeMethodInfoPtr_AddExceptionsFromChildren_Internal_Void_0;

		// Token: 0x040021D6 RID: 8662
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Void_0;

		// Token: 0x040021D7 RID: 8663
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x040021D8 RID: 8664
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteEntry_Internal_Boolean_Boolean_0;

		// Token: 0x040021D9 RID: 8665
		private static readonly IntPtr NativeMethodInfoPtr_ExecutionContextCallback_Private_Static_Void_Object_0;

		// Token: 0x040021DA RID: 8666
		private static readonly IntPtr NativeMethodInfoPtr_InnerInvoke_Internal_Virtual_New_Void_0;

		// Token: 0x040021DB RID: 8667
		private static readonly IntPtr NativeMethodInfoPtr_HandleException_Private_Void_Exception_0;

		// Token: 0x040021DC RID: 8668
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_TaskAwaiter_0;

		// Token: 0x040021DD RID: 8669
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredTaskAwaitable_Boolean_0;

		// Token: 0x040021DE RID: 8670
		private static readonly IntPtr NativeMethodInfoPtr_SetContinuationForAwait_Internal_Void_Action_Boolean_Boolean_0;

		// Token: 0x040021DF RID: 8671
		private static readonly IntPtr NativeMethodInfoPtr_Yield_Public_Static_YieldAwaitable_0;

		// Token: 0x040021E0 RID: 8672
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Void_0;

		// Token: 0x040021E1 RID: 8673
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0;

		// Token: 0x040021E2 RID: 8674
		private static readonly IntPtr NativeMethodInfoPtr_WrappedTryRunInline_Private_Boolean_0;

		// Token: 0x040021E3 RID: 8675
		private static readonly IntPtr NativeMethodInfoPtr_InternalWait_Internal_Boolean_Int32_CancellationToken_0;

		// Token: 0x040021E4 RID: 8676
		private static readonly IntPtr NativeMethodInfoPtr_SpinThenBlockingWait_Private_Boolean_Int32_CancellationToken_0;

		// Token: 0x040021E5 RID: 8677
		private static readonly IntPtr NativeMethodInfoPtr_SpinWait_Private_Boolean_Int32_0;

		// Token: 0x040021E6 RID: 8678
		private static readonly IntPtr NativeMethodInfoPtr_InternalCancel_Internal_Boolean_Boolean_0;

		// Token: 0x040021E7 RID: 8679
		private static readonly IntPtr NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_0;

		// Token: 0x040021E8 RID: 8680
		private static readonly IntPtr NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_CancellationToken_0;

		// Token: 0x040021E9 RID: 8681
		private static readonly IntPtr NativeMethodInfoPtr_RecordInternalCancellationRequest_Internal_Void_CancellationToken_Object_0;

		// Token: 0x040021EA RID: 8682
		private static readonly IntPtr NativeMethodInfoPtr_CancellationCleanupLogic_Internal_Void_0;

		// Token: 0x040021EB RID: 8683
		private static readonly IntPtr NativeMethodInfoPtr_SetCancellationAcknowledged_Private_Void_0;

		// Token: 0x040021EC RID: 8684
		private static readonly IntPtr NativeMethodInfoPtr_FinishContinuations_Internal_Void_0;

		// Token: 0x040021ED RID: 8685
		private static readonly IntPtr NativeMethodInfoPtr_LogFinishCompletionNotification_Private_Void_0;

		// Token: 0x040021EE RID: 8686
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_0;

		// Token: 0x040021EF RID: 8687
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_CancellationToken_0;

		// Token: 0x040021F0 RID: 8688
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Public_Task_Action_1_Task_TaskContinuationOptions_0;

		// Token: 0x040021F1 RID: 8689
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Private_Task_Action_1_Task_TaskScheduler_CancellationToken_TaskContinuationOptions_0;

		// Token: 0x040021F2 RID: 8690
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Public_Task_Action_2_Task_Object_Object_TaskContinuationOptions_0;

		// Token: 0x040021F3 RID: 8691
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Public_Task_Action_2_Task_Object_Object_CancellationToken_TaskContinuationOptions_TaskScheduler_0;

		// Token: 0x040021F4 RID: 8692
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Private_Task_Action_2_Task_Object_Object_TaskScheduler_CancellationToken_TaskContinuationOptions_0;

		// Token: 0x040021F5 RID: 8693
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Public_Task_1_TResult_Func_2_Task_TResult_0;

		// Token: 0x040021F6 RID: 8694
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWith_Private_Task_1_TResult_Func_2_Task_TResult_TaskScheduler_CancellationToken_TaskContinuationOptions_0;

		// Token: 0x040021F7 RID: 8695
		private static readonly IntPtr NativeMethodInfoPtr_CreationOptionsFromContinuationOptions_Internal_Static_Void_TaskContinuationOptions_byref_TaskCreationOptions_byref_InternalTaskOptions_0;

		// Token: 0x040021F8 RID: 8696
		private static readonly IntPtr NativeMethodInfoPtr_ContinueWithCore_Internal_Void_Task_TaskScheduler_CancellationToken_TaskContinuationOptions_0;

		// Token: 0x040021F9 RID: 8697
		private static readonly IntPtr NativeMethodInfoPtr_AddCompletionAction_Internal_Void_ITaskCompletionAction_0;

		// Token: 0x040021FA RID: 8698
		private static readonly IntPtr NativeMethodInfoPtr_AddCompletionAction_Private_Void_ITaskCompletionAction_Boolean_0;

		// Token: 0x040021FB RID: 8699
		private static readonly IntPtr NativeMethodInfoPtr_AddTaskContinuationComplex_Private_Boolean_Object_Boolean_0;

		// Token: 0x040021FC RID: 8700
		private static readonly IntPtr NativeMethodInfoPtr_AddTaskContinuation_Private_Boolean_Object_Boolean_0;

		// Token: 0x040021FD RID: 8701
		private static readonly IntPtr NativeMethodInfoPtr_RemoveContinuation_Internal_Void_Object_0;

		// Token: 0x040021FE RID: 8702
		private static readonly IntPtr NativeMethodInfoPtr_WaitAll_Public_Static_Void_Il2CppReferenceArray_1_Task_0;

		// Token: 0x040021FF RID: 8703
		private static readonly IntPtr NativeMethodInfoPtr_WaitAll_Public_Static_Boolean_Il2CppReferenceArray_1_Task_Int32_0;

		// Token: 0x04002200 RID: 8704
		private static readonly IntPtr NativeMethodInfoPtr_WaitAll_Public_Static_Boolean_Il2CppReferenceArray_1_Task_Int32_CancellationToken_0;

		// Token: 0x04002201 RID: 8705
		private static readonly IntPtr NativeMethodInfoPtr_AddToList_Private_Static_Void_T_byref_LowLevelListWithIList_1_T_Int32_0;

		// Token: 0x04002202 RID: 8706
		private static readonly IntPtr NativeMethodInfoPtr_WaitAllBlockingCore_Private_Static_Boolean_LowLevelListWithIList_1_Task_Int32_CancellationToken_0;

		// Token: 0x04002203 RID: 8707
		private static readonly IntPtr NativeMethodInfoPtr_AddExceptionsForCompletedTask_Internal_Static_Void_byref_LowLevelListWithIList_1_Exception_Task_0;

		// Token: 0x04002204 RID: 8708
		private static readonly IntPtr NativeMethodInfoPtr_FromResult_Public_Static_Task_1_TResult_TResult_0;

		// Token: 0x04002205 RID: 8709
		private static readonly IntPtr NativeMethodInfoPtr_FromException_Public_Static_Task_Exception_0;

		// Token: 0x04002206 RID: 8710
		private static readonly IntPtr NativeMethodInfoPtr_FromException_Public_Static_Task_1_TResult_Exception_0;

		// Token: 0x04002207 RID: 8711
		private static readonly IntPtr NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_CancellationToken_0;

		// Token: 0x04002208 RID: 8712
		private static readonly IntPtr NativeMethodInfoPtr_FromCanceled_Public_Static_Task_CancellationToken_0;

		// Token: 0x04002209 RID: 8713
		private static readonly IntPtr NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_1_TResult_CancellationToken_0;

		// Token: 0x0400220A RID: 8714
		private static readonly IntPtr NativeMethodInfoPtr_FromCanceled_Public_Static_Task_1_TResult_CancellationToken_0;

		// Token: 0x0400220B RID: 8715
		private static readonly IntPtr NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_1_TResult_OperationCanceledException_0;

		// Token: 0x0400220C RID: 8716
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Task_Action_0;

		// Token: 0x0400220D RID: 8717
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_TResult_0;

		// Token: 0x0400220E RID: 8718
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Task_Func_1_Task_0;

		// Token: 0x0400220F RID: 8719
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Task_Func_1_Task_CancellationToken_0;

		// Token: 0x04002210 RID: 8720
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_0;

		// Token: 0x04002211 RID: 8721
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_CancellationToken_0;

		// Token: 0x04002212 RID: 8722
		private static readonly IntPtr NativeMethodInfoPtr_Delay_Public_Static_Task_Int32_0;

		// Token: 0x04002213 RID: 8723
		private static readonly IntPtr NativeMethodInfoPtr_Delay_Public_Static_Task_Int32_CancellationToken_0;

		// Token: 0x04002214 RID: 8724
		private static readonly IntPtr NativeMethodInfoPtr_WhenAll_Public_Static_Task_IEnumerable_1_Task_0;

		// Token: 0x04002215 RID: 8725
		private static readonly IntPtr NativeMethodInfoPtr_WhenAll_Public_Static_Task_Il2CppReferenceArray_1_Task_0;

		// Token: 0x04002216 RID: 8726
		private static readonly IntPtr NativeMethodInfoPtr_InternalWhenAll_Private_Static_Task_Il2CppReferenceArray_1_Task_0;

		// Token: 0x04002217 RID: 8727
		private static readonly IntPtr NativeMethodInfoPtr_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_IEnumerable_1_Task_1_TResult_0;

		// Token: 0x04002218 RID: 8728
		private static readonly IntPtr NativeMethodInfoPtr_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0;

		// Token: 0x04002219 RID: 8729
		private static readonly IntPtr NativeMethodInfoPtr_InternalWhenAll_Private_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0;

		// Token: 0x0400221A RID: 8730
		private static readonly IntPtr NativeMethodInfoPtr_WhenAny_Public_Static_Task_1_Task_Il2CppReferenceArray_1_Task_0;

		// Token: 0x0400221B RID: 8731
		private static readonly IntPtr NativeMethodInfoPtr_WhenAny_Public_Static_Task_1_Task_IEnumerable_1_Task_0;

		// Token: 0x0400221C RID: 8732
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnwrapPromise_Public_Static_Task_1_TResult_Task_Boolean_0;

		// Token: 0x0400221D RID: 8733
		private static readonly IntPtr NativeMethodInfoPtr_AddToActiveTasks_Internal_Static_Boolean_Task_0;

		// Token: 0x0400221E RID: 8734
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromActiveTasks_Internal_Static_Void_Int32_0;

		// Token: 0x0400221F RID: 8735
		private static readonly IntPtr NativeMethodInfoPtr_MarkAborted_Public_Virtual_Final_New_Void_ThreadAbortException_0;

		// Token: 0x04002220 RID: 8736
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteWithThreadLocal_Private_Void_byref_Task_0;

		// Token: 0x020002F6 RID: 758
		public class ContingentProperties : Object
		{
			// Token: 0x06002541 RID: 9537 RVA: 0x000D6038 File Offset: 0x000D4238
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1298739, RefRangeEnd = 1298740, XrefRangeStart = 1298737, XrefRangeEnd = 1298739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetCompleted()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ContingentProperties.NativeMethodInfoPtr_SetCompleted_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002542 RID: 9538 RVA: 0x000D607C File Offset: 0x000D427C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1298746, RefRangeEnd = 1298748, XrefRangeStart = 1298740, XrefRangeEnd = 1298746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UnregisterCancellationCallback()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ContingentProperties.NativeMethodInfoPtr_UnregisterCancellationCallback_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002543 RID: 9539 RVA: 0x000D60C0 File Offset: 0x000D42C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298748, XrefRangeEnd = 1298750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContingentProperties()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ContingentProperties.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002544 RID: 9540 RVA: 0x000D610C File Offset: 0x000D430C
			// Note: this type is marked as 'beforefieldinit'.
			static ContingentProperties()
			{
				Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "ContingentProperties");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr);
				Task.ContingentProperties.NativeFieldInfoPtr_m_capturedContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_capturedContext");
				Task.ContingentProperties.NativeFieldInfoPtr_m_completionEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_completionEvent");
				Task.ContingentProperties.NativeFieldInfoPtr_m_exceptionsHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_exceptionsHolder");
				Task.ContingentProperties.NativeFieldInfoPtr_m_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_cancellationToken");
				Task.ContingentProperties.NativeFieldInfoPtr_m_cancellationRegistration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_cancellationRegistration");
				Task.ContingentProperties.NativeFieldInfoPtr_m_internalCancellationRequested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_internalCancellationRequested");
				Task.ContingentProperties.NativeFieldInfoPtr_m_completionCountdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_completionCountdown");
				Task.ContingentProperties.NativeFieldInfoPtr_m_exceptionalChildren = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, "m_exceptionalChildren");
				Task.ContingentProperties.NativeMethodInfoPtr_SetCompleted_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, 100668732);
				Task.ContingentProperties.NativeMethodInfoPtr_UnregisterCancellationCallback_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, 100668733);
				Task.ContingentProperties.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ContingentProperties>.NativeClassPtr, 100668734);
			}

			// Token: 0x06002545 RID: 9541 RVA: 0x0000215C File Offset: 0x0000035C
			public ContingentProperties(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700076C RID: 1900
			// (get) Token: 0x06002546 RID: 9542 RVA: 0x000D6214 File Offset: 0x000D4414
			// (set) Token: 0x06002547 RID: 9543 RVA: 0x000D6248 File Offset: 0x000D4448
			public unsafe ExecutionContext m_capturedContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_capturedContext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_capturedContext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700076D RID: 1901
			// (get) Token: 0x06002548 RID: 9544 RVA: 0x000D6270 File Offset: 0x000D4470
			// (set) Token: 0x06002549 RID: 9545 RVA: 0x000D62A4 File Offset: 0x000D44A4
			public unsafe ManualResetEventSlim m_completionEvent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_completionEvent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEventSlim>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_completionEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700076E RID: 1902
			// (get) Token: 0x0600254A RID: 9546 RVA: 0x000D62CC File Offset: 0x000D44CC
			// (set) Token: 0x0600254B RID: 9547 RVA: 0x000D6300 File Offset: 0x000D4500
			public unsafe TaskExceptionHolder m_exceptionsHolder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_exceptionsHolder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskExceptionHolder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_exceptionsHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700076F RID: 1903
			// (get) Token: 0x0600254C RID: 9548 RVA: 0x000D6328 File Offset: 0x000D4528
			// (set) Token: 0x0600254D RID: 9549 RVA: 0x000D635A File Offset: 0x000D455A
			public CancellationToken m_cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000770 RID: 1904
			// (get) Token: 0x0600254E RID: 9550 RVA: 0x000D6390 File Offset: 0x000D4590
			// (set) Token: 0x0600254F RID: 9551 RVA: 0x000D63C4 File Offset: 0x000D45C4
			public unsafe Object m_cancellationRegistration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_cancellationRegistration);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_cancellationRegistration), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000771 RID: 1905
			// (get) Token: 0x06002550 RID: 9552 RVA: 0x000D63EC File Offset: 0x000D45EC
			// (set) Token: 0x06002551 RID: 9553 RVA: 0x000D6414 File Offset: 0x000D4614
			public unsafe int m_internalCancellationRequested
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_internalCancellationRequested);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_internalCancellationRequested)) = value;
				}
			}

			// Token: 0x17000772 RID: 1906
			// (get) Token: 0x06002552 RID: 9554 RVA: 0x000D6438 File Offset: 0x000D4638
			// (set) Token: 0x06002553 RID: 9555 RVA: 0x000D6460 File Offset: 0x000D4660
			public unsafe int m_completionCountdown
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_completionCountdown);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_completionCountdown)) = value;
				}
			}

			// Token: 0x17000773 RID: 1907
			// (get) Token: 0x06002554 RID: 9556 RVA: 0x000D6484 File Offset: 0x000D4684
			// (set) Token: 0x06002555 RID: 9557 RVA: 0x000D64B8 File Offset: 0x000D46B8
			public unsafe LowLevelListWithIList<Task> m_exceptionalChildren
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_exceptionalChildren);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LowLevelListWithIList<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ContingentProperties.NativeFieldInfoPtr_m_exceptionalChildren), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002221 RID: 8737
			private static readonly IntPtr NativeFieldInfoPtr_m_capturedContext;

			// Token: 0x04002222 RID: 8738
			private static readonly IntPtr NativeFieldInfoPtr_m_completionEvent;

			// Token: 0x04002223 RID: 8739
			private static readonly IntPtr NativeFieldInfoPtr_m_exceptionsHolder;

			// Token: 0x04002224 RID: 8740
			private static readonly IntPtr NativeFieldInfoPtr_m_cancellationToken;

			// Token: 0x04002225 RID: 8741
			private static readonly IntPtr NativeFieldInfoPtr_m_cancellationRegistration;

			// Token: 0x04002226 RID: 8742
			private static readonly IntPtr NativeFieldInfoPtr_m_internalCancellationRequested;

			// Token: 0x04002227 RID: 8743
			private static readonly IntPtr NativeFieldInfoPtr_m_completionCountdown;

			// Token: 0x04002228 RID: 8744
			private static readonly IntPtr NativeFieldInfoPtr_m_exceptionalChildren;

			// Token: 0x04002229 RID: 8745
			private static readonly IntPtr NativeMethodInfoPtr_SetCompleted_Internal_Void_0;

			// Token: 0x0400222A RID: 8746
			private static readonly IntPtr NativeMethodInfoPtr_UnregisterCancellationCallback_Internal_Void_0;

			// Token: 0x0400222B RID: 8747
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002F7 RID: 759
		public sealed class SetOnInvokeMres : ManualResetEventSlim
		{
			// Token: 0x06002556 RID: 9558 RVA: 0x000D64E0 File Offset: 0x000D46E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298750, XrefRangeEnd = 1298754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SetOnInvokeMres()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.SetOnInvokeMres>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.SetOnInvokeMres.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002557 RID: 9559 RVA: 0x000D652C File Offset: 0x000D472C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298754, XrefRangeEnd = 1298755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke(Task completingTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.SetOnInvokeMres.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000774 RID: 1908
			// (get) Token: 0x06002558 RID: 9560 RVA: 0x000D6588 File Offset: 0x000D4788
			public unsafe bool InvokeMayRunArbitraryCode
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.SetOnInvokeMres.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002559 RID: 9561 RVA: 0x000D65D8 File Offset: 0x000D47D8
			// Note: this type is marked as 'beforefieldinit'.
			static SetOnInvokeMres()
			{
				Il2CppClassPointerStore<Task.SetOnInvokeMres>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "SetOnInvokeMres");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.SetOnInvokeMres>.NativeClassPtr);
				Task.SetOnInvokeMres.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.SetOnInvokeMres>.NativeClassPtr, 100668735);
				Task.SetOnInvokeMres.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.SetOnInvokeMres>.NativeClassPtr, 100668736);
				Task.SetOnInvokeMres.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.SetOnInvokeMres>.NativeClassPtr, 100668737);
			}

			// Token: 0x0600255A RID: 9562 RVA: 0x000D663F File Offset: 0x000D483F
			public SetOnInvokeMres(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400222C RID: 8748
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x0400222D RID: 8749
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

			// Token: 0x0400222E RID: 8750
			private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x020002F8 RID: 760
		public sealed class SetOnCountdownMres : ManualResetEventSlim
		{
			// Token: 0x0600255B RID: 9563 RVA: 0x000D6648 File Offset: 0x000D4848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298755, XrefRangeEnd = 1298759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SetOnCountdownMres(int count)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref count;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.SetOnCountdownMres.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600255C RID: 9564 RVA: 0x000D66A8 File Offset: 0x000D48A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298759, XrefRangeEnd = 1298761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke(Task completingTask)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(completingTask);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.SetOnCountdownMres.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000776 RID: 1910
			// (get) Token: 0x0600255D RID: 9565 RVA: 0x000D6704 File Offset: 0x000D4904
			public unsafe bool InvokeMayRunArbitraryCode
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.SetOnCountdownMres.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600255E RID: 9566 RVA: 0x000D6754 File Offset: 0x000D4954
			// Note: this type is marked as 'beforefieldinit'.
			static SetOnCountdownMres()
			{
				Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "SetOnCountdownMres");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr);
				Task.SetOnCountdownMres.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr, "_count");
				Task.SetOnCountdownMres.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr, 100668738);
				Task.SetOnCountdownMres.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr, 100668739);
				Task.SetOnCountdownMres.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.SetOnCountdownMres>.NativeClassPtr, 100668740);
			}

			// Token: 0x0600255F RID: 9567 RVA: 0x000D663F File Offset: 0x000D483F
			public SetOnCountdownMres(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000775 RID: 1909
			// (get) Token: 0x06002560 RID: 9568 RVA: 0x000D67D0 File Offset: 0x000D49D0
			// (set) Token: 0x06002561 RID: 9569 RVA: 0x000D67F8 File Offset: 0x000D49F8
			public unsafe int _count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.SetOnCountdownMres.NativeFieldInfoPtr__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.SetOnCountdownMres.NativeFieldInfoPtr__count)) = value;
				}
			}

			// Token: 0x0400222F RID: 8751
			private static readonly IntPtr NativeFieldInfoPtr__count;

			// Token: 0x04002230 RID: 8752
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x04002231 RID: 8753
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

			// Token: 0x04002232 RID: 8754
			private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x020002F9 RID: 761
		public sealed class DelayPromise : Task<VoidTaskResult>
		{
			// Token: 0x06002562 RID: 9570 RVA: 0x000D681C File Offset: 0x000D4A1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298761, XrefRangeEnd = 1298772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DelayPromise(CancellationToken token)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.DelayPromise.NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002563 RID: 9571 RVA: 0x000D6884 File Offset: 0x000D4A84
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1298790, RefRangeEnd = 1298792, XrefRangeStart = 1298772, XrefRangeEnd = 1298790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Complete()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.DelayPromise.NativeMethodInfoPtr_Complete_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002564 RID: 9572 RVA: 0x000D68C8 File Offset: 0x000D4AC8
			// Note: this type is marked as 'beforefieldinit'.
			static DelayPromise()
			{
				Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "DelayPromise");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr);
				Task.DelayPromise.NativeFieldInfoPtr_Token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr, "Token");
				Task.DelayPromise.NativeFieldInfoPtr_Registration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr, "Registration");
				Task.DelayPromise.NativeFieldInfoPtr_Timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr, "Timer");
				Task.DelayPromise.NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr, 100668741);
				Task.DelayPromise.NativeMethodInfoPtr_Complete_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.DelayPromise>.NativeClassPtr, 100668742);
			}

			// Token: 0x06002565 RID: 9573 RVA: 0x000C7E7F File Offset: 0x000C607F
			public DelayPromise(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000777 RID: 1911
			// (get) Token: 0x06002566 RID: 9574 RVA: 0x000D6958 File Offset: 0x000D4B58
			// (set) Token: 0x06002567 RID: 9575 RVA: 0x000D698A File Offset: 0x000D4B8A
			public CancellationToken Token
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.DelayPromise.NativeFieldInfoPtr_Token);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.DelayPromise.NativeFieldInfoPtr_Token), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000778 RID: 1912
			// (get) Token: 0x06002568 RID: 9576 RVA: 0x000D69C0 File Offset: 0x000D4BC0
			// (set) Token: 0x06002569 RID: 9577 RVA: 0x000D69F2 File Offset: 0x000D4BF2
			public CancellationTokenRegistration Registration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.DelayPromise.NativeFieldInfoPtr_Registration);
					return new CancellationTokenRegistration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.DelayPromise.NativeFieldInfoPtr_Registration), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000779 RID: 1913
			// (get) Token: 0x0600256A RID: 9578 RVA: 0x000D6A28 File Offset: 0x000D4C28
			// (set) Token: 0x0600256B RID: 9579 RVA: 0x000D6A5C File Offset: 0x000D4C5C
			public unsafe Timer Timer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.DelayPromise.NativeFieldInfoPtr_Timer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Timer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.DelayPromise.NativeFieldInfoPtr_Timer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002233 RID: 8755
			private static readonly IntPtr NativeFieldInfoPtr_Token;

			// Token: 0x04002234 RID: 8756
			private static readonly IntPtr NativeFieldInfoPtr_Registration;

			// Token: 0x04002235 RID: 8757
			private static readonly IntPtr NativeFieldInfoPtr_Timer;

			// Token: 0x04002236 RID: 8758
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_0;

			// Token: 0x04002237 RID: 8759
			private static readonly IntPtr NativeMethodInfoPtr_Complete_Internal_Void_0;
		}

		// Token: 0x020002FA RID: 762
		public sealed class WhenAllPromise : Task<VoidTaskResult>
		{
			// Token: 0x0600256C RID: 9580 RVA: 0x000D6A84 File Offset: 0x000D4C84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298792, XrefRangeEnd = 1298814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhenAllPromise(Il2CppReferenceArray<Task> tasks)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600256D RID: 9581 RVA: 0x000D6AE8 File Offset: 0x000D4CE8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1298845, RefRangeEnd = 1298846, XrefRangeStart = 1298814, XrefRangeEnd = 1298845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke(Task ignored)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ignored);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x1700077C RID: 1916
			// (get) Token: 0x0600256E RID: 9582 RVA: 0x000D6B44 File Offset: 0x000D4D44
			public unsafe override bool ShouldNotifyDebuggerOfWaitCompletion
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298846, XrefRangeEnd = 1298848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700077D RID: 1917
			// (get) Token: 0x0600256F RID: 9583 RVA: 0x000D6B94 File Offset: 0x000D4D94
			public unsafe bool InvokeMayRunArbitraryCode
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002570 RID: 9584 RVA: 0x000D6BE4 File Offset: 0x000D4DE4
			// Note: this type is marked as 'beforefieldinit'.
			static WhenAllPromise()
			{
				Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "WhenAllPromise");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr);
				Task.WhenAllPromise.NativeFieldInfoPtr_m_tasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr, "m_tasks");
				Task.WhenAllPromise.NativeFieldInfoPtr_m_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr, "m_count");
				Task.WhenAllPromise.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr, 100668743);
				Task.WhenAllPromise.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr, 100668744);
				Task.WhenAllPromise.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr, 100668745);
				Task.WhenAllPromise.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise>.NativeClassPtr, 100668746);
			}

			// Token: 0x06002571 RID: 9585 RVA: 0x000C7E7F File Offset: 0x000C607F
			public WhenAllPromise(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700077A RID: 1914
			// (get) Token: 0x06002572 RID: 9586 RVA: 0x000D6C88 File Offset: 0x000D4E88
			// (set) Token: 0x06002573 RID: 9587 RVA: 0x000D6CBC File Offset: 0x000D4EBC
			public unsafe Il2CppReferenceArray<Task> m_tasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise.NativeFieldInfoPtr_m_tasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise.NativeFieldInfoPtr_m_tasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700077B RID: 1915
			// (get) Token: 0x06002574 RID: 9588 RVA: 0x000D6CE4 File Offset: 0x000D4EE4
			// (set) Token: 0x06002575 RID: 9589 RVA: 0x000D6D0C File Offset: 0x000D4F0C
			public unsafe int m_count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise.NativeFieldInfoPtr_m_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise.NativeFieldInfoPtr_m_count)) = value;
				}
			}

			// Token: 0x04002238 RID: 8760
			private static readonly IntPtr NativeFieldInfoPtr_m_tasks;

			// Token: 0x04002239 RID: 8761
			private static readonly IntPtr NativeFieldInfoPtr_m_count;

			// Token: 0x0400223A RID: 8762
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_0;

			// Token: 0x0400223B RID: 8763
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

			// Token: 0x0400223C RID: 8764
			private static readonly IntPtr NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0;

			// Token: 0x0400223D RID: 8765
			private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x020002FB RID: 763
		public sealed class WhenAllPromise<T> : Task<Il2CppArrayBase<T>>
		{
			// Token: 0x06002576 RID: 9590 RVA: 0x000D6D30 File Offset: 0x000D4F30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298848, XrefRangeEnd = 1298872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WhenAllPromise(Il2CppReferenceArray<Task<T>> tasks)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tasks);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise<T>.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002577 RID: 9591 RVA: 0x000D6D94 File Offset: 0x000D4F94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298872, XrefRangeEnd = 1298918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke(Task ignored)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ignored);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000780 RID: 1920
			// (get) Token: 0x06002578 RID: 9592 RVA: 0x000D6DF0 File Offset: 0x000D4FF0
			public unsafe override bool ShouldNotifyDebuggerOfWaitCompletion
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298918, XrefRangeEnd = 1298920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise<T>.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000781 RID: 1921
			// (get) Token: 0x06002579 RID: 9593 RVA: 0x000D6E40 File Offset: 0x000D5040
			public unsafe bool InvokeMayRunArbitraryCode
			{
				[CallerCount(21)]
				[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.WhenAllPromise<T>.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600257A RID: 9594 RVA: 0x000D6E90 File Offset: 0x000D5090
			// Note: this type is marked as 'beforefieldinit'.
			static WhenAllPromise()
			{
				Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "WhenAllPromise`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr);
				Task.WhenAllPromise<T>.NativeFieldInfoPtr_m_tasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr, "m_tasks");
				Task.WhenAllPromise<T>.NativeFieldInfoPtr_m_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr, "m_count");
				Task.WhenAllPromise<T>.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr, 100668747);
				Task.WhenAllPromise<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr, 100668748);
				Task.WhenAllPromise<T>.NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr, 100668749);
				Task.WhenAllPromise<T>.NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.WhenAllPromise<T>>.NativeClassPtr, 100668750);
			}

			// Token: 0x0600257B RID: 9595 RVA: 0x000D6F6E File Offset: 0x000D516E
			public WhenAllPromise(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700077E RID: 1918
			// (get) Token: 0x0600257C RID: 9596 RVA: 0x000D6F78 File Offset: 0x000D5178
			// (set) Token: 0x0600257D RID: 9597 RVA: 0x000D6FAC File Offset: 0x000D51AC
			public unsafe Il2CppReferenceArray<Task<T>> m_tasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise<T>.NativeFieldInfoPtr_m_tasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Task<T>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise<T>.NativeFieldInfoPtr_m_tasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700077F RID: 1919
			// (get) Token: 0x0600257E RID: 9598 RVA: 0x000D6FD4 File Offset: 0x000D51D4
			// (set) Token: 0x0600257F RID: 9599 RVA: 0x000D6FFC File Offset: 0x000D51FC
			public unsafe int m_count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise<T>.NativeFieldInfoPtr_m_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.WhenAllPromise<T>.NativeFieldInfoPtr_m_count)) = value;
				}
			}

			// Token: 0x0400223E RID: 8766
			private static readonly IntPtr NativeFieldInfoPtr_m_tasks;

			// Token: 0x0400223F RID: 8767
			private static readonly IntPtr NativeFieldInfoPtr_m_count;

			// Token: 0x04002240 RID: 8768
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_Task_1_T_0;

			// Token: 0x04002241 RID: 8769
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Final_New_Void_Task_0;

			// Token: 0x04002242 RID: 8770
			private static readonly IntPtr NativeMethodInfoPtr_get_ShouldNotifyDebuggerOfWaitCompletion_Internal_Virtual_get_Boolean_0;

			// Token: 0x04002243 RID: 8771
			private static readonly IntPtr NativeMethodInfoPtr_get_InvokeMayRunArbitraryCode_Public_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x020002FC RID: 764
		[ObfuscatedName("System.Threading.Tasks.Task/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique : Object
		{
			// Token: 0x06002580 RID: 9600 RVA: 0x000D7020 File Offset: 0x000D5220
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002581 RID: 9601 RVA: 0x000D706C File Offset: 0x000D526C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298920, XrefRangeEnd = 1298925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Delay_b__247_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr__Delay_b__247_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002582 RID: 9602 RVA: 0x000D70C8 File Offset: 0x000D52C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298925, XrefRangeEnd = 1298930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Delay_b__247_1(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr__Delay_b__247_1_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002583 RID: 9603 RVA: 0x000D7124 File Offset: 0x000D5324
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298930, XrefRangeEnd = 1298935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task.ContingentProperties __cctor_b__271_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr___cctor_b__271_0_Internal_ContingentProperties_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task.ContingentProperties>(intPtr3) : null;
			}

			// Token: 0x06002584 RID: 9604 RVA: 0x000D717C File Offset: 0x000D537C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1298935, XrefRangeEnd = 1298936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__271_1(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr___cctor_b__271_1_Internal_Boolean_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002585 RID: 9605 RVA: 0x000D71E4 File Offset: 0x000D53E4
			[CallerCount(0)]
			public unsafe bool __cctor_b__271_2(Object tc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tc);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr___cctor_b__271_2_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002586 RID: 9606 RVA: 0x000D724C File Offset: 0x000D544C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique()
			{
				Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr);
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, "<>9");
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9__247_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, "<>9__247_0");
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9__247_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, "<>9__247_1");
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, 100668752);
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr__Delay_b__247_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, 100668753);
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr__Delay_b__247_1_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, 100668754);
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr___cctor_b__271_0_Internal_ContingentProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, 100668755);
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr___cctor_b__271_1_Internal_Boolean_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, 100668756);
				Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeMethodInfoPtr___cctor_b__271_2_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>.NativeClassPtr, 100668757);
			}

			// Token: 0x06002587 RID: 9607 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000782 RID: 1922
			// (get) Token: 0x06002588 RID: 9608 RVA: 0x000D732C File Offset: 0x000D552C
			// (set) Token: 0x06002589 RID: 9609 RVA: 0x000D7357 File Offset: 0x000D5557
			public unsafe static Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000783 RID: 1923
			// (get) Token: 0x0600258A RID: 9610 RVA: 0x000D736C File Offset: 0x000D556C
			// (set) Token: 0x0600258B RID: 9611 RVA: 0x000D7397 File Offset: 0x000D5597
			public unsafe static Action<Object> __9__247_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9__247_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9__247_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000784 RID: 1924
			// (get) Token: 0x0600258C RID: 9612 RVA: 0x000D73AC File Offset: 0x000D55AC
			// (set) Token: 0x0600258D RID: 9613 RVA: 0x000D73D7 File Offset: 0x000D55D7
			public unsafe static TimerCallback __9__247_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9__247_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Task.ObjectCompilerGeneratedNPrivateSealedObAc1TiObUnique.NativeFieldInfoPtr___9__247_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002244 RID: 8772
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04002245 RID: 8773
			private static readonly IntPtr NativeFieldInfoPtr___9__247_0;

			// Token: 0x04002246 RID: 8774
			private static readonly IntPtr NativeFieldInfoPtr___9__247_1;

			// Token: 0x04002247 RID: 8775
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002248 RID: 8776
			private static readonly IntPtr NativeMethodInfoPtr__Delay_b__247_0_Internal_Void_Object_0;

			// Token: 0x04002249 RID: 8777
			private static readonly IntPtr NativeMethodInfoPtr__Delay_b__247_1_Internal_Void_Object_0;

			// Token: 0x0400224A RID: 8778
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__271_0_Internal_ContingentProperties_0;

			// Token: 0x0400224B RID: 8779
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__271_1_Internal_Boolean_Task_0;

			// Token: 0x0400224C RID: 8780
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__271_2_Internal_Boolean_Object_0;
		}

		// Token: 0x020002FD RID: 765
		private sealed class MethodInfoStoreGeneric_ContinueWith_Public_Task_1_TResult_Func_2_Task_TResult_0<TResult>
		{
			// Token: 0x0400224D RID: 8781
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_ContinueWith_Public_Task_1_TResult_Func_2_Task_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x020002FE RID: 766
		private sealed class MethodInfoStoreGeneric_ContinueWith_Private_Task_1_TResult_Func_2_Task_TResult_TaskScheduler_CancellationToken_TaskContinuationOptions_0<TResult>
		{
			// Token: 0x0400224E RID: 8782
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_ContinueWith_Private_Task_1_TResult_Func_2_Task_TResult_TaskScheduler_CancellationToken_TaskContinuationOptions_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x020002FF RID: 767
		private sealed class MethodInfoStoreGeneric_AddToList_Private_Static_Void_T_byref_LowLevelListWithIList_1_T_Int32_0<T>
		{
			// Token: 0x0400224F RID: 8783
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_AddToList_Private_Static_Void_T_byref_LowLevelListWithIList_1_T_Int32_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000300 RID: 768
		private sealed class MethodInfoStoreGeneric_FromResult_Public_Static_Task_1_TResult_TResult_0<TResult>
		{
			// Token: 0x04002250 RID: 8784
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_FromResult_Public_Static_Task_1_TResult_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000301 RID: 769
		private sealed class MethodInfoStoreGeneric_FromException_Public_Static_Task_1_TResult_Exception_0<TResult>
		{
			// Token: 0x04002251 RID: 8785
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_FromException_Public_Static_Task_1_TResult_Exception_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000302 RID: 770
		private sealed class MethodInfoStoreGeneric_FromCancellation_Internal_Static_Task_1_TResult_CancellationToken_0<TResult>
		{
			// Token: 0x04002252 RID: 8786
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_1_TResult_CancellationToken_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000303 RID: 771
		private sealed class MethodInfoStoreGeneric_FromCanceled_Public_Static_Task_1_TResult_CancellationToken_0<TResult>
		{
			// Token: 0x04002253 RID: 8787
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_FromCanceled_Public_Static_Task_1_TResult_CancellationToken_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000304 RID: 772
		private sealed class MethodInfoStoreGeneric_FromCancellation_Internal_Static_Task_1_TResult_OperationCanceledException_0<TResult>
		{
			// Token: 0x04002254 RID: 8788
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_FromCancellation_Internal_Static_Task_1_TResult_OperationCanceledException_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000305 RID: 773
		private sealed class MethodInfoStoreGeneric_Run_Public_Static_Task_1_TResult_Func_1_TResult_0<TResult>
		{
			// Token: 0x04002255 RID: 8789
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000306 RID: 774
		private sealed class MethodInfoStoreGeneric_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_0<TResult>
		{
			// Token: 0x04002256 RID: 8790
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000307 RID: 775
		private sealed class MethodInfoStoreGeneric_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_CancellationToken_0<TResult>
		{
			// Token: 0x04002257 RID: 8791
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_Run_Public_Static_Task_1_TResult_Func_1_Task_1_TResult_CancellationToken_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000308 RID: 776
		private sealed class MethodInfoStoreGeneric_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_IEnumerable_1_Task_1_TResult_0<TResult>
		{
			// Token: 0x04002258 RID: 8792
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_IEnumerable_1_Task_1_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x02000309 RID: 777
		private sealed class MethodInfoStoreGeneric_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0<TResult>
		{
			// Token: 0x04002259 RID: 8793
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_WhenAll_Public_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x0200030A RID: 778
		private sealed class MethodInfoStoreGeneric_InternalWhenAll_Private_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0<TResult>
		{
			// Token: 0x0400225A RID: 8794
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_InternalWhenAll_Private_Static_Task_1_Il2CppArrayBase_1_TResult_Il2CppReferenceArray_1_Task_1_TResult_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}

		// Token: 0x0200030B RID: 779
		private sealed class MethodInfoStoreGeneric_CreateUnwrapPromise_Public_Static_Task_1_TResult_Task_Boolean_0<TResult>
		{
			// Token: 0x0400225B RID: 8795
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Task.NativeMethodInfoPtr_CreateUnwrapPromise_Public_Static_Task_1_TResult_Task_Boolean_0, Il2CppClassPointerStore<Task>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) }))));
		}
	}
}
