using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200002B RID: 43
	public class VFXInputTouchBinder : VFXBinderBase
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000D530 File Offset: 0x0000B730
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000D57C File Offset: 0x0000B77C
		public unsafe string TouchEnabledProperty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_get_TouchEnabledProperty_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_set_TouchEnabledProperty_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000D624 File Offset: 0x0000B824
		public unsafe string Parameter
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 591646, RefRangeEnd = 591651, XrefRangeStart = 591646, XrefRangeEnd = 591651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_get_Parameter_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_set_Parameter_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000D680 File Offset: 0x0000B880
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		public unsafe string VelocityParameter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_get_VelocityParameter_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_set_VelocityParameter_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000D728 File Offset: 0x0000B928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138905, XrefRangeEnd = 1138916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputTouchBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000D79C File Offset: 0x0000B99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138916, XrefRangeEnd = 1138944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputTouchBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000D800 File Offset: 0x0000BA00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTouchCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_GetTouchCount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000D850 File Offset: 0x0000BA50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138944, XrefRangeEnd = 1138946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTouchPosition(int touchIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref touchIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr_GetTouchPosition_Private_Vector2_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000D8B4 File Offset: 0x0000BAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138946, XrefRangeEnd = 1138960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXInputTouchBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000D90C File Offset: 0x0000BB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138960, XrefRangeEnd = 1138973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXInputTouchBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXInputTouchBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000D958 File Offset: 0x0000BB58
		// Note: this type is marked as 'beforefieldinit'.
		static VFXInputTouchBinder()
		{
			Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXInputTouchBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr);
			VFXInputTouchBinder.NativeFieldInfoPtr_m_TouchEnabledProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "m_TouchEnabledProperty");
			VFXInputTouchBinder.NativeFieldInfoPtr_m_Parameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "m_Parameter");
			VFXInputTouchBinder.NativeFieldInfoPtr_m_VelocityParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "m_VelocityParameter");
			VFXInputTouchBinder.NativeFieldInfoPtr_TouchIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "TouchIndex");
			VFXInputTouchBinder.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "Target");
			VFXInputTouchBinder.NativeFieldInfoPtr_Distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "Distance");
			VFXInputTouchBinder.NativeFieldInfoPtr_SetVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "SetVelocity");
			VFXInputTouchBinder.NativeFieldInfoPtr_m_PreviousPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "m_PreviousPosition");
			VFXInputTouchBinder.NativeFieldInfoPtr_m_PreviousTouch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, "m_PreviousTouch");
			VFXInputTouchBinder.NativeMethodInfoPtr_get_TouchEnabledProperty_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663504);
			VFXInputTouchBinder.NativeMethodInfoPtr_set_TouchEnabledProperty_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663505);
			VFXInputTouchBinder.NativeMethodInfoPtr_get_Parameter_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663506);
			VFXInputTouchBinder.NativeMethodInfoPtr_set_Parameter_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663507);
			VFXInputTouchBinder.NativeMethodInfoPtr_get_VelocityParameter_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663508);
			VFXInputTouchBinder.NativeMethodInfoPtr_set_VelocityParameter_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663509);
			VFXInputTouchBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663510);
			VFXInputTouchBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663511);
			VFXInputTouchBinder.NativeMethodInfoPtr_GetTouchCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663512);
			VFXInputTouchBinder.NativeMethodInfoPtr_GetTouchPosition_Private_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663513);
			VFXInputTouchBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663514);
			VFXInputTouchBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXInputTouchBinder>.NativeClassPtr, 100663515);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXInputTouchBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000DB2C File Offset: 0x0000BD2C
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000DB60 File Offset: 0x0000BD60
		public unsafe ExposedProperty m_TouchEnabledProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_TouchEnabledProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_TouchEnabledProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000DB88 File Offset: 0x0000BD88
		// (set) Token: 0x060002EC RID: 748 RVA: 0x0000DBBC File Offset: 0x0000BDBC
		public unsafe ExposedProperty m_Parameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_Parameter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_Parameter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000DC18 File Offset: 0x0000BE18
		public unsafe ExposedProperty m_VelocityParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_VelocityParameter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_VelocityParameter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000DC40 File Offset: 0x0000BE40
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000DC68 File Offset: 0x0000BE68
		public unsafe int TouchIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_TouchIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_TouchIndex)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000DC8C File Offset: 0x0000BE8C
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		public unsafe Camera Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000DCE8 File Offset: 0x0000BEE8
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000DD10 File Offset: 0x0000BF10
		public unsafe float Distance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_Distance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_Distance)) = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000DD34 File Offset: 0x0000BF34
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		public unsafe bool SetVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_SetVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_SetVelocity)) = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000DD80 File Offset: 0x0000BF80
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
		public unsafe Vector3 m_PreviousPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_PreviousPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_PreviousPosition)) = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000DDCC File Offset: 0x0000BFCC
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000DDF4 File Offset: 0x0000BFF4
		public unsafe bool m_PreviousTouch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_PreviousTouch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXInputTouchBinder.NativeFieldInfoPtr_m_PreviousTouch)) = value;
			}
		}

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeFieldInfoPtr_m_TouchEnabledProperty;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeFieldInfoPtr_m_Parameter;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeFieldInfoPtr_m_VelocityParameter;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeFieldInfoPtr_TouchIndex;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeFieldInfoPtr_Distance;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeFieldInfoPtr_SetVelocity;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPosition;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousTouch;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_get_TouchEnabledProperty_Public_get_String_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_set_TouchEnabledProperty_Public_set_Void_String_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_get_Parameter_Public_get_String_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_set_Parameter_Public_set_Void_String_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_get_VelocityParameter_Public_get_String_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_set_VelocityParameter_Public_set_Void_String_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_GetTouchCount_Private_Int32_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_GetTouchPosition_Private_Vector2_Int32_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
