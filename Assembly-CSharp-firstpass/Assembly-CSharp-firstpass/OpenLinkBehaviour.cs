using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class OpenLinkBehaviour : MonoBehaviour
{
	// Token: 0x0600003A RID: 58 RVA: 0x00003148 File Offset: 0x00001348
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029806, XrefRangeEnd = 1029817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenLinkBehaviour.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x0000318C File Offset: 0x0000138C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Open()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenLinkBehaviour.NativeMethodInfoPtr_Open_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600003C RID: 60 RVA: 0x000031D0 File Offset: 0x000013D0
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe OpenLinkBehaviour()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenLinkBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x0000321C File Offset: 0x0000141C
	// Note: this type is marked as 'beforefieldinit'.
	static OpenLinkBehaviour()
	{
		Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "", "OpenLinkBehaviour");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr);
		OpenLinkBehaviour.NativeFieldInfoPtr_Url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr, "Url");
		OpenLinkBehaviour.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr, 100663324);
		OpenLinkBehaviour.NativeMethodInfoPtr_Open_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr, 100663325);
		OpenLinkBehaviour.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenLinkBehaviour>.NativeClassPtr, 100663326);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00002F80 File Offset: 0x00001180
	public OpenLinkBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x0600003F RID: 63 RVA: 0x0000329C File Offset: 0x0000149C
	// (set) Token: 0x06000040 RID: 64 RVA: 0x000032C5 File Offset: 0x000014C5
	public unsafe string Url
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenLinkBehaviour.NativeFieldInfoPtr_Url);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenLinkBehaviour.NativeFieldInfoPtr_Url), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000026 RID: 38
	private static readonly IntPtr NativeFieldInfoPtr_Url;

	// Token: 0x04000027 RID: 39
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000028 RID: 40
	private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Void_0;

	// Token: 0x04000029 RID: 41
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
