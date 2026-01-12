using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200007E RID: 126
public class MidiSelectionUI : MonoBehaviour
{
	// Token: 0x06000BD9 RID: 3033 RVA: 0x00034FC0 File Offset: 0x000331C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949702, XrefRangeEnd = 949707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x00035018 File Offset: 0x00033218
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949707, XrefRangeEnd = 949710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnInActiveToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnInActiveToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0003505C File Offset: 0x0003325C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949710, XrefRangeEnd = 949713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnInOutToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnInOutToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x000350A0 File Offset: 0x000332A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949713, XrefRangeEnd = 949716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnInThroughToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnInThroughToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x000350E4 File Offset: 0x000332E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949716, XrefRangeEnd = 949719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnInSynthToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnInSynthToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x00035128 File Offset: 0x00033328
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949719, XrefRangeEnd = 949722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnInThreadedToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnInThreadedToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x0003516C File Offset: 0x0003336C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949722, XrefRangeEnd = 949725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnOutActiveToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnOutActiveToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x000351B0 File Offset: 0x000333B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949725, XrefRangeEnd = 949728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnOutSynthToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnOutSynthToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x000351F4 File Offset: 0x000333F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949728, XrefRangeEnd = 949731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnOutThreadedToggle()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnOutThreadedToggle_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x00035238 File Offset: 0x00033438
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 949757, RefRangeEnd = 949758, XrefRangeStart = 949731, XrefRangeEnd = 949757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateToggles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_UpdateToggles_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x0003527C File Offset: 0x0003347C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x000352C0 File Offset: 0x000334C0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 949895, RefRangeEnd = 949896, XrefRangeStart = 949758, XrefRangeEnd = 949895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x00035304 File Offset: 0x00033504
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949896, XrefRangeEnd = 949901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Reset()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x00035348 File Offset: 0x00033548
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949901, XrefRangeEnd = 949913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Refresh()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_Refresh_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x0003538C File Offset: 0x0003358C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 949927, RefRangeEnd = 949928, XrefRangeStart = 949913, XrefRangeEnd = 949927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDeviceClick(MidiSelectionUIDeviceButton button)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(button);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr_OnDeviceClick_Public_Void_MidiSelectionUIDeviceButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x000353E8 File Offset: 0x000335E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949928, XrefRangeEnd = 949942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSelectionUI()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x00035434 File Offset: 0x00033634
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSelectionUI()
	{
		Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSelectionUI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr);
		MidiSelectionUI.NativeFieldInfoPtr__minWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "_minWidth");
		MidiSelectionUI.NativeFieldInfoPtr__minHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "_minHeight");
		MidiSelectionUI.NativeFieldInfoPtr_minWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "minWidth");
		MidiSelectionUI.NativeFieldInfoPtr_widthMargin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "widthMargin");
		MidiSelectionUI.NativeFieldInfoPtr_minHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "minHeight");
		MidiSelectionUI.NativeFieldInfoPtr_midiPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "midiPanel");
		MidiSelectionUI.NativeFieldInfoPtr_inPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "inPanel");
		MidiSelectionUI.NativeFieldInfoPtr_outPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "outPanel");
		MidiSelectionUI.NativeFieldInfoPtr_inActiveToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "inActiveToggle");
		MidiSelectionUI.NativeFieldInfoPtr_inOutToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "inOutToggle");
		MidiSelectionUI.NativeFieldInfoPtr_inThroughToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "inThroughToggle");
		MidiSelectionUI.NativeFieldInfoPtr_inSynthToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "inSynthToggle");
		MidiSelectionUI.NativeFieldInfoPtr_inThreadedToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "inThreadedToggle");
		MidiSelectionUI.NativeFieldInfoPtr_outActiveToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "outActiveToggle");
		MidiSelectionUI.NativeFieldInfoPtr_outSynthToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "outSynthToggle");
		MidiSelectionUI.NativeFieldInfoPtr_outThreadedToggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "outThreadedToggle");
		MidiSelectionUI.NativeFieldInfoPtr_connectedColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "connectedColor");
		MidiSelectionUI.NativeFieldInfoPtr_disconnectedColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "disconnectedColor");
		MidiSelectionUI.NativeFieldInfoPtr_PREFAB_MidiDeviceButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "PREFAB_MidiDeviceButton");
		MidiSelectionUI.NativeFieldInfoPtr_INs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "INs");
		MidiSelectionUI.NativeFieldInfoPtr_OUTs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "OUTs");
		MidiSelectionUI.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664465);
		MidiSelectionUI.NativeMethodInfoPtr_OnInActiveToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664466);
		MidiSelectionUI.NativeMethodInfoPtr_OnInOutToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664467);
		MidiSelectionUI.NativeMethodInfoPtr_OnInThroughToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664468);
		MidiSelectionUI.NativeMethodInfoPtr_OnInSynthToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664469);
		MidiSelectionUI.NativeMethodInfoPtr_OnInThreadedToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664470);
		MidiSelectionUI.NativeMethodInfoPtr_OnOutActiveToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664471);
		MidiSelectionUI.NativeMethodInfoPtr_OnOutSynthToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664472);
		MidiSelectionUI.NativeMethodInfoPtr_OnOutThreadedToggle_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664473);
		MidiSelectionUI.NativeMethodInfoPtr_UpdateToggles_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664474);
		MidiSelectionUI.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664475);
		MidiSelectionUI.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664476);
		MidiSelectionUI.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664477);
		MidiSelectionUI.NativeMethodInfoPtr_Refresh_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664478);
		MidiSelectionUI.NativeMethodInfoPtr_OnDeviceClick_Public_Void_MidiSelectionUIDeviceButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664479);
		MidiSelectionUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, 100664480);
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x00002160 File Offset: 0x00000360
	public MidiSelectionUI(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00035748 File Offset: 0x00033948
	// (set) Token: 0x06000BEC RID: 3052 RVA: 0x00035770 File Offset: 0x00033970
	public unsafe int _minWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr__minWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr__minWidth)) = value;
		}
	}

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x06000BED RID: 3053 RVA: 0x00035794 File Offset: 0x00033994
	// (set) Token: 0x06000BEE RID: 3054 RVA: 0x000357BC File Offset: 0x000339BC
	public unsafe int _minHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr__minHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr__minHeight)) = value;
		}
	}

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06000BEF RID: 3055 RVA: 0x000357E0 File Offset: 0x000339E0
	// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x00035808 File Offset: 0x00033A08
	public unsafe int minWidth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_minWidth);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_minWidth)) = value;
		}
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x0003582C File Offset: 0x00033A2C
	// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x00035854 File Offset: 0x00033A54
	public unsafe int widthMargin
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_widthMargin);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_widthMargin)) = value;
		}
	}

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x00035878 File Offset: 0x00033A78
	// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x000358A0 File Offset: 0x00033AA0
	public unsafe int minHeight
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_minHeight);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_minHeight)) = value;
		}
	}

	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000358C4 File Offset: 0x00033AC4
	// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x000358F8 File Offset: 0x00033AF8
	public unsafe RectTransform midiPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_midiPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_midiPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00035920 File Offset: 0x00033B20
	// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00035954 File Offset: 0x00033B54
	public unsafe RectTransform inPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0003597C File Offset: 0x00033B7C
	// (set) Token: 0x06000BFA RID: 3066 RVA: 0x000359B0 File Offset: 0x00033BB0
	public unsafe RectTransform outPanel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outPanel);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x06000BFB RID: 3067 RVA: 0x000359D8 File Offset: 0x00033BD8
	// (set) Token: 0x06000BFC RID: 3068 RVA: 0x00035A0C File Offset: 0x00033C0C
	public unsafe Toggle inActiveToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inActiveToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inActiveToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00035A34 File Offset: 0x00033C34
	// (set) Token: 0x06000BFE RID: 3070 RVA: 0x00035A68 File Offset: 0x00033C68
	public unsafe Toggle inOutToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inOutToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inOutToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00035A90 File Offset: 0x00033C90
	// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00035AC4 File Offset: 0x00033CC4
	public unsafe Toggle inThroughToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inThroughToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inThroughToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003EC RID: 1004
	// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00035AEC File Offset: 0x00033CEC
	// (set) Token: 0x06000C02 RID: 3074 RVA: 0x00035B20 File Offset: 0x00033D20
	public unsafe Toggle inSynthToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inSynthToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inSynthToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00035B48 File Offset: 0x00033D48
	// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00035B7C File Offset: 0x00033D7C
	public unsafe Toggle inThreadedToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inThreadedToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_inThreadedToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003EE RID: 1006
	// (get) Token: 0x06000C05 RID: 3077 RVA: 0x00035BA4 File Offset: 0x00033DA4
	// (set) Token: 0x06000C06 RID: 3078 RVA: 0x00035BD8 File Offset: 0x00033DD8
	public unsafe Toggle outActiveToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outActiveToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outActiveToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00035C00 File Offset: 0x00033E00
	// (set) Token: 0x06000C08 RID: 3080 RVA: 0x00035C34 File Offset: 0x00033E34
	public unsafe Toggle outSynthToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outSynthToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outSynthToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00035C5C File Offset: 0x00033E5C
	// (set) Token: 0x06000C0A RID: 3082 RVA: 0x00035C90 File Offset: 0x00033E90
	public unsafe Toggle outThreadedToggle
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outThreadedToggle);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_outThreadedToggle), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x06000C0B RID: 3083 RVA: 0x00035CB8 File Offset: 0x00033EB8
	// (set) Token: 0x06000C0C RID: 3084 RVA: 0x00035CE0 File Offset: 0x00033EE0
	public unsafe Color connectedColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_connectedColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_connectedColor)) = value;
		}
	}

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00035D04 File Offset: 0x00033F04
	// (set) Token: 0x06000C0E RID: 3086 RVA: 0x00035D2C File Offset: 0x00033F2C
	public unsafe Color disconnectedColor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_disconnectedColor);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_disconnectedColor)) = value;
		}
	}

	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00035D50 File Offset: 0x00033F50
	// (set) Token: 0x06000C10 RID: 3088 RVA: 0x00035D84 File Offset: 0x00033F84
	public unsafe GameObject PREFAB_MidiDeviceButton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_PREFAB_MidiDeviceButton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_PREFAB_MidiDeviceButton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06000C11 RID: 3089 RVA: 0x00035DAC File Offset: 0x00033FAC
	// (set) Token: 0x06000C12 RID: 3090 RVA: 0x00035DE0 File Offset: 0x00033FE0
	public unsafe List<MidiSelectionUIDeviceButton> INs
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_INs);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSelectionUIDeviceButton>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_INs), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06000C13 RID: 3091 RVA: 0x00035E08 File Offset: 0x00034008
	// (set) Token: 0x06000C14 RID: 3092 RVA: 0x00035E3C File Offset: 0x0003403C
	public unsafe List<MidiSelectionUIDeviceButton> OUTs
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_OUTs);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSelectionUIDeviceButton>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI.NativeFieldInfoPtr_OUTs), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040007FF RID: 2047
	private static readonly IntPtr NativeFieldInfoPtr__minWidth;

	// Token: 0x04000800 RID: 2048
	private static readonly IntPtr NativeFieldInfoPtr__minHeight;

	// Token: 0x04000801 RID: 2049
	private static readonly IntPtr NativeFieldInfoPtr_minWidth;

	// Token: 0x04000802 RID: 2050
	private static readonly IntPtr NativeFieldInfoPtr_widthMargin;

	// Token: 0x04000803 RID: 2051
	private static readonly IntPtr NativeFieldInfoPtr_minHeight;

	// Token: 0x04000804 RID: 2052
	private static readonly IntPtr NativeFieldInfoPtr_midiPanel;

	// Token: 0x04000805 RID: 2053
	private static readonly IntPtr NativeFieldInfoPtr_inPanel;

	// Token: 0x04000806 RID: 2054
	private static readonly IntPtr NativeFieldInfoPtr_outPanel;

	// Token: 0x04000807 RID: 2055
	private static readonly IntPtr NativeFieldInfoPtr_inActiveToggle;

	// Token: 0x04000808 RID: 2056
	private static readonly IntPtr NativeFieldInfoPtr_inOutToggle;

	// Token: 0x04000809 RID: 2057
	private static readonly IntPtr NativeFieldInfoPtr_inThroughToggle;

	// Token: 0x0400080A RID: 2058
	private static readonly IntPtr NativeFieldInfoPtr_inSynthToggle;

	// Token: 0x0400080B RID: 2059
	private static readonly IntPtr NativeFieldInfoPtr_inThreadedToggle;

	// Token: 0x0400080C RID: 2060
	private static readonly IntPtr NativeFieldInfoPtr_outActiveToggle;

	// Token: 0x0400080D RID: 2061
	private static readonly IntPtr NativeFieldInfoPtr_outSynthToggle;

	// Token: 0x0400080E RID: 2062
	private static readonly IntPtr NativeFieldInfoPtr_outThreadedToggle;

	// Token: 0x0400080F RID: 2063
	private static readonly IntPtr NativeFieldInfoPtr_connectedColor;

	// Token: 0x04000810 RID: 2064
	private static readonly IntPtr NativeFieldInfoPtr_disconnectedColor;

	// Token: 0x04000811 RID: 2065
	private static readonly IntPtr NativeFieldInfoPtr_PREFAB_MidiDeviceButton;

	// Token: 0x04000812 RID: 2066
	private static readonly IntPtr NativeFieldInfoPtr_INs;

	// Token: 0x04000813 RID: 2067
	private static readonly IntPtr NativeFieldInfoPtr_OUTs;

	// Token: 0x04000814 RID: 2068
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x04000815 RID: 2069
	private static readonly IntPtr NativeMethodInfoPtr_OnInActiveToggle_Public_Void_0;

	// Token: 0x04000816 RID: 2070
	private static readonly IntPtr NativeMethodInfoPtr_OnInOutToggle_Public_Void_0;

	// Token: 0x04000817 RID: 2071
	private static readonly IntPtr NativeMethodInfoPtr_OnInThroughToggle_Public_Void_0;

	// Token: 0x04000818 RID: 2072
	private static readonly IntPtr NativeMethodInfoPtr_OnInSynthToggle_Public_Void_0;

	// Token: 0x04000819 RID: 2073
	private static readonly IntPtr NativeMethodInfoPtr_OnInThreadedToggle_Public_Void_0;

	// Token: 0x0400081A RID: 2074
	private static readonly IntPtr NativeMethodInfoPtr_OnOutActiveToggle_Public_Void_0;

	// Token: 0x0400081B RID: 2075
	private static readonly IntPtr NativeMethodInfoPtr_OnOutSynthToggle_Public_Void_0;

	// Token: 0x0400081C RID: 2076
	private static readonly IntPtr NativeMethodInfoPtr_OnOutThreadedToggle_Public_Void_0;

	// Token: 0x0400081D RID: 2077
	private static readonly IntPtr NativeMethodInfoPtr_UpdateToggles_Private_Void_0;

	// Token: 0x0400081E RID: 2078
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x0400081F RID: 2079
	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

	// Token: 0x04000820 RID: 2080
	private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

	// Token: 0x04000821 RID: 2081
	private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Void_0;

	// Token: 0x04000822 RID: 2082
	private static readonly IntPtr NativeMethodInfoPtr_OnDeviceClick_Public_Void_MidiSelectionUIDeviceButton_0;

	// Token: 0x04000823 RID: 2083
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200007F RID: 127
	[ObfuscatedName("MidiSelectionUI/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000C15 RID: 3093 RVA: 0x00035E64 File Offset: 0x00034064
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00035EB0 File Offset: 0x000340B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949672, XrefRangeEnd = 949676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _Start_b__21_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__21_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00035F00 File Offset: 0x00034100
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
		{
			Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr);
			MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9");
			MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9__21_0");
			MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664482);
			MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__21_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664483);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00035F7C File Offset: 0x0003417C
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00035FA7 File Offset: 0x000341A7
		public unsafe static MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00035FBC File Offset: 0x000341BC
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00035FE7 File Offset: 0x000341E7
		public unsafe static Func<bool> __9__21_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSelectionUI.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__21_0_Internal_Boolean_0;
	}

	// Token: 0x02000080 RID: 128
	[ObfuscatedName("MidiSelectionUI/<Start>d__21")]
	public sealed class _Start_d__21 : global::Il2CppSystem.Object
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x00035FFC File Offset: 0x000341FC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _Start_d__21(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI._Start_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0003605C File Offset: 0x0003425C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x000360A0 File Offset: 0x000342A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949676, XrefRangeEnd = 949696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x000360F0 File Offset: 0x000342F0
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00036148 File Offset: 0x00034348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949696, XrefRangeEnd = 949702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x0003618C File Offset: 0x0003438C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x000361E4 File Offset: 0x000343E4
		// Note: this type is marked as 'beforefieldinit'.
		static _Start_d__21()
		{
			Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSelectionUI>.NativeClassPtr, "<Start>d__21");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr);
			MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, "<>1__state");
			MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, "<>2__current");
			MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Public_MidiSelectionUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, "<>4__this");
			MidiSelectionUI._Start_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, 100664484);
			MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, 100664485);
			MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, 100664486);
			MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, 100664487);
			MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, 100664488);
			MidiSelectionUI._Start_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSelectionUI._Start_d__21>.NativeClassPtr, 100664489);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000024BB File Offset: 0x000006BB
		public _Start_d__21(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x000362C4 File Offset: 0x000344C4
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x000362EC File Offset: 0x000344EC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00036310 File Offset: 0x00034510
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x00036344 File Offset: 0x00034544
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0003636C File Offset: 0x0003456C
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x000363A0 File Offset: 0x000345A0
		public unsafe MidiSelectionUI field_Public_MidiSelectionUI_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Public_MidiSelectionUI_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSelectionUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSelectionUI._Start_d__21.NativeFieldInfoPtr_field_Public_MidiSelectionUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSelectionUI_0;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
