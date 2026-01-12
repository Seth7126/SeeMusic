using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000081 RID: 129
public class MidiSelectionUIDeviceButton : MonoBehaviour
{
	// Token: 0x06000C2B RID: 3115 RVA: 0x000363C8 File Offset: 0x000345C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949942, XrefRangeEnd = 949944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnClick()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUIDeviceButton.NativeMethodInfoPtr_OnClick_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x0003640C File Offset: 0x0003460C
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSelectionUIDeviceButton()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUIDeviceButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00036458 File Offset: 0x00034658
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSelectionUIDeviceButton()
	{
		Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSelectionUIDeviceButton");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr);
		MidiSelectionUIDeviceButton.NativeFieldInfoPtr_midiSelectionUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, "midiSelectionUI");
		MidiSelectionUIDeviceButton.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, "device");
		MidiSelectionUIDeviceButton.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, "text");
		MidiSelectionUIDeviceButton.NativeFieldInfoPtr_image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, "image");
		MidiSelectionUIDeviceButton.NativeFieldInfoPtr_connected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, "connected");
		MidiSelectionUIDeviceButton.NativeMethodInfoPtr_OnClick_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, 100664490);
		MidiSelectionUIDeviceButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUIDeviceButton>.NativeClassPtr, 100664491);
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x00002160 File Offset: 0x00000360
	public MidiSelectionUIDeviceButton(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06000C2F RID: 3119 RVA: 0x00036514 File Offset: 0x00034714
	// (set) Token: 0x06000C30 RID: 3120 RVA: 0x00036548 File Offset: 0x00034748
	public unsafe MidiSelectionUI midiSelectionUI
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_midiSelectionUI);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSelectionUI>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_midiSelectionUI), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06000C31 RID: 3121 RVA: 0x00036570 File Offset: 0x00034770
	// (set) Token: 0x06000C32 RID: 3122 RVA: 0x00036598 File Offset: 0x00034798
	public unsafe MidiSelectionUIDeviceButton.Device device
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_device);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_device)) = value;
		}
	}

	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06000C33 RID: 3123 RVA: 0x000365BC File Offset: 0x000347BC
	// (set) Token: 0x06000C34 RID: 3124 RVA: 0x000365F0 File Offset: 0x000347F0
	public unsafe Text text
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_text);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_text), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06000C35 RID: 3125 RVA: 0x00036618 File Offset: 0x00034818
	// (set) Token: 0x06000C36 RID: 3126 RVA: 0x0003664C File Offset: 0x0003484C
	public unsafe Image image
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_image);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_image), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00036674 File Offset: 0x00034874
	// (set) Token: 0x06000C38 RID: 3128 RVA: 0x0003669C File Offset: 0x0003489C
	public unsafe bool connected
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_connected);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUIDeviceButton.NativeFieldInfoPtr_connected)) = value;
		}
	}

	// Token: 0x04000831 RID: 2097
	private static readonly IntPtr NativeFieldInfoPtr_midiSelectionUI;

	// Token: 0x04000832 RID: 2098
	private static readonly IntPtr NativeFieldInfoPtr_device;

	// Token: 0x04000833 RID: 2099
	private static readonly IntPtr NativeFieldInfoPtr_text;

	// Token: 0x04000834 RID: 2100
	private static readonly IntPtr NativeFieldInfoPtr_image;

	// Token: 0x04000835 RID: 2101
	private static readonly IntPtr NativeFieldInfoPtr_connected;

	// Token: 0x04000836 RID: 2102
	private static readonly IntPtr NativeMethodInfoPtr_OnClick_Public_Void_0;

	// Token: 0x04000837 RID: 2103
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000082 RID: 130
	public enum Device
	{
		// Token: 0x04000839 RID: 2105
		IN,
		// Token: 0x0400083A RID: 2106
		EnumValue1
	}
}
