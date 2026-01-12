using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

// Token: 0x02000338 RID: 824
[ObfuscatedName("KJEMNFMBIMN")]
public sealed class AttributePublicSealedVoBBStUnique : Attribute
{
	// Token: 0x060095F5 RID: 38389 RVA: 0x0031D6A4 File Offset: 0x0031B8A4
	[CallerCount(153)]
	[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AttributePublicSealedVoBBStUnique(Il2CppStringArray param_1 = null)
	{
		if (param_1 == null)
		{
			param_1 = new Il2CppStringArray(0L);
		}
		this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributePublicSealedVoBBStUnique>.NativeClassPtr));
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributePublicSealedVoBBStUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060095F6 RID: 38390 RVA: 0x0031D71B File Offset: 0x0031B91B
	public AttributePublicSealedVoBBStUnique(params string[] BBENHDJJHBB)
		: this(new Il2CppStringArray(BBENHDJJHBB))
	{
	}

	// Token: 0x060095F7 RID: 38391 RVA: 0x0031D72C File Offset: 0x0031B92C
	// Note: this type is marked as 'beforefieldinit'.
	static AttributePublicSealedVoBBStUnique()
	{
		Il2CppClassPointerStore<AttributePublicSealedVoBBStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "KJEMNFMBIMN");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributePublicSealedVoBBStUnique>.NativeClassPtr);
		AttributePublicSealedVoBBStUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributePublicSealedVoBBStUnique>.NativeClassPtr, 100686938);
	}

	// Token: 0x060095F8 RID: 38392 RVA: 0x000619F7 File Offset: 0x0005FBF7
	public AttributePublicSealedVoBBStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400798C RID: 31116
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_0;
}
