using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class CompactAttributeExample : MonoBehaviour
{
	// Token: 0x06000230 RID: 560 RVA: 0x0000AF1C File Offset: 0x0000911C
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CompactAttributeExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompactAttributeExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000AF68 File Offset: 0x00009168
	// Note: this type is marked as 'beforefieldinit'.
	static CompactAttributeExample()
	{
		Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "CompactAttributeExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr);
		CompactAttributeExample.NativeFieldInfoPtr_vector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, "vector2");
		CompactAttributeExample.NativeFieldInfoPtr_vector3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, "vector3");
		CompactAttributeExample.NativeFieldInfoPtr_vector4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, "vector4");
		CompactAttributeExample.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, "rect");
		CompactAttributeExample.NativeFieldInfoPtr_quaternion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, "quaternion");
		CompactAttributeExample.NativeFieldInfoPtr_bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, "bounds");
		CompactAttributeExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompactAttributeExample>.NativeClassPtr, 100663499);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00002C74 File Offset: 0x00000E74
	public CompactAttributeExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000233 RID: 563 RVA: 0x0000B024 File Offset: 0x00009224
	// (set) Token: 0x06000234 RID: 564 RVA: 0x0000B04C File Offset: 0x0000924C
	public unsafe Vector2 vector2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_vector2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_vector2)) = value;
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000235 RID: 565 RVA: 0x0000B070 File Offset: 0x00009270
	// (set) Token: 0x06000236 RID: 566 RVA: 0x0000B098 File Offset: 0x00009298
	public unsafe Vector3 vector3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_vector3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_vector3)) = value;
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x06000237 RID: 567 RVA: 0x0000B0BC File Offset: 0x000092BC
	// (set) Token: 0x06000238 RID: 568 RVA: 0x0000B0E4 File Offset: 0x000092E4
	public unsafe Vector4 vector4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_vector4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_vector4)) = value;
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000239 RID: 569 RVA: 0x0000B108 File Offset: 0x00009308
	// (set) Token: 0x0600023A RID: 570 RVA: 0x0000B130 File Offset: 0x00009330
	public unsafe Rect rect
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_rect);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_rect)) = value;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600023B RID: 571 RVA: 0x0000B154 File Offset: 0x00009354
	// (set) Token: 0x0600023C RID: 572 RVA: 0x0000B17C File Offset: 0x0000937C
	public unsafe Quaternion quaternion
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_quaternion);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_quaternion)) = value;
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x0600023D RID: 573 RVA: 0x0000B1A0 File Offset: 0x000093A0
	// (set) Token: 0x0600023E RID: 574 RVA: 0x0000B1C8 File Offset: 0x000093C8
	public unsafe Bounds bounds
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_bounds);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompactAttributeExample.NativeFieldInfoPtr_bounds)) = value;
		}
	}

	// Token: 0x0400016B RID: 363
	private static readonly IntPtr NativeFieldInfoPtr_vector2;

	// Token: 0x0400016C RID: 364
	private static readonly IntPtr NativeFieldInfoPtr_vector3;

	// Token: 0x0400016D RID: 365
	private static readonly IntPtr NativeFieldInfoPtr_vector4;

	// Token: 0x0400016E RID: 366
	private static readonly IntPtr NativeFieldInfoPtr_rect;

	// Token: 0x0400016F RID: 367
	private static readonly IntPtr NativeFieldInfoPtr_quaternion;

	// Token: 0x04000170 RID: 368
	private static readonly IntPtr NativeFieldInfoPtr_bounds;

	// Token: 0x04000171 RID: 369
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
