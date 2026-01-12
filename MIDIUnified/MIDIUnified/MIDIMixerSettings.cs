using System;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Audio;

// Token: 0x0200006C RID: 108
public class MIDIMixerSettings : Settings<MIDIMixerSettings>
{
	// Token: 0x06000AAF RID: 2735 RVA: 0x0003121C File Offset: 0x0002F41C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949362, XrefRangeEnd = 949365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDIMixerSettings()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIMixerSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x00031268 File Offset: 0x0002F468
	// Note: this type is marked as 'beforefieldinit'.
	static MIDIMixerSettings()
	{
		Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDIMixerSettings");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr);
		MIDIMixerSettings.NativeFieldInfoPtr_mixer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr, "mixer");
		MIDIMixerSettings.NativeFieldInfoPtr_metronome = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr, "metronome");
		MIDIMixerSettings.NativeFieldInfoPtr_microphone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr, "microphone");
		MIDIMixerSettings.NativeFieldInfoPtr_accompaniment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr, "accompaniment");
		MIDIMixerSettings.NativeFieldInfoPtr_instrument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr, "instrument");
		MIDIMixerSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIMixerSettings>.NativeClassPtr, 100664428);
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x00031310 File Offset: 0x0002F510
	public MIDIMixerSettings(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0003131C File Offset: 0x0002F51C
	// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x00031350 File Offset: 0x0002F550
	public unsafe AudioMixer mixer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_mixer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_mixer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00031378 File Offset: 0x0002F578
	// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x000313AC File Offset: 0x0002F5AC
	public unsafe AudioMixerGroup metronome
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_metronome);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_metronome), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x000313D4 File Offset: 0x0002F5D4
	// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x00031408 File Offset: 0x0002F608
	public unsafe AudioMixerGroup microphone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_microphone);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_microphone), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00031430 File Offset: 0x0002F630
	// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x00031464 File Offset: 0x0002F664
	public unsafe AudioMixerGroup accompaniment
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_accompaniment);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_accompaniment), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06000ABA RID: 2746 RVA: 0x0003148C File Offset: 0x0002F68C
	// (set) Token: 0x06000ABB RID: 2747 RVA: 0x000314C0 File Offset: 0x0002F6C0
	public unsafe AudioMixerGroup instrument
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_instrument);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIMixerSettings.NativeFieldInfoPtr_instrument), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400075A RID: 1882
	private static readonly IntPtr NativeFieldInfoPtr_mixer;

	// Token: 0x0400075B RID: 1883
	private static readonly IntPtr NativeFieldInfoPtr_metronome;

	// Token: 0x0400075C RID: 1884
	private static readonly IntPtr NativeFieldInfoPtr_microphone;

	// Token: 0x0400075D RID: 1885
	private static readonly IntPtr NativeFieldInfoPtr_accompaniment;

	// Token: 0x0400075E RID: 1886
	private static readonly IntPtr NativeFieldInfoPtr_instrument;

	// Token: 0x0400075F RID: 1887
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
