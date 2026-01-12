using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

// Token: 0x02000380 RID: 896
[ObfuscatedName("LEIMGJGEPBH")]
public class ObjectPublicID2TyObGFStID2TyNDUnique : Object
{
	// Token: 0x06009D94 RID: 40340 RVA: 0x003414A4 File Offset: 0x0033F6A4
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Virtual_New_Boolean_Object_byref_Object_0(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009D95 RID: 40341 RVA: 0x00341548 File Offset: 0x0033F748
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 358165, RefRangeEnd = 358167, XrefRangeStart = 358130, XrefRangeEnd = 358165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicID2TyObGFStID2TyNDUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009D96 RID: 40342 RVA: 0x00341594 File Offset: 0x0033F794
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358167, XrefRangeEnd = 358178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Protected_Virtual_New_Object_Enum_0(Enum param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(param_1));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}
	}

	// Token: 0x06009D97 RID: 40343 RVA: 0x00341614 File Offset: 0x0033F814
	[CallerCount(0)]
	public unsafe virtual string Method_Protected_Virtual_New_String_String_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06009D98 RID: 40344 RVA: 0x00341684 File Offset: 0x0033F884
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358178, XrefRangeEnd = 358249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Public_Virtual_New_Object_Object_Type_0(Object param_1, Type param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Object_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
	}

	// Token: 0x06009D99 RID: 40345 RVA: 0x00341714 File Offset: 0x0033F914
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358249, XrefRangeEnd = 358313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual IDictionary<string, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique> Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_0(Type param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique>>(intPtr3) : null;
		}
	}

	// Token: 0x06009D9A RID: 40346 RVA: 0x0034178C File Offset: 0x0033F98C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358313, XrefRangeEnd = 358324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Protected_Virtual_New_Object_Enum_1(Enum param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(param_1));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}
	}

	// Token: 0x06009D9B RID: 40347 RVA: 0x0034180C File Offset: 0x0033FA0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358324, XrefRangeEnd = 358335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Protected_Virtual_New_Object_Enum_2(Enum param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(param_1));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}
	}

	// Token: 0x06009D9C RID: 40348 RVA: 0x0034188C File Offset: 0x0033FA8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358335, XrefRangeEnd = 358367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool Method_Protected_Virtual_New_Boolean_Object_byref_Object_0(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009D9D RID: 40349 RVA: 0x00341930 File Offset: 0x0033FB30
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Virtual_New_Boolean_Object_byref_Object_1(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009D9E RID: 40350 RVA: 0x003419D4 File Offset: 0x0033FBD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358367, XrefRangeEnd = 358399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool Method_Protected_Virtual_New_Boolean_Object_byref_Object_1(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009D9F RID: 40351 RVA: 0x00341A78 File Offset: 0x0033FC78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358399, XrefRangeEnd = 358410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Protected_Virtual_New_Object_Enum_3(Enum param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(param_1));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}
	}

	// Token: 0x06009DA0 RID: 40352 RVA: 0x00341AF8 File Offset: 0x0033FCF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358410, XrefRangeEnd = 358421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Protected_Virtual_New_Object_Enum_4(Enum param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(param_1));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}
	}

	// Token: 0x06009DA1 RID: 40353 RVA: 0x00341B78 File Offset: 0x0033FD78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358421, XrefRangeEnd = 358472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool Method_Protected_Virtual_New_Boolean_Object_byref_Object_2(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DA2 RID: 40354 RVA: 0x00341C1C File Offset: 0x0033FE1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358472, XrefRangeEnd = 358485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_0(Type param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique>(intPtr3) : null;
		}
	}

	// Token: 0x06009DA3 RID: 40355 RVA: 0x00341C94 File Offset: 0x0033FE94
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358485, XrefRangeEnd = 358555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual IDictionary<string, KeyValuePair<Type, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedVoObObUnique>> Method_Internal_Virtual_New_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_Type_0(Type param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, KeyValuePair<Type, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedVoObObUnique>>>(intPtr3) : null;
		}
	}

	// Token: 0x06009DA4 RID: 40356 RVA: 0x00341D0C File Offset: 0x0033FF0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358555, XrefRangeEnd = 358568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_1(Type param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique>(intPtr3) : null;
		}
	}

	// Token: 0x06009DA5 RID: 40357 RVA: 0x00341D84 File Offset: 0x0033FF84
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Virtual_New_Boolean_Object_byref_Object_2(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DA6 RID: 40358 RVA: 0x00341E28 File Offset: 0x00340028
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358568, XrefRangeEnd = 358619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool Method_Protected_Virtual_New_Boolean_Object_byref_Object_3(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DA7 RID: 40359 RVA: 0x00341ECC File Offset: 0x003400CC
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Virtual_New_Boolean_Object_byref_Object_3(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DA8 RID: 40360 RVA: 0x00341F70 File Offset: 0x00340170
	[CallerCount(0)]
	public unsafe virtual bool Method_Public_Virtual_New_Boolean_Object_byref_Object_4(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DA9 RID: 40361 RVA: 0x00342014 File Offset: 0x00340214
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358619, XrefRangeEnd = 358683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual IDictionary<string, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique> Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_1(Type param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique>>(intPtr3) : null;
		}
	}

	// Token: 0x06009DAA RID: 40362 RVA: 0x0034208C File Offset: 0x0034028C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358683, XrefRangeEnd = 358754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual Object Method_Public_Virtual_New_Object_Object_Type_1(Object param_1, Type param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Object_Object_Type_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
	}

	// Token: 0x06009DAB RID: 40363 RVA: 0x0034211C File Offset: 0x0034031C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358754, XrefRangeEnd = 358805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool Method_Protected_Virtual_New_Boolean_Object_byref_Object_4(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DAC RID: 40364 RVA: 0x003421C0 File Offset: 0x003403C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 358805, XrefRangeEnd = 358856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool Method_Protected_Virtual_New_Boolean_Object_byref_Object_5(Object param_1, out Object param_2)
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
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_5), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		IntPtr intPtr4 = intPtr;
		param_2 = ((intPtr4 == 0) ? null : new Object(intPtr4));
		return *IL2CPP.il2cpp_object_unbox(intPtr2);
	}

	// Token: 0x06009DAD RID: 40365 RVA: 0x00342264 File Offset: 0x00340464
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicID2TyObGFStID2TyNDUnique()
	{
		Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LEIMGJGEPBH");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, "GFBFJDIIJHN");
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, "NDCFCGBDGPO");
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, "BKOAAFNEPBO");
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, "HJIINIGGDHF");
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, "MFDJHFDJHJD");
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, "PIBFLPHIAIE");
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687869);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687870);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687871);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687872);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687873);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687874);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687875);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687876);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687877);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687878);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687879);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687880);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687881);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687882);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687883);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687884);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687885);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687886);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687887);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687889);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687890);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687891);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Public_Virtual_New_Object_Object_Type_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687892);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687893);
		ObjectPublicID2TyObGFStID2TyNDUnique.NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicID2TyObGFStID2TyNDUnique>.NativeClassPtr, 100687894);
	}

	// Token: 0x06009DAE RID: 40366 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicID2TyObGFStID2TyNDUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17001F3F RID: 7999
	// (get) Token: 0x06009DAF RID: 40367 RVA: 0x00342500 File Offset: 0x00340700
	// (set) Token: 0x06009DB0 RID: 40368 RVA: 0x00342534 File Offset: 0x00340734
	public unsafe IDictionary<Type, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique> field_Internal_IDictionary_2_Type_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<Type, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001F40 RID: 8000
	// (get) Token: 0x06009DB1 RID: 40369 RVA: 0x0034255C File Offset: 0x0034075C
	// (set) Token: 0x06009DB2 RID: 40370 RVA: 0x00342590 File Offset: 0x00340790
	public unsafe IDictionary<Type, IDictionary<string, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique>> field_Internal_IDictionary_2_Type_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<Type, IDictionary<string, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001F41 RID: 8001
	// (get) Token: 0x06009DB3 RID: 40371 RVA: 0x003425B8 File Offset: 0x003407B8
	// (set) Token: 0x06009DB4 RID: 40372 RVA: 0x003425EC File Offset: 0x003407EC
	public unsafe IDictionary<Type, IDictionary<string, KeyValuePair<Type, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedVoObObUnique>>> field_Internal_IDictionary_2_Type_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<Type, IDictionary<string, KeyValuePair<Type, ObjectPrivateObCNUnique.MulticastDelegateNPublicSealedVoObObUnique>>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001F42 RID: 8002
	// (get) Token: 0x06009DB5 RID: 40373 RVA: 0x00342614 File Offset: 0x00340814
	// (set) Token: 0x06009DB6 RID: 40374 RVA: 0x0034263F File Offset: 0x0034083F
	public unsafe static Il2CppReferenceArray<Type> field_Internal_Static_Il2CppReferenceArray_1_Type_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001F43 RID: 8003
	// (get) Token: 0x06009DB7 RID: 40375 RVA: 0x00342654 File Offset: 0x00340854
	// (set) Token: 0x06009DB8 RID: 40376 RVA: 0x0034267F File Offset: 0x0034087F
	public unsafe static Il2CppReferenceArray<Type> field_Internal_Static_Il2CppReferenceArray_1_Type_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001F44 RID: 8004
	// (get) Token: 0x06009DB9 RID: 40377 RVA: 0x00342694 File Offset: 0x00340894
	// (set) Token: 0x06009DBA RID: 40378 RVA: 0x003426BF File Offset: 0x003408BF
	public unsafe static Il2CppStringArray field_Private_Static_Il2CppStringArray_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(ObjectPublicID2TyObGFStID2TyNDUnique.NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04007F14 RID: 32532
	private static readonly IntPtr NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_0;

	// Token: 0x04007F15 RID: 32533
	private static readonly IntPtr NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_0;

	// Token: 0x04007F16 RID: 32534
	private static readonly IntPtr NativeFieldInfoPtr_field_Internal_IDictionary_2_Type_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_0;

	// Token: 0x04007F17 RID: 32535
	private static readonly IntPtr NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_0;

	// Token: 0x04007F18 RID: 32536
	private static readonly IntPtr NativeFieldInfoPtr_field_Internal_Static_Il2CppReferenceArray_1_Type_1;

	// Token: 0x04007F19 RID: 32537
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Il2CppStringArray_0;

	// Token: 0x04007F1A RID: 32538
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_0;

	// Token: 0x04007F1B RID: 32539
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04007F1C RID: 32540
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_0;

	// Token: 0x04007F1D RID: 32541
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_String_String_0;

	// Token: 0x04007F1E RID: 32542
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Object_Object_Type_0;

	// Token: 0x04007F1F RID: 32543
	private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_0;

	// Token: 0x04007F20 RID: 32544
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_1;

	// Token: 0x04007F21 RID: 32545
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_2;

	// Token: 0x04007F22 RID: 32546
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_0;

	// Token: 0x04007F23 RID: 32547
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_1;

	// Token: 0x04007F24 RID: 32548
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_1;

	// Token: 0x04007F25 RID: 32549
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_3;

	// Token: 0x04007F26 RID: 32550
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Object_Enum_4;

	// Token: 0x04007F27 RID: 32551
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_2;

	// Token: 0x04007F28 RID: 32552
	private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_0;

	// Token: 0x04007F29 RID: 32553
	private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_KeyValuePair_2_Type_MulticastDelegateNPublicSealedVoObObUnique_Type_0;

	// Token: 0x04007F2A RID: 32554
	private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Virtual_New_MulticastDelegateNPublicSealedObVoObFICBInMMObInBeUnique_Type_1;

	// Token: 0x04007F2B RID: 32555
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_2;

	// Token: 0x04007F2C RID: 32556
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_3;

	// Token: 0x04007F2D RID: 32557
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_3;

	// Token: 0x04007F2E RID: 32558
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Boolean_Object_byref_Object_4;

	// Token: 0x04007F2F RID: 32559
	private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Virtual_New_IDictionary_2_String_MulticastDelegateNPublicSealedObVoObFICBInKIObInBeUnique_Type_1;

	// Token: 0x04007F30 RID: 32560
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Object_Object_Type_1;

	// Token: 0x04007F31 RID: 32561
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_4;

	// Token: 0x04007F32 RID: 32562
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Boolean_Object_byref_Object_5;
}
