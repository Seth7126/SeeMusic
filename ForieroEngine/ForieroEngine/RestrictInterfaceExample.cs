using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class RestrictInterfaceExample : MonoBehaviour
{
	// Token: 0x06000271 RID: 625 RVA: 0x0000BB7C File Offset: 0x00009D7C
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RestrictInterfaceExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RestrictInterfaceExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RestrictInterfaceExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000BBC8 File Offset: 0x00009DC8
	// Note: this type is marked as 'beforefieldinit'.
	static RestrictInterfaceExample()
	{
		Il2CppClassPointerStore<RestrictInterfaceExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "RestrictInterfaceExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RestrictInterfaceExample>.NativeClassPtr);
		RestrictInterfaceExample.NativeFieldInfoPtr_m_LayoutElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictInterfaceExample>.NativeClassPtr, "m_LayoutElement");
		RestrictInterfaceExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RestrictInterfaceExample>.NativeClassPtr, 100663508);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00002C74 File Offset: 0x00000E74
	public RestrictInterfaceExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000274 RID: 628 RVA: 0x0000BC20 File Offset: 0x00009E20
	// (set) Token: 0x06000275 RID: 629 RVA: 0x0000BC54 File Offset: 0x00009E54
	public unsafe Il2CppReferenceArray<Object> m_LayoutElement
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictInterfaceExample.NativeFieldInfoPtr_m_LayoutElement);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictInterfaceExample.NativeFieldInfoPtr_m_LayoutElement), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000193 RID: 403
	private static readonly IntPtr NativeFieldInfoPtr_m_LayoutElement;

	// Token: 0x04000194 RID: 404
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
