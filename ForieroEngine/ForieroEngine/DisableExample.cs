using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000030 RID: 48
public class DisableExample : MonoBehaviour
{
	// Token: 0x0600023F RID: 575 RVA: 0x0000B1EC File Offset: 0x000093EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115660, XrefRangeEnd = 1115665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DisableExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisableExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisableExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000B238 File Offset: 0x00009438
	// Note: this type is marked as 'beforefieldinit'.
	static DisableExample()
	{
		Il2CppClassPointerStore<DisableExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "DisableExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisableExample>.NativeClassPtr);
		DisableExample.NativeFieldInfoPtr_hoge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisableExample>.NativeClassPtr, "hoge");
		DisableExample.NativeFieldInfoPtr_fuga = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisableExample>.NativeClassPtr, "fuga");
		DisableExample.NativeFieldInfoPtr_audioType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisableExample>.NativeClassPtr, "audioType");
		DisableExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisableExample>.NativeClassPtr, 100663500);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00002C74 File Offset: 0x00000E74
	public DisableExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000242 RID: 578 RVA: 0x0000B2B8 File Offset: 0x000094B8
	// (set) Token: 0x06000243 RID: 579 RVA: 0x0000B2E1 File Offset: 0x000094E1
	public unsafe string hoge
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisableExample.NativeFieldInfoPtr_hoge);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisableExample.NativeFieldInfoPtr_hoge), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000244 RID: 580 RVA: 0x0000B308 File Offset: 0x00009508
	// (set) Token: 0x06000245 RID: 581 RVA: 0x0000B330 File Offset: 0x00009530
	public unsafe int fuga
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisableExample.NativeFieldInfoPtr_fuga);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisableExample.NativeFieldInfoPtr_fuga)) = value;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000246 RID: 582 RVA: 0x0000B354 File Offset: 0x00009554
	// (set) Token: 0x06000247 RID: 583 RVA: 0x0000B37C File Offset: 0x0000957C
	public unsafe AudioType audioType
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisableExample.NativeFieldInfoPtr_audioType);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisableExample.NativeFieldInfoPtr_audioType)) = value;
		}
	}

	// Token: 0x04000172 RID: 370
	private static readonly IntPtr NativeFieldInfoPtr_hoge;

	// Token: 0x04000173 RID: 371
	private static readonly IntPtr NativeFieldInfoPtr_fuga;

	// Token: 0x04000174 RID: 372
	private static readonly IntPtr NativeFieldInfoPtr_audioType;

	// Token: 0x04000175 RID: 373
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
