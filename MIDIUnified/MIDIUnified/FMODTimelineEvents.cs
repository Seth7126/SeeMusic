using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000010 RID: 16
public class FMODTimelineEvents : Object
{
	// Token: 0x060000EF RID: 239 RVA: 0x00005D24 File Offset: 0x00003F24
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Dispose()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineEvents.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00005D68 File Offset: 0x00003F68
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FMODTimelineEvents()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODTimelineEvents>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineEvents.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00005DB4 File Offset: 0x00003FB4
	// Note: this type is marked as 'beforefieldinit'.
	static FMODTimelineEvents()
	{
		Il2CppClassPointerStore<FMODTimelineEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "FMODTimelineEvents");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODTimelineEvents>.NativeClassPtr);
		FMODTimelineEvents.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineEvents>.NativeClassPtr, 100663382);
		FMODTimelineEvents.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineEvents>.NativeClassPtr, 100663383);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000024BB File Offset: 0x000006BB
	public FMODTimelineEvents(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000094 RID: 148
	private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000095 RID: 149
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
