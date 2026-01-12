using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class ReadOnlyWhenPlayingAttribute : PropertyAttribute
{
	// Token: 0x06000212 RID: 530 RVA: 0x0000A8A4 File Offset: 0x00008AA4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ReadOnlyWhenPlayingAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReadOnlyWhenPlayingAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadOnlyWhenPlayingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000A8EF File Offset: 0x00008AEF
	// Note: this type is marked as 'beforefieldinit'.
	static ReadOnlyWhenPlayingAttribute()
	{
		Il2CppClassPointerStore<ReadOnlyWhenPlayingAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ReadOnlyWhenPlayingAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReadOnlyWhenPlayingAttribute>.NativeClassPtr);
		ReadOnlyWhenPlayingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadOnlyWhenPlayingAttribute>.NativeClassPtr, 100663491);
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00009324 File Offset: 0x00007524
	public ReadOnlyWhenPlayingAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400015E RID: 350
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
