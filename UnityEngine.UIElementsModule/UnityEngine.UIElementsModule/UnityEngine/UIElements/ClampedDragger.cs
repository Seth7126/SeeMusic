using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200000D RID: 13
	public class ClampedDragger<T> : Clickable
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00003FD0 File Offset: 0x000021D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620635, XrefRangeEnd = 620639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_dragging(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_add_dragging_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000402C File Offset: 0x0000222C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620639, XrefRangeEnd = 620643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_dragging(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_remove_dragging_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004088 File Offset: 0x00002288
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000040D8 File Offset: 0x000022D8
		public unsafe ClampedDragger<T>.DragDirection dragDirection
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_get_dragDirection_Public_get_DragDirection_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_set_dragDirection_Public_set_Void_DragDirection_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (set) Token: 0x06000077 RID: 119 RVA: 0x0000412C File Offset: 0x0000232C
		public unsafe BaseSlider<T> slider
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_set_slider_Private_set_Void_BaseSlider_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004188 File Offset: 0x00002388
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000041D8 File Offset: 0x000023D8
		public unsafe Vector2 startMousePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_get_startMousePosition_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_set_startMousePosition_Private_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000422C File Offset: 0x0000242C
		public unsafe Vector2 delta
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 620643, RefRangeEnd = 620644, XrefRangeStart = 620643, XrefRangeEnd = 620643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr_get_delta_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000427C File Offset: 0x0000247C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 620649, RefRangeEnd = 620650, XrefRangeStart = 620644, XrefRangeEnd = 620649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClampedDragger(BaseSlider<T> slider, Action clickHandler, Action dragHandler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clickHandler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dragHandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClampedDragger<T>.NativeMethodInfoPtr__ctor_Public_Void_BaseSlider_1_T_Action_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004310 File Offset: 0x00002510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620650, XrefRangeEnd = 620666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref localPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClampedDragger<T>.NativeMethodInfoPtr_ProcessDownEvent_Protected_Virtual_Void_EventBase_Vector2_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000439C File Offset: 0x0000259C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620666, XrefRangeEnd = 620680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessMoveEvent(EventBase evt, Vector2 localPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref localPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClampedDragger<T>.NativeMethodInfoPtr_ProcessMoveEvent_Protected_Virtual_Void_EventBase_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004414 File Offset: 0x00002614
		// Note: this type is marked as 'beforefieldinit'.
		static ClampedDragger()
		{
			Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ClampedDragger`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr);
			ClampedDragger<T>.NativeFieldInfoPtr_dragging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, "dragging");
			ClampedDragger<T>.NativeFieldInfoPtr_field_Private_DragDirection_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, "<dragDirection>k__BackingField");
			ClampedDragger<T>.NativeFieldInfoPtr_field_Private_BaseSlider_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, "<slider>k__BackingField");
			ClampedDragger<T>.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, "<startMousePosition>k__BackingField");
			ClampedDragger<T>.NativeMethodInfoPtr_add_dragging_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663344);
			ClampedDragger<T>.NativeMethodInfoPtr_remove_dragging_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663345);
			ClampedDragger<T>.NativeMethodInfoPtr_get_dragDirection_Public_get_DragDirection_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663346);
			ClampedDragger<T>.NativeMethodInfoPtr_set_dragDirection_Public_set_Void_DragDirection_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663347);
			ClampedDragger<T>.NativeMethodInfoPtr_set_slider_Private_set_Void_BaseSlider_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663348);
			ClampedDragger<T>.NativeMethodInfoPtr_get_startMousePosition_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663349);
			ClampedDragger<T>.NativeMethodInfoPtr_set_startMousePosition_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663350);
			ClampedDragger<T>.NativeMethodInfoPtr_get_delta_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663351);
			ClampedDragger<T>.NativeMethodInfoPtr__ctor_Public_Void_BaseSlider_1_T_Action_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663352);
			ClampedDragger<T>.NativeMethodInfoPtr_ProcessDownEvent_Protected_Virtual_Void_EventBase_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663353);
			ClampedDragger<T>.NativeMethodInfoPtr_ProcessMoveEvent_Protected_Virtual_Void_EventBase_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClampedDragger<T>>.NativeClassPtr, 100663354);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000045AB File Offset: 0x000027AB
		public ClampedDragger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000045B4 File Offset: 0x000027B4
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000045E8 File Offset: 0x000027E8
		public unsafe Action dragging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_dragging);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_dragging), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004610 File Offset: 0x00002810
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004638 File Offset: 0x00002838
		public unsafe ClampedDragger<T>.DragDirection field_Private_DragDirection_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_field_Private_DragDirection_T_0);
				return *intPtr;
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_field_Private_DragDirection_T_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ClampedDragger<T>.DragDirection>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000466C File Offset: 0x0000286C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000046A0 File Offset: 0x000028A0
		public unsafe BaseSlider<T> field_Private_BaseSlider_1_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_field_Private_BaseSlider_1_T_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseSlider<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_field_Private_BaseSlider_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000046C8 File Offset: 0x000028C8
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000046F0 File Offset: 0x000028F0
		public new unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClampedDragger<T>.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeFieldInfoPtr_dragging;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DragDirection_T_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BaseSlider_1_T_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_add_dragging_Public_add_Void_Action_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_remove_dragging_Public_rem_Void_Action_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_get_dragDirection_Public_get_DragDirection_T_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_set_dragDirection_Public_set_Void_DragDirection_T_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_set_slider_Private_set_Void_BaseSlider_1_T_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_get_startMousePosition_Public_get_Vector2_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_set_startMousePosition_Private_set_Void_Vector2_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_get_delta_Public_get_Vector2_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseSlider_1_T_Action_Action_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDownEvent_Protected_Virtual_Void_EventBase_Vector2_Int32_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMoveEvent_Protected_Virtual_Void_EventBase_Vector2_0;

		// Token: 0x0200000E RID: 14
		[Flags]
		public enum DragDirection
		{
			// Token: 0x04000059 RID: 89
			None = 0,
			// Token: 0x0400005A RID: 90
			LowToHigh = 1,
			// Token: 0x0400005B RID: 91
			HighToLow = 2,
			// Token: 0x0400005C RID: 92
			Free = 4
		}
	}
}
