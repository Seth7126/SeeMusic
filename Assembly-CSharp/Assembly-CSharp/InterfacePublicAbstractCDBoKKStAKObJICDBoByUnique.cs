using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000124 RID: 292
[ObfuscatedName("MNBFFOCOFHJ")]
public class InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique : Il2CppObjectBase
{
	// Token: 0x06003842 RID: 14402 RVA: 0x0012E37C File Offset: 0x0012C57C
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Abstract_Virtual_New_Boolean_String_MulticastDelegatePublicSealedVoUnique_0(string param_1, MulticastDelegatePublicSealedVoUnique param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_String_MulticastDelegatePublicSealedVoUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003843 RID: 14403 RVA: 0x0012E408 File Offset: 0x0012C608
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_MulticastDelegatePublicSealedVoUnique_0(Il2CppStructArray<byte> param_1, MulticastDelegatePublicSealedVoUnique param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_MulticastDelegatePublicSealedVoUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003844 RID: 14404 RVA: 0x0012E494 File Offset: 0x0012C694
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Abstract_Virtual_New_Boolean_String_String_Boolean_0(string param_1, string param_2, bool param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_String_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x0012E534 File Offset: 0x0012C734
	[CallerCount(0)]
	public unsafe virtual Texture2D Method_Public_Abstract_Virtual_New_Texture2D_String_Single_0(string param_1, float param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Texture2D_String_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06003846 RID: 14406 RVA: 0x0012E5C0 File Offset: 0x0012C7C0
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_String_0(Il2CppStructArray<byte> param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x0012E64C File Offset: 0x0012C84C
	// Note: this type is marked as 'beforefieldinit'.
	static InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique()
	{
		Il2CppClassPointerStore<InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MNBFFOCOFHJ");
		InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_String_MulticastDelegatePublicSealedVoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique>.NativeClassPtr, 100672276);
		InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_MulticastDelegatePublicSealedVoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique>.NativeClassPtr, 100672277);
		InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique>.NativeClassPtr, 100672278);
		InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Texture2D_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique>.NativeClassPtr, 100672279);
		InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique>.NativeClassPtr, 100672280);
	}

	// Token: 0x06003848 RID: 14408 RVA: 0x000FAB5D File Offset: 0x000F8D5D
	public InterfacePublicAbstractCDBoKKStAKObJICDBoByUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04002DB0 RID: 11696
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_String_MulticastDelegatePublicSealedVoUnique_0;

	// Token: 0x04002DB1 RID: 11697
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_MulticastDelegatePublicSealedVoUnique_0;

	// Token: 0x04002DB2 RID: 11698
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_String_String_Boolean_0;

	// Token: 0x04002DB3 RID: 11699
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Texture2D_String_Single_0;

	// Token: 0x04002DB4 RID: 11700
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_String_0;
}
