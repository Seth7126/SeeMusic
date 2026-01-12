using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002DF RID: 735
	public class UxmlTraits : Object
	{
		// Token: 0x06002698 RID: 9880 RVA: 0x000B61E8 File Offset: 0x000B43E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 520118, RefRangeEnd = 520121, XrefRangeStart = 520118, XrefRangeEnd = 520121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlTraits()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlTraits.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x0600269F RID: 9887 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002699 RID: 9881 RVA: 0x000B6234 File Offset: 0x000B4434
		public unsafe bool canHaveAnyAttribute
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlTraits.NativeMethodInfoPtr_set_canHaveAnyAttribute_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000B6288 File Offset: 0x000B4488
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000B6324 File Offset: 0x000B4524
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlTraits()
		{
			Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlTraits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr);
			UxmlTraits.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr, "<canHaveAnyAttribute>k__BackingField");
			UxmlTraits.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr, 100667819);
			UxmlTraits.NativeMethodInfoPtr_set_canHaveAnyAttribute_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr, 100667820);
			UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlTraits>.NativeClassPtr, 100667821);
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000022B4 File Offset: 0x000004B4
		public UxmlTraits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x000B63A4 File Offset: 0x000B45A4
		// (set) Token: 0x0600269E RID: 9886 RVA: 0x000B63CC File Offset: 0x000B45CC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTraits.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlTraits.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060026A0 RID: 9888 RVA: 0x00003789 File Offset: 0x00001989
		public virtual IEnumerable<UxmlAttributeDescription> uxmlAttributesDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060026A1 RID: 9889 RVA: 0x00003789 File Offset: 0x00001989
		public virtual IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x00003789 File Offset: 0x00001989
		public IEnumerable<UxmlAttributeDescription> GetAllAttributeDescriptionForType(Type t)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001B04 RID: 6916
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001B05 RID: 6917
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001B06 RID: 6918
		private static readonly IntPtr NativeMethodInfoPtr_set_canHaveAnyAttribute_Protected_set_Void_Boolean_0;

		// Token: 0x04001B07 RID: 6919
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_New_Void_VisualElement_IUxmlAttributes_CreationContext_0;

		// Token: 0x020002E0 RID: 736
		public sealed class <get_uxmlAttributesDescription>d__6
		{
		}

		// Token: 0x020002E1 RID: 737
		public sealed class <get_uxmlChildElementsDescription>d__8
		{
		}

		// Token: 0x020002E2 RID: 738
		[Serializable]
		public sealed class <>c
		{
		}

		// Token: 0x020002E3 RID: 739
		public sealed class <GetAllAttributeDescriptionForType>d__10
		{
		}
	}
}
