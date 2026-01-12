using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200000D RID: 13
public class BASS24TimeStretchingAndPitchShifting : MonoBehaviour
{
	// Token: 0x060000B4 RID: 180 RVA: 0x00004E00 File Offset: 0x00003000
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942351, XrefRangeEnd = 942355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00004E44 File Offset: 0x00003044
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942355, XrefRangeEnd = 942357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00004E88 File Offset: 0x00003088
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942357, XrefRangeEnd = 942360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnSpeedSliderChange()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_OnSpeedSliderChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00004ECC File Offset: 0x000030CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942360, XrefRangeEnd = 942363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnSemitoneSliderChange()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_OnSemitoneSliderChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00004F10 File Offset: 0x00003110
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942363, XrefRangeEnd = 942382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00004F54 File Offset: 0x00003154
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942382, XrefRangeEnd = 942387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BASS24TimeStretchingAndPitchShifting()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00004FA0 File Offset: 0x000031A0
	// Note: this type is marked as 'beforefieldinit'.
	static BASS24TimeStretchingAndPitchShifting()
	{
		Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "BASS24TimeStretchingAndPitchShifting");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr);
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_midiScript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "midiScript");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_speedSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "speedSlider");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_semitoneSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "semitoneSlider");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_speedText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "speedText");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_semitoneText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "semitoneText");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_playPauseText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "playPauseText");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_timeText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "timeText");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "t");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_dateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "dateTime");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "time");
		BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, "state");
		BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, 100663365);
		BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, 100663366);
		BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_OnSpeedSliderChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, 100663367);
		BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_OnSemitoneSliderChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, 100663368);
		BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, 100663369);
		BASS24TimeStretchingAndPitchShifting.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BASS24TimeStretchingAndPitchShifting>.NativeClassPtr, 100663370);
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00002160 File Offset: 0x00000360
	public BASS24TimeStretchingAndPitchShifting(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x060000BC RID: 188 RVA: 0x00005124 File Offset: 0x00003324
	// (set) Token: 0x060000BD RID: 189 RVA: 0x00005158 File Offset: 0x00003358
	public unsafe MidiSeqKaraokeScript midiScript
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_midiScript);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeScript>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_midiScript), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x060000BE RID: 190 RVA: 0x00005180 File Offset: 0x00003380
	// (set) Token: 0x060000BF RID: 191 RVA: 0x000051B4 File Offset: 0x000033B4
	public unsafe Slider speedSlider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_speedSlider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_speedSlider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x060000C0 RID: 192 RVA: 0x000051DC File Offset: 0x000033DC
	// (set) Token: 0x060000C1 RID: 193 RVA: 0x00005210 File Offset: 0x00003410
	public unsafe Slider semitoneSlider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_semitoneSlider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_semitoneSlider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005238 File Offset: 0x00003438
	// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000526C File Offset: 0x0000346C
	public unsafe Text speedText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_speedText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_speedText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005294 File Offset: 0x00003494
	// (set) Token: 0x060000C5 RID: 197 RVA: 0x000052C8 File Offset: 0x000034C8
	public unsafe Text semitoneText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_semitoneText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_semitoneText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x060000C6 RID: 198 RVA: 0x000052F0 File Offset: 0x000034F0
	// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005324 File Offset: 0x00003524
	public unsafe Text playPauseText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_playPauseText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_playPauseText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000534C File Offset: 0x0000354C
	// (set) Token: 0x060000C9 RID: 201 RVA: 0x00005380 File Offset: 0x00003580
	public unsafe Text timeText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_timeText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_timeText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x060000CA RID: 202 RVA: 0x000053A8 File Offset: 0x000035A8
	// (set) Token: 0x060000CB RID: 203 RVA: 0x000053D0 File Offset: 0x000035D0
	public unsafe TimeSpan t
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_t);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_t)) = value;
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x060000CC RID: 204 RVA: 0x000053F4 File Offset: 0x000035F4
	// (set) Token: 0x060000CD RID: 205 RVA: 0x0000541C File Offset: 0x0000361C
	public unsafe DateTime dateTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_dateTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_dateTime)) = value;
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060000CE RID: 206 RVA: 0x00005440 File Offset: 0x00003640
	// (set) Token: 0x060000CF RID: 207 RVA: 0x00005469 File Offset: 0x00003669
	public unsafe string time
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_time);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_time), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005490 File Offset: 0x00003690
	// (set) Token: 0x060000D1 RID: 209 RVA: 0x000054B8 File Offset: 0x000036B8
	public unsafe MidiSeqStates state
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_state);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BASS24TimeStretchingAndPitchShifting.NativeFieldInfoPtr_state)) = value;
		}
	}

	// Token: 0x04000071 RID: 113
	private static readonly IntPtr NativeFieldInfoPtr_midiScript;

	// Token: 0x04000072 RID: 114
	private static readonly IntPtr NativeFieldInfoPtr_speedSlider;

	// Token: 0x04000073 RID: 115
	private static readonly IntPtr NativeFieldInfoPtr_semitoneSlider;

	// Token: 0x04000074 RID: 116
	private static readonly IntPtr NativeFieldInfoPtr_speedText;

	// Token: 0x04000075 RID: 117
	private static readonly IntPtr NativeFieldInfoPtr_semitoneText;

	// Token: 0x04000076 RID: 118
	private static readonly IntPtr NativeFieldInfoPtr_playPauseText;

	// Token: 0x04000077 RID: 119
	private static readonly IntPtr NativeFieldInfoPtr_timeText;

	// Token: 0x04000078 RID: 120
	private static readonly IntPtr NativeFieldInfoPtr_t;

	// Token: 0x04000079 RID: 121
	private static readonly IntPtr NativeFieldInfoPtr_dateTime;

	// Token: 0x0400007A RID: 122
	private static readonly IntPtr NativeFieldInfoPtr_time;

	// Token: 0x0400007B RID: 123
	private static readonly IntPtr NativeFieldInfoPtr_state;

	// Token: 0x0400007C RID: 124
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

	// Token: 0x0400007D RID: 125
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

	// Token: 0x0400007E RID: 126
	private static readonly IntPtr NativeMethodInfoPtr_OnSpeedSliderChange_Public_Void_0;

	// Token: 0x0400007F RID: 127
	private static readonly IntPtr NativeMethodInfoPtr_OnSemitoneSliderChange_Public_Void_0;

	// Token: 0x04000080 RID: 128
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000081 RID: 129
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
