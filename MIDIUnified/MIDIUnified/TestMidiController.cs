using System;
using ForieroEngine.MIDIUnified.Classes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

// Token: 0x02000054 RID: 84
public class TestMidiController : MidiController<TestMidiController>
{
	// Token: 0x0600090B RID: 2315 RVA: 0x00029F40 File Offset: 0x00028140
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947991, XrefRangeEnd = 947994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TestMidiController()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TestMidiController>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TestMidiController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x00029F8B File Offset: 0x0002818B
	// Note: this type is marked as 'beforefieldinit'.
	static TestMidiController()
	{
		Il2CppClassPointerStore<TestMidiController>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "TestMidiController");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TestMidiController>.NativeClassPtr);
		TestMidiController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TestMidiController>.NativeClassPtr, 100664250);
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x00029FC4 File Offset: 0x000281C4
	public TestMidiController(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000642 RID: 1602
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
