using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000005 RID: 5
public class PlatformExample : MonoBehaviour
{
	// Token: 0x0600002E RID: 46 RVA: 0x00002B88 File Offset: 0x00000D88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941821, XrefRangeEnd = 941853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformExample.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00002BCC File Offset: 0x00000DCC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 941877, RefRangeEnd = 941878, XrefRangeStart = 941853, XrefRangeEnd = 941877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnTap(int finger, Vector2 pos)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref finger;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformExample.NativeMethodInfoPtr_OnTap_Private_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00002C34 File Offset: 0x00000E34
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 941905, RefRangeEnd = 941906, XrefRangeStart = 941878, XrefRangeEnd = 941905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnUp(int finger, Vector2 pos, float timeHeld)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref finger;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeHeld;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformExample.NativeMethodInfoPtr_OnUp_Private_Void_Int32_Vector2_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00002CB0 File Offset: 0x00000EB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941906, XrefRangeEnd = 941926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformExample.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002CF4 File Offset: 0x00000EF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941926, XrefRangeEnd = 941947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PlatformExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002D40 File Offset: 0x00000F40
	// Note: this type is marked as 'beforefieldinit'.
	static PlatformExample()
	{
		Il2CppClassPointerStore<PlatformExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "PlatformExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr);
		PlatformExample.NativeFieldInfoPtr_musicCubePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "musicCubePrefab");
		PlatformExample.NativeFieldInfoPtr_distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "distance");
		PlatformExample.NativeFieldInfoPtr_materials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "materials");
		PlatformExample.NativeFieldInfoPtr_musicCubes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "musicCubes");
		PlatformExample.NativeFieldInfoPtr_cubes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "cubes");
		PlatformExample.NativeFieldInfoPtr_touch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "touch");
		PlatformExample.NativeFieldInfoPtr_ray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "ray");
		PlatformExample.NativeFieldInfoPtr_hit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "hit");
		PlatformExample.NativeFieldInfoPtr_touchPhaseBegan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, "touchPhaseBegan");
		PlatformExample.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, 100663315);
		PlatformExample.NativeMethodInfoPtr_OnTap_Private_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, 100663316);
		PlatformExample.NativeMethodInfoPtr_OnUp_Private_Void_Int32_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, 100663317);
		PlatformExample.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, 100663318);
		PlatformExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformExample>.NativeClassPtr, 100663319);
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00002160 File Offset: 0x00000360
	public PlatformExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000035 RID: 53 RVA: 0x00002E88 File Offset: 0x00001088
	// (set) Token: 0x06000036 RID: 54 RVA: 0x00002EBC File Offset: 0x000010BC
	public unsafe GameObject musicCubePrefab
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_musicCubePrefab);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_musicCubePrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000037 RID: 55 RVA: 0x00002EE4 File Offset: 0x000010E4
	// (set) Token: 0x06000038 RID: 56 RVA: 0x00002F0C File Offset: 0x0000110C
	public unsafe float distance
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_distance);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_distance)) = value;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000039 RID: 57 RVA: 0x00002F30 File Offset: 0x00001130
	// (set) Token: 0x0600003A RID: 58 RVA: 0x00002F64 File Offset: 0x00001164
	public unsafe Il2CppReferenceArray<Material> materials
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_materials);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_materials), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600003B RID: 59 RVA: 0x00002F8C File Offset: 0x0000118C
	// (set) Token: 0x0600003C RID: 60 RVA: 0x00002FC0 File Offset: 0x000011C0
	public unsafe Il2CppReferenceArray<MusicCube> musicCubes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_musicCubes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MusicCube>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_musicCubes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600003D RID: 61 RVA: 0x00002FE8 File Offset: 0x000011E8
	// (set) Token: 0x0600003E RID: 62 RVA: 0x0000301C File Offset: 0x0000121C
	public unsafe List<MusicCube> cubes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_cubes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MusicCube>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_cubes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x0600003F RID: 63 RVA: 0x00003044 File Offset: 0x00001244
	// (set) Token: 0x06000040 RID: 64 RVA: 0x0000306C File Offset: 0x0000126C
	public unsafe Touch touch
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_touch);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_touch)) = value;
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000041 RID: 65 RVA: 0x00003090 File Offset: 0x00001290
	// (set) Token: 0x06000042 RID: 66 RVA: 0x000030B8 File Offset: 0x000012B8
	public unsafe Ray ray
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_ray);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_ray)) = value;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000043 RID: 67 RVA: 0x000030DC File Offset: 0x000012DC
	// (set) Token: 0x06000044 RID: 68 RVA: 0x00003104 File Offset: 0x00001304
	public unsafe RaycastHit hit
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_hit);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_hit)) = value;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x06000045 RID: 69 RVA: 0x00003128 File Offset: 0x00001328
	// (set) Token: 0x06000046 RID: 70 RVA: 0x0000315C File Offset: 0x0000135C
	public unsafe Il2CppStructArray<bool> touchPhaseBegan
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_touchPhaseBegan);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformExample.NativeFieldInfoPtr_touchPhaseBegan), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400001D RID: 29
	private static readonly IntPtr NativeFieldInfoPtr_musicCubePrefab;

	// Token: 0x0400001E RID: 30
	private static readonly IntPtr NativeFieldInfoPtr_distance;

	// Token: 0x0400001F RID: 31
	private static readonly IntPtr NativeFieldInfoPtr_materials;

	// Token: 0x04000020 RID: 32
	private static readonly IntPtr NativeFieldInfoPtr_musicCubes;

	// Token: 0x04000021 RID: 33
	private static readonly IntPtr NativeFieldInfoPtr_cubes;

	// Token: 0x04000022 RID: 34
	private static readonly IntPtr NativeFieldInfoPtr_touch;

	// Token: 0x04000023 RID: 35
	private static readonly IntPtr NativeFieldInfoPtr_ray;

	// Token: 0x04000024 RID: 36
	private static readonly IntPtr NativeFieldInfoPtr_hit;

	// Token: 0x04000025 RID: 37
	private static readonly IntPtr NativeFieldInfoPtr_touchPhaseBegan;

	// Token: 0x04000026 RID: 38
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000027 RID: 39
	private static readonly IntPtr NativeMethodInfoPtr_OnTap_Private_Void_Int32_Vector2_0;

	// Token: 0x04000028 RID: 40
	private static readonly IntPtr NativeMethodInfoPtr_OnUp_Private_Void_Int32_Vector2_Single_0;

	// Token: 0x04000029 RID: 41
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x0400002A RID: 42
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
