using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class FrameLimiter : MonoBehaviour
{
	// Token: 0x060000FA RID: 250 RVA: 0x00006360 File Offset: 0x00004560
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114803, XrefRangeEnd = 1114805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameLimiter.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x000063A4 File Offset: 0x000045A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114805, XrefRangeEnd = 1114819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameLimiter.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x000063E8 File Offset: 0x000045E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FrameLimiter()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameLimiter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00006434 File Offset: 0x00004634
	// Note: this type is marked as 'beforefieldinit'.
	static FrameLimiter()
	{
		Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "FrameLimiter");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr);
		FrameLimiter.NativeFieldInfoPtr_desiredFPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr, "desiredFPS");
		FrameLimiter.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr, 100663409);
		FrameLimiter.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr, 100663410);
		FrameLimiter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameLimiter>.NativeClassPtr, 100663411);
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00002C74 File Offset: 0x00000E74
	public FrameLimiter(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060000FF RID: 255 RVA: 0x000064B4 File Offset: 0x000046B4
	// (set) Token: 0x06000100 RID: 256 RVA: 0x000064DC File Offset: 0x000046DC
	public unsafe int desiredFPS
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FrameLimiter.NativeFieldInfoPtr_desiredFPS);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FrameLimiter.NativeFieldInfoPtr_desiredFPS)) = value;
		}
	}

	// Token: 0x040000BD RID: 189
	private static readonly IntPtr NativeFieldInfoPtr_desiredFPS;

	// Token: 0x040000BE RID: 190
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040000BF RID: 191
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x040000C0 RID: 192
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
