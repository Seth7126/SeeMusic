using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000015 RID: 21
public class MovingBackground2DSpeedControl : MonoBehaviour
{
	// Token: 0x06000135 RID: 309 RVA: 0x0000715C File Offset: 0x0000535C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115060, XrefRangeEnd = 1115067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2DSpeedControl.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x000071A0 File Offset: 0x000053A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115067, XrefRangeEnd = 1115068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnSliderChange()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2DSpeedControl.NativeMethodInfoPtr_OnSliderChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000071E4 File Offset: 0x000053E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115068, XrefRangeEnd = 1115073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MovingBackground2DSpeedControl()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MovingBackground2DSpeedControl.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00007230 File Offset: 0x00005430
	// Note: this type is marked as 'beforefieldinit'.
	static MovingBackground2DSpeedControl()
	{
		Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "MovingBackground2DSpeedControl");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr);
		MovingBackground2DSpeedControl.NativeFieldInfoPtr_slider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr, "slider");
		MovingBackground2DSpeedControl.NativeFieldInfoPtr_backgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr, "backgrounds");
		MovingBackground2DSpeedControl.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr, 100663422);
		MovingBackground2DSpeedControl.NativeMethodInfoPtr_OnSliderChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr, 100663423);
		MovingBackground2DSpeedControl.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MovingBackground2DSpeedControl>.NativeClassPtr, 100663424);
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00002C74 File Offset: 0x00000E74
	public MovingBackground2DSpeedControl(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x0600013A RID: 314 RVA: 0x000072C4 File Offset: 0x000054C4
	// (set) Token: 0x0600013B RID: 315 RVA: 0x000072F8 File Offset: 0x000054F8
	public unsafe Slider slider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2DSpeedControl.NativeFieldInfoPtr_slider);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2DSpeedControl.NativeFieldInfoPtr_slider), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x0600013C RID: 316 RVA: 0x00007320 File Offset: 0x00005520
	// (set) Token: 0x0600013D RID: 317 RVA: 0x00007354 File Offset: 0x00005554
	public unsafe Il2CppReferenceArray<MovingBackground2D> backgrounds
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2DSpeedControl.NativeFieldInfoPtr_backgrounds);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MovingBackground2D>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MovingBackground2DSpeedControl.NativeFieldInfoPtr_backgrounds), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040000E5 RID: 229
	private static readonly IntPtr NativeFieldInfoPtr_slider;

	// Token: 0x040000E6 RID: 230
	private static readonly IntPtr NativeFieldInfoPtr_backgrounds;

	// Token: 0x040000E7 RID: 231
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040000E8 RID: 232
	private static readonly IntPtr NativeMethodInfoPtr_OnSliderChange_Public_Void_0;

	// Token: 0x040000E9 RID: 233
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
