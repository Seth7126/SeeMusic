using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Remoting.Messaging;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000286 RID: 646
	[Serializable]
	public sealed class ExecutionContext : Object
	{
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x000B86B8 File Offset: 0x000B68B8
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x000B8708 File Offset: 0x000B6908
		public unsafe bool isNewCapture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_isNewCapture_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_set_isNewCapture_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x000B875C File Offset: 0x000B695C
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x000B87AC File Offset: 0x000B69AC
		public unsafe bool isFlowSuppressed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_isFlowSuppressed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_set_isFlowSuppressed_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x000B8800 File Offset: 0x000B6A00
		public unsafe bool IsPreAllocatedDefault
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1291424, RefRangeEnd = 1291425, XrefRangeStart = 1291424, XrefRangeEnd = 1291424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_IsPreAllocatedDefault_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x000B8850 File Offset: 0x000B6A50
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x000B889C File Offset: 0x000B6A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291425, XrefRangeEnd = 1291426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext(bool isPreAllocatedDefault)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isPreAllocatedDefault;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x000B88FC File Offset: 0x000B6AFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1291466, RefRangeEnd = 1291468, XrefRangeStart = 1291426, XrefRangeEnd = 1291466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnAsyncLocalContextChanged(ExecutionContext previous, ExecutionContext current)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(current);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_OnAsyncLocalContextChanged_Internal_Static_Void_ExecutionContext_ExecutionContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x000B8960 File Offset: 0x000B6B60
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x000B89B8 File Offset: 0x000B6BB8
		public unsafe LogicalCallContext LogicalCallContext
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1291473, RefRangeEnd = 1291484, XrefRangeStart = 1291468, XrefRangeEnd = 1291473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_LogicalCallContext_Internal_get_LogicalCallContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LogicalCallContext>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_set_LogicalCallContext_Internal_set_Void_LogicalCallContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x000B8A14 File Offset: 0x000B6C14
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x000B8A6C File Offset: 0x000B6C6C
		public unsafe IllogicalCallContext IllogicalCallContext
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1291489, RefRangeEnd = 1291490, XrefRangeStart = 1291484, XrefRangeEnd = 1291489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_IllogicalCallContext_Internal_get_IllogicalCallContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IllogicalCallContext>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_set_IllogicalCallContext_Internal_set_Void_IllogicalCallContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000B8AC8 File Offset: 0x000B6CC8
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x000B8B20 File Offset: 0x000B6D20
		public unsafe SynchronizationContext SynchronizationContext
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_SynchronizationContext_Internal_get_SynchronizationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_set_SynchronizationContext_Internal_set_Void_SynchronizationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x000B8B7C File Offset: 0x000B6D7C
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x000B8BD4 File Offset: 0x000B6DD4
		public unsafe SynchronizationContext SynchronizationContextNoFlow
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_get_SynchronizationContextNoFlow_Internal_get_SynchronizationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_set_SynchronizationContextNoFlow_Internal_set_Void_SynchronizationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x000B8C30 File Offset: 0x000B6E30
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x000B8C74 File Offset: 0x000B6E74
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1291497, RefRangeEnd = 1291505, XrefRangeStart = 1291490, XrefRangeEnd = 1291497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Run(ExecutionContext executionContext, ContextCallback callback, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(executionContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_Run_Public_Static_Void_ExecutionContext_ContextCallback_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x000B8CF0 File Offset: 0x000B6EF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1291509, RefRangeEnd = 1291512, XrefRangeStart = 1291505, XrefRangeEnd = 1291509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Run(ExecutionContext executionContext, ContextCallback callback, Object state, bool preserveSyncCtx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(executionContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveSyncCtx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_Run_Internal_Static_Void_ExecutionContext_ContextCallback_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x000B8D80 File Offset: 0x000B6F80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291516, RefRangeEnd = 1291517, XrefRangeStart = 1291512, XrefRangeEnd = 1291516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RunInternal(ExecutionContext executionContext, ContextCallback callback, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(executionContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_RunInternal_Internal_Static_Void_ExecutionContext_ContextCallback_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x000B8DFC File Offset: 0x000B6FFC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1291543, RefRangeEnd = 1291546, XrefRangeStart = 1291517, XrefRangeEnd = 1291543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RunInternal(ExecutionContext executionContext, ContextCallback callback, Object state, bool preserveSyncCtx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(executionContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveSyncCtx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_RunInternal_Internal_Static_Void_ExecutionContext_ContextCallback_Object_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000B8E8C File Offset: 0x000B708C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1291556, RefRangeEnd = 1291560, XrefRangeStart = 1291546, XrefRangeEnd = 1291556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EstablishCopyOnWriteScope(ref ExecutionContextSwitcher ecsw)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(ecsw);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_EstablishCopyOnWriteScope_Internal_Static_Void_byref_ExecutionContextSwitcher_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000B8ED8 File Offset: 0x000B70D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291560, XrefRangeEnd = 1291566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EstablishCopyOnWriteScope(Thread currentThread, bool knownNullWindowsIdentity, ref ExecutionContextSwitcher ecsw)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentThread);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref knownNullWindowsIdentity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(ecsw);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_EstablishCopyOnWriteScope_Private_Static_Void_Thread_Boolean_byref_ExecutionContextSwitcher_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x000B8F50 File Offset: 0x000B7150
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291583, RefRangeEnd = 1291584, XrefRangeStart = 1291566, XrefRangeEnd = 1291583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExecutionContextSwitcher SetExecutionContext(ExecutionContext executionContext, bool preserveSyncCtx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(executionContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveSyncCtx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_SetExecutionContext_Internal_Static_ExecutionContextSwitcher_ExecutionContext_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ExecutionContextSwitcher(intPtr);
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x000B8FB8 File Offset: 0x000B71B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291597, RefRangeEnd = 1291598, XrefRangeStart = 1291584, XrefRangeEnd = 1291597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext CreateCopy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_CreateCopy_Public_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000B9010 File Offset: 0x000B7210
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1291618, RefRangeEnd = 1291620, XrefRangeStart = 1291598, XrefRangeEnd = 1291618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext CreateMutableCopy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_CreateMutableCopy_Internal_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x000B9068 File Offset: 0x000B7268
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1291623, RefRangeEnd = 1291626, XrefRangeStart = 1291620, XrefRangeEnd = 1291623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFlowSuppressed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_IsFlowSuppressed_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x000B90AC File Offset: 0x000B72AC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1291630, RefRangeEnd = 1291637, XrefRangeStart = 1291626, XrefRangeEnd = 1291630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExecutionContext Capture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_Capture_Public_Static_ExecutionContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000B90F4 File Offset: 0x000B72F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291641, RefRangeEnd = 1291642, XrefRangeStart = 1291637, XrefRangeEnd = 1291641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExecutionContext FastCapture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_FastCapture_Internal_Static_ExecutionContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000B913C File Offset: 0x000B733C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1291646, RefRangeEnd = 1291650, XrefRangeStart = 1291642, XrefRangeEnd = 1291646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExecutionContext Capture(ref StackCrawlMark stackMark, ExecutionContext.CaptureOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &stackMark;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_Capture_Internal_Static_ExecutionContext_byref_StackCrawlMark_CaptureOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000B91AC File Offset: 0x000B73AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291650, XrefRangeEnd = 1291659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000B9224 File Offset: 0x000B7424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1291659, XrefRangeEnd = 1291674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExecutionContext(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000B92A4 File Offset: 0x000B74A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1291676, RefRangeEnd = 1291677, XrefRangeStart = 1291674, XrefRangeEnd = 1291676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDefaultFTContext(bool ignoreSyncCtx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ignoreSyncCtx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.NativeMethodInfoPtr_IsDefaultFTContext_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x000B9308 File Offset: 0x000B7508
		// Note: this type is marked as 'beforefieldinit'.
		static ExecutionContext()
		{
			Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ExecutionContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr);
			ExecutionContext.NativeFieldInfoPtr__syncContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_syncContext");
			ExecutionContext.NativeFieldInfoPtr__syncContextNoFlow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_syncContextNoFlow");
			ExecutionContext.NativeFieldInfoPtr__logicalCallContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_logicalCallContext");
			ExecutionContext.NativeFieldInfoPtr__illogicalCallContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_illogicalCallContext");
			ExecutionContext.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_flags");
			ExecutionContext.NativeFieldInfoPtr__localValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_localValues");
			ExecutionContext.NativeFieldInfoPtr__localChangeNotifications = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "_localChangeNotifications");
			ExecutionContext.NativeFieldInfoPtr_s_dummyDefaultEC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "s_dummyDefaultEC");
			ExecutionContext.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "Default");
			ExecutionContext.NativeMethodInfoPtr_get_isNewCapture_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668029);
			ExecutionContext.NativeMethodInfoPtr_set_isNewCapture_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668030);
			ExecutionContext.NativeMethodInfoPtr_get_isFlowSuppressed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668031);
			ExecutionContext.NativeMethodInfoPtr_set_isFlowSuppressed_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668032);
			ExecutionContext.NativeMethodInfoPtr_get_IsPreAllocatedDefault_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668033);
			ExecutionContext.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668034);
			ExecutionContext.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668035);
			ExecutionContext.NativeMethodInfoPtr_OnAsyncLocalContextChanged_Internal_Static_Void_ExecutionContext_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668036);
			ExecutionContext.NativeMethodInfoPtr_get_LogicalCallContext_Internal_get_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668037);
			ExecutionContext.NativeMethodInfoPtr_set_LogicalCallContext_Internal_set_Void_LogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668038);
			ExecutionContext.NativeMethodInfoPtr_get_IllogicalCallContext_Internal_get_IllogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668039);
			ExecutionContext.NativeMethodInfoPtr_set_IllogicalCallContext_Internal_set_Void_IllogicalCallContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668040);
			ExecutionContext.NativeMethodInfoPtr_get_SynchronizationContext_Internal_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668041);
			ExecutionContext.NativeMethodInfoPtr_set_SynchronizationContext_Internal_set_Void_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668042);
			ExecutionContext.NativeMethodInfoPtr_get_SynchronizationContextNoFlow_Internal_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668043);
			ExecutionContext.NativeMethodInfoPtr_set_SynchronizationContextNoFlow_Internal_set_Void_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668044);
			ExecutionContext.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668045);
			ExecutionContext.NativeMethodInfoPtr_Run_Public_Static_Void_ExecutionContext_ContextCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668046);
			ExecutionContext.NativeMethodInfoPtr_Run_Internal_Static_Void_ExecutionContext_ContextCallback_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668047);
			ExecutionContext.NativeMethodInfoPtr_RunInternal_Internal_Static_Void_ExecutionContext_ContextCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668048);
			ExecutionContext.NativeMethodInfoPtr_RunInternal_Internal_Static_Void_ExecutionContext_ContextCallback_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668049);
			ExecutionContext.NativeMethodInfoPtr_EstablishCopyOnWriteScope_Internal_Static_Void_byref_ExecutionContextSwitcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668050);
			ExecutionContext.NativeMethodInfoPtr_EstablishCopyOnWriteScope_Private_Static_Void_Thread_Boolean_byref_ExecutionContextSwitcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668051);
			ExecutionContext.NativeMethodInfoPtr_SetExecutionContext_Internal_Static_ExecutionContextSwitcher_ExecutionContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668052);
			ExecutionContext.NativeMethodInfoPtr_CreateCopy_Public_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668053);
			ExecutionContext.NativeMethodInfoPtr_CreateMutableCopy_Internal_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668054);
			ExecutionContext.NativeMethodInfoPtr_IsFlowSuppressed_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668055);
			ExecutionContext.NativeMethodInfoPtr_Capture_Public_Static_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668056);
			ExecutionContext.NativeMethodInfoPtr_FastCapture_Internal_Static_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668057);
			ExecutionContext.NativeMethodInfoPtr_Capture_Internal_Static_ExecutionContext_byref_StackCrawlMark_CaptureOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668058);
			ExecutionContext.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668059);
			ExecutionContext.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668060);
			ExecutionContext.NativeMethodInfoPtr_IsDefaultFTContext_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, 100668061);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x0000215C File Offset: 0x0000035C
		public ExecutionContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x000B9680 File Offset: 0x000B7880
		// (set) Token: 0x06001F88 RID: 8072 RVA: 0x000B96B4 File Offset: 0x000B78B4
		public unsafe SynchronizationContext _syncContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__syncContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__syncContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x000B96DC File Offset: 0x000B78DC
		// (set) Token: 0x06001F8A RID: 8074 RVA: 0x000B9710 File Offset: 0x000B7910
		public unsafe SynchronizationContext _syncContextNoFlow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__syncContextNoFlow);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__syncContextNoFlow), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x000B9738 File Offset: 0x000B7938
		// (set) Token: 0x06001F8C RID: 8076 RVA: 0x000B976C File Offset: 0x000B796C
		public unsafe LogicalCallContext _logicalCallContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__logicalCallContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LogicalCallContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__logicalCallContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001F8D RID: 8077 RVA: 0x000B9794 File Offset: 0x000B7994
		// (set) Token: 0x06001F8E RID: 8078 RVA: 0x000B97C8 File Offset: 0x000B79C8
		public unsafe IllogicalCallContext _illogicalCallContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__illogicalCallContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IllogicalCallContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__illogicalCallContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001F8F RID: 8079 RVA: 0x000B97F0 File Offset: 0x000B79F0
		// (set) Token: 0x06001F90 RID: 8080 RVA: 0x000B9818 File Offset: 0x000B7A18
		public unsafe ExecutionContext.Flags _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001F91 RID: 8081 RVA: 0x000B983C File Offset: 0x000B7A3C
		// (set) Token: 0x06001F92 RID: 8082 RVA: 0x000B9870 File Offset: 0x000B7A70
		public unsafe Dictionary<IAsyncLocal, Object> _localValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__localValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IAsyncLocal, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__localValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001F93 RID: 8083 RVA: 0x000B9898 File Offset: 0x000B7A98
		// (set) Token: 0x06001F94 RID: 8084 RVA: 0x000B98CC File Offset: 0x000B7ACC
		public unsafe List<IAsyncLocal> _localChangeNotifications
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__localChangeNotifications);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IAsyncLocal>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.NativeFieldInfoPtr__localChangeNotifications), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001F95 RID: 8085 RVA: 0x000B98F4 File Offset: 0x000B7AF4
		// (set) Token: 0x06001F96 RID: 8086 RVA: 0x000B991F File Offset: 0x000B7B1F
		public unsafe static ExecutionContext s_dummyDefaultEC
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecutionContext.NativeFieldInfoPtr_s_dummyDefaultEC, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecutionContext.NativeFieldInfoPtr_s_dummyDefaultEC, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x000B9934 File Offset: 0x000B7B34
		// (set) Token: 0x06001F98 RID: 8088 RVA: 0x000B995F File Offset: 0x000B7B5F
		public unsafe static ExecutionContext Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExecutionContext.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExecutionContext.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E17 RID: 7703
		private static readonly IntPtr NativeFieldInfoPtr__syncContext;

		// Token: 0x04001E18 RID: 7704
		private static readonly IntPtr NativeFieldInfoPtr__syncContextNoFlow;

		// Token: 0x04001E19 RID: 7705
		private static readonly IntPtr NativeFieldInfoPtr__logicalCallContext;

		// Token: 0x04001E1A RID: 7706
		private static readonly IntPtr NativeFieldInfoPtr__illogicalCallContext;

		// Token: 0x04001E1B RID: 7707
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x04001E1C RID: 7708
		private static readonly IntPtr NativeFieldInfoPtr__localValues;

		// Token: 0x04001E1D RID: 7709
		private static readonly IntPtr NativeFieldInfoPtr__localChangeNotifications;

		// Token: 0x04001E1E RID: 7710
		private static readonly IntPtr NativeFieldInfoPtr_s_dummyDefaultEC;

		// Token: 0x04001E1F RID: 7711
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04001E20 RID: 7712
		private static readonly IntPtr NativeMethodInfoPtr_get_isNewCapture_Internal_get_Boolean_0;

		// Token: 0x04001E21 RID: 7713
		private static readonly IntPtr NativeMethodInfoPtr_set_isNewCapture_Internal_set_Void_Boolean_0;

		// Token: 0x04001E22 RID: 7714
		private static readonly IntPtr NativeMethodInfoPtr_get_isFlowSuppressed_Internal_get_Boolean_0;

		// Token: 0x04001E23 RID: 7715
		private static readonly IntPtr NativeMethodInfoPtr_set_isFlowSuppressed_Internal_set_Void_Boolean_0;

		// Token: 0x04001E24 RID: 7716
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPreAllocatedDefault_Internal_get_Boolean_0;

		// Token: 0x04001E25 RID: 7717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04001E26 RID: 7718
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0;

		// Token: 0x04001E27 RID: 7719
		private static readonly IntPtr NativeMethodInfoPtr_OnAsyncLocalContextChanged_Internal_Static_Void_ExecutionContext_ExecutionContext_0;

		// Token: 0x04001E28 RID: 7720
		private static readonly IntPtr NativeMethodInfoPtr_get_LogicalCallContext_Internal_get_LogicalCallContext_0;

		// Token: 0x04001E29 RID: 7721
		private static readonly IntPtr NativeMethodInfoPtr_set_LogicalCallContext_Internal_set_Void_LogicalCallContext_0;

		// Token: 0x04001E2A RID: 7722
		private static readonly IntPtr NativeMethodInfoPtr_get_IllogicalCallContext_Internal_get_IllogicalCallContext_0;

		// Token: 0x04001E2B RID: 7723
		private static readonly IntPtr NativeMethodInfoPtr_set_IllogicalCallContext_Internal_set_Void_IllogicalCallContext_0;

		// Token: 0x04001E2C RID: 7724
		private static readonly IntPtr NativeMethodInfoPtr_get_SynchronizationContext_Internal_get_SynchronizationContext_0;

		// Token: 0x04001E2D RID: 7725
		private static readonly IntPtr NativeMethodInfoPtr_set_SynchronizationContext_Internal_set_Void_SynchronizationContext_0;

		// Token: 0x04001E2E RID: 7726
		private static readonly IntPtr NativeMethodInfoPtr_get_SynchronizationContextNoFlow_Internal_get_SynchronizationContext_0;

		// Token: 0x04001E2F RID: 7727
		private static readonly IntPtr NativeMethodInfoPtr_set_SynchronizationContextNoFlow_Internal_set_Void_SynchronizationContext_0;

		// Token: 0x04001E30 RID: 7728
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001E31 RID: 7729
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Static_Void_ExecutionContext_ContextCallback_Object_0;

		// Token: 0x04001E32 RID: 7730
		private static readonly IntPtr NativeMethodInfoPtr_Run_Internal_Static_Void_ExecutionContext_ContextCallback_Object_Boolean_0;

		// Token: 0x04001E33 RID: 7731
		private static readonly IntPtr NativeMethodInfoPtr_RunInternal_Internal_Static_Void_ExecutionContext_ContextCallback_Object_0;

		// Token: 0x04001E34 RID: 7732
		private static readonly IntPtr NativeMethodInfoPtr_RunInternal_Internal_Static_Void_ExecutionContext_ContextCallback_Object_Boolean_0;

		// Token: 0x04001E35 RID: 7733
		private static readonly IntPtr NativeMethodInfoPtr_EstablishCopyOnWriteScope_Internal_Static_Void_byref_ExecutionContextSwitcher_0;

		// Token: 0x04001E36 RID: 7734
		private static readonly IntPtr NativeMethodInfoPtr_EstablishCopyOnWriteScope_Private_Static_Void_Thread_Boolean_byref_ExecutionContextSwitcher_0;

		// Token: 0x04001E37 RID: 7735
		private static readonly IntPtr NativeMethodInfoPtr_SetExecutionContext_Internal_Static_ExecutionContextSwitcher_ExecutionContext_Boolean_0;

		// Token: 0x04001E38 RID: 7736
		private static readonly IntPtr NativeMethodInfoPtr_CreateCopy_Public_ExecutionContext_0;

		// Token: 0x04001E39 RID: 7737
		private static readonly IntPtr NativeMethodInfoPtr_CreateMutableCopy_Internal_ExecutionContext_0;

		// Token: 0x04001E3A RID: 7738
		private static readonly IntPtr NativeMethodInfoPtr_IsFlowSuppressed_Public_Static_Boolean_0;

		// Token: 0x04001E3B RID: 7739
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Public_Static_ExecutionContext_0;

		// Token: 0x04001E3C RID: 7740
		private static readonly IntPtr NativeMethodInfoPtr_FastCapture_Internal_Static_ExecutionContext_0;

		// Token: 0x04001E3D RID: 7741
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Internal_Static_ExecutionContext_byref_StackCrawlMark_CaptureOptions_0;

		// Token: 0x04001E3E RID: 7742
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001E3F RID: 7743
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001E40 RID: 7744
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultFTContext_Internal_Boolean_Boolean_0;

		// Token: 0x02000287 RID: 647
		public enum Flags
		{
			// Token: 0x04001E42 RID: 7746
			None,
			// Token: 0x04001E43 RID: 7747
			IsNewCapture,
			// Token: 0x04001E44 RID: 7748
			IsFlowSuppressed,
			// Token: 0x04001E45 RID: 7749
			IsPreAllocatedDefault = 4
		}

		// Token: 0x02000288 RID: 648
		public sealed class Reader : ValueType
		{
			// Token: 0x06001F99 RID: 8089 RVA: 0x000B9974 File Offset: 0x000B7B74
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Reader(ExecutionContext ec)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ec);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr__ctor_Public_Void_ExecutionContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F9A RID: 8090 RVA: 0x000B99DC File Offset: 0x000B7BDC
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExecutionContext DangerousGetRawExecutionContext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_DangerousGetRawExecutionContext_Public_ExecutionContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr3) : null;
			}

			// Token: 0x170005F6 RID: 1526
			// (get) Token: 0x06001F9B RID: 8091 RVA: 0x000B9A38 File Offset: 0x000B7C38
			public unsafe bool IsNull
			{
				[CallerCount(10)]
				[CachedScanResults(RefRangeStart = 706239, RefRangeEnd = 706249, XrefRangeStart = 706239, XrefRangeEnd = 706249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001F9C RID: 8092 RVA: 0x000B9A90 File Offset: 0x000B7C90
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1291413, RefRangeEnd = 1291414, XrefRangeStart = 1291411, XrefRangeEnd = 1291413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsDefaultFTContext(bool ignoreSyncCtx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ignoreSyncCtx;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_IsDefaultFTContext_Public_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170005F7 RID: 1527
			// (get) Token: 0x06001F9D RID: 8093 RVA: 0x000B9AF8 File Offset: 0x000B7CF8
			public unsafe bool IsFlowSuppressed
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_get_IsFlowSuppressed_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170005F8 RID: 1528
			// (get) Token: 0x06001F9E RID: 8094 RVA: 0x000B9B50 File Offset: 0x000B7D50
			public unsafe SynchronizationContext SynchronizationContext
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1291414, RefRangeEnd = 1291415, XrefRangeStart = 1291414, XrefRangeEnd = 1291414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_get_SynchronizationContext_Public_get_SynchronizationContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
				}
			}

			// Token: 0x170005F9 RID: 1529
			// (get) Token: 0x06001F9F RID: 8095 RVA: 0x000B9BAC File Offset: 0x000B7DAC
			public unsafe SynchronizationContext SynchronizationContextNoFlow
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 1291415, RefRangeEnd = 1291417, XrefRangeStart = 1291415, XrefRangeEnd = 1291415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_get_SynchronizationContextNoFlow_Public_get_SynchronizationContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
				}
			}

			// Token: 0x170005FA RID: 1530
			// (get) Token: 0x06001FA0 RID: 8096 RVA: 0x000B9C08 File Offset: 0x000B7E08
			public unsafe LogicalCallContext.Reader LogicalCallContext
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 1291420, RefRangeEnd = 1291422, XrefRangeStart = 1291417, XrefRangeEnd = 1291420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_get_LogicalCallContext_Public_get_Reader_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new LogicalCallContext.Reader(intPtr);
				}
			}

			// Token: 0x06001FA1 RID: 8097 RVA: 0x000B9C58 File Offset: 0x000B7E58
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1291423, RefRangeEnd = 1291424, XrefRangeStart = 1291422, XrefRangeEnd = 1291423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool HasSameLocalValues(ExecutionContext other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExecutionContext.Reader.NativeMethodInfoPtr_HasSameLocalValues_Public_Boolean_ExecutionContext_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001FA2 RID: 8098 RVA: 0x000B9CC4 File Offset: 0x000B7EC4
			// Note: this type is marked as 'beforefieldinit'.
			static Reader()
			{
				Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExecutionContext>.NativeClassPtr, "Reader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr);
				ExecutionContext.Reader.NativeFieldInfoPtr_m_ec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, "m_ec");
				ExecutionContext.Reader.NativeMethodInfoPtr__ctor_Public_Void_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668063);
				ExecutionContext.Reader.NativeMethodInfoPtr_DangerousGetRawExecutionContext_Public_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668064);
				ExecutionContext.Reader.NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668065);
				ExecutionContext.Reader.NativeMethodInfoPtr_IsDefaultFTContext_Public_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668066);
				ExecutionContext.Reader.NativeMethodInfoPtr_get_IsFlowSuppressed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668067);
				ExecutionContext.Reader.NativeMethodInfoPtr_get_SynchronizationContext_Public_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668068);
				ExecutionContext.Reader.NativeMethodInfoPtr_get_SynchronizationContextNoFlow_Public_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668069);
				ExecutionContext.Reader.NativeMethodInfoPtr_get_LogicalCallContext_Public_get_Reader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668070);
				ExecutionContext.Reader.NativeMethodInfoPtr_HasSameLocalValues_Public_Boolean_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr, 100668071);
			}

			// Token: 0x06001FA3 RID: 8099 RVA: 0x00007B0B File Offset: 0x00005D0B
			public Reader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001FA4 RID: 8100 RVA: 0x000B9DB7 File Offset: 0x000B7FB7
			public Reader()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExecutionContext.Reader>.NativeClassPtr))
			{
			}

			// Token: 0x170005F5 RID: 1525
			// (get) Token: 0x06001FA5 RID: 8101 RVA: 0x000B9DCC File Offset: 0x000B7FCC
			// (set) Token: 0x06001FA6 RID: 8102 RVA: 0x000B9E00 File Offset: 0x000B8000
			public unsafe ExecutionContext m_ec
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.Reader.NativeFieldInfoPtr_m_ec);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExecutionContext.Reader.NativeFieldInfoPtr_m_ec), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E46 RID: 7750
			private static readonly IntPtr NativeFieldInfoPtr_m_ec;

			// Token: 0x04001E47 RID: 7751
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExecutionContext_0;

			// Token: 0x04001E48 RID: 7752
			private static readonly IntPtr NativeMethodInfoPtr_DangerousGetRawExecutionContext_Public_ExecutionContext_0;

			// Token: 0x04001E49 RID: 7753
			private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_get_Boolean_0;

			// Token: 0x04001E4A RID: 7754
			private static readonly IntPtr NativeMethodInfoPtr_IsDefaultFTContext_Public_Boolean_Boolean_0;

			// Token: 0x04001E4B RID: 7755
			private static readonly IntPtr NativeMethodInfoPtr_get_IsFlowSuppressed_Public_get_Boolean_0;

			// Token: 0x04001E4C RID: 7756
			private static readonly IntPtr NativeMethodInfoPtr_get_SynchronizationContext_Public_get_SynchronizationContext_0;

			// Token: 0x04001E4D RID: 7757
			private static readonly IntPtr NativeMethodInfoPtr_get_SynchronizationContextNoFlow_Public_get_SynchronizationContext_0;

			// Token: 0x04001E4E RID: 7758
			private static readonly IntPtr NativeMethodInfoPtr_get_LogicalCallContext_Public_get_Reader_0;

			// Token: 0x04001E4F RID: 7759
			private static readonly IntPtr NativeMethodInfoPtr_HasSameLocalValues_Public_Boolean_ExecutionContext_0;
		}

		// Token: 0x02000289 RID: 649
		[Flags]
		public enum CaptureOptions
		{
			// Token: 0x04001E51 RID: 7761
			None = 0,
			// Token: 0x04001E52 RID: 7762
			IgnoreSyncCtx = 1,
			// Token: 0x04001E53 RID: 7763
			OptimizeDefaultCase = 2
		}
	}
}
