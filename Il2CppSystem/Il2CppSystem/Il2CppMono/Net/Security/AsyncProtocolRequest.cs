using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppMono.Net.Security
{
	// Token: 0x02000047 RID: 71
	public class AsyncProtocolRequest : Object
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000A8FC File Offset: 0x00008AFC
		public unsafe MobileAuthenticatedStream Parent
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_get_Parent_Public_get_MobileAuthenticatedStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr3) : null;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000A954 File Offset: 0x00008B54
		public unsafe bool RunSynchronously
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_get_RunSynchronously_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		public unsafe string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561327, XrefRangeEnd = 561329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000A9F0 File Offset: 0x00008BF0
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000AA40 File Offset: 0x00008C40
		public unsafe int UserResult
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_get_UserResult_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_set_UserResult_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000AA94 File Offset: 0x00008C94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 561336, RefRangeEnd = 561339, XrefRangeStart = 561329, XrefRangeEnd = 561336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncProtocolRequest(MobileAuthenticatedStream parent, bool sync)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr__ctor_Public_Void_MobileAuthenticatedStream_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000AB0C File Offset: 0x00008D0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 561343, RefRangeEnd = 561345, XrefRangeStart = 561339, XrefRangeEnd = 561343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RequestRead(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_RequestRead_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000AB60 File Offset: 0x00008D60
		[CallerCount(0)]
		public unsafe void RequestWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_RequestWrite_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000ABA4 File Offset: 0x00008DA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 561360, RefRangeEnd = 561362, XrefRangeStart = 561345, XrefRangeEnd = 561360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_StartOperation_Internal_Task_1_AsyncProtocolResult_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<AsyncProtocolResult>>(intPtr3) : null;
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000AC18 File Offset: 0x00008E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561362, XrefRangeEnd = 561373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task ProcessOperation(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_ProcessOperation_Private_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000AC8C File Offset: 0x00008E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561373, XrefRangeEnd = 561388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Nullable<int>> InnerRead(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest.NativeMethodInfoPtr_InnerRead_Private_Task_1_Nullable_1_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Nullable<int>>>(intPtr3) : null;
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000AD00 File Offset: 0x00008F00
		[CallerCount(0)]
		public unsafe virtual AsyncOperationStatus Run(AsyncOperationStatus status)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncProtocolRequest.NativeMethodInfoPtr_Run_Protected_Abstract_Virtual_New_AsyncOperationStatus_AsyncOperationStatus_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000AD70 File Offset: 0x00008F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561388, XrefRangeEnd = 561393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncProtocolRequest.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000ADC8 File Offset: 0x00008FC8
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncProtocolRequest()
		{
			Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "AsyncProtocolRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr);
			AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "<Parent>k__BackingField");
			AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "<RunSynchronously>k__BackingField");
			AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "<UserResult>k__BackingField");
			AsyncProtocolRequest.NativeFieldInfoPtr_Started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "Started");
			AsyncProtocolRequest.NativeFieldInfoPtr_RequestedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "RequestedSize");
			AsyncProtocolRequest.NativeFieldInfoPtr_WriteRequested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "WriteRequested");
			AsyncProtocolRequest.NativeFieldInfoPtr_locker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "locker");
			AsyncProtocolRequest.NativeMethodInfoPtr_get_Parent_Public_get_MobileAuthenticatedStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663475);
			AsyncProtocolRequest.NativeMethodInfoPtr_get_RunSynchronously_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663476);
			AsyncProtocolRequest.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663477);
			AsyncProtocolRequest.NativeMethodInfoPtr_get_UserResult_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663478);
			AsyncProtocolRequest.NativeMethodInfoPtr_set_UserResult_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663479);
			AsyncProtocolRequest.NativeMethodInfoPtr__ctor_Public_Void_MobileAuthenticatedStream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663480);
			AsyncProtocolRequest.NativeMethodInfoPtr_RequestRead_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663481);
			AsyncProtocolRequest.NativeMethodInfoPtr_RequestWrite_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663482);
			AsyncProtocolRequest.NativeMethodInfoPtr_StartOperation_Internal_Task_1_AsyncProtocolResult_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663483);
			AsyncProtocolRequest.NativeMethodInfoPtr_ProcessOperation_Private_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663484);
			AsyncProtocolRequest.NativeMethodInfoPtr_InnerRead_Private_Task_1_Nullable_1_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663485);
			AsyncProtocolRequest.NativeMethodInfoPtr_Run_Protected_Abstract_Virtual_New_AsyncOperationStatus_AsyncOperationStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663486);
			AsyncProtocolRequest.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, 100663487);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000257C File Offset: 0x0000077C
		public AsyncProtocolRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000AF88 File Offset: 0x00009188
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000AFBC File Offset: 0x000091BC
		public unsafe MobileAuthenticatedStream field_Private_MobileAuthenticatedStream_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_MobileAuthenticatedStream_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileAuthenticatedStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_MobileAuthenticatedStream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000AFE4 File Offset: 0x000091E4
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000B00C File Offset: 0x0000920C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000B030 File Offset: 0x00009230
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000B058 File Offset: 0x00009258
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B07C File Offset: 0x0000927C
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B0A4 File Offset: 0x000092A4
		public unsafe int Started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_Started);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_Started)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B0C8 File Offset: 0x000092C8
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B0F0 File Offset: 0x000092F0
		public unsafe int RequestedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_RequestedSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_RequestedSize)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B114 File Offset: 0x00009314
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B13C File Offset: 0x0000933C
		public unsafe int WriteRequested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_WriteRequested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_WriteRequested)) = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B160 File Offset: 0x00009360
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B194 File Offset: 0x00009394
		public unsafe Object locker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_locker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest.NativeFieldInfoPtr_locker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MobileAuthenticatedStream_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr_Started;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_RequestedSize;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_WriteRequested;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_locker;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_get_MobileAuthenticatedStream_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_get_RunSynchronously_Public_get_Boolean_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_get_UserResult_Public_get_Int32_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_set_UserResult_Protected_set_Void_Int32_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MobileAuthenticatedStream_Boolean_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_RequestRead_Internal_Void_Int32_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_RequestWrite_Internal_Void_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_StartOperation_Internal_Task_1_AsyncProtocolResult_CancellationToken_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_ProcessOperation_Private_Task_CancellationToken_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_InnerRead_Private_Task_1_Nullable_1_Int32_CancellationToken_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_Run_Protected_Abstract_Virtual_New_AsyncOperationStatus_AsyncOperationStatus_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x02000048 RID: 72
		[ObfuscatedName("Mono.Net.Security.AsyncProtocolRequest/<StartOperation>d__23")]
		public sealed class _StartOperation_d__23 : ValueType
		{
			// Token: 0x060001E7 RID: 487 RVA: 0x0000B1BC File Offset: 0x000093BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561152, XrefRangeEnd = 561191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest._StartOperation_d__23.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x0000B204 File Offset: 0x00009404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561191, XrefRangeEnd = 561197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest._StartOperation_d__23.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x0000B264 File Offset: 0x00009464
			// Note: this type is marked as 'beforefieldinit'.
			static _StartOperation_d__23()
			{
				Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "<StartOperation>d__23");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr);
				AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, "<>1__state");
				AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, "<>t__builder");
				AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, "<>4__this");
				AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, "cancellationToken");
				AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, "<>u__1");
				AsyncProtocolRequest._StartOperation_d__23.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, 100663488);
				AsyncProtocolRequest._StartOperation_d__23.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr, 100663489);
			}

			// Token: 0x060001EA RID: 490 RVA: 0x000042F3 File Offset: 0x000024F3
			public _StartOperation_d__23(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001EB RID: 491 RVA: 0x0000B31B File Offset: 0x0000951B
			public _StartOperation_d__23()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncProtocolRequest._StartOperation_d__23>.NativeClassPtr))
			{
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0000B330 File Offset: 0x00009530
			// (set) Token: 0x060001ED RID: 493 RVA: 0x0000B358 File Offset: 0x00009558
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x060001EE RID: 494 RVA: 0x0000B37C File Offset: 0x0000957C
			// (set) Token: 0x060001EF RID: 495 RVA: 0x0000B3B0 File Offset: 0x000095B0
			public unsafe AsyncTaskMethodBuilder<AsyncProtocolResult> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<AsyncProtocolResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B3D8 File Offset: 0x000095D8
			// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000B40C File Offset: 0x0000960C
			public unsafe AsyncProtocolRequest field_Public_AsyncProtocolRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000B434 File Offset: 0x00009634
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000B466 File Offset: 0x00009666
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000B49C File Offset: 0x0000969C
			// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000B4CE File Offset: 0x000096CE
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._StartOperation_d__23.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000153 RID: 339
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000154 RID: 340
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000049 RID: 73
		[ObfuscatedName("Mono.Net.Security.AsyncProtocolRequest/<ProcessOperation>d__24")]
		public sealed class _ProcessOperation_d__24 : ValueType
		{
			// Token: 0x060001F6 RID: 502 RVA: 0x0000B504 File Offset: 0x00009704
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561197, XrefRangeEnd = 561265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest._ProcessOperation_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x0000B54C File Offset: 0x0000974C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561265, XrefRangeEnd = 561269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest._ProcessOperation_d__24.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x0000B5AC File Offset: 0x000097AC
			// Note: this type is marked as 'beforefieldinit'.
			static _ProcessOperation_d__24()
			{
				Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "<ProcessOperation>d__24");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr);
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<>1__state");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<>t__builder");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "cancellationToken");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<>4__this");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr__status_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<status>5__2");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr__newStatus_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<newStatus>5__3");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<>u__1");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, "<>u__2");
				AsyncProtocolRequest._ProcessOperation_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, 100663490);
				AsyncProtocolRequest._ProcessOperation_d__24.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr, 100663491);
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x000042F3 File Offset: 0x000024F3
			public _ProcessOperation_d__24(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001FA RID: 506 RVA: 0x0000B69F File Offset: 0x0000989F
			public _ProcessOperation_d__24()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncProtocolRequest._ProcessOperation_d__24>.NativeClassPtr))
			{
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001FB RID: 507 RVA: 0x0000B6B4 File Offset: 0x000098B4
			// (set) Token: 0x060001FC RID: 508 RVA: 0x0000B6DC File Offset: 0x000098DC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001FD RID: 509 RVA: 0x0000B700 File Offset: 0x00009900
			// (set) Token: 0x060001FE RID: 510 RVA: 0x0000B732 File Offset: 0x00009932
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001FF RID: 511 RVA: 0x0000B768 File Offset: 0x00009968
			// (set) Token: 0x06000200 RID: 512 RVA: 0x0000B79A File Offset: 0x0000999A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000B7D0 File Offset: 0x000099D0
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000B804 File Offset: 0x00009A04
			public unsafe AsyncProtocolRequest field_Public_AsyncProtocolRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000B82C File Offset: 0x00009A2C
			// (set) Token: 0x06000204 RID: 516 RVA: 0x0000B854 File Offset: 0x00009A54
			public unsafe AsyncOperationStatus _status_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr__status_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr__status_5__2)) = value;
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000205 RID: 517 RVA: 0x0000B878 File Offset: 0x00009A78
			// (set) Token: 0x06000206 RID: 518 RVA: 0x0000B8A0 File Offset: 0x00009AA0
			public unsafe AsyncOperationStatus _newStatus_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr__newStatus_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr__newStatus_5__3)) = value;
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000207 RID: 519 RVA: 0x0000B8C4 File Offset: 0x00009AC4
			// (set) Token: 0x06000208 RID: 520 RVA: 0x0000B8F8 File Offset: 0x00009AF8
			public unsafe ConfiguredTaskAwaitable<Nullable<int>>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<Nullable<int>>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000209 RID: 521 RVA: 0x0000B920 File Offset: 0x00009B20
			// (set) Token: 0x0600020A RID: 522 RVA: 0x0000B952 File Offset: 0x00009B52
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._ProcessOperation_d__24.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeFieldInfoPtr__status_5__2;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeFieldInfoPtr__newStatus_5__3;

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("Mono.Net.Security.AsyncProtocolRequest/<InnerRead>d__25")]
		public sealed class _InnerRead_d__25 : ValueType
		{
			// Token: 0x0600020B RID: 523 RVA: 0x0000B988 File Offset: 0x00009B88
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 561320, RefRangeEnd = 561321, XrefRangeStart = 561269, XrefRangeEnd = 561320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest._InnerRead_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020C RID: 524 RVA: 0x0000B9D0 File Offset: 0x00009BD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561321, XrefRangeEnd = 561327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncProtocolRequest._InnerRead_d__25.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600020D RID: 525 RVA: 0x0000BA30 File Offset: 0x00009C30
			// Note: this type is marked as 'beforefieldinit'.
			static _InnerRead_d__25()
			{
				Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AsyncProtocolRequest>.NativeClassPtr, "<InnerRead>d__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr);
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "<>1__state");
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "<>t__builder");
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "<>4__this");
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "cancellationToken");
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr__totalRead_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "<totalRead>5__2");
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr__requestedSize_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "<requestedSize>5__3");
				AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, "<>u__1");
				AsyncProtocolRequest._InnerRead_d__25.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, 100663492);
				AsyncProtocolRequest._InnerRead_d__25.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr, 100663493);
			}

			// Token: 0x0600020E RID: 526 RVA: 0x000042F3 File Offset: 0x000024F3
			public _InnerRead_d__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000BB0F File Offset: 0x00009D0F
			public _InnerRead_d__25()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncProtocolRequest._InnerRead_d__25>.NativeClassPtr))
			{
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000210 RID: 528 RVA: 0x0000BB24 File Offset: 0x00009D24
			// (set) Token: 0x06000211 RID: 529 RVA: 0x0000BB4C File Offset: 0x00009D4C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000212 RID: 530 RVA: 0x0000BB70 File Offset: 0x00009D70
			// (set) Token: 0x06000213 RID: 531 RVA: 0x0000BBA4 File Offset: 0x00009DA4
			public unsafe AsyncTaskMethodBuilder<Nullable<int>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Nullable<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000214 RID: 532 RVA: 0x0000BBCC File Offset: 0x00009DCC
			// (set) Token: 0x06000215 RID: 533 RVA: 0x0000BC00 File Offset: 0x00009E00
			public unsafe AsyncProtocolRequest field_Public_AsyncProtocolRequest_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncProtocolRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000216 RID: 534 RVA: 0x0000BC28 File Offset: 0x00009E28
			// (set) Token: 0x06000217 RID: 535 RVA: 0x0000BC5A File Offset: 0x00009E5A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000218 RID: 536 RVA: 0x0000BC90 File Offset: 0x00009E90
			// (set) Token: 0x06000219 RID: 537 RVA: 0x0000BCC4 File Offset: 0x00009EC4
			public unsafe Nullable<int> _totalRead_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr__totalRead_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr__totalRead_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600021A RID: 538 RVA: 0x0000BCEC File Offset: 0x00009EEC
			// (set) Token: 0x0600021B RID: 539 RVA: 0x0000BD14 File Offset: 0x00009F14
			public unsafe int _requestedSize_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr__requestedSize_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr__requestedSize_5__3)) = value;
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x0600021C RID: 540 RVA: 0x0000BD38 File Offset: 0x00009F38
			// (set) Token: 0x0600021D RID: 541 RVA: 0x0000BD6C File Offset: 0x00009F6C
			public unsafe ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncProtocolRequest._InnerRead_d__25.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400015F RID: 351
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000160 RID: 352
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000161 RID: 353
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AsyncProtocolRequest_0;

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000163 RID: 355
			private static readonly IntPtr NativeFieldInfoPtr__totalRead_5__2;

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeFieldInfoPtr__requestedSize_5__3;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
