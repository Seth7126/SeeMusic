using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

// Token: 0x02000319 RID: 793
[ObfuscatedName("DJPPJFGOKEI")]
public class Object1PublicOGVoEGStMIInBDVoKNStUnique : ObjectPublicAbstractIDisposableInDPLJInStCDFfLi1ByUnique
{
	// Token: 0x06008F39 RID: 36665 RVA: 0x002F3BB0 File Offset: 0x002F1DB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 328387, XrefRangeEnd = 328407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicOGVoEGStMIInBDVoKNStUnique.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008F3A RID: 36666 RVA: 0x002F3C28 File Offset: 0x002F1E28
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 158469, RefRangeEnd = 158470, XrefRangeStart = 158469, XrefRangeEnd = 158470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicOGVoEGStMIInBDVoKNStUnique(Il2CppStringArray param_1, FfmpegCommand param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicOGVoEGStMIInBDVoKNStUnique>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicOGVoEGStMIInBDVoKNStUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008F3B RID: 36667 RVA: 0x002F3CA4 File Offset: 0x002F1EA4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 328407, XrefRangeEnd = 328489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Protected_Virtual_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicOGVoEGStMIInBDVoKNStUnique.NativeMethodInfoPtr_Method_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06008F3C RID: 36668 RVA: 0x002F3CFC File Offset: 0x002F1EFC
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicOGVoEGStMIInBDVoKNStUnique()
	{
		Il2CppClassPointerStore<Object1PublicOGVoEGStMIInBDVoKNStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DJPPJFGOKEI");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicOGVoEGStMIInBDVoKNStUnique>.NativeClassPtr);
		Object1PublicOGVoEGStMIInBDVoKNStUnique.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicOGVoEGStMIInBDVoKNStUnique>.NativeClassPtr, 100685730);
		Object1PublicOGVoEGStMIInBDVoKNStUnique.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicOGVoEGStMIInBDVoKNStUnique>.NativeClassPtr, 100685731);
		Object1PublicOGVoEGStMIInBDVoKNStUnique.NativeMethodInfoPtr_Method_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicOGVoEGStMIInBDVoKNStUnique>.NativeClassPtr, 100685732);
	}

	// Token: 0x06008F3D RID: 36669 RVA: 0x00160E74 File Offset: 0x0015F074
	public Object1PublicOGVoEGStMIInBDVoKNStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040073E7 RID: 29671
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0;

	// Token: 0x040073E8 RID: 29672
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x040073E9 RID: 29673
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_String_0;
}
