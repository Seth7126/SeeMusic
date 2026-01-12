using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x02000126 RID: 294
[ObfuscatedName("KBOIGCLODLE")]
public class InterfacePrivateAbstractJDArUnique : Il2CppObjectBase
{
	// Token: 0x060038E9 RID: 14569 RVA: 0x001324EC File Offset: 0x001306EC
	[CallerCount(0)]
	public unsafe virtual Array Method_Public_Abstract_Virtual_New_Array_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePrivateAbstractJDArUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Array_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
	}

	// Token: 0x060038EA RID: 14570 RVA: 0x0013254D File Offset: 0x0013074D
	// Note: this type is marked as 'beforefieldinit'.
	static InterfacePrivateAbstractJDArUnique()
	{
		Il2CppClassPointerStore<InterfacePrivateAbstractJDArUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "KBOIGCLODLE");
		InterfacePrivateAbstractJDArUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePrivateAbstractJDArUnique>.NativeClassPtr, 100672437);
	}

	// Token: 0x060038EB RID: 14571 RVA: 0x000FAB5D File Offset: 0x000F8D5D
	public InterfacePrivateAbstractJDArUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04002E58 RID: 11864
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Array_0;
}
