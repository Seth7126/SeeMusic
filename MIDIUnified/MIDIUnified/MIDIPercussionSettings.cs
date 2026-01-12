using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x0200006D RID: 109
public class MIDIPercussionSettings : Settings<MIDIPercussionSettings>
{
	// Token: 0x06000ABC RID: 2748 RVA: 0x000314E8 File Offset: 0x0002F6E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949365, XrefRangeEnd = 949408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitBeforeSceneLoad()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_InitBeforeSceneLoad_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x0003151C File Offset: 0x0002F71C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949408, XrefRangeEnd = 949412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitAfterSceneLoad()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_InitAfterSceneLoad_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x00031550 File Offset: 0x0002F750
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 949448, RefRangeEnd = 949449, XrefRangeStart = 949412, XrefRangeEnd = 949448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void InitPercussion()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_InitPercussion_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x00031584 File Offset: 0x0002F784
	[CallerCount(0)]
	public unsafe AudioClip GetAudioClipInternal(PercussionEnum percussionEnum)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref percussionEnum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_GetAudioClipInternal_Private_AudioClip_PercussionEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x000315EC File Offset: 0x0002F7EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949449, XrefRangeEnd = 949453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioClip GetAudioClip(PercussionEnum percussionEnum)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref percussionEnum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_PercussionEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00031654 File Offset: 0x0002F854
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949453, XrefRangeEnd = 949454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PercussionEnum GetPercussionEnum(BeatType beatType)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beatType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_GetPercussionEnum_Public_Static_PercussionEnum_BeatType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x000316A8 File Offset: 0x0002F8A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949454, XrefRangeEnd = 949455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetPercussionVolume(BeatType beatType)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beatType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_GetPercussionVolume_Public_Static_Single_BeatType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x000316FC File Offset: 0x0002F8FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949455, XrefRangeEnd = 949456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int GetPercussionAttack(BeatType beatType)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beatType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr_GetPercussionAttack_Public_Static_Int32_BeatType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x00031750 File Offset: 0x0002F950
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949456, XrefRangeEnd = 949467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDIPercussionSettings()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussionSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x0003179C File Offset: 0x0002F99C
	// Note: this type is marked as 'beforefieldinit'.
	static MIDIPercussionSettings()
	{
		Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDIPercussionSettings");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr);
		MIDIPercussionSettings.NativeFieldInfoPtr_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "initialize");
		MIDIPercussionSettings.NativeFieldInfoPtr_maxScheduledUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "maxScheduledUnits");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeHeavy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeHeavy");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeHeavyVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeHeavyVolume");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeLight");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeLightVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeLightVolume");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeSubdivision");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivisionVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeSubdivisionVolume");
		MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivisionsEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "metronomeSubdivisionsEnabled");
		MIDIPercussionSettings.NativeFieldInfoPtr_rhythm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "rhythm");
		MIDIPercussionSettings.NativeFieldInfoPtr_rhythmVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "rhythmVolume");
		MIDIPercussionSettings.NativeFieldInfoPtr_percussionClips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "percussionClips");
		MIDIPercussionSettings.NativeFieldInfoPtr__percussionClips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, "_percussionClips");
		MIDIPercussionSettings.NativeMethodInfoPtr_InitBeforeSceneLoad_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664429);
		MIDIPercussionSettings.NativeMethodInfoPtr_InitAfterSceneLoad_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664430);
		MIDIPercussionSettings.NativeMethodInfoPtr_InitPercussion_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664431);
		MIDIPercussionSettings.NativeMethodInfoPtr_GetAudioClipInternal_Private_AudioClip_PercussionEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664432);
		MIDIPercussionSettings.NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_PercussionEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664433);
		MIDIPercussionSettings.NativeMethodInfoPtr_GetPercussionEnum_Public_Static_PercussionEnum_BeatType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664434);
		MIDIPercussionSettings.NativeMethodInfoPtr_GetPercussionVolume_Public_Static_Single_BeatType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664435);
		MIDIPercussionSettings.NativeMethodInfoPtr_GetPercussionAttack_Public_Static_Int32_BeatType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664436);
		MIDIPercussionSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussionSettings>.NativeClassPtr, 100664437);
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00031984 File Offset: 0x0002FB84
	public MIDIPercussionSettings(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00031990 File Offset: 0x0002FB90
	// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x000319B8 File Offset: 0x0002FBB8
	public unsafe bool initialize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_initialize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_initialize)) = value;
		}
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x000319DC File Offset: 0x0002FBDC
	// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00031A04 File Offset: 0x0002FC04
	public unsafe int maxScheduledUnits
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_maxScheduledUnits);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_maxScheduledUnits)) = value;
		}
	}

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00031A28 File Offset: 0x0002FC28
	// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00031A50 File Offset: 0x0002FC50
	public unsafe PercussionEnum metronomeHeavy
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeHeavy);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeHeavy)) = value;
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00031A74 File Offset: 0x0002FC74
	// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00031A9C File Offset: 0x0002FC9C
	public unsafe float metronomeHeavyVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeHeavyVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeHeavyVolume)) = value;
		}
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00031AC0 File Offset: 0x0002FCC0
	// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00031AE8 File Offset: 0x0002FCE8
	public unsafe PercussionEnum metronomeLight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeLight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeLight)) = value;
		}
	}

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00031B0C File Offset: 0x0002FD0C
	// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00031B34 File Offset: 0x0002FD34
	public unsafe float metronomeLightVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeLightVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeLightVolume)) = value;
		}
	}

	// Token: 0x17000375 RID: 885
	// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00031B58 File Offset: 0x0002FD58
	// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x00031B80 File Offset: 0x0002FD80
	public unsafe PercussionEnum metronomeSubdivision
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivision);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivision)) = value;
		}
	}

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x00031BA4 File Offset: 0x0002FDA4
	// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x00031BCC File Offset: 0x0002FDCC
	public unsafe float metronomeSubdivisionVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivisionVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivisionVolume)) = value;
		}
	}

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00031BF0 File Offset: 0x0002FDF0
	// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00031C18 File Offset: 0x0002FE18
	public unsafe bool metronomeSubdivisionsEnabled
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivisionsEnabled);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_metronomeSubdivisionsEnabled)) = value;
		}
	}

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00031C3C File Offset: 0x0002FE3C
	// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00031C64 File Offset: 0x0002FE64
	public unsafe PercussionEnum rhythm
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_rhythm);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_rhythm)) = value;
		}
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00031C88 File Offset: 0x0002FE88
	// (set) Token: 0x06000ADC RID: 2780 RVA: 0x00031CB0 File Offset: 0x0002FEB0
	public unsafe float rhythmVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_rhythmVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_rhythmVolume)) = value;
		}
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00031CD4 File Offset: 0x0002FED4
	// (set) Token: 0x06000ADE RID: 2782 RVA: 0x00031D08 File Offset: 0x0002FF08
	public unsafe Il2CppReferenceArray<AudioClip> percussionClips
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_percussionClips);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AudioClip>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr_percussionClips), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00031D30 File Offset: 0x0002FF30
	// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00031D64 File Offset: 0x0002FF64
	public unsafe SortedDictionary<PercussionEnum, AudioClip> _percussionClips
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr__percussionClips);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortedDictionary<PercussionEnum, AudioClip>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussionSettings.NativeFieldInfoPtr__percussionClips), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000760 RID: 1888
	private static readonly IntPtr NativeFieldInfoPtr_initialize;

	// Token: 0x04000761 RID: 1889
	private static readonly IntPtr NativeFieldInfoPtr_maxScheduledUnits;

	// Token: 0x04000762 RID: 1890
	private static readonly IntPtr NativeFieldInfoPtr_metronomeHeavy;

	// Token: 0x04000763 RID: 1891
	private static readonly IntPtr NativeFieldInfoPtr_metronomeHeavyVolume;

	// Token: 0x04000764 RID: 1892
	private static readonly IntPtr NativeFieldInfoPtr_metronomeLight;

	// Token: 0x04000765 RID: 1893
	private static readonly IntPtr NativeFieldInfoPtr_metronomeLightVolume;

	// Token: 0x04000766 RID: 1894
	private static readonly IntPtr NativeFieldInfoPtr_metronomeSubdivision;

	// Token: 0x04000767 RID: 1895
	private static readonly IntPtr NativeFieldInfoPtr_metronomeSubdivisionVolume;

	// Token: 0x04000768 RID: 1896
	private static readonly IntPtr NativeFieldInfoPtr_metronomeSubdivisionsEnabled;

	// Token: 0x04000769 RID: 1897
	private static readonly IntPtr NativeFieldInfoPtr_rhythm;

	// Token: 0x0400076A RID: 1898
	private static readonly IntPtr NativeFieldInfoPtr_rhythmVolume;

	// Token: 0x0400076B RID: 1899
	private static readonly IntPtr NativeFieldInfoPtr_percussionClips;

	// Token: 0x0400076C RID: 1900
	private static readonly IntPtr NativeFieldInfoPtr__percussionClips;

	// Token: 0x0400076D RID: 1901
	private static readonly IntPtr NativeMethodInfoPtr_InitBeforeSceneLoad_Private_Static_Void_0;

	// Token: 0x0400076E RID: 1902
	private static readonly IntPtr NativeMethodInfoPtr_InitAfterSceneLoad_Private_Static_Void_0;

	// Token: 0x0400076F RID: 1903
	private static readonly IntPtr NativeMethodInfoPtr_InitPercussion_Public_Static_Void_0;

	// Token: 0x04000770 RID: 1904
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioClipInternal_Private_AudioClip_PercussionEnum_0;

	// Token: 0x04000771 RID: 1905
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_PercussionEnum_0;

	// Token: 0x04000772 RID: 1906
	private static readonly IntPtr NativeMethodInfoPtr_GetPercussionEnum_Public_Static_PercussionEnum_BeatType_0;

	// Token: 0x04000773 RID: 1907
	private static readonly IntPtr NativeMethodInfoPtr_GetPercussionVolume_Public_Static_Single_BeatType_0;

	// Token: 0x04000774 RID: 1908
	private static readonly IntPtr NativeMethodInfoPtr_GetPercussionAttack_Public_Static_Int32_BeatType_0;

	// Token: 0x04000775 RID: 1909
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
