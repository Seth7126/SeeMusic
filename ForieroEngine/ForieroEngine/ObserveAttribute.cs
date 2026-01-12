using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class ObserveAttribute : PropertyAttribute
{
	// Token: 0x060001D3 RID: 467 RVA: 0x000098E4 File Offset: 0x00007AE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObserveAttribute(Il2CppStringArray callbackNames = null)
	{
		if (callbackNames == null)
		{
			callbackNames = new Il2CppStringArray(0L);
		}
		this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObserveAttribute>.NativeClassPtr));
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callbackNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObserveAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000995B File Offset: 0x00007B5B
	public ObserveAttribute(params string[] callbackNames)
		: this(new Il2CppStringArray(callbackNames))
	{
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0000996C File Offset: 0x00007B6C
	// Note: this type is marked as 'beforefieldinit'.
	static ObserveAttribute()
	{
		Il2CppClassPointerStore<ObserveAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ObserveAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObserveAttribute>.NativeClassPtr);
		ObserveAttribute.NativeFieldInfoPtr_callbackNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObserveAttribute>.NativeClassPtr, "callbackNames");
		ObserveAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObserveAttribute>.NativeClassPtr, 100663470);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00009324 File Offset: 0x00007524
	public ObserveAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060001D7 RID: 471 RVA: 0x000099C4 File Offset: 0x00007BC4
	// (set) Token: 0x060001D8 RID: 472 RVA: 0x000099F8 File Offset: 0x00007BF8
	public unsafe Il2CppStringArray callbackNames
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObserveAttribute.NativeFieldInfoPtr_callbackNames);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObserveAttribute.NativeFieldInfoPtr_callbackNames), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000140 RID: 320
	private static readonly IntPtr NativeFieldInfoPtr_callbackNames;

	// Token: 0x04000141 RID: 321
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0;
}
