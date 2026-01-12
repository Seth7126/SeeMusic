using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

// Token: 0x020002C3 RID: 707
[ObfuscatedName("EBAAMLEKJII")]
public class List1ObjectPublicUnique : List<Object>
{
	// Token: 0x06007F4F RID: 32591 RVA: 0x002A4764 File Offset: 0x002A2964
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 293567, RefRangeEnd = 293569, XrefRangeStart = 293561, XrefRangeEnd = 293567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List1ObjectPublicUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(List1ObjectPublicUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007F50 RID: 32592 RVA: 0x002A47B0 File Offset: 0x002A29B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293569, XrefRangeEnd = 293575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List1ObjectPublicUnique(int param_1)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(List1ObjectPublicUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06007F51 RID: 32593 RVA: 0x002A4810 File Offset: 0x002A2A10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293575, XrefRangeEnd = 293581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override string ToString()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), List1ObjectPublicUnique.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06007F52 RID: 32594 RVA: 0x002A4868 File Offset: 0x002A2A68
	// Note: this type is marked as 'beforefieldinit'.
	static List1ObjectPublicUnique()
	{
		Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "EBAAMLEKJII");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr);
		List1ObjectPublicUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr, 100683452);
		List1ObjectPublicUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr, 100683453);
		List1ObjectPublicUnique.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<List1ObjectPublicUnique>.NativeClassPtr, 100683454);
	}

	// Token: 0x06007F53 RID: 32595 RVA: 0x002A48D4 File Offset: 0x002A2AD4
	public List1ObjectPublicUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040066FB RID: 26363
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x040066FC RID: 26364
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

	// Token: 0x040066FD RID: 26365
	private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
}
