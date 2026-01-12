using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;

// Token: 0x020003F5 RID: 1013
[ObfuscatedName("BGCJMLPKDDD")]
public static class ObjectPublicAbstractSealedTePEKCTeUnique : global::Il2CppSystem.Object
{
	// Token: 0x170022C1 RID: 8897
	// (get) Token: 0x0600B56F RID: 46447 RVA: 0x003C15BC File Offset: 0x003BF7BC
	public unsafe static Texture2D prop_Texture2D_0
	{
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 429461, RefRangeEnd = 429464, XrefRangeStart = 429438, XrefRangeEnd = 429461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_get_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}
	}

	// Token: 0x0600B570 RID: 46448 RVA: 0x003C1604 File Offset: 0x003BF804
	[CallerCount(38)]
	[CachedScanResults(RefRangeStart = 429466, RefRangeEnd = 429504, XrefRangeStart = 429464, XrefRangeEnd = 429466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_byref_T_T_0<T>(ref T param_0, T param_1) where T : class
	{
		IntPtr* ptr;
		IntPtr intPtr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			intPtr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			ptr2 = &intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(T).IsValueType)
		{
			T t = param_1;
			intPtr2 = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref param_1;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedTePEKCTeUnique.MethodInfoStoreGeneric_Method_Public_Static_Boolean_byref_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		IntPtr intPtr5 = intPtr;
		param_0 = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
		return *IL2CPP.il2cpp_object_unbox(intPtr3);
	}

	// Token: 0x0600B571 RID: 46449 RVA: 0x003C16D4 File Offset: 0x003BF8D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429504, XrefRangeEnd = 429507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_T_String_PDM_0<T>(this T param_0, string param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = param_0;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref param_0;
			}
			ptr2 = intPtr;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_1);
		IntPtr intPtr3;
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedTePEKCTeUnique.MethodInfoStoreGeneric_Method_Public_Static_Boolean_T_String_PDM_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x0600B572 RID: 46450 RVA: 0x003C1784 File Offset: 0x003BF984
	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 429514, RefRangeEnd = 429529, XrefRangeStart = 429507, XrefRangeEnd = 429514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_byref_T_T_1<T>(ref T param_0, T param_1) where T : new()
	{
		IntPtr* ptr;
		IntPtr intPtr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			intPtr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			ptr2 = &intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2;
		if (!typeof(T).IsValueType)
		{
			T t = param_1;
			intPtr2 = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
		}
		else
		{
			intPtr2 = ref param_1;
		}
		ptr3 = intPtr2;
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedTePEKCTeUnique.MethodInfoStoreGeneric_Method_Public_Static_Boolean_byref_T_T_1<T>.Pointer, 0, (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		IntPtr intPtr5 = intPtr;
		param_0 = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
		return *IL2CPP.il2cpp_object_unbox(intPtr3);
	}

	// Token: 0x0600B573 RID: 46451 RVA: 0x003C1854 File Offset: 0x003BFA54
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedTePEKCTeUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BGCJMLPKDDD");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedTePEKCTeUnique.NativeFieldInfoPtr_field_Private_Static_Texture2D_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr, "PEPELINJLFN");
		ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_get_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr, 100692184);
		ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_byref_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr, 100692185);
		ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_T_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr, 100692186);
		ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_byref_T_T_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr, 100692187);
	}

	// Token: 0x0600B574 RID: 46452 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedTePEKCTeUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170022C0 RID: 8896
	// (get) Token: 0x0600B575 RID: 46453 RVA: 0x003C18E8 File Offset: 0x003BFAE8
	// (set) Token: 0x0600B576 RID: 46454 RVA: 0x003C1913 File Offset: 0x003BFB13
	public unsafe static Texture2D field_Private_Static_Texture2D_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicAbstractSealedTePEKCTeUnique.NativeFieldInfoPtr_field_Private_Static_Texture2D_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicAbstractSealedTePEKCTeUnique.NativeFieldInfoPtr_field_Private_Static_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04009358 RID: 37720
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Texture2D_0;

	// Token: 0x04009359 RID: 37721
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_get_Texture2D_0;

	// Token: 0x0400935A RID: 37722
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_byref_T_T_0;

	// Token: 0x0400935B RID: 37723
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_T_String_PDM_0;

	// Token: 0x0400935C RID: 37724
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_byref_T_T_1;

	// Token: 0x020003F6 RID: 1014
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_Boolean_byref_T_T_0<T>
	{
		// Token: 0x0400935D RID: 37725
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_byref_T_T_0, Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	// Token: 0x020003F7 RID: 1015
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_Boolean_T_String_PDM_0<T>
	{
		// Token: 0x0400935E RID: 37726
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_T_String_PDM_0, Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	// Token: 0x020003F8 RID: 1016
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_Boolean_byref_T_T_1<T>
	{
		// Token: 0x0400935F RID: 37727
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPublicAbstractSealedTePEKCTeUnique.NativeMethodInfoPtr_Method_Public_Static_Boolean_byref_T_T_1, Il2CppClassPointerStore<ObjectPublicAbstractSealedTePEKCTeUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}
}
