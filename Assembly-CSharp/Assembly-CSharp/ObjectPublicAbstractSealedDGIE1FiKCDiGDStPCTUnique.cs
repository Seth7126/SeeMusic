using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;
using UnityEngine;

// Token: 0x020000C3 RID: 195
[ObfuscatedName("GJGGPEFAJJH")]
public static class ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique : global::Il2CppSystem.Object
{
	// Token: 0x06002130 RID: 8496 RVA: 0x000BBAD0 File Offset: 0x000B9CD0
	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 92067, RefRangeEnd = 92080, XrefRangeStart = 92044, XrefRangeEnd = 92067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IEnumerable<FileInfo> Method_Public_Static_IEnumerable_1_FileInfo_DirectoryInfo_Il2CppStringArray_0(this DirectoryInfo param_0, Il2CppStringArray param_1 = null)
	{
		if (param_1 == null)
		{
			param_1 = new Il2CppStringArray(0L);
		}
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.NativeMethodInfoPtr_Method_Public_Static_IEnumerable_1_FileInfo_DirectoryInfo_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FileInfo>>(intPtr3) : null;
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x000BBB5C File Offset: 0x000B9D5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92080, XrefRangeEnd = 92095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static T Method_Public_Static_T_Component_T_PDM_0<T>(this Component param_0, T param_1) where T : Component
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr;
		if (!typeof(T).IsValueType)
		{
			T t = param_1;
			intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
		}
		else
		{
			intPtr = ref param_1;
		}
		ptr2 = intPtr;
		IntPtr intPtr3;
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.MethodInfoStoreGeneric_Method_Public_Static_T_Component_T_PDM_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x000BBC08 File Offset: 0x000B9E08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92095, XrefRangeEnd = 92096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static T Method_Public_Static_T_GameObject_T_PDM_0<T>(this GameObject param_0, T param_1) where T : Component
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
		}
		ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr;
		if (!typeof(T).IsValueType)
		{
			T t = param_1;
			intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
		}
		else
		{
			intPtr = ref param_1;
		}
		ptr2 = intPtr;
		IntPtr intPtr3;
		IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.MethodInfoStoreGeneric_Method_Public_Static_T_GameObject_T_PDM_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
		Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
	}

	// Token: 0x06002133 RID: 8499 RVA: 0x000BBCB3 File Offset: 0x000B9EB3
	public static IEnumerable<FileInfo> Method_Public_Static_IEnumerable_1_FileInfo_DirectoryInfo_Il2CppStringArray_0(DirectoryInfo KCEKAEJGMKD, params string[] GDGFFLLCILM)
	{
		return KCEKAEJGMKD.Method_Public_Static_IEnumerable_1_FileInfo_DirectoryInfo_Il2CppStringArray_0(new Il2CppStringArray(GDGFFLLCILM));
	}

	// Token: 0x06002134 RID: 8500 RVA: 0x000BBCC8 File Offset: 0x000B9EC8
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique()
	{
		Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GJGGPEFAJJH");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr);
		ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.NativeMethodInfoPtr_Method_Public_Static_IEnumerable_1_FileInfo_DirectoryInfo_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr, 100668924);
		ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.NativeMethodInfoPtr_Method_Public_Static_T_Component_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr, 100668925);
		ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.NativeMethodInfoPtr_Method_Public_Static_T_GameObject_T_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr, 100668926);
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04001B8A RID: 7050
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_IEnumerable_1_FileInfo_DirectoryInfo_Il2CppStringArray_0;

	// Token: 0x04001B8B RID: 7051
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_T_Component_T_PDM_0;

	// Token: 0x04001B8C RID: 7052
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_T_GameObject_T_PDM_0;

	// Token: 0x020000C4 RID: 196
	[ObfuscatedName("GJGGPEFAJJH/GBOCEIADIJG")]
	public sealed class ObjectNPrivateSealedStexUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06002136 RID: 8502 RVA: 0x000BBD34 File Offset: 0x000B9F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 92032, XrefRangeEnd = 92044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_FileInfo_PDM_0(FileInfo f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeMethodInfoPtr_Method_Internal_Boolean_FileInfo_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x000BBD9C File Offset: 0x000B9F9C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedStexUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000BBDE8 File Offset: 0x000B9FE8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedStexUnique()
		{
			Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr, "GBOCEIADIJG");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique>.NativeClassPtr);
			ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique>.NativeClassPtr, "extensions");
			ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeMethodInfoPtr_Method_Internal_Boolean_FileInfo_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique>.NativeClassPtr, 100668927);
			ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique>.NativeClassPtr, 100668928);
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedStexUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x000BBE50 File Offset: 0x000BA050
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x000BBE84 File Offset: 0x000BA084
		public unsafe Il2CppStringArray extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeFieldInfoPtr_extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.ObjectNPrivateSealedStexUnique.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B8D RID: 7053
		private static readonly IntPtr NativeFieldInfoPtr_extensions;

		// Token: 0x04001B8E RID: 7054
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_FileInfo_PDM_0;

		// Token: 0x04001B8F RID: 7055
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x020000C5 RID: 197
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_T_Component_T_PDM_0<T>
	{
		// Token: 0x04001B90 RID: 7056
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.NativeMethodInfoPtr_Method_Public_Static_T_Component_T_PDM_0, Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}

	// Token: 0x020000C6 RID: 198
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_T_GameObject_T_PDM_0<T>
	{
		// Token: 0x04001B91 RID: 7057
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique.NativeMethodInfoPtr_Method_Public_Static_T_GameObject_T_PDM_0, Il2CppClassPointerStore<ObjectPublicAbstractSealedDGIE1FiKCDiGDStPCTUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}
}
