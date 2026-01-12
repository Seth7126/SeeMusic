using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000007 RID: 7
public class MTCExample : MonoBehaviour
{
	// Token: 0x06000052 RID: 82 RVA: 0x00003494 File Offset: 0x00001694
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942111, XrefRangeEnd = 942132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MTCExample.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000034D8 File Offset: 0x000016D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942132, XrefRangeEnd = 942137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MTCExample.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x0000351C File Offset: 0x0000171C
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MTCExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MTCExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MTCExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00003568 File Offset: 0x00001768
	[CallerCount(0)]
	public unsafe void _Start_b__2_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MTCExample.NativeMethodInfoPtr__Start_b__2_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000056 RID: 86 RVA: 0x000035AC File Offset: 0x000017AC
	// Note: this type is marked as 'beforefieldinit'.
	static MTCExample()
	{
		Il2CppClassPointerStore<MTCExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MTCExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MTCExample>.NativeClassPtr);
		MTCExample.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MTCExample>.NativeClassPtr, "text");
		MTCExample.NativeFieldInfoPtr_update = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MTCExample>.NativeClassPtr, "update");
		MTCExample.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MTCExample>.NativeClassPtr, 100663327);
		MTCExample.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MTCExample>.NativeClassPtr, 100663328);
		MTCExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MTCExample>.NativeClassPtr, 100663329);
		MTCExample.NativeMethodInfoPtr__Start_b__2_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MTCExample>.NativeClassPtr, 100663330);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00002160 File Offset: 0x00000360
	public MTCExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x06000058 RID: 88 RVA: 0x00003654 File Offset: 0x00001854
	// (set) Token: 0x06000059 RID: 89 RVA: 0x00003688 File Offset: 0x00001888
	public unsafe Text text
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MTCExample.NativeFieldInfoPtr_text);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MTCExample.NativeFieldInfoPtr_text), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x0600005A RID: 90 RVA: 0x000036B0 File Offset: 0x000018B0
	// (set) Token: 0x0600005B RID: 91 RVA: 0x000036D8 File Offset: 0x000018D8
	public unsafe bool update
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MTCExample.NativeFieldInfoPtr_update);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MTCExample.NativeFieldInfoPtr_update)) = value;
		}
	}

	// Token: 0x04000033 RID: 51
	private static readonly IntPtr NativeFieldInfoPtr_text;

	// Token: 0x04000034 RID: 52
	private static readonly IntPtr NativeFieldInfoPtr_update;

	// Token: 0x04000035 RID: 53
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000036 RID: 54
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000037 RID: 55
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000038 RID: 56
	private static readonly IntPtr NativeMethodInfoPtr__Start_b__2_0_Private_Void_0;
}
