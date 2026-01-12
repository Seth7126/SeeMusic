using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class MinMaxAttribute : PropertyAttribute
{
	// Token: 0x060001C8 RID: 456 RVA: 0x000096B0 File Offset: 0x000078B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115652, XrefRangeEnd = 1115653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MinMaxAttribute(int min, int max)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref min;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinMaxAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00009720 File Offset: 0x00007920
	// Note: this type is marked as 'beforefieldinit'.
	static MinMaxAttribute()
	{
		Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "MinMaxAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr);
		MinMaxAttribute.NativeFieldInfoPtr_MinLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr, "MinLimit");
		MinMaxAttribute.NativeFieldInfoPtr_MaxLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr, "MaxLimit");
		MinMaxAttribute.NativeFieldInfoPtr_ShowEditRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr, "ShowEditRange");
		MinMaxAttribute.NativeFieldInfoPtr_ShowDebugValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr, "ShowDebugValues");
		MinMaxAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinMaxAttribute>.NativeClassPtr, 100663469);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00009324 File Offset: 0x00007524
	public MinMaxAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060001CB RID: 459 RVA: 0x000097B4 File Offset: 0x000079B4
	// (set) Token: 0x060001CC RID: 460 RVA: 0x000097DC File Offset: 0x000079DC
	public unsafe float MinLimit
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_MinLimit);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_MinLimit)) = value;
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060001CD RID: 461 RVA: 0x00009800 File Offset: 0x00007A00
	// (set) Token: 0x060001CE RID: 462 RVA: 0x00009828 File Offset: 0x00007A28
	public unsafe float MaxLimit
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_MaxLimit);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_MaxLimit)) = value;
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060001CF RID: 463 RVA: 0x0000984C File Offset: 0x00007A4C
	// (set) Token: 0x060001D0 RID: 464 RVA: 0x00009874 File Offset: 0x00007A74
	public unsafe bool ShowEditRange
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_ShowEditRange);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_ShowEditRange)) = value;
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060001D1 RID: 465 RVA: 0x00009898 File Offset: 0x00007A98
	// (set) Token: 0x060001D2 RID: 466 RVA: 0x000098C0 File Offset: 0x00007AC0
	public unsafe bool ShowDebugValues
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_ShowDebugValues);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MinMaxAttribute.NativeFieldInfoPtr_ShowDebugValues)) = value;
		}
	}

	// Token: 0x0400013B RID: 315
	private static readonly IntPtr NativeFieldInfoPtr_MinLimit;

	// Token: 0x0400013C RID: 316
	private static readonly IntPtr NativeFieldInfoPtr_MaxLimit;

	// Token: 0x0400013D RID: 317
	private static readonly IntPtr NativeFieldInfoPtr_ShowEditRange;

	// Token: 0x0400013E RID: 318
	private static readonly IntPtr NativeFieldInfoPtr_ShowDebugValues;

	// Token: 0x0400013F RID: 319
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;
}
