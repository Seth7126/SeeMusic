using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

// Token: 0x0200005D RID: 93
public class IFrameFeed : Il2CppObjectBase
{
	// Token: 0x060009D8 RID: 2520 RVA: 0x0002DBC8 File Offset: 0x0002BDC8
	[CallerCount(0)]
	public unsafe virtual int SampleRate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFrameFeed.NativeMethodInfoPtr_SampleRate_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x0002DC24 File Offset: 0x0002BE24
	[CallerCount(0)]
	public unsafe virtual int DeltaFrames()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFrameFeed.NativeMethodInfoPtr_DeltaFrames_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x0002DC80 File Offset: 0x0002BE80
	[CallerCount(0)]
	public unsafe virtual void PlayFeed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFrameFeed.NativeMethodInfoPtr_PlayFeed_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x0002DCD0 File Offset: 0x0002BED0
	[CallerCount(0)]
	public unsafe virtual void StopFeed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFrameFeed.NativeMethodInfoPtr_StopFeed_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x0002DD20 File Offset: 0x0002BF20
	[CallerCount(0)]
	public unsafe virtual void PauseFeed()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFrameFeed.NativeMethodInfoPtr_PauseFeed_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0002DD70 File Offset: 0x0002BF70
	// Note: this type is marked as 'beforefieldinit'.
	static IFrameFeed()
	{
		Il2CppClassPointerStore<IFrameFeed>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "IFrameFeed");
		IFrameFeed.NativeMethodInfoPtr_SampleRate_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFrameFeed>.NativeClassPtr, 100664344);
		IFrameFeed.NativeMethodInfoPtr_DeltaFrames_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFrameFeed>.NativeClassPtr, 100664345);
		IFrameFeed.NativeMethodInfoPtr_PlayFeed_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFrameFeed>.NativeClassPtr, 100664346);
		IFrameFeed.NativeMethodInfoPtr_StopFeed_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFrameFeed>.NativeClassPtr, 100664347);
		IFrameFeed.NativeMethodInfoPtr_PauseFeed_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFrameFeed>.NativeClassPtr, 100664348);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x00017431 File Offset: 0x00015631
	public IFrameFeed(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040006D5 RID: 1749
	private static readonly IntPtr NativeMethodInfoPtr_SampleRate_Public_Abstract_Virtual_New_Int32_0;

	// Token: 0x040006D6 RID: 1750
	private static readonly IntPtr NativeMethodInfoPtr_DeltaFrames_Public_Abstract_Virtual_New_Int32_0;

	// Token: 0x040006D7 RID: 1751
	private static readonly IntPtr NativeMethodInfoPtr_PlayFeed_Public_Abstract_Virtual_New_Void_0;

	// Token: 0x040006D8 RID: 1752
	private static readonly IntPtr NativeMethodInfoPtr_StopFeed_Public_Abstract_Virtual_New_Void_0;

	// Token: 0x040006D9 RID: 1753
	private static readonly IntPtr NativeMethodInfoPtr_PauseFeed_Public_Abstract_Virtual_New_Void_0;
}
