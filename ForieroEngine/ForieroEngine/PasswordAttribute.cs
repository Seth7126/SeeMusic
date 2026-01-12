using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class PasswordAttribute : PropertyAttribute
{
	// Token: 0x060001D9 RID: 473 RVA: 0x00009A20 File Offset: 0x00007C20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115653, XrefRangeEnd = 1115654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PasswordAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00009A6C File Offset: 0x00007C6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115654, XrefRangeEnd = 1115655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PasswordAttribute(int minLength, int maxLength)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref minLength;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLength;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00009ADC File Offset: 0x00007CDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115655, XrefRangeEnd = 1115656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PasswordAttribute(int minLength, bool useMask)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref minLength;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useMask;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00009B4C File Offset: 0x00007D4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115656, XrefRangeEnd = 1115657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PasswordAttribute(int minLength, int maxLength, bool useMask)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref minLength;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLength;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useMask;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00009BD0 File Offset: 0x00007DD0
	// Note: this type is marked as 'beforefieldinit'.
	static PasswordAttribute()
	{
		Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "PasswordAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr);
		PasswordAttribute.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, "mask");
		PasswordAttribute.NativeFieldInfoPtr_useMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, "useMask");
		PasswordAttribute.NativeFieldInfoPtr_minLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, "minLength");
		PasswordAttribute.NativeFieldInfoPtr_maxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, "maxLength");
		PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, 100663471);
		PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, 100663472);
		PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, 100663473);
		PasswordAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PasswordAttribute>.NativeClassPtr, 100663474);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00009324 File Offset: 0x00007524
	public PasswordAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060001DF RID: 479 RVA: 0x00009CA0 File Offset: 0x00007EA0
	// (set) Token: 0x060001E0 RID: 480 RVA: 0x00009CC8 File Offset: 0x00007EC8
	public unsafe char mask
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_mask);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_mask)) = value;
		}
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060001E1 RID: 481 RVA: 0x00009CEC File Offset: 0x00007EEC
	// (set) Token: 0x060001E2 RID: 482 RVA: 0x00009D14 File Offset: 0x00007F14
	public unsafe bool useMask
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_useMask);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_useMask)) = value;
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x060001E3 RID: 483 RVA: 0x00009D38 File Offset: 0x00007F38
	// (set) Token: 0x060001E4 RID: 484 RVA: 0x00009D60 File Offset: 0x00007F60
	public unsafe int minLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_minLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_minLength)) = value;
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x060001E5 RID: 485 RVA: 0x00009D84 File Offset: 0x00007F84
	// (set) Token: 0x060001E6 RID: 486 RVA: 0x00009DAC File Offset: 0x00007FAC
	public unsafe int maxLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_maxLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PasswordAttribute.NativeFieldInfoPtr_maxLength)) = value;
		}
	}

	// Token: 0x04000142 RID: 322
	private static readonly IntPtr NativeFieldInfoPtr_mask;

	// Token: 0x04000143 RID: 323
	private static readonly IntPtr NativeFieldInfoPtr_useMask;

	// Token: 0x04000144 RID: 324
	private static readonly IntPtr NativeFieldInfoPtr_minLength;

	// Token: 0x04000145 RID: 325
	private static readonly IntPtr NativeFieldInfoPtr_maxLength;

	// Token: 0x04000146 RID: 326
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000147 RID: 327
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

	// Token: 0x04000148 RID: 328
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

	// Token: 0x04000149 RID: 329
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_0;
}
