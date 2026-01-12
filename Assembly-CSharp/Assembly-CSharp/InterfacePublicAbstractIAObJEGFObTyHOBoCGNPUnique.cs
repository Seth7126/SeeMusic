using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x02000307 RID: 775
[ObfuscatedName("MMCMEADEBPH")]
public class InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique : Il2CppObjectBase
{
	// Token: 0x06008D01 RID: 36097 RVA: 0x002E79D8 File Offset: 0x002E5BD8
	[CallerCount(0)]
	public unsafe virtual Object Method_Public_Abstract_Virtual_New_Object_Object_Type_0(Object param_1, Type param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Object_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
	}

	// Token: 0x06008D02 RID: 36098 RVA: 0x002E7A68 File Offset: 0x002E5C68
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Abstract_Virtual_New_Boolean_Object_byref_Object_0(Object param_1, out Object param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr = 0;
		ptr2 = &intPtr;
		IntPtr intPtr3;
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Object_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06008D03 RID: 36099 RVA: 0x002E7B0C File Offset: 0x002E5D0C
	// Note: this type is marked as 'beforefieldinit'.
	static InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique()
	{
		Il2CppClassPointerStore<InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MMCMEADEBPH");
		InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique>.NativeClassPtr, 100685346);
		InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique>.NativeClassPtr, 100685347);
	}

	// Token: 0x06008D04 RID: 36100 RVA: 0x000FAB5D File Offset: 0x000F8D5D
	public InterfacePublicAbstractIAObJEGFObTyHOBoCGNPUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040071C6 RID: 29126
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Object_Object_Type_0;

	// Token: 0x040071C7 RID: 29127
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Object_byref_Object_0;
}
