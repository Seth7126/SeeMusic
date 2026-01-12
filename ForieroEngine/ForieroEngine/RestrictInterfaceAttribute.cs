using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class RestrictInterfaceAttribute : PropertyAttribute
{
	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000215 RID: 533 RVA: 0x0000A928 File Offset: 0x00008B28
	// (set) Token: 0x06000216 RID: 534 RVA: 0x0000A980 File Offset: 0x00008B80
	public unsafe Type RestrictType
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RestrictInterfaceAttribute.NativeMethodInfoPtr_get_RestrictType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RestrictInterfaceAttribute.NativeMethodInfoPtr_set_RestrictType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000A9DC File Offset: 0x00008BDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RestrictInterfaceAttribute(Type restrictType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(restrictType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RestrictInterfaceAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000AA40 File Offset: 0x00008C40
	// Note: this type is marked as 'beforefieldinit'.
	static RestrictInterfaceAttribute()
	{
		Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "RestrictInterfaceAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr);
		RestrictInterfaceAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr, "<RestrictType>k__BackingField");
		RestrictInterfaceAttribute.NativeMethodInfoPtr_get_RestrictType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr, 100663492);
		RestrictInterfaceAttribute.NativeMethodInfoPtr_set_RestrictType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr, 100663493);
		RestrictInterfaceAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RestrictInterfaceAttribute>.NativeClassPtr, 100663494);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00009324 File Offset: 0x00007524
	public RestrictInterfaceAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x0600021A RID: 538 RVA: 0x0000AAC0 File Offset: 0x00008CC0
	// (set) Token: 0x0600021B RID: 539 RVA: 0x0000AAF4 File Offset: 0x00008CF4
	public unsafe Type field_Private_Type_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictInterfaceAttribute.NativeFieldInfoPtr_field_Private_Type_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RestrictInterfaceAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400015F RID: 351
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

	// Token: 0x04000160 RID: 352
	private static readonly IntPtr NativeMethodInfoPtr_get_RestrictType_Public_get_Type_0;

	// Token: 0x04000161 RID: 353
	private static readonly IntPtr NativeMethodInfoPtr_set_RestrictType_Public_set_Void_Type_0;

	// Token: 0x04000162 RID: 354
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
}
