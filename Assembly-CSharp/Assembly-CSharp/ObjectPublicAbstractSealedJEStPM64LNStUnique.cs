using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000451 RID: 1105
[ObfuscatedName("FMBCIJMBOHF")]
public static class ObjectPublicAbstractSealedJEStPM64LNStUnique : Object
{
	// Token: 0x0600C95E RID: 51550 RVA: 0x004297BC File Offset: 0x004279BC
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 475959, RefRangeEnd = 475962, XrefRangeStart = 475950, XrefRangeEnd = 475959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Method_Public_Static_String_EnumNPublicSealedvaNOSTPETE5vUnique_String_0(ObjectPublicAbstractSealedJEStPM64LNStUnique.EnumNPublicSealedvaNOSTPETE5vUnique param_0, string param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_0;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedJEStPM64LNStUnique.NativeMethodInfoPtr_Method_Public_Static_String_EnumNPublicSealedvaNOSTPETE5vUnique_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600C95F RID: 51551 RVA: 0x00429822 File Offset: 0x00427A22
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedJEStPM64LNStUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedJEStPM64LNStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FMBCIJMBOHF");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedJEStPM64LNStUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedJEStPM64LNStUnique.NativeMethodInfoPtr_Method_Public_Static_String_EnumNPublicSealedvaNOSTPETE5vUnique_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedJEStPM64LNStUnique>.NativeClassPtr, 100695295);
	}

	// Token: 0x0600C960 RID: 51552 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedJEStPM64LNStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400A371 RID: 41841
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_String_EnumNPublicSealedvaNOSTPETE5vUnique_String_0;

	// Token: 0x02000452 RID: 1106
	[ObfuscatedName("FMBCIJMBOHF/FLAKOAENHMK")]
	public enum EnumNPublicSealedvaNOSTPETE5vUnique
	{
		// Token: 0x0400A373 RID: 41843
		EnumValue0,
		// Token: 0x0400A374 RID: 41844
		STREAMING_ASSETS_PATH,
		// Token: 0x0400A375 RID: 41845
		PERSISTENT_DATA_PATH,
		// Token: 0x0400A376 RID: 41846
		TEMPORARY_CACHE_PATH
	}
}
