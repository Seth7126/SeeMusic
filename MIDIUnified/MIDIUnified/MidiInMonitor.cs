using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class MidiInMonitor : MonoBehaviour
{
	// Token: 0x060009DF RID: 2527 RVA: 0x0002DDFC File Offset: 0x0002BFFC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInMonitor.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0002DE40 File Offset: 0x0002C040
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInMonitor.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x0002DE84 File Offset: 0x0002C084
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiInMonitor()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInMonitor>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInMonitor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0002DED0 File Offset: 0x0002C0D0
	// Note: this type is marked as 'beforefieldinit'.
	static MidiInMonitor()
	{
		Il2CppClassPointerStore<MidiInMonitor>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiInMonitor");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInMonitor>.NativeClassPtr);
		MidiInMonitor.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInMonitor>.NativeClassPtr, 100664349);
		MidiInMonitor.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInMonitor>.NativeClassPtr, 100664350);
		MidiInMonitor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInMonitor>.NativeClassPtr, 100664351);
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x00002160 File Offset: 0x00000360
	public MidiInMonitor(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040006DA RID: 1754
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x040006DB RID: 1755
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x040006DC RID: 1756
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
