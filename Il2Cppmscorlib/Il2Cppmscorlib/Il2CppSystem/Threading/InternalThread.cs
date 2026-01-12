using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.ConstrainedExecution;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002AE RID: 686
	public sealed class InternalThread : CriticalFinalizerObject
	{
		// Token: 0x06002199 RID: 8601 RVA: 0x000C3A70 File Offset: 0x000C1C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296643, XrefRangeEnd = 1296644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Thread_free_internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalThread.NativeMethodInfoPtr_Thread_free_internal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x000C3AB4 File Offset: 0x000C1CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296644, XrefRangeEnd = 1296648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalThread.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x000C3AF8 File Offset: 0x000C1CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296648, XrefRangeEnd = 1296649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InternalThread()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalThread>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalThread.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000C3B44 File Offset: 0x000C1D44
		// Note: this type is marked as 'beforefieldinit'.
		static InternalThread()
		{
			Il2CppClassPointerStore<InternalThread>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "InternalThread");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalThread>.NativeClassPtr);
			InternalThread.NativeFieldInfoPtr_lock_thread_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "lock_thread_id");
			InternalThread.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "handle");
			InternalThread.NativeFieldInfoPtr_native_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "native_handle");
			InternalThread.NativeFieldInfoPtr_name_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "name_chars");
			InternalThread.NativeFieldInfoPtr_name_free = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "name_free");
			InternalThread.NativeFieldInfoPtr_name_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "name_length");
			InternalThread.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "state");
			InternalThread.NativeFieldInfoPtr_abort_exc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "abort_exc");
			InternalThread.NativeFieldInfoPtr_abort_state_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "abort_state_handle");
			InternalThread.NativeFieldInfoPtr_thread_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "thread_id");
			InternalThread.NativeFieldInfoPtr_debugger_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "debugger_thread");
			InternalThread.NativeFieldInfoPtr_static_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "static_data");
			InternalThread.NativeFieldInfoPtr_runtime_thread_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "runtime_thread_info");
			InternalThread.NativeFieldInfoPtr_current_appcontext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "current_appcontext");
			InternalThread.NativeFieldInfoPtr_root_domain_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "root_domain_thread");
			InternalThread.NativeFieldInfoPtr__serialized_principal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "_serialized_principal");
			InternalThread.NativeFieldInfoPtr__serialized_principal_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "_serialized_principal_version");
			InternalThread.NativeFieldInfoPtr_appdomain_refs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "appdomain_refs");
			InternalThread.NativeFieldInfoPtr_interruption_requested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "interruption_requested");
			InternalThread.NativeFieldInfoPtr_longlived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "longlived");
			InternalThread.NativeFieldInfoPtr_threadpool_thread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "threadpool_thread");
			InternalThread.NativeFieldInfoPtr_thread_interrupt_requested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "thread_interrupt_requested");
			InternalThread.NativeFieldInfoPtr_stack_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "stack_size");
			InternalThread.NativeFieldInfoPtr_apartment_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "apartment_state");
			InternalThread.NativeFieldInfoPtr_critical_region_level = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "critical_region_level");
			InternalThread.NativeFieldInfoPtr_managed_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "managed_id");
			InternalThread.NativeFieldInfoPtr_small_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "small_id");
			InternalThread.NativeFieldInfoPtr_manage_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "manage_callback");
			InternalThread.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "flags");
			InternalThread.NativeFieldInfoPtr_thread_pinning_ref = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "thread_pinning_ref");
			InternalThread.NativeFieldInfoPtr_abort_protected_block_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "abort_protected_block_count");
			InternalThread.NativeFieldInfoPtr_priority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "priority");
			InternalThread.NativeFieldInfoPtr_owned_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "owned_mutex");
			InternalThread.NativeFieldInfoPtr_suspended_event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "suspended_event");
			InternalThread.NativeFieldInfoPtr_self_suspended = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "self_suspended");
			InternalThread.NativeFieldInfoPtr_thread_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "thread_state");
			InternalThread.NativeFieldInfoPtr_netcore0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "netcore0");
			InternalThread.NativeFieldInfoPtr_netcore1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "netcore1");
			InternalThread.NativeFieldInfoPtr_netcore2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "netcore2");
			InternalThread.NativeFieldInfoPtr_last = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, "last");
			InternalThread.NativeMethodInfoPtr_Thread_free_internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, 100668331);
			InternalThread.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, 100668332);
			InternalThread.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalThread>.NativeClassPtr, 100668333);
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000474DC File Offset: 0x000456DC
		public InternalThread(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x000C3ED0 File Offset: 0x000C20D0
		// (set) Token: 0x0600219F RID: 8607 RVA: 0x000C3EF8 File Offset: 0x000C20F8
		public unsafe int lock_thread_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_lock_thread_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_lock_thread_id)) = value;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x000C3F1C File Offset: 0x000C211C
		// (set) Token: 0x060021A1 RID: 8609 RVA: 0x000C3F44 File Offset: 0x000C2144
		public unsafe IntPtr handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_handle)) = value;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060021A2 RID: 8610 RVA: 0x000C3F68 File Offset: 0x000C2168
		// (set) Token: 0x060021A3 RID: 8611 RVA: 0x000C3F90 File Offset: 0x000C2190
		public unsafe IntPtr native_handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_native_handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_native_handle)) = value;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000C3FB4 File Offset: 0x000C21B4
		// (set) Token: 0x060021A5 RID: 8613 RVA: 0x000C3FDC File Offset: 0x000C21DC
		public unsafe IntPtr name_chars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_name_chars);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_name_chars)) = value;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x000C4000 File Offset: 0x000C2200
		// (set) Token: 0x060021A7 RID: 8615 RVA: 0x000C4028 File Offset: 0x000C2228
		public unsafe int name_free
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_name_free);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_name_free)) = value;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x000C404C File Offset: 0x000C224C
		// (set) Token: 0x060021A9 RID: 8617 RVA: 0x000C4074 File Offset: 0x000C2274
		public unsafe int name_length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_name_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_name_length)) = value;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x000C4098 File Offset: 0x000C2298
		// (set) Token: 0x060021AB RID: 8619 RVA: 0x000C40C0 File Offset: 0x000C22C0
		public unsafe ThreadState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x000C40E4 File Offset: 0x000C22E4
		// (set) Token: 0x060021AD RID: 8621 RVA: 0x000C4118 File Offset: 0x000C2318
		public unsafe Object abort_exc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_abort_exc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_abort_exc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x000C4140 File Offset: 0x000C2340
		// (set) Token: 0x060021AF RID: 8623 RVA: 0x000C4168 File Offset: 0x000C2368
		public unsafe int abort_state_handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_abort_state_handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_abort_state_handle)) = value;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x000C418C File Offset: 0x000C238C
		// (set) Token: 0x060021B1 RID: 8625 RVA: 0x000C41B4 File Offset: 0x000C23B4
		public unsafe long thread_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_id)) = value;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060021B2 RID: 8626 RVA: 0x000C41D8 File Offset: 0x000C23D8
		// (set) Token: 0x060021B3 RID: 8627 RVA: 0x000C4200 File Offset: 0x000C2400
		public unsafe IntPtr debugger_thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_debugger_thread);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_debugger_thread)) = value;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x000C4224 File Offset: 0x000C2424
		// (set) Token: 0x060021B5 RID: 8629 RVA: 0x000C424C File Offset: 0x000C244C
		public unsafe UIntPtr static_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_static_data);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_static_data)) = value;
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x000C4270 File Offset: 0x000C2470
		// (set) Token: 0x060021B7 RID: 8631 RVA: 0x000C4298 File Offset: 0x000C2498
		public unsafe IntPtr runtime_thread_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_runtime_thread_info);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_runtime_thread_info)) = value;
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x000C42BC File Offset: 0x000C24BC
		// (set) Token: 0x060021B9 RID: 8633 RVA: 0x000C42F0 File Offset: 0x000C24F0
		public unsafe Object current_appcontext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_current_appcontext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_current_appcontext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x000C4318 File Offset: 0x000C2518
		// (set) Token: 0x060021BB RID: 8635 RVA: 0x000C434C File Offset: 0x000C254C
		public unsafe Object root_domain_thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_root_domain_thread);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_root_domain_thread), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x000C4374 File Offset: 0x000C2574
		// (set) Token: 0x060021BD RID: 8637 RVA: 0x000C43A8 File Offset: 0x000C25A8
		public unsafe Il2CppStructArray<byte> _serialized_principal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr__serialized_principal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr__serialized_principal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x000C43D0 File Offset: 0x000C25D0
		// (set) Token: 0x060021BF RID: 8639 RVA: 0x000C43F8 File Offset: 0x000C25F8
		public unsafe int _serialized_principal_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr__serialized_principal_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr__serialized_principal_version)) = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x000C441C File Offset: 0x000C261C
		// (set) Token: 0x060021C1 RID: 8641 RVA: 0x000C4444 File Offset: 0x000C2644
		public unsafe IntPtr appdomain_refs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_appdomain_refs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_appdomain_refs)) = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x000C4468 File Offset: 0x000C2668
		// (set) Token: 0x060021C3 RID: 8643 RVA: 0x000C4490 File Offset: 0x000C2690
		public unsafe int interruption_requested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_interruption_requested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_interruption_requested)) = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x000C44B4 File Offset: 0x000C26B4
		// (set) Token: 0x060021C5 RID: 8645 RVA: 0x000C44DC File Offset: 0x000C26DC
		public unsafe IntPtr longlived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_longlived);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_longlived)) = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x000C4500 File Offset: 0x000C2700
		// (set) Token: 0x060021C7 RID: 8647 RVA: 0x000C4528 File Offset: 0x000C2728
		public unsafe bool threadpool_thread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_threadpool_thread);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_threadpool_thread)) = value;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x000C454C File Offset: 0x000C274C
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x000C4574 File Offset: 0x000C2774
		public unsafe bool thread_interrupt_requested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_interrupt_requested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_interrupt_requested)) = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x000C4598 File Offset: 0x000C2798
		// (set) Token: 0x060021CB RID: 8651 RVA: 0x000C45C0 File Offset: 0x000C27C0
		public unsafe int stack_size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_stack_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_stack_size)) = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x000C45E4 File Offset: 0x000C27E4
		// (set) Token: 0x060021CD RID: 8653 RVA: 0x000C460C File Offset: 0x000C280C
		public unsafe byte apartment_state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_apartment_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_apartment_state)) = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x000C4630 File Offset: 0x000C2830
		// (set) Token: 0x060021CF RID: 8655 RVA: 0x000C4658 File Offset: 0x000C2858
		public unsafe int critical_region_level
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_critical_region_level);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_critical_region_level)) = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000C467C File Offset: 0x000C287C
		// (set) Token: 0x060021D1 RID: 8657 RVA: 0x000C46A4 File Offset: 0x000C28A4
		public unsafe int managed_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_managed_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_managed_id)) = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000C46C8 File Offset: 0x000C28C8
		// (set) Token: 0x060021D3 RID: 8659 RVA: 0x000C46F0 File Offset: 0x000C28F0
		public unsafe int small_id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_small_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_small_id)) = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000C4714 File Offset: 0x000C2914
		// (set) Token: 0x060021D5 RID: 8661 RVA: 0x000C473C File Offset: 0x000C293C
		public unsafe IntPtr manage_callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_manage_callback);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_manage_callback)) = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000C4760 File Offset: 0x000C2960
		// (set) Token: 0x060021D7 RID: 8663 RVA: 0x000C4788 File Offset: 0x000C2988
		public unsafe IntPtr flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000C47AC File Offset: 0x000C29AC
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x000C47D4 File Offset: 0x000C29D4
		public unsafe IntPtr thread_pinning_ref
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_pinning_ref);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_pinning_ref)) = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x000C47F8 File Offset: 0x000C29F8
		// (set) Token: 0x060021DB RID: 8667 RVA: 0x000C4820 File Offset: 0x000C2A20
		public unsafe IntPtr abort_protected_block_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_abort_protected_block_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_abort_protected_block_count)) = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x000C4844 File Offset: 0x000C2A44
		// (set) Token: 0x060021DD RID: 8669 RVA: 0x000C486C File Offset: 0x000C2A6C
		public unsafe int priority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_priority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_priority)) = value;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x000C4890 File Offset: 0x000C2A90
		// (set) Token: 0x060021DF RID: 8671 RVA: 0x000C48B8 File Offset: 0x000C2AB8
		public unsafe IntPtr owned_mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_owned_mutex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_owned_mutex)) = value;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x000C48DC File Offset: 0x000C2ADC
		// (set) Token: 0x060021E1 RID: 8673 RVA: 0x000C4904 File Offset: 0x000C2B04
		public unsafe IntPtr suspended_event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_suspended_event);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_suspended_event)) = value;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x000C4928 File Offset: 0x000C2B28
		// (set) Token: 0x060021E3 RID: 8675 RVA: 0x000C4950 File Offset: 0x000C2B50
		public unsafe int self_suspended
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_self_suspended);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_self_suspended)) = value;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x000C4974 File Offset: 0x000C2B74
		// (set) Token: 0x060021E5 RID: 8677 RVA: 0x000C499C File Offset: 0x000C2B9C
		public unsafe IntPtr thread_state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_thread_state)) = value;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x000C49C0 File Offset: 0x000C2BC0
		// (set) Token: 0x060021E7 RID: 8679 RVA: 0x000C49E8 File Offset: 0x000C2BE8
		public unsafe IntPtr netcore0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_netcore0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_netcore0)) = value;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x000C4A0C File Offset: 0x000C2C0C
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x000C4A34 File Offset: 0x000C2C34
		public unsafe IntPtr netcore1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_netcore1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_netcore1)) = value;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x000C4A58 File Offset: 0x000C2C58
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x000C4A80 File Offset: 0x000C2C80
		public unsafe IntPtr netcore2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_netcore2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_netcore2)) = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x000C4AA4 File Offset: 0x000C2CA4
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x000C4ACC File Offset: 0x000C2CCC
		public unsafe IntPtr last
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_last);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalThread.NativeFieldInfoPtr_last)) = value;
			}
		}

		// Token: 0x04001FB1 RID: 8113
		private static readonly IntPtr NativeFieldInfoPtr_lock_thread_id;

		// Token: 0x04001FB2 RID: 8114
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04001FB3 RID: 8115
		private static readonly IntPtr NativeFieldInfoPtr_native_handle;

		// Token: 0x04001FB4 RID: 8116
		private static readonly IntPtr NativeFieldInfoPtr_name_chars;

		// Token: 0x04001FB5 RID: 8117
		private static readonly IntPtr NativeFieldInfoPtr_name_free;

		// Token: 0x04001FB6 RID: 8118
		private static readonly IntPtr NativeFieldInfoPtr_name_length;

		// Token: 0x04001FB7 RID: 8119
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04001FB8 RID: 8120
		private static readonly IntPtr NativeFieldInfoPtr_abort_exc;

		// Token: 0x04001FB9 RID: 8121
		private static readonly IntPtr NativeFieldInfoPtr_abort_state_handle;

		// Token: 0x04001FBA RID: 8122
		private static readonly IntPtr NativeFieldInfoPtr_thread_id;

		// Token: 0x04001FBB RID: 8123
		private static readonly IntPtr NativeFieldInfoPtr_debugger_thread;

		// Token: 0x04001FBC RID: 8124
		private static readonly IntPtr NativeFieldInfoPtr_static_data;

		// Token: 0x04001FBD RID: 8125
		private static readonly IntPtr NativeFieldInfoPtr_runtime_thread_info;

		// Token: 0x04001FBE RID: 8126
		private static readonly IntPtr NativeFieldInfoPtr_current_appcontext;

		// Token: 0x04001FBF RID: 8127
		private static readonly IntPtr NativeFieldInfoPtr_root_domain_thread;

		// Token: 0x04001FC0 RID: 8128
		private static readonly IntPtr NativeFieldInfoPtr__serialized_principal;

		// Token: 0x04001FC1 RID: 8129
		private static readonly IntPtr NativeFieldInfoPtr__serialized_principal_version;

		// Token: 0x04001FC2 RID: 8130
		private static readonly IntPtr NativeFieldInfoPtr_appdomain_refs;

		// Token: 0x04001FC3 RID: 8131
		private static readonly IntPtr NativeFieldInfoPtr_interruption_requested;

		// Token: 0x04001FC4 RID: 8132
		private static readonly IntPtr NativeFieldInfoPtr_longlived;

		// Token: 0x04001FC5 RID: 8133
		private static readonly IntPtr NativeFieldInfoPtr_threadpool_thread;

		// Token: 0x04001FC6 RID: 8134
		private static readonly IntPtr NativeFieldInfoPtr_thread_interrupt_requested;

		// Token: 0x04001FC7 RID: 8135
		private static readonly IntPtr NativeFieldInfoPtr_stack_size;

		// Token: 0x04001FC8 RID: 8136
		private static readonly IntPtr NativeFieldInfoPtr_apartment_state;

		// Token: 0x04001FC9 RID: 8137
		private static readonly IntPtr NativeFieldInfoPtr_critical_region_level;

		// Token: 0x04001FCA RID: 8138
		private static readonly IntPtr NativeFieldInfoPtr_managed_id;

		// Token: 0x04001FCB RID: 8139
		private static readonly IntPtr NativeFieldInfoPtr_small_id;

		// Token: 0x04001FCC RID: 8140
		private static readonly IntPtr NativeFieldInfoPtr_manage_callback;

		// Token: 0x04001FCD RID: 8141
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04001FCE RID: 8142
		private static readonly IntPtr NativeFieldInfoPtr_thread_pinning_ref;

		// Token: 0x04001FCF RID: 8143
		private static readonly IntPtr NativeFieldInfoPtr_abort_protected_block_count;

		// Token: 0x04001FD0 RID: 8144
		private static readonly IntPtr NativeFieldInfoPtr_priority;

		// Token: 0x04001FD1 RID: 8145
		private static readonly IntPtr NativeFieldInfoPtr_owned_mutex;

		// Token: 0x04001FD2 RID: 8146
		private static readonly IntPtr NativeFieldInfoPtr_suspended_event;

		// Token: 0x04001FD3 RID: 8147
		private static readonly IntPtr NativeFieldInfoPtr_self_suspended;

		// Token: 0x04001FD4 RID: 8148
		private static readonly IntPtr NativeFieldInfoPtr_thread_state;

		// Token: 0x04001FD5 RID: 8149
		private static readonly IntPtr NativeFieldInfoPtr_netcore0;

		// Token: 0x04001FD6 RID: 8150
		private static readonly IntPtr NativeFieldInfoPtr_netcore1;

		// Token: 0x04001FD7 RID: 8151
		private static readonly IntPtr NativeFieldInfoPtr_netcore2;

		// Token: 0x04001FD8 RID: 8152
		private static readonly IntPtr NativeFieldInfoPtr_last;

		// Token: 0x04001FD9 RID: 8153
		private static readonly IntPtr NativeMethodInfoPtr_Thread_free_internal_Private_Void_0;

		// Token: 0x04001FDA RID: 8154
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001FDB RID: 8155
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
