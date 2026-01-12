using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class TimeKeeper : MonoBehaviour
{
	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00029140 File Offset: 0x00027340
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0002918C File Offset: 0x0002738C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947715, XrefRangeEnd = 947719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x000291E8 File Offset: 0x000273E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947719, XrefRangeEnd = 947723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x00029244 File Offset: 0x00027444
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947723, XrefRangeEnd = 947744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x00029288 File Offset: 0x00027488
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947744, XrefRangeEnd = 947755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_OnBeat(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_add_OnBeat_Public_Static_add_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x000292D4 File Offset: 0x000274D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947755, XrefRangeEnd = 947766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_OnBeat(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_remove_OnBeat_Public_Static_rem_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00029320 File Offset: 0x00027520
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947766, XrefRangeEnd = 947777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_OnStart(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_add_OnStart_Public_Static_add_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0002936C File Offset: 0x0002756C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947777, XrefRangeEnd = 947788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_OnStart(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_remove_OnStart_Public_Static_rem_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x000293B8 File Offset: 0x000275B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947788, XrefRangeEnd = 947799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_OnStop(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_add_OnStop_Public_Static_add_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x00029404 File Offset: 0x00027604
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947799, XrefRangeEnd = 947810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_OnStop(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_remove_OnStop_Public_Static_rem_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x00029450 File Offset: 0x00027650
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947810, XrefRangeEnd = 947821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_OnChange(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_add_OnChange_Public_Static_add_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0002949C File Offset: 0x0002769C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947821, XrefRangeEnd = 947832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_OnChange(TimeKeeperBeatDelegate value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_remove_OnChange_Public_Static_rem_Void_TimeKeeperBeatDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x000294E8 File Offset: 0x000276E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947832, XrefRangeEnd = 947833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int BeatsPerMinuteToMS(int beatsPerMinute)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beatsPerMinute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_BeatsPerMinuteToMS_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x0002953C File Offset: 0x0002773C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int MSToBeatsPerMinute(int ms)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref ms;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_MSToBeatsPerMinute_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x00029590 File Offset: 0x00027790
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947833, XrefRangeEnd = 947837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetTimeInterval()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_GetTimeInterval_Public_Static_Single_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x000295D4 File Offset: 0x000277D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947837, XrefRangeEnd = 947844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetBeats(int aBeatsNumerator)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aBeatsNumerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_SetBeats_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x0002961C File Offset: 0x0002781C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947844, XrefRangeEnd = 947852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsRunning()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_IsRunning_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x00029660 File Offset: 0x00027860
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947852, XrefRangeEnd = 947862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetBeatsPerMinute(int aBeatsPerMinute)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aBeatsPerMinute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_SetBeatsPerMinute_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x000296A8 File Offset: 0x000278A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947862, XrefRangeEnd = 947927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Start(int aBeatsNumerator, int aBeatsDenominator, int aBeatsPerMinute)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aBeatsNumerator;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aBeatsDenominator;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aBeatsPerMinute;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_Start_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00029714 File Offset: 0x00027914
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947927, XrefRangeEnd = 947950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Stop()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_Stop_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x00029748 File Offset: 0x00027948
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947950, XrefRangeEnd = 947962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void OnInternalTimer()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_OnInternalTimer_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x0002977C File Offset: 0x0002797C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 947966, RefRangeEnd = 947967, XrefRangeStart = 947962, XrefRangeEnd = 947966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void BeatEvent(int aBeat, int aBeatsNumerator, int aBeatsDenominator)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aBeat;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aBeatsNumerator;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aBeatsDenominator;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_BeatEvent_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x000297E8 File Offset: 0x000279E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947967, XrefRangeEnd = 947986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayBeat(int aBeat)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aBeat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr_PlayBeat_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x00029830 File Offset: 0x00027A30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947986, XrefRangeEnd = 947991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TimeKeeper()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeKeeper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0002987C File Offset: 0x00027A7C
	// Note: this type is marked as 'beforefieldinit'.
	static TimeKeeper()
	{
		Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "TimeKeeper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr);
		TimeKeeper.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "id");
		TimeKeeper.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "ShortMessageEvent");
		TimeKeeper.NativeFieldInfoPtr_msElapsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "msElapsed");
		TimeKeeper.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "singleton");
		TimeKeeper.NativeFieldInfoPtr_beat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "beat");
		TimeKeeper.NativeFieldInfoPtr_beatsNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "beatsNumerator");
		TimeKeeper.NativeFieldInfoPtr_beatsDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "beatsDenominator");
		TimeKeeper.NativeFieldInfoPtr_beatsPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "beatsPerMinute");
		TimeKeeper.NativeFieldInfoPtr_upBeatVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "upBeatVolume");
		TimeKeeper.NativeFieldInfoPtr_downBeatVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "downBeatVolume");
		TimeKeeper.NativeFieldInfoPtr_ms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "ms");
		TimeKeeper.NativeFieldInfoPtr_OnBeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "OnBeat");
		TimeKeeper.NativeFieldInfoPtr_OnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "OnStart");
		TimeKeeper.NativeFieldInfoPtr_OnStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "OnStop");
		TimeKeeper.NativeFieldInfoPtr_OnChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, "OnChange");
		TimeKeeper.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664225);
		TimeKeeper.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664226);
		TimeKeeper.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664227);
		TimeKeeper.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664228);
		TimeKeeper.NativeMethodInfoPtr_add_OnBeat_Public_Static_add_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664229);
		TimeKeeper.NativeMethodInfoPtr_remove_OnBeat_Public_Static_rem_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664230);
		TimeKeeper.NativeMethodInfoPtr_add_OnStart_Public_Static_add_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664231);
		TimeKeeper.NativeMethodInfoPtr_remove_OnStart_Public_Static_rem_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664232);
		TimeKeeper.NativeMethodInfoPtr_add_OnStop_Public_Static_add_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664233);
		TimeKeeper.NativeMethodInfoPtr_remove_OnStop_Public_Static_rem_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664234);
		TimeKeeper.NativeMethodInfoPtr_add_OnChange_Public_Static_add_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664235);
		TimeKeeper.NativeMethodInfoPtr_remove_OnChange_Public_Static_rem_Void_TimeKeeperBeatDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664236);
		TimeKeeper.NativeMethodInfoPtr_BeatsPerMinuteToMS_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664237);
		TimeKeeper.NativeMethodInfoPtr_MSToBeatsPerMinute_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664238);
		TimeKeeper.NativeMethodInfoPtr_GetTimeInterval_Public_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664239);
		TimeKeeper.NativeMethodInfoPtr_SetBeats_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664240);
		TimeKeeper.NativeMethodInfoPtr_IsRunning_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664241);
		TimeKeeper.NativeMethodInfoPtr_SetBeatsPerMinute_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664242);
		TimeKeeper.NativeMethodInfoPtr_Start_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664243);
		TimeKeeper.NativeMethodInfoPtr_Stop_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664244);
		TimeKeeper.NativeMethodInfoPtr_OnInternalTimer_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664245);
		TimeKeeper.NativeMethodInfoPtr_BeatEvent_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664246);
		TimeKeeper.NativeMethodInfoPtr_PlayBeat_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664247);
		TimeKeeper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeKeeper>.NativeClassPtr, 100664248);
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x00002160 File Offset: 0x00000360
	public TimeKeeper(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x060008ED RID: 2285 RVA: 0x00029BB8 File Offset: 0x00027DB8
	// (set) Token: 0x060008EE RID: 2286 RVA: 0x00029BE1 File Offset: 0x00027DE1
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeKeeper.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeKeeper.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x060008EF RID: 2287 RVA: 0x00029C08 File Offset: 0x00027E08
	// (set) Token: 0x060008F0 RID: 2288 RVA: 0x00029C3C File Offset: 0x00027E3C
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeKeeper.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeKeeper.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x060008F1 RID: 2289 RVA: 0x00029C64 File Offset: 0x00027E64
	// (set) Token: 0x060008F2 RID: 2290 RVA: 0x00029C8C File Offset: 0x00027E8C
	public unsafe float msElapsed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeKeeper.NativeFieldInfoPtr_msElapsed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeKeeper.NativeFieldInfoPtr_msElapsed)) = value;
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00029CB0 File Offset: 0x00027EB0
	// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00029CDB File Offset: 0x00027EDB
	public unsafe static TimeKeeper singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeKeeper>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00029CF0 File Offset: 0x00027EF0
	// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00029D0E File Offset: 0x00027F0E
	public unsafe static int beat
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_beat, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_beat, (void*)(&value));
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00029D20 File Offset: 0x00027F20
	// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00029D3E File Offset: 0x00027F3E
	public unsafe static int beatsNumerator
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_beatsNumerator, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_beatsNumerator, (void*)(&value));
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00029D50 File Offset: 0x00027F50
	// (set) Token: 0x060008FA RID: 2298 RVA: 0x00029D6E File Offset: 0x00027F6E
	public unsafe static int beatsDenominator
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_beatsDenominator, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_beatsDenominator, (void*)(&value));
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x060008FB RID: 2299 RVA: 0x00029D80 File Offset: 0x00027F80
	// (set) Token: 0x060008FC RID: 2300 RVA: 0x00029D9E File Offset: 0x00027F9E
	public unsafe static int beatsPerMinute
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_beatsPerMinute, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_beatsPerMinute, (void*)(&value));
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x060008FD RID: 2301 RVA: 0x00029DB0 File Offset: 0x00027FB0
	// (set) Token: 0x060008FE RID: 2302 RVA: 0x00029DCE File Offset: 0x00027FCE
	public unsafe static int upBeatVolume
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_upBeatVolume, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_upBeatVolume, (void*)(&value));
		}
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x060008FF RID: 2303 RVA: 0x00029DE0 File Offset: 0x00027FE0
	// (set) Token: 0x06000900 RID: 2304 RVA: 0x00029DFE File Offset: 0x00027FFE
	public unsafe static int downBeatVolume
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_downBeatVolume, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_downBeatVolume, (void*)(&value));
		}
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06000901 RID: 2305 RVA: 0x00029E10 File Offset: 0x00028010
	// (set) Token: 0x06000902 RID: 2306 RVA: 0x00029E2E File Offset: 0x0002802E
	public unsafe static int ms
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_ms, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_ms, (void*)(&value));
		}
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06000903 RID: 2307 RVA: 0x00029E40 File Offset: 0x00028040
	// (set) Token: 0x06000904 RID: 2308 RVA: 0x00029E6B File Offset: 0x0002806B
	public unsafe static TimeKeeperBeatDelegate OnBeat
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_OnBeat, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeKeeperBeatDelegate>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_OnBeat, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06000905 RID: 2309 RVA: 0x00029E80 File Offset: 0x00028080
	// (set) Token: 0x06000906 RID: 2310 RVA: 0x00029EAB File Offset: 0x000280AB
	public unsafe static TimeKeeperBeatDelegate OnStart
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_OnStart, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeKeeperBeatDelegate>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_OnStart, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06000907 RID: 2311 RVA: 0x00029EC0 File Offset: 0x000280C0
	// (set) Token: 0x06000908 RID: 2312 RVA: 0x00029EEB File Offset: 0x000280EB
	public unsafe static TimeKeeperBeatDelegate OnStop
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_OnStop, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeKeeperBeatDelegate>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_OnStop, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06000909 RID: 2313 RVA: 0x00029F00 File Offset: 0x00028100
	// (set) Token: 0x0600090A RID: 2314 RVA: 0x00029F2B File Offset: 0x0002812B
	public unsafe static TimeKeeperBeatDelegate OnChange
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(TimeKeeper.NativeFieldInfoPtr_OnChange, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeKeeperBeatDelegate>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(TimeKeeper.NativeFieldInfoPtr_OnChange, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400061B RID: 1563
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x0400061C RID: 1564
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x0400061D RID: 1565
	private static readonly IntPtr NativeFieldInfoPtr_msElapsed;

	// Token: 0x0400061E RID: 1566
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x0400061F RID: 1567
	private static readonly IntPtr NativeFieldInfoPtr_beat;

	// Token: 0x04000620 RID: 1568
	private static readonly IntPtr NativeFieldInfoPtr_beatsNumerator;

	// Token: 0x04000621 RID: 1569
	private static readonly IntPtr NativeFieldInfoPtr_beatsDenominator;

	// Token: 0x04000622 RID: 1570
	private static readonly IntPtr NativeFieldInfoPtr_beatsPerMinute;

	// Token: 0x04000623 RID: 1571
	private static readonly IntPtr NativeFieldInfoPtr_upBeatVolume;

	// Token: 0x04000624 RID: 1572
	private static readonly IntPtr NativeFieldInfoPtr_downBeatVolume;

	// Token: 0x04000625 RID: 1573
	private static readonly IntPtr NativeFieldInfoPtr_ms;

	// Token: 0x04000626 RID: 1574
	private static readonly IntPtr NativeFieldInfoPtr_OnBeat;

	// Token: 0x04000627 RID: 1575
	private static readonly IntPtr NativeFieldInfoPtr_OnStart;

	// Token: 0x04000628 RID: 1576
	private static readonly IntPtr NativeFieldInfoPtr_OnStop;

	// Token: 0x04000629 RID: 1577
	private static readonly IntPtr NativeFieldInfoPtr_OnChange;

	// Token: 0x0400062A RID: 1578
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x0400062B RID: 1579
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x0400062C RID: 1580
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x0400062D RID: 1581
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x0400062E RID: 1582
	private static readonly IntPtr NativeMethodInfoPtr_add_OnBeat_Public_Static_add_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x0400062F RID: 1583
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnBeat_Public_Static_rem_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000630 RID: 1584
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStart_Public_Static_add_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000631 RID: 1585
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStart_Public_Static_rem_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000632 RID: 1586
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_Static_add_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000633 RID: 1587
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_Static_rem_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000634 RID: 1588
	private static readonly IntPtr NativeMethodInfoPtr_add_OnChange_Public_Static_add_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000635 RID: 1589
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnChange_Public_Static_rem_Void_TimeKeeperBeatDelegate_0;

	// Token: 0x04000636 RID: 1590
	private static readonly IntPtr NativeMethodInfoPtr_BeatsPerMinuteToMS_Public_Static_Int32_Int32_0;

	// Token: 0x04000637 RID: 1591
	private static readonly IntPtr NativeMethodInfoPtr_MSToBeatsPerMinute_Public_Static_Int32_Int32_0;

	// Token: 0x04000638 RID: 1592
	private static readonly IntPtr NativeMethodInfoPtr_GetTimeInterval_Public_Static_Single_0;

	// Token: 0x04000639 RID: 1593
	private static readonly IntPtr NativeMethodInfoPtr_SetBeats_Public_Static_Void_Int32_0;

	// Token: 0x0400063A RID: 1594
	private static readonly IntPtr NativeMethodInfoPtr_IsRunning_Public_Static_Boolean_0;

	// Token: 0x0400063B RID: 1595
	private static readonly IntPtr NativeMethodInfoPtr_SetBeatsPerMinute_Public_Static_Void_Int32_0;

	// Token: 0x0400063C RID: 1596
	private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Void_Int32_Int32_Int32_0;

	// Token: 0x0400063D RID: 1597
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_0;

	// Token: 0x0400063E RID: 1598
	private static readonly IntPtr NativeMethodInfoPtr_OnInternalTimer_Private_Static_Void_0;

	// Token: 0x0400063F RID: 1599
	private static readonly IntPtr NativeMethodInfoPtr_BeatEvent_Public_Static_Void_Int32_Int32_Int32_0;

	// Token: 0x04000640 RID: 1600
	private static readonly IntPtr NativeMethodInfoPtr_PlayBeat_Public_Static_Void_Int32_0;

	// Token: 0x04000641 RID: 1601
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
