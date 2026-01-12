using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

// Token: 0x02000006 RID: 6
public class VisualEffectActivationMixerBehaviour : PlayableBehaviour
{
	// Token: 0x06000020 RID: 32 RVA: 0x00002820 File Offset: 0x00000A20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136800, XrefRangeEnd = 1136830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ProcessFrame(Playable playable, FrameData info, Object playerData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref playable;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref info;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(playerData);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr_ProcessFrame_Public_Virtual_Void_Playable_FrameData_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x000028AC File Offset: 0x00000AAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136830, XrefRangeEnd = 1136837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPlayableCreate(Playable playable)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref playable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr_OnPlayableCreate_Public_Virtual_Void_Playable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0000290C File Offset: 0x00000B0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPlayableDestroy(Playable playable)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref playable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr_OnPlayableDestroy_Public_Virtual_Void_Playable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0000296C File Offset: 0x00000B6C
	[CallerCount(153)]
	[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VisualEffectActivationMixerBehaviour()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000024 RID: 36 RVA: 0x000029B8 File Offset: 0x00000BB8
	// Note: this type is marked as 'beforefieldinit'.
	static VisualEffectActivationMixerBehaviour()
	{
		Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "", "VisualEffectActivationMixerBehaviour");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr);
		VisualEffectActivationMixerBehaviour.NativeFieldInfoPtr_enabledStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr, "enabledStates");
		VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr_ProcessFrame_Public_Virtual_Void_Playable_FrameData_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr, 100663305);
		VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr_OnPlayableCreate_Public_Virtual_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr, 100663306);
		VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr_OnPlayableDestroy_Public_Virtual_Void_Playable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr, 100663307);
		VisualEffectActivationMixerBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationMixerBehaviour>.NativeClassPtr, 100663308);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002310 File Offset: 0x00000510
	public VisualEffectActivationMixerBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000026 RID: 38 RVA: 0x00002A4C File Offset: 0x00000C4C
	// (set) Token: 0x06000027 RID: 39 RVA: 0x00002A80 File Offset: 0x00000C80
	public unsafe Il2CppStructArray<bool> enabledStates
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationMixerBehaviour.NativeFieldInfoPtr_enabledStates);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationMixerBehaviour.NativeFieldInfoPtr_enabledStates), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000019 RID: 25
	private static readonly IntPtr NativeFieldInfoPtr_enabledStates;

	// Token: 0x0400001A RID: 26
	private static readonly IntPtr NativeMethodInfoPtr_ProcessFrame_Public_Virtual_Void_Playable_FrameData_Object_0;

	// Token: 0x0400001B RID: 27
	private static readonly IntPtr NativeMethodInfoPtr_OnPlayableCreate_Public_Virtual_Void_Playable_0;

	// Token: 0x0400001C RID: 28
	private static readonly IntPtr NativeMethodInfoPtr_OnPlayableDestroy_Public_Virtual_Void_Playable_0;

	// Token: 0x0400001D RID: 29
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
