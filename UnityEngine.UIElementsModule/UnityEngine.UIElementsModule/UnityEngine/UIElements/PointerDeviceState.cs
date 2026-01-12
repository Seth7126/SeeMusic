using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000217 RID: 535
	public static class PointerDeviceState : Object
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x00081528 File Offset: 0x0007F728
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 651176, RefRangeEnd = 651179, XrefRangeStart = 651154, XrefRangeEnd = 651176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemovePanelData(IPanel panel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_RemovePanelData_Internal_Static_Void_IPanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x00081574 File Offset: 0x0007F774
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 651184, RefRangeEnd = 651188, XrefRangeStart = 651179, XrefRangeEnd = 651184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SavePointerPosition(int pointerId, Vector2 position, IPanel panel, ContextType contextType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_SavePointerPosition_Public_Static_Void_Int32_Vector2_IPanel_ContextType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000815F8 File Offset: 0x0007F7F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 651197, RefRangeEnd = 651200, XrefRangeStart = 651188, XrefRangeEnd = 651197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PressButton(int pointerId, int buttonId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buttonId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_PressButton_Public_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x00081650 File Offset: 0x0007F850
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 651209, RefRangeEnd = 651212, XrefRangeStart = 651200, XrefRangeEnd = 651209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseButton(int pointerId, int buttonId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buttonId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_ReleaseButton_Public_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000816A8 File Offset: 0x0007F8A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 651212, XrefRangeEnd = 651216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseAllButtons(int pointerId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_ReleaseAllButtons_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x000816F0 File Offset: 0x0007F8F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651220, RefRangeEnd = 651222, XrefRangeStart = 651216, XrefRangeEnd = 651220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetPointerPosition(int pointerId, ContextType contextType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_GetPointerPosition_Public_Static_Vector2_Int32_ContextType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x00081758 File Offset: 0x0007F958
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 651226, RefRangeEnd = 651229, XrefRangeStart = 651222, XrefRangeEnd = 651226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPanel GetPanel(int pointerId, ContextType contextType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_GetPanel_Public_Static_IPanel_Int32_ContextType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x000817C4 File Offset: 0x0007F9C4
		[CallerCount(0)]
		public unsafe static bool HasFlagFast(PointerDeviceState.LocationFlag flagSet, PointerDeviceState.LocationFlag flag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flagSet;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_HasFlagFast_Private_Static_Boolean_LocationFlag_LocationFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x0008182C File Offset: 0x0007FA2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651233, RefRangeEnd = 651235, XrefRangeStart = 651229, XrefRangeEnd = 651233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasLocationFlag(int pointerId, ContextType contextType, PointerDeviceState.LocationFlag flag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_HasLocationFlag_Public_Static_Boolean_Int32_ContextType_LocationFlag_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000818A8 File Offset: 0x0007FAA8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 651239, RefRangeEnd = 651246, XrefRangeStart = 651235, XrefRangeEnd = 651239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPressedButtons(int pointerId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_GetPressedButtons_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000818FC File Offset: 0x0007FAFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651250, RefRangeEnd = 651252, XrefRangeStart = 651246, XrefRangeEnd = 651250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasAdditionalPressedButtons(int pointerId, int exceptButtonId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptButtonId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_HasAdditionalPressedButtons_Internal_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x00081964 File Offset: 0x0007FB64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651287, RefRangeEnd = 651289, XrefRangeStart = 651252, XrefRangeEnd = 651287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPlayerPanelWithSoftPointerCapture(int pointerId, IPanel panel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_SetPlayerPanelWithSoftPointerCapture_Internal_Static_Void_Int32_IPanel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000819C4 File Offset: 0x0007FBC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651293, RefRangeEnd = 651295, XrefRangeStart = 651289, XrefRangeEnd = 651293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IPanel GetPlayerPanelWithSoftPointerCapture(int pointerId)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.NativeMethodInfoPtr_GetPlayerPanelWithSoftPointerCapture_Internal_Static_IPanel_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
			}
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x00081A20 File Offset: 0x0007FC20
		// Note: this type is marked as 'beforefieldinit'.
		static PointerDeviceState()
		{
			Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerDeviceState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr);
			PointerDeviceState.NativeFieldInfoPtr_s_PlayerPointerLocations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, "s_PlayerPointerLocations");
			PointerDeviceState.NativeFieldInfoPtr_s_PressedButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, "s_PressedButtons");
			PointerDeviceState.NativeFieldInfoPtr_s_PlayerPanelWithSoftPointerCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, "s_PlayerPanelWithSoftPointerCapture");
			PointerDeviceState.NativeMethodInfoPtr_RemovePanelData_Internal_Static_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666460);
			PointerDeviceState.NativeMethodInfoPtr_SavePointerPosition_Public_Static_Void_Int32_Vector2_IPanel_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666461);
			PointerDeviceState.NativeMethodInfoPtr_PressButton_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666462);
			PointerDeviceState.NativeMethodInfoPtr_ReleaseButton_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666463);
			PointerDeviceState.NativeMethodInfoPtr_ReleaseAllButtons_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666464);
			PointerDeviceState.NativeMethodInfoPtr_GetPointerPosition_Public_Static_Vector2_Int32_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666465);
			PointerDeviceState.NativeMethodInfoPtr_GetPanel_Public_Static_IPanel_Int32_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666466);
			PointerDeviceState.NativeMethodInfoPtr_HasFlagFast_Private_Static_Boolean_LocationFlag_LocationFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666467);
			PointerDeviceState.NativeMethodInfoPtr_HasLocationFlag_Public_Static_Boolean_Int32_ContextType_LocationFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666468);
			PointerDeviceState.NativeMethodInfoPtr_GetPressedButtons_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666469);
			PointerDeviceState.NativeMethodInfoPtr_HasAdditionalPressedButtons_Internal_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666470);
			PointerDeviceState.NativeMethodInfoPtr_SetPlayerPanelWithSoftPointerCapture_Internal_Static_Void_Int32_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666471);
			PointerDeviceState.NativeMethodInfoPtr_GetPlayerPanelWithSoftPointerCapture_Internal_Static_IPanel_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, 100666472);
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000022B4 File Offset: 0x000004B4
		public PointerDeviceState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x00081B90 File Offset: 0x0007FD90
		// (set) Token: 0x06001B3F RID: 6975 RVA: 0x00081BBB File Offset: 0x0007FDBB
		public unsafe static Il2CppReferenceArray<PointerDeviceState.PointerLocation> s_PlayerPointerLocations
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerDeviceState.NativeFieldInfoPtr_s_PlayerPointerLocations, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PointerDeviceState.PointerLocation>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerDeviceState.NativeFieldInfoPtr_s_PlayerPointerLocations, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x00081BD0 File Offset: 0x0007FDD0
		// (set) Token: 0x06001B41 RID: 6977 RVA: 0x00081BFB File Offset: 0x0007FDFB
		public unsafe static Il2CppStructArray<int> s_PressedButtons
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerDeviceState.NativeFieldInfoPtr_s_PressedButtons, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerDeviceState.NativeFieldInfoPtr_s_PressedButtons, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x00081C10 File Offset: 0x0007FE10
		// (set) Token: 0x06001B43 RID: 6979 RVA: 0x00081C3B File Offset: 0x0007FE3B
		public unsafe static Il2CppReferenceArray<IPanel> s_PlayerPanelWithSoftPointerCapture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PointerDeviceState.NativeFieldInfoPtr_s_PlayerPanelWithSoftPointerCapture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPanel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerDeviceState.NativeFieldInfoPtr_s_PlayerPanelWithSoftPointerCapture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x00081C50 File Offset: 0x0007FE50
		public static void Reset()
		{
			for (int i = 0; i < PointerId.maxPointers; i++)
			{
				PointerDeviceState.s_PlayerPointerLocations[i].SetLocation(Vector2.zero, null);
				PointerDeviceState.s_PressedButtons[i] = 0;
				PointerDeviceState.s_PlayerPanelWithSoftPointerCapture[i] = null;
			}
		}

		// Token: 0x040012BB RID: 4795
		private static readonly IntPtr NativeFieldInfoPtr_s_PlayerPointerLocations;

		// Token: 0x040012BC RID: 4796
		private static readonly IntPtr NativeFieldInfoPtr_s_PressedButtons;

		// Token: 0x040012BD RID: 4797
		private static readonly IntPtr NativeFieldInfoPtr_s_PlayerPanelWithSoftPointerCapture;

		// Token: 0x040012BE RID: 4798
		private static readonly IntPtr NativeMethodInfoPtr_RemovePanelData_Internal_Static_Void_IPanel_0;

		// Token: 0x040012BF RID: 4799
		private static readonly IntPtr NativeMethodInfoPtr_SavePointerPosition_Public_Static_Void_Int32_Vector2_IPanel_ContextType_0;

		// Token: 0x040012C0 RID: 4800
		private static readonly IntPtr NativeMethodInfoPtr_PressButton_Public_Static_Void_Int32_Int32_0;

		// Token: 0x040012C1 RID: 4801
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseButton_Public_Static_Void_Int32_Int32_0;

		// Token: 0x040012C2 RID: 4802
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseAllButtons_Public_Static_Void_Int32_0;

		// Token: 0x040012C3 RID: 4803
		private static readonly IntPtr NativeMethodInfoPtr_GetPointerPosition_Public_Static_Vector2_Int32_ContextType_0;

		// Token: 0x040012C4 RID: 4804
		private static readonly IntPtr NativeMethodInfoPtr_GetPanel_Public_Static_IPanel_Int32_ContextType_0;

		// Token: 0x040012C5 RID: 4805
		private static readonly IntPtr NativeMethodInfoPtr_HasFlagFast_Private_Static_Boolean_LocationFlag_LocationFlag_0;

		// Token: 0x040012C6 RID: 4806
		private static readonly IntPtr NativeMethodInfoPtr_HasLocationFlag_Public_Static_Boolean_Int32_ContextType_LocationFlag_0;

		// Token: 0x040012C7 RID: 4807
		private static readonly IntPtr NativeMethodInfoPtr_GetPressedButtons_Public_Static_Int32_Int32_0;

		// Token: 0x040012C8 RID: 4808
		private static readonly IntPtr NativeMethodInfoPtr_HasAdditionalPressedButtons_Internal_Static_Boolean_Int32_Int32_0;

		// Token: 0x040012C9 RID: 4809
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayerPanelWithSoftPointerCapture_Internal_Static_Void_Int32_IPanel_0;

		// Token: 0x040012CA RID: 4810
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayerPanelWithSoftPointerCapture_Internal_Static_IPanel_Int32_0;

		// Token: 0x02000218 RID: 536
		[Flags]
		public enum LocationFlag
		{
			// Token: 0x040012CC RID: 4812
			None = 0,
			// Token: 0x040012CD RID: 4813
			OutsidePanel = 1
		}

		// Token: 0x02000219 RID: 537
		public sealed class PointerLocation : ValueType
		{
			// Token: 0x17000826 RID: 2086
			// (get) Token: 0x06001B45 RID: 6981 RVA: 0x00081C9C File Offset: 0x0007FE9C
			// (set) Token: 0x06001B46 RID: 6982 RVA: 0x00081CF4 File Offset: 0x0007FEF4
			public unsafe Vector2 Position
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_get_Position_Internal_get_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_set_Position_Private_set_Void_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000827 RID: 2087
			// (get) Token: 0x06001B47 RID: 6983 RVA: 0x00081D50 File Offset: 0x0007FF50
			// (set) Token: 0x06001B48 RID: 6984 RVA: 0x00081DAC File Offset: 0x0007FFAC
			public unsafe IPanel Panel
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_get_Panel_Internal_get_IPanel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_set_Panel_Private_set_Void_IPanel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000828 RID: 2088
			// (get) Token: 0x06001B49 RID: 6985 RVA: 0x00081E0C File Offset: 0x0008000C
			// (set) Token: 0x06001B4A RID: 6986 RVA: 0x00081E64 File Offset: 0x00080064
			public unsafe PointerDeviceState.LocationFlag Flags
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_get_Flags_Internal_get_LocationFlag_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_set_Flags_Private_set_Void_LocationFlag_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06001B4B RID: 6987 RVA: 0x00081EC0 File Offset: 0x000800C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 651153, RefRangeEnd = 651154, XrefRangeStart = 651147, XrefRangeEnd = 651153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetLocation(Vector2 position, IPanel panel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref position;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDeviceState.PointerLocation.NativeMethodInfoPtr_SetLocation_Internal_Void_Vector2_IPanel_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B4C RID: 6988 RVA: 0x00081F34 File Offset: 0x00080134
			// Note: this type is marked as 'beforefieldinit'.
			static PointerLocation()
			{
				Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PointerDeviceState>.NativeClassPtr, "PointerLocation");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr);
				PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, "<Position>k__BackingField");
				PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_IPanel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, "<Panel>k__BackingField");
				PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_LocationFlag_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, "<Flags>k__BackingField");
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_get_Position_Internal_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666474);
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_set_Position_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666475);
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_get_Panel_Internal_get_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666476);
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_set_Panel_Private_set_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666477);
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_get_Flags_Internal_get_LocationFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666478);
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_set_Flags_Private_set_Void_LocationFlag_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666479);
				PointerDeviceState.PointerLocation.NativeMethodInfoPtr_SetLocation_Internal_Void_Vector2_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr, 100666480);
			}

			// Token: 0x06001B4D RID: 6989 RVA: 0x0000679C File Offset: 0x0000499C
			public PointerLocation(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001B4E RID: 6990 RVA: 0x00082027 File Offset: 0x00080227
			public PointerLocation()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerDeviceState.PointerLocation>.NativeClassPtr))
			{
			}

			// Token: 0x17000823 RID: 2083
			// (get) Token: 0x06001B4F RID: 6991 RVA: 0x0008203C File Offset: 0x0008023C
			// (set) Token: 0x06001B50 RID: 6992 RVA: 0x00082064 File Offset: 0x00080264
			public unsafe Vector2 field_Private_Vector2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_Vector2_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
				}
			}

			// Token: 0x17000824 RID: 2084
			// (get) Token: 0x06001B51 RID: 6993 RVA: 0x00082088 File Offset: 0x00080288
			// (set) Token: 0x06001B52 RID: 6994 RVA: 0x000820BC File Offset: 0x000802BC
			public unsafe IPanel field_Private_IPanel_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_IPanel_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_IPanel_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000825 RID: 2085
			// (get) Token: 0x06001B53 RID: 6995 RVA: 0x000820E4 File Offset: 0x000802E4
			// (set) Token: 0x06001B54 RID: 6996 RVA: 0x0008210C File Offset: 0x0008030C
			public unsafe PointerDeviceState.LocationFlag field_Private_LocationFlag_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_LocationFlag_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDeviceState.PointerLocation.NativeFieldInfoPtr_field_Private_LocationFlag_0)) = value;
				}
			}

			// Token: 0x040012CE RID: 4814
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

			// Token: 0x040012CF RID: 4815
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_IPanel_0;

			// Token: 0x040012D0 RID: 4816
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_LocationFlag_0;

			// Token: 0x040012D1 RID: 4817
			private static readonly IntPtr NativeMethodInfoPtr_get_Position_Internal_get_Vector2_0;

			// Token: 0x040012D2 RID: 4818
			private static readonly IntPtr NativeMethodInfoPtr_set_Position_Private_set_Void_Vector2_0;

			// Token: 0x040012D3 RID: 4819
			private static readonly IntPtr NativeMethodInfoPtr_get_Panel_Internal_get_IPanel_0;

			// Token: 0x040012D4 RID: 4820
			private static readonly IntPtr NativeMethodInfoPtr_set_Panel_Private_set_Void_IPanel_0;

			// Token: 0x040012D5 RID: 4821
			private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Internal_get_LocationFlag_0;

			// Token: 0x040012D6 RID: 4822
			private static readonly IntPtr NativeMethodInfoPtr_set_Flags_Private_set_Void_LocationFlag_0;

			// Token: 0x040012D7 RID: 4823
			private static readonly IntPtr NativeMethodInfoPtr_SetLocation_Internal_Void_Vector2_IPanel_0;
		}
	}
}
