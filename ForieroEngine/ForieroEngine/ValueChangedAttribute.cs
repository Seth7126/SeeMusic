using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class ValueChangedAttribute : PropertyAttribute
{
	// Token: 0x0600022B RID: 555 RVA: 0x0000AE10 File Offset: 0x00009010
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ValueChangedAttribute(string methodNameNoArguments)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueChangedAttribute>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(methodNameNoArguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueChangedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600022C RID: 556 RVA: 0x0000AE74 File Offset: 0x00009074
	// Note: this type is marked as 'beforefieldinit'.
	static ValueChangedAttribute()
	{
		Il2CppClassPointerStore<ValueChangedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ValueChangedAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueChangedAttribute>.NativeClassPtr);
		ValueChangedAttribute.NativeFieldInfoPtr_methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueChangedAttribute>.NativeClassPtr, "methodName");
		ValueChangedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueChangedAttribute>.NativeClassPtr, 100663498);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00009324 File Offset: 0x00007524
	public ValueChangedAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x0600022E RID: 558 RVA: 0x0000AECC File Offset: 0x000090CC
	// (set) Token: 0x0600022F RID: 559 RVA: 0x0000AEF5 File Offset: 0x000090F5
	public unsafe string methodName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueChangedAttribute.NativeFieldInfoPtr_methodName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueChangedAttribute.NativeFieldInfoPtr_methodName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000169 RID: 361
	private static readonly IntPtr NativeFieldInfoPtr_methodName;

	// Token: 0x0400016A RID: 362
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
}
