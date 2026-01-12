using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000265 RID: 613
	public class CancellationTokenSource : Object
	{
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x000B12A4 File Offset: 0x000AF4A4
		public unsafe bool IsCancellationRequested
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1289908, RefRangeEnd = 1289920, XrefRangeStart = 1289907, XrefRangeEnd = 1289908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_get_IsCancellationRequested_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x000B12F4 File Offset: 0x000AF4F4
		public unsafe bool IsCancellationCompleted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289920, XrefRangeEnd = 1289921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_get_IsCancellationCompleted_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x000B1344 File Offset: 0x000AF544
		public unsafe bool IsDisposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_get_IsDisposed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x000B1394 File Offset: 0x000AF594
		// (set) Token: 0x06001DBA RID: 7610 RVA: 0x000B13E4 File Offset: 0x000AF5E4
		public unsafe int ThreadIDExecutingCallbacks
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289921, XrefRangeEnd = 1289922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_get_ThreadIDExecutingCallbacks_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289922, XrefRangeEnd = 1289923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_set_ThreadIDExecutingCallbacks_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x000B1438 File Offset: 0x000AF638
		public unsafe CancellationToken Token
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1289925, RefRangeEnd = 1289942, XrefRangeStart = 1289923, XrefRangeEnd = 1289925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_get_Token_Public_get_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new CancellationToken(intPtr);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x000B1484 File Offset: 0x000AF684
		public unsafe CancellationCallbackInfo ExecutingCallback
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 581617, RefRangeEnd = 581623, XrefRangeStart = 581617, XrefRangeEnd = 581623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_get_ExecutingCallback_Internal_get_CancellationCallbackInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CancellationCallbackInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x000B14DC File Offset: 0x000AF6DC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1289945, RefRangeEnd = 1289954, XrefRangeStart = 1289942, XrefRangeEnd = 1289945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x000B1528 File Offset: 0x000AF728
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1289959, RefRangeEnd = 1289971, XrefRangeStart = 1289954, XrefRangeEnd = 1289959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_Cancel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x000B156C File Offset: 0x000AF76C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289971, XrefRangeEnd = 1289976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cancel(bool throwOnFirstException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref throwOnFirstException;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_Cancel_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x000B15C0 File Offset: 0x000AF7C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289981, RefRangeEnd = 1289982, XrefRangeStart = 1289976, XrefRangeEnd = 1289981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelAfter(TimeSpan delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_CancelAfter_Public_Void_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x000B1614 File Offset: 0x000AF814
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1289999, RefRangeEnd = 1290003, XrefRangeStart = 1289982, XrefRangeEnd = 1289999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelAfter(int millisecondsDelay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsDelay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_CancelAfter_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x000B1668 File Offset: 0x000AF868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290003, XrefRangeEnd = 1290008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TimerCallbackLogic(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_TimerCallbackLogic_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x000B16B4 File Offset: 0x000AF8B4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1290012, RefRangeEnd = 1290019, XrefRangeStart = 1290008, XrefRangeEnd = 1290012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x000B16F8 File Offset: 0x000AF8F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290028, RefRangeEnd = 1290030, XrefRangeStart = 1290019, XrefRangeEnd = 1290028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CancellationTokenSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x000B1758 File Offset: 0x000AF958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290030, XrefRangeEnd = 1290031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x000B179C File Offset: 0x000AF99C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290038, RefRangeEnd = 1290040, XrefRangeStart = 1290031, XrefRangeEnd = 1290038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowObjectDisposedException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_ThrowObjectDisposedException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x000B17D0 File Offset: 0x000AF9D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290088, RefRangeEnd = 1290089, XrefRangeStart = 1290040, XrefRangeEnd = 1290088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationTokenRegistration InternalRegister(Action<Object> callback, Object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext executionContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stateForCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetSyncContext);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(executionContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_InternalRegister_Internal_CancellationTokenRegistration_Action_1_Object_Object_SynchronizationContext_ExecutionContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CancellationTokenRegistration(intPtr);
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x000B187C File Offset: 0x000AFA7C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1290099, RefRangeEnd = 1290104, XrefRangeStart = 1290089, XrefRangeEnd = 1290099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyCancellation(bool throwOnFirstException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref throwOnFirstException;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_NotifyCancellation_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x000B18D0 File Offset: 0x000AFAD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290160, RefRangeEnd = 1290161, XrefRangeStart = 1290104, XrefRangeEnd = 1290160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCallbackHandlers(bool throwOnFirstException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref throwOnFirstException;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_ExecuteCallbackHandlers_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x000B1924 File Offset: 0x000AFB24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290161, XrefRangeEnd = 1290165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancellationCallbackCoreWork_OnSyncContext(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_CancellationCallbackCoreWork_OnSyncContext_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x000B1980 File Offset: 0x000AFB80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290178, RefRangeEnd = 1290180, XrefRangeStart = 1290165, XrefRangeEnd = 1290178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancellationCallbackCoreWork(CancellationCallbackCoreWorkArguments args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_CancellationCallbackCoreWork_Private_Void_CancellationCallbackCoreWorkArguments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000B19E0 File Offset: 0x000AFBE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290202, RefRangeEnd = 1290204, XrefRangeStart = 1290180, XrefRangeEnd = 1290202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token1, CancellationToken token2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token2));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_CreateLinkedTokenSource_Public_Static_CancellationTokenSource_CancellationToken_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr3) : null;
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x000B1A60 File Offset: 0x000AFC60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1290212, RefRangeEnd = 1290215, XrefRangeStart = 1290204, XrefRangeEnd = 1290212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CancellationTokenSource CreateLinkedTokenSource(CancellationToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_CreateLinkedTokenSource_Internal_Static_CancellationTokenSource_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr3) : null;
			}
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x000B1AC4 File Offset: 0x000AFCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290215, XrefRangeEnd = 1290224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitForCallbackToComplete(CancellationCallbackInfo callbackInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callbackInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.NativeMethodInfoPtr_WaitForCallbackToComplete_Internal_Void_CancellationCallbackInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x000B1B20 File Offset: 0x000AFD20
		// Note: this type is marked as 'beforefieldinit'.
		static CancellationTokenSource()
		{
			Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "CancellationTokenSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr);
			CancellationTokenSource.NativeFieldInfoPtr_s_canceledSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "s_canceledSource");
			CancellationTokenSource.NativeFieldInfoPtr_s_neverCanceledSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "s_neverCanceledSource");
			CancellationTokenSource.NativeFieldInfoPtr_s_nLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "s_nLists");
			CancellationTokenSource.NativeFieldInfoPtr__kernelEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_kernelEvent");
			CancellationTokenSource.NativeFieldInfoPtr__registeredCallbacksLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_registeredCallbacksLists");
			CancellationTokenSource.NativeFieldInfoPtr_CannotBeCanceled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "CannotBeCanceled");
			CancellationTokenSource.NativeFieldInfoPtr_NotCanceledState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "NotCanceledState");
			CancellationTokenSource.NativeFieldInfoPtr_NotifyingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "NotifyingState");
			CancellationTokenSource.NativeFieldInfoPtr_NotifyingCompleteState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "NotifyingCompleteState");
			CancellationTokenSource.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_state");
			CancellationTokenSource.NativeFieldInfoPtr__threadIDExecutingCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_threadIDExecutingCallbacks");
			CancellationTokenSource.NativeFieldInfoPtr__disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_disposed");
			CancellationTokenSource.NativeFieldInfoPtr__executingCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_executingCallback");
			CancellationTokenSource.NativeFieldInfoPtr__timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "_timer");
			CancellationTokenSource.NativeFieldInfoPtr_s_timerCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "s_timerCallback");
			CancellationTokenSource.NativeMethodInfoPtr_get_IsCancellationRequested_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667876);
			CancellationTokenSource.NativeMethodInfoPtr_get_IsCancellationCompleted_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667877);
			CancellationTokenSource.NativeMethodInfoPtr_get_IsDisposed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667878);
			CancellationTokenSource.NativeMethodInfoPtr_get_ThreadIDExecutingCallbacks_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667879);
			CancellationTokenSource.NativeMethodInfoPtr_set_ThreadIDExecutingCallbacks_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667880);
			CancellationTokenSource.NativeMethodInfoPtr_get_Token_Public_get_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667881);
			CancellationTokenSource.NativeMethodInfoPtr_get_ExecutingCallback_Internal_get_CancellationCallbackInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667882);
			CancellationTokenSource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667883);
			CancellationTokenSource.NativeMethodInfoPtr_Cancel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667884);
			CancellationTokenSource.NativeMethodInfoPtr_Cancel_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667885);
			CancellationTokenSource.NativeMethodInfoPtr_CancelAfter_Public_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667886);
			CancellationTokenSource.NativeMethodInfoPtr_CancelAfter_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667887);
			CancellationTokenSource.NativeMethodInfoPtr_TimerCallbackLogic_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667888);
			CancellationTokenSource.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667889);
			CancellationTokenSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667890);
			CancellationTokenSource.NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667891);
			CancellationTokenSource.NativeMethodInfoPtr_ThrowObjectDisposedException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667892);
			CancellationTokenSource.NativeMethodInfoPtr_InternalRegister_Internal_CancellationTokenRegistration_Action_1_Object_Object_SynchronizationContext_ExecutionContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667893);
			CancellationTokenSource.NativeMethodInfoPtr_NotifyCancellation_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667894);
			CancellationTokenSource.NativeMethodInfoPtr_ExecuteCallbackHandlers_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667895);
			CancellationTokenSource.NativeMethodInfoPtr_CancellationCallbackCoreWork_OnSyncContext_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667896);
			CancellationTokenSource.NativeMethodInfoPtr_CancellationCallbackCoreWork_Private_Void_CancellationCallbackCoreWorkArguments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667897);
			CancellationTokenSource.NativeMethodInfoPtr_CreateLinkedTokenSource_Public_Static_CancellationTokenSource_CancellationToken_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667898);
			CancellationTokenSource.NativeMethodInfoPtr_CreateLinkedTokenSource_Internal_Static_CancellationTokenSource_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667899);
			CancellationTokenSource.NativeMethodInfoPtr_WaitForCallbackToComplete_Internal_Void_CancellationCallbackInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, 100667900);
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x0000215C File Offset: 0x0000035C
		public CancellationTokenSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x000B1E70 File Offset: 0x000B0070
		// (set) Token: 0x06001DD2 RID: 7634 RVA: 0x000B1E9B File Offset: 0x000B009B
		public unsafe static CancellationTokenSource s_canceledSource
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_s_canceledSource, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_s_canceledSource, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x000B1EB0 File Offset: 0x000B00B0
		// (set) Token: 0x06001DD4 RID: 7636 RVA: 0x000B1EDB File Offset: 0x000B00DB
		public unsafe static CancellationTokenSource s_neverCanceledSource
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_s_neverCanceledSource, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_s_neverCanceledSource, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x000B1EF0 File Offset: 0x000B00F0
		// (set) Token: 0x06001DD6 RID: 7638 RVA: 0x000B1F0E File Offset: 0x000B010E
		public unsafe static int s_nLists
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_s_nLists, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_s_nLists, (void*)(&value));
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000B1F20 File Offset: 0x000B0120
		// (set) Token: 0x06001DD8 RID: 7640 RVA: 0x000B1F54 File Offset: 0x000B0154
		public unsafe ManualResetEvent _kernelEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__kernelEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__kernelEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x000B1F7C File Offset: 0x000B017C
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x000B1FB0 File Offset: 0x000B01B0
		public unsafe Il2CppReferenceArray<SparselyPopulatedArray<CancellationCallbackInfo>> _registeredCallbacksLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__registeredCallbacksLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SparselyPopulatedArray<CancellationCallbackInfo>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__registeredCallbacksLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x000B1FD8 File Offset: 0x000B01D8
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x000B1FF6 File Offset: 0x000B01F6
		public unsafe static int CannotBeCanceled
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_CannotBeCanceled, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_CannotBeCanceled, (void*)(&value));
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x000B2008 File Offset: 0x000B0208
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x000B2026 File Offset: 0x000B0226
		public unsafe static int NotCanceledState
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_NotCanceledState, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_NotCanceledState, (void*)(&value));
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x000B2038 File Offset: 0x000B0238
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x000B2056 File Offset: 0x000B0256
		public unsafe static int NotifyingState
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_NotifyingState, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_NotifyingState, (void*)(&value));
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x000B2068 File Offset: 0x000B0268
		// (set) Token: 0x06001DE2 RID: 7650 RVA: 0x000B2086 File Offset: 0x000B0286
		public unsafe static int NotifyingCompleteState
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_NotifyingCompleteState, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_NotifyingCompleteState, (void*)(&value));
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001DE3 RID: 7651 RVA: 0x000B2098 File Offset: 0x000B0298
		// (set) Token: 0x06001DE4 RID: 7652 RVA: 0x000B20C0 File Offset: 0x000B02C0
		public unsafe int _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001DE5 RID: 7653 RVA: 0x000B20E4 File Offset: 0x000B02E4
		// (set) Token: 0x06001DE6 RID: 7654 RVA: 0x000B210C File Offset: 0x000B030C
		public unsafe int _threadIDExecutingCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__threadIDExecutingCallbacks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__threadIDExecutingCallbacks)) = value;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001DE7 RID: 7655 RVA: 0x000B2130 File Offset: 0x000B0330
		// (set) Token: 0x06001DE8 RID: 7656 RVA: 0x000B2158 File Offset: 0x000B0358
		public unsafe bool _disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__disposed)) = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001DE9 RID: 7657 RVA: 0x000B217C File Offset: 0x000B037C
		// (set) Token: 0x06001DEA RID: 7658 RVA: 0x000B21B0 File Offset: 0x000B03B0
		public unsafe CancellationCallbackInfo _executingCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__executingCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationCallbackInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__executingCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x000B21D8 File Offset: 0x000B03D8
		// (set) Token: 0x06001DEC RID: 7660 RVA: 0x000B220C File Offset: 0x000B040C
		public unsafe Timer _timer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__timer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Timer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.NativeFieldInfoPtr__timer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x000B2234 File Offset: 0x000B0434
		// (set) Token: 0x06001DEE RID: 7662 RVA: 0x000B225F File Offset: 0x000B045F
		public unsafe static TimerCallback s_timerCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.NativeFieldInfoPtr_s_timerCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.NativeFieldInfoPtr_s_timerCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D16 RID: 7446
		private static readonly IntPtr NativeFieldInfoPtr_s_canceledSource;

		// Token: 0x04001D17 RID: 7447
		private static readonly IntPtr NativeFieldInfoPtr_s_neverCanceledSource;

		// Token: 0x04001D18 RID: 7448
		private static readonly IntPtr NativeFieldInfoPtr_s_nLists;

		// Token: 0x04001D19 RID: 7449
		private static readonly IntPtr NativeFieldInfoPtr__kernelEvent;

		// Token: 0x04001D1A RID: 7450
		private static readonly IntPtr NativeFieldInfoPtr__registeredCallbacksLists;

		// Token: 0x04001D1B RID: 7451
		private static readonly IntPtr NativeFieldInfoPtr_CannotBeCanceled;

		// Token: 0x04001D1C RID: 7452
		private static readonly IntPtr NativeFieldInfoPtr_NotCanceledState;

		// Token: 0x04001D1D RID: 7453
		private static readonly IntPtr NativeFieldInfoPtr_NotifyingState;

		// Token: 0x04001D1E RID: 7454
		private static readonly IntPtr NativeFieldInfoPtr_NotifyingCompleteState;

		// Token: 0x04001D1F RID: 7455
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04001D20 RID: 7456
		private static readonly IntPtr NativeFieldInfoPtr__threadIDExecutingCallbacks;

		// Token: 0x04001D21 RID: 7457
		private static readonly IntPtr NativeFieldInfoPtr__disposed;

		// Token: 0x04001D22 RID: 7458
		private static readonly IntPtr NativeFieldInfoPtr__executingCallback;

		// Token: 0x04001D23 RID: 7459
		private static readonly IntPtr NativeFieldInfoPtr__timer;

		// Token: 0x04001D24 RID: 7460
		private static readonly IntPtr NativeFieldInfoPtr_s_timerCallback;

		// Token: 0x04001D25 RID: 7461
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCancellationRequested_Public_get_Boolean_0;

		// Token: 0x04001D26 RID: 7462
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCancellationCompleted_Internal_get_Boolean_0;

		// Token: 0x04001D27 RID: 7463
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDisposed_Internal_get_Boolean_0;

		// Token: 0x04001D28 RID: 7464
		private static readonly IntPtr NativeMethodInfoPtr_get_ThreadIDExecutingCallbacks_Internal_get_Int32_0;

		// Token: 0x04001D29 RID: 7465
		private static readonly IntPtr NativeMethodInfoPtr_set_ThreadIDExecutingCallbacks_Internal_set_Void_Int32_0;

		// Token: 0x04001D2A RID: 7466
		private static readonly IntPtr NativeMethodInfoPtr_get_Token_Public_get_CancellationToken_0;

		// Token: 0x04001D2B RID: 7467
		private static readonly IntPtr NativeMethodInfoPtr_get_ExecutingCallback_Internal_get_CancellationCallbackInfo_0;

		// Token: 0x04001D2C RID: 7468
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001D2D RID: 7469
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Public_Void_0;

		// Token: 0x04001D2E RID: 7470
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Public_Void_Boolean_0;

		// Token: 0x04001D2F RID: 7471
		private static readonly IntPtr NativeMethodInfoPtr_CancelAfter_Public_Void_TimeSpan_0;

		// Token: 0x04001D30 RID: 7472
		private static readonly IntPtr NativeMethodInfoPtr_CancelAfter_Public_Void_Int32_0;

		// Token: 0x04001D31 RID: 7473
		private static readonly IntPtr NativeMethodInfoPtr_TimerCallbackLogic_Private_Static_Void_Object_0;

		// Token: 0x04001D32 RID: 7474
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001D33 RID: 7475
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001D34 RID: 7476
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfDisposed_Internal_Void_0;

		// Token: 0x04001D35 RID: 7477
		private static readonly IntPtr NativeMethodInfoPtr_ThrowObjectDisposedException_Private_Static_Void_0;

		// Token: 0x04001D36 RID: 7478
		private static readonly IntPtr NativeMethodInfoPtr_InternalRegister_Internal_CancellationTokenRegistration_Action_1_Object_Object_SynchronizationContext_ExecutionContext_0;

		// Token: 0x04001D37 RID: 7479
		private static readonly IntPtr NativeMethodInfoPtr_NotifyCancellation_Private_Void_Boolean_0;

		// Token: 0x04001D38 RID: 7480
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCallbackHandlers_Private_Void_Boolean_0;

		// Token: 0x04001D39 RID: 7481
		private static readonly IntPtr NativeMethodInfoPtr_CancellationCallbackCoreWork_OnSyncContext_Private_Void_Object_0;

		// Token: 0x04001D3A RID: 7482
		private static readonly IntPtr NativeMethodInfoPtr_CancellationCallbackCoreWork_Private_Void_CancellationCallbackCoreWorkArguments_0;

		// Token: 0x04001D3B RID: 7483
		private static readonly IntPtr NativeMethodInfoPtr_CreateLinkedTokenSource_Public_Static_CancellationTokenSource_CancellationToken_CancellationToken_0;

		// Token: 0x04001D3C RID: 7484
		private static readonly IntPtr NativeMethodInfoPtr_CreateLinkedTokenSource_Internal_Static_CancellationTokenSource_CancellationToken_0;

		// Token: 0x04001D3D RID: 7485
		private static readonly IntPtr NativeMethodInfoPtr_WaitForCallbackToComplete_Internal_Void_CancellationCallbackInfo_0;

		// Token: 0x02000266 RID: 614
		public sealed class Linked1CancellationTokenSource : CancellationTokenSource
		{
			// Token: 0x06001DEF RID: 7663 RVA: 0x000B2274 File Offset: 0x000B0474
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1289840, RefRangeEnd = 1289842, XrefRangeStart = 1289822, XrefRangeEnd = 1289840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Linked1CancellationTokenSource(CancellationToken token1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationTokenSource.Linked1CancellationTokenSource>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token1));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.Linked1CancellationTokenSource.NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001DF0 RID: 7664 RVA: 0x000B22DC File Offset: 0x000B04DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289842, XrefRangeEnd = 1289844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.Linked1CancellationTokenSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001DF1 RID: 7665 RVA: 0x000B2330 File Offset: 0x000B0530
			// Note: this type is marked as 'beforefieldinit'.
			static Linked1CancellationTokenSource()
			{
				Il2CppClassPointerStore<CancellationTokenSource.Linked1CancellationTokenSource>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "Linked1CancellationTokenSource");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationTokenSource.Linked1CancellationTokenSource>.NativeClassPtr);
				CancellationTokenSource.Linked1CancellationTokenSource.NativeFieldInfoPtr__reg1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource.Linked1CancellationTokenSource>.NativeClassPtr, "_reg1");
				CancellationTokenSource.Linked1CancellationTokenSource.NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource.Linked1CancellationTokenSource>.NativeClassPtr, 100667902);
				CancellationTokenSource.Linked1CancellationTokenSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource.Linked1CancellationTokenSource>.NativeClassPtr, 100667903);
			}

			// Token: 0x06001DF2 RID: 7666 RVA: 0x000B2397 File Offset: 0x000B0597
			public Linked1CancellationTokenSource(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700057F RID: 1407
			// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x000B23A0 File Offset: 0x000B05A0
			// (set) Token: 0x06001DF4 RID: 7668 RVA: 0x000B23D2 File Offset: 0x000B05D2
			public CancellationTokenRegistration _reg1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.Linked1CancellationTokenSource.NativeFieldInfoPtr__reg1);
					return new CancellationTokenRegistration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.Linked1CancellationTokenSource.NativeFieldInfoPtr__reg1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001D3E RID: 7486
			private static readonly IntPtr NativeFieldInfoPtr__reg1;

			// Token: 0x04001D3F RID: 7487
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_0;

			// Token: 0x04001D40 RID: 7488
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
		}

		// Token: 0x02000267 RID: 615
		public sealed class Linked2CancellationTokenSource : CancellationTokenSource
		{
			// Token: 0x06001DF5 RID: 7669 RVA: 0x000B2408 File Offset: 0x000B0608
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289844, XrefRangeEnd = 1289883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Linked2CancellationTokenSource(CancellationToken token1, CancellationToken token2)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token1));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token2));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.Linked2CancellationTokenSource.NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001DF6 RID: 7670 RVA: 0x000B248C File Offset: 0x000B068C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289883, XrefRangeEnd = 1289886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.Linked2CancellationTokenSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001DF7 RID: 7671 RVA: 0x000B24E0 File Offset: 0x000B06E0
			// Note: this type is marked as 'beforefieldinit'.
			static Linked2CancellationTokenSource()
			{
				Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "Linked2CancellationTokenSource");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr);
				CancellationTokenSource.Linked2CancellationTokenSource.NativeFieldInfoPtr__reg1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr, "_reg1");
				CancellationTokenSource.Linked2CancellationTokenSource.NativeFieldInfoPtr__reg2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr, "_reg2");
				CancellationTokenSource.Linked2CancellationTokenSource.NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr, 100667904);
				CancellationTokenSource.Linked2CancellationTokenSource.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource.Linked2CancellationTokenSource>.NativeClassPtr, 100667905);
			}

			// Token: 0x06001DF8 RID: 7672 RVA: 0x000B2397 File Offset: 0x000B0597
			public Linked2CancellationTokenSource(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000580 RID: 1408
			// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x000B255C File Offset: 0x000B075C
			// (set) Token: 0x06001DFA RID: 7674 RVA: 0x000B258E File Offset: 0x000B078E
			public CancellationTokenRegistration _reg1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.Linked2CancellationTokenSource.NativeFieldInfoPtr__reg1);
					return new CancellationTokenRegistration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.Linked2CancellationTokenSource.NativeFieldInfoPtr__reg1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000581 RID: 1409
			// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000B25C4 File Offset: 0x000B07C4
			// (set) Token: 0x06001DFC RID: 7676 RVA: 0x000B25F6 File Offset: 0x000B07F6
			public CancellationTokenRegistration _reg2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.Linked2CancellationTokenSource.NativeFieldInfoPtr__reg2);
					return new CancellationTokenRegistration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationTokenSource.Linked2CancellationTokenSource.NativeFieldInfoPtr__reg2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001D41 RID: 7489
			private static readonly IntPtr NativeFieldInfoPtr__reg1;

			// Token: 0x04001D42 RID: 7490
			private static readonly IntPtr NativeFieldInfoPtr__reg2;

			// Token: 0x04001D43 RID: 7491
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CancellationToken_CancellationToken_0;

			// Token: 0x04001D44 RID: 7492
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
		}

		// Token: 0x02000268 RID: 616
		public sealed class LinkedNCancellationTokenSource : CancellationTokenSource
		{
			// Token: 0x06001DFD RID: 7677 RVA: 0x000B262A File Offset: 0x000B082A
			// Note: this type is marked as 'beforefieldinit'.
			static LinkedNCancellationTokenSource()
			{
				Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CancellationTokenSource>.NativeClassPtr, "LinkedNCancellationTokenSource");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource>.NativeClassPtr);
				CancellationTokenSource.LinkedNCancellationTokenSource.NativeFieldInfoPtr_s_linkedTokenCancelDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource>.NativeClassPtr, "s_linkedTokenCancelDelegate");
			}

			// Token: 0x06001DFE RID: 7678 RVA: 0x000B2397 File Offset: 0x000B0597
			public LinkedNCancellationTokenSource(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000582 RID: 1410
			// (get) Token: 0x06001DFF RID: 7679 RVA: 0x000B2660 File Offset: 0x000B0860
			// (set) Token: 0x06001E00 RID: 7680 RVA: 0x000B268B File Offset: 0x000B088B
			public unsafe static Action<Object> s_linkedTokenCancelDelegate
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.LinkedNCancellationTokenSource.NativeFieldInfoPtr_s_linkedTokenCancelDelegate, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.LinkedNCancellationTokenSource.NativeFieldInfoPtr_s_linkedTokenCancelDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001D45 RID: 7493
			private static readonly IntPtr NativeFieldInfoPtr_s_linkedTokenCancelDelegate;

			// Token: 0x02000269 RID: 617
			[ObfuscatedName("System.Threading.CancellationTokenSource/LinkedNCancellationTokenSource/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
			{
				// Token: 0x06001E01 RID: 7681 RVA: 0x000B26A0 File Offset: 0x000B08A0
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001E02 RID: 7682 RVA: 0x000B26EC File Offset: 0x000B08EC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289886, XrefRangeEnd = 1289907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __cctor_b__4_0(Object s)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x06001E03 RID: 7683 RVA: 0x000B2748 File Offset: 0x000B0948
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObUnique()
				{
					Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
					CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
					CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100667908);
					CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100667909);
				}

				// Token: 0x06001E04 RID: 7684 RVA: 0x0000215C File Offset: 0x0000035C
				public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000583 RID: 1411
				// (get) Token: 0x06001E05 RID: 7685 RVA: 0x000B27B0 File Offset: 0x000B09B0
				// (set) Token: 0x06001E06 RID: 7686 RVA: 0x000B27DB File Offset: 0x000B09DB
				public unsafe static CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(CancellationTokenSource.LinkedNCancellationTokenSource.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04001D46 RID: 7494
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04001D47 RID: 7495
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04001D48 RID: 7496
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0;
			}
		}
	}
}
