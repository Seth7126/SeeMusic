using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000063 RID: 99
public class FluidSynth : MonoBehaviour
{
	// Token: 0x1700034E RID: 846
	// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0002F964 File Offset: 0x0002DB64
	// (set) Token: 0x06000A4F RID: 2639 RVA: 0x0002F9AC File Offset: 0x0002DBAC
	public unsafe static FluidSynth singleton
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949029, XrefRangeEnd = 949031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FluidSynth.NativeMethodInfoPtr_get_singleton_Public_Static_get_FluidSynth_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FluidSynth>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949031, XrefRangeEnd = 949035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FluidSynth.NativeMethodInfoPtr_set_singleton_Private_Static_set_Void_FluidSynth_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x0002F9F8 File Offset: 0x0002DBF8
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FluidSynth()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FluidSynth>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FluidSynth.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A51 RID: 2641 RVA: 0x0002FA44 File Offset: 0x0002DC44
	// Note: this type is marked as 'beforefieldinit'.
	static FluidSynth()
	{
		Il2CppClassPointerStore<FluidSynth>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "FluidSynth");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FluidSynth>.NativeClassPtr);
		FluidSynth.NativeFieldInfoPtr_field_Private_Static_FluidSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FluidSynth>.NativeClassPtr, "<singleton>k__BackingField");
		FluidSynth.NativeMethodInfoPtr_get_singleton_Public_Static_get_FluidSynth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FluidSynth>.NativeClassPtr, 100664390);
		FluidSynth.NativeMethodInfoPtr_set_singleton_Private_Static_set_Void_FluidSynth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FluidSynth>.NativeClassPtr, 100664391);
		FluidSynth.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FluidSynth>.NativeClassPtr, 100664392);
	}

	// Token: 0x06000A52 RID: 2642 RVA: 0x00002160 File Offset: 0x00000360
	public FluidSynth(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0002FAC4 File Offset: 0x0002DCC4
	// (set) Token: 0x06000A54 RID: 2644 RVA: 0x0002FAEF File Offset: 0x0002DCEF
	public unsafe static FluidSynth field_Private_Static_FluidSynth_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(FluidSynth.NativeFieldInfoPtr_field_Private_Static_FluidSynth_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FluidSynth>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(FluidSynth.NativeFieldInfoPtr_field_Private_Static_FluidSynth_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000720 RID: 1824
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_FluidSynth_0;

	// Token: 0x04000721 RID: 1825
	private static readonly IntPtr NativeMethodInfoPtr_get_singleton_Public_Static_get_FluidSynth_0;

	// Token: 0x04000722 RID: 1826
	private static readonly IntPtr NativeMethodInfoPtr_set_singleton_Private_Static_set_Void_FluidSynth_0;

	// Token: 0x04000723 RID: 1827
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
