using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200003D RID: 61
public class SortedEnumPopupExample : MonoBehaviour
{
	// Token: 0x06000282 RID: 642 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedEnumPopupExample.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0000BF0C File Offset: 0x0000A10C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedEnumPopupExample.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000284 RID: 644 RVA: 0x0000BF50 File Offset: 0x0000A150
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SortedEnumPopupExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedEnumPopupExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000285 RID: 645 RVA: 0x0000BF9C File Offset: 0x0000A19C
	// Note: this type is marked as 'beforefieldinit'.
	static SortedEnumPopupExample()
	{
		Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SortedEnumPopupExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr);
		SortedEnumPopupExample.NativeFieldInfoPtr_testEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr, "testEnum");
		SortedEnumPopupExample.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr, 100663511);
		SortedEnumPopupExample.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr, 100663512);
		SortedEnumPopupExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedEnumPopupExample>.NativeClassPtr, 100663513);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00002C74 File Offset: 0x00000E74
	public SortedEnumPopupExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x06000287 RID: 647 RVA: 0x0000C01C File Offset: 0x0000A21C
	// (set) Token: 0x06000288 RID: 648 RVA: 0x0000C044 File Offset: 0x0000A244
	public unsafe SortedEnumPopupExample.TestEnum testEnum
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedEnumPopupExample.NativeFieldInfoPtr_testEnum);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortedEnumPopupExample.NativeFieldInfoPtr_testEnum)) = value;
		}
	}

	// Token: 0x0400019A RID: 410
	private static readonly IntPtr NativeFieldInfoPtr_testEnum;

	// Token: 0x0400019B RID: 411
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x0400019C RID: 412
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x0400019D RID: 413
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200003E RID: 62
	public enum TestEnum
	{
		// Token: 0x0400019F RID: 415
		z,
		// Token: 0x040001A0 RID: 416
		f,
		// Token: 0x040001A1 RID: 417
		t,
		// Token: 0x040001A2 RID: 418
		x
	}
}
