using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class TinySoundFontSynth : MonoBehaviour
{
	// Token: 0x06000A55 RID: 2645 RVA: 0x0002FB04 File Offset: 0x0002DD04
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TinySoundFontSynth()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TinySoundFontSynth>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TinySoundFontSynth.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A56 RID: 2646 RVA: 0x0002FB4F File Offset: 0x0002DD4F
	// Note: this type is marked as 'beforefieldinit'.
	static TinySoundFontSynth()
	{
		Il2CppClassPointerStore<TinySoundFontSynth>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "TinySoundFontSynth");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TinySoundFontSynth>.NativeClassPtr);
		TinySoundFontSynth.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TinySoundFontSynth>.NativeClassPtr, 100664393);
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x00002160 File Offset: 0x00000360
	public TinySoundFontSynth(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000724 RID: 1828
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
