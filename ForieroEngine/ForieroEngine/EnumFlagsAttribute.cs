using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class EnumFlagsAttribute : PropertyAttribute
{
	// Token: 0x060001BA RID: 442 RVA: 0x000093B4 File Offset: 0x000075B4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EnumFlagsAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumFlagsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00009400 File Offset: 0x00007600
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115650, XrefRangeEnd = 1115652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EnumFlagsAttribute(string name)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumFlagsAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00009464 File Offset: 0x00007664
	// Note: this type is marked as 'beforefieldinit'.
	static EnumFlagsAttribute()
	{
		Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EnumFlagsAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr);
		EnumFlagsAttribute.NativeFieldInfoPtr_enumName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr, "enumName");
		EnumFlagsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr, 100663465);
		EnumFlagsAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumFlagsAttribute>.NativeClassPtr, 100663466);
	}

	// Token: 0x060001BD RID: 445 RVA: 0x00009324 File Offset: 0x00007524
	public EnumFlagsAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060001BE RID: 446 RVA: 0x000094D0 File Offset: 0x000076D0
	// (set) Token: 0x060001BF RID: 447 RVA: 0x000094F9 File Offset: 0x000076F9
	public unsafe string enumName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumFlagsAttribute.NativeFieldInfoPtr_enumName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumFlagsAttribute.NativeFieldInfoPtr_enumName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000135 RID: 309
	private static readonly IntPtr NativeFieldInfoPtr_enumName;

	// Token: 0x04000136 RID: 310
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000137 RID: 311
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
}
