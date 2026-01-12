using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class PopupExample : MonoBehaviour
{
	// Token: 0x06000266 RID: 614 RVA: 0x0000B9A4 File Offset: 0x00009BA4
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PopupExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000B9F0 File Offset: 0x00009BF0
	// Note: this type is marked as 'beforefieldinit'.
	static PopupExample()
	{
		Il2CppClassPointerStore<PopupExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "PopupExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupExample>.NativeClassPtr);
		PopupExample.NativeFieldInfoPtr_popup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupExample>.NativeClassPtr, "popup");
		PopupExample.NativeFieldInfoPtr_popup2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupExample>.NativeClassPtr, "popup2");
		PopupExample.NativeFieldInfoPtr_popup3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupExample>.NativeClassPtr, "popup3");
		PopupExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupExample>.NativeClassPtr, 100663507);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00002C74 File Offset: 0x00000E74
	public PopupExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x06000269 RID: 617 RVA: 0x0000BA70 File Offset: 0x00009C70
	// (set) Token: 0x0600026A RID: 618 RVA: 0x0000BA99 File Offset: 0x00009C99
	public unsafe string popup
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupExample.NativeFieldInfoPtr_popup);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupExample.NativeFieldInfoPtr_popup), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x0600026B RID: 619 RVA: 0x0000BAC0 File Offset: 0x00009CC0
	// (set) Token: 0x0600026C RID: 620 RVA: 0x0000BAE8 File Offset: 0x00009CE8
	public unsafe int popup2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupExample.NativeFieldInfoPtr_popup2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupExample.NativeFieldInfoPtr_popup2)) = value;
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x0600026D RID: 621 RVA: 0x0000BB0C File Offset: 0x00009D0C
	// (set) Token: 0x0600026E RID: 622 RVA: 0x0000BB34 File Offset: 0x00009D34
	public unsafe float popup3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupExample.NativeFieldInfoPtr_popup3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupExample.NativeFieldInfoPtr_popup3)) = value;
		}
	}

	// Token: 0x0400018F RID: 399
	private static readonly IntPtr NativeFieldInfoPtr_popup;

	// Token: 0x04000190 RID: 400
	private static readonly IntPtr NativeFieldInfoPtr_popup2;

	// Token: 0x04000191 RID: 401
	private static readonly IntPtr NativeFieldInfoPtr_popup3;

	// Token: 0x04000192 RID: 402
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
