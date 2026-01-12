using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.EventSystems;

namespace UnityEngine.UIElements
{
	// Token: 0x02000094 RID: 148
	public class PanelEventHandler : UIBehaviour
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00034954 File Offset: 0x00032B54
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x000349AC File Offset: 0x00032BAC
		public unsafe virtual IPanel panel
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_get_panel_Public_Virtual_Final_New_get_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1004604, RefRangeEnd = 1004605, XrefRangeStart = 1004575, XrefRangeEnd = 1004604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_set_panel_Public_Virtual_Final_New_set_Void_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00034A08 File Offset: 0x00032C08
		public unsafe GameObject selectableGameObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_get_selectableGameObject_Private_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00034A60 File Offset: 0x00032C60
		public unsafe EventSystem eventSystem
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1004613, RefRangeEnd = 1004622, XrefRangeStart = 1004605, XrefRangeEnd = 1004613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_get_eventSystem_Private_get_EventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventSystem>(intPtr3) : null;
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00034AB8 File Offset: 0x00032CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004622, XrefRangeEnd = 1004623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PanelEventHandler.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00034B08 File Offset: 0x00032D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004623, XrefRangeEnd = 1004624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PanelEventHandler.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00034B58 File Offset: 0x00032D58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1004649, RefRangeEnd = 1004650, XrefRangeStart = 1004624, XrefRangeEnd = 1004649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_RegisterCallbacks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00034B9C File Offset: 0x00032D9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1004675, RefRangeEnd = 1004677, XrefRangeStart = 1004650, XrefRangeEnd = 1004675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_UnregisterCallbacks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00034BE0 File Offset: 0x00032DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004677, XrefRangeEnd = 1004678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnPanelDestroyed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00034C24 File Offset: 0x00032E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004678, XrefRangeEnd = 1004685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnElementFocus(FocusEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnElementFocus_Private_Void_FocusEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00034C80 File Offset: 0x00032E80
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnElementBlur(BlurEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnElementBlur_Private_Void_BlurEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00034CDC File Offset: 0x00032EDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004685, XrefRangeEnd = 1004688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSelect(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnSelect_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00034D38 File Offset: 0x00032F38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004688, XrefRangeEnd = 1004689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDeselect(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnDeselect_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00034D94 File Offset: 0x00032F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004689, XrefRangeEnd = 1004701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPointerMove(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnPointerMove_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00034DF0 File Offset: 0x00032FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004701, XrefRangeEnd = 1004719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPointerUp(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00034E4C File Offset: 0x0003304C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004719, XrefRangeEnd = 1004743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPointerDown(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00034EA8 File Offset: 0x000330A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004743, XrefRangeEnd = 1004769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPointerExit(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnPointerExit_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00034F04 File Offset: 0x00033104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004769, XrefRangeEnd = 1004771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPointerEnter(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnPointerEnter_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00034F60 File Offset: 0x00033160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004771, XrefRangeEnd = 1004786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSubmit(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnSubmit_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00034FBC File Offset: 0x000331BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004786, XrefRangeEnd = 1004801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCancel(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00035018 File Offset: 0x00033218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004801, XrefRangeEnd = 1004811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnMove(AxisEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnMove_Public_Virtual_Final_New_Void_AxisEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00035074 File Offset: 0x00033274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004811, XrefRangeEnd = 1004821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnScroll(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_OnScroll_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x000350D0 File Offset: 0x000332D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004821, XrefRangeEnd = 1004823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(EventBase e, BaseEventData sourceEventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceEventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_SendEvent_Private_Void_EventBase_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00035144 File Offset: 0x00033344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004823, XrefRangeEnd = 1004826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(EventBase e, Event sourceEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_SendEvent_Private_Void_EventBase_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x000351B8 File Offset: 0x000333B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004826, XrefRangeEnd = 1004837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x000351FC File Offset: 0x000333FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004837, XrefRangeEnd = 1004838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00035240 File Offset: 0x00033440
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1004859, RefRangeEnd = 1004864, XrefRangeStart = 1004838, XrefRangeEnd = 1004859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessImguiEvents(bool isSelected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isSelected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_ProcessImguiEvents_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00035294 File Offset: 0x00033494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004864, XrefRangeEnd = 1004867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessKeyboardEvent(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_ProcessKeyboardEvent_Private_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x000352F0 File Offset: 0x000334F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004867, XrefRangeEnd = 1004871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessTabEvent(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_ProcessTabEvent_Private_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0003534C File Offset: 0x0003354C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1004881, RefRangeEnd = 1004883, XrefRangeStart = 1004871, XrefRangeEnd = 1004881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendTabEvent(Event e, int direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_SendTabEvent_Private_Void_Event_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x000353B8 File Offset: 0x000335B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1004897, RefRangeEnd = 1004898, XrefRangeStart = 1004883, XrefRangeEnd = 1004897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendKeyUpEvent(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_SendKeyUpEvent_Private_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00035414 File Offset: 0x00033614
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1004913, RefRangeEnd = 1004915, XrefRangeStart = 1004898, XrefRangeEnd = 1004913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendKeyDownEvent(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_SendKeyDownEvent_Private_Void_Event_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00035470 File Offset: 0x00033670
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1004927, RefRangeEnd = 1004933, XrefRangeStart = 1004915, XrefRangeEnd = 1004927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadPointerData(PanelEventHandler.PointerEvent pe, PointerEventData eventData, PanelEventHandler.PointerEventType eventType = PanelEventHandler.PointerEventType.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pe);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr_ReadPointerData_Private_Boolean_PointerEvent_PointerEventData_PointerEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00035504 File Offset: 0x00033704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004933, XrefRangeEnd = 1004945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PanelEventHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00035550 File Offset: 0x00033750
		// Note: this type is marked as 'beforefieldinit'.
		static PanelEventHandler()
		{
			Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UIElements", "PanelEventHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr);
			PanelEventHandler.NativeFieldInfoPtr_m_Panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, "m_Panel");
			PanelEventHandler.NativeFieldInfoPtr_m_PointerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, "m_PointerEvent");
			PanelEventHandler.NativeFieldInfoPtr_m_Selecting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, "m_Selecting");
			PanelEventHandler.NativeFieldInfoPtr_m_Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, "m_Event");
			PanelEventHandler.NativeFieldInfoPtr_s_Modifiers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, "s_Modifiers");
			PanelEventHandler.NativeMethodInfoPtr_get_panel_Public_Virtual_Final_New_get_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664704);
			PanelEventHandler.NativeMethodInfoPtr_set_panel_Public_Virtual_Final_New_set_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664705);
			PanelEventHandler.NativeMethodInfoPtr_get_selectableGameObject_Private_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664706);
			PanelEventHandler.NativeMethodInfoPtr_get_eventSystem_Private_get_EventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664707);
			PanelEventHandler.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664708);
			PanelEventHandler.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664709);
			PanelEventHandler.NativeMethodInfoPtr_RegisterCallbacks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664710);
			PanelEventHandler.NativeMethodInfoPtr_UnregisterCallbacks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664711);
			PanelEventHandler.NativeMethodInfoPtr_OnPanelDestroyed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664712);
			PanelEventHandler.NativeMethodInfoPtr_OnElementFocus_Private_Void_FocusEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664713);
			PanelEventHandler.NativeMethodInfoPtr_OnElementBlur_Private_Void_BlurEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664714);
			PanelEventHandler.NativeMethodInfoPtr_OnSelect_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664715);
			PanelEventHandler.NativeMethodInfoPtr_OnDeselect_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664716);
			PanelEventHandler.NativeMethodInfoPtr_OnPointerMove_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664717);
			PanelEventHandler.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664718);
			PanelEventHandler.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664719);
			PanelEventHandler.NativeMethodInfoPtr_OnPointerExit_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664720);
			PanelEventHandler.NativeMethodInfoPtr_OnPointerEnter_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664721);
			PanelEventHandler.NativeMethodInfoPtr_OnSubmit_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664722);
			PanelEventHandler.NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664723);
			PanelEventHandler.NativeMethodInfoPtr_OnMove_Public_Virtual_Final_New_Void_AxisEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664724);
			PanelEventHandler.NativeMethodInfoPtr_OnScroll_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664725);
			PanelEventHandler.NativeMethodInfoPtr_SendEvent_Private_Void_EventBase_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664726);
			PanelEventHandler.NativeMethodInfoPtr_SendEvent_Private_Void_EventBase_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664727);
			PanelEventHandler.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664728);
			PanelEventHandler.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664729);
			PanelEventHandler.NativeMethodInfoPtr_ProcessImguiEvents_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664730);
			PanelEventHandler.NativeMethodInfoPtr_ProcessKeyboardEvent_Private_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664731);
			PanelEventHandler.NativeMethodInfoPtr_ProcessTabEvent_Private_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664732);
			PanelEventHandler.NativeMethodInfoPtr_SendTabEvent_Private_Void_Event_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664733);
			PanelEventHandler.NativeMethodInfoPtr_SendKeyUpEvent_Private_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664734);
			PanelEventHandler.NativeMethodInfoPtr_SendKeyDownEvent_Private_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664735);
			PanelEventHandler.NativeMethodInfoPtr_ReadPointerData_Private_Boolean_PointerEvent_PointerEventData_PointerEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664736);
			PanelEventHandler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, 100664737);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0000BF88 File Offset: 0x0000A188
		public PanelEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0003588C File Offset: 0x00033A8C
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x000358C0 File Offset: 0x00033AC0
		public unsafe BaseRuntimePanel m_Panel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_Panel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_Panel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x000358E8 File Offset: 0x00033AE8
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x0003591C File Offset: 0x00033B1C
		public unsafe PanelEventHandler.PointerEvent m_PointerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_PointerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelEventHandler.PointerEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_PointerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00035944 File Offset: 0x00033B44
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0003596C File Offset: 0x00033B6C
		public unsafe bool m_Selecting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_Selecting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_Selecting)) = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00035990 File Offset: 0x00033B90
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x000359C4 File Offset: 0x00033BC4
		public unsafe Event m_Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.NativeFieldInfoPtr_m_Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x000359EC File Offset: 0x00033BEC
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x00035A0A File Offset: 0x00033C0A
		public unsafe static EventModifiers s_Modifiers
		{
			get
			{
				EventModifiers eventModifiers;
				IL2CPP.il2cpp_field_static_get_value(PanelEventHandler.NativeFieldInfoPtr_s_Modifiers, (void*)(&eventModifiers));
				return eventModifiers;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelEventHandler.NativeFieldInfoPtr_s_Modifiers, (void*)(&value));
			}
		}

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeFieldInfoPtr_m_Panel;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeFieldInfoPtr_m_PointerEvent;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeFieldInfoPtr_m_Selecting;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeFieldInfoPtr_m_Event;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeFieldInfoPtr_s_Modifiers;

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeMethodInfoPtr_get_panel_Public_Virtual_Final_New_get_IPanel_0;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeMethodInfoPtr_set_panel_Public_Virtual_Final_New_set_Void_IPanel_0;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeMethodInfoPtr_get_selectableGameObject_Private_get_GameObject_0;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeMethodInfoPtr_get_eventSystem_Private_get_EventSystem_0;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x04000808 RID: 2056
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallbacks_Private_Void_0;

		// Token: 0x04000809 RID: 2057
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacks_Private_Void_0;

		// Token: 0x0400080A RID: 2058
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelDestroyed_Private_Void_0;

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeMethodInfoPtr_OnElementFocus_Private_Void_FocusEvent_0;

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeMethodInfoPtr_OnElementBlur_Private_Void_BlurEvent_0;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeMethodInfoPtr_OnSelect_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeMethodInfoPtr_OnDeselect_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMove_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerExit_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerEnter_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeMethodInfoPtr_OnSubmit_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeMethodInfoPtr_OnMove_Public_Virtual_Final_New_Void_AxisEventData_0;

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeMethodInfoPtr_OnScroll_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Private_Void_EventBase_BaseEventData_0;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Private_Void_EventBase_Event_0;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr_ProcessImguiEvents_Private_Void_Boolean_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr_ProcessKeyboardEvent_Private_Void_Event_0;

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTabEvent_Private_Void_Event_0;

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeMethodInfoPtr_SendTabEvent_Private_Void_Event_Int32_0;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeMethodInfoPtr_SendKeyUpEvent_Private_Void_Event_0;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeMethodInfoPtr_SendKeyDownEvent_Private_Void_Event_0;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeMethodInfoPtr_ReadPointerData_Private_Boolean_PointerEvent_PointerEventData_PointerEventType_0;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000095 RID: 149
		public enum PointerEventType
		{
			// Token: 0x04000825 RID: 2085
			Default,
			// Token: 0x04000826 RID: 2086
			Down,
			// Token: 0x04000827 RID: 2087
			Up
		}

		// Token: 0x02000096 RID: 150
		public class PointerEvent : Object
		{
			// Token: 0x17000364 RID: 868
			// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00035A1C File Offset: 0x00033C1C
			// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00035A6C File Offset: 0x00033C6C
			public unsafe virtual int pointerId
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pointerId_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000365 RID: 869
			// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00035AC0 File Offset: 0x00033CC0
			// (set) Token: 0x06000A5A RID: 2650 RVA: 0x00035B0C File Offset: 0x00033D0C
			public unsafe virtual string pointerType
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pointerType_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pointerType_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000366 RID: 870
			// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00035B68 File Offset: 0x00033D68
			// (set) Token: 0x06000A5C RID: 2652 RVA: 0x00035BB8 File Offset: 0x00033DB8
			public unsafe virtual bool isPrimary
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_isPrimary_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_isPrimary_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000367 RID: 871
			// (get) Token: 0x06000A5D RID: 2653 RVA: 0x00035C0C File Offset: 0x00033E0C
			// (set) Token: 0x06000A5E RID: 2654 RVA: 0x00035C5C File Offset: 0x00033E5C
			public unsafe virtual int button
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_button_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_button_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000368 RID: 872
			// (get) Token: 0x06000A5F RID: 2655 RVA: 0x00035CB0 File Offset: 0x00033EB0
			// (set) Token: 0x06000A60 RID: 2656 RVA: 0x00035D00 File Offset: 0x00033F00
			public unsafe virtual int pressedButtons
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pressedButtons_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pressedButtons_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000369 RID: 873
			// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00035D54 File Offset: 0x00033F54
			// (set) Token: 0x06000A62 RID: 2658 RVA: 0x00035DA4 File Offset: 0x00033FA4
			public unsafe virtual Vector3 position
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_position_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_position_Private_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00035DF8 File Offset: 0x00033FF8
			// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00035E48 File Offset: 0x00034048
			public unsafe virtual Vector3 localPosition
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_localPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_localPosition_Private_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700036B RID: 875
			// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00035E9C File Offset: 0x0003409C
			// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00035EEC File Offset: 0x000340EC
			public unsafe virtual Vector3 deltaPosition
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_deltaPosition_Public_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_deltaPosition_Private_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x06000A67 RID: 2663 RVA: 0x00035F40 File Offset: 0x00034140
			// (set) Token: 0x06000A68 RID: 2664 RVA: 0x00035F90 File Offset: 0x00034190
			public unsafe virtual float deltaTime
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_deltaTime_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 987989, RefRangeEnd = 987990, XrefRangeStart = 987989, XrefRangeEnd = 987990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_deltaTime_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700036D RID: 877
			// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00035FE4 File Offset: 0x000341E4
			// (set) Token: 0x06000A6A RID: 2666 RVA: 0x00036034 File Offset: 0x00034234
			public unsafe virtual int clickCount
			{
				[CallerCount(5)]
				[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_clickCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_clickCount_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700036E RID: 878
			// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00036088 File Offset: 0x00034288
			// (set) Token: 0x06000A6C RID: 2668 RVA: 0x000360D8 File Offset: 0x000342D8
			public unsafe virtual float pressure
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pressure_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 674801, RefRangeEnd = 674802, XrefRangeStart = 674801, XrefRangeEnd = 674802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pressure_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700036F RID: 879
			// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0003612C File Offset: 0x0003432C
			// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0003617C File Offset: 0x0003437C
			public unsafe virtual float tangentialPressure
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_tangentialPressure_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1004515, RefRangeEnd = 1004516, XrefRangeStart = 1004515, XrefRangeEnd = 1004515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_tangentialPressure_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000370 RID: 880
			// (get) Token: 0x06000A6F RID: 2671 RVA: 0x000361D0 File Offset: 0x000343D0
			// (set) Token: 0x06000A70 RID: 2672 RVA: 0x00036220 File Offset: 0x00034420
			public unsafe virtual float altitudeAngle
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_altitudeAngle_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_altitudeAngle_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000371 RID: 881
			// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00036274 File Offset: 0x00034474
			// (set) Token: 0x06000A72 RID: 2674 RVA: 0x000362C4 File Offset: 0x000344C4
			public unsafe virtual float azimuthAngle
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_azimuthAngle_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_azimuthAngle_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000372 RID: 882
			// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00036318 File Offset: 0x00034518
			// (set) Token: 0x06000A74 RID: 2676 RVA: 0x00036368 File Offset: 0x00034568
			public unsafe virtual float twist
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_twist_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_twist_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000373 RID: 883
			// (get) Token: 0x06000A75 RID: 2677 RVA: 0x000363BC File Offset: 0x000345BC
			// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0003640C File Offset: 0x0003460C
			public unsafe virtual Vector2 radius
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_radius_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_radius_Private_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000374 RID: 884
			// (get) Token: 0x06000A77 RID: 2679 RVA: 0x00036460 File Offset: 0x00034660
			// (set) Token: 0x06000A78 RID: 2680 RVA: 0x000364B0 File Offset: 0x000346B0
			public unsafe virtual Vector2 radiusVariance
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_radiusVariance_Public_Virtual_Final_New_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_radiusVariance_Private_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000375 RID: 885
			// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00036504 File Offset: 0x00034704
			// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00036554 File Offset: 0x00034754
			public unsafe virtual EventModifiers modifiers
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_modifiers_Public_Virtual_Final_New_get_EventModifiers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_modifiers_Private_set_Void_EventModifiers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000376 RID: 886
			// (get) Token: 0x06000A7B RID: 2683 RVA: 0x000365A8 File Offset: 0x000347A8
			public unsafe virtual bool shiftKey
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_shiftKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000377 RID: 887
			// (get) Token: 0x06000A7C RID: 2684 RVA: 0x000365F8 File Offset: 0x000347F8
			public unsafe virtual bool ctrlKey
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_ctrlKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000378 RID: 888
			// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00036648 File Offset: 0x00034848
			public unsafe virtual bool commandKey
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_commandKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000379 RID: 889
			// (get) Token: 0x06000A7E RID: 2686 RVA: 0x00036698 File Offset: 0x00034898
			public unsafe virtual bool altKey
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_altKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700037A RID: 890
			// (get) Token: 0x06000A7F RID: 2687 RVA: 0x000366E8 File Offset: 0x000348E8
			public unsafe virtual bool actionKey
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1004516, XrefRangeEnd = 1004518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_actionKey_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A80 RID: 2688 RVA: 0x00036738 File Offset: 0x00034938
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1004574, RefRangeEnd = 1004575, XrefRangeStart = 1004518, XrefRangeEnd = 1004574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Read(PanelEventHandler self, PointerEventData eventData, PanelEventHandler.PointerEventType eventType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_Read_Public_Void_PanelEventHandler_PointerEventData_PointerEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A81 RID: 2689 RVA: 0x000367BC File Offset: 0x000349BC
			[CallerCount(0)]
			public unsafe void SetPosition(Vector3 positionOverride, Vector3 deltaOverride)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref positionOverride;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaOverride;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr_SetPosition_Public_Void_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A82 RID: 2690 RVA: 0x00036824 File Offset: 0x00034A24
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PointerEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A83 RID: 2691 RVA: 0x00036870 File Offset: 0x00034A70
			[CallerCount(0)]
			public unsafe static bool _Read_g__InRange_82_0(int i, int start, int count)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelEventHandler.PointerEvent.NativeMethodInfoPtr__Read_g__InRange_82_0_Internal_Static_Boolean_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A84 RID: 2692 RVA: 0x000368EC File Offset: 0x00034AEC
			// Note: this type is marked as 'beforefieldinit'.
			static PointerEvent()
			{
				Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PanelEventHandler>.NativeClassPtr, "PointerEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr);
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<pointerId>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<pointerType>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<isPrimary>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<button>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<pressedButtons>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<position>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<localPosition>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<deltaPosition>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<deltaTime>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<clickCount>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<pressure>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<tangentialPressure>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<altitudeAngle>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<azimuthAngle>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<twist>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<radius>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<radiusVariance>k__BackingField");
				PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_EventModifiers_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, "<modifiers>k__BackingField");
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664738);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pointerId_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664739);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pointerType_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664740);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pointerType_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664741);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_isPrimary_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664742);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_isPrimary_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664743);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_button_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664744);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_button_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664745);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pressedButtons_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664746);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pressedButtons_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664747);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_position_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664748);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_position_Private_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664749);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_localPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664750);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_localPosition_Private_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664751);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_deltaPosition_Public_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664752);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_deltaPosition_Private_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664753);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_deltaTime_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664754);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_deltaTime_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664755);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_clickCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664756);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_clickCount_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664757);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_pressure_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664758);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_pressure_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664759);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_tangentialPressure_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664760);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_tangentialPressure_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664761);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_altitudeAngle_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664762);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_altitudeAngle_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664763);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_azimuthAngle_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664764);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_azimuthAngle_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664765);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_twist_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664766);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_twist_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664767);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_radius_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664768);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_radius_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664769);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_radiusVariance_Public_Virtual_Final_New_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664770);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_radiusVariance_Private_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664771);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_modifiers_Public_Virtual_Final_New_get_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664772);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_set_modifiers_Private_set_Void_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664773);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_shiftKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664774);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_ctrlKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664775);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_commandKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664776);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_altKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664777);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_get_actionKey_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664778);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_Read_Public_Void_PanelEventHandler_PointerEventData_PointerEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664779);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr_SetPosition_Public_Void_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664780);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664781);
				PanelEventHandler.PointerEvent.NativeMethodInfoPtr__Read_g__InRange_82_0_Internal_Static_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelEventHandler.PointerEvent>.NativeClassPtr, 100664782);
			}

			// Token: 0x06000A85 RID: 2693 RVA: 0x000025B8 File Offset: 0x000007B8
			public PointerEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000352 RID: 850
			// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00036E04 File Offset: 0x00035004
			// (set) Token: 0x06000A87 RID: 2695 RVA: 0x00036E2C File Offset: 0x0003502C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000353 RID: 851
			// (get) Token: 0x06000A88 RID: 2696 RVA: 0x00036E50 File Offset: 0x00035050
			// (set) Token: 0x06000A89 RID: 2697 RVA: 0x00036E79 File Offset: 0x00035079
			public unsafe string field_Private_String_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_String_0);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000354 RID: 852
			// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00036EA0 File Offset: 0x000350A0
			// (set) Token: 0x06000A8B RID: 2699 RVA: 0x00036EC8 File Offset: 0x000350C8
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00036EEC File Offset: 0x000350EC
			// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00036F14 File Offset: 0x00035114
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000356 RID: 854
			// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00036F38 File Offset: 0x00035138
			// (set) Token: 0x06000A8F RID: 2703 RVA: 0x00036F60 File Offset: 0x00035160
			public unsafe int field_Private_Int32_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
				}
			}

			// Token: 0x17000357 RID: 855
			// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00036F84 File Offset: 0x00035184
			// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00036FAC File Offset: 0x000351AC
			public unsafe Vector3 field_Private_Vector3_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
				}
			}

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00036FD0 File Offset: 0x000351D0
			// (set) Token: 0x06000A93 RID: 2707 RVA: 0x00036FF8 File Offset: 0x000351F8
			public unsafe Vector3 field_Private_Vector3_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_1)) = value;
				}
			}

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x06000A94 RID: 2708 RVA: 0x0003701C File Offset: 0x0003521C
			// (set) Token: 0x06000A95 RID: 2709 RVA: 0x00037044 File Offset: 0x00035244
			public unsafe Vector3 field_Private_Vector3_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector3_2)) = value;
				}
			}

			// Token: 0x1700035A RID: 858
			// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00037068 File Offset: 0x00035268
			// (set) Token: 0x06000A97 RID: 2711 RVA: 0x00037090 File Offset: 0x00035290
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x1700035B RID: 859
			// (get) Token: 0x06000A98 RID: 2712 RVA: 0x000370B4 File Offset: 0x000352B4
			// (set) Token: 0x06000A99 RID: 2713 RVA: 0x000370DC File Offset: 0x000352DC
			public unsafe int field_Private_Int32_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
				}
			}

			// Token: 0x1700035C RID: 860
			// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00037100 File Offset: 0x00035300
			// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00037128 File Offset: 0x00035328
			public unsafe float field_Private_Single_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_1)) = value;
				}
			}

			// Token: 0x1700035D RID: 861
			// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0003714C File Offset: 0x0003534C
			// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00037174 File Offset: 0x00035374
			public unsafe float field_Private_Single_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_2)) = value;
				}
			}

			// Token: 0x1700035E RID: 862
			// (get) Token: 0x06000A9E RID: 2718 RVA: 0x00037198 File Offset: 0x00035398
			// (set) Token: 0x06000A9F RID: 2719 RVA: 0x000371C0 File Offset: 0x000353C0
			public unsafe float field_Private_Single_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_3)) = value;
				}
			}

			// Token: 0x1700035F RID: 863
			// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x000371E4 File Offset: 0x000353E4
			// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0003720C File Offset: 0x0003540C
			public unsafe float field_Private_Single_4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_4)) = value;
				}
			}

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00037230 File Offset: 0x00035430
			// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00037258 File Offset: 0x00035458
			public unsafe float field_Private_Single_5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Single_5)) = value;
				}
			}

			// Token: 0x17000361 RID: 865
			// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0003727C File Offset: 0x0003547C
			// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x000372A4 File Offset: 0x000354A4
			public unsafe Vector2 field_Private_Vector2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector2_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
				}
			}

			// Token: 0x17000362 RID: 866
			// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x000372C8 File Offset: 0x000354C8
			// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x000372F0 File Offset: 0x000354F0
			public unsafe Vector2 field_Private_Vector2_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector2_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
				}
			}

			// Token: 0x17000363 RID: 867
			// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00037314 File Offset: 0x00035514
			// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x0003733C File Offset: 0x0003553C
			public unsafe EventModifiers field_Private_EventModifiers_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_EventModifiers_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelEventHandler.PointerEvent.NativeFieldInfoPtr_field_Private_EventModifiers_0)) = value;
				}
			}

			// Token: 0x04000828 RID: 2088
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000829 RID: 2089
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

			// Token: 0x0400082A RID: 2090
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x0400082B RID: 2091
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x0400082C RID: 2092
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

			// Token: 0x0400082D RID: 2093
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

			// Token: 0x0400082E RID: 2094
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_1;

			// Token: 0x0400082F RID: 2095
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_2;

			// Token: 0x04000830 RID: 2096
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04000831 RID: 2097
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

			// Token: 0x04000832 RID: 2098
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

			// Token: 0x04000833 RID: 2099
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

			// Token: 0x04000834 RID: 2100
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

			// Token: 0x04000835 RID: 2101
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

			// Token: 0x04000836 RID: 2102
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

			// Token: 0x04000837 RID: 2103
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

			// Token: 0x04000838 RID: 2104
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

			// Token: 0x04000839 RID: 2105
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventModifiers_0;

			// Token: 0x0400083A RID: 2106
			private static readonly IntPtr NativeMethodInfoPtr_get_pointerId_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x0400083B RID: 2107
			private static readonly IntPtr NativeMethodInfoPtr_set_pointerId_Private_set_Void_Int32_0;

			// Token: 0x0400083C RID: 2108
			private static readonly IntPtr NativeMethodInfoPtr_get_pointerType_Public_Virtual_Final_New_get_String_0;

			// Token: 0x0400083D RID: 2109
			private static readonly IntPtr NativeMethodInfoPtr_set_pointerType_Private_set_Void_String_0;

			// Token: 0x0400083E RID: 2110
			private static readonly IntPtr NativeMethodInfoPtr_get_isPrimary_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x0400083F RID: 2111
			private static readonly IntPtr NativeMethodInfoPtr_set_isPrimary_Private_set_Void_Boolean_0;

			// Token: 0x04000840 RID: 2112
			private static readonly IntPtr NativeMethodInfoPtr_get_button_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x04000841 RID: 2113
			private static readonly IntPtr NativeMethodInfoPtr_set_button_Private_set_Void_Int32_0;

			// Token: 0x04000842 RID: 2114
			private static readonly IntPtr NativeMethodInfoPtr_get_pressedButtons_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x04000843 RID: 2115
			private static readonly IntPtr NativeMethodInfoPtr_set_pressedButtons_Private_set_Void_Int32_0;

			// Token: 0x04000844 RID: 2116
			private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_Virtual_Final_New_get_Vector3_0;

			// Token: 0x04000845 RID: 2117
			private static readonly IntPtr NativeMethodInfoPtr_set_position_Private_set_Void_Vector3_0;

			// Token: 0x04000846 RID: 2118
			private static readonly IntPtr NativeMethodInfoPtr_get_localPosition_Public_Virtual_Final_New_get_Vector3_0;

			// Token: 0x04000847 RID: 2119
			private static readonly IntPtr NativeMethodInfoPtr_set_localPosition_Private_set_Void_Vector3_0;

			// Token: 0x04000848 RID: 2120
			private static readonly IntPtr NativeMethodInfoPtr_get_deltaPosition_Public_Virtual_Final_New_get_Vector3_0;

			// Token: 0x04000849 RID: 2121
			private static readonly IntPtr NativeMethodInfoPtr_set_deltaPosition_Private_set_Void_Vector3_0;

			// Token: 0x0400084A RID: 2122
			private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_Virtual_Final_New_get_Single_0;

			// Token: 0x0400084B RID: 2123
			private static readonly IntPtr NativeMethodInfoPtr_set_deltaTime_Private_set_Void_Single_0;

			// Token: 0x0400084C RID: 2124
			private static readonly IntPtr NativeMethodInfoPtr_get_clickCount_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x0400084D RID: 2125
			private static readonly IntPtr NativeMethodInfoPtr_set_clickCount_Private_set_Void_Int32_0;

			// Token: 0x0400084E RID: 2126
			private static readonly IntPtr NativeMethodInfoPtr_get_pressure_Public_Virtual_Final_New_get_Single_0;

			// Token: 0x0400084F RID: 2127
			private static readonly IntPtr NativeMethodInfoPtr_set_pressure_Private_set_Void_Single_0;

			// Token: 0x04000850 RID: 2128
			private static readonly IntPtr NativeMethodInfoPtr_get_tangentialPressure_Public_Virtual_Final_New_get_Single_0;

			// Token: 0x04000851 RID: 2129
			private static readonly IntPtr NativeMethodInfoPtr_set_tangentialPressure_Private_set_Void_Single_0;

			// Token: 0x04000852 RID: 2130
			private static readonly IntPtr NativeMethodInfoPtr_get_altitudeAngle_Public_Virtual_Final_New_get_Single_0;

			// Token: 0x04000853 RID: 2131
			private static readonly IntPtr NativeMethodInfoPtr_set_altitudeAngle_Private_set_Void_Single_0;

			// Token: 0x04000854 RID: 2132
			private static readonly IntPtr NativeMethodInfoPtr_get_azimuthAngle_Public_Virtual_Final_New_get_Single_0;

			// Token: 0x04000855 RID: 2133
			private static readonly IntPtr NativeMethodInfoPtr_set_azimuthAngle_Private_set_Void_Single_0;

			// Token: 0x04000856 RID: 2134
			private static readonly IntPtr NativeMethodInfoPtr_get_twist_Public_Virtual_Final_New_get_Single_0;

			// Token: 0x04000857 RID: 2135
			private static readonly IntPtr NativeMethodInfoPtr_set_twist_Private_set_Void_Single_0;

			// Token: 0x04000858 RID: 2136
			private static readonly IntPtr NativeMethodInfoPtr_get_radius_Public_Virtual_Final_New_get_Vector2_0;

			// Token: 0x04000859 RID: 2137
			private static readonly IntPtr NativeMethodInfoPtr_set_radius_Private_set_Void_Vector2_0;

			// Token: 0x0400085A RID: 2138
			private static readonly IntPtr NativeMethodInfoPtr_get_radiusVariance_Public_Virtual_Final_New_get_Vector2_0;

			// Token: 0x0400085B RID: 2139
			private static readonly IntPtr NativeMethodInfoPtr_set_radiusVariance_Private_set_Void_Vector2_0;

			// Token: 0x0400085C RID: 2140
			private static readonly IntPtr NativeMethodInfoPtr_get_modifiers_Public_Virtual_Final_New_get_EventModifiers_0;

			// Token: 0x0400085D RID: 2141
			private static readonly IntPtr NativeMethodInfoPtr_set_modifiers_Private_set_Void_EventModifiers_0;

			// Token: 0x0400085E RID: 2142
			private static readonly IntPtr NativeMethodInfoPtr_get_shiftKey_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x0400085F RID: 2143
			private static readonly IntPtr NativeMethodInfoPtr_get_ctrlKey_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000860 RID: 2144
			private static readonly IntPtr NativeMethodInfoPtr_get_commandKey_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000861 RID: 2145
			private static readonly IntPtr NativeMethodInfoPtr_get_altKey_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000862 RID: 2146
			private static readonly IntPtr NativeMethodInfoPtr_get_actionKey_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04000863 RID: 2147
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Void_PanelEventHandler_PointerEventData_PointerEventType_0;

			// Token: 0x04000864 RID: 2148
			private static readonly IntPtr NativeMethodInfoPtr_SetPosition_Public_Void_Vector3_Vector3_0;

			// Token: 0x04000865 RID: 2149
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000866 RID: 2150
			private static readonly IntPtr NativeMethodInfoPtr__Read_g__InRange_82_0_Internal_Static_Boolean_Int32_Int32_Int32_0;
		}
	}
}
