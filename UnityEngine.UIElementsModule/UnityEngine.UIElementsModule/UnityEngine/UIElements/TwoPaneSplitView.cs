using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200019B RID: 411
	public class TwoPaneSplitView : VisualElement
	{
		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x0006A470 File Offset: 0x00068670
		public unsafe VisualElement fixedPane
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_get_fixedPane_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x0006A4C8 File Offset: 0x000686C8
		public unsafe VisualElement flexedPane
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_get_flexedPane_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x0006A520 File Offset: 0x00068720
		// (set) Token: 0x06001686 RID: 5766 RVA: 0x0006B32C File Offset: 0x0006952C
		public unsafe int fixedPaneIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_get_fixedPaneIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = value == this.m_FixedPaneIndex;
				if (!flag)
				{
					this.Init(value, this.m_FixedPaneInitialDimension, this.m_Orientation);
				}
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x0006A570 File Offset: 0x00068770
		// (set) Token: 0x0600164B RID: 5707 RVA: 0x0006A5C0 File Offset: 0x000687C0
		public unsafe float fixedPaneDimension
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646288, XrefRangeEnd = 646290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_get_fixedPaneDimension_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646290, XrefRangeEnd = 646291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_set_fixedPaneDimension_Internal_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0006A614 File Offset: 0x00068814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646291, XrefRangeEnd = 646330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TwoPaneSplitView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x0006A660 File Offset: 0x00068860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646377, RefRangeEnd = 646378, XrefRangeStart = 646330, XrefRangeEnd = 646377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(int fixedPaneIndex, float fixedPaneInitialDimension, TwoPaneSplitViewOrientation orientation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fixedPaneIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fixedPaneInitialDimension;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orientation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_Init_Internal_Void_Int32_Single_TwoPaneSplitViewOrientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0006A6DC File Offset: 0x000688DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646378, XrefRangeEnd = 646391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPostDisplaySetup(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_OnPostDisplaySetup_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0006A738 File Offset: 0x00068938
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 646531, RefRangeEnd = 646534, XrefRangeStart = 646391, XrefRangeEnd = 646531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PostDisplaySetup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_PostDisplaySetup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x0006A77C File Offset: 0x0006897C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646534, XrefRangeEnd = 646535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSizeChange(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_OnSizeChange_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0006A7D8 File Offset: 0x000689D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646572, RefRangeEnd = 646573, XrefRangeStart = 646535, XrefRangeEnd = 646572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSizeChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_OnSizeChange_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001652 RID: 5714 RVA: 0x0006A81C File Offset: 0x00068A1C
		public unsafe override VisualElement contentContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TwoPaneSplitView.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x0006A880 File Offset: 0x00068A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646573, XrefRangeEnd = 646577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TwoPaneSplitView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x0006A8D0 File Offset: 0x00068AD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646582, RefRangeEnd = 646583, XrefRangeStart = 646577, XrefRangeEnd = 646582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDragLineOffset(float offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_SetDragLineOffset_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x0006A924 File Offset: 0x00068B24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646588, RefRangeEnd = 646589, XrefRangeStart = 646583, XrefRangeEnd = 646588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFixedPaneDimension(float dimension)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dimension;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.NativeMethodInfoPtr_SetFixedPaneDimension_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x0006A978 File Offset: 0x00068B78
		// Note: this type is marked as 'beforefieldinit'.
		static TwoPaneSplitView()
		{
			Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TwoPaneSplitView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr);
			TwoPaneSplitView.NativeFieldInfoPtr_s_UssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_UssClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_ContentContainerClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_ContentContainerClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HandleDragLineClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineVerticalClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HandleDragLineVerticalClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineHorizontalClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HandleDragLineHorizontalClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HandleDragLineAnchorClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorVerticalClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HandleDragLineAnchorVerticalClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorHorizontalClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HandleDragLineAnchorHorizontalClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_VerticalClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_VerticalClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_s_HorizontalClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "s_HorizontalClassName");
			TwoPaneSplitView.NativeFieldInfoPtr_m_LeftPane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_LeftPane");
			TwoPaneSplitView.NativeFieldInfoPtr_m_RightPane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_RightPane");
			TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_FixedPane");
			TwoPaneSplitView.NativeFieldInfoPtr_m_FlexedPane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_FlexedPane");
			TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneDimension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_FixedPaneDimension");
			TwoPaneSplitView.NativeFieldInfoPtr_m_DragLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_DragLine");
			TwoPaneSplitView.NativeFieldInfoPtr_m_DragLineAnchor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_DragLineAnchor");
			TwoPaneSplitView.NativeFieldInfoPtr_m_CollapseMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_CollapseMode");
			TwoPaneSplitView.NativeFieldInfoPtr_m_Content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_Content");
			TwoPaneSplitView.NativeFieldInfoPtr_m_Orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_Orientation");
			TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_FixedPaneIndex");
			TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneInitialDimension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_FixedPaneInitialDimension");
			TwoPaneSplitView.NativeFieldInfoPtr_m_Resizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "m_Resizer");
			TwoPaneSplitView.NativeMethodInfoPtr_get_fixedPane_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665850);
			TwoPaneSplitView.NativeMethodInfoPtr_get_flexedPane_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665851);
			TwoPaneSplitView.NativeMethodInfoPtr_get_fixedPaneIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665852);
			TwoPaneSplitView.NativeMethodInfoPtr_get_fixedPaneDimension_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665853);
			TwoPaneSplitView.NativeMethodInfoPtr_set_fixedPaneDimension_Internal_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665854);
			TwoPaneSplitView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665855);
			TwoPaneSplitView.NativeMethodInfoPtr_Init_Internal_Void_Int32_Single_TwoPaneSplitViewOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665856);
			TwoPaneSplitView.NativeMethodInfoPtr_OnPostDisplaySetup_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665857);
			TwoPaneSplitView.NativeMethodInfoPtr_PostDisplaySetup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665858);
			TwoPaneSplitView.NativeMethodInfoPtr_OnSizeChange_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665859);
			TwoPaneSplitView.NativeMethodInfoPtr_OnSizeChange_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665860);
			TwoPaneSplitView.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665861);
			TwoPaneSplitView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665862);
			TwoPaneSplitView.NativeMethodInfoPtr_SetDragLineOffset_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665863);
			TwoPaneSplitView.NativeMethodInfoPtr_SetFixedPaneDimension_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, 100665864);
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00003CDC File Offset: 0x00001EDC
		public TwoPaneSplitView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x0006ACA0 File Offset: 0x00068EA0
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x0006ACC0 File Offset: 0x00068EC0
		public unsafe static string s_UssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_UssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_UssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x0006ACD8 File Offset: 0x00068ED8
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x0006ACF8 File Offset: 0x00068EF8
		public unsafe static string s_ContentContainerClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_ContentContainerClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_ContentContainerClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x0006AD10 File Offset: 0x00068F10
		// (set) Token: 0x0600165D RID: 5725 RVA: 0x0006AD30 File Offset: 0x00068F30
		public unsafe static string s_HandleDragLineClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x0006AD48 File Offset: 0x00068F48
		// (set) Token: 0x0600165F RID: 5727 RVA: 0x0006AD68 File Offset: 0x00068F68
		public unsafe static string s_HandleDragLineVerticalClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineVerticalClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineVerticalClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x0006AD80 File Offset: 0x00068F80
		// (set) Token: 0x06001661 RID: 5729 RVA: 0x0006ADA0 File Offset: 0x00068FA0
		public unsafe static string s_HandleDragLineHorizontalClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineHorizontalClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineHorizontalClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x0006ADB8 File Offset: 0x00068FB8
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x0006ADD8 File Offset: 0x00068FD8
		public unsafe static string s_HandleDragLineAnchorClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001664 RID: 5732 RVA: 0x0006ADF0 File Offset: 0x00068FF0
		// (set) Token: 0x06001665 RID: 5733 RVA: 0x0006AE10 File Offset: 0x00069010
		public unsafe static string s_HandleDragLineAnchorVerticalClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorVerticalClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorVerticalClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x0006AE28 File Offset: 0x00069028
		// (set) Token: 0x06001667 RID: 5735 RVA: 0x0006AE48 File Offset: 0x00069048
		public unsafe static string s_HandleDragLineAnchorHorizontalClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorHorizontalClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HandleDragLineAnchorHorizontalClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001668 RID: 5736 RVA: 0x0006AE60 File Offset: 0x00069060
		// (set) Token: 0x06001669 RID: 5737 RVA: 0x0006AE80 File Offset: 0x00069080
		public unsafe static string s_VerticalClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_VerticalClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_VerticalClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x0006AE98 File Offset: 0x00069098
		// (set) Token: 0x0600166B RID: 5739 RVA: 0x0006AEB8 File Offset: 0x000690B8
		public unsafe static string s_HorizontalClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HorizontalClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TwoPaneSplitView.NativeFieldInfoPtr_s_HorizontalClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x0600166C RID: 5740 RVA: 0x0006AED0 File Offset: 0x000690D0
		// (set) Token: 0x0600166D RID: 5741 RVA: 0x0006AF04 File Offset: 0x00069104
		public unsafe VisualElement m_LeftPane
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_LeftPane);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_LeftPane), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x0600166E RID: 5742 RVA: 0x0006AF2C File Offset: 0x0006912C
		// (set) Token: 0x0600166F RID: 5743 RVA: 0x0006AF60 File Offset: 0x00069160
		public unsafe VisualElement m_RightPane
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_RightPane);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_RightPane), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001670 RID: 5744 RVA: 0x0006AF88 File Offset: 0x00069188
		// (set) Token: 0x06001671 RID: 5745 RVA: 0x0006AFBC File Offset: 0x000691BC
		public unsafe VisualElement m_FixedPane
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPane);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPane), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x0006AFE4 File Offset: 0x000691E4
		// (set) Token: 0x06001673 RID: 5747 RVA: 0x0006B018 File Offset: 0x00069218
		public unsafe VisualElement m_FlexedPane
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FlexedPane);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FlexedPane), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001674 RID: 5748 RVA: 0x0006B040 File Offset: 0x00069240
		// (set) Token: 0x06001675 RID: 5749 RVA: 0x0006B068 File Offset: 0x00069268
		public unsafe float m_FixedPaneDimension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneDimension);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneDimension)) = value;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001676 RID: 5750 RVA: 0x0006B08C File Offset: 0x0006928C
		// (set) Token: 0x06001677 RID: 5751 RVA: 0x0006B0C0 File Offset: 0x000692C0
		public unsafe VisualElement m_DragLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_DragLine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_DragLine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001678 RID: 5752 RVA: 0x0006B0E8 File Offset: 0x000692E8
		// (set) Token: 0x06001679 RID: 5753 RVA: 0x0006B11C File Offset: 0x0006931C
		public unsafe VisualElement m_DragLineAnchor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_DragLineAnchor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_DragLineAnchor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x0600167A RID: 5754 RVA: 0x0006B144 File Offset: 0x00069344
		// (set) Token: 0x0600167B RID: 5755 RVA: 0x0006B16C File Offset: 0x0006936C
		public unsafe bool m_CollapseMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_CollapseMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_CollapseMode)) = value;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x0600167C RID: 5756 RVA: 0x0006B190 File Offset: 0x00069390
		// (set) Token: 0x0600167D RID: 5757 RVA: 0x0006B1C4 File Offset: 0x000693C4
		public unsafe VisualElement m_Content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_Content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_Content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600167E RID: 5758 RVA: 0x0006B1EC File Offset: 0x000693EC
		// (set) Token: 0x0600167F RID: 5759 RVA: 0x0006B214 File Offset: 0x00069414
		public unsafe TwoPaneSplitViewOrientation m_Orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_Orientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_Orientation)) = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001680 RID: 5760 RVA: 0x0006B238 File Offset: 0x00069438
		// (set) Token: 0x06001681 RID: 5761 RVA: 0x0006B260 File Offset: 0x00069460
		public unsafe int m_FixedPaneIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneIndex)) = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x0006B284 File Offset: 0x00069484
		// (set) Token: 0x06001683 RID: 5763 RVA: 0x0006B2AC File Offset: 0x000694AC
		public unsafe float m_FixedPaneInitialDimension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneInitialDimension);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_FixedPaneInitialDimension)) = value;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x0006B2D0 File Offset: 0x000694D0
		// (set) Token: 0x06001685 RID: 5765 RVA: 0x0006B304 File Offset: 0x00069504
		public unsafe TwoPaneSplitViewResizer m_Resizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_Resizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TwoPaneSplitViewResizer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.NativeFieldInfoPtr_m_Resizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x0006B35D File Offset: 0x0006955D
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x0006B368 File Offset: 0x00069568
		public float fixedPaneInitialDimension
		{
			get
			{
				return this.m_FixedPaneInitialDimension;
			}
			set
			{
				bool flag = value == this.m_FixedPaneInitialDimension;
				if (!flag)
				{
					this.Init(this.m_FixedPaneIndex, value, this.m_Orientation);
				}
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x0006B399 File Offset: 0x00069599
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x0006B3A4 File Offset: 0x000695A4
		public TwoPaneSplitViewOrientation orientation
		{
			get
			{
				return this.m_Orientation;
			}
			set
			{
				bool flag = value == this.m_Orientation;
				if (!flag)
				{
					this.Init(this.m_FixedPaneIndex, this.m_FixedPaneInitialDimension, value);
				}
			}
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x00003789 File Offset: 0x00001989
		public void CollapseChild(int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x00003789 File Offset: 0x00001989
		public void UnCollapse()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000F58 RID: 3928
		private static readonly IntPtr NativeFieldInfoPtr_s_UssClassName;

		// Token: 0x04000F59 RID: 3929
		private static readonly IntPtr NativeFieldInfoPtr_s_ContentContainerClassName;

		// Token: 0x04000F5A RID: 3930
		private static readonly IntPtr NativeFieldInfoPtr_s_HandleDragLineClassName;

		// Token: 0x04000F5B RID: 3931
		private static readonly IntPtr NativeFieldInfoPtr_s_HandleDragLineVerticalClassName;

		// Token: 0x04000F5C RID: 3932
		private static readonly IntPtr NativeFieldInfoPtr_s_HandleDragLineHorizontalClassName;

		// Token: 0x04000F5D RID: 3933
		private static readonly IntPtr NativeFieldInfoPtr_s_HandleDragLineAnchorClassName;

		// Token: 0x04000F5E RID: 3934
		private static readonly IntPtr NativeFieldInfoPtr_s_HandleDragLineAnchorVerticalClassName;

		// Token: 0x04000F5F RID: 3935
		private static readonly IntPtr NativeFieldInfoPtr_s_HandleDragLineAnchorHorizontalClassName;

		// Token: 0x04000F60 RID: 3936
		private static readonly IntPtr NativeFieldInfoPtr_s_VerticalClassName;

		// Token: 0x04000F61 RID: 3937
		private static readonly IntPtr NativeFieldInfoPtr_s_HorizontalClassName;

		// Token: 0x04000F62 RID: 3938
		private static readonly IntPtr NativeFieldInfoPtr_m_LeftPane;

		// Token: 0x04000F63 RID: 3939
		private static readonly IntPtr NativeFieldInfoPtr_m_RightPane;

		// Token: 0x04000F64 RID: 3940
		private static readonly IntPtr NativeFieldInfoPtr_m_FixedPane;

		// Token: 0x04000F65 RID: 3941
		private static readonly IntPtr NativeFieldInfoPtr_m_FlexedPane;

		// Token: 0x04000F66 RID: 3942
		private static readonly IntPtr NativeFieldInfoPtr_m_FixedPaneDimension;

		// Token: 0x04000F67 RID: 3943
		private static readonly IntPtr NativeFieldInfoPtr_m_DragLine;

		// Token: 0x04000F68 RID: 3944
		private static readonly IntPtr NativeFieldInfoPtr_m_DragLineAnchor;

		// Token: 0x04000F69 RID: 3945
		private static readonly IntPtr NativeFieldInfoPtr_m_CollapseMode;

		// Token: 0x04000F6A RID: 3946
		private static readonly IntPtr NativeFieldInfoPtr_m_Content;

		// Token: 0x04000F6B RID: 3947
		private static readonly IntPtr NativeFieldInfoPtr_m_Orientation;

		// Token: 0x04000F6C RID: 3948
		private static readonly IntPtr NativeFieldInfoPtr_m_FixedPaneIndex;

		// Token: 0x04000F6D RID: 3949
		private static readonly IntPtr NativeFieldInfoPtr_m_FixedPaneInitialDimension;

		// Token: 0x04000F6E RID: 3950
		private static readonly IntPtr NativeFieldInfoPtr_m_Resizer;

		// Token: 0x04000F6F RID: 3951
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedPane_Public_get_VisualElement_0;

		// Token: 0x04000F70 RID: 3952
		private static readonly IntPtr NativeMethodInfoPtr_get_flexedPane_Public_get_VisualElement_0;

		// Token: 0x04000F71 RID: 3953
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedPaneIndex_Public_get_Int32_0;

		// Token: 0x04000F72 RID: 3954
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedPaneDimension_Internal_get_Single_0;

		// Token: 0x04000F73 RID: 3955
		private static readonly IntPtr NativeMethodInfoPtr_set_fixedPaneDimension_Internal_set_Void_Single_0;

		// Token: 0x04000F74 RID: 3956
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000F75 RID: 3957
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_Int32_Single_TwoPaneSplitViewOrientation_0;

		// Token: 0x04000F76 RID: 3958
		private static readonly IntPtr NativeMethodInfoPtr_OnPostDisplaySetup_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000F77 RID: 3959
		private static readonly IntPtr NativeMethodInfoPtr_PostDisplaySetup_Private_Void_0;

		// Token: 0x04000F78 RID: 3960
		private static readonly IntPtr NativeMethodInfoPtr_OnSizeChange_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000F79 RID: 3961
		private static readonly IntPtr NativeMethodInfoPtr_OnSizeChange_Private_Void_0;

		// Token: 0x04000F7A RID: 3962
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0;

		// Token: 0x04000F7B RID: 3963
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000F7C RID: 3964
		private static readonly IntPtr NativeMethodInfoPtr_SetDragLineOffset_Private_Void_Single_0;

		// Token: 0x04000F7D RID: 3965
		private static readonly IntPtr NativeMethodInfoPtr_SetFixedPaneDimension_Private_Void_Single_0;

		// Token: 0x0200019C RID: 412
		public new class UxmlFactory : UxmlFactory<TwoPaneSplitView, TwoPaneSplitView.UxmlTraits>
		{
			// Token: 0x0600168D RID: 5773 RVA: 0x0006B3D8 File Offset: 0x000695D8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 646252, RefRangeEnd = 646253, XrefRangeStart = 646249, XrefRangeEnd = 646252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TwoPaneSplitView.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600168E RID: 5774 RVA: 0x0006B423 File Offset: 0x00069623
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<TwoPaneSplitView.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TwoPaneSplitView.UxmlFactory>.NativeClassPtr);
				TwoPaneSplitView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView.UxmlFactory>.NativeClassPtr, 100665866);
			}

			// Token: 0x0600168F RID: 5775 RVA: 0x0006B457 File Offset: 0x00069657
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F7E RID: 3966
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200019D RID: 413
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x06001690 RID: 5776 RVA: 0x0006B460 File Offset: 0x00069660
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646253, XrefRangeEnd = 646259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TwoPaneSplitView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001691 RID: 5777 RVA: 0x0006B4FC File Offset: 0x000696FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646259, XrefRangeEnd = 646288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TwoPaneSplitView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001692 RID: 5778 RVA: 0x0006B548 File Offset: 0x00069748
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TwoPaneSplitView>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr);
				TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_FixedPaneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr, "m_FixedPaneIndex");
				TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_FixedPaneInitialDimension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr, "m_FixedPaneInitialDimension");
				TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_Orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr, "m_Orientation");
				TwoPaneSplitView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr, 100665867);
				TwoPaneSplitView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TwoPaneSplitView.UxmlTraits>.NativeClassPtr, 100665868);
			}

			// Token: 0x06001693 RID: 5779 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006E0 RID: 1760
			// (get) Token: 0x06001694 RID: 5780 RVA: 0x0006B5D8 File Offset: 0x000697D8
			// (set) Token: 0x06001695 RID: 5781 RVA: 0x0006B60C File Offset: 0x0006980C
			public unsafe UxmlIntAttributeDescription m_FixedPaneIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_FixedPaneIndex);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_FixedPaneIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006E1 RID: 1761
			// (get) Token: 0x06001696 RID: 5782 RVA: 0x0006B634 File Offset: 0x00069834
			// (set) Token: 0x06001697 RID: 5783 RVA: 0x0006B668 File Offset: 0x00069868
			public unsafe UxmlIntAttributeDescription m_FixedPaneInitialDimension
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_FixedPaneInitialDimension);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_FixedPaneInitialDimension), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006E2 RID: 1762
			// (get) Token: 0x06001698 RID: 5784 RVA: 0x0006B690 File Offset: 0x00069890
			// (set) Token: 0x06001699 RID: 5785 RVA: 0x0006B6C4 File Offset: 0x000698C4
			public unsafe UxmlEnumAttributeDescription<TwoPaneSplitViewOrientation> m_Orientation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_Orientation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<TwoPaneSplitViewOrientation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TwoPaneSplitView.UxmlTraits.NativeFieldInfoPtr_m_Orientation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F7F RID: 3967
			private static readonly IntPtr NativeFieldInfoPtr_m_FixedPaneIndex;

			// Token: 0x04000F80 RID: 3968
			private static readonly IntPtr NativeFieldInfoPtr_m_FixedPaneInitialDimension;

			// Token: 0x04000F81 RID: 3969
			private static readonly IntPtr NativeFieldInfoPtr_m_Orientation;

			// Token: 0x04000F82 RID: 3970
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000F83 RID: 3971
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200019E RID: 414
			public sealed class <get_uxmlChildElementsDescription>d__4
			{
			}
		}
	}
}
