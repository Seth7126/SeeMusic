using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000076 RID: 118
	public sealed class SliderHandler : ValueType
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x0001C00C File Offset: 0x0001A20C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090210, RefRangeEnd = 1090211, XrefRangeStart = 1090207, XrefRangeEnd = 1090210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SliderHandler(Rect position, float currentValue, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, GUIStyle thumbExtent = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slider);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(thumb);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref horiz;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(thumbExtent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr__ctor_Public_Void_Rect_Single_Single_Single_Single_GUIStyle_GUIStyle_Boolean_Int32_GUIStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001C12C File Offset: 0x0001A32C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090215, RefRangeEnd = 1090216, XrefRangeStart = 1090211, XrefRangeEnd = 1090215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Handle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_Handle_Public_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001C184 File Offset: 0x0001A384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090216, XrefRangeEnd = 1090292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float OnMouseDown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_OnMouseDown_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001C1DC File Offset: 0x0001A3DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090303, RefRangeEnd = 1090304, XrefRangeStart = 1090292, XrefRangeEnd = 1090303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float OnMouseDrag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_OnMouseDrag_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001C234 File Offset: 0x0001A434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090304, XrefRangeEnd = 1090310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float OnMouseUp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_OnMouseUp_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001C28C File Offset: 0x0001A48C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090358, RefRangeEnd = 1090359, XrefRangeStart = 1090310, XrefRangeEnd = 1090358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float OnRepaint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_OnRepaint_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001C2E4 File Offset: 0x0001A4E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090359, XrefRangeEnd = 1090362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventType CurrentEventType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_CurrentEventType_Private_EventType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001C33C File Offset: 0x0001A53C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090372, RefRangeEnd = 1090373, XrefRangeStart = 1090362, XrefRangeEnd = 1090372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CurrentScrollTroughSide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_CurrentScrollTroughSide_Private_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001C394 File Offset: 0x0001A594
		[CallerCount(0)]
		public unsafe bool IsEmptySlider()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_IsEmptySlider_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001C3EC File Offset: 0x0001A5EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090374, RefRangeEnd = 1090375, XrefRangeStart = 1090373, XrefRangeEnd = 1090374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SupportsPageMovements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_SupportsPageMovements_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001C444 File Offset: 0x0001A644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090379, RefRangeEnd = 1090380, XrefRangeStart = 1090375, XrefRangeEnd = 1090379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float PageMovementValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_PageMovementValue_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001C49C File Offset: 0x0001A69C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090383, RefRangeEnd = 1090384, XrefRangeStart = 1090380, XrefRangeEnd = 1090383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float PageUpMovementBound()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_PageUpMovementBound_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001C4F4 File Offset: 0x0001A6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090384, XrefRangeEnd = 1090385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Event CurrentEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_CurrentEvent_Private_Event_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Event>(intPtr3) : null;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001C550 File Offset: 0x0001A750
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090393, RefRangeEnd = 1090394, XrefRangeStart = 1090385, XrefRangeEnd = 1090393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ValueForCurrentMousePosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ValueForCurrentMousePosition_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001C5A8 File Offset: 0x0001A7A8
		[CallerCount(0)]
		public unsafe float Clamp(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_Clamp_Private_Single_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001C610 File Offset: 0x0001A810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090394, XrefRangeEnd = 1090395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect ThumbSelectionRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ThumbSelectionRect_Private_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001C668 File Offset: 0x0001A868
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090397, RefRangeEnd = 1090398, XrefRangeStart = 1090395, XrefRangeEnd = 1090397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartDraggingWithValue(float dragStartValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragStartValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_StartDraggingWithValue_Private_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001C6C4 File Offset: 0x0001A8C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1090410, RefRangeEnd = 1090414, XrefRangeStart = 1090398, XrefRangeEnd = 1090410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SliderState SliderState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_SliderState_Private_SliderState_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SliderState>(intPtr3) : null;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001C720 File Offset: 0x0001A920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090422, RefRangeEnd = 1090423, XrefRangeStart = 1090414, XrefRangeEnd = 1090422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect ThumbExtRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ThumbExtRect_Private_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001C778 File Offset: 0x0001A978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090423, XrefRangeEnd = 1090424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect ThumbRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ThumbRect_Private_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001C7D0 File Offset: 0x0001A9D0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1090443, RefRangeEnd = 1090450, XrefRangeStart = 1090424, XrefRangeEnd = 1090443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect VerticalThumbRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_VerticalThumbRect_Private_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0001C828 File Offset: 0x0001AA28
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1090468, RefRangeEnd = 1090476, XrefRangeStart = 1090450, XrefRangeEnd = 1090468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect HorizontalThumbRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_HorizontalThumbRect_Private_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001C880 File Offset: 0x0001AA80
		[CallerCount(0)]
		public unsafe float ClampedCurrentValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ClampedCurrentValue_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001C8D8 File Offset: 0x0001AAD8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1090479, RefRangeEnd = 1090483, XrefRangeStart = 1090476, XrefRangeEnd = 1090479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float MousePosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_MousePosition_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001C930 File Offset: 0x0001AB30
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1090492, RefRangeEnd = 1090496, XrefRangeStart = 1090483, XrefRangeEnd = 1090492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ValuesPerPixel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ValuesPerPixel_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001C988 File Offset: 0x0001AB88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1090499, RefRangeEnd = 1090502, XrefRangeStart = 1090496, XrefRangeEnd = 1090499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ThumbSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_ThumbSize_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		[CallerCount(0)]
		public unsafe float MaxValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_MaxValue_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001CA38 File Offset: 0x0001AC38
		[CallerCount(0)]
		public unsafe float MinValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SliderHandler.NativeMethodInfoPtr_MinValue_Private_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001CA90 File Offset: 0x0001AC90
		// Note: this type is marked as 'beforefieldinit'.
		static SliderHandler()
		{
			Il2CppClassPointerStore<SliderHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "SliderHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr);
			SliderHandler.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "position");
			SliderHandler.NativeFieldInfoPtr_currentValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "currentValue");
			SliderHandler.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "size");
			SliderHandler.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "start");
			SliderHandler.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "end");
			SliderHandler.NativeFieldInfoPtr_slider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "slider");
			SliderHandler.NativeFieldInfoPtr_thumb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "thumb");
			SliderHandler.NativeFieldInfoPtr_thumbExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "thumbExtent");
			SliderHandler.NativeFieldInfoPtr_horiz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "horiz");
			SliderHandler.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, "id");
			SliderHandler.NativeMethodInfoPtr__ctor_Public_Void_Rect_Single_Single_Single_Single_GUIStyle_GUIStyle_Boolean_Int32_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663894);
			SliderHandler.NativeMethodInfoPtr_Handle_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663895);
			SliderHandler.NativeMethodInfoPtr_OnMouseDown_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663896);
			SliderHandler.NativeMethodInfoPtr_OnMouseDrag_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663897);
			SliderHandler.NativeMethodInfoPtr_OnMouseUp_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663898);
			SliderHandler.NativeMethodInfoPtr_OnRepaint_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663899);
			SliderHandler.NativeMethodInfoPtr_CurrentEventType_Private_EventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663900);
			SliderHandler.NativeMethodInfoPtr_CurrentScrollTroughSide_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663901);
			SliderHandler.NativeMethodInfoPtr_IsEmptySlider_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663902);
			SliderHandler.NativeMethodInfoPtr_SupportsPageMovements_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663903);
			SliderHandler.NativeMethodInfoPtr_PageMovementValue_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663904);
			SliderHandler.NativeMethodInfoPtr_PageUpMovementBound_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663905);
			SliderHandler.NativeMethodInfoPtr_CurrentEvent_Private_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663906);
			SliderHandler.NativeMethodInfoPtr_ValueForCurrentMousePosition_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663907);
			SliderHandler.NativeMethodInfoPtr_Clamp_Private_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663908);
			SliderHandler.NativeMethodInfoPtr_ThumbSelectionRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663909);
			SliderHandler.NativeMethodInfoPtr_StartDraggingWithValue_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663910);
			SliderHandler.NativeMethodInfoPtr_SliderState_Private_SliderState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663911);
			SliderHandler.NativeMethodInfoPtr_ThumbExtRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663912);
			SliderHandler.NativeMethodInfoPtr_ThumbRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663913);
			SliderHandler.NativeMethodInfoPtr_VerticalThumbRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663914);
			SliderHandler.NativeMethodInfoPtr_HorizontalThumbRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663915);
			SliderHandler.NativeMethodInfoPtr_ClampedCurrentValue_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663916);
			SliderHandler.NativeMethodInfoPtr_MousePosition_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663917);
			SliderHandler.NativeMethodInfoPtr_ValuesPerPixel_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663918);
			SliderHandler.NativeMethodInfoPtr_ThumbSize_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663919);
			SliderHandler.NativeMethodInfoPtr_MaxValue_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663920);
			SliderHandler.NativeMethodInfoPtr_MinValue_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr, 100663921);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001CDB8 File Offset: 0x0001AFB8
		public SliderHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001CDC1 File Offset: 0x0001AFC1
		public SliderHandler()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SliderHandler>.NativeClassPtr))
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0001CDFC File Offset: 0x0001AFFC
		public unsafe Rect position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001CE20 File Offset: 0x0001B020
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x0001CE48 File Offset: 0x0001B048
		public unsafe float currentValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_currentValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_currentValue)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001CE6C File Offset: 0x0001B06C
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0001CE94 File Offset: 0x0001B094
		public unsafe float size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001CEB8 File Offset: 0x0001B0B8
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x0001CEE0 File Offset: 0x0001B0E0
		public unsafe float start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_start)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001CF04 File Offset: 0x0001B104
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0001CF2C File Offset: 0x0001B12C
		public unsafe float end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_end)) = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0001CF50 File Offset: 0x0001B150
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0001CF84 File Offset: 0x0001B184
		public unsafe GUIStyle slider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_slider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_slider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0001CFAC File Offset: 0x0001B1AC
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0001CFE0 File Offset: 0x0001B1E0
		public unsafe GUIStyle thumb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_thumb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_thumb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0001D008 File Offset: 0x0001B208
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0001D03C File Offset: 0x0001B23C
		public unsafe GUIStyle thumbExtent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_thumbExtent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_thumbExtent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0001D064 File Offset: 0x0001B264
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0001D08C File Offset: 0x0001B28C
		public unsafe bool horiz
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_horiz);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_horiz)) = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		public unsafe int id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SliderHandler.NativeFieldInfoPtr_id)) = value;
			}
		}

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeFieldInfoPtr_currentValue;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeFieldInfoPtr_slider;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeFieldInfoPtr_thumb;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeFieldInfoPtr_thumbExtent;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeFieldInfoPtr_horiz;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Rect_Single_Single_Single_Single_GUIStyle_GUIStyle_Boolean_Int32_GUIStyle_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_Handle_Public_Single_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_OnMouseDown_Private_Single_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_OnMouseDrag_Private_Single_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_OnMouseUp_Private_Single_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_OnRepaint_Private_Single_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_CurrentEventType_Private_EventType_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_CurrentScrollTroughSide_Private_Int32_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_IsEmptySlider_Private_Boolean_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_SupportsPageMovements_Private_Boolean_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_PageMovementValue_Private_Single_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_PageUpMovementBound_Private_Single_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_CurrentEvent_Private_Event_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_ValueForCurrentMousePosition_Private_Single_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Private_Single_Single_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_ThumbSelectionRect_Private_Rect_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_StartDraggingWithValue_Private_Void_Single_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_SliderState_Private_SliderState_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_ThumbExtRect_Private_Rect_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_ThumbRect_Private_Rect_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_VerticalThumbRect_Private_Rect_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_HorizontalThumbRect_Private_Rect_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_ClampedCurrentValue_Private_Single_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_MousePosition_Private_Single_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_ValuesPerPixel_Private_Single_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_ThumbSize_Private_Single_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_MaxValue_Private_Single_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_MinValue_Private_Single_0;
	}
}
