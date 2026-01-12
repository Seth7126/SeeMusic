using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Buffers;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO.Pipes
{
	// Token: 0x0200036E RID: 878
	public class PipeCompletionSource<TResult> : TaskCompletionSource<TResult>
	{
		// Token: 0x06001D0F RID: 7439 RVA: 0x000A306C File Offset: 0x000A126C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 876812, RefRangeEnd = 876815, XrefRangeStart = 876793, XrefRangeEnd = 876812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PipeCompletionSource(ThreadPoolBoundHandle handle, ReadOnlyMemory<byte> bufferToPin)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bufferToPin);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.NativeMethodInfoPtr__ctor_Protected_Void_ThreadPoolBoundHandle_ReadOnlyMemory_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x000A30E8 File Offset: 0x000A12E8
		public unsafe NativeOverlapped* Overlapped
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.NativeMethodInfoPtr_get_Overlapped_Internal_get_ptr_NativeOverlapped_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeOverlapped*>(intPtr3) : null;
			}
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x000A3140 File Offset: 0x000A1340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 876839, RefRangeEnd = 876840, XrefRangeStart = 876815, XrefRangeEnd = 876839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterForCancellation(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.NativeMethodInfoPtr_RegisterForCancellation_Internal_Void_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x000A31A0 File Offset: 0x000A13A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876844, RefRangeEnd = 876846, XrefRangeStart = 876840, XrefRangeEnd = 876844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.NativeMethodInfoPtr_ReleaseResources_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x000A31E4 File Offset: 0x000A13E4
		[CallerCount(0)]
		public unsafe virtual void SetCompletedSynchronously()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PipeCompletionSource<TResult>.NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x000A3234 File Offset: 0x000A1434
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 876849, RefRangeEnd = 876851, XrefRangeStart = 876846, XrefRangeEnd = 876849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AsyncCallback(uint errorCode, uint numBytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PipeCompletionSource<TResult>.NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_New_Void_UInt32_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x000A32A8 File Offset: 0x000A14A8
		[CallerCount(0)]
		public unsafe virtual void HandleError(int errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PipeCompletionSource<TResult>.NativeMethodInfoPtr_HandleError_Protected_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x000A3308 File Offset: 0x000A1508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876851, XrefRangeEnd = 876856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.NativeMethodInfoPtr_Cancel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x000A334C File Offset: 0x000A154C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876856, XrefRangeEnd = 876881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleUnexpectedCancellation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PipeCompletionSource<TResult>.NativeMethodInfoPtr_HandleUnexpectedCancellation_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x000A339C File Offset: 0x000A159C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876881, XrefRangeEnd = 876883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteCallback(int resultState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref resultState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.NativeMethodInfoPtr_CompleteCallback_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x000A33F0 File Offset: 0x000A15F0
		// Note: this type is marked as 'beforefieldinit'.
		static PipeCompletionSource()
		{
			Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.IO.Pipes", "PipeCompletionSource`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr);
			PipeCompletionSource<TResult>.NativeFieldInfoPtr__threadPoolBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "_threadPoolBinding");
			PipeCompletionSource<TResult>.NativeFieldInfoPtr__cancellationRegistration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "_cancellationRegistration");
			PipeCompletionSource<TResult>.NativeFieldInfoPtr__errorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "_errorCode");
			PipeCompletionSource<TResult>.NativeFieldInfoPtr__overlapped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "_overlapped");
			PipeCompletionSource<TResult>.NativeFieldInfoPtr__pinnedMemory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "_pinnedMemory");
			PipeCompletionSource<TResult>.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "_state");
			PipeCompletionSource<TResult>.NativeMethodInfoPtr__ctor_Protected_Void_ThreadPoolBoundHandle_ReadOnlyMemory_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666902);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_get_Overlapped_Internal_get_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666903);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_RegisterForCancellation_Internal_Void_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666904);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_ReleaseResources_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666905);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666906);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_New_Void_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666907);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_HandleError_Protected_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666908);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_Cancel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666909);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_HandleUnexpectedCancellation_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666910);
			PipeCompletionSource<TResult>.NativeMethodInfoPtr_CompleteCallback_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, 100666911);
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x000A359B File Offset: 0x000A179B
		public PipeCompletionSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001D1B RID: 7451 RVA: 0x000A35A4 File Offset: 0x000A17A4
		// (set) Token: 0x06001D1C RID: 7452 RVA: 0x000A35D8 File Offset: 0x000A17D8
		public unsafe ThreadPoolBoundHandle _threadPoolBinding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__threadPoolBinding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadPoolBoundHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__threadPoolBinding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x000A3600 File Offset: 0x000A1800
		// (set) Token: 0x06001D1E RID: 7454 RVA: 0x000A3632 File Offset: 0x000A1832
		public CancellationTokenRegistration _cancellationRegistration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__cancellationRegistration);
				return new CancellationTokenRegistration(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__cancellationRegistration), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationTokenRegistration>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x000A3668 File Offset: 0x000A1868
		// (set) Token: 0x06001D20 RID: 7456 RVA: 0x000A3690 File Offset: 0x000A1890
		public unsafe int _errorCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__errorCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__errorCode)) = value;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000A36B4 File Offset: 0x000A18B4
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x000A36E8 File Offset: 0x000A18E8
		public unsafe NativeOverlapped* _overlapped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__overlapped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeOverlapped*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__overlapped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x000A3710 File Offset: 0x000A1910
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x000A3742 File Offset: 0x000A1942
		public MemoryHandle _pinnedMemory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__pinnedMemory);
				return new MemoryHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__pinnedMemory), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x000A3778 File Offset: 0x000A1978
		// (set) Token: 0x06001D26 RID: 7462 RVA: 0x000A37A0 File Offset: 0x000A19A0
		public unsafe int _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PipeCompletionSource<TResult>.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x040013B3 RID: 5043
		private static readonly IntPtr NativeFieldInfoPtr__threadPoolBinding;

		// Token: 0x040013B4 RID: 5044
		private static readonly IntPtr NativeFieldInfoPtr__cancellationRegistration;

		// Token: 0x040013B5 RID: 5045
		private static readonly IntPtr NativeFieldInfoPtr__errorCode;

		// Token: 0x040013B6 RID: 5046
		private static readonly IntPtr NativeFieldInfoPtr__overlapped;

		// Token: 0x040013B7 RID: 5047
		private static readonly IntPtr NativeFieldInfoPtr__pinnedMemory;

		// Token: 0x040013B8 RID: 5048
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x040013B9 RID: 5049
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ThreadPoolBoundHandle_ReadOnlyMemory_1_Byte_0;

		// Token: 0x040013BA RID: 5050
		private static readonly IntPtr NativeMethodInfoPtr_get_Overlapped_Internal_get_ptr_NativeOverlapped_0;

		// Token: 0x040013BB RID: 5051
		private static readonly IntPtr NativeMethodInfoPtr_RegisterForCancellation_Internal_Void_CancellationToken_0;

		// Token: 0x040013BC RID: 5052
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseResources_Internal_Void_0;

		// Token: 0x040013BD RID: 5053
		private static readonly IntPtr NativeMethodInfoPtr_SetCompletedSynchronously_Internal_Abstract_Virtual_New_Void_0;

		// Token: 0x040013BE RID: 5054
		private static readonly IntPtr NativeMethodInfoPtr_AsyncCallback_Protected_Virtual_New_Void_UInt32_UInt32_0;

		// Token: 0x040013BF RID: 5055
		private static readonly IntPtr NativeMethodInfoPtr_HandleError_Protected_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x040013C0 RID: 5056
		private static readonly IntPtr NativeMethodInfoPtr_Cancel_Private_Void_0;

		// Token: 0x040013C1 RID: 5057
		private static readonly IntPtr NativeMethodInfoPtr_HandleUnexpectedCancellation_Protected_Virtual_New_Void_0;

		// Token: 0x040013C2 RID: 5058
		private static readonly IntPtr NativeMethodInfoPtr_CompleteCallback_Private_Void_Int32_0;

		// Token: 0x0200036F RID: 879
		[ObfuscatedName("System.IO.Pipes.PipeCompletionSource`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique : Object
		{
			// Token: 0x06001D27 RID: 7463 RVA: 0x000A37C4 File Offset: 0x000A19C4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D28 RID: 7464 RVA: 0x000A3810 File Offset: 0x000A1A10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876779, XrefRangeEnd = 876788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__11_0(uint errorCode, uint numBytes, NativeOverlapped* pOverlapped)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref errorCode;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBytes;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOverlapped);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeMethodInfoPtr___ctor_b__11_0_Internal_Void_UInt32_UInt32_ptr_NativeOverlapped_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D29 RID: 7465 RVA: 0x000A3890 File Offset: 0x000A1A90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 876788, XrefRangeEnd = 876793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RegisterForCancellation_b__14_0(Object thisRef)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(thisRef);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeMethodInfoPtr__RegisterForCancellation_b__14_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001D2A RID: 7466 RVA: 0x000A38EC File Offset: 0x000A1AEC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique()
			{
				Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PipeCompletionSource<TResult>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr);
				PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr, "<>9");
				PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr, "<>9__11_0");
				PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr, "<>9__14_0");
				PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr, 100666913);
				PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeMethodInfoPtr___ctor_b__11_0_Internal_Void_UInt32_UInt32_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr, 100666914);
				PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeMethodInfoPtr__RegisterForCancellation_b__14_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>.NativeClassPtr, 100666915);
			}

			// Token: 0x06001D2B RID: 7467 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000750 RID: 1872
			// (get) Token: 0x06001D2C RID: 7468 RVA: 0x000A39CC File Offset: 0x000A1BCC
			// (set) Token: 0x06001D2D RID: 7469 RVA: 0x000A39F7 File Offset: 0x000A1BF7
			public unsafe static PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000751 RID: 1873
			// (get) Token: 0x06001D2E RID: 7470 RVA: 0x000A3A0C File Offset: 0x000A1C0C
			// (set) Token: 0x06001D2F RID: 7471 RVA: 0x000A3A37 File Offset: 0x000A1C37
			public unsafe static IOCompletionCallback __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOCompletionCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000752 RID: 1874
			// (get) Token: 0x06001D30 RID: 7472 RVA: 0x000A3A4C File Offset: 0x000A1C4C
			// (set) Token: 0x06001D31 RID: 7473 RVA: 0x000A3A77 File Offset: 0x000A1C77
			public unsafe static Action<Object> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PipeCompletionSource<TResult>.ObjectCompilerGeneratedNPrivateSealed1TRIOAcOb1Unique.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040013C3 RID: 5059
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040013C4 RID: 5060
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x040013C5 RID: 5061
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x040013C6 RID: 5062
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040013C7 RID: 5063
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__11_0_Internal_Void_UInt32_UInt32_ptr_NativeOverlapped_0;

			// Token: 0x040013C8 RID: 5064
			private static readonly IntPtr NativeMethodInfoPtr__RegisterForCancellation_b__14_0_Internal_Void_Object_0;
		}
	}
}
