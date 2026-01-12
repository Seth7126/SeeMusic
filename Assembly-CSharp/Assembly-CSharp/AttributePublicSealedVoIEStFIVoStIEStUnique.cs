using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000165 RID: 357
[ObfuscatedName("AHHBLLAAHGL")]
public sealed class AttributePublicSealedVoIEStFIVoStIEStUnique : Attribute
{
	// Token: 0x0600432D RID: 17197 RVA: 0x001694B4 File Offset: 0x001676B4
	[CallerCount(153)]
	[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AttributePublicSealedVoIEStFIVoStIEStUnique(string param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributePublicSealedVoIEStFIVoStIEStUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributePublicSealedVoIEStFIVoStIEStUnique.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600432E RID: 17198 RVA: 0x00169518 File Offset: 0x00167718
	[CallerCount(153)]
	[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AttributePublicSealedVoIEStFIVoStIEStUnique(string param_1, string param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributePublicSealedVoIEStFIVoStIEStUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributePublicSealedVoIEStFIVoStIEStUnique.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600432F RID: 17199 RVA: 0x00169594 File Offset: 0x00167794
	// Note: this type is marked as 'beforefieldinit'.
	static AttributePublicSealedVoIEStFIVoStIEStUnique()
	{
		Il2CppClassPointerStore<AttributePublicSealedVoIEStFIVoStIEStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AHHBLLAAHGL");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributePublicSealedVoIEStFIVoStIEStUnique>.NativeClassPtr);
		AttributePublicSealedVoIEStFIVoStIEStUnique.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributePublicSealedVoIEStFIVoStIEStUnique>.NativeClassPtr, 100674217);
		AttributePublicSealedVoIEStFIVoStIEStUnique.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributePublicSealedVoIEStFIVoStIEStUnique>.NativeClassPtr, 100674218);
	}

	// Token: 0x06004330 RID: 17200 RVA: 0x000619F7 File Offset: 0x0005FBF7
	public AttributePublicSealedVoIEStFIVoStIEStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04003711 RID: 14097
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	// Token: 0x04003712 RID: 14098
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;
}
