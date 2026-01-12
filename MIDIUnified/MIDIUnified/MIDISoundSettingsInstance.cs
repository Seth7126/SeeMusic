using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000079 RID: 121
public class MIDISoundSettingsInstance : MonoBehaviour
{
	// Token: 0x06000B9E RID: 2974 RVA: 0x00034304 File Offset: 0x00032504
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnApplicationQuit()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettingsInstance.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00034348 File Offset: 0x00032548
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDISoundSettingsInstance()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISoundSettingsInstance>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISoundSettingsInstance.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x00034394 File Offset: 0x00032594
	// Note: this type is marked as 'beforefieldinit'.
	static MIDISoundSettingsInstance()
	{
		Il2CppClassPointerStore<MIDISoundSettingsInstance>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDISoundSettingsInstance");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISoundSettingsInstance>.NativeClassPtr);
		MIDISoundSettingsInstance.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettingsInstance>.NativeClassPtr, 100664454);
		MIDISoundSettingsInstance.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISoundSettingsInstance>.NativeClassPtr, 100664455);
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00002160 File Offset: 0x00000360
	public MIDISoundSettingsInstance(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040007E1 RID: 2017
	private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

	// Token: 0x040007E2 RID: 2018
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
