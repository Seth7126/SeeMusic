using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

// Token: 0x0200015C RID: 348
[ObfuscatedName("MGKCBKFOKMM")]
public class ObjectPrivateUnique : Object
{
	// Token: 0x060041ED RID: 16877 RVA: 0x001639DC File Offset: 0x00161BDC
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPrivateUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060041EE RID: 16878 RVA: 0x00163A28 File Offset: 0x00161C28
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159282, XrefRangeEnd = 159284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Public_Static_Void_IList_1_T_0<T>(IList<T> param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateUnique.MethodInfoStoreGeneric_Method_Public_Static_Void_IList_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060041EF RID: 16879 RVA: 0x00163A74 File Offset: 0x00161C74
	[CallerCount(29)]
	[CachedScanResults(RefRangeStart = 159286, RefRangeEnd = 159315, XrefRangeStart = 159284, XrefRangeEnd = 159286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Public_Static_Void_IList_1_T_IComparer_1_T_0<T>(IList<T> param_0, IComparer<T> param_1)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateUnique.MethodInfoStoreGeneric_Method_Public_Static_Void_IList_1_T_IComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060041F0 RID: 16880 RVA: 0x00163AD8 File Offset: 0x00161CD8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 94803, RefRangeEnd = 94804, XrefRangeStart = 94803, XrefRangeEnd = 94804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Method_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>(IList<T> param_0, int param_1, int param_2, IComparer<T> param_3)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPrivateUnique.MethodInfoStoreGeneric_Method_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060041F1 RID: 16881 RVA: 0x00163B60 File Offset: 0x00161D60
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPrivateUnique()
	{
		Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MGKCBKFOKMM");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr);
		ObjectPrivateUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr, 100674055);
		ObjectPrivateUnique.NativeMethodInfoPtr_Method_Public_Static_Void_IList_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr, 100674056);
		ObjectPrivateUnique.NativeMethodInfoPtr_Method_Public_Static_Void_IList_1_T_IComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr, 100674057);
		ObjectPrivateUnique.NativeMethodInfoPtr_Method_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr, 100674058);
	}

	// Token: 0x060041F2 RID: 16882 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPrivateUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04003626 RID: 13862
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04003627 RID: 13863
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Void_IList_1_T_0;

	// Token: 0x04003628 RID: 13864
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Void_IList_1_T_IComparer_1_T_0;

	// Token: 0x04003629 RID: 13865
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0;

	// Token: 0x0200015D RID: 349
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_Void_IList_1_T_0<T>
	{
		// Token: 0x0400362A RID: 13866
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPrivateUnique.NativeMethodInfoPtr_Method_Public_Static_Void_IList_1_T_0, Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	// Token: 0x0200015E RID: 350
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_Void_IList_1_T_IComparer_1_T_0<T>
	{
		// Token: 0x0400362B RID: 13867
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPrivateUnique.NativeMethodInfoPtr_Method_Public_Static_Void_IList_1_T_IComparer_1_T_0, Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	// Token: 0x0200015F RID: 351
	private sealed class MethodInfoStoreGeneric_Method_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>
	{
		// Token: 0x0400362C RID: 13868
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPrivateUnique.NativeMethodInfoPtr_Method_Private_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0, Il2CppClassPointerStore<ObjectPrivateUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}
}
