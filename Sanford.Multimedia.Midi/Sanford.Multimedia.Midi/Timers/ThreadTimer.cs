using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.ComponentModel;

namespace Sanford.Multimedia.Timers
{
	// Token: 0x02000002 RID: 2
	public sealed class ThreadTimer : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173028, XrefRangeEnd = 1173073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadTimer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadTimer(ThreadTimerQueue queue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(queue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr__ctor_Private_Void_ThreadTimerQueue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002100 File Offset: 0x00000300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173085, RefRangeEnd = 1173086, XrefRangeStart = 1173073, XrefRangeEnd = 1173085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoTick()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_DoTick_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002144 File Offset: 0x00000344
		public unsafe bool IsRunning
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_get_IsRunning_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002194 File Offset: 0x00000394
		public unsafe TimerMode Mode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1173086, RefRangeEnd = 1173088, XrefRangeStart = 1173086, XrefRangeEnd = 1173086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_get_Mode_Public_Virtual_Final_New_get_TimerMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000021E4 File Offset: 0x000003E4
		public unsafe int Period
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173088, XrefRangeEnd = 1173094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_set_Period_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002238 File Offset: 0x00000438
		public unsafe TimeSpan PeriodTimeSpan
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_get_PeriodTimeSpan_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002288 File Offset: 0x00000488
		public unsafe ISite Site
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_get_Site_Public_Virtual_Final_New_get_ISite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr3) : null;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000022E0 File Offset: 0x000004E0
		public unsafe ISynchronizeInvoke SynchronizingObject
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1173094, RefRangeEnd = 1173102, XrefRangeStart = 1173094, XrefRangeEnd = 1173094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_get_SynchronizingObject_Public_Virtual_Final_New_get_ISynchronizeInvoke_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISynchronizeInvoke>(intPtr3) : null;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002338 File Offset: 0x00000538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173102, XrefRangeEnd = 1173106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Tick(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_add_Tick_Public_Virtual_Final_New_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002394 File Offset: 0x00000594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173106, XrefRangeEnd = 1173110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Tick(EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_remove_Tick_Public_Virtual_Final_New_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023F0 File Offset: 0x000005F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173110, XrefRangeEnd = 1173115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002434 File Offset: 0x00000634
		[CallerCount(0)]
		public unsafe void OnDisposed(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_OnDisposed_Private_Void_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002490 File Offset: 0x00000690
		[CallerCount(0)]
		public unsafe void OnStarted(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_OnStarted_Private_Void_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024EC File Offset: 0x000006EC
		[CallerCount(0)]
		public unsafe void OnStopped(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_OnStopped_Private_Void_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002548 File Offset: 0x00000748
		[CallerCount(0)]
		public unsafe void OnTick(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_OnTick_Private_Void_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025A4 File Offset: 0x000007A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173140, RefRangeEnd = 1173141, XrefRangeStart = 1173115, XrefRangeEnd = 1173140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_Start_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000025E8 File Offset: 0x000007E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1173165, RefRangeEnd = 1173167, XrefRangeStart = 1173141, XrefRangeEnd = 1173165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000262C File Offset: 0x0000082C
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadTimer()
		{
			Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Timers", "ThreadTimer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr);
			ThreadTimer.NativeFieldInfoPtr_queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "queue");
			ThreadTimer.NativeFieldInfoPtr_isRunning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "isRunning");
			ThreadTimer.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "mode");
			ThreadTimer.NativeFieldInfoPtr_period = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "period");
			ThreadTimer.NativeFieldInfoPtr_resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "resolution");
			ThreadTimer.NativeFieldInfoPtr_emptyArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "emptyArgs");
			ThreadTimer.NativeFieldInfoPtr_tickRaiser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "tickRaiser");
			ThreadTimer.NativeFieldInfoPtr_synchronizingObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "synchronizingObject");
			ThreadTimer.NativeFieldInfoPtr_site = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "site");
			ThreadTimer.NativeFieldInfoPtr_Disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "Disposed");
			ThreadTimer.NativeFieldInfoPtr_Started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "Started");
			ThreadTimer.NativeFieldInfoPtr_Stopped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "Stopped");
			ThreadTimer.NativeFieldInfoPtr_Tick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "Tick");
			ThreadTimer.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "disposed");
			ThreadTimer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663297);
			ThreadTimer.NativeMethodInfoPtr__ctor_Private_Void_ThreadTimerQueue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663298);
			ThreadTimer.NativeMethodInfoPtr_DoTick_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663299);
			ThreadTimer.NativeMethodInfoPtr_get_IsRunning_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663300);
			ThreadTimer.NativeMethodInfoPtr_get_Mode_Public_Virtual_Final_New_get_TimerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663301);
			ThreadTimer.NativeMethodInfoPtr_set_Period_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663302);
			ThreadTimer.NativeMethodInfoPtr_get_PeriodTimeSpan_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663303);
			ThreadTimer.NativeMethodInfoPtr_get_Site_Public_Virtual_Final_New_get_ISite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663304);
			ThreadTimer.NativeMethodInfoPtr_get_SynchronizingObject_Public_Virtual_Final_New_get_ISynchronizeInvoke_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663305);
			ThreadTimer.NativeMethodInfoPtr_add_Tick_Public_Virtual_Final_New_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663306);
			ThreadTimer.NativeMethodInfoPtr_remove_Tick_Public_Virtual_Final_New_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663307);
			ThreadTimer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663308);
			ThreadTimer.NativeMethodInfoPtr_OnDisposed_Private_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663309);
			ThreadTimer.NativeMethodInfoPtr_OnStarted_Private_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663310);
			ThreadTimer.NativeMethodInfoPtr_OnStopped_Private_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663311);
			ThreadTimer.NativeMethodInfoPtr_OnTick_Private_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663312);
			ThreadTimer.NativeMethodInfoPtr_Start_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663313);
			ThreadTimer.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, 100663314);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000028DC File Offset: 0x00000ADC
		public ThreadTimer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000028E8 File Offset: 0x00000AE8
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000291C File Offset: 0x00000B1C
		public unsafe ThreadTimerQueue queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadTimerQueue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002944 File Offset: 0x00000B44
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000296C File Offset: 0x00000B6C
		public unsafe bool isRunning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_isRunning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_isRunning)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002990 File Offset: 0x00000B90
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000029B8 File Offset: 0x00000BB8
		public unsafe TimerMode mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_mode)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000029DC File Offset: 0x00000BDC
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002A04 File Offset: 0x00000C04
		public unsafe TimeSpan period
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_period);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_period)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002A28 File Offset: 0x00000C28
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002A50 File Offset: 0x00000C50
		public unsafe TimeSpan resolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_resolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_resolution)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002A74 File Offset: 0x00000C74
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002A9F File Offset: 0x00000C9F
		public unsafe static Il2CppReferenceArray<Object> emptyArgs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadTimer.NativeFieldInfoPtr_emptyArgs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadTimer.NativeFieldInfoPtr_emptyArgs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002AB4 File Offset: 0x00000CB4
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002AE8 File Offset: 0x00000CE8
		public unsafe ThreadTimer.EventRaiser tickRaiser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_tickRaiser);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadTimer.EventRaiser>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_tickRaiser), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002B10 File Offset: 0x00000D10
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002B44 File Offset: 0x00000D44
		public unsafe ISynchronizeInvoke synchronizingObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_synchronizingObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISynchronizeInvoke>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_synchronizingObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002B6C File Offset: 0x00000D6C
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public unsafe ISite site
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_site);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_site), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002BFC File Offset: 0x00000DFC
		public unsafe EventHandler Disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Disposed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Disposed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002C24 File Offset: 0x00000E24
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002C58 File Offset: 0x00000E58
		public unsafe EventHandler Started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Started);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Started), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002C80 File Offset: 0x00000E80
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public unsafe EventHandler Stopped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Stopped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Stopped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002CDC File Offset: 0x00000EDC
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002D10 File Offset: 0x00000F10
		public unsafe EventHandler Tick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Tick);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_Tick), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002D38 File Offset: 0x00000F38
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002D60 File Offset: 0x00000F60
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimer.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_queue;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_isRunning;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_mode;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_period;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_resolution;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_emptyArgs;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_tickRaiser;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_synchronizingObject;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_site;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_Disposed;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_Started;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_Stopped;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr_Tick;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ThreadTimerQueue_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_DoTick_Internal_Void_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunning_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_Mode_Public_Virtual_Final_New_get_TimerMode_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_set_Period_Public_Virtual_Final_New_set_Void_Int32_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_get_PeriodTimeSpan_Public_get_TimeSpan_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_Site_Public_Virtual_Final_New_get_ISite_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_get_SynchronizingObject_Public_Virtual_Final_New_get_ISynchronizeInvoke_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_add_Tick_Public_Virtual_Final_New_add_Void_EventHandler_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_remove_Tick_Public_Virtual_Final_New_rem_Void_EventHandler_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_OnDisposed_Private_Void_EventArgs_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_OnStarted_Private_Void_EventArgs_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_OnStopped_Private_Void_EventArgs_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_OnTick_Private_Void_EventArgs_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0;

		// Token: 0x02000003 RID: 3
		public sealed class EventRaiser : MulticastDelegate
		{
			// Token: 0x06000031 RID: 49 RVA: 0x00002D84 File Offset: 0x00000F84
			[CallerCount(211)]
			[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventRaiser(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadTimer.EventRaiser>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.EventRaiser.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00002DFC File Offset: 0x00000FFC
			[CallerCount(0)]
			public unsafe void Invoke(EventArgs e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimer.EventRaiser.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00002E55 File Offset: 0x00001055
			// Note: this type is marked as 'beforefieldinit'.
			static EventRaiser()
			{
				Il2CppClassPointerStore<ThreadTimer.EventRaiser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadTimer>.NativeClassPtr, "EventRaiser");
				ThreadTimer.EventRaiser.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer.EventRaiser>.NativeClassPtr, 100663316);
				ThreadTimer.EventRaiser.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimer.EventRaiser>.NativeClassPtr, 100663317);
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00002E93 File Offset: 0x00001093
			public EventRaiser(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000035 RID: 53 RVA: 0x00002E9C File Offset: 0x0000109C
			public static implicit operator ThreadTimer.EventRaiser(Action<EventArgs> A_0)
			{
				return DelegateSupport.ConvertDelegate<ThreadTimer.EventRaiser>(A_0);
			}

			// Token: 0x06000036 RID: 54 RVA: 0x00002EA4 File Offset: 0x000010A4
			public static ThreadTimer.EventRaiser operator +(ThreadTimer.EventRaiser A_0, ThreadTimer.EventRaiser A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ThreadTimer.EventRaiser>();
			}

			// Token: 0x06000037 RID: 55 RVA: 0x00002EB2 File Offset: 0x000010B2
			public static ThreadTimer.EventRaiser operator -(ThreadTimer.EventRaiser A_0, ThreadTimer.EventRaiser A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ThreadTimer.EventRaiser>();
				}
				return delegate2;
			}

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000022 RID: 34
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EventArgs_0;
		}
	}
}
