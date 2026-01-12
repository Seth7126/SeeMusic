using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

// Token: 0x02000471 RID: 1137
[ObfuscatedName("HFENDIMIDBB")]
public class Object1PublicVoBDStKNFfFDOGStEGVoUnique : ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique
{
	// Token: 0x0600D035 RID: 53301 RVA: 0x0044D6A4 File Offset: 0x0044B8A4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 158469, RefRangeEnd = 158470, XrefRangeStart = 158469, XrefRangeEnd = 158470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicVoBDStKNFfFDOGStEGVoUnique(Il2CppStringArray param_1, FfmpegCommand param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicVoBDStKNFfFDOGStEGVoUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicVoBDStKNFfFDOGStEGVoUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600D036 RID: 53302 RVA: 0x0044D720 File Offset: 0x0044B920
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 491751, XrefRangeEnd = 491776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Protected_Virtual_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicVoBDStKNFfFDOGStEGVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600D037 RID: 53303 RVA: 0x0044D778 File Offset: 0x0044B978
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 491776, XrefRangeEnd = 491796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Protected_Virtual_Void_String_Int32_0(string param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicVoBDStKNFfFDOGStEGVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600D038 RID: 53304 RVA: 0x0044D7F0 File Offset: 0x0044B9F0
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicVoBDStKNFfFDOGStEGVoUnique()
	{
		Il2CppClassPointerStore<Object1PublicVoBDStKNFfFDOGStEGVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "HFENDIMIDBB");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicVoBDStKNFfFDOGStEGVoUnique>.NativeClassPtr);
		Object1PublicVoBDStKNFfFDOGStEGVoUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicVoBDStKNFfFDOGStEGVoUnique>.NativeClassPtr, 100696186);
		Object1PublicVoBDStKNFfFDOGStEGVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicVoBDStKNFfFDOGStEGVoUnique>.NativeClassPtr, 100696187);
		Object1PublicVoBDStKNFfFDOGStEGVoUnique.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicVoBDStKNFfFDOGStEGVoUnique>.NativeClassPtr, 100696188);
	}

	// Token: 0x0600D039 RID: 53305 RVA: 0x00160E74 File Offset: 0x0015F074
	public Object1PublicVoBDStKNFfFDOGStEGVoUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400A8A4 RID: 43172
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x0400A8A5 RID: 43173
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_String_0;

	// Token: 0x0400A8A6 RID: 43174
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0;
}
