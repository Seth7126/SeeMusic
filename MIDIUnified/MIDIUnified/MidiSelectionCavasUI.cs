using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x0200007D RID: 125
public class MidiSelectionCavasUI : MonoBehaviour
{
	// Token: 0x06000BD3 RID: 3027 RVA: 0x00034E68 File Offset: 0x00033068
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949667, XrefRangeEnd = 949672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnMidiShowHideClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionCavasUI.NativeMethodInfoPtr_OnMidiShowHideClick_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x00034EAC File Offset: 0x000330AC
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSelectionCavasUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSelectionCavasUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionCavasUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x00034EF8 File Offset: 0x000330F8
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSelectionCavasUI()
	{
		Il2CppClassPointerStore<MidiSelectionCavasUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSelectionCavasUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSelectionCavasUI>.NativeClassPtr);
		MidiSelectionCavasUI.NativeFieldInfoPtr_midiRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionCavasUI>.NativeClassPtr, "midiRT");
		MidiSelectionCavasUI.NativeMethodInfoPtr_OnMidiShowHideClick_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionCavasUI>.NativeClassPtr, 100664463);
		MidiSelectionCavasUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionCavasUI>.NativeClassPtr, 100664464);
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x00002160 File Offset: 0x00000360
	public MidiSelectionCavasUI(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00034F64 File Offset: 0x00033164
	// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00034F98 File Offset: 0x00033198
	public unsafe RectTransform midiRT
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionCavasUI.NativeFieldInfoPtr_midiRT);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionCavasUI.NativeFieldInfoPtr_midiRT), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040007FC RID: 2044
	private static readonly IntPtr NativeFieldInfoPtr_midiRT;

	// Token: 0x040007FD RID: 2045
	private static readonly IntPtr NativeMethodInfoPtr_OnMidiShowHideClick_Public_Void_0;

	// Token: 0x040007FE RID: 2046
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
