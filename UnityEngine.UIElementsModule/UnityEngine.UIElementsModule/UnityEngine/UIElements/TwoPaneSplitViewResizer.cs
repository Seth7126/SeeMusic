using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A0 RID: 416
	public class TwoPaneSplitViewResizer : PointerManipulator
	{
		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x0006B6EC File Offset: 0x000698EC
		public unsafe VisualElement fixedPane
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_fixedPane_Private_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x0006B744 File Offset: 0x00069944
		public unsafe VisualElement flexedPane
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_flexedPane_Private_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x0006B79C File Offset: 0x0006999C
		public unsafe float fixedPaneMinDimension
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 646596, RefRangeEnd = 646598, XrefRangeStart = 646589, XrefRangeEnd = 646596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_fixedPaneMinDimension_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x0006B7EC File Offset: 0x000699EC
		public unsafe float flexedPaneMinDimension
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646598, XrefRangeEnd = 646605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_flexedPaneMinDimension_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x0006B83C File Offset: 0x00069A3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646610, RefRangeEnd = 646611, XrefRangeStart = 646605, XrefRangeEnd = 646610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TwoPaneSplitViewResizer(TwoPaneSplitView splitView, int dir, TwoPaneSplitViewOrientation orientation)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(splitView);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dir;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orientation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr__ctor_Public_Void_TwoPaneSplitView_Int32_TwoPaneSplitViewOrientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x0006B8C4 File Offset: 0x00069AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646611, XrefRangeEnd = 646642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RegisterCallbacksOnTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TwoPaneSplitViewResizer.NativeMethodInfoPtr_RegisterCallbacksOnTarget_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x0006B914 File Offset: 0x00069B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646642, XrefRangeEnd = 646673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UnregisterCallbacksFromTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TwoPaneSplitViewResizer.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x0006B964 File Offset: 0x00069B64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646726, RefRangeEnd = 646727, XrefRangeStart = 646673, XrefRangeEnd = 646726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDelta(float delta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_ApplyDelta_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0006B9B8 File Offset: 0x00069BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646727, XrefRangeEnd = 646733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerDown(PointerDownEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_OnPointerDown_Protected_Void_PointerDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x0006BA14 File Offset: 0x00069C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646733, XrefRangeEnd = 646739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerMove(PointerMoveEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_OnPointerMove_Protected_Void_PointerMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0006BA70 File Offset: 0x00069C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646739, XrefRangeEnd = 646746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerUp(PointerUpEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitViewResizer.NativeMethodInfoPtr_OnPointerUp_Protected_Void_PointerUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0006BACC File Offset: 0x00069CCC
		// Note: this type is marked as 'beforefieldinit'.
		static TwoPaneSplitViewResizer()
		{
			Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TwoPaneSplitViewResizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr);
			TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, "m_Start");
			TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, "m_Active");
			TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_SplitView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, "m_SplitView");
			TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, "m_Direction");
			TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, "m_Orientation");
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_fixedPane_Private_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665869);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_flexedPane_Private_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665870);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_fixedPaneMinDimension_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665871);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_get_flexedPaneMinDimension_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665872);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr__ctor_Public_Void_TwoPaneSplitView_Int32_TwoPaneSplitViewOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665873);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_RegisterCallbacksOnTarget_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665874);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665875);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_ApplyDelta_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665876);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_OnPointerDown_Protected_Void_PointerDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665877);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_OnPointerMove_Protected_Void_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665878);
			TwoPaneSplitViewResizer.NativeMethodInfoPtr_OnPointerUp_Protected_Void_PointerUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitViewResizer>.NativeClassPtr, 100665879);
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x000055E8 File Offset: 0x000037E8
		public TwoPaneSplitViewResizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060016A7 RID: 5799 RVA: 0x0006BC3C File Offset: 0x00069E3C
		// (set) Token: 0x060016A8 RID: 5800 RVA: 0x0006BC64 File Offset: 0x00069E64
		public unsafe Vector3 m_Start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Start)) = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x0006BC88 File Offset: 0x00069E88
		// (set) Token: 0x060016AA RID: 5802 RVA: 0x0006BCB0 File Offset: 0x00069EB0
		public unsafe bool m_Active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Active)) = value;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060016AB RID: 5803 RVA: 0x0006BCD4 File Offset: 0x00069ED4
		// (set) Token: 0x060016AC RID: 5804 RVA: 0x0006BD08 File Offset: 0x00069F08
		public unsafe TwoPaneSplitView m_SplitView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_SplitView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TwoPaneSplitView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_SplitView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x0006BD30 File Offset: 0x00069F30
		// (set) Token: 0x060016AE RID: 5806 RVA: 0x0006BD58 File Offset: 0x00069F58
		public unsafe int m_Direction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Direction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Direction)) = value;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x0006BD7C File Offset: 0x00069F7C
		// (set) Token: 0x060016B0 RID: 5808 RVA: 0x0006BDA4 File Offset: 0x00069FA4
		public unsafe TwoPaneSplitViewOrientation m_Orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Orientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitViewResizer.NativeFieldInfoPtr_m_Orientation)) = value;
			}
		}

		// Token: 0x04000F87 RID: 3975
		private static readonly IntPtr NativeFieldInfoPtr_m_Start;

		// Token: 0x04000F88 RID: 3976
		private static readonly IntPtr NativeFieldInfoPtr_m_Active;

		// Token: 0x04000F89 RID: 3977
		private static readonly IntPtr NativeFieldInfoPtr_m_SplitView;

		// Token: 0x04000F8A RID: 3978
		private static readonly IntPtr NativeFieldInfoPtr_m_Direction;

		// Token: 0x04000F8B RID: 3979
		private static readonly IntPtr NativeFieldInfoPtr_m_Orientation;

		// Token: 0x04000F8C RID: 3980
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedPane_Private_get_VisualElement_0;

		// Token: 0x04000F8D RID: 3981
		private static readonly IntPtr NativeMethodInfoPtr_get_flexedPane_Private_get_VisualElement_0;

		// Token: 0x04000F8E RID: 3982
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedPaneMinDimension_Private_get_Single_0;

		// Token: 0x04000F8F RID: 3983
		private static readonly IntPtr NativeMethodInfoPtr_get_flexedPaneMinDimension_Private_get_Single_0;

		// Token: 0x04000F90 RID: 3984
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TwoPaneSplitView_Int32_TwoPaneSplitViewOrientation_0;

		// Token: 0x04000F91 RID: 3985
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallbacksOnTarget_Protected_Virtual_Void_0;

		// Token: 0x04000F92 RID: 3986
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Protected_Virtual_Void_0;

		// Token: 0x04000F93 RID: 3987
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDelta_Public_Void_Single_0;

		// Token: 0x04000F94 RID: 3988
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Protected_Void_PointerDownEvent_0;

		// Token: 0x04000F95 RID: 3989
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMove_Protected_Void_PointerMoveEvent_0;

		// Token: 0x04000F96 RID: 3990
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Protected_Void_PointerUpEvent_0;
	}
}
