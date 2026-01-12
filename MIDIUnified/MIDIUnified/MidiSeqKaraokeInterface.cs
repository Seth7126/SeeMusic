using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200002E RID: 46
public static class MidiSeqKaraokeInterface : Object
{
	// Token: 0x060004D1 RID: 1233 RVA: 0x00018850 File Offset: 0x00016A50
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 945100, RefRangeEnd = 945101, XrefRangeStart = 944966, XrefRangeEnd = 945100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RegisterCallbacks(this MidiSeqKaraoke.IMidiSeqKaraokeEvents e, MidiSeqKaraoke.IMidiSeqKaraokeCallbacks c)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeInterface.NativeMethodInfoPtr_RegisterCallbacks_Public_Static_Void_IMidiSeqKaraokeEvents_IMidiSeqKaraokeCallbacks_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x000188B4 File Offset: 0x00016AB4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 945235, RefRangeEnd = 945236, XrefRangeStart = 945101, XrefRangeEnd = 945235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UnregisterCallbacks(this MidiSeqKaraoke.IMidiSeqKaraokeEvents e, MidiSeqKaraoke.IMidiSeqKaraokeCallbacks c)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeInterface.NativeMethodInfoPtr_UnregisterCallbacks_Public_Static_Void_IMidiSeqKaraokeEvents_IMidiSeqKaraokeCallbacks_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x00018918 File Offset: 0x00016B18
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSeqKaraokeInterface()
	{
		Il2CppClassPointerStore<MidiSeqKaraokeInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSeqKaraokeInterface");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeInterface>.NativeClassPtr);
		MidiSeqKaraokeInterface.NativeMethodInfoPtr_RegisterCallbacks_Public_Static_Void_IMidiSeqKaraokeEvents_IMidiSeqKaraokeCallbacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeInterface>.NativeClassPtr, 100663867);
		MidiSeqKaraokeInterface.NativeMethodInfoPtr_UnregisterCallbacks_Public_Static_Void_IMidiSeqKaraokeEvents_IMidiSeqKaraokeCallbacks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeInterface>.NativeClassPtr, 100663868);
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x000024BB File Offset: 0x000006BB
	public MidiSeqKaraokeInterface(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000369 RID: 873
	private static readonly IntPtr NativeMethodInfoPtr_RegisterCallbacks_Public_Static_Void_IMidiSeqKaraokeEvents_IMidiSeqKaraokeCallbacks_0;

	// Token: 0x0400036A RID: 874
	private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacks_Public_Static_Void_IMidiSeqKaraokeEvents_IMidiSeqKaraokeCallbacks_0;
}
