using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x020003FC RID: 1020
public class PianoKey : MonoBehaviour
{
	// Token: 0x0600B68C RID: 46732 RVA: 0x003C801C File Offset: 0x003C621C
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PianoKey()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PianoKey>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PianoKey.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B68D RID: 46733 RVA: 0x003C8068 File Offset: 0x003C6268
	// Note: this type is marked as 'beforefieldinit'.
	static PianoKey()
	{
		Il2CppClassPointerStore<PianoKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PianoKey");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PianoKey>.NativeClassPtr);
		PianoKey.NativeFieldInfoPtr_IsOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PianoKey>.NativeClassPtr, "IsOn");
		PianoKey.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PianoKey>.NativeClassPtr, 100692426);
	}

	// Token: 0x0600B68E RID: 46734 RVA: 0x000057FC File Offset: 0x000039FC
	public PianoKey(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170022D1 RID: 8913
	// (get) Token: 0x0600B68F RID: 46735 RVA: 0x003C80C0 File Offset: 0x003C62C0
	// (set) Token: 0x0600B690 RID: 46736 RVA: 0x003C80E8 File Offset: 0x003C62E8
	public unsafe bool IsOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PianoKey.NativeFieldInfoPtr_IsOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PianoKey.NativeFieldInfoPtr_IsOn)) = value;
		}
	}

	// Token: 0x0400945D RID: 37981
	private static readonly IntPtr NativeFieldInfoPtr_IsOn;

	// Token: 0x0400945E RID: 37982
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
