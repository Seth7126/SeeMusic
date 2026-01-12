using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

// Token: 0x02000005 RID: 5
[Serializable]
public class VisualEffectActivationClip : PlayableAsset
{
	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000019 RID: 25 RVA: 0x00002614 File Offset: 0x00000814
	public unsafe virtual ClipCaps clipCaps
	{
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationClip.NativeMethodInfoPtr_get_clipCaps_Public_Virtual_Final_New_get_ClipCaps_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002664 File Offset: 0x00000864
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136773, XrefRangeEnd = 1136785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref graph;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(owner);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualEffectActivationClip.NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Playable_PlayableGraph_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000026EC File Offset: 0x000008EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1136785, XrefRangeEnd = 1136800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe VisualEffectActivationClip()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectActivationClip.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002738 File Offset: 0x00000938
	// Note: this type is marked as 'beforefieldinit'.
	static VisualEffectActivationClip()
	{
		Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "", "VisualEffectActivationClip");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr);
		VisualEffectActivationClip.NativeFieldInfoPtr_activationBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr, "activationBehavior");
		VisualEffectActivationClip.NativeMethodInfoPtr_get_clipCaps_Public_Virtual_Final_New_get_ClipCaps_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr, 100663302);
		VisualEffectActivationClip.NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Playable_PlayableGraph_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr, 100663303);
		VisualEffectActivationClip.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectActivationClip>.NativeClassPtr, 100663304);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x000027B8 File Offset: 0x000009B8
	public VisualEffectActivationClip(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600001E RID: 30 RVA: 0x000027C4 File Offset: 0x000009C4
	// (set) Token: 0x0600001F RID: 31 RVA: 0x000027F8 File Offset: 0x000009F8
	public unsafe VisualEffectActivationBehaviour activationBehavior
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationClip.NativeFieldInfoPtr_activationBehavior);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualEffectActivationBehaviour>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualEffectActivationClip.NativeFieldInfoPtr_activationBehavior), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000015 RID: 21
	private static readonly IntPtr NativeFieldInfoPtr_activationBehavior;

	// Token: 0x04000016 RID: 22
	private static readonly IntPtr NativeMethodInfoPtr_get_clipCaps_Public_Virtual_Final_New_get_ClipCaps_0;

	// Token: 0x04000017 RID: 23
	private static readonly IntPtr NativeMethodInfoPtr_CreatePlayable_Public_Virtual_Playable_PlayableGraph_GameObject_0;

	// Token: 0x04000018 RID: 24
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
