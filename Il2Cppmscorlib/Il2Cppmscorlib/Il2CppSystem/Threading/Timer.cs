using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002AF RID: 687
	public sealed class Timer : MarshalByRefObject
	{
		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000C4AF0 File Offset: 0x000C2CF0
		public unsafe static Timer.Scheduler scheduler
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1296866, RefRangeEnd = 1296868, XrefRangeStart = 1296858, XrefRangeEnd = 1296866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_get_scheduler_Private_Static_get_Scheduler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Timer.Scheduler>(intPtr3) : null;
			}
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x000C4B38 File Offset: 0x000C2D38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296879, RefRangeEnd = 1296880, XrefRangeStart = 1296868, XrefRangeEnd = 1296879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Timer(TimerCallback callback, Object state, int dueTime, int period)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Timer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dueTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref period;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr__ctor_Public_Void_TimerCallback_Object_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000C4BD8 File Offset: 0x000C2DD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1296889, RefRangeEnd = 1296891, XrefRangeStart = 1296880, XrefRangeEnd = 1296889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Timer(TimerCallback callback, Object state, TimeSpan dueTime, TimeSpan period)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Timer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dueTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref period;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr__ctor_Public_Void_TimerCallback_Object_TimeSpan_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000C4C78 File Offset: 0x000C2E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296891, XrefRangeEnd = 1296901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(TimerCallback callback, Object state, long dueTime, long period)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dueTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref period;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_Init_Private_Void_TimerCallback_Object_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x000C4D10 File Offset: 0x000C2F10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1296902, RefRangeEnd = 1296905, XrefRangeStart = 1296901, XrefRangeEnd = 1296902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Change(int dueTime, int period)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dueTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref period;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_Change_Public_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000C4D88 File Offset: 0x000C2F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296911, RefRangeEnd = 1296912, XrefRangeStart = 1296905, XrefRangeEnd = 1296911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Change(TimeSpan dueTime, TimeSpan period)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dueTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref period;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_Change_Public_Boolean_TimeSpan_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000C4E00 File Offset: 0x000C3000
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1296914, RefRangeEnd = 1296921, XrefRangeStart = 1296912, XrefRangeEnd = 1296914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x000C4E44 File Offset: 0x000C3044
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1296923, RefRangeEnd = 1296929, XrefRangeStart = 1296921, XrefRangeEnd = 1296923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Change(long dueTime, long period, bool first)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dueTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref period;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_Change_Private_Boolean_Int64_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000C4ECC File Offset: 0x000C30CC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void KeepRootedWhileScheduled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_KeepRootedWhileScheduled_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000C4F10 File Offset: 0x000C3110
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 583822, RefRangeEnd = 583824, XrefRangeStart = 583822, XrefRangeEnd = 583824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetTimeMonotonic()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.NativeMethodInfoPtr_GetTimeMonotonic_Private_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000C4F54 File Offset: 0x000C3154
		// Note: this type is marked as 'beforefieldinit'.
		static Timer()
		{
			Il2CppClassPointerStore<Timer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "Timer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Timer>.NativeClassPtr);
			Timer.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "callback");
			Timer.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "state");
			Timer.NativeFieldInfoPtr_due_time_ms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "due_time_ms");
			Timer.NativeFieldInfoPtr_period_ms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "period_ms");
			Timer.NativeFieldInfoPtr_next_run = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "next_run");
			Timer.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "disposed");
			Timer.NativeFieldInfoPtr_is_dead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "is_dead");
			Timer.NativeFieldInfoPtr_is_added = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "is_added");
			Timer.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer>.NativeClassPtr, "MaxValue");
			Timer.NativeMethodInfoPtr_get_scheduler_Private_Static_get_Scheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668334);
			Timer.NativeMethodInfoPtr__ctor_Public_Void_TimerCallback_Object_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668335);
			Timer.NativeMethodInfoPtr__ctor_Public_Void_TimerCallback_Object_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668336);
			Timer.NativeMethodInfoPtr_Init_Private_Void_TimerCallback_Object_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668337);
			Timer.NativeMethodInfoPtr_Change_Public_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668338);
			Timer.NativeMethodInfoPtr_Change_Public_Boolean_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668339);
			Timer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668340);
			Timer.NativeMethodInfoPtr_Change_Private_Boolean_Int64_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668341);
			Timer.NativeMethodInfoPtr_KeepRootedWhileScheduled_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668342);
			Timer.NativeMethodInfoPtr_GetTimeMonotonic_Private_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer>.NativeClassPtr, 100668343);
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public Timer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x000C5100 File Offset: 0x000C3300
		// (set) Token: 0x060021FB RID: 8699 RVA: 0x000C5134 File Offset: 0x000C3334
		public unsafe TimerCallback callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimerCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x000C515C File Offset: 0x000C335C
		// (set) Token: 0x060021FD RID: 8701 RVA: 0x000C5190 File Offset: 0x000C3390
		public unsafe Object state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000C51B8 File Offset: 0x000C33B8
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x000C51E0 File Offset: 0x000C33E0
		public unsafe long due_time_ms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_due_time_ms);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_due_time_ms)) = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000C5204 File Offset: 0x000C3404
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x000C522C File Offset: 0x000C342C
		public unsafe long period_ms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_period_ms);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_period_ms)) = value;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000C5250 File Offset: 0x000C3450
		// (set) Token: 0x06002203 RID: 8707 RVA: 0x000C5278 File Offset: 0x000C3478
		public unsafe long next_run
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_next_run);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_next_run)) = value;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000C529C File Offset: 0x000C349C
		// (set) Token: 0x06002205 RID: 8709 RVA: 0x000C52C4 File Offset: 0x000C34C4
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x000C52E8 File Offset: 0x000C34E8
		// (set) Token: 0x06002207 RID: 8711 RVA: 0x000C5310 File Offset: 0x000C3510
		public unsafe bool is_dead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_is_dead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_is_dead)) = value;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002208 RID: 8712 RVA: 0x000C5334 File Offset: 0x000C3534
		// (set) Token: 0x06002209 RID: 8713 RVA: 0x000C535C File Offset: 0x000C355C
		public unsafe bool is_added
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_is_added);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.NativeFieldInfoPtr_is_added)) = value;
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600220A RID: 8714 RVA: 0x000C5380 File Offset: 0x000C3580
		// (set) Token: 0x0600220B RID: 8715 RVA: 0x000C539E File Offset: 0x000C359E
		public unsafe static long MaxValue
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Timer.NativeFieldInfoPtr_MaxValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Timer.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04001FDC RID: 8156
		private static readonly IntPtr NativeFieldInfoPtr_callback;

		// Token: 0x04001FDD RID: 8157
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04001FDE RID: 8158
		private static readonly IntPtr NativeFieldInfoPtr_due_time_ms;

		// Token: 0x04001FDF RID: 8159
		private static readonly IntPtr NativeFieldInfoPtr_period_ms;

		// Token: 0x04001FE0 RID: 8160
		private static readonly IntPtr NativeFieldInfoPtr_next_run;

		// Token: 0x04001FE1 RID: 8161
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x04001FE2 RID: 8162
		private static readonly IntPtr NativeFieldInfoPtr_is_dead;

		// Token: 0x04001FE3 RID: 8163
		private static readonly IntPtr NativeFieldInfoPtr_is_added;

		// Token: 0x04001FE4 RID: 8164
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04001FE5 RID: 8165
		private static readonly IntPtr NativeMethodInfoPtr_get_scheduler_Private_Static_get_Scheduler_0;

		// Token: 0x04001FE6 RID: 8166
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TimerCallback_Object_Int32_Int32_0;

		// Token: 0x04001FE7 RID: 8167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TimerCallback_Object_TimeSpan_TimeSpan_0;

		// Token: 0x04001FE8 RID: 8168
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_TimerCallback_Object_Int64_Int64_0;

		// Token: 0x04001FE9 RID: 8169
		private static readonly IntPtr NativeMethodInfoPtr_Change_Public_Boolean_Int32_Int32_0;

		// Token: 0x04001FEA RID: 8170
		private static readonly IntPtr NativeMethodInfoPtr_Change_Public_Boolean_TimeSpan_TimeSpan_0;

		// Token: 0x04001FEB RID: 8171
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001FEC RID: 8172
		private static readonly IntPtr NativeMethodInfoPtr_Change_Private_Boolean_Int64_Int64_Boolean_0;

		// Token: 0x04001FED RID: 8173
		private static readonly IntPtr NativeMethodInfoPtr_KeepRootedWhileScheduled_Internal_Void_0;

		// Token: 0x04001FEE RID: 8174
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeMonotonic_Private_Static_Int64_0;

		// Token: 0x020002B0 RID: 688
		[StructLayout(2)]
		public struct TimerComparer
		{
			// Token: 0x0600220C RID: 8716 RVA: 0x000C53B0 File Offset: 0x000C35B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296649, XrefRangeEnd = 1296655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int System_Collections_IComparer_Compare(Object x, Object y)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.TimerComparer.NativeMethodInfoPtr_System_Collections_IComparer_Compare_Private_Virtual_Final_New_Int32_Object_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600220D RID: 8717 RVA: 0x000C5420 File Offset: 0x000C3620
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296655, XrefRangeEnd = 1296660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Compare(Timer tx, Timer ty)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tx);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ty);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.TimerComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Timer_Timer_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600220E RID: 8718 RVA: 0x000C5490 File Offset: 0x000C3690
			// Note: this type is marked as 'beforefieldinit'.
			static TimerComparer()
			{
				Il2CppClassPointerStore<Timer.TimerComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Timer>.NativeClassPtr, "TimerComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Timer.TimerComparer>.NativeClassPtr);
				Timer.TimerComparer.NativeMethodInfoPtr_System_Collections_IComparer_Compare_Private_Virtual_Final_New_Int32_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.TimerComparer>.NativeClassPtr, 100668344);
				Timer.TimerComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Timer_Timer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.TimerComparer>.NativeClassPtr, 100668345);
			}

			// Token: 0x0600220F RID: 8719 RVA: 0x000C54E3 File Offset: 0x000C36E3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Timer.TimerComparer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001FEF RID: 8175
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IComparer_Compare_Private_Virtual_Final_New_Int32_Object_Object_0;

			// Token: 0x04001FF0 RID: 8176
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Timer_Timer_0;
		}

		// Token: 0x020002B1 RID: 689
		public sealed class Scheduler : Object
		{
			// Token: 0x06002210 RID: 8720 RVA: 0x000C54F8 File Offset: 0x000C36F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296660, XrefRangeEnd = 1296689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void InitScheduler()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_InitScheduler_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002211 RID: 8721 RVA: 0x000C553C File Offset: 0x000C373C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296689, XrefRangeEnd = 1296699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WakeupScheduler()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_WakeupScheduler_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002212 RID: 8722 RVA: 0x000C5580 File Offset: 0x000C3780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296699, XrefRangeEnd = 1296727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SchedulerThread()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_SchedulerThread_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700069F RID: 1695
			// (get) Token: 0x06002213 RID: 8723 RVA: 0x000C55C4 File Offset: 0x000C37C4
			public unsafe static Timer.Scheduler Instance
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296727, XrefRangeEnd = 1296731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_get_Instance_Public_Static_get_Scheduler_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Timer.Scheduler>(intPtr3) : null;
				}
			}

			// Token: 0x06002214 RID: 8724 RVA: 0x000C560C File Offset: 0x000C380C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1296769, RefRangeEnd = 1296770, XrefRangeStart = 1296731, XrefRangeEnd = 1296769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Scheduler()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002215 RID: 8725 RVA: 0x000C5658 File Offset: 0x000C3858
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1296775, RefRangeEnd = 1296777, XrefRangeStart = 1296770, XrefRangeEnd = 1296775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Remove(Timer timer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_Remove_Public_Void_Timer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002216 RID: 8726 RVA: 0x000C56B4 File Offset: 0x000C38B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296777, XrefRangeEnd = 1296795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Change(Timer timer, long new_next_run)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref new_next_run;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_Change_Public_Void_Timer_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002217 RID: 8727 RVA: 0x000C5720 File Offset: 0x000C3920
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296795, XrefRangeEnd = 1296802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Add(Timer timer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_Add_Private_Void_Timer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002218 RID: 8728 RVA: 0x000C577C File Offset: 0x000C397C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296802, XrefRangeEnd = 1296803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void InternalRemove(Timer timer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_InternalRemove_Private_Void_Timer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002219 RID: 8729 RVA: 0x000C57D8 File Offset: 0x000C39D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296803, XrefRangeEnd = 1296807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void TimerCB(Object o)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_TimerCB_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600221A RID: 8730 RVA: 0x000C5824 File Offset: 0x000C3A24
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1296817, RefRangeEnd = 1296818, XrefRangeStart = 1296807, XrefRangeEnd = 1296817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void FireTimer(Timer timer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_FireTimer_Private_Void_Timer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600221B RID: 8731 RVA: 0x000C5880 File Offset: 0x000C3A80
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1296857, RefRangeEnd = 1296858, XrefRangeStart = 1296818, XrefRangeEnd = 1296857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int RunSchedulerLoop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Timer.Scheduler.NativeMethodInfoPtr_RunSchedulerLoop_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600221C RID: 8732 RVA: 0x000C58D0 File Offset: 0x000C3AD0
			// Note: this type is marked as 'beforefieldinit'.
			static Scheduler()
			{
				Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Timer>.NativeClassPtr, "Scheduler");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr);
				Timer.Scheduler.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, "instance");
				Timer.Scheduler.NativeFieldInfoPtr_needReSort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, "needReSort");
				Timer.Scheduler.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, "list");
				Timer.Scheduler.NativeFieldInfoPtr_current_next_run = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, "current_next_run");
				Timer.Scheduler.NativeFieldInfoPtr_changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, "changed");
				Timer.Scheduler.NativeMethodInfoPtr_InitScheduler_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668346);
				Timer.Scheduler.NativeMethodInfoPtr_WakeupScheduler_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668347);
				Timer.Scheduler.NativeMethodInfoPtr_SchedulerThread_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668348);
				Timer.Scheduler.NativeMethodInfoPtr_get_Instance_Public_Static_get_Scheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668349);
				Timer.Scheduler.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668350);
				Timer.Scheduler.NativeMethodInfoPtr_Remove_Public_Void_Timer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668351);
				Timer.Scheduler.NativeMethodInfoPtr_Change_Public_Void_Timer_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668352);
				Timer.Scheduler.NativeMethodInfoPtr_Add_Private_Void_Timer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668353);
				Timer.Scheduler.NativeMethodInfoPtr_InternalRemove_Private_Void_Timer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668354);
				Timer.Scheduler.NativeMethodInfoPtr_TimerCB_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668355);
				Timer.Scheduler.NativeMethodInfoPtr_FireTimer_Private_Void_Timer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668356);
				Timer.Scheduler.NativeMethodInfoPtr_RunSchedulerLoop_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Timer.Scheduler>.NativeClassPtr, 100668357);
			}

			// Token: 0x0600221D RID: 8733 RVA: 0x0000215C File Offset: 0x0000035C
			public Scheduler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700069A RID: 1690
			// (get) Token: 0x0600221E RID: 8734 RVA: 0x000C5A50 File Offset: 0x000C3C50
			// (set) Token: 0x0600221F RID: 8735 RVA: 0x000C5A7B File Offset: 0x000C3C7B
			public unsafe static Timer.Scheduler instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Timer.Scheduler.NativeFieldInfoPtr_instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Timer.Scheduler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Timer.Scheduler.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700069B RID: 1691
			// (get) Token: 0x06002220 RID: 8736 RVA: 0x000C5A90 File Offset: 0x000C3C90
			// (set) Token: 0x06002221 RID: 8737 RVA: 0x000C5AB8 File Offset: 0x000C3CB8
			public unsafe bool needReSort
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_needReSort);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_needReSort)) = value;
				}
			}

			// Token: 0x1700069C RID: 1692
			// (get) Token: 0x06002222 RID: 8738 RVA: 0x000C5ADC File Offset: 0x000C3CDC
			// (set) Token: 0x06002223 RID: 8739 RVA: 0x000C5B10 File Offset: 0x000C3D10
			public unsafe List<Timer> list
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_list);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Timer>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700069D RID: 1693
			// (get) Token: 0x06002224 RID: 8740 RVA: 0x000C5B38 File Offset: 0x000C3D38
			// (set) Token: 0x06002225 RID: 8741 RVA: 0x000C5B60 File Offset: 0x000C3D60
			public unsafe long current_next_run
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_current_next_run);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_current_next_run)) = value;
				}
			}

			// Token: 0x1700069E RID: 1694
			// (get) Token: 0x06002226 RID: 8742 RVA: 0x000C5B84 File Offset: 0x000C3D84
			// (set) Token: 0x06002227 RID: 8743 RVA: 0x000C5BB8 File Offset: 0x000C3DB8
			public unsafe ManualResetEvent changed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_changed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Timer.Scheduler.NativeFieldInfoPtr_changed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001FF1 RID: 8177
			private static readonly IntPtr NativeFieldInfoPtr_instance;

			// Token: 0x04001FF2 RID: 8178
			private static readonly IntPtr NativeFieldInfoPtr_needReSort;

			// Token: 0x04001FF3 RID: 8179
			private static readonly IntPtr NativeFieldInfoPtr_list;

			// Token: 0x04001FF4 RID: 8180
			private static readonly IntPtr NativeFieldInfoPtr_current_next_run;

			// Token: 0x04001FF5 RID: 8181
			private static readonly IntPtr NativeFieldInfoPtr_changed;

			// Token: 0x04001FF6 RID: 8182
			private static readonly IntPtr NativeMethodInfoPtr_InitScheduler_Private_Void_0;

			// Token: 0x04001FF7 RID: 8183
			private static readonly IntPtr NativeMethodInfoPtr_WakeupScheduler_Private_Void_0;

			// Token: 0x04001FF8 RID: 8184
			private static readonly IntPtr NativeMethodInfoPtr_SchedulerThread_Private_Void_0;

			// Token: 0x04001FF9 RID: 8185
			private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_Scheduler_0;

			// Token: 0x04001FFA RID: 8186
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

			// Token: 0x04001FFB RID: 8187
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_Timer_0;

			// Token: 0x04001FFC RID: 8188
			private static readonly IntPtr NativeMethodInfoPtr_Change_Public_Void_Timer_Int64_0;

			// Token: 0x04001FFD RID: 8189
			private static readonly IntPtr NativeMethodInfoPtr_Add_Private_Void_Timer_0;

			// Token: 0x04001FFE RID: 8190
			private static readonly IntPtr NativeMethodInfoPtr_InternalRemove_Private_Void_Timer_0;

			// Token: 0x04001FFF RID: 8191
			private static readonly IntPtr NativeMethodInfoPtr_TimerCB_Private_Static_Void_Object_0;

			// Token: 0x04002000 RID: 8192
			private static readonly IntPtr NativeMethodInfoPtr_FireTimer_Private_Void_Timer_0;

			// Token: 0x04002001 RID: 8193
			private static readonly IntPtr NativeMethodInfoPtr_RunSchedulerLoop_Private_Int32_0;
		}
	}
}
