using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

// Token: 0x0200005C RID: 92
public class IMidiSeqControl : Il2CppObjectBase
{
	// Token: 0x17000329 RID: 809
	// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0002D9A0 File Offset: 0x0002BBA0
	public unsafe virtual MidiSeqStates State
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSeqControl.NativeMethodInfoPtr_get_State_Public_Abstract_Virtual_New_get_MidiSeqStates_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x0002D9FC File Offset: 0x0002BBFC
	[CallerCount(0)]
	public unsafe virtual void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSeqControl.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x0002DA4C File Offset: 0x0002BC4C
	[CallerCount(0)]
	public unsafe virtual void Continue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSeqControl.NativeMethodInfoPtr_Continue_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x0002DA9C File Offset: 0x0002BC9C
	[CallerCount(0)]
	public unsafe virtual void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSeqControl.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x0002DAEC File Offset: 0x0002BCEC
	[CallerCount(0)]
	public unsafe virtual void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiSeqControl.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x0002DB3C File Offset: 0x0002BD3C
	// Note: this type is marked as 'beforefieldinit'.
	static IMidiSeqControl()
	{
		Il2CppClassPointerStore<IMidiSeqControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "IMidiSeqControl");
		IMidiSeqControl.NativeMethodInfoPtr_get_State_Public_Abstract_Virtual_New_get_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSeqControl>.NativeClassPtr, 100664339);
		IMidiSeqControl.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSeqControl>.NativeClassPtr, 100664340);
		IMidiSeqControl.NativeMethodInfoPtr_Continue_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSeqControl>.NativeClassPtr, 100664341);
		IMidiSeqControl.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSeqControl>.NativeClassPtr, 100664342);
		IMidiSeqControl.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiSeqControl>.NativeClassPtr, 100664343);
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x00017431 File Offset: 0x00015631
	public IMidiSeqControl(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040006D0 RID: 1744
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Abstract_Virtual_New_get_MidiSeqStates_0;

	// Token: 0x040006D1 RID: 1745
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0;

	// Token: 0x040006D2 RID: 1746
	private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Abstract_Virtual_New_Void_0;

	// Token: 0x040006D3 RID: 1747
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0;

	// Token: 0x040006D4 RID: 1748
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0;
}
