using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x02000019 RID: 25
	public class PpqnClock : Object
	{
		// Token: 0x06000101 RID: 257 RVA: 0x0000670C File Offset: 0x0000490C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173723, XrefRangeEnd = 1173724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PpqnClock(int timerPeriod)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timerPeriod;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000676C File Offset: 0x0000496C
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr_Reset_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000067B0 File Offset: 0x000049B0
		[CallerCount(0)]
		public unsafe int GenerateTicks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr_GenerateTicks_Protected_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006800 File Offset: 0x00004A00
		[CallerCount(0)]
		public unsafe void CalculatePeriodResolution()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr_CalculatePeriodResolution_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006844 File Offset: 0x00004A44
		[CallerCount(0)]
		public unsafe void CalculateTicksPerClock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr_CalculateTicksPerClock_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006888 File Offset: 0x00004A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173724, XrefRangeEnd = 1173728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnTick(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PpqnClock.NativeMethodInfoPtr_OnTick_Protected_Virtual_New_Void_EventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000068EC File Offset: 0x00004AEC
		[CallerCount(0)]
		public unsafe virtual void OnStarted(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PpqnClock.NativeMethodInfoPtr_OnStarted_Protected_Virtual_New_Void_EventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006950 File Offset: 0x00004B50
		[CallerCount(0)]
		public unsafe virtual void OnStopped(EventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PpqnClock.NativeMethodInfoPtr_OnStopped_Protected_Virtual_New_Void_EventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000069B4 File Offset: 0x00004BB4
		public unsafe int Ppqn
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr_get_Ppqn_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00006A04 File Offset: 0x00004C04
		public unsafe virtual int Ticks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PpqnClock.NativeMethodInfoPtr_get_Ticks_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006A60 File Offset: 0x00004C60
		public unsafe virtual bool IsRunning
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PpqnClock.NativeMethodInfoPtr_get_IsRunning_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006AB0 File Offset: 0x00004CB0
		// Note: this type is marked as 'beforefieldinit'.
		static PpqnClock()
		{
			Il2CppClassPointerStore<PpqnClock>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Midi", "PpqnClock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr);
			PpqnClock.NativeFieldInfoPtr_ppqn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "ppqn");
			PpqnClock.NativeFieldInfoPtr_tempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "tempo");
			PpqnClock.NativeFieldInfoPtr_periodResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "periodResolution");
			PpqnClock.NativeFieldInfoPtr_ticksPerClock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "ticksPerClock");
			PpqnClock.NativeFieldInfoPtr_fractionalTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "fractionalTicks");
			PpqnClock.NativeFieldInfoPtr_timerPeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "timerPeriod");
			PpqnClock.NativeFieldInfoPtr_running = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "running");
			PpqnClock.NativeFieldInfoPtr_Tick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "Tick");
			PpqnClock.NativeFieldInfoPtr_Started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "Started");
			PpqnClock.NativeFieldInfoPtr_Stopped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, "Stopped");
			PpqnClock.NativeMethodInfoPtr__ctor_Protected_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663407);
			PpqnClock.NativeMethodInfoPtr_Reset_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663408);
			PpqnClock.NativeMethodInfoPtr_GenerateTicks_Protected_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663409);
			PpqnClock.NativeMethodInfoPtr_CalculatePeriodResolution_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663410);
			PpqnClock.NativeMethodInfoPtr_CalculateTicksPerClock_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663411);
			PpqnClock.NativeMethodInfoPtr_OnTick_Protected_Virtual_New_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663412);
			PpqnClock.NativeMethodInfoPtr_OnStarted_Protected_Virtual_New_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663413);
			PpqnClock.NativeMethodInfoPtr_OnStopped_Protected_Virtual_New_Void_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663414);
			PpqnClock.NativeMethodInfoPtr_get_Ppqn_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663415);
			PpqnClock.NativeMethodInfoPtr_get_Ticks_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663416);
			PpqnClock.NativeMethodInfoPtr_get_IsRunning_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PpqnClock>.NativeClassPtr, 100663417);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000028DC File Offset: 0x00000ADC
		public PpqnClock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006C84 File Offset: 0x00004E84
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00006CAC File Offset: 0x00004EAC
		public unsafe int ppqn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_ppqn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_ppqn)) = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006CD0 File Offset: 0x00004ED0
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00006CF8 File Offset: 0x00004EF8
		public unsafe int tempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_tempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_tempo)) = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00006D1C File Offset: 0x00004F1C
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00006D44 File Offset: 0x00004F44
		public unsafe int periodResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_periodResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_periodResolution)) = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00006D68 File Offset: 0x00004F68
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00006D90 File Offset: 0x00004F90
		public unsafe int ticksPerClock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_ticksPerClock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_ticksPerClock)) = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00006DB4 File Offset: 0x00004FB4
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00006DDC File Offset: 0x00004FDC
		public unsafe int fractionalTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_fractionalTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_fractionalTicks)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00006E00 File Offset: 0x00005000
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00006E28 File Offset: 0x00005028
		public unsafe int timerPeriod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_timerPeriod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_timerPeriod)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00006E4C File Offset: 0x0000504C
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00006E74 File Offset: 0x00005074
		public unsafe bool running
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_running);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_running)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00006E98 File Offset: 0x00005098
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00006ECC File Offset: 0x000050CC
		public unsafe EventHandler Tick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_Tick);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_Tick), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006EF4 File Offset: 0x000050F4
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00006F28 File Offset: 0x00005128
		public unsafe EventHandler Started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_Started);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_Started), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00006F50 File Offset: 0x00005150
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00006F84 File Offset: 0x00005184
		public unsafe EventHandler Stopped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_Stopped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PpqnClock.NativeFieldInfoPtr_Stopped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_ppqn;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_tempo;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_periodResolution;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_ticksPerClock;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr_fractionalTicks;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr_timerPeriod;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_running;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_Tick;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr_Started;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_Stopped;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Protected_Void_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTicks_Protected_Int32_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_CalculatePeriodResolution_Private_Void_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_CalculateTicksPerClock_Private_Void_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_OnTick_Protected_Virtual_New_Void_EventArgs_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_OnStarted_Protected_Virtual_New_Void_EventArgs_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_OnStopped_Protected_Virtual_New_Void_EventArgs_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_get_Ppqn_Public_get_Int32_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_get_Ticks_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunning_Public_Virtual_Final_New_get_Boolean_0;
	}
}
