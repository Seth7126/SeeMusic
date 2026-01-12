using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200007C RID: 124
public class MidiInstrumentUI : MonoBehaviour
{
	// Token: 0x06000BC9 RID: 3017 RVA: 0x00034BF0 File Offset: 0x00032DF0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949604, XrefRangeEnd = 949625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstrumentUI.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BCA RID: 3018 RVA: 0x00034C34 File Offset: 0x00032E34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949625, XrefRangeEnd = 949660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnInstrumentChange()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstrumentUI.NativeMethodInfoPtr_OnInstrumentChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x00034C78 File Offset: 0x00032E78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949660, XrefRangeEnd = 949667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnChannelChange()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstrumentUI.NativeMethodInfoPtr_OnChannelChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x00034CBC File Offset: 0x00032EBC
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiInstrumentUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstrumentUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x00034D08 File Offset: 0x00032F08
	// Note: this type is marked as 'beforefieldinit'.
	static MidiInstrumentUI()
	{
		Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiInstrumentUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr);
		MidiInstrumentUI.NativeFieldInfoPtr_channelDropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr, "channelDropdown");
		MidiInstrumentUI.NativeFieldInfoPtr_instrumentDropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr, "instrumentDropdown");
		MidiInstrumentUI.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr, 100664459);
		MidiInstrumentUI.NativeMethodInfoPtr_OnInstrumentChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr, 100664460);
		MidiInstrumentUI.NativeMethodInfoPtr_OnChannelChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr, 100664461);
		MidiInstrumentUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstrumentUI>.NativeClassPtr, 100664462);
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x00002160 File Offset: 0x00000360
	public MidiInstrumentUI(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00034DB0 File Offset: 0x00032FB0
	// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x00034DE4 File Offset: 0x00032FE4
	public unsafe Dropdown channelDropdown
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstrumentUI.NativeFieldInfoPtr_channelDropdown);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dropdown>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstrumentUI.NativeFieldInfoPtr_channelDropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00034E0C File Offset: 0x0003300C
	// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00034E40 File Offset: 0x00033040
	public unsafe Dropdown instrumentDropdown
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstrumentUI.NativeFieldInfoPtr_instrumentDropdown);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dropdown>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstrumentUI.NativeFieldInfoPtr_instrumentDropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040007F6 RID: 2038
	private static readonly IntPtr NativeFieldInfoPtr_channelDropdown;

	// Token: 0x040007F7 RID: 2039
	private static readonly IntPtr NativeFieldInfoPtr_instrumentDropdown;

	// Token: 0x040007F8 RID: 2040
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040007F9 RID: 2041
	private static readonly IntPtr NativeMethodInfoPtr_OnInstrumentChange_Public_Void_0;

	// Token: 0x040007FA RID: 2042
	private static readonly IntPtr NativeMethodInfoPtr_OnChannelChange_Public_Void_0;

	// Token: 0x040007FB RID: 2043
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
