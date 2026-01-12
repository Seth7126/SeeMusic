using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000007 RID: 7
public class LinkListeneriOS : MonoBehaviour
{
	// Token: 0x06000041 RID: 65 RVA: 0x000032EC File Offset: 0x000014EC
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkListeneriOS.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00003330 File Offset: 0x00001530
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LinkListeneriOS()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinkListeneriOS>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkListeneriOS.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000043 RID: 67 RVA: 0x0000337C File Offset: 0x0000157C
	// Note: this type is marked as 'beforefieldinit'.
	static LinkListeneriOS()
	{
		Il2CppClassPointerStore<LinkListeneriOS>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "", "LinkListeneriOS");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinkListeneriOS>.NativeClassPtr);
		LinkListeneriOS.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkListeneriOS>.NativeClassPtr, 100663327);
		LinkListeneriOS.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkListeneriOS>.NativeClassPtr, 100663328);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002F80 File Offset: 0x00001180
	public LinkListeneriOS(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400002A RID: 42
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x0400002B RID: 43
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
