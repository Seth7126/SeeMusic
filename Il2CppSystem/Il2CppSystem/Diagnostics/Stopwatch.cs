using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000130 RID: 304
	public class Stopwatch : Object
	{
		// Token: 0x06001225 RID: 4645 RVA: 0x0005DDC8 File Offset: 0x0005BFC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 583822, RefRangeEnd = 583824, XrefRangeStart = 583821, XrefRangeEnd = 583822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetTimestamp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_GetTimestamp_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0005DE0C File Offset: 0x0005C00C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 583832, RefRangeEnd = 583853, XrefRangeStart = 583824, XrefRangeEnd = 583832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stopwatch StartNew()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_StartNew_Public_Static_Stopwatch_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr3) : null;
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0005DE54 File Offset: 0x0005C054
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Stopwatch()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0005DEA0 File Offset: 0x0005C0A0
		public unsafe TimeSpan Elapsed
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 583877, RefRangeEnd = 583892, XrefRangeStart = 583853, XrefRangeEnd = 583877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_get_Elapsed_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0005DEF0 File Offset: 0x0005C0F0
		public unsafe long ElapsedMilliseconds
		{
			[CallerCount(66)]
			[CachedScanResults(RefRangeStart = 583925, RefRangeEnd = 583991, XrefRangeStart = 583892, XrefRangeEnd = 583925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_get_ElapsedMilliseconds_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x0005DF40 File Offset: 0x0005C140
		public unsafe long ElapsedTicks
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 583995, RefRangeEnd = 583998, XrefRangeStart = 583991, XrefRangeEnd = 583995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_get_ElapsedTicks_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x0005DF90 File Offset: 0x0005C190
		public unsafe bool IsRunning
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0005DFE0 File Offset: 0x0005C1E0
		[CallerCount(54)]
		[CachedScanResults(RefRangeStart = 583998, RefRangeEnd = 584052, XrefRangeStart = 583998, XrefRangeEnd = 583998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x0005E024 File Offset: 0x0005C224
		[CallerCount(64)]
		[CachedScanResults(RefRangeStart = 584056, RefRangeEnd = 584120, XrefRangeStart = 584052, XrefRangeEnd = 584056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0005E068 File Offset: 0x0005C268
		[CallerCount(74)]
		[CachedScanResults(RefRangeStart = 584124, RefRangeEnd = 584198, XrefRangeStart = 584120, XrefRangeEnd = 584124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x0005E0AC File Offset: 0x0005C2AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 584202, RefRangeEnd = 584203, XrefRangeStart = 584198, XrefRangeEnd = 584202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Restart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Stopwatch.NativeMethodInfoPtr_Restart_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0005E0F0 File Offset: 0x0005C2F0
		// Note: this type is marked as 'beforefieldinit'.
		static Stopwatch()
		{
			Il2CppClassPointerStore<Stopwatch>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "Stopwatch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr);
			Stopwatch.NativeFieldInfoPtr_Frequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, "Frequency");
			Stopwatch.NativeFieldInfoPtr_IsHighResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, "IsHighResolution");
			Stopwatch.NativeFieldInfoPtr_elapsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, "elapsed");
			Stopwatch.NativeFieldInfoPtr_started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, "started");
			Stopwatch.NativeFieldInfoPtr_is_running = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, "is_running");
			Stopwatch.NativeMethodInfoPtr_GetTimestamp_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665611);
			Stopwatch.NativeMethodInfoPtr_StartNew_Public_Static_Stopwatch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665612);
			Stopwatch.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665613);
			Stopwatch.NativeMethodInfoPtr_get_Elapsed_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665614);
			Stopwatch.NativeMethodInfoPtr_get_ElapsedMilliseconds_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665615);
			Stopwatch.NativeMethodInfoPtr_get_ElapsedTicks_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665616);
			Stopwatch.NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665617);
			Stopwatch.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665618);
			Stopwatch.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665619);
			Stopwatch.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665620);
			Stopwatch.NativeMethodInfoPtr_Restart_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Stopwatch>.NativeClassPtr, 100665621);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0000257C File Offset: 0x0000077C
		public Stopwatch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0005E260 File Offset: 0x0005C460
		// (set) Token: 0x06001233 RID: 4659 RVA: 0x0005E27E File Offset: 0x0005C47E
		public unsafe static long Frequency
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(Stopwatch.NativeFieldInfoPtr_Frequency, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Stopwatch.NativeFieldInfoPtr_Frequency, (void*)(&value));
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x0005E290 File Offset: 0x0005C490
		// (set) Token: 0x06001235 RID: 4661 RVA: 0x0005E2AE File Offset: 0x0005C4AE
		public unsafe static bool IsHighResolution
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Stopwatch.NativeFieldInfoPtr_IsHighResolution, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Stopwatch.NativeFieldInfoPtr_IsHighResolution, (void*)(&value));
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x0005E2C0 File Offset: 0x0005C4C0
		// (set) Token: 0x06001237 RID: 4663 RVA: 0x0005E2E8 File Offset: 0x0005C4E8
		public unsafe long elapsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stopwatch.NativeFieldInfoPtr_elapsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stopwatch.NativeFieldInfoPtr_elapsed)) = value;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x0005E30C File Offset: 0x0005C50C
		// (set) Token: 0x06001239 RID: 4665 RVA: 0x0005E334 File Offset: 0x0005C534
		public unsafe long started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stopwatch.NativeFieldInfoPtr_started);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stopwatch.NativeFieldInfoPtr_started)) = value;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x0005E358 File Offset: 0x0005C558
		// (set) Token: 0x0600123B RID: 4667 RVA: 0x0005E380 File Offset: 0x0005C580
		public unsafe bool is_running
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stopwatch.NativeFieldInfoPtr_is_running);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Stopwatch.NativeFieldInfoPtr_is_running)) = value;
			}
		}

		// Token: 0x04000E36 RID: 3638
		private static readonly IntPtr NativeFieldInfoPtr_Frequency;

		// Token: 0x04000E37 RID: 3639
		private static readonly IntPtr NativeFieldInfoPtr_IsHighResolution;

		// Token: 0x04000E38 RID: 3640
		private static readonly IntPtr NativeFieldInfoPtr_elapsed;

		// Token: 0x04000E39 RID: 3641
		private static readonly IntPtr NativeFieldInfoPtr_started;

		// Token: 0x04000E3A RID: 3642
		private static readonly IntPtr NativeFieldInfoPtr_is_running;

		// Token: 0x04000E3B RID: 3643
		private static readonly IntPtr NativeMethodInfoPtr_GetTimestamp_Public_Static_Int64_0;

		// Token: 0x04000E3C RID: 3644
		private static readonly IntPtr NativeMethodInfoPtr_StartNew_Public_Static_Stopwatch_0;

		// Token: 0x04000E3D RID: 3645
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E3E RID: 3646
		private static readonly IntPtr NativeMethodInfoPtr_get_Elapsed_Public_get_TimeSpan_0;

		// Token: 0x04000E3F RID: 3647
		private static readonly IntPtr NativeMethodInfoPtr_get_ElapsedMilliseconds_Public_get_Int64_0;

		// Token: 0x04000E40 RID: 3648
		private static readonly IntPtr NativeMethodInfoPtr_get_ElapsedTicks_Public_get_Int64_0;

		// Token: 0x04000E41 RID: 3649
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRunning_Public_get_Boolean_0;

		// Token: 0x04000E42 RID: 3650
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000E43 RID: 3651
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04000E44 RID: 3652
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x04000E45 RID: 3653
		private static readonly IntPtr NativeMethodInfoPtr_Restart_Public_Void_0;
	}
}
