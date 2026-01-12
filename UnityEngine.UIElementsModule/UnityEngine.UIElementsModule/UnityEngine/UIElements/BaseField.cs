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
	// Token: 0x0200011D RID: 285
	public class BaseField<TValueType> : BindableElement
	{
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00047968 File Offset: 0x00045B68
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x000479C0 File Offset: 0x00045BC0
		public unsafe VisualElement visualInput
		{
			[CallerCount(36)]
			[CachedScanResults(RefRangeStart = 637215, RefRangeEnd = 637251, XrefRangeStart = 637215, XrefRangeEnd = 637215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_get_visualInput_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637251, XrefRangeEnd = 637352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_set_visualInput_Internal_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00047A1C File Offset: 0x00045C1C
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00047A6C File Offset: 0x00045C6C
		public unsafe TValueType rawValue
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 637352, RefRangeEnd = 637354, XrefRangeStart = 637352, XrefRangeEnd = 637352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_get_rawValue_Protected_get_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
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
					if (!typeof(TValueType).IsValueType)
					{
						TValueType tvalueType = value;
						intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_set_rawValue_Protected_set_Void_TValueType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x00047B04 File Offset: 0x00045D04
		// (set) Token: 0x06000E30 RID: 3632 RVA: 0x00047B5C File Offset: 0x00045D5C
		public unsafe virtual TValueType value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 637352, RefRangeEnd = 637354, XrefRangeStart = 637352, XrefRangeEnd = 637354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.NativeMethodInfoPtr_get_value_Public_Virtual_New_get_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, false, true);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637356, RefRangeEnd = 637357, XrefRangeStart = 637354, XrefRangeEnd = 637356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TValueType).IsValueType)
					{
						TValueType tvalueType = value;
						intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.NativeMethodInfoPtr_set_value_Public_Virtual_New_set_Void_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x00047C00 File Offset: 0x00045E00
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x00047C58 File Offset: 0x00045E58
		public unsafe Label labelElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_get_labelElement_Public_get_Label_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Label>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637357, XrefRangeEnd = 637358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_set_labelElement_Private_set_Void_Label_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x00047CB4 File Offset: 0x00045EB4
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x00047D00 File Offset: 0x00045F00
		public unsafe virtual string label
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637358, XrefRangeEnd = 637371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_get_label_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637371, XrefRangeEnd = 637379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_set_label_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x00047D5C File Offset: 0x00045F5C
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe virtual bool showMixedValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_get_showMixedValue_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00047DAC File Offset: 0x00045FAC
		public unsafe Label mixedValueLabel
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 637391, RefRangeEnd = 637392, XrefRangeStart = 637379, XrefRangeEnd = 637391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_get_mixedValueLabel_Protected_get_Label_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Label>(intPtr3) : null;
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00047E04 File Offset: 0x00046004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637392, XrefRangeEnd = 637448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseField(string label)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00047E68 File Offset: 0x00046068
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 637504, RefRangeEnd = 637509, XrefRangeStart = 637448, XrefRangeEnd = 637504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseField(string label, VisualElement visualInput)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visualInput);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr__ctor_Protected_Void_String_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00047EE4 File Offset: 0x000460E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637509, XrefRangeEnd = 637519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAttachToPanel(AttachToPanelEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00047F40 File Offset: 0x00046140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637519, XrefRangeEnd = 637538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x00047F9C File Offset: 0x0004619C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637538, XrefRangeEnd = 637548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnInspectorFieldGeometryChanged(GeometryChangedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_OnInspectorFieldGeometryChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00047FF8 File Offset: 0x000461F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637548, XrefRangeEnd = 637616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AlignLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.NativeMethodInfoPtr_AlignLabel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x0004803C File Offset: 0x0004623C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637616, XrefRangeEnd = 637747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateMixedValueContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0004808C File Offset: 0x0004628C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 637751, RefRangeEnd = 637752, XrefRangeStart = 637747, XrefRangeEnd = 637751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetValueWithoutNotify(TValueType newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TValueType).IsValueType)
				{
					TValueType tvalueType = newValue;
					intPtr = ((tvalueType is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalueType as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalueType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref newValue;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_New_Void_TValueType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00048130 File Offset: 0x00046330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637752, XrefRangeEnd = 637762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x00048180 File Offset: 0x00046380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637762, XrefRangeEnd = 637765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Rect GetTooltipRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.NativeMethodInfoPtr_GetTooltipRect_Internal_Virtual_Rect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x000481DC File Offset: 0x000463DC
		// Note: this type is marked as 'beforefieldinit'.
		static BaseField()
		{
			Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseField`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr);
			BaseField<TValueType>.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "ussClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "labelUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "inputUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_noLabelVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "noLabelVariantUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_labelDraggerVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "labelDraggerVariantUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_mixedValueLabelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "mixedValueLabelUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_alignedFieldUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "alignedFieldUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_inspectorFieldUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "inspectorFieldUssClassName");
			BaseField<TValueType>.NativeFieldInfoPtr_mixedValueString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "mixedValueString");
			BaseField<TValueType>.NativeFieldInfoPtr_serializedPropertyCopyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "serializedPropertyCopyName");
			BaseField<TValueType>.NativeFieldInfoPtr_s_LabelWidthRatioProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "s_LabelWidthRatioProperty");
			BaseField<TValueType>.NativeFieldInfoPtr_s_LabelExtraPaddingProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "s_LabelExtraPaddingProperty");
			BaseField<TValueType>.NativeFieldInfoPtr_s_LabelBaseMinWidthProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "s_LabelBaseMinWidthProperty");
			BaseField<TValueType>.NativeFieldInfoPtr_m_LabelWidthRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_LabelWidthRatio");
			BaseField<TValueType>.NativeFieldInfoPtr_m_LabelExtraPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_LabelExtraPadding");
			BaseField<TValueType>.NativeFieldInfoPtr_m_LabelBaseMinWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_LabelBaseMinWidth");
			BaseField<TValueType>.NativeFieldInfoPtr_m_VisualInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_VisualInput");
			BaseField<TValueType>.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_Value");
			BaseField<TValueType>.NativeFieldInfoPtr_field_Private_Label_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "<labelElement>k__BackingField");
			BaseField<TValueType>.NativeFieldInfoPtr_m_ShowMixedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_ShowMixedValue");
			BaseField<TValueType>.NativeFieldInfoPtr_m_MixedValueLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_MixedValueLabel");
			BaseField<TValueType>.NativeFieldInfoPtr_m_CachedInspectorElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_CachedInspectorElement");
			BaseField<TValueType>.NativeFieldInfoPtr_m_CachedListAndFoldoutDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "m_CachedListAndFoldoutDepth");
			BaseField<TValueType>.NativeMethodInfoPtr_get_visualInput_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665062);
			BaseField<TValueType>.NativeMethodInfoPtr_set_visualInput_Internal_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665063);
			BaseField<TValueType>.NativeMethodInfoPtr_get_rawValue_Protected_get_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665064);
			BaseField<TValueType>.NativeMethodInfoPtr_set_rawValue_Protected_set_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665065);
			BaseField<TValueType>.NativeMethodInfoPtr_get_value_Public_Virtual_New_get_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665066);
			BaseField<TValueType>.NativeMethodInfoPtr_set_value_Public_Virtual_New_set_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665067);
			BaseField<TValueType>.NativeMethodInfoPtr_get_labelElement_Public_get_Label_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665068);
			BaseField<TValueType>.NativeMethodInfoPtr_set_labelElement_Private_set_Void_Label_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665069);
			BaseField<TValueType>.NativeMethodInfoPtr_get_label_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665070);
			BaseField<TValueType>.NativeMethodInfoPtr_set_label_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665071);
			BaseField<TValueType>.NativeMethodInfoPtr_get_showMixedValue_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665072);
			BaseField<TValueType>.NativeMethodInfoPtr_get_mixedValueLabel_Protected_get_Label_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665073);
			BaseField<TValueType>.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665074);
			BaseField<TValueType>.NativeMethodInfoPtr__ctor_Protected_Void_String_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665075);
			BaseField<TValueType>.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665076);
			BaseField<TValueType>.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665077);
			BaseField<TValueType>.NativeMethodInfoPtr_OnInspectorFieldGeometryChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665078);
			BaseField<TValueType>.NativeMethodInfoPtr_AlignLabel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665079);
			BaseField<TValueType>.NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665080);
			BaseField<TValueType>.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_New_Void_TValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665081);
			BaseField<TValueType>.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665082);
			BaseField<TValueType>.NativeMethodInfoPtr_GetTooltipRect_Internal_Virtual_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, 100665083);
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00030CEC File Offset: 0x0002EEEC
		public BaseField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000485CC File Offset: 0x000467CC
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x000485EC File Offset: 0x000467EC
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00048604 File Offset: 0x00046804
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x00048624 File Offset: 0x00046824
		public unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0004863C File Offset: 0x0004683C
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x0004865C File Offset: 0x0004685C
		public unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00048674 File Offset: 0x00046874
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00048694 File Offset: 0x00046894
		public unsafe static string noLabelVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_noLabelVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_noLabelVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x000486AC File Offset: 0x000468AC
		// (set) Token: 0x06000E4C RID: 3660 RVA: 0x000486CC File Offset: 0x000468CC
		public unsafe static string labelDraggerVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_labelDraggerVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_labelDraggerVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x000486E4 File Offset: 0x000468E4
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00048704 File Offset: 0x00046904
		public unsafe static string mixedValueLabelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_mixedValueLabelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_mixedValueLabelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x0004871C File Offset: 0x0004691C
		// (set) Token: 0x06000E50 RID: 3664 RVA: 0x0004873C File Offset: 0x0004693C
		public unsafe static string alignedFieldUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_alignedFieldUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_alignedFieldUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00048754 File Offset: 0x00046954
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x00048774 File Offset: 0x00046974
		public unsafe static string inspectorFieldUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_inspectorFieldUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_inspectorFieldUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0004878C File Offset: 0x0004698C
		// (set) Token: 0x06000E54 RID: 3668 RVA: 0x000487AC File Offset: 0x000469AC
		public unsafe static string mixedValueString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_mixedValueString, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_mixedValueString, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x000487C4 File Offset: 0x000469C4
		// (set) Token: 0x06000E56 RID: 3670 RVA: 0x000487E2 File Offset: 0x000469E2
		public unsafe static PropertyName serializedPropertyCopyName
		{
			get
			{
				PropertyName propertyName;
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_serializedPropertyCopyName, (void*)(&propertyName));
				return propertyName;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_serializedPropertyCopyName, (void*)(&value));
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x000487F4 File Offset: 0x000469F4
		// (set) Token: 0x06000E58 RID: 3672 RVA: 0x00048837 File Offset: 0x00046A37
		public unsafe static CustomStyleProperty<float> s_LabelWidthRatioProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<float>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_s_LabelWidthRatioProperty, intPtr);
				return new CustomStyleProperty<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_s_LabelWidthRatioProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00048854 File Offset: 0x00046A54
		// (set) Token: 0x06000E5A RID: 3674 RVA: 0x00048897 File Offset: 0x00046A97
		public unsafe static CustomStyleProperty<float> s_LabelExtraPaddingProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<float>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_s_LabelExtraPaddingProperty, intPtr);
				return new CustomStyleProperty<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_s_LabelExtraPaddingProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x000488B4 File Offset: 0x00046AB4
		// (set) Token: 0x06000E5C RID: 3676 RVA: 0x000488F7 File Offset: 0x00046AF7
		public unsafe static CustomStyleProperty<float> s_LabelBaseMinWidthProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<float>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(BaseField<TValueType>.NativeFieldInfoPtr_s_LabelBaseMinWidthProperty, intPtr);
				return new CustomStyleProperty<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseField<TValueType>.NativeFieldInfoPtr_s_LabelBaseMinWidthProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00048914 File Offset: 0x00046B14
		// (set) Token: 0x06000E5E RID: 3678 RVA: 0x0004893C File Offset: 0x00046B3C
		public unsafe float m_LabelWidthRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_LabelWidthRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_LabelWidthRatio)) = value;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x00048960 File Offset: 0x00046B60
		// (set) Token: 0x06000E60 RID: 3680 RVA: 0x00048988 File Offset: 0x00046B88
		public unsafe float m_LabelExtraPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_LabelExtraPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_LabelExtraPadding)) = value;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x000489AC File Offset: 0x00046BAC
		// (set) Token: 0x06000E62 RID: 3682 RVA: 0x000489D4 File Offset: 0x00046BD4
		public unsafe float m_LabelBaseMinWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_LabelBaseMinWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_LabelBaseMinWidth)) = value;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x000489F8 File Offset: 0x00046BF8
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x00048A2C File Offset: 0x00046C2C
		public unsafe VisualElement m_VisualInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_VisualInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_VisualInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x00048A54 File Offset: 0x00046C54
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x00048A80 File Offset: 0x00046C80
		public unsafe TValueType m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_Value);
				return IL2CPP.PointerToValueGeneric<TValueType>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_Value);
				Type typeFromHandle = typeof(TValueType);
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

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00048B3C File Offset: 0x00046D3C
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00048B70 File Offset: 0x00046D70
		public unsafe Label field_Private_Label_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_field_Private_Label_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Label>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_field_Private_Label_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00048B98 File Offset: 0x00046D98
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x00048BC0 File Offset: 0x00046DC0
		public unsafe bool m_ShowMixedValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_ShowMixedValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_ShowMixedValue)) = value;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00048BE4 File Offset: 0x00046DE4
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00048C18 File Offset: 0x00046E18
		public unsafe Label m_MixedValueLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_MixedValueLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Label>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_MixedValueLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00048C40 File Offset: 0x00046E40
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00048C74 File Offset: 0x00046E74
		public unsafe VisualElement m_CachedInspectorElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_CachedInspectorElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_CachedInspectorElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00048C9C File Offset: 0x00046E9C
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00048CC4 File Offset: 0x00046EC4
		public unsafe int m_CachedListAndFoldoutDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_CachedListAndFoldoutDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.NativeFieldInfoPtr_m_CachedListAndFoldoutDepth)) = value;
			}
		}

		// Token: 0x04000A43 RID: 2627
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000A44 RID: 2628
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeFieldInfoPtr_noLabelVariantUssClassName;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeFieldInfoPtr_labelDraggerVariantUssClassName;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeFieldInfoPtr_mixedValueLabelUssClassName;

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeFieldInfoPtr_alignedFieldUssClassName;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeFieldInfoPtr_inspectorFieldUssClassName;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeFieldInfoPtr_mixedValueString;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeFieldInfoPtr_serializedPropertyCopyName;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeFieldInfoPtr_s_LabelWidthRatioProperty;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeFieldInfoPtr_s_LabelExtraPaddingProperty;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeFieldInfoPtr_s_LabelBaseMinWidthProperty;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeFieldInfoPtr_m_LabelWidthRatio;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeFieldInfoPtr_m_LabelExtraPadding;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeFieldInfoPtr_m_LabelBaseMinWidth;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualInput;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Label_0;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeFieldInfoPtr_m_ShowMixedValue;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeFieldInfoPtr_m_MixedValueLabel;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedInspectorElement;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedListAndFoldoutDepth;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeMethodInfoPtr_get_visualInput_Internal_get_VisualElement_0;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeMethodInfoPtr_set_visualInput_Internal_set_Void_VisualElement_0;

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeMethodInfoPtr_get_rawValue_Protected_get_TValueType_0;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeMethodInfoPtr_set_rawValue_Protected_set_Void_TValueType_0;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_New_get_TValueType_0;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_New_set_Void_TValueType_0;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeMethodInfoPtr_get_labelElement_Public_get_Label_0;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeMethodInfoPtr_set_labelElement_Private_set_Void_Label_0;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeMethodInfoPtr_get_label_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeMethodInfoPtr_set_label_Public_set_Void_String_0;

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeMethodInfoPtr_get_showMixedValue_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeMethodInfoPtr_get_mixedValueLabel_Protected_get_Label_0;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_String_VisualElement_0;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeMethodInfoPtr_OnInspectorFieldGeometryChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeMethodInfoPtr_AlignLabel_Private_Void_0;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMixedValueContent_Protected_Virtual_New_Void_0;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_New_Void_TValueType_0;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeMethodInfoPtr_GetTooltipRect_Internal_Virtual_Rect_0;

		// Token: 0x0200011E RID: 286
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x06000E72 RID: 3698 RVA: 0x00048CE8 File Offset: 0x00046EE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637178, XrefRangeEnd = 637189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E73 RID: 3699 RVA: 0x00048D34 File Offset: 0x00046F34
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 637195, RefRangeEnd = 637197, XrefRangeStart = 637189, XrefRangeEnd = 637195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E74 RID: 3700 RVA: 0x00048DD0 File Offset: 0x00046FD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637197, XrefRangeEnd = 637215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static List<string> ParseChoiceList(string choicesFromBag)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(choicesFromBag);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr_ParseChoiceList_Internal_Static_List_1_String_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
				}
			}

			// Token: 0x06000E75 RID: 3701 RVA: 0x00048E30 File Offset: 0x00047030
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseField<TValueType>>.NativeClassPtr, "UxmlTraits"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValueType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr);
				BaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr, "m_Label");
				BaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr, 100665085);
				BaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr, 100665086);
				BaseField<TValueType>.UxmlTraits.NativeMethodInfoPtr_ParseChoiceList_Internal_Static_List_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseField<TValueType>.UxmlTraits>.NativeClassPtr, 100665087);
			}

			// Token: 0x06000E76 RID: 3702 RVA: 0x000310C3 File Offset: 0x0002F2C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700042A RID: 1066
			// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00048EE8 File Offset: 0x000470E8
			// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00048F1C File Offset: 0x0004711C
			public unsafe UxmlStringAttributeDescription m_Label
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Label);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseField<TValueType>.UxmlTraits.NativeFieldInfoPtr_m_Label), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A70 RID: 2672
			private static readonly IntPtr NativeFieldInfoPtr_m_Label;

			// Token: 0x04000A71 RID: 2673
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000A72 RID: 2674
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000A73 RID: 2675
			private static readonly IntPtr NativeMethodInfoPtr_ParseChoiceList_Internal_Static_List_1_String_String_0;
		}
	}
}
