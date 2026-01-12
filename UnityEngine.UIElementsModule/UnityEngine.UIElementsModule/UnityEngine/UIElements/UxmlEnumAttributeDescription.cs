using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020002DC RID: 732
	public class UxmlEnumAttributeDescription<T> : TypedUxmlAttributeDescription<T> where T : new()
	{
		// Token: 0x06002685 RID: 9861 RVA: 0x000B5B28 File Offset: 0x000B3D28
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 663475, RefRangeEnd = 663495, XrefRangeStart = 663420, XrefRangeEnd = 663475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlEnumAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x000B5B74 File Offset: 0x000B3D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663495, XrefRangeEnd = 663506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override T GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_T_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x000B5C00 File Offset: 0x000B3E00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 663517, RefRangeEnd = 663519, XrefRangeStart = 663506, XrefRangeEnd = 663517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bag);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x000B5CC0 File Offset: 0x000B3EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663519, XrefRangeEnd = 663535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static U ConvertValueToEnum<U>(string v, U defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(v);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(U).IsValueType)
			{
				U u = defaultValue;
				intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultValue;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UxmlEnumAttributeDescription<U>.MethodInfoStoreGeneric_ConvertValueToEnum_Private_Static_U_String_U_0.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<U>(intPtr2, false, true);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x000B5D6C File Offset: 0x000B3F6C
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlEnumAttributeDescription()
		{
			Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlEnumAttributeDescription`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr);
			UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr, 100667811);
			UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_T_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr, 100667812);
			UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr, 100667813);
			UxmlEnumAttributeDescription<T>.NativeMethodInfoPtr_ConvertValueToEnum_Private_Static_U_String_U_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr, 100667814);
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x000B5E27 File Offset: 0x000B4027
		public UxmlEnumAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001AF9 RID: 6905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001AFA RID: 6906
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Virtual_T_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001AFB RID: 6907
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValueFromBag_Public_Boolean_IUxmlAttributes_CreationContext_byref_T_0;

		// Token: 0x04001AFC RID: 6908
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValueToEnum_Private_Static_U_String_U_0;

		// Token: 0x020002DD RID: 733
		[ObfuscatedName("UnityEngine.UIElements.UxmlEnumAttributeDescription`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique : Object
		{
			// Token: 0x0600268C RID: 9868 RVA: 0x000B5E30 File Offset: 0x000B4030
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600268D RID: 9869 RVA: 0x000B5E7C File Offset: 0x000B407C
			[CallerCount(0)]
			public unsafe T _GetValueFromBag_b__3_0(string s, T convertible)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = convertible;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref convertible;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_T_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}

			// Token: 0x0600268E RID: 9870 RVA: 0x000B5F38 File Offset: 0x000B4138
			[CallerCount(0)]
			public unsafe T _TryGetValueFromBag_b__4_0(string s, T convertible)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = convertible;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref convertible;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_T_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}

			// Token: 0x0600268F RID: 9871 RVA: 0x000B5FF4 File Offset: 0x000B41F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique()
			{
				Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr);
				UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr, "<>9");
				UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr, "<>9__3_0");
				UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr, "<>9__4_0");
				UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr, 100667816);
				UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_T_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr, 100667817);
				UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_T_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>.NativeClassPtr, 100667818);
			}

			// Token: 0x06002690 RID: 9872 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000BF0 RID: 3056
			// (get) Token: 0x06002691 RID: 9873 RVA: 0x000B60D4 File Offset: 0x000B42D4
			// (set) Token: 0x06002692 RID: 9874 RVA: 0x000B60FF File Offset: 0x000B42FF
			public unsafe static UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BF1 RID: 3057
			// (get) Token: 0x06002693 RID: 9875 RVA: 0x000B6114 File Offset: 0x000B4314
			// (set) Token: 0x06002694 RID: 9876 RVA: 0x000B613F File Offset: 0x000B433F
			public unsafe static Func<string, T, T> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, T, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000BF2 RID: 3058
			// (get) Token: 0x06002695 RID: 9877 RVA: 0x000B6154 File Offset: 0x000B4354
			// (set) Token: 0x06002696 RID: 9878 RVA: 0x000B617F File Offset: 0x000B437F
			public unsafe static Func<string, T, T> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, T, T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UxmlEnumAttributeDescription<T>.ObjectCompilerGeneratedNPrivateSealed1TFu3StTFu3StTUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001AFD RID: 6909
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001AFE RID: 6910
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04001AFF RID: 6911
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04001B00 RID: 6912
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001B01 RID: 6913
			private static readonly IntPtr NativeMethodInfoPtr__GetValueFromBag_b__3_0_Internal_T_String_T_0;

			// Token: 0x04001B02 RID: 6914
			private static readonly IntPtr NativeMethodInfoPtr__TryGetValueFromBag_b__4_0_Internal_T_String_T_0;
		}

		// Token: 0x020002DE RID: 734
		private sealed class MethodInfoStoreGeneric_ConvertValueToEnum_Private_Static_U_String_U_0
		{
			// Token: 0x04001B03 RID: 6915
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UxmlEnumAttributeDescription<U>.NativeMethodInfoPtr_ConvertValueToEnum_Private_Static_U_String_U_0, Il2CppClassPointerStore<UxmlEnumAttributeDescription<U>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)) }))));
		}
	}
}
