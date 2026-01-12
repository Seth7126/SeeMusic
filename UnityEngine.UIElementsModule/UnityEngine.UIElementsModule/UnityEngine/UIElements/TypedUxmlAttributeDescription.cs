using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002CC RID: 716
	public class TypedUxmlAttributeDescription<T> : UxmlAttributeDescription
	{
		// Token: 0x0600262C RID: 9772 RVA: 0x000B4378 File Offset: 0x000B2578
		[CallerCount(0)]
		public unsafe virtual T GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr_GetValueFromBag_Public_Abstract_Virtual_New_T_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x000B4404 File Offset: 0x000B2604
		// (set) Token: 0x0600262E RID: 9774 RVA: 0x000B4454 File Offset: 0x000B2654
		public unsafe T defaultValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr_get_defaultValue_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr_set_defaultValue_Public_set_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000B44EC File Offset: 0x000B26EC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 663116, RefRangeEnd = 663121, XrefRangeStart = 663115, XrefRangeEnd = 663116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypedUxmlAttributeDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000B4538 File Offset: 0x000B2738
		// Note: this type is marked as 'beforefieldinit'.
		static TypedUxmlAttributeDescription()
		{
			Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TypedUxmlAttributeDescription`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr);
			TypedUxmlAttributeDescription<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr, "<defaultValue>k__BackingField");
			TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr_GetValueFromBag_Public_Abstract_Virtual_New_T_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr, 100667774);
			TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr_get_defaultValue_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr, 100667775);
			TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr_set_defaultValue_Public_set_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr, 100667776);
			TypedUxmlAttributeDescription<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypedUxmlAttributeDescription<T>>.NativeClassPtr, 100667777);
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000B4607 File Offset: 0x000B2807
		public TypedUxmlAttributeDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x000B4610 File Offset: 0x000B2810
		// (set) Token: 0x06002633 RID: 9779 RVA: 0x000B463C File Offset: 0x000B283C
		public unsafe T field_Private_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedUxmlAttributeDescription<T>.NativeFieldInfoPtr_field_Private_T_0);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypedUxmlAttributeDescription<T>.NativeFieldInfoPtr_field_Private_T_0);
				Type typeFromHandle = typeof(T);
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

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06002634 RID: 9780 RVA: 0x00003789 File Offset: 0x00001989
		public override string defaultValueAsString
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04001ACC RID: 6860
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

		// Token: 0x04001ACD RID: 6861
		private static readonly IntPtr NativeMethodInfoPtr_GetValueFromBag_Public_Abstract_Virtual_New_T_IUxmlAttributes_CreationContext_0;

		// Token: 0x04001ACE RID: 6862
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultValue_Public_get_T_0;

		// Token: 0x04001ACF RID: 6863
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultValue_Public_set_Void_T_0;

		// Token: 0x04001AD0 RID: 6864
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
