using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000090 RID: 144
[ObfuscatedName("BPJAPCIPHOD")]
public static class ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique : Object
{
	// Token: 0x060019FF RID: 6655 RVA: 0x00093710 File Offset: 0x00091910
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 70955, XrefRangeEnd = 70960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Public_Static_Void_Object_String_PDM_0(Object param_0, string param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique.NativeMethodInfoPtr_Method_Public_Static_Void_Object_String_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x00093774 File Offset: 0x00091974
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 70960, XrefRangeEnd = 70962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Public_Static_Void_Object_Int32_String_PDM_0(Object param_0, int param_1, string param_2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique.NativeMethodInfoPtr_Method_Public_Static_Void_Object_Int32_String_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x000937EC File Offset: 0x000919EC
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BPJAPCIPHOD");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique.NativeMethodInfoPtr_Method_Public_Static_Void_Object_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique>.NativeClassPtr, 100667637);
		ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique.NativeMethodInfoPtr_Method_Public_Static_Void_Object_Int32_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique>.NativeClassPtr, 100667638);
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedNBVoJEObNAStDLHHVoJEUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04001584 RID: 5508
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Void_Object_String_PDM_0;

	// Token: 0x04001585 RID: 5509
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Void_Object_Int32_String_PDM_0;
}
