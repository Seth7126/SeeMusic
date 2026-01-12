using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E5 RID: 741
	public class UxmlFactory<TCreatedType, TTraits> : Object where TCreatedType : VisualElement, new() where TTraits : UxmlTraits, new()
	{
		// Token: 0x060026A8 RID: 9896 RVA: 0x000B65D4 File Offset: 0x000B47D4
		[CallerCount(91)]
		[CachedScanResults(RefRangeStart = 663580, RefRangeEnd = 663671, XrefRangeStart = 663535, XrefRangeEnd = 663580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060026A9 RID: 9897 RVA: 0x000B6620 File Offset: 0x000B4820
		public unsafe virtual string uxmlName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663671, XrefRangeEnd = 663676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_get_uxmlName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060026AA RID: 9898 RVA: 0x000B6678 File Offset: 0x000B4878
		public unsafe virtual string uxmlNamespace
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663676, XrefRangeEnd = 663682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_get_uxmlNamespace_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060026AB RID: 9899 RVA: 0x000B66D0 File Offset: 0x000B48D0
		public unsafe virtual string uxmlQualifiedName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663682, XrefRangeEnd = 663687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000B6728 File Offset: 0x000B4928
		[CallerCount(0)]
		public unsafe virtual bool AcceptsAttributeBag(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_AcceptsAttributeBag_Public_Virtual_New_Boolean_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000B67B8 File Offset: 0x000B49B8
		[CallerCount(0)]
		public unsafe virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_Create_Public_Virtual_New_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000B6850 File Offset: 0x000B4A50
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlFactory()
		{
			Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlFactory`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCreatedType>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TTraits>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr);
			UxmlFactory<TCreatedType, TTraits>.NativeFieldInfoPtr_m_Traits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, "m_Traits");
			UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, 100667825);
			UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_get_uxmlName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, 100667826);
			UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_get_uxmlNamespace_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, 100667827);
			UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, 100667828);
			UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_AcceptsAttributeBag_Public_Virtual_New_Boolean_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, 100667829);
			UxmlFactory<TCreatedType, TTraits>.NativeMethodInfoPtr_Create_Public_Virtual_New_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlFactory<TCreatedType, TTraits>>.NativeClassPtr, 100667830);
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000022B4 File Offset: 0x000004B4
		public UxmlFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x000B695C File Offset: 0x000B4B5C
		// (set) Token: 0x060026B1 RID: 9905 RVA: 0x000B6988 File Offset: 0x000B4B88
		public unsafe TTraits m_Traits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlFactory<TCreatedType, TTraits>.NativeFieldInfoPtr_m_Traits);
				return IL2CPP.PointerToValueGeneric<TTraits>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlFactory<TCreatedType, TTraits>.NativeFieldInfoPtr_m_Traits);
				Type typeFromHandle = typeof(TTraits);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x00003789 File Offset: 0x00001989
		public bool canHaveAnyAttribute
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x00003789 File Offset: 0x00001989
		public virtual IEnumerable<UxmlAttributeDescription> uxmlAttributesDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x00003789 File Offset: 0x00001989
		public virtual IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x000B6A44 File Offset: 0x000B4C44
		public virtual string substituteForTypeName
		{
			get
			{
				bool flag = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TCreatedType>()) == Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<VisualElement>());
				string text;
				if (flag)
				{
					text = string.Empty;
				}
				else
				{
					text = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<VisualElement>()).Name;
				}
				return text;
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060026B6 RID: 9910 RVA: 0x000B6A88 File Offset: 0x000B4C88
		public virtual string substituteForTypeNamespace
		{
			get
			{
				bool flag = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TCreatedType>()) == Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<VisualElement>());
				string text;
				if (flag)
				{
					text = string.Empty;
				}
				else
				{
					text = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<VisualElement>()).Namespace ?? string.Empty;
				}
				return text;
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x000B6AD8 File Offset: 0x000B4CD8
		public virtual string substituteForTypeQualifiedName
		{
			get
			{
				bool flag = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<TCreatedType>()) == Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<VisualElement>());
				string text;
				if (flag)
				{
					text = string.Empty;
				}
				else
				{
					text = Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<VisualElement>()).FullName;
				}
				return text;
			}
		}

		// Token: 0x04001B0B RID: 6923
		private static readonly IntPtr NativeFieldInfoPtr_m_Traits;

		// Token: 0x04001B0C RID: 6924
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001B0D RID: 6925
		private static readonly IntPtr NativeMethodInfoPtr_get_uxmlName_Public_Virtual_New_get_String_0;

		// Token: 0x04001B0E RID: 6926
		private static readonly IntPtr NativeMethodInfoPtr_get_uxmlNamespace_Public_Virtual_New_get_String_0;

		// Token: 0x04001B0F RID: 6927
		private static readonly IntPtr NativeMethodInfoPtr_get_uxmlQualifiedName_Public_Virtual_New_get_String_0;

		// Token: 0x04001B10 RID: 6928
		private static readonly IntPtr NativeMethodInfoPtr_AcceptsAttributeBag_Public_Virtual_New_Boolean_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001B11 RID: 6929
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_New_VisualElement_IUxmlAttributes_CreationContext_0;
	}
}
