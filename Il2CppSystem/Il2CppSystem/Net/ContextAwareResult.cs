using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Net
{
	// Token: 0x02000168 RID: 360
	public class ContextAwareResult : LazyAsyncResult
	{
		// Token: 0x060014DC RID: 5340 RVA: 0x0006C12C File Offset: 0x0006A32C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SafeCaptureIdentity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_SafeCaptureIdentity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0006C170 File Offset: 0x0006A370
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanupInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_CleanupInternal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x0006C1B4 File Offset: 0x0006A3B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588268, RefRangeEnd = 588269, XrefRangeStart = 588267, XrefRangeEnd = 588268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextAwareResult(Object myObject, Object myState, AsyncCallback myCallBack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(myObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myState);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myCallBack);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_AsyncCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x0006C248 File Offset: 0x0006A448
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 588270, RefRangeEnd = 588272, XrefRangeStart = 588269, XrefRangeEnd = 588270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextAwareResult(bool captureIdentity, bool forceCaptureContext, Object myObject, Object myState, AsyncCallback myCallBack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref captureIdentity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceCaptureContext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myObject);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myState);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myCallBack);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Object_Object_AsyncCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x0006C300 File Offset: 0x0006A500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588272, XrefRangeEnd = 588273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextAwareResult(bool captureIdentity, bool forceCaptureContext, bool threadSafeContextCopy, Object myObject, Object myState, AsyncCallback myCallBack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref captureIdentity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceCaptureContext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadSafeContextCopy;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myObject);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myState);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(myCallBack);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Boolean_Object_Object_AsyncCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x0006C3CC File Offset: 0x0006A5CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588287, RefRangeEnd = 588290, XrefRangeStart = 588273, XrefRangeEnd = 588287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object StartPostingAsyncOp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_StartPostingAsyncOp_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0006C424 File Offset: 0x0006A624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588290, XrefRangeEnd = 588305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object StartPostingAsyncOp(bool lockCapture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lockCapture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_StartPostingAsyncOp_Internal_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x0006C48C File Offset: 0x0006A68C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 588306, RefRangeEnd = 588309, XrefRangeStart = 588305, XrefRangeEnd = 588306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FinishPostingAsyncOp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_FinishPostingAsyncOp_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x0006C4DC File Offset: 0x0006A6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588309, XrefRangeEnd = 588323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextAwareResult.NativeMethodInfoPtr_Cleanup_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x0006C52C File Offset: 0x0006A72C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588370, RefRangeEnd = 588371, XrefRangeStart = 588323, XrefRangeEnd = 588370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CaptureOrComplete(ref ExecutionContext cachedContext, bool returnContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(cachedContext);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref returnContext;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_CaptureOrComplete_Private_Boolean_byref_ExecutionContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			cachedContext = ((intPtr4 == 0) ? null : new ExecutionContext(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060014E6 RID: 5350 RVA: 0x0006C5C8 File Offset: 0x0006A7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588371, XrefRangeEnd = 588424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Complete(IntPtr userToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userToken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextAwareResult.NativeMethodInfoPtr_Complete_Protected_Virtual_Void_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x0006C628 File Offset: 0x0006A828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588424, XrefRangeEnd = 588443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.NativeMethodInfoPtr_CompleteCallback_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x0006C66C File Offset: 0x0006A86C
		// Note: this type is marked as 'beforefieldinit'.
		static ContextAwareResult()
		{
			Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ContextAwareResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr);
			ContextAwareResult.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, "_context");
			ContextAwareResult.NativeFieldInfoPtr__lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, "_lock");
			ContextAwareResult.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, "_flags");
			ContextAwareResult.NativeMethodInfoPtr_SafeCaptureIdentity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666021);
			ContextAwareResult.NativeMethodInfoPtr_CleanupInternal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666022);
			ContextAwareResult.NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_AsyncCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666023);
			ContextAwareResult.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Object_Object_AsyncCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666024);
			ContextAwareResult.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Boolean_Object_Object_AsyncCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666025);
			ContextAwareResult.NativeMethodInfoPtr_StartPostingAsyncOp_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666026);
			ContextAwareResult.NativeMethodInfoPtr_StartPostingAsyncOp_Internal_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666027);
			ContextAwareResult.NativeMethodInfoPtr_FinishPostingAsyncOp_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666028);
			ContextAwareResult.NativeMethodInfoPtr_Cleanup_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666029);
			ContextAwareResult.NativeMethodInfoPtr_CaptureOrComplete_Private_Boolean_byref_ExecutionContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666030);
			ContextAwareResult.NativeMethodInfoPtr_Complete_Protected_Virtual_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666031);
			ContextAwareResult.NativeMethodInfoPtr_CompleteCallback_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, 100666032);
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x0006C7C8 File Offset: 0x0006A9C8
		public ContextAwareResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x0006C7D4 File Offset: 0x0006A9D4
		// (set) Token: 0x060014EB RID: 5355 RVA: 0x0006C808 File Offset: 0x0006AA08
		public unsafe ExecutionContext _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextAwareResult.NativeFieldInfoPtr__context);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextAwareResult.NativeFieldInfoPtr__context), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0006C830 File Offset: 0x0006AA30
		// (set) Token: 0x060014ED RID: 5357 RVA: 0x0006C864 File Offset: 0x0006AA64
		public unsafe Object _lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextAwareResult.NativeFieldInfoPtr__lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextAwareResult.NativeFieldInfoPtr__lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x0006C88C File Offset: 0x0006AA8C
		// (set) Token: 0x060014EF RID: 5359 RVA: 0x0006C8B4 File Offset: 0x0006AAB4
		public unsafe ContextAwareResult.StateFlags _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextAwareResult.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextAwareResult.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x040010F6 RID: 4342
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x040010F7 RID: 4343
		private static readonly IntPtr NativeFieldInfoPtr__lock;

		// Token: 0x040010F8 RID: 4344
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x040010F9 RID: 4345
		private static readonly IntPtr NativeMethodInfoPtr_SafeCaptureIdentity_Private_Void_0;

		// Token: 0x040010FA RID: 4346
		private static readonly IntPtr NativeMethodInfoPtr_CleanupInternal_Private_Void_0;

		// Token: 0x040010FB RID: 4347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_Object_AsyncCallback_0;

		// Token: 0x040010FC RID: 4348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Object_Object_AsyncCallback_0;

		// Token: 0x040010FD RID: 4349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_Boolean_Boolean_Object_Object_AsyncCallback_0;

		// Token: 0x040010FE RID: 4350
		private static readonly IntPtr NativeMethodInfoPtr_StartPostingAsyncOp_Internal_Object_0;

		// Token: 0x040010FF RID: 4351
		private static readonly IntPtr NativeMethodInfoPtr_StartPostingAsyncOp_Internal_Object_Boolean_0;

		// Token: 0x04001100 RID: 4352
		private static readonly IntPtr NativeMethodInfoPtr_FinishPostingAsyncOp_Internal_Boolean_0;

		// Token: 0x04001101 RID: 4353
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Protected_Virtual_Void_0;

		// Token: 0x04001102 RID: 4354
		private static readonly IntPtr NativeMethodInfoPtr_CaptureOrComplete_Private_Boolean_byref_ExecutionContext_Boolean_0;

		// Token: 0x04001103 RID: 4355
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Protected_Virtual_Void_IntPtr_0;

		// Token: 0x04001104 RID: 4356
		private static readonly IntPtr NativeMethodInfoPtr_CompleteCallback_Private_Void_0;

		// Token: 0x02000169 RID: 361
		[Flags]
		public enum StateFlags : byte
		{
			// Token: 0x04001106 RID: 4358
			None = 0,
			// Token: 0x04001107 RID: 4359
			CaptureIdentity = 1,
			// Token: 0x04001108 RID: 4360
			CaptureContext = 2,
			// Token: 0x04001109 RID: 4361
			ThreadSafeContextCopy = 4,
			// Token: 0x0400110A RID: 4362
			PostBlockStarted = 8,
			// Token: 0x0400110B RID: 4363
			PostBlockFinished = 16
		}

		// Token: 0x0200016A RID: 362
		[ObfuscatedName("System.Net.ContextAwareResult/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCoUnique : Object
		{
			// Token: 0x060014F0 RID: 5360 RVA: 0x0006C8D8 File Offset: 0x0006AAD8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014F1 RID: 5361 RVA: 0x0006C924 File Offset: 0x0006AB24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 588237, XrefRangeEnd = 588267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Complete_b__17_0(Object s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeMethodInfoPtr__Complete_b__17_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014F2 RID: 5362 RVA: 0x0006C980 File Offset: 0x0006AB80
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCoUnique()
			{
				Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextAwareResult>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr);
				ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr, "<>9");
				ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr, "<>9__17_0");
				ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr, 100666034);
				ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeMethodInfoPtr__Complete_b__17_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>.NativeClassPtr, 100666035);
			}

			// Token: 0x060014F3 RID: 5363 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedObCoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700061C RID: 1564
			// (get) Token: 0x060014F4 RID: 5364 RVA: 0x0006C9FC File Offset: 0x0006ABFC
			// (set) Token: 0x060014F5 RID: 5365 RVA: 0x0006CA27 File Offset: 0x0006AC27
			public unsafe static ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700061D RID: 1565
			// (get) Token: 0x060014F6 RID: 5366 RVA: 0x0006CA3C File Offset: 0x0006AC3C
			// (set) Token: 0x060014F7 RID: 5367 RVA: 0x0006CA67 File Offset: 0x0006AC67
			public unsafe static ContextCallback __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextAwareResult.ObjectCompilerGeneratedNPrivateSealedObCoUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400110C RID: 4364
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400110D RID: 4365
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x0400110E RID: 4366
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400110F RID: 4367
			private static readonly IntPtr NativeMethodInfoPtr__Complete_b__17_0_Internal_Void_Object_0;
		}
	}
}
