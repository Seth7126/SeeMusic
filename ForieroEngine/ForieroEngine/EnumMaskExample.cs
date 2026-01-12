using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class EnumMaskExample : MonoBehaviour
{
	// Token: 0x0600024D RID: 589 RVA: 0x0000B490 File Offset: 0x00009690
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EnumMaskExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumMaskExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMaskExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000B4DC File Offset: 0x000096DC
	// Note: this type is marked as 'beforefieldinit'.
	static EnumMaskExample()
	{
		Il2CppClassPointerStore<EnumMaskExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EnumMaskExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumMaskExample>.NativeClassPtr);
		EnumMaskExample.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMaskExample>.NativeClassPtr, "m_Flags");
		EnumMaskExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMaskExample>.NativeClassPtr, 100663502);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00002C74 File Offset: 0x00000E74
	public EnumMaskExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000250 RID: 592 RVA: 0x0000B534 File Offset: 0x00009734
	// (set) Token: 0x06000251 RID: 593 RVA: 0x0000B55C File Offset: 0x0000975C
	public unsafe EnumMaskExample.Flags m_Flags
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMaskExample.NativeFieldInfoPtr_m_Flags);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMaskExample.NativeFieldInfoPtr_m_Flags)) = value;
		}
	}

	// Token: 0x0400017B RID: 379
	private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

	// Token: 0x0400017C RID: 380
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000034 RID: 52
	[Flags]
	public enum Flags
	{
		// Token: 0x0400017E RID: 382
		foo = 1,
		// Token: 0x0400017F RID: 383
		bar = 2,
		// Token: 0x04000180 RID: 384
		baz = 4,
		// Token: 0x04000181 RID: 385
		qux = 8
	}
}
