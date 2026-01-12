using System;
using FfmpegUnity;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using Il2CppSystem.IO;

// Token: 0x02000199 RID: 409
[ObfuscatedName("MJDHKDIICJE")]
public class Object1PublicPrOGDi2InStANKJStUnique : ObjectPublicAbstractBoFfBCBoOCJNFfBoUnique
{
	// Token: 0x0600494A RID: 18762 RVA: 0x0018C440 File Offset: 0x0018A640
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173013, XrefRangeEnd = 173045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Public_Virtual_String_Int32_Int32_Int32_0(int param_1, int param_2, int param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600494B RID: 18763 RVA: 0x0018C4D0 File Offset: 0x0018A6D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173045, XrefRangeEnd = 173062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override TextReader Method_Public_Virtual_TextReader_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_TextReader_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr3) : null;
		}
	}

	// Token: 0x0600494C RID: 18764 RVA: 0x0018C548 File Offset: 0x0018A748
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173062, XrefRangeEnd = 173085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Public_Virtual_Void_Int32_Int32_Int32_0(int param_1, int param_2, int param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600494D RID: 18765 RVA: 0x0018C5D0 File Offset: 0x0018A7D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173085, XrefRangeEnd = 173096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Object1PublicPrOGDi2InStANKJStUnique(FfmpegPlayerCommand param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr__ctor_Public_Void_FfmpegPlayerCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600494E RID: 18766 RVA: 0x0018C634 File Offset: 0x0018A834
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173096, XrefRangeEnd = 173119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Public_Virtual_Void_Int32_Int32_Int32_1(int param_1, int param_2, int param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_Int32_Int32_Int32_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x0018C6BC File Offset: 0x0018A8BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173119, XrefRangeEnd = 173150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Public_Virtual_String_Int32_Int32_Int32_1(int param_1, int param_2, int param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_Int32_Int32_Int32_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06004950 RID: 18768 RVA: 0x0018C74C File Offset: 0x0018A94C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173150, XrefRangeEnd = 173153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Method_Public_Virtual_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06004951 RID: 18769 RVA: 0x0018C79C File Offset: 0x0018A99C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 173153, XrefRangeEnd = 173163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string Method_Public_Virtual_String_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06004952 RID: 18770 RVA: 0x0018C80C File Offset: 0x0018AA0C
	// Note: this type is marked as 'beforefieldinit'.
	static Object1PublicPrOGDi2InStANKJStUnique()
	{
		Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MJDHKDIICJE");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr);
		Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_Process_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, "OGOGFHMNODN");
		Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, "ANFJMEEDLOI");
		Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, "KJOCPKIEEIA");
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675125);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_TextReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675126);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675127);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr__ctor_Public_Void_FfmpegPlayerCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675128);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_Int32_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675129);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_Int32_Int32_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675130);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675131);
		Object1PublicPrOGDi2InStANKJStUnique.NativeMethodInfoPtr_Method_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object1PublicPrOGDi2InStANKJStUnique>.NativeClassPtr, 100675132);
	}

	// Token: 0x06004953 RID: 18771 RVA: 0x00149A14 File Offset: 0x00147C14
	public Object1PublicPrOGDi2InStANKJStUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000E04 RID: 3588
	// (get) Token: 0x06004954 RID: 18772 RVA: 0x0018C918 File Offset: 0x0018AB18
	// (set) Token: 0x06004955 RID: 18773 RVA: 0x0018C94C File Offset: 0x0018AB4C
	public unsafe Process field_Private_Process_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_Process_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Process>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_Process_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E05 RID: 3589
	// (get) Token: 0x06004956 RID: 18774 RVA: 0x0018C974 File Offset: 0x0018AB74
	// (set) Token: 0x06004957 RID: 18775 RVA: 0x0018C9A8 File Offset: 0x0018ABA8
	public unsafe Dictionary<int, string> field_Private_Dictionary_2_Int32_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_String_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000E06 RID: 3590
	// (get) Token: 0x06004958 RID: 18776 RVA: 0x0018C9D0 File Offset: 0x0018ABD0
	// (set) Token: 0x06004959 RID: 18777 RVA: 0x0018C9F9 File Offset: 0x0018ABF9
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Object1PublicPrOGDi2InStANKJStUnique.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04003BEE RID: 15342
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Process_0;

	// Token: 0x04003BEF RID: 15343
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_Int32_String_0;

	// Token: 0x04003BF0 RID: 15344
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x04003BF1 RID: 15345
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_String_Int32_Int32_Int32_0;

	// Token: 0x04003BF2 RID: 15346
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_TextReader_String_0;

	// Token: 0x04003BF3 RID: 15347
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Void_Int32_Int32_Int32_0;

	// Token: 0x04003BF4 RID: 15348
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FfmpegPlayerCommand_0;

	// Token: 0x04003BF5 RID: 15349
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Void_Int32_Int32_Int32_1;

	// Token: 0x04003BF6 RID: 15350
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_String_Int32_Int32_Int32_1;

	// Token: 0x04003BF7 RID: 15351
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Void_0;

	// Token: 0x04003BF8 RID: 15352
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_String_String_0;
}
