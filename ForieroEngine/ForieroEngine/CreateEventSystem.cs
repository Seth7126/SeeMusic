using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200000D RID: 13
public class CreateEventSystem : MonoBehaviour
{
	// Token: 0x060000DE RID: 222 RVA: 0x00005D7C File Offset: 0x00003F7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114714, XrefRangeEnd = 1114743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateEventSystem.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00005DC0 File Offset: 0x00003FC0
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CreateEventSystem()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreateEventSystem>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateEventSystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00005E0C File Offset: 0x0000400C
	// Note: this type is marked as 'beforefieldinit'.
	static CreateEventSystem()
	{
		Il2CppClassPointerStore<CreateEventSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "CreateEventSystem");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreateEventSystem>.NativeClassPtr);
		CreateEventSystem.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateEventSystem>.NativeClassPtr, 100663398);
		CreateEventSystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateEventSystem>.NativeClassPtr, 100663399);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00002C74 File Offset: 0x00000E74
	public CreateEventSystem(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040000AD RID: 173
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x040000AE RID: 174
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
