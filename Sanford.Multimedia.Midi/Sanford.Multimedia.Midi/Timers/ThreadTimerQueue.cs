using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.Threading;

namespace Sanford.Multimedia.Timers
{
	// Token: 0x0200000C RID: 12
	public class ThreadTimerQueue : Object
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000047A4 File Offset: 0x000029A4
		public unsafe static ThreadTimerQueue Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173483, XrefRangeEnd = 1173503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.NativeMethodInfoPtr_get_Instance_Public_Static_get_ThreadTimerQueue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ThreadTimerQueue>(intPtr3) : null;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000047EC File Offset: 0x000029EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173503, XrefRangeEnd = 1173517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadTimerQueue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004838 File Offset: 0x00002A38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173547, RefRangeEnd = 1173548, XrefRangeStart = 1173517, XrefRangeEnd = 1173547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(ThreadTimer timer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.NativeMethodInfoPtr_Add_Public_Void_ThreadTimer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004894 File Offset: 0x00002A94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173561, RefRangeEnd = 1173562, XrefRangeStart = 1173548, XrefRangeEnd = 1173561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(ThreadTimer timer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.NativeMethodInfoPtr_Remove_Public_Void_ThreadTimer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000048F0 File Offset: 0x00002AF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173566, RefRangeEnd = 1173567, XrefRangeStart = 1173562, XrefRangeEnd = 1173566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan Min(TimeSpan x0, TimeSpan x1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.NativeMethodInfoPtr_Min_Private_Static_TimeSpan_TimeSpan_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004958 File Offset: 0x00002B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173567, XrefRangeEnd = 1173607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TimerLoop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.NativeMethodInfoPtr_TimerLoop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000499C File Offset: 0x00002B9C
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadTimerQueue()
		{
			Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Timers", "ThreadTimerQueue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr);
			ThreadTimerQueue.NativeFieldInfoPtr_watch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, "watch");
			ThreadTimerQueue.NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, "loop");
			ThreadTimerQueue.NativeFieldInfoPtr_tickQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, "tickQueue");
			ThreadTimerQueue.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, "instance");
			ThreadTimerQueue.NativeMethodInfoPtr_get_Instance_Public_Static_get_ThreadTimerQueue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, 100663357);
			ThreadTimerQueue.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, 100663358);
			ThreadTimerQueue.NativeMethodInfoPtr_Add_Public_Void_ThreadTimer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, 100663359);
			ThreadTimerQueue.NativeMethodInfoPtr_Remove_Public_Void_ThreadTimer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, 100663360);
			ThreadTimerQueue.NativeMethodInfoPtr_Min_Private_Static_TimeSpan_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, 100663361);
			ThreadTimerQueue.NativeMethodInfoPtr_TimerLoop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, 100663362);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000028DC File Offset: 0x00000ADC
		public ThreadTimerQueue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004A94 File Offset: 0x00002C94
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004AC8 File Offset: 0x00002CC8
		public unsafe Stopwatch watch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.NativeFieldInfoPtr_watch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.NativeFieldInfoPtr_watch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00004AF0 File Offset: 0x00002CF0
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00004B24 File Offset: 0x00002D24
		public unsafe Thread loop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.NativeFieldInfoPtr_loop);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Thread>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.NativeFieldInfoPtr_loop), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004B4C File Offset: 0x00002D4C
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00004B80 File Offset: 0x00002D80
		public unsafe List<ThreadTimerQueue.Tick> tickQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.NativeFieldInfoPtr_tickQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ThreadTimerQueue.Tick>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.NativeFieldInfoPtr_tickQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00004BA8 File Offset: 0x00002DA8
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x00004BD3 File Offset: 0x00002DD3
		public unsafe static ThreadTimerQueue instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadTimerQueue.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadTimerQueue>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadTimerQueue.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_watch;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_loop;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_tickQueue;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_ThreadTimerQueue_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_ThreadTimer_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_ThreadTimer_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_Min_Private_Static_TimeSpan_TimeSpan_TimeSpan_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_TimerLoop_Private_Void_0;

		// Token: 0x0200000D RID: 13
		public class Tick : Object
		{
			// Token: 0x060000A2 RID: 162 RVA: 0x00004BE8 File Offset: 0x00002DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173477, XrefRangeEnd = 1173483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int CompareTo(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.Tick.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000A3 RID: 163 RVA: 0x00004C50 File Offset: 0x00002E50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Tick()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadTimerQueue.Tick.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000A4 RID: 164 RVA: 0x00004C9C File Offset: 0x00002E9C
			// Note: this type is marked as 'beforefieldinit'.
			static Tick()
			{
				Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadTimerQueue>.NativeClassPtr, "Tick");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr);
				ThreadTimerQueue.Tick.NativeFieldInfoPtr_Timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr, "Timer");
				ThreadTimerQueue.Tick.NativeFieldInfoPtr_Time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr, "Time");
				ThreadTimerQueue.Tick.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr, 100663363);
				ThreadTimerQueue.Tick.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadTimerQueue.Tick>.NativeClassPtr, 100663364);
			}

			// Token: 0x060000A5 RID: 165 RVA: 0x000028DC File Offset: 0x00000ADC
			public Tick(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004D18 File Offset: 0x00002F18
			// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004D4C File Offset: 0x00002F4C
			public unsafe ThreadTimer Timer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.Tick.NativeFieldInfoPtr_Timer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadTimer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.Tick.NativeFieldInfoPtr_Timer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004D74 File Offset: 0x00002F74
			// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004D9C File Offset: 0x00002F9C
			public unsafe TimeSpan Time
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.Tick.NativeFieldInfoPtr_Time);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadTimerQueue.Tick.NativeFieldInfoPtr_Time)) = value;
				}
			}

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeFieldInfoPtr_Timer;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeFieldInfoPtr_Time;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
