using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200011F RID: 287
	public class BaseFieldTraits<TValueType, TValueUxmlAttributeType> : BaseField<TValueType>.UxmlTraits where TValueUxmlAttributeType : TypedUxmlAttributeDescription<TValueType>, new()
	{
		// Token: 0x06000E79 RID: 3705 RVA: 0x00048F44 File Offset: 0x00047144
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 637820, RefRangeEnd = 637822, XrefRangeStart = 637765, XrefRangeEnd = 637820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00048FE0 File Offset: 0x000471E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 637895, RefRangeEnd = 637897, XrefRangeStart = 637822, XrefRangeEnd = 637895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseFieldTraits()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseFieldTraits<TValueType, TValueUxmlAttributeType>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0004902C File Offset: 0x0004722C
		// Note: this type is marked as 'beforefieldinit'.
		static BaseFieldTraits()
		{
			Il2CppClassPointerStore<BaseFieldTraits<TValueType, TValueUxmlAttributeType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseFieldTraits`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueUxmlAttributeType>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseFieldTraits<TValueType, TValueUxmlAttributeType>>.NativeClassPtr);
			BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseFieldTraits<TValueType, TValueUxmlAttributeType>>.NativeClassPtr, "m_Value");
			BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFieldTraits<TValueType, TValueUxmlAttributeType>>.NativeClassPtr, 100665088);
			BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseFieldTraits<TValueType, TValueUxmlAttributeType>>.NativeClassPtr, 100665089);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000490E5 File Offset: 0x000472E5
		public BaseFieldTraits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000490F0 File Offset: 0x000472F0
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x0004911C File Offset: 0x0004731C
		public unsafe TValueUxmlAttributeType m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeFieldInfoPtr_m_Value);
				return IL2CPP.PointerToValueGeneric<TValueUxmlAttributeType>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseFieldTraits<TValueType, TValueUxmlAttributeType>.NativeFieldInfoPtr_m_Value);
				Type typeFromHandle = typeof(TValueUxmlAttributeType);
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

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
