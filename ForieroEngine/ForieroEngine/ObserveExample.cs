using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class ObserveExample : MonoBehaviour
{
	// Token: 0x06000252 RID: 594 RVA: 0x0000B580 File Offset: 0x00009780
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115665, XrefRangeEnd = 1115671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Callback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObserveExample.NativeMethodInfoPtr_Callback_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0000B5C4 File Offset: 0x000097C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115671, XrefRangeEnd = 1115677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Callback2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObserveExample.NativeMethodInfoPtr_Callback2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000B608 File Offset: 0x00009808
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObserveExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObserveExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x0000B654 File Offset: 0x00009854
	// Note: this type is marked as 'beforefieldinit'.
	static ObserveExample()
	{
		Il2CppClassPointerStore<ObserveExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ObserveExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr);
		ObserveExample.NativeFieldInfoPtr_hoge = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr, "hoge");
		ObserveExample.NativeFieldInfoPtr_test = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr, "test");
		ObserveExample.NativeMethodInfoPtr_Callback_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr, 100663503);
		ObserveExample.NativeMethodInfoPtr_Callback2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr, 100663504);
		ObserveExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObserveExample>.NativeClassPtr, 100663505);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00002C74 File Offset: 0x00000E74
	public ObserveExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000257 RID: 599 RVA: 0x0000B6E8 File Offset: 0x000098E8
	// (set) Token: 0x06000258 RID: 600 RVA: 0x0000B711 File Offset: 0x00009911
	public unsafe string hoge
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObserveExample.NativeFieldInfoPtr_hoge);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObserveExample.NativeFieldInfoPtr_hoge), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000259 RID: 601 RVA: 0x0000B738 File Offset: 0x00009938
	// (set) Token: 0x0600025A RID: 602 RVA: 0x0000B760 File Offset: 0x00009960
	public unsafe ObserveExample.Test test
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObserveExample.NativeFieldInfoPtr_test);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObserveExample.NativeFieldInfoPtr_test)) = value;
		}
	}

	// Token: 0x04000182 RID: 386
	private static readonly IntPtr NativeFieldInfoPtr_hoge;

	// Token: 0x04000183 RID: 387
	private static readonly IntPtr NativeFieldInfoPtr_test;

	// Token: 0x04000184 RID: 388
	private static readonly IntPtr NativeMethodInfoPtr_Callback_Public_Void_0;

	// Token: 0x04000185 RID: 389
	private static readonly IntPtr NativeMethodInfoPtr_Callback2_Private_Void_0;

	// Token: 0x04000186 RID: 390
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000036 RID: 54
	public enum Test
	{
		// Token: 0x04000188 RID: 392
		Hoge,
		// Token: 0x04000189 RID: 393
		Fuga
	}
}
