using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

// Token: 0x020002F8 RID: 760
[ObfuscatedName("ALKJHNANPLG")]
public class InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique : Il2CppObjectBase
{
	// Token: 0x060087F9 RID: 34809 RVA: 0x002D2EF8 File Offset: 0x002D10F8
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_0(ObjectPublicDi2StObKONODi2StFDUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060087FA RID: 34810 RVA: 0x002D2F5C File Offset: 0x002D115C
	[CallerCount(0)]
	public unsafe virtual T Method_Public_Abstract_Virtual_New_T_String_0<T>(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.MethodInfoStoreGeneric_Method_Public_Abstract_Virtual_New_T_String_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}
	}

	// Token: 0x060087FB RID: 34811 RVA: 0x002D2FCC File Offset: 0x002D11CC
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_String_Dictionary_2_String_Object_0(string param_1, Dictionary<string, Object> param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_String_Dictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060087FC RID: 34812 RVA: 0x002D3048 File Offset: 0x002D1248
	[CallerCount(0)]
	public unsafe virtual string Method_Public_Abstract_Virtual_New_String_Object_0(Object param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x060087FD RID: 34813 RVA: 0x002D30B8 File Offset: 0x002D12B8
	[CallerCount(0)]
	public unsafe virtual IDictionary<string, string> Method_Public_Abstract_Virtual_New_IDictionary_2_String_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
	}

	// Token: 0x060087FE RID: 34814 RVA: 0x002D311C File Offset: 0x002D131C
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_1(ObjectPublicDi2StObKONODi2StFDUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060087FF RID: 34815 RVA: 0x002D3180 File Offset: 0x002D1380
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0(Object1PublicLi1ObCGLi1ObDAHFLiUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06008800 RID: 34816 RVA: 0x002D31E4 File Offset: 0x002D13E4
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Object_Action_2_Int32_Il2CppStructArray_1_Byte_0(int param_1, int param_2, int param_3, Object param_4, Action<int, Il2CppStructArray<byte>> param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Object_Action_2_Int32_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008801 RID: 34817 RVA: 0x002D329C File Offset: 0x002D149C
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_Func_1_Object_Action_1_Object_0(Func<Object> param_1, Action<Object> param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Func_1_Object_Action_1_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008802 RID: 34818 RVA: 0x002D3318 File Offset: 0x002D1518
	[CallerCount(0)]
	public unsafe virtual void Method_Public_Abstract_Virtual_New_Void_String_String_Il2CppStructArray_1_Byte_Action_2_Single_Single_Action_2_Boolean_Il2CppStructArray_1_Byte_0(string param_1, string param_2, Il2CppStructArray<byte> param_3, Action<float, float> param_4, Action<bool, Il2CppStructArray<byte>> param_5)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_String_String_Il2CppStructArray_1_Byte_Action_2_Single_Single_Action_2_Boolean_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06008803 RID: 34819 RVA: 0x002D33DC File Offset: 0x002D15DC
	// Note: this type is marked as 'beforefieldinit'.
	static InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique()
	{
		Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ALKJHNANPLG");
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684958);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684959);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684960);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684961);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684962);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684963);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684964);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Object_Action_2_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684965);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Func_1_Object_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684966);
		InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_String_String_Il2CppStructArray_1_Byte_Action_2_Single_Single_Action_2_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr, 100684967);
	}

	// Token: 0x06008804 RID: 34820 RVA: 0x000FAB5D File Offset: 0x000F8D5D
	public InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04006E91 RID: 28305
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_0;

	// Token: 0x04006E92 RID: 28306
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_T_String_0;

	// Token: 0x04006E93 RID: 28307
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_String_Dictionary_2_String_Object_0;

	// Token: 0x04006E94 RID: 28308
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_String_Object_0;

	// Token: 0x04006E95 RID: 28309
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_IDictionary_2_String_String_0;

	// Token: 0x04006E96 RID: 28310
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_ObjectPublicDi2StObKONODi2StFDUnique_1;

	// Token: 0x04006E97 RID: 28311
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0;

	// Token: 0x04006E98 RID: 28312
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Object_Action_2_Int32_Il2CppStructArray_1_Byte_0;

	// Token: 0x04006E99 RID: 28313
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_Func_1_Object_Action_1_Object_0;

	// Token: 0x04006E9A RID: 28314
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_Void_String_String_Il2CppStructArray_1_Byte_Action_2_Single_Single_Action_2_Boolean_Il2CppStructArray_1_Byte_0;

	// Token: 0x020002F9 RID: 761
	private sealed class MethodInfoStoreGeneric_Method_Public_Abstract_Virtual_New_T_String_0<T>
	{
		// Token: 0x04006E9B RID: 28315
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique.NativeMethodInfoPtr_Method_Public_Abstract_Virtual_New_T_String_0, Il2CppClassPointerStore<InterfacePublicAbstractBGVoNJObFKTHBStLCCGUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}
}
