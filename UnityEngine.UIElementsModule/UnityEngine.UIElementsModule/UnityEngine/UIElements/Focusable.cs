using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002E RID: 46
	public class Focusable : CallbackEventHandler
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x0000A7E0 File Offset: 0x000089E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622254, RefRangeEnd = 622255, XrefRangeStart = 622253, XrefRangeEnd = 622254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Focusable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000A82C File Offset: 0x00008A2C
		public unsafe virtual FocusController focusController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Focusable.NativeMethodInfoPtr_get_focusController_Public_Abstract_Virtual_New_get_FocusController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000A890 File Offset: 0x00008A90
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000A8E0 File Offset: 0x00008AE0
		public unsafe bool focusable
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_get_focusable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_set_focusable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000A934 File Offset: 0x00008B34
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000A984 File Offset: 0x00008B84
		public unsafe int tabIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_get_tabIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_set_tabIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000A9D8 File Offset: 0x00008BD8
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000AA28 File Offset: 0x00008C28
		public unsafe bool delegatesFocus
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 622255, RefRangeEnd = 622259, XrefRangeStart = 622255, XrefRangeEnd = 622255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_get_delegatesFocus_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 622262, RefRangeEnd = 622271, XrefRangeStart = 622259, XrefRangeEnd = 622262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_set_delegatesFocus_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000AA7C File Offset: 0x00008C7C
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000AACC File Offset: 0x00008CCC
		public unsafe bool excludeFromFocusRing
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 622271, RefRangeEnd = 622278, XrefRangeStart = 622271, XrefRangeEnd = 622271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_get_excludeFromFocusRing_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 622281, RefRangeEnd = 622285, XrefRangeStart = 622278, XrefRangeEnd = 622281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_set_excludeFromFocusRing_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000AB20 File Offset: 0x00008D20
		public unsafe virtual bool canGrabFocus
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Focusable.NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000AB7C File Offset: 0x00008D7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622292, RefRangeEnd = 622293, XrefRangeStart = 622285, XrefRangeEnd = 622292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Focus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Focusable.NativeMethodInfoPtr_Focus_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000ABCC File Offset: 0x00008DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622293, XrefRangeEnd = 622294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Blur()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Focusable.NativeMethodInfoPtr_Blur_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000AC1C File Offset: 0x00008E1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622295, RefRangeEnd = 622296, XrefRangeStart = 622294, XrefRangeEnd = 622295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BlurImmediately()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_BlurImmediately_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000AC60 File Offset: 0x00008E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622296, XrefRangeEnd = 622301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable GetFocusDelegate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_GetFocusDelegate_Private_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000ACB8 File Offset: 0x00008EB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 622308, RefRangeEnd = 622311, XrefRangeStart = 622301, XrefRangeEnd = 622308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Focusable GetFirstFocusableChild(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_GetFirstFocusableChild_Private_Static_Focusable_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000AD18 File Offset: 0x00008F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622314, RefRangeEnd = 622315, XrefRangeStart = 622311, XrefRangeEnd = 622314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Focusable.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000AD7C File Offset: 0x00008F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622314, RefRangeEnd = 622315, XrefRangeStart = 622314, XrefRangeEnd = 622315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultActionDisabled(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Focusable.NativeMethodInfoPtr_ExecuteDefaultActionDisabled_Internal_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000ADE0 File Offset: 0x00008FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622315, XrefRangeEnd = 622317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Focusable.NativeMethodInfoPtr_ProcessEvent_Private_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000AE3C File Offset: 0x0000903C
		// Note: this type is marked as 'beforefieldinit'.
		static Focusable()
		{
			Il2CppClassPointerStore<Focusable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Focusable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Focusable>.NativeClassPtr);
			Focusable.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Focusable>.NativeClassPtr, "<focusable>k__BackingField");
			Focusable.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Focusable>.NativeClassPtr, "<tabIndex>k__BackingField");
			Focusable.NativeFieldInfoPtr_m_DelegatesFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Focusable>.NativeClassPtr, "m_DelegatesFocus");
			Focusable.NativeFieldInfoPtr_m_ExcludeFromFocusRing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Focusable>.NativeClassPtr, "m_ExcludeFromFocusRing");
			Focusable.NativeFieldInfoPtr_isIMGUIContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Focusable>.NativeClassPtr, "isIMGUIContainer");
			Focusable.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663495);
			Focusable.NativeMethodInfoPtr_get_focusController_Public_Abstract_Virtual_New_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663496);
			Focusable.NativeMethodInfoPtr_get_focusable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663497);
			Focusable.NativeMethodInfoPtr_set_focusable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663498);
			Focusable.NativeMethodInfoPtr_get_tabIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663499);
			Focusable.NativeMethodInfoPtr_set_tabIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663500);
			Focusable.NativeMethodInfoPtr_get_delegatesFocus_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663501);
			Focusable.NativeMethodInfoPtr_set_delegatesFocus_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663502);
			Focusable.NativeMethodInfoPtr_get_excludeFromFocusRing_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663503);
			Focusable.NativeMethodInfoPtr_set_excludeFromFocusRing_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663504);
			Focusable.NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663505);
			Focusable.NativeMethodInfoPtr_Focus_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663506);
			Focusable.NativeMethodInfoPtr_Blur_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663507);
			Focusable.NativeMethodInfoPtr_BlurImmediately_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663508);
			Focusable.NativeMethodInfoPtr_GetFocusDelegate_Private_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663509);
			Focusable.NativeMethodInfoPtr_GetFirstFocusableChild_Private_Static_Focusable_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663510);
			Focusable.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663511);
			Focusable.NativeMethodInfoPtr_ExecuteDefaultActionDisabled_Internal_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663512);
			Focusable.NativeMethodInfoPtr_ProcessEvent_Private_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Focusable>.NativeClassPtr, 100663513);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000B04C File Offset: 0x0000924C
		public Focusable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000B058 File Offset: 0x00009258
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000B080 File Offset: 0x00009280
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000B0A4 File Offset: 0x000092A4
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000B0CC File Offset: 0x000092CC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000B0F0 File Offset: 0x000092F0
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000B118 File Offset: 0x00009318
		public unsafe bool m_DelegatesFocus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_m_DelegatesFocus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_m_DelegatesFocus)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000B13C File Offset: 0x0000933C
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000B164 File Offset: 0x00009364
		public unsafe bool m_ExcludeFromFocusRing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_m_ExcludeFromFocusRing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_m_ExcludeFromFocusRing)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000B188 File Offset: 0x00009388
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000B1B0 File Offset: 0x000093B0
		public unsafe bool isIMGUIContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_isIMGUIContainer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Focusable.NativeFieldInfoPtr_isIMGUIContainer)) = value;
			}
		}

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_m_DelegatesFocus;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_m_ExcludeFromFocusRing;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_isIMGUIContainer;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Public_Abstract_Virtual_New_get_FocusController_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_get_focusable_Public_get_Boolean_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_set_focusable_Public_set_Void_Boolean_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_get_tabIndex_Public_get_Int32_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_set_tabIndex_Public_set_Void_Int32_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_get_delegatesFocus_Public_get_Boolean_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_set_delegatesFocus_Public_set_Void_Boolean_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_get_excludeFromFocusRing_Internal_get_Boolean_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_set_excludeFromFocusRing_Internal_set_Void_Boolean_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_New_get_Boolean_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_Focus_Public_Virtual_New_Void_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_Blur_Public_Virtual_New_Void_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_BlurImmediately_Internal_Void_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_GetFocusDelegate_Private_Focusable_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstFocusableChild_Private_Static_Focusable_VisualElement_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionDisabled_Internal_Virtual_Void_EventBase_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Private_Void_EventBase_0;
	}
}
