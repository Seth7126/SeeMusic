using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000205 RID: 517
	public class ContextualMenuPopulateEvent : MouseEventBase<ContextualMenuPopulateEvent>
	{
		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x0007FA34 File Offset: 0x0007DC34
		// (set) Token: 0x06001AD1 RID: 6865 RVA: 0x0007FA8C File Offset: 0x0007DC8C
		public unsafe DropdownMenu menu
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMenuPopulateEvent.NativeMethodInfoPtr_get_menu_Public_get_DropdownMenu_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DropdownMenu>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMenuPopulateEvent.NativeMethodInfoPtr_set_menu_Private_set_Void_DropdownMenu_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x0007FAE8 File Offset: 0x0007DCE8
		// (set) Token: 0x06001AD3 RID: 6867 RVA: 0x0007FB40 File Offset: 0x0007DD40
		public unsafe EventBase triggerEvent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMenuPopulateEvent.NativeMethodInfoPtr_get_triggerEvent_Public_get_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMenuPopulateEvent.NativeMethodInfoPtr_set_triggerEvent_Private_set_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0007FB9C File Offset: 0x0007DD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650868, XrefRangeEnd = 650872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMenuPopulateEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x0007FBEC File Offset: 0x0007DDEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 650875, RefRangeEnd = 650877, XrefRangeStart = 650872, XrefRangeEnd = 650875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMenuPopulateEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0007FC30 File Offset: 0x0007DE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650877, XrefRangeEnd = 650881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualMenuPopulateEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualMenuPopulateEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x0007FC7C File Offset: 0x0007DE7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650881, XrefRangeEnd = 650886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PostDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualMenuPopulateEvent.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x0007FCE0 File Offset: 0x0007DEE0
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualMenuPopulateEvent()
		{
			Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ContextualMenuPopulateEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr);
			ContextualMenuPopulateEvent.NativeFieldInfoPtr_field_Private_DropdownMenu_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, "<menu>k__BackingField");
			ContextualMenuPopulateEvent.NativeFieldInfoPtr_field_Private_EventBase_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, "<triggerEvent>k__BackingField");
			ContextualMenuPopulateEvent.NativeFieldInfoPtr_m_ContextualMenuManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, "m_ContextualMenuManager");
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_get_menu_Public_get_DropdownMenu_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666415);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_set_menu_Private_set_Void_DropdownMenu_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666416);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_get_triggerEvent_Public_get_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666417);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_set_triggerEvent_Private_set_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666418);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666419);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666420);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666421);
			ContextualMenuPopulateEvent.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualMenuPopulateEvent>.NativeClassPtr, 100666422);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x0007FDEC File Offset: 0x0007DFEC
		public ContextualMenuPopulateEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001ADA RID: 6874 RVA: 0x0007FDF8 File Offset: 0x0007DFF8
		// (set) Token: 0x06001ADB RID: 6875 RVA: 0x0007FE2C File Offset: 0x0007E02C
		public unsafe DropdownMenu field_Private_DropdownMenu_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuPopulateEvent.NativeFieldInfoPtr_field_Private_DropdownMenu_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DropdownMenu>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuPopulateEvent.NativeFieldInfoPtr_field_Private_DropdownMenu_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001ADC RID: 6876 RVA: 0x0007FE54 File Offset: 0x0007E054
		// (set) Token: 0x06001ADD RID: 6877 RVA: 0x0007FE88 File Offset: 0x0007E088
		public unsafe EventBase field_Private_EventBase_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuPopulateEvent.NativeFieldInfoPtr_field_Private_EventBase_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuPopulateEvent.NativeFieldInfoPtr_field_Private_EventBase_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x0007FEB0 File Offset: 0x0007E0B0
		// (set) Token: 0x06001ADF RID: 6879 RVA: 0x0007FEE4 File Offset: 0x0007E0E4
		public unsafe ContextualMenuManager m_ContextualMenuManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuPopulateEvent.NativeFieldInfoPtr_m_ContextualMenuManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualMenuManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualMenuPopulateEvent.NativeFieldInfoPtr_m_ContextualMenuManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x00003789 File Offset: 0x00001989
		public static ContextualMenuPopulateEvent GetPooled(EventBase triggerEvent, DropdownMenu menu, IEventHandler target, ContextualMenuManager menuManager)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400127A RID: 4730
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DropdownMenu_0;

		// Token: 0x0400127B RID: 4731
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventBase_0;

		// Token: 0x0400127C RID: 4732
		private static readonly IntPtr NativeFieldInfoPtr_m_ContextualMenuManager;

		// Token: 0x0400127D RID: 4733
		private static readonly IntPtr NativeMethodInfoPtr_get_menu_Public_get_DropdownMenu_0;

		// Token: 0x0400127E RID: 4734
		private static readonly IntPtr NativeMethodInfoPtr_set_menu_Private_set_Void_DropdownMenu_0;

		// Token: 0x0400127F RID: 4735
		private static readonly IntPtr NativeMethodInfoPtr_get_triggerEvent_Public_get_EventBase_0;

		// Token: 0x04001280 RID: 4736
		private static readonly IntPtr NativeMethodInfoPtr_set_triggerEvent_Private_set_Void_EventBase_0;

		// Token: 0x04001281 RID: 4737
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001282 RID: 4738
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001283 RID: 4739
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001284 RID: 4740
		private static readonly IntPtr NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0;
	}
}
