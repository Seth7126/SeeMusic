using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

// Token: 0x02000067 RID: 103
public static class MusicLibraryPlugin : Object
{
	// Token: 0x06000A74 RID: 2676 RVA: 0x000303B4 File Offset: 0x0002E5B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949043, XrefRangeEnd = 949238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<Source> GetSources()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MusicLibraryPlugin.NativeMethodInfoPtr_GetSources_Public_Static_List_1_Source_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Source>>(intPtr3) : null;
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x000303FB File Offset: 0x0002E5FB
	// Note: this type is marked as 'beforefieldinit'.
	static MusicLibraryPlugin()
	{
		Il2CppClassPointerStore<MusicLibraryPlugin>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MusicLibraryPlugin");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MusicLibraryPlugin>.NativeClassPtr);
		MusicLibraryPlugin.NativeMethodInfoPtr_GetSources_Public_Static_List_1_Source_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MusicLibraryPlugin>.NativeClassPtr, 100664406);
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x000024BB File Offset: 0x000006BB
	public MusicLibraryPlugin(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000737 RID: 1847
	private static readonly IntPtr NativeMethodInfoPtr_GetSources_Public_Static_List_1_Source_0;
}
