using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001C6 RID: 454
	public class DebugUIHandlerWidget : MonoBehaviour
	{
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001587 RID: 5511 RVA: 0x00069054 File Offset: 0x00067254
		// (set) Token: 0x06001588 RID: 5512 RVA: 0x000690AC File Offset: 0x000672AC
		public unsafe DebugUIHandlerWidget parentUIHandler
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_get_parentUIHandler_Public_get_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_set_parentUIHandler_Public_set_Void_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001589 RID: 5513 RVA: 0x00069108 File Offset: 0x00067308
		// (set) Token: 0x0600158A RID: 5514 RVA: 0x00069160 File Offset: 0x00067360
		public unsafe DebugUIHandlerWidget previousUIHandler
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_get_previousUIHandler_Public_get_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_set_previousUIHandler_Public_set_Void_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x0600158B RID: 5515 RVA: 0x000691BC File Offset: 0x000673BC
		// (set) Token: 0x0600158C RID: 5516 RVA: 0x00069214 File Offset: 0x00067414
		public unsafe DebugUIHandlerWidget nextUIHandler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_get_nextUIHandler_Public_get_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_set_nextUIHandler_Public_set_Void_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00069270 File Offset: 0x00067470
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x000692C0 File Offset: 0x000674C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetWidget(DebugUI.Widget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_SetWidget_Internal_Virtual_New_Void_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00069324 File Offset: 0x00067524
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUI.Widget GetWidget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr_GetWidget_Internal_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0006937C File Offset: 0x0006757C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 941469, RefRangeEnd = 941487, XrefRangeStart = 941454, XrefRangeEnd = 941469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CastWidget<T>() where T : DebugUI.Widget
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.MethodInfoStoreGeneric_CastWidget_Protected_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000693CC File Offset: 0x000675CC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromNext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previous);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_OnSelection_Public_Virtual_New_Boolean_Boolean_DebugUIHandlerWidget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00069454 File Offset: 0x00067654
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDeselection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_OnDeselection_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x000694A4 File Offset: 0x000676A4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_OnAction_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x000694F4 File Offset: 0x000676F4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnIncrement(bool fast)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fast;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_OnIncrement_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00069554 File Offset: 0x00067754
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDecrement(bool fast)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fast;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_OnDecrement_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x000695B4 File Offset: 0x000677B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941487, XrefRangeEnd = 941494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DebugUIHandlerWidget Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_Previous_Public_Virtual_New_DebugUIHandlerWidget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x00069618 File Offset: 0x00067818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941494, XrefRangeEnd = 941507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DebugUIHandlerWidget Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerWidget.NativeMethodInfoPtr_Next_Public_Virtual_New_DebugUIHandlerWidget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0006967C File Offset: 0x0006787C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerWidget()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerWidget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x000696C8 File Offset: 0x000678C8
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerWidget()
		{
			Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerWidget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr);
			DebugUIHandlerWidget.NativeFieldInfoPtr_colorDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, "colorDefault");
			DebugUIHandlerWidget.NativeFieldInfoPtr_colorSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, "colorSelected");
			DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, "<parentUIHandler>k__BackingField");
			DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, "<previousUIHandler>k__BackingField");
			DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, "<nextUIHandler>k__BackingField");
			DebugUIHandlerWidget.NativeFieldInfoPtr_m_Widget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, "m_Widget");
			DebugUIHandlerWidget.NativeMethodInfoPtr_get_parentUIHandler_Public_get_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665638);
			DebugUIHandlerWidget.NativeMethodInfoPtr_set_parentUIHandler_Public_set_Void_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665639);
			DebugUIHandlerWidget.NativeMethodInfoPtr_get_previousUIHandler_Public_get_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665640);
			DebugUIHandlerWidget.NativeMethodInfoPtr_set_previousUIHandler_Public_set_Void_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665641);
			DebugUIHandlerWidget.NativeMethodInfoPtr_get_nextUIHandler_Public_get_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665642);
			DebugUIHandlerWidget.NativeMethodInfoPtr_set_nextUIHandler_Public_set_Void_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665643);
			DebugUIHandlerWidget.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665644);
			DebugUIHandlerWidget.NativeMethodInfoPtr_SetWidget_Internal_Virtual_New_Void_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665645);
			DebugUIHandlerWidget.NativeMethodInfoPtr_GetWidget_Internal_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665646);
			DebugUIHandlerWidget.NativeMethodInfoPtr_CastWidget_Protected_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665647);
			DebugUIHandlerWidget.NativeMethodInfoPtr_OnSelection_Public_Virtual_New_Boolean_Boolean_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665648);
			DebugUIHandlerWidget.NativeMethodInfoPtr_OnDeselection_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665649);
			DebugUIHandlerWidget.NativeMethodInfoPtr_OnAction_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665650);
			DebugUIHandlerWidget.NativeMethodInfoPtr_OnIncrement_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665651);
			DebugUIHandlerWidget.NativeMethodInfoPtr_OnDecrement_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665652);
			DebugUIHandlerWidget.NativeMethodInfoPtr_Previous_Public_Virtual_New_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665653);
			DebugUIHandlerWidget.NativeMethodInfoPtr_Next_Public_Virtual_New_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665654);
			DebugUIHandlerWidget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr, 100665655);
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x000022B8 File Offset: 0x000004B8
		public DebugUIHandlerWidget(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x000698D8 File Offset: 0x00067AD8
		// (set) Token: 0x0600159C RID: 5532 RVA: 0x00069900 File Offset: 0x00067B00
		public unsafe Color colorDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_colorDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_colorDefault)) = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x00069924 File Offset: 0x00067B24
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x0006994C File Offset: 0x00067B4C
		public unsafe Color colorSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_colorSelected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_colorSelected)) = value;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x00069970 File Offset: 0x00067B70
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x000699A4 File Offset: 0x00067BA4
		public unsafe DebugUIHandlerWidget field_Private_DebugUIHandlerWidget_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x000699CC File Offset: 0x00067BCC
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x00069A00 File Offset: 0x00067C00
		public unsafe DebugUIHandlerWidget field_Private_DebugUIHandlerWidget_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x00069A28 File Offset: 0x00067C28
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x00069A5C File Offset: 0x00067C5C
		public unsafe DebugUIHandlerWidget field_Private_DebugUIHandlerWidget_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x00069A84 File Offset: 0x00067C84
		// (set) Token: 0x060015A6 RID: 5542 RVA: 0x00069AB8 File Offset: 0x00067CB8
		public unsafe DebugUI.Widget m_Widget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_m_Widget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerWidget.NativeFieldInfoPtr_m_Widget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F81 RID: 3969
		private static readonly IntPtr NativeFieldInfoPtr_colorDefault;

		// Token: 0x04000F82 RID: 3970
		private static readonly IntPtr NativeFieldInfoPtr_colorSelected;

		// Token: 0x04000F83 RID: 3971
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_0;

		// Token: 0x04000F84 RID: 3972
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_1;

		// Token: 0x04000F85 RID: 3973
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DebugUIHandlerWidget_2;

		// Token: 0x04000F86 RID: 3974
		private static readonly IntPtr NativeFieldInfoPtr_m_Widget;

		// Token: 0x04000F87 RID: 3975
		private static readonly IntPtr NativeMethodInfoPtr_get_parentUIHandler_Public_get_DebugUIHandlerWidget_0;

		// Token: 0x04000F88 RID: 3976
		private static readonly IntPtr NativeMethodInfoPtr_set_parentUIHandler_Public_set_Void_DebugUIHandlerWidget_0;

		// Token: 0x04000F89 RID: 3977
		private static readonly IntPtr NativeMethodInfoPtr_get_previousUIHandler_Public_get_DebugUIHandlerWidget_0;

		// Token: 0x04000F8A RID: 3978
		private static readonly IntPtr NativeMethodInfoPtr_set_previousUIHandler_Public_set_Void_DebugUIHandlerWidget_0;

		// Token: 0x04000F8B RID: 3979
		private static readonly IntPtr NativeMethodInfoPtr_get_nextUIHandler_Public_get_DebugUIHandlerWidget_0;

		// Token: 0x04000F8C RID: 3980
		private static readonly IntPtr NativeMethodInfoPtr_set_nextUIHandler_Public_set_Void_DebugUIHandlerWidget_0;

		// Token: 0x04000F8D RID: 3981
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0;

		// Token: 0x04000F8E RID: 3982
		private static readonly IntPtr NativeMethodInfoPtr_SetWidget_Internal_Virtual_New_Void_Widget_0;

		// Token: 0x04000F8F RID: 3983
		private static readonly IntPtr NativeMethodInfoPtr_GetWidget_Internal_Widget_0;

		// Token: 0x04000F90 RID: 3984
		private static readonly IntPtr NativeMethodInfoPtr_CastWidget_Protected_T_0;

		// Token: 0x04000F91 RID: 3985
		private static readonly IntPtr NativeMethodInfoPtr_OnSelection_Public_Virtual_New_Boolean_Boolean_DebugUIHandlerWidget_0;

		// Token: 0x04000F92 RID: 3986
		private static readonly IntPtr NativeMethodInfoPtr_OnDeselection_Public_Virtual_New_Void_0;

		// Token: 0x04000F93 RID: 3987
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Public_Virtual_New_Void_0;

		// Token: 0x04000F94 RID: 3988
		private static readonly IntPtr NativeMethodInfoPtr_OnIncrement_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000F95 RID: 3989
		private static readonly IntPtr NativeMethodInfoPtr_OnDecrement_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000F96 RID: 3990
		private static readonly IntPtr NativeMethodInfoPtr_Previous_Public_Virtual_New_DebugUIHandlerWidget_0;

		// Token: 0x04000F97 RID: 3991
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_New_DebugUIHandlerWidget_0;

		// Token: 0x04000F98 RID: 3992
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001C7 RID: 455
		private sealed class MethodInfoStoreGeneric_CastWidget_Protected_T_0<T>
		{
			// Token: 0x04000F99 RID: 3993
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DebugUIHandlerWidget.NativeMethodInfoPtr_CastWidget_Protected_T_0, Il2CppClassPointerStore<DebugUIHandlerWidget>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
