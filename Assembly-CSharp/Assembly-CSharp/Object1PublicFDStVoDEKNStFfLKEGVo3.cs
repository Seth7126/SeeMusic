using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

// Token: 0x02000344 RID: 836
[ObfuscatedName("FAKENBCAPAB")]
public class Object1PublicFDStVoDEKNStFfLKEGVo3 : ObjectPublicAbstractIDisposableInDPLJInStJOLi1ByBoUnique
{
	// Token: 0x06009739 RID: 38713 RVA: 0x0032464C File Offset: 0x0032284C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345477, XrefRangeEnd = 345559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Protected_Virtual_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicFDStVoDEKNStFfLKEGVo3.NativeMethodInfoPtr_Method_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600973A RID: 38714 RVA: 0x003246A4 File Offset: 0x003228A4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 29116, RefRangeEnd = 29117, XrefRangeStart = 29116, XrefRangeEnd = 29117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicFDStVoDEKNStFfLKEGVo3(Il2CppStringArray param_1, FfmpegCommand param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo3>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicFDStVoDEKNStFfLKEGVo3.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600973B RID: 38715 RVA: 0x00324720 File Offset: 0x00322920
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345559, XrefRangeEnd = 345572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicFDStVoDEKNStFfLKEGVo3.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600973C RID: 38716 RVA: 0x00324798 File Offset: 0x00322998
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicFDStVoDEKNStFfLKEGVo3()
	{
		Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo3>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FAKENBCAPAB");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo3>.NativeClassPtr);
		Object1PublicFDStVoDEKNStFfLKEGVo3.NativeMethodInfoPtr_Method_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo3>.NativeClassPtr, 100687162);
		Object1PublicFDStVoDEKNStFfLKEGVo3.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo3>.NativeClassPtr, 100687163);
		Object1PublicFDStVoDEKNStFfLKEGVo3.NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicFDStVoDEKNStFfLKEGVo3>.NativeClassPtr, 100687164);
	}

	// Token: 0x0600973D RID: 38717 RVA: 0x0001F384 File Offset: 0x0001D584
	public Object1PublicFDStVoDEKNStFfLKEGVo3(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04007AAA RID: 31402
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_String_0;

	// Token: 0x04007AAB RID: 31403
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_FfmpegCommand_0;

	// Token: 0x04007AAC RID: 31404
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_String_Int32_0;
}
