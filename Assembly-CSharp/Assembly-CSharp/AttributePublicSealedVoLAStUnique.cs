using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200005D RID: 93
[ObfuscatedName("FJFMPMJDFGM")]
public sealed class AttributePublicSealedVoLAStUnique : Attribute
{
	// Token: 0x060010A4 RID: 4260 RVA: 0x0006195C File Offset: 0x0005FB5C
	[CallerCount(153)]
	[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52615, XrefRangeEnd = 52616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AttributePublicSealedVoLAStUnique(string param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributePublicSealedVoLAStUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributePublicSealedVoLAStUnique.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x000619BE File Offset: 0x0005FBBE
	// Note: this type is marked as 'beforefieldinit'.
	static AttributePublicSealedVoLAStUnique()
	{
		Il2CppClassPointerStore<AttributePublicSealedVoLAStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FJFMPMJDFGM");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributePublicSealedVoLAStUnique>.NativeClassPtr);
		AttributePublicSealedVoLAStUnique.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributePublicSealedVoLAStUnique>.NativeClassPtr, 100666299);
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x000619F7 File Offset: 0x0005FBF7
	public AttributePublicSealedVoLAStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000DFC RID: 3580
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
}
