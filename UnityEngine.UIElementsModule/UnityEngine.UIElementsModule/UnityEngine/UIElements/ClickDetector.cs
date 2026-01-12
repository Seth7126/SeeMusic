using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000010 RID: 16
	public class ClickDetector : Object
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00005904 File Offset: 0x00003B04
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00005948 File Offset: 0x00003B48
		public unsafe static int s_DoubleClickTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621036, XrefRangeEnd = 621040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_get_s_DoubleClickTime_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621040, XrefRangeEnd = 621044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_set_s_DoubleClickTime_Internal_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005990 File Offset: 0x00003B90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621081, RefRangeEnd = 621082, XrefRangeStart = 621044, XrefRangeEnd = 621081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClickDetector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000059DC File Offset: 0x00003BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621082, XrefRangeEnd = 621107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartClickTracking(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_StartClickTracking_Private_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005A38 File Offset: 0x00003C38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621150, RefRangeEnd = 621151, XrefRangeStart = 621107, XrefRangeEnd = 621150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendClickEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_SendClickEvent_Private_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005A94 File Offset: 0x00003C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621151, XrefRangeEnd = 621160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelClickTracking(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_CancelClickTracking_Private_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621193, RefRangeEnd = 621194, XrefRangeStart = 621160, XrefRangeEnd = 621193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_ProcessEvent_Public_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005B4C File Offset: 0x00003D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621194, XrefRangeEnd = 621201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsPointer(VisualElement element, Vector2 position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_ContainsPointer_Private_Static_Boolean_VisualElement_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005BB8 File Offset: 0x00003DB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621219, RefRangeEnd = 621220, XrefRangeStart = 621201, XrefRangeEnd = 621219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup(List<VisualElement> elements)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.NativeMethodInfoPtr_Cleanup_Internal_Void_List_1_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005C14 File Offset: 0x00003E14
		// Note: this type is marked as 'beforefieldinit'.
		static ClickDetector()
		{
			Il2CppClassPointerStore<ClickDetector>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ClickDetector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr);
			ClickDetector.NativeFieldInfoPtr_m_ClickStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, "m_ClickStatus");
			ClickDetector.NativeFieldInfoPtr_field_Private_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, "<s_DoubleClickTime>k__BackingField");
			ClickDetector.NativeMethodInfoPtr_get_s_DoubleClickTime_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663386);
			ClickDetector.NativeMethodInfoPtr_set_s_DoubleClickTime_Internal_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663387);
			ClickDetector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663388);
			ClickDetector.NativeMethodInfoPtr_StartClickTracking_Private_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663389);
			ClickDetector.NativeMethodInfoPtr_SendClickEvent_Private_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663390);
			ClickDetector.NativeMethodInfoPtr_CancelClickTracking_Private_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663391);
			ClickDetector.NativeMethodInfoPtr_ProcessEvent_Public_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663392);
			ClickDetector.NativeMethodInfoPtr_ContainsPointer_Private_Static_Boolean_VisualElement_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663393);
			ClickDetector.NativeMethodInfoPtr_Cleanup_Internal_Void_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, 100663394);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000022B4 File Offset: 0x000004B4
		public ClickDetector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005D20 File Offset: 0x00003F20
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00005D54 File Offset: 0x00003F54
		public unsafe List<ClickDetector.ButtonClickStatus> m_ClickStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.NativeFieldInfoPtr_m_ClickStatus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ClickDetector.ButtonClickStatus>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.NativeFieldInfoPtr_m_ClickStatus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005D7C File Offset: 0x00003F7C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005D9A File Offset: 0x00003F9A
		public unsafe static int field_Private_Static_Int32_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ClickDetector.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ClickDetector.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&value));
			}
		}

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_m_ClickStatus;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_get_s_DoubleClickTime_Internal_Static_get_Int32_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_set_s_DoubleClickTime_Internal_Static_set_Void_Int32_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_StartClickTracking_Private_Void_EventBase_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_SendClickEvent_Private_Void_EventBase_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_CancelClickTracking_Private_Void_EventBase_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Public_Void_EventBase_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_ContainsPointer_Private_Static_Boolean_VisualElement_Vector2_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_List_1_VisualElement_0;

		// Token: 0x02000011 RID: 17
		public class ButtonClickStatus : Object
		{
			// Token: 0x060000CD RID: 205 RVA: 0x00005DAC File Offset: 0x00003FAC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 621033, RefRangeEnd = 621036, XrefRangeStart = 621030, XrefRangeEnd = 621033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.ButtonClickStatus.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CE RID: 206 RVA: 0x00005DF0 File Offset: 0x00003FF0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ButtonClickStatus()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickDetector.ButtonClickStatus.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CF RID: 207 RVA: 0x00005E3C File Offset: 0x0000403C
			// Note: this type is marked as 'beforefieldinit'.
			static ButtonClickStatus()
			{
				Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ClickDetector>.NativeClassPtr, "ButtonClickStatus");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr);
				ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr, "m_Target");
				ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_PointerDownPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr, "m_PointerDownPosition");
				ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_LastPointerDownTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr, "m_LastPointerDownTime");
				ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_ClickCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr, "m_ClickCount");
				ClickDetector.ButtonClickStatus.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr, 100663396);
				ClickDetector.ButtonClickStatus.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickDetector.ButtonClickStatus>.NativeClassPtr, 100663397);
			}

			// Token: 0x060000D0 RID: 208 RVA: 0x000022B4 File Offset: 0x000004B4
			public ButtonClickStatus(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005EE0 File Offset: 0x000040E0
			// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005F14 File Offset: 0x00004114
			public unsafe VisualElement m_Target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_Target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005F3C File Offset: 0x0000413C
			// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005F64 File Offset: 0x00004164
			public unsafe Vector3 m_PointerDownPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_PointerDownPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_PointerDownPosition)) = value;
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005F88 File Offset: 0x00004188
			// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005FB0 File Offset: 0x000041B0
			public unsafe long m_LastPointerDownTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_LastPointerDownTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_LastPointerDownTime)) = value;
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005FD4 File Offset: 0x000041D4
			// (set) Token: 0x060000D8 RID: 216 RVA: 0x00005FFC File Offset: 0x000041FC
			public unsafe int m_ClickCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_ClickCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClickDetector.ButtonClickStatus.NativeFieldInfoPtr_m_ClickCount)) = value;
				}
			}

			// Token: 0x04000090 RID: 144
			private static readonly IntPtr NativeFieldInfoPtr_m_Target;

			// Token: 0x04000091 RID: 145
			private static readonly IntPtr NativeFieldInfoPtr_m_PointerDownPosition;

			// Token: 0x04000092 RID: 146
			private static readonly IntPtr NativeFieldInfoPtr_m_LastPointerDownTime;

			// Token: 0x04000093 RID: 147
			private static readonly IntPtr NativeFieldInfoPtr_m_ClickCount;

			// Token: 0x04000094 RID: 148
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

			// Token: 0x04000095 RID: 149
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
