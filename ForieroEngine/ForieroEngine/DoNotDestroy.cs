using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class DoNotDestroy : MonoBehaviour
{
	// Token: 0x060000F6 RID: 246 RVA: 0x00006278 File Offset: 0x00004478
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114798, XrefRangeEnd = 1114803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoNotDestroy.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000062BC File Offset: 0x000044BC
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DoNotDestroy()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DoNotDestroy>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoNotDestroy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x00006308 File Offset: 0x00004508
	// Note: this type is marked as 'beforefieldinit'.
	static DoNotDestroy()
	{
		Il2CppClassPointerStore<DoNotDestroy>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "DoNotDestroy");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DoNotDestroy>.NativeClassPtr);
		DoNotDestroy.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoNotDestroy>.NativeClassPtr, 100663407);
		DoNotDestroy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoNotDestroy>.NativeClassPtr, 100663408);
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00002C74 File Offset: 0x00000E74
	public DoNotDestroy(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040000BB RID: 187
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040000BC RID: 188
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
