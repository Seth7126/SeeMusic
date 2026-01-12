using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class PasswordExample : MonoBehaviour
{
	// Token: 0x0600025B RID: 603 RVA: 0x0000B784 File Offset: 0x00009984
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PasswordExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasswordExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000B7D0 File Offset: 0x000099D0
	// Note: this type is marked as 'beforefieldinit'.
	static PasswordExample()
	{
		Il2CppClassPointerStore<PasswordExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "PasswordExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr);
		PasswordExample.NativeFieldInfoPtr_pass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr, "pass");
		PasswordExample.NativeFieldInfoPtr_pass2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr, "pass2");
		PasswordExample.NativeFieldInfoPtr_pass3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr, "pass3");
		PasswordExample.NativeFieldInfoPtr_pass4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr, "pass4");
		PasswordExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordExample>.NativeClassPtr, 100663506);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00002C74 File Offset: 0x00000E74
	public PasswordExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x0600025E RID: 606 RVA: 0x0000B864 File Offset: 0x00009A64
	// (set) Token: 0x0600025F RID: 607 RVA: 0x0000B88D File Offset: 0x00009A8D
	public unsafe string pass
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000260 RID: 608 RVA: 0x0000B8B4 File Offset: 0x00009AB4
	// (set) Token: 0x06000261 RID: 609 RVA: 0x0000B8DD File Offset: 0x00009ADD
	public unsafe string pass2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass2);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass2), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x06000262 RID: 610 RVA: 0x0000B904 File Offset: 0x00009B04
	// (set) Token: 0x06000263 RID: 611 RVA: 0x0000B92D File Offset: 0x00009B2D
	public unsafe string pass3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass3);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass3), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x06000264 RID: 612 RVA: 0x0000B954 File Offset: 0x00009B54
	// (set) Token: 0x06000265 RID: 613 RVA: 0x0000B97D File Offset: 0x00009B7D
	public unsafe string pass4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass4);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordExample.NativeFieldInfoPtr_pass4), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x0400018A RID: 394
	private static readonly IntPtr NativeFieldInfoPtr_pass;

	// Token: 0x0400018B RID: 395
	private static readonly IntPtr NativeFieldInfoPtr_pass2;

	// Token: 0x0400018C RID: 396
	private static readonly IntPtr NativeFieldInfoPtr_pass3;

	// Token: 0x0400018D RID: 397
	private static readonly IntPtr NativeFieldInfoPtr_pass4;

	// Token: 0x0400018E RID: 398
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
