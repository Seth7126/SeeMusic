using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace MakeIt.Core
{
	// Token: 0x02000010 RID: 16
	public static class GeneralUtility : global::Il2CppSystem.Object
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00003E70 File Offset: 0x00002070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Swap<T>(ref T lhs, ref T rhs)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_Swap_Public_Static_Void_byref_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			lhs = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			rhs = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr6, false, false));
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003F18 File Offset: 0x00002118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180258, XrefRangeEnd = 1180371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPrettyName(this Type type, bool includeNamespaces = false, bool useBuiltInNames = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeNamespaces;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useBuiltInNames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.NativeMethodInfoPtr_GetPrettyName_Public_Static_String_Type_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003F94 File Offset: 0x00002194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180371, XrefRangeEnd = 1180372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T SetName<T>(this T obj, string name) where T : global::UnityEngine.Object
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_SetName_Public_Static_T_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004040 File Offset: 0x00002240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180372, XrefRangeEnd = 1180377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TAttribute GetAttribute<TAttribute>(Il2CppReferenceArray<global::Il2CppSystem.Object> attributes) where TAttribute : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_GetAttribute_Private_Static_TAttribute_Il2CppReferenceArray_1_Object_0<TAttribute>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TAttribute>(intPtr, false, true);
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004098 File Offset: 0x00002298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180377, XrefRangeEnd = 1180388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<TAttribute> GetAttributes<TAttribute>(Il2CppReferenceArray<global::Il2CppSystem.Object> attributes) where TAttribute : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_GetAttributes_Private_Static_Il2CppArrayBase_1_TAttribute_Il2CppReferenceArray_1_Object_0<TAttribute>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<TAttribute>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000040EC File Offset: 0x000022EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180388, XrefRangeEnd = 1180389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TAttribute GetAttribute<TAttribute>(Type type, bool inherit = true) where TAttribute : Attribute
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_GetAttribute_Public_Static_TAttribute_Type_Boolean_0<TAttribute>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TAttribute>(intPtr, false, true);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004154 File Offset: 0x00002354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<TAttribute> GetAttributes<TAttribute>(Type type, bool inherit = true) where TAttribute : Attribute
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_Type_Boolean_0<TAttribute>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<TAttribute>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000041BC File Offset: 0x000023BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180389, XrefRangeEnd = 1180390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TAttribute GetAttribute<TAttribute>(FieldInfo field) where TAttribute : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_GetAttribute_Public_Static_TAttribute_FieldInfo_0<TAttribute>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TAttribute>(intPtr, false, true);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004214 File Offset: 0x00002414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<TAttribute> GetAttributes<TAttribute>(FieldInfo field) where TAttribute : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_FieldInfo_0<TAttribute>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<TAttribute>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004268 File Offset: 0x00002468
		[CallerCount(0)]
		public unsafe static void DisableAndThrowOnUnassignedClassInstance<TField>(this MonoBehaviour component, TField field, string message) where TField : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TField).IsValueType)
			{
				TField tfield = field;
				intPtr = ((tfield is string) ? IL2CPP.ManagedStringToIl2Cpp(tfield as string) : IL2CPP.Il2CppObjectBaseToPtr(tfield as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref field;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_DisableAndThrowOnUnassignedClassInstance_Public_Static_Void_MonoBehaviour_TField_String_0<TField>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004320 File Offset: 0x00002520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180390, XrefRangeEnd = 1180394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableAndThrowOnUnassignedReference<TField>(this MonoBehaviour component, TField field, string message) where TField : global::UnityEngine.Object
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TField).IsValueType)
			{
				TField tfield = field;
				intPtr = ((tfield is string) ? IL2CPP.ManagedStringToIl2Cpp(tfield as string) : IL2CPP.Il2CppObjectBaseToPtr(tfield as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref field;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_DisableAndThrowOnUnassignedReference_Public_Static_Void_MonoBehaviour_TField_String_0<TField>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000043D8 File Offset: 0x000025D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180394, XrefRangeEnd = 1180398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableAndThrowOnMissingComponent<TField>(this MonoBehaviour component, TField field, string message) where TField : Component
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TField).IsValueType)
			{
				TField tfield = field;
				intPtr = ((tfield is string) ? IL2CPP.ManagedStringToIl2Cpp(tfield as string) : IL2CPP.Il2CppObjectBaseToPtr(tfield as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref field;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GeneralUtility.MethodInfoStoreGeneric_DisableAndThrowOnMissingComponent_Public_Static_Void_MonoBehaviour_TField_String_0<TField>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004490 File Offset: 0x00002690
		// Note: this type is marked as 'beforefieldinit'.
		static GeneralUtility()
		{
			Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Core.dll", "MakeIt.Core", "GeneralUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr);
			GeneralUtility.NativeMethodInfoPtr_Swap_Public_Static_Void_byref_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663341);
			GeneralUtility.NativeMethodInfoPtr_GetPrettyName_Public_Static_String_Type_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663342);
			GeneralUtility.NativeMethodInfoPtr_SetName_Public_Static_T_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663343);
			GeneralUtility.NativeMethodInfoPtr_GetAttribute_Private_Static_TAttribute_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663344);
			GeneralUtility.NativeMethodInfoPtr_GetAttributes_Private_Static_Il2CppArrayBase_1_TAttribute_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663345);
			GeneralUtility.NativeMethodInfoPtr_GetAttribute_Public_Static_TAttribute_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663346);
			GeneralUtility.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663347);
			GeneralUtility.NativeMethodInfoPtr_GetAttribute_Public_Static_TAttribute_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663348);
			GeneralUtility.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663349);
			GeneralUtility.NativeMethodInfoPtr_DisableAndThrowOnUnassignedClassInstance_Public_Static_Void_MonoBehaviour_TField_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663350);
			GeneralUtility.NativeMethodInfoPtr_DisableAndThrowOnUnassignedReference_Public_Static_Void_MonoBehaviour_TField_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663351);
			GeneralUtility.NativeMethodInfoPtr_DisableAndThrowOnMissingComponent_Public_Static_Void_MonoBehaviour_TField_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr, 100663352);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000020DC File Offset: 0x000002DC
		public GeneralUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Public_Static_Void_byref_T_byref_T_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_GetPrettyName_Public_Static_String_Type_Boolean_Boolean_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_SetName_Public_Static_T_T_String_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Private_Static_TAttribute_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Private_Static_Il2CppArrayBase_1_TAttribute_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_TAttribute_Type_Boolean_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_Type_Boolean_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_TAttribute_FieldInfo_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_FieldInfo_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_DisableAndThrowOnUnassignedClassInstance_Public_Static_Void_MonoBehaviour_TField_String_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_DisableAndThrowOnUnassignedReference_Public_Static_Void_MonoBehaviour_TField_String_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_DisableAndThrowOnMissingComponent_Public_Static_Void_MonoBehaviour_TField_String_0;

		// Token: 0x02000011 RID: 17
		private sealed class MethodInfoStoreGeneric_Swap_Public_Static_Void_byref_T_byref_T_0<T>
		{
			// Token: 0x04000056 RID: 86
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_Swap_Public_Static_Void_byref_T_byref_T_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000012 RID: 18
		private sealed class MethodInfoStoreGeneric_SetName_Public_Static_T_T_String_0<T>
		{
			// Token: 0x04000057 RID: 87
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_SetName_Public_Static_T_T_String_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000013 RID: 19
		private sealed class MethodInfoStoreGeneric_GetAttribute_Private_Static_TAttribute_Il2CppReferenceArray_1_Object_0<TAttribute>
		{
			// Token: 0x04000058 RID: 88
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_GetAttribute_Private_Static_TAttribute_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAttribute>.NativeClassPtr)) }))));
		}

		// Token: 0x02000014 RID: 20
		private sealed class MethodInfoStoreGeneric_GetAttributes_Private_Static_Il2CppArrayBase_1_TAttribute_Il2CppReferenceArray_1_Object_0<TAttribute>
		{
			// Token: 0x04000059 RID: 89
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_GetAttributes_Private_Static_Il2CppArrayBase_1_TAttribute_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAttribute>.NativeClassPtr)) }))));
		}

		// Token: 0x02000015 RID: 21
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_TAttribute_Type_Boolean_0<TAttribute>
		{
			// Token: 0x0400005A RID: 90
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_GetAttribute_Public_Static_TAttribute_Type_Boolean_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAttribute>.NativeClassPtr)) }))));
		}

		// Token: 0x02000016 RID: 22
		private sealed class MethodInfoStoreGeneric_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_Type_Boolean_0<TAttribute>
		{
			// Token: 0x0400005B RID: 91
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_Type_Boolean_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAttribute>.NativeClassPtr)) }))));
		}

		// Token: 0x02000017 RID: 23
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_TAttribute_FieldInfo_0<TAttribute>
		{
			// Token: 0x0400005C RID: 92
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_GetAttribute_Public_Static_TAttribute_FieldInfo_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAttribute>.NativeClassPtr)) }))));
		}

		// Token: 0x02000018 RID: 24
		private sealed class MethodInfoStoreGeneric_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_FieldInfo_0<TAttribute>
		{
			// Token: 0x0400005D RID: 93
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_GetAttributes_Public_Static_Il2CppArrayBase_1_TAttribute_FieldInfo_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAttribute>.NativeClassPtr)) }))));
		}

		// Token: 0x02000019 RID: 25
		private sealed class MethodInfoStoreGeneric_DisableAndThrowOnUnassignedClassInstance_Public_Static_Void_MonoBehaviour_TField_String_0<TField>
		{
			// Token: 0x0400005E RID: 94
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_DisableAndThrowOnUnassignedClassInstance_Public_Static_Void_MonoBehaviour_TField_String_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TField>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001A RID: 26
		private sealed class MethodInfoStoreGeneric_DisableAndThrowOnUnassignedReference_Public_Static_Void_MonoBehaviour_TField_String_0<TField>
		{
			// Token: 0x0400005F RID: 95
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_DisableAndThrowOnUnassignedReference_Public_Static_Void_MonoBehaviour_TField_String_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TField>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001B RID: 27
		private sealed class MethodInfoStoreGeneric_DisableAndThrowOnMissingComponent_Public_Static_Void_MonoBehaviour_TField_String_0<TField>
		{
			// Token: 0x04000060 RID: 96
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GeneralUtility.NativeMethodInfoPtr_DisableAndThrowOnMissingComponent_Public_Static_Void_MonoBehaviour_TField_String_0, Il2CppClassPointerStore<GeneralUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TField>.NativeClassPtr)) }))));
		}
	}
}
