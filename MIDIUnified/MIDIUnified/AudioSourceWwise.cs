using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class AudioSourceWwise : MonoBehaviour
{
	// Token: 0x060001DD RID: 477 RVA: 0x0000A2BC File Offset: 0x000084BC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceWwise.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000A300 File Offset: 0x00008500
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceWwise.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000A344 File Offset: 0x00008544
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioSourceWwise()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioSourceWwise>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceWwise.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000A390 File Offset: 0x00008590
	// Note: this type is marked as 'beforefieldinit'.
	static AudioSourceWwise()
	{
		Il2CppClassPointerStore<AudioSourceWwise>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "AudioSourceWwise");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSourceWwise>.NativeClassPtr);
		AudioSourceWwise.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceWwise>.NativeClassPtr, 100663495);
		AudioSourceWwise.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceWwise>.NativeClassPtr, 100663496);
		AudioSourceWwise.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceWwise>.NativeClassPtr, 100663497);
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00002160 File Offset: 0x00000360
	public AudioSourceWwise(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000141 RID: 321
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000142 RID: 322
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000143 RID: 323
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
