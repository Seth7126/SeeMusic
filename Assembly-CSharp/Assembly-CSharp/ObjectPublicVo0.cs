using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000095 RID: 149
[ObfuscatedName("ADOIJMBOJKP")]
public class ObjectPublicVo0 : Object
{
	// Token: 0x06001B85 RID: 7045 RVA: 0x0009D874 File Offset: 0x0009BA74
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicVo0()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVo0>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06001B86 RID: 7046 RVA: 0x0009D8BF File Offset: 0x0009BABF
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicVo0()
	{
		Il2CppClassPointerStore<ObjectPublicVo0>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ADOIJMBOJKP");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVo0>.NativeClassPtr);
		ObjectPublicVo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVo0>.NativeClassPtr, 100667994);
	}

	// Token: 0x06001B87 RID: 7047 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicVo0(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040016F4 RID: 5876
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
