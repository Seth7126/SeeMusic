using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000176 RID: 374
	public class ScrollView : VisualElement
	{
		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0005D680 File Offset: 0x0005B880
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x0005D6D0 File Offset: 0x0005B8D0
		public unsafe ScrollerVisibility horizontalScrollerVisibility
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_horizontalScrollerVisibility_Public_get_ScrollerVisibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642918, XrefRangeEnd = 642924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_horizontalScrollerVisibility_Public_set_Void_ScrollerVisibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x0005D724 File Offset: 0x0005B924
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x0005D774 File Offset: 0x0005B974
		public unsafe ScrollerVisibility verticalScrollerVisibility
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_verticalScrollerVisibility_Public_get_ScrollerVisibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642924, XrefRangeEnd = 642930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_verticalScrollerVisibility_Public_set_Void_ScrollerVisibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x000608CD File Offset: 0x0005EACD
		// (set) Token: 0x06001343 RID: 4931 RVA: 0x0005D7C8 File Offset: 0x0005B9C8
		public unsafe bool showHorizontal
		{
			get
			{
				return this.horizontalScrollerVisibility == ScrollerVisibility.AlwaysVisible;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_showHorizontal_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x000608D8 File Offset: 0x0005EAD8
		// (set) Token: 0x06001344 RID: 4932 RVA: 0x0005D81C File Offset: 0x0005BA1C
		public unsafe bool showVertical
		{
			get
			{
				return this.verticalScrollerVisibility == ScrollerVisibility.AlwaysVisible;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_showVertical_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x0005D870 File Offset: 0x0005BA70
		public unsafe bool needsHorizontal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_needsHorizontal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x0005D8C0 File Offset: 0x0005BAC0
		public unsafe bool needsVertical
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_needsVertical_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x0005D910 File Offset: 0x0005BB10
		public unsafe bool isVerticalScrollDisplayed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642930, XrefRangeEnd = 642934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_isVerticalScrollDisplayed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x0005D960 File Offset: 0x0005BB60
		public unsafe bool isHorizontalScrollDisplayed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642934, XrefRangeEnd = 642938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_isHorizontalScrollDisplayed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x0005D9B0 File Offset: 0x0005BBB0
		// (set) Token: 0x0600134A RID: 4938 RVA: 0x0005DA00 File Offset: 0x0005BC00
		public unsafe Vector2 scrollOffset
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 642938, RefRangeEnd = 642967, XrefRangeStart = 642938, XrefRangeEnd = 642938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_scrollOffset_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 642969, RefRangeEnd = 642978, XrefRangeStart = 642967, XrefRangeEnd = 642969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_scrollOffset_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x000608E4 File Offset: 0x0005EAE4
		// (set) Token: 0x0600134B RID: 4939 RVA: 0x0005DA54 File Offset: 0x0005BC54
		public unsafe float horizontalPageSize
		{
			get
			{
				return this.m_HorizontalPageSize;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642978, XrefRangeEnd = 642979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_horizontalPageSize_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x000608FC File Offset: 0x0005EAFC
		// (set) Token: 0x0600134C RID: 4940 RVA: 0x0005DAA8 File Offset: 0x0005BCA8
		public unsafe float verticalPageSize
		{
			get
			{
				return this.m_VerticalPageSize;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642979, XrefRangeEnd = 642980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_verticalPageSize_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x0005DAFC File Offset: 0x0005BCFC
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x0005DB4C File Offset: 0x0005BD4C
		public unsafe float mouseWheelScrollSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_mouseWheelScrollSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642980, XrefRangeEnd = 642983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_mouseWheelScrollSize_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x0005DBA0 File Offset: 0x0005BDA0
		public unsafe float scrollableWidth
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 642987, RefRangeEnd = 642996, XrefRangeStart = 642983, XrefRangeEnd = 642987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_scrollableWidth_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x0005DBF0 File Offset: 0x0005BDF0
		public unsafe float scrollableHeight
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 643000, RefRangeEnd = 643009, XrefRangeStart = 642996, XrefRangeEnd = 643000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_scrollableHeight_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0005DC40 File Offset: 0x0005BE40
		public unsafe bool hasInertia
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_hasInertia_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x0005DC90 File Offset: 0x0005BE90
		// (set) Token: 0x06001353 RID: 4947 RVA: 0x0005DCE0 File Offset: 0x0005BEE0
		public unsafe float scrollDecelerationRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_scrollDecelerationRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_scrollDecelerationRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x0005DD34 File Offset: 0x0005BF34
		// (set) Token: 0x06001355 RID: 4949 RVA: 0x0005DD84 File Offset: 0x0005BF84
		public unsafe float elasticity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_elasticity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_elasticity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x0005DDD8 File Offset: 0x0005BFD8
		// (set) Token: 0x06001357 RID: 4951 RVA: 0x0005DE28 File Offset: 0x0005C028
		public unsafe ScrollView.TouchScrollBehavior touchScrollBehavior
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_touchScrollBehavior_Public_get_TouchScrollBehavior_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 643010, RefRangeEnd = 643012, XrefRangeStart = 643009, XrefRangeEnd = 643010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_touchScrollBehavior_Public_set_Void_TouchScrollBehavior_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x0005DE7C File Offset: 0x0005C07C
		// (set) Token: 0x06001359 RID: 4953 RVA: 0x0005DECC File Offset: 0x0005C0CC
		public unsafe ScrollView.NestedInteractionKind nestedInteractionKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_nestedInteractionKind_Public_get_NestedInteractionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_nestedInteractionKind_Public_set_Void_NestedInteractionKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x00060914 File Offset: 0x0005EB14
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0005DF20 File Offset: 0x0005C120
		public unsafe long elasticAnimationIntervalMs
		{
			get
			{
				return this.m_ElasticAnimationIntervalMs;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643012, XrefRangeEnd = 643026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_elasticAnimationIntervalMs_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0005DF74 File Offset: 0x0005C174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643026, XrefRangeEnd = 643029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnHorizontalScrollDragElementChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnHorizontalScrollDragElementChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0005DFD0 File Offset: 0x0005C1D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643029, XrefRangeEnd = 643032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnVerticalScrollDragElementChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnVerticalScrollDragElementChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0005E02C File Offset: 0x0005C22C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 643041, RefRangeEnd = 643045, XrefRangeStart = 643032, XrefRangeEnd = 643041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateHorizontalSliderPageSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_UpdateHorizontalSliderPageSize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0005E070 File Offset: 0x0005C270
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 643054, RefRangeEnd = 643058, XrefRangeStart = 643045, XrefRangeEnd = 643054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVerticalSliderPageSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_UpdateVerticalSliderPageSize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0005E0B4 File Offset: 0x0005C2B4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 643077, RefRangeEnd = 643084, XrefRangeStart = 643058, XrefRangeEnd = 643077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateContentViewTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_UpdateContentViewTransform_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0005E0F8 File Offset: 0x0005C2F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 643092, RefRangeEnd = 643094, XrefRangeStart = 643084, XrefRangeEnd = 643092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScrollTo(VisualElement child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ScrollTo_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0005E154 File Offset: 0x0005C354
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643119, RefRangeEnd = 643120, XrefRangeStart = 643094, XrefRangeEnd = 643119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetXDeltaOffset(VisualElement child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_GetXDeltaOffset_Private_Single_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0005E1BC File Offset: 0x0005C3BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643145, RefRangeEnd = 643146, XrefRangeStart = 643120, XrefRangeEnd = 643145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetYDeltaOffset(VisualElement child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_GetYDeltaOffset_Private_Single_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0005E224 File Offset: 0x0005C424
		[CallerCount(0)]
		public unsafe float GetDeltaDistance(float viewMin, float viewMax, float childBoundaryMin, float childBoundaryMax)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewMin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref childBoundaryMin;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref childBoundaryMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_GetDeltaDistance_Private_Single_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0005E2C0 File Offset: 0x0005C4C0
		// (set) Token: 0x06001365 RID: 4965 RVA: 0x0005E318 File Offset: 0x0005C518
		public unsafe VisualElement contentViewport
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_contentViewport_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643146, XrefRangeEnd = 643147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_contentViewport_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0005E374 File Offset: 0x0005C574
		// (set) Token: 0x06001367 RID: 4967 RVA: 0x0005E3CC File Offset: 0x0005C5CC
		public unsafe Scroller horizontalScroller
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_horizontalScroller_Public_get_Scroller_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Scroller>(intPtr3) : null;
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_horizontalScroller_Private_set_Void_Scroller_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x0005E428 File Offset: 0x0005C628
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x0005E480 File Offset: 0x0005C680
		public unsafe Scroller verticalScroller
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_verticalScroller_Public_get_Scroller_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Scroller>(intPtr3) : null;
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_verticalScroller_Private_set_Void_Scroller_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x0005E4DC File Offset: 0x0005C6DC
		public unsafe override VisualElement contentContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScrollView.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0005E540 File Offset: 0x0005C740
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 643148, RefRangeEnd = 643150, XrefRangeStart = 643147, XrefRangeEnd = 643148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScrollView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScrollView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0005E58C File Offset: 0x0005C78C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643337, RefRangeEnd = 643338, XrefRangeStart = 643150, XrefRangeEnd = 643337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScrollView(ScrollViewMode scrollViewMode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScrollView>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scrollViewMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr__ctor_Public_Void_ScrollViewMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x0005E5EC File Offset: 0x0005C7EC
		// (set) Token: 0x0600136E RID: 4974 RVA: 0x0005E63C File Offset: 0x0005C83C
		public unsafe ScrollViewMode mode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_get_mode_Public_get_ScrollViewMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 643339, RefRangeEnd = 643341, XrefRangeStart = 643338, XrefRangeEnd = 643339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_set_mode_Public_set_Void_ScrollViewMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0005E690 File Offset: 0x0005C890
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 643368, RefRangeEnd = 643371, XrefRangeStart = 643341, XrefRangeEnd = 643368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScrollViewMode(ScrollViewMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_SetScrollViewMode_Private_Void_ScrollViewMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0005E6E4 File Offset: 0x0005C8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643371, XrefRangeEnd = 643441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAttachToPanel(AttachToPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0005E740 File Offset: 0x0005C940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643441, XrefRangeEnd = 643512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDetachFromPanel(DetachFromPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0005E79C File Offset: 0x0005C99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643512, XrefRangeEnd = 643527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerCapture(PointerCaptureEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnPointerCapture_Private_Void_PointerCaptureEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0005E7F8 File Offset: 0x0005C9F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643527, XrefRangeEnd = 643537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerCaptureOut(PointerCaptureOutEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnPointerCaptureOut_Private_Void_PointerCaptureOutEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0005E854 File Offset: 0x0005CA54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643537, XrefRangeEnd = 643566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGeometryChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0005E8B0 File Offset: 0x0005CAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643566, XrefRangeEnd = 643574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScheduleResetLayoutPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ScheduleResetLayoutPass_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0005E8F4 File Offset: 0x0005CAF4
		[CallerCount(0)]
		public unsafe void ResetLayoutPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ResetLayoutPass_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0005E938 File Offset: 0x0005CB38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 643578, RefRangeEnd = 643580, XrefRangeStart = 643574, XrefRangeEnd = 643578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeElasticOffset(float deltaPointer, float initialScrollOffset, float lowLimit, float hardLowLimit, float highLimit, float hardHighLimit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deltaPointer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialScrollOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowLimit;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hardLowLimit;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highLimit;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hardHighLimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ComputeElasticOffset_Private_Static_Single_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0005E9EC File Offset: 0x0005CBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643580, XrefRangeEnd = 643586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeInitialSpringBackVelocity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ComputeInitialSpringBackVelocity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0005EA30 File Offset: 0x0005CC30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643601, RefRangeEnd = 643602, XrefRangeStart = 643586, XrefRangeEnd = 643601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpringBack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_SpringBack_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0005EA74 File Offset: 0x0005CC74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643616, RefRangeEnd = 643617, XrefRangeStart = 643602, XrefRangeEnd = 643616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyScrollInertia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ApplyScrollInertia_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0005EAB8 File Offset: 0x0005CCB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643617, XrefRangeEnd = 643626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PostPointerUpAnimation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_PostPointerUpAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x0005EAFC File Offset: 0x0005CCFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643626, XrefRangeEnd = 643649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerDown(PointerDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x0005EB58 File Offset: 0x0005CD58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643649, XrefRangeEnd = 643661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerMove(PointerMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0005EBB4 File Offset: 0x0005CDB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643661, XrefRangeEnd = 643665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerCancel(PointerCancelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnPointerCancel_Private_Void_PointerCancelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0005EC10 File Offset: 0x0005CE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643665, XrefRangeEnd = 643671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerUp(PointerUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0005EC6C File Offset: 0x0005CE6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643700, RefRangeEnd = 643701, XrefRangeStart = 643671, XrefRangeEnd = 643700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTouchScrolling(Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_InitTouchScrolling_Internal_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0005ECC0 File Offset: 0x0005CEC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643725, RefRangeEnd = 643726, XrefRangeStart = 643701, XrefRangeEnd = 643725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScrollView.TouchScrollingResult ComputeTouchScrolling(Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ComputeTouchScrolling_Internal_TouchScrollingResult_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x0005ED24 File Offset: 0x0005CF24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 643735, RefRangeEnd = 643736, XrefRangeStart = 643726, XrefRangeEnd = 643735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ApplyTouchScrolling(Vector2 newScrollOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newScrollOffset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ApplyTouchScrolling_Private_Boolean_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x0005ED88 File Offset: 0x0005CF88
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 643743, RefRangeEnd = 643747, XrefRangeStart = 643736, XrefRangeEnd = 643743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReleaseScrolling(int pointerId, IEventHandler target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ReleaseScrolling_Private_Boolean_Int32_IEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x0005EE04 File Offset: 0x0005D004
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 643774, RefRangeEnd = 643776, XrefRangeStart = 643747, XrefRangeEnd = 643774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteElasticSpringAnimation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ExecuteElasticSpringAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x0005EE48 File Offset: 0x0005D048
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 643791, RefRangeEnd = 643793, XrefRangeStart = 643776, XrefRangeEnd = 643791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustScrollers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_AdjustScrollers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x0005EE8C File Offset: 0x0005D08C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 643846, RefRangeEnd = 643851, XrefRangeStart = 643793, XrefRangeEnd = 643846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateScrollers(bool displayHorizontal, bool displayVertical)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayHorizontal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref displayVertical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_UpdateScrollers_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x0005EEF4 File Offset: 0x0005D0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643851, XrefRangeEnd = 643862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnScrollersGeometryChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnScrollersGeometryChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0005EF50 File Offset: 0x0005D150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643862, XrefRangeEnd = 643916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnScrollWheel(WheelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnScrollWheel_Private_Void_WheelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x0005EFAC File Offset: 0x0005D1AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643916, XrefRangeEnd = 643917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRootCustomStyleResolved(CustomStyleResolvedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_OnRootCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0005F008 File Offset: 0x0005D208
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 643926, RefRangeEnd = 643928, XrefRangeStart = 643917, XrefRangeEnd = 643926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadSingleLineHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr_ReadSingleLineHeight_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0005F04C File Offset: 0x0005D24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643928, XrefRangeEnd = 643931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __ctor_b__117_0(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr___ctor_b__117_0_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x0005F0A0 File Offset: 0x0005D2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 643931, XrefRangeEnd = 643934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __ctor_b__117_1(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.NativeMethodInfoPtr___ctor_b__117_1_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0005F0F4 File Offset: 0x0005D2F4
		// Note: this type is marked as 'beforefieldinit'.
		static ScrollView()
		{
			Il2CppClassPointerStore<ScrollView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ScrollView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScrollView>.NativeClassPtr);
			ScrollView.NativeFieldInfoPtr_m_FirstLayoutPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_FirstLayoutPass");
			ScrollView.NativeFieldInfoPtr_m_HorizontalScrollerVisibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_HorizontalScrollerVisibility");
			ScrollView.NativeFieldInfoPtr_m_VerticalScrollerVisibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_VerticalScrollerVisibility");
			ScrollView.NativeFieldInfoPtr_m_AttachedRootVisualContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_AttachedRootVisualContainer");
			ScrollView.NativeFieldInfoPtr_m_SingleLineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_SingleLineHeight");
			ScrollView.NativeFieldInfoPtr_m_MouseWheelScrollSizeIsInline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_MouseWheelScrollSizeIsInline");
			ScrollView.NativeFieldInfoPtr_m_HorizontalPageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_HorizontalPageSize");
			ScrollView.NativeFieldInfoPtr_m_VerticalPageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_VerticalPageSize");
			ScrollView.NativeFieldInfoPtr_m_MouseWheelScrollSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_MouseWheelScrollSize");
			ScrollView.NativeFieldInfoPtr_k_DefaultScrollDecelerationRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "k_DefaultScrollDecelerationRate");
			ScrollView.NativeFieldInfoPtr_m_ScrollDecelerationRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_ScrollDecelerationRate");
			ScrollView.NativeFieldInfoPtr_k_DefaultElasticity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "k_DefaultElasticity");
			ScrollView.NativeFieldInfoPtr_m_Elasticity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_Elasticity");
			ScrollView.NativeFieldInfoPtr_m_TouchScrollBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_TouchScrollBehavior");
			ScrollView.NativeFieldInfoPtr_m_NestedInteractionKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_NestedInteractionKind");
			ScrollView.NativeFieldInfoPtr_k_DefaultElasticAnimationInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "k_DefaultElasticAnimationInterval");
			ScrollView.NativeFieldInfoPtr_m_ElasticAnimationIntervalMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_ElasticAnimationIntervalMs");
			ScrollView.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "<contentViewport>k__BackingField");
			ScrollView.NativeFieldInfoPtr_field_Private_Scroller_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "<horizontalScroller>k__BackingField");
			ScrollView.NativeFieldInfoPtr_field_Private_Scroller_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "<verticalScroller>k__BackingField");
			ScrollView.NativeFieldInfoPtr_m_ContentContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_ContentContainer");
			ScrollView.NativeFieldInfoPtr_m_ContentAndVerticalScrollContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_ContentAndVerticalScrollContainer");
			ScrollView.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "ussClassName");
			ScrollView.NativeFieldInfoPtr_viewportUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "viewportUssClassName");
			ScrollView.NativeFieldInfoPtr_contentAndVerticalScrollUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "contentAndVerticalScrollUssClassName");
			ScrollView.NativeFieldInfoPtr_contentUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "contentUssClassName");
			ScrollView.NativeFieldInfoPtr_hScrollerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "hScrollerUssClassName");
			ScrollView.NativeFieldInfoPtr_vScrollerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "vScrollerUssClassName");
			ScrollView.NativeFieldInfoPtr_horizontalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "horizontalVariantUssClassName");
			ScrollView.NativeFieldInfoPtr_verticalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "verticalVariantUssClassName");
			ScrollView.NativeFieldInfoPtr_verticalHorizontalVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "verticalHorizontalVariantUssClassName");
			ScrollView.NativeFieldInfoPtr_scrollVariantUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "scrollVariantUssClassName");
			ScrollView.NativeFieldInfoPtr_m_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_Mode");
			ScrollView.NativeFieldInfoPtr_m_ScheduledLayoutPassResetItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_ScheduledLayoutPassResetItem");
			ScrollView.NativeFieldInfoPtr_m_ScrollingPointerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_ScrollingPointerId");
			ScrollView.NativeFieldInfoPtr_m_StartPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_StartPosition");
			ScrollView.NativeFieldInfoPtr_m_PointerStartPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_PointerStartPosition");
			ScrollView.NativeFieldInfoPtr_m_Velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_Velocity");
			ScrollView.NativeFieldInfoPtr_m_SpringBackVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_SpringBackVelocity");
			ScrollView.NativeFieldInfoPtr_m_LowBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_LowBounds");
			ScrollView.NativeFieldInfoPtr_m_HighBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_HighBounds");
			ScrollView.NativeFieldInfoPtr_m_LastVelocityLerpTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_LastVelocityLerpTime");
			ScrollView.NativeFieldInfoPtr_m_StartedMoving = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_StartedMoving");
			ScrollView.NativeFieldInfoPtr_m_TouchStoppedVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_TouchStoppedVelocity");
			ScrollView.NativeFieldInfoPtr_m_CapturedTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_CapturedTarget");
			ScrollView.NativeFieldInfoPtr_m_CapturedTargetPointerMoveCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_CapturedTargetPointerMoveCallback");
			ScrollView.NativeFieldInfoPtr_m_CapturedTargetPointerUpCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_CapturedTargetPointerUpCallback");
			ScrollView.NativeFieldInfoPtr_m_PostPointerUpAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "m_PostPointerUpAnimation");
			ScrollView.NativeMethodInfoPtr_get_horizontalScrollerVisibility_Public_get_ScrollerVisibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665545);
			ScrollView.NativeMethodInfoPtr_set_horizontalScrollerVisibility_Public_set_Void_ScrollerVisibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665546);
			ScrollView.NativeMethodInfoPtr_get_verticalScrollerVisibility_Public_get_ScrollerVisibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665547);
			ScrollView.NativeMethodInfoPtr_set_verticalScrollerVisibility_Public_set_Void_ScrollerVisibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665548);
			ScrollView.NativeMethodInfoPtr_set_showHorizontal_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665549);
			ScrollView.NativeMethodInfoPtr_set_showVertical_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665550);
			ScrollView.NativeMethodInfoPtr_get_needsHorizontal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665551);
			ScrollView.NativeMethodInfoPtr_get_needsVertical_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665552);
			ScrollView.NativeMethodInfoPtr_get_isVerticalScrollDisplayed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665553);
			ScrollView.NativeMethodInfoPtr_get_isHorizontalScrollDisplayed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665554);
			ScrollView.NativeMethodInfoPtr_get_scrollOffset_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665555);
			ScrollView.NativeMethodInfoPtr_set_scrollOffset_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665556);
			ScrollView.NativeMethodInfoPtr_set_horizontalPageSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665557);
			ScrollView.NativeMethodInfoPtr_set_verticalPageSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665558);
			ScrollView.NativeMethodInfoPtr_get_mouseWheelScrollSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665559);
			ScrollView.NativeMethodInfoPtr_set_mouseWheelScrollSize_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665560);
			ScrollView.NativeMethodInfoPtr_get_scrollableWidth_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665561);
			ScrollView.NativeMethodInfoPtr_get_scrollableHeight_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665562);
			ScrollView.NativeMethodInfoPtr_get_hasInertia_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665563);
			ScrollView.NativeMethodInfoPtr_get_scrollDecelerationRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665564);
			ScrollView.NativeMethodInfoPtr_set_scrollDecelerationRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665565);
			ScrollView.NativeMethodInfoPtr_get_elasticity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665566);
			ScrollView.NativeMethodInfoPtr_set_elasticity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665567);
			ScrollView.NativeMethodInfoPtr_get_touchScrollBehavior_Public_get_TouchScrollBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665568);
			ScrollView.NativeMethodInfoPtr_set_touchScrollBehavior_Public_set_Void_TouchScrollBehavior_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665569);
			ScrollView.NativeMethodInfoPtr_get_nestedInteractionKind_Public_get_NestedInteractionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665570);
			ScrollView.NativeMethodInfoPtr_set_nestedInteractionKind_Public_set_Void_NestedInteractionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665571);
			ScrollView.NativeMethodInfoPtr_set_elasticAnimationIntervalMs_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665572);
			ScrollView.NativeMethodInfoPtr_OnHorizontalScrollDragElementChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665573);
			ScrollView.NativeMethodInfoPtr_OnVerticalScrollDragElementChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665574);
			ScrollView.NativeMethodInfoPtr_UpdateHorizontalSliderPageSize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665575);
			ScrollView.NativeMethodInfoPtr_UpdateVerticalSliderPageSize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665576);
			ScrollView.NativeMethodInfoPtr_UpdateContentViewTransform_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665577);
			ScrollView.NativeMethodInfoPtr_ScrollTo_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665578);
			ScrollView.NativeMethodInfoPtr_GetXDeltaOffset_Private_Single_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665579);
			ScrollView.NativeMethodInfoPtr_GetYDeltaOffset_Private_Single_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665580);
			ScrollView.NativeMethodInfoPtr_GetDeltaDistance_Private_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665581);
			ScrollView.NativeMethodInfoPtr_get_contentViewport_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665582);
			ScrollView.NativeMethodInfoPtr_set_contentViewport_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665583);
			ScrollView.NativeMethodInfoPtr_get_horizontalScroller_Public_get_Scroller_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665584);
			ScrollView.NativeMethodInfoPtr_set_horizontalScroller_Private_set_Void_Scroller_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665585);
			ScrollView.NativeMethodInfoPtr_get_verticalScroller_Public_get_Scroller_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665586);
			ScrollView.NativeMethodInfoPtr_set_verticalScroller_Private_set_Void_Scroller_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665587);
			ScrollView.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665588);
			ScrollView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665589);
			ScrollView.NativeMethodInfoPtr__ctor_Public_Void_ScrollViewMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665590);
			ScrollView.NativeMethodInfoPtr_get_mode_Public_get_ScrollViewMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665591);
			ScrollView.NativeMethodInfoPtr_set_mode_Public_set_Void_ScrollViewMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665592);
			ScrollView.NativeMethodInfoPtr_SetScrollViewMode_Private_Void_ScrollViewMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665593);
			ScrollView.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665594);
			ScrollView.NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665595);
			ScrollView.NativeMethodInfoPtr_OnPointerCapture_Private_Void_PointerCaptureEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665596);
			ScrollView.NativeMethodInfoPtr_OnPointerCaptureOut_Private_Void_PointerCaptureOutEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665597);
			ScrollView.NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665598);
			ScrollView.NativeMethodInfoPtr_ScheduleResetLayoutPass_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665599);
			ScrollView.NativeMethodInfoPtr_ResetLayoutPass_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665600);
			ScrollView.NativeMethodInfoPtr_ComputeElasticOffset_Private_Static_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665601);
			ScrollView.NativeMethodInfoPtr_ComputeInitialSpringBackVelocity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665602);
			ScrollView.NativeMethodInfoPtr_SpringBack_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665603);
			ScrollView.NativeMethodInfoPtr_ApplyScrollInertia_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665604);
			ScrollView.NativeMethodInfoPtr_PostPointerUpAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665605);
			ScrollView.NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665606);
			ScrollView.NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665607);
			ScrollView.NativeMethodInfoPtr_OnPointerCancel_Private_Void_PointerCancelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665608);
			ScrollView.NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665609);
			ScrollView.NativeMethodInfoPtr_InitTouchScrolling_Internal_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665610);
			ScrollView.NativeMethodInfoPtr_ComputeTouchScrolling_Internal_TouchScrollingResult_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665611);
			ScrollView.NativeMethodInfoPtr_ApplyTouchScrolling_Private_Boolean_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665612);
			ScrollView.NativeMethodInfoPtr_ReleaseScrolling_Private_Boolean_Int32_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665613);
			ScrollView.NativeMethodInfoPtr_ExecuteElasticSpringAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665614);
			ScrollView.NativeMethodInfoPtr_AdjustScrollers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665615);
			ScrollView.NativeMethodInfoPtr_UpdateScrollers_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665616);
			ScrollView.NativeMethodInfoPtr_OnScrollersGeometryChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665617);
			ScrollView.NativeMethodInfoPtr_OnScrollWheel_Private_Void_WheelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665618);
			ScrollView.NativeMethodInfoPtr_OnRootCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665619);
			ScrollView.NativeMethodInfoPtr_ReadSingleLineHeight_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665620);
			ScrollView.NativeMethodInfoPtr___ctor_b__117_0_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665622);
			ScrollView.NativeMethodInfoPtr___ctor_b__117_1_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, 100665623);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x00003CDC File Offset: 0x00001EDC
		public ScrollView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x0005FAFC File Offset: 0x0005DCFC
		// (set) Token: 0x06001390 RID: 5008 RVA: 0x0005FB24 File Offset: 0x0005DD24
		public unsafe int m_FirstLayoutPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_FirstLayoutPass);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_FirstLayoutPass)) = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x0005FB48 File Offset: 0x0005DD48
		// (set) Token: 0x06001392 RID: 5010 RVA: 0x0005FB70 File Offset: 0x0005DD70
		public unsafe ScrollerVisibility m_HorizontalScrollerVisibility
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_HorizontalScrollerVisibility);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_HorizontalScrollerVisibility)) = value;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x0005FB94 File Offset: 0x0005DD94
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x0005FBBC File Offset: 0x0005DDBC
		public unsafe ScrollerVisibility m_VerticalScrollerVisibility
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_VerticalScrollerVisibility);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_VerticalScrollerVisibility)) = value;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x0005FBE0 File Offset: 0x0005DDE0
		// (set) Token: 0x06001396 RID: 5014 RVA: 0x0005FC14 File Offset: 0x0005DE14
		public unsafe VisualElement m_AttachedRootVisualContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_AttachedRootVisualContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_AttachedRootVisualContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x0005FC3C File Offset: 0x0005DE3C
		// (set) Token: 0x06001398 RID: 5016 RVA: 0x0005FC64 File Offset: 0x0005DE64
		public unsafe float m_SingleLineHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_SingleLineHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_SingleLineHeight)) = value;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x0005FC88 File Offset: 0x0005DE88
		// (set) Token: 0x0600139A RID: 5018 RVA: 0x0005FCB0 File Offset: 0x0005DEB0
		public unsafe bool m_MouseWheelScrollSizeIsInline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_MouseWheelScrollSizeIsInline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_MouseWheelScrollSizeIsInline)) = value;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x0005FCD4 File Offset: 0x0005DED4
		// (set) Token: 0x0600139C RID: 5020 RVA: 0x0005FCFC File Offset: 0x0005DEFC
		public unsafe float m_HorizontalPageSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_HorizontalPageSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_HorizontalPageSize)) = value;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x0005FD20 File Offset: 0x0005DF20
		// (set) Token: 0x0600139E RID: 5022 RVA: 0x0005FD48 File Offset: 0x0005DF48
		public unsafe float m_VerticalPageSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_VerticalPageSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_VerticalPageSize)) = value;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x0005FD6C File Offset: 0x0005DF6C
		// (set) Token: 0x060013A0 RID: 5024 RVA: 0x0005FD94 File Offset: 0x0005DF94
		public unsafe float m_MouseWheelScrollSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_MouseWheelScrollSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_MouseWheelScrollSize)) = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x0005FDB8 File Offset: 0x0005DFB8
		// (set) Token: 0x060013A2 RID: 5026 RVA: 0x0005FDD6 File Offset: 0x0005DFD6
		public unsafe static float k_DefaultScrollDecelerationRate
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_k_DefaultScrollDecelerationRate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_k_DefaultScrollDecelerationRate, (void*)(&value));
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x0005FDE8 File Offset: 0x0005DFE8
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x0005FE10 File Offset: 0x0005E010
		public unsafe float m_ScrollDecelerationRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ScrollDecelerationRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ScrollDecelerationRate)) = value;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0005FE34 File Offset: 0x0005E034
		// (set) Token: 0x060013A6 RID: 5030 RVA: 0x0005FE52 File Offset: 0x0005E052
		public unsafe static float k_DefaultElasticity
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_k_DefaultElasticity, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_k_DefaultElasticity, (void*)(&value));
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0005FE64 File Offset: 0x0005E064
		// (set) Token: 0x060013A8 RID: 5032 RVA: 0x0005FE8C File Offset: 0x0005E08C
		public unsafe float m_Elasticity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_Elasticity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_Elasticity)) = value;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x0005FEB0 File Offset: 0x0005E0B0
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x0005FED8 File Offset: 0x0005E0D8
		public unsafe ScrollView.TouchScrollBehavior m_TouchScrollBehavior
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_TouchScrollBehavior);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_TouchScrollBehavior)) = value;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0005FEFC File Offset: 0x0005E0FC
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x0005FF24 File Offset: 0x0005E124
		public unsafe ScrollView.NestedInteractionKind m_NestedInteractionKind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_NestedInteractionKind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_NestedInteractionKind)) = value;
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x0005FF48 File Offset: 0x0005E148
		// (set) Token: 0x060013AE RID: 5038 RVA: 0x0005FF66 File Offset: 0x0005E166
		public unsafe static long k_DefaultElasticAnimationInterval
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_k_DefaultElasticAnimationInterval, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_k_DefaultElasticAnimationInterval, (void*)(&value));
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x0005FF78 File Offset: 0x0005E178
		// (set) Token: 0x060013B0 RID: 5040 RVA: 0x0005FFA0 File Offset: 0x0005E1A0
		public unsafe long m_ElasticAnimationIntervalMs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ElasticAnimationIntervalMs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ElasticAnimationIntervalMs)) = value;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x0005FFC4 File Offset: 0x0005E1C4
		// (set) Token: 0x060013B2 RID: 5042 RVA: 0x0005FFF8 File Offset: 0x0005E1F8
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x00060020 File Offset: 0x0005E220
		// (set) Token: 0x060013B4 RID: 5044 RVA: 0x00060054 File Offset: 0x0005E254
		public unsafe Scroller field_Private_Scroller_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_field_Private_Scroller_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scroller>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_field_Private_Scroller_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x0006007C File Offset: 0x0005E27C
		// (set) Token: 0x060013B6 RID: 5046 RVA: 0x000600B0 File Offset: 0x0005E2B0
		public unsafe Scroller field_Private_Scroller_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_field_Private_Scroller_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scroller>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_field_Private_Scroller_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x000600D8 File Offset: 0x0005E2D8
		// (set) Token: 0x060013B8 RID: 5048 RVA: 0x0006010C File Offset: 0x0005E30C
		public unsafe VisualElement m_ContentContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ContentContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ContentContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00060134 File Offset: 0x0005E334
		// (set) Token: 0x060013BA RID: 5050 RVA: 0x00060168 File Offset: 0x0005E368
		public unsafe VisualElement m_ContentAndVerticalScrollContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ContentAndVerticalScrollContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ContentAndVerticalScrollContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x00060190 File Offset: 0x0005E390
		// (set) Token: 0x060013BC RID: 5052 RVA: 0x000601B0 File Offset: 0x0005E3B0
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x000601C8 File Offset: 0x0005E3C8
		// (set) Token: 0x060013BE RID: 5054 RVA: 0x000601E8 File Offset: 0x0005E3E8
		public unsafe static string viewportUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_viewportUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_viewportUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x00060200 File Offset: 0x0005E400
		// (set) Token: 0x060013C0 RID: 5056 RVA: 0x00060220 File Offset: 0x0005E420
		public unsafe static string contentAndVerticalScrollUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_contentAndVerticalScrollUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_contentAndVerticalScrollUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x00060238 File Offset: 0x0005E438
		// (set) Token: 0x060013C2 RID: 5058 RVA: 0x00060258 File Offset: 0x0005E458
		public unsafe static string contentUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_contentUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_contentUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00060270 File Offset: 0x0005E470
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x00060290 File Offset: 0x0005E490
		public unsafe static string hScrollerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_hScrollerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_hScrollerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x000602A8 File Offset: 0x0005E4A8
		// (set) Token: 0x060013C6 RID: 5062 RVA: 0x000602C8 File Offset: 0x0005E4C8
		public unsafe static string vScrollerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_vScrollerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_vScrollerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x000602E0 File Offset: 0x0005E4E0
		// (set) Token: 0x060013C8 RID: 5064 RVA: 0x00060300 File Offset: 0x0005E500
		public unsafe static string horizontalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_horizontalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_horizontalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x00060318 File Offset: 0x0005E518
		// (set) Token: 0x060013CA RID: 5066 RVA: 0x00060338 File Offset: 0x0005E538
		public unsafe static string verticalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_verticalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_verticalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x00060350 File Offset: 0x0005E550
		// (set) Token: 0x060013CC RID: 5068 RVA: 0x00060370 File Offset: 0x0005E570
		public unsafe static string verticalHorizontalVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_verticalHorizontalVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_verticalHorizontalVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x00060388 File Offset: 0x0005E588
		// (set) Token: 0x060013CE RID: 5070 RVA: 0x000603A8 File Offset: 0x0005E5A8
		public unsafe static string scrollVariantUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ScrollView.NativeFieldInfoPtr_scrollVariantUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScrollView.NativeFieldInfoPtr_scrollVariantUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x000603C0 File Offset: 0x0005E5C0
		// (set) Token: 0x060013D0 RID: 5072 RVA: 0x000603E8 File Offset: 0x0005E5E8
		public unsafe ScrollViewMode m_Mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_Mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_Mode)) = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0006040C File Offset: 0x0005E60C
		// (set) Token: 0x060013D2 RID: 5074 RVA: 0x00060440 File Offset: 0x0005E640
		public unsafe IVisualElementScheduledItem m_ScheduledLayoutPassResetItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ScheduledLayoutPassResetItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ScheduledLayoutPassResetItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x00060468 File Offset: 0x0005E668
		// (set) Token: 0x060013D4 RID: 5076 RVA: 0x00060490 File Offset: 0x0005E690
		public unsafe int m_ScrollingPointerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ScrollingPointerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_ScrollingPointerId)) = value;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x000604B4 File Offset: 0x0005E6B4
		// (set) Token: 0x060013D6 RID: 5078 RVA: 0x000604DC File Offset: 0x0005E6DC
		public unsafe Vector2 m_StartPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_StartPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_StartPosition)) = value;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x00060500 File Offset: 0x0005E700
		// (set) Token: 0x060013D8 RID: 5080 RVA: 0x00060528 File Offset: 0x0005E728
		public unsafe Vector2 m_PointerStartPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_PointerStartPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_PointerStartPosition)) = value;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060013D9 RID: 5081 RVA: 0x0006054C File Offset: 0x0005E74C
		// (set) Token: 0x060013DA RID: 5082 RVA: 0x00060574 File Offset: 0x0005E774
		public unsafe Vector2 m_Velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_Velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_Velocity)) = value;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00060598 File Offset: 0x0005E798
		// (set) Token: 0x060013DC RID: 5084 RVA: 0x000605C0 File Offset: 0x0005E7C0
		public unsafe Vector2 m_SpringBackVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_SpringBackVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_SpringBackVelocity)) = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x000605E4 File Offset: 0x0005E7E4
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x0006060C File Offset: 0x0005E80C
		public unsafe Vector2 m_LowBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_LowBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_LowBounds)) = value;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00060630 File Offset: 0x0005E830
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x00060658 File Offset: 0x0005E858
		public unsafe Vector2 m_HighBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_HighBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_HighBounds)) = value;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0006067C File Offset: 0x0005E87C
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x000606A4 File Offset: 0x0005E8A4
		public unsafe float m_LastVelocityLerpTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_LastVelocityLerpTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_LastVelocityLerpTime)) = value;
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x000606C8 File Offset: 0x0005E8C8
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x000606F0 File Offset: 0x0005E8F0
		public unsafe bool m_StartedMoving
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_StartedMoving);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_StartedMoving)) = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x00060714 File Offset: 0x0005E914
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x0006073C File Offset: 0x0005E93C
		public unsafe bool m_TouchStoppedVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_TouchStoppedVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_TouchStoppedVelocity)) = value;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x00060760 File Offset: 0x0005E960
		// (set) Token: 0x060013E8 RID: 5096 RVA: 0x00060794 File Offset: 0x0005E994
		public unsafe VisualElement m_CapturedTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_CapturedTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_CapturedTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x000607BC File Offset: 0x0005E9BC
		// (set) Token: 0x060013EA RID: 5098 RVA: 0x000607F0 File Offset: 0x0005E9F0
		public unsafe EventCallback<PointerMoveEvent> m_CapturedTargetPointerMoveCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_CapturedTargetPointerMoveCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallback<PointerMoveEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_CapturedTargetPointerMoveCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x00060818 File Offset: 0x0005EA18
		// (set) Token: 0x060013EC RID: 5100 RVA: 0x0006084C File Offset: 0x0005EA4C
		public unsafe EventCallback<PointerUpEvent> m_CapturedTargetPointerUpCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_CapturedTargetPointerUpCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallback<PointerUpEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_CapturedTargetPointerUpCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x00060874 File Offset: 0x0005EA74
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x000608A8 File Offset: 0x0005EAA8
		public unsafe IVisualElementScheduledItem m_PostPointerUpAnimation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_PostPointerUpAnimation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.NativeFieldInfoPtr_m_PostPointerUpAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstLayoutPass;

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalScrollerVisibility;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticalScrollerVisibility;

		// Token: 0x04000D7B RID: 3451
		private static readonly IntPtr NativeFieldInfoPtr_m_AttachedRootVisualContainer;

		// Token: 0x04000D7C RID: 3452
		private static readonly IntPtr NativeFieldInfoPtr_m_SingleLineHeight;

		// Token: 0x04000D7D RID: 3453
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseWheelScrollSizeIsInline;

		// Token: 0x04000D7E RID: 3454
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalPageSize;

		// Token: 0x04000D7F RID: 3455
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticalPageSize;

		// Token: 0x04000D80 RID: 3456
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseWheelScrollSize;

		// Token: 0x04000D81 RID: 3457
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultScrollDecelerationRate;

		// Token: 0x04000D82 RID: 3458
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollDecelerationRate;

		// Token: 0x04000D83 RID: 3459
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultElasticity;

		// Token: 0x04000D84 RID: 3460
		private static readonly IntPtr NativeFieldInfoPtr_m_Elasticity;

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeFieldInfoPtr_m_TouchScrollBehavior;

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeFieldInfoPtr_m_NestedInteractionKind;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultElasticAnimationInterval;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeFieldInfoPtr_m_ElasticAnimationIntervalMs;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Scroller_0;

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Scroller_1;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentContainer;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentAndVerticalScrollContainer;

		// Token: 0x04000D8E RID: 3470
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000D8F RID: 3471
		private static readonly IntPtr NativeFieldInfoPtr_viewportUssClassName;

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeFieldInfoPtr_contentAndVerticalScrollUssClassName;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeFieldInfoPtr_contentUssClassName;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeFieldInfoPtr_hScrollerUssClassName;

		// Token: 0x04000D93 RID: 3475
		private static readonly IntPtr NativeFieldInfoPtr_vScrollerUssClassName;

		// Token: 0x04000D94 RID: 3476
		private static readonly IntPtr NativeFieldInfoPtr_horizontalVariantUssClassName;

		// Token: 0x04000D95 RID: 3477
		private static readonly IntPtr NativeFieldInfoPtr_verticalVariantUssClassName;

		// Token: 0x04000D96 RID: 3478
		private static readonly IntPtr NativeFieldInfoPtr_verticalHorizontalVariantUssClassName;

		// Token: 0x04000D97 RID: 3479
		private static readonly IntPtr NativeFieldInfoPtr_scrollVariantUssClassName;

		// Token: 0x04000D98 RID: 3480
		private static readonly IntPtr NativeFieldInfoPtr_m_Mode;

		// Token: 0x04000D99 RID: 3481
		private static readonly IntPtr NativeFieldInfoPtr_m_ScheduledLayoutPassResetItem;

		// Token: 0x04000D9A RID: 3482
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollingPointerId;

		// Token: 0x04000D9B RID: 3483
		private static readonly IntPtr NativeFieldInfoPtr_m_StartPosition;

		// Token: 0x04000D9C RID: 3484
		private static readonly IntPtr NativeFieldInfoPtr_m_PointerStartPosition;

		// Token: 0x04000D9D RID: 3485
		private static readonly IntPtr NativeFieldInfoPtr_m_Velocity;

		// Token: 0x04000D9E RID: 3486
		private static readonly IntPtr NativeFieldInfoPtr_m_SpringBackVelocity;

		// Token: 0x04000D9F RID: 3487
		private static readonly IntPtr NativeFieldInfoPtr_m_LowBounds;

		// Token: 0x04000DA0 RID: 3488
		private static readonly IntPtr NativeFieldInfoPtr_m_HighBounds;

		// Token: 0x04000DA1 RID: 3489
		private static readonly IntPtr NativeFieldInfoPtr_m_LastVelocityLerpTime;

		// Token: 0x04000DA2 RID: 3490
		private static readonly IntPtr NativeFieldInfoPtr_m_StartedMoving;

		// Token: 0x04000DA3 RID: 3491
		private static readonly IntPtr NativeFieldInfoPtr_m_TouchStoppedVelocity;

		// Token: 0x04000DA4 RID: 3492
		private static readonly IntPtr NativeFieldInfoPtr_m_CapturedTarget;

		// Token: 0x04000DA5 RID: 3493
		private static readonly IntPtr NativeFieldInfoPtr_m_CapturedTargetPointerMoveCallback;

		// Token: 0x04000DA6 RID: 3494
		private static readonly IntPtr NativeFieldInfoPtr_m_CapturedTargetPointerUpCallback;

		// Token: 0x04000DA7 RID: 3495
		private static readonly IntPtr NativeFieldInfoPtr_m_PostPointerUpAnimation;

		// Token: 0x04000DA8 RID: 3496
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalScrollerVisibility_Public_get_ScrollerVisibility_0;

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScrollerVisibility_Public_set_Void_ScrollerVisibility_0;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalScrollerVisibility_Public_get_ScrollerVisibility_0;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalScrollerVisibility_Public_set_Void_ScrollerVisibility_0;

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeMethodInfoPtr_set_showHorizontal_Public_set_Void_Boolean_0;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeMethodInfoPtr_set_showVertical_Public_set_Void_Boolean_0;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeMethodInfoPtr_get_needsHorizontal_Internal_get_Boolean_0;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr_get_needsVertical_Internal_get_Boolean_0;

		// Token: 0x04000DB0 RID: 3504
		private static readonly IntPtr NativeMethodInfoPtr_get_isVerticalScrollDisplayed_Internal_get_Boolean_0;

		// Token: 0x04000DB1 RID: 3505
		private static readonly IntPtr NativeMethodInfoPtr_get_isHorizontalScrollDisplayed_Internal_get_Boolean_0;

		// Token: 0x04000DB2 RID: 3506
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollOffset_Public_get_Vector2_0;

		// Token: 0x04000DB3 RID: 3507
		private static readonly IntPtr NativeMethodInfoPtr_set_scrollOffset_Public_set_Void_Vector2_0;

		// Token: 0x04000DB4 RID: 3508
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalPageSize_Public_set_Void_Single_0;

		// Token: 0x04000DB5 RID: 3509
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalPageSize_Public_set_Void_Single_0;

		// Token: 0x04000DB6 RID: 3510
		private static readonly IntPtr NativeMethodInfoPtr_get_mouseWheelScrollSize_Public_get_Single_0;

		// Token: 0x04000DB7 RID: 3511
		private static readonly IntPtr NativeMethodInfoPtr_set_mouseWheelScrollSize_Public_set_Void_Single_0;

		// Token: 0x04000DB8 RID: 3512
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollableWidth_Internal_get_Single_0;

		// Token: 0x04000DB9 RID: 3513
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollableHeight_Internal_get_Single_0;

		// Token: 0x04000DBA RID: 3514
		private static readonly IntPtr NativeMethodInfoPtr_get_hasInertia_Private_get_Boolean_0;

		// Token: 0x04000DBB RID: 3515
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollDecelerationRate_Public_get_Single_0;

		// Token: 0x04000DBC RID: 3516
		private static readonly IntPtr NativeMethodInfoPtr_set_scrollDecelerationRate_Public_set_Void_Single_0;

		// Token: 0x04000DBD RID: 3517
		private static readonly IntPtr NativeMethodInfoPtr_get_elasticity_Public_get_Single_0;

		// Token: 0x04000DBE RID: 3518
		private static readonly IntPtr NativeMethodInfoPtr_set_elasticity_Public_set_Void_Single_0;

		// Token: 0x04000DBF RID: 3519
		private static readonly IntPtr NativeMethodInfoPtr_get_touchScrollBehavior_Public_get_TouchScrollBehavior_0;

		// Token: 0x04000DC0 RID: 3520
		private static readonly IntPtr NativeMethodInfoPtr_set_touchScrollBehavior_Public_set_Void_TouchScrollBehavior_0;

		// Token: 0x04000DC1 RID: 3521
		private static readonly IntPtr NativeMethodInfoPtr_get_nestedInteractionKind_Public_get_NestedInteractionKind_0;

		// Token: 0x04000DC2 RID: 3522
		private static readonly IntPtr NativeMethodInfoPtr_set_nestedInteractionKind_Public_set_Void_NestedInteractionKind_0;

		// Token: 0x04000DC3 RID: 3523
		private static readonly IntPtr NativeMethodInfoPtr_set_elasticAnimationIntervalMs_Public_set_Void_Int64_0;

		// Token: 0x04000DC4 RID: 3524
		private static readonly IntPtr NativeMethodInfoPtr_OnHorizontalScrollDragElementChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000DC5 RID: 3525
		private static readonly IntPtr NativeMethodInfoPtr_OnVerticalScrollDragElementChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeMethodInfoPtr_UpdateHorizontalSliderPageSize_Private_Void_0;

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVerticalSliderPageSize_Private_Void_0;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeMethodInfoPtr_UpdateContentViewTransform_Internal_Void_0;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeMethodInfoPtr_ScrollTo_Public_Void_VisualElement_0;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeMethodInfoPtr_GetXDeltaOffset_Private_Single_VisualElement_0;

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeMethodInfoPtr_GetYDeltaOffset_Private_Single_VisualElement_0;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeMethodInfoPtr_GetDeltaDistance_Private_Single_Single_Single_Single_Single_0;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeMethodInfoPtr_get_contentViewport_Public_get_VisualElement_0;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeMethodInfoPtr_set_contentViewport_Private_set_Void_VisualElement_0;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalScroller_Public_get_Scroller_0;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScroller_Private_set_Void_Scroller_0;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalScroller_Public_get_Scroller_0;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalScroller_Private_set_Void_Scroller_0;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ScrollViewMode_0;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeMethodInfoPtr_get_mode_Public_get_ScrollViewMode_0;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeMethodInfoPtr_set_mode_Public_set_Void_ScrollViewMode_0;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeMethodInfoPtr_SetScrollViewMode_Private_Void_ScrollViewMode_0;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeMethodInfoPtr_OnDetachFromPanel_Private_Void_DetachFromPanelEvent_0;

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerCapture_Private_Void_PointerCaptureEvent_0;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerCaptureOut_Private_Void_PointerCaptureOutEvent_0;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000DDE RID: 3550
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleResetLayoutPass_Private_Void_0;

		// Token: 0x04000DDF RID: 3551
		private static readonly IntPtr NativeMethodInfoPtr_ResetLayoutPass_Private_Void_0;

		// Token: 0x04000DE0 RID: 3552
		private static readonly IntPtr NativeMethodInfoPtr_ComputeElasticOffset_Private_Static_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x04000DE1 RID: 3553
		private static readonly IntPtr NativeMethodInfoPtr_ComputeInitialSpringBackVelocity_Private_Void_0;

		// Token: 0x04000DE2 RID: 3554
		private static readonly IntPtr NativeMethodInfoPtr_SpringBack_Private_Void_0;

		// Token: 0x04000DE3 RID: 3555
		private static readonly IntPtr NativeMethodInfoPtr_ApplyScrollInertia_Internal_Void_0;

		// Token: 0x04000DE4 RID: 3556
		private static readonly IntPtr NativeMethodInfoPtr_PostPointerUpAnimation_Private_Void_0;

		// Token: 0x04000DE5 RID: 3557
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Private_Void_PointerDownEvent_0;

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMove_Private_Void_PointerMoveEvent_0;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerCancel_Private_Void_PointerCancelEvent_0;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Private_Void_PointerUpEvent_0;

		// Token: 0x04000DE9 RID: 3561
		private static readonly IntPtr NativeMethodInfoPtr_InitTouchScrolling_Internal_Void_Vector2_0;

		// Token: 0x04000DEA RID: 3562
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTouchScrolling_Internal_TouchScrollingResult_Vector2_0;

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTouchScrolling_Private_Boolean_Vector2_0;

		// Token: 0x04000DEC RID: 3564
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseScrolling_Private_Boolean_Int32_IEventHandler_0;

		// Token: 0x04000DED RID: 3565
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteElasticSpringAnimation_Private_Void_0;

		// Token: 0x04000DEE RID: 3566
		private static readonly IntPtr NativeMethodInfoPtr_AdjustScrollers_Private_Void_0;

		// Token: 0x04000DEF RID: 3567
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScrollers_Internal_Void_Boolean_Boolean_0;

		// Token: 0x04000DF0 RID: 3568
		private static readonly IntPtr NativeMethodInfoPtr_OnScrollersGeometryChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x04000DF1 RID: 3569
		private static readonly IntPtr NativeMethodInfoPtr_OnScrollWheel_Private_Void_WheelEvent_0;

		// Token: 0x04000DF2 RID: 3570
		private static readonly IntPtr NativeMethodInfoPtr_OnRootCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x04000DF3 RID: 3571
		private static readonly IntPtr NativeMethodInfoPtr_ReadSingleLineHeight_Private_Void_0;

		// Token: 0x04000DF4 RID: 3572
		private static readonly IntPtr NativeMethodInfoPtr___ctor_b__117_0_Private_Void_Single_0;

		// Token: 0x04000DF5 RID: 3573
		private static readonly IntPtr NativeMethodInfoPtr___ctor_b__117_1_Private_Void_Single_0;

		// Token: 0x02000177 RID: 375
		public new class UxmlFactory : UxmlFactory<ScrollView, ScrollView.UxmlTraits>
		{
			// Token: 0x060013F4 RID: 5108 RVA: 0x0006092C File Offset: 0x0005EB2C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 642752, RefRangeEnd = 642753, XrefRangeStart = 642749, XrefRangeEnd = 642752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScrollView.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013F5 RID: 5109 RVA: 0x00060977 File Offset: 0x0005EB77
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<ScrollView.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScrollView.UxmlFactory>.NativeClassPtr);
				ScrollView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView.UxmlFactory>.NativeClassPtr, 100665624);
			}

			// Token: 0x060013F6 RID: 5110 RVA: 0x000609AB File Offset: 0x0005EBAB
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000DF6 RID: 3574
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000178 RID: 376
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x060013F7 RID: 5111 RVA: 0x000609B4 File Offset: 0x0005EBB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642753, XrefRangeEnd = 642798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScrollView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013F8 RID: 5112 RVA: 0x00060A50 File Offset: 0x0005EC50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642798, XrefRangeEnd = 642918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScrollView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013F9 RID: 5113 RVA: 0x00060A9C File Offset: 0x0005EC9C
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScrollView>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr);
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ScrollViewMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_ScrollViewMode");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_NestedInteractionKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_NestedInteractionKind");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ShowHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_ShowHorizontal");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ShowVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_ShowVertical");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalScrollerVisibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_HorizontalScrollerVisibility");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_VerticalScrollerVisibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_VerticalScrollerVisibility");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalPageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_HorizontalPageSize");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_VerticalPageSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_VerticalPageSize");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_MouseWheelScrollSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_MouseWheelScrollSize");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_TouchScrollBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_TouchScrollBehavior");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ScrollDecelerationRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_ScrollDecelerationRate");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_Elasticity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_Elasticity");
				ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ElasticAnimationIntervalMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, "m_ElasticAnimationIntervalMs");
				ScrollView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, 100665625);
				ScrollView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScrollView.UxmlTraits>.NativeClassPtr, 100665626);
			}

			// Token: 0x060013FA RID: 5114 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005FD RID: 1533
			// (get) Token: 0x060013FB RID: 5115 RVA: 0x00060BF4 File Offset: 0x0005EDF4
			// (set) Token: 0x060013FC RID: 5116 RVA: 0x00060C28 File Offset: 0x0005EE28
			public unsafe UxmlEnumAttributeDescription<ScrollViewMode> m_ScrollViewMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ScrollViewMode);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<ScrollViewMode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ScrollViewMode), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005FE RID: 1534
			// (get) Token: 0x060013FD RID: 5117 RVA: 0x00060C50 File Offset: 0x0005EE50
			// (set) Token: 0x060013FE RID: 5118 RVA: 0x00060C84 File Offset: 0x0005EE84
			public unsafe UxmlEnumAttributeDescription<ScrollView.NestedInteractionKind> m_NestedInteractionKind
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_NestedInteractionKind);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<ScrollView.NestedInteractionKind>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_NestedInteractionKind), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005FF RID: 1535
			// (get) Token: 0x060013FF RID: 5119 RVA: 0x00060CAC File Offset: 0x0005EEAC
			// (set) Token: 0x06001400 RID: 5120 RVA: 0x00060CE0 File Offset: 0x0005EEE0
			public unsafe UxmlBoolAttributeDescription m_ShowHorizontal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ShowHorizontal);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ShowHorizontal), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000600 RID: 1536
			// (get) Token: 0x06001401 RID: 5121 RVA: 0x00060D08 File Offset: 0x0005EF08
			// (set) Token: 0x06001402 RID: 5122 RVA: 0x00060D3C File Offset: 0x0005EF3C
			public unsafe UxmlBoolAttributeDescription m_ShowVertical
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ShowVertical);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ShowVertical), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000601 RID: 1537
			// (get) Token: 0x06001403 RID: 5123 RVA: 0x00060D64 File Offset: 0x0005EF64
			// (set) Token: 0x06001404 RID: 5124 RVA: 0x00060D98 File Offset: 0x0005EF98
			public unsafe UxmlEnumAttributeDescription<ScrollerVisibility> m_HorizontalScrollerVisibility
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalScrollerVisibility);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<ScrollerVisibility>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalScrollerVisibility), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000602 RID: 1538
			// (get) Token: 0x06001405 RID: 5125 RVA: 0x00060DC0 File Offset: 0x0005EFC0
			// (set) Token: 0x06001406 RID: 5126 RVA: 0x00060DF4 File Offset: 0x0005EFF4
			public unsafe UxmlEnumAttributeDescription<ScrollerVisibility> m_VerticalScrollerVisibility
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_VerticalScrollerVisibility);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<ScrollerVisibility>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_VerticalScrollerVisibility), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000603 RID: 1539
			// (get) Token: 0x06001407 RID: 5127 RVA: 0x00060E1C File Offset: 0x0005F01C
			// (set) Token: 0x06001408 RID: 5128 RVA: 0x00060E50 File Offset: 0x0005F050
			public unsafe UxmlFloatAttributeDescription m_HorizontalPageSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalPageSize);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_HorizontalPageSize), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000604 RID: 1540
			// (get) Token: 0x06001409 RID: 5129 RVA: 0x00060E78 File Offset: 0x0005F078
			// (set) Token: 0x0600140A RID: 5130 RVA: 0x00060EAC File Offset: 0x0005F0AC
			public unsafe UxmlFloatAttributeDescription m_VerticalPageSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_VerticalPageSize);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_VerticalPageSize), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000605 RID: 1541
			// (get) Token: 0x0600140B RID: 5131 RVA: 0x00060ED4 File Offset: 0x0005F0D4
			// (set) Token: 0x0600140C RID: 5132 RVA: 0x00060F08 File Offset: 0x0005F108
			public unsafe UxmlFloatAttributeDescription m_MouseWheelScrollSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_MouseWheelScrollSize);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_MouseWheelScrollSize), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000606 RID: 1542
			// (get) Token: 0x0600140D RID: 5133 RVA: 0x00060F30 File Offset: 0x0005F130
			// (set) Token: 0x0600140E RID: 5134 RVA: 0x00060F64 File Offset: 0x0005F164
			public unsafe UxmlEnumAttributeDescription<ScrollView.TouchScrollBehavior> m_TouchScrollBehavior
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_TouchScrollBehavior);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<ScrollView.TouchScrollBehavior>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_TouchScrollBehavior), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000607 RID: 1543
			// (get) Token: 0x0600140F RID: 5135 RVA: 0x00060F8C File Offset: 0x0005F18C
			// (set) Token: 0x06001410 RID: 5136 RVA: 0x00060FC0 File Offset: 0x0005F1C0
			public unsafe UxmlFloatAttributeDescription m_ScrollDecelerationRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ScrollDecelerationRate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ScrollDecelerationRate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000608 RID: 1544
			// (get) Token: 0x06001411 RID: 5137 RVA: 0x00060FE8 File Offset: 0x0005F1E8
			// (set) Token: 0x06001412 RID: 5138 RVA: 0x0006101C File Offset: 0x0005F21C
			public unsafe UxmlFloatAttributeDescription m_Elasticity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_Elasticity);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlFloatAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_Elasticity), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000609 RID: 1545
			// (get) Token: 0x06001413 RID: 5139 RVA: 0x00061044 File Offset: 0x0005F244
			// (set) Token: 0x06001414 RID: 5140 RVA: 0x00061078 File Offset: 0x0005F278
			public unsafe UxmlLongAttributeDescription m_ElasticAnimationIntervalMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ElasticAnimationIntervalMs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlLongAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScrollView.UxmlTraits.NativeFieldInfoPtr_m_ElasticAnimationIntervalMs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000DF7 RID: 3575
			private static readonly IntPtr NativeFieldInfoPtr_m_ScrollViewMode;

			// Token: 0x04000DF8 RID: 3576
			private static readonly IntPtr NativeFieldInfoPtr_m_NestedInteractionKind;

			// Token: 0x04000DF9 RID: 3577
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowHorizontal;

			// Token: 0x04000DFA RID: 3578
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowVertical;

			// Token: 0x04000DFB RID: 3579
			private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalScrollerVisibility;

			// Token: 0x04000DFC RID: 3580
			private static readonly IntPtr NativeFieldInfoPtr_m_VerticalScrollerVisibility;

			// Token: 0x04000DFD RID: 3581
			private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalPageSize;

			// Token: 0x04000DFE RID: 3582
			private static readonly IntPtr NativeFieldInfoPtr_m_VerticalPageSize;

			// Token: 0x04000DFF RID: 3583
			private static readonly IntPtr NativeFieldInfoPtr_m_MouseWheelScrollSize;

			// Token: 0x04000E00 RID: 3584
			private static readonly IntPtr NativeFieldInfoPtr_m_TouchScrollBehavior;

			// Token: 0x04000E01 RID: 3585
			private static readonly IntPtr NativeFieldInfoPtr_m_ScrollDecelerationRate;

			// Token: 0x04000E02 RID: 3586
			private static readonly IntPtr NativeFieldInfoPtr_m_Elasticity;

			// Token: 0x04000E03 RID: 3587
			private static readonly IntPtr NativeFieldInfoPtr_m_ElasticAnimationIntervalMs;

			// Token: 0x04000E04 RID: 3588
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000E05 RID: 3589
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000179 RID: 377
		public enum TouchScrollBehavior
		{
			// Token: 0x04000E07 RID: 3591
			Unrestricted,
			// Token: 0x04000E08 RID: 3592
			Elastic,
			// Token: 0x04000E09 RID: 3593
			Clamped
		}

		// Token: 0x0200017A RID: 378
		public enum NestedInteractionKind
		{
			// Token: 0x04000E0B RID: 3595
			Default,
			// Token: 0x04000E0C RID: 3596
			StopScrolling,
			// Token: 0x04000E0D RID: 3597
			ForwardScrolling
		}

		// Token: 0x0200017B RID: 379
		public enum TouchScrollingResult
		{
			// Token: 0x04000E0F RID: 3599
			Apply,
			// Token: 0x04000E10 RID: 3600
			Forward,
			// Token: 0x04000E11 RID: 3601
			Block
		}
	}
}
