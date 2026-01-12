using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200003B RID: 59
public class SceneNameExample : MonoBehaviour
{
	// Token: 0x06000276 RID: 630 RVA: 0x0000BC7C File Offset: 0x00009E7C
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SceneNameExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneNameExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneNameExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0000BCC8 File Offset: 0x00009EC8
	// Note: this type is marked as 'beforefieldinit'.
	static SceneNameExample()
	{
		Il2CppClassPointerStore<SceneNameExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SceneNameExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneNameExample>.NativeClassPtr);
		SceneNameExample.NativeFieldInfoPtr_sceneName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneNameExample>.NativeClassPtr, "sceneName");
		SceneNameExample.NativeFieldInfoPtr_sceneName2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneNameExample>.NativeClassPtr, "sceneName2");
		SceneNameExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneNameExample>.NativeClassPtr, 100663509);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00002C74 File Offset: 0x00000E74
	public SceneNameExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000279 RID: 633 RVA: 0x0000BD34 File Offset: 0x00009F34
	// (set) Token: 0x0600027A RID: 634 RVA: 0x0000BD5D File Offset: 0x00009F5D
	public unsafe string sceneName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameExample.NativeFieldInfoPtr_sceneName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameExample.NativeFieldInfoPtr_sceneName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x0600027B RID: 635 RVA: 0x0000BD84 File Offset: 0x00009F84
	// (set) Token: 0x0600027C RID: 636 RVA: 0x0000BDAD File Offset: 0x00009FAD
	public unsafe string sceneName2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameExample.NativeFieldInfoPtr_sceneName2);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameExample.NativeFieldInfoPtr_sceneName2), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000195 RID: 405
	private static readonly IntPtr NativeFieldInfoPtr_sceneName;

	// Token: 0x04000196 RID: 406
	private static readonly IntPtr NativeFieldInfoPtr_sceneName2;

	// Token: 0x04000197 RID: 407
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
