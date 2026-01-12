using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024A RID: 586
	public class RuntimePanel : BaseRuntimePanel
	{
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x0008B770 File Offset: 0x00089970
		public unsafe virtual PanelSettings panelSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimePanel.NativeMethodInfoPtr_get_panelSettings_Public_Virtual_Final_New_get_PanelSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PanelSettings>(intPtr3) : null;
			}
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x0008B7C8 File Offset: 0x000899C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652807, XrefRangeEnd = 652811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimePanel Create(ScriptableObject ownerObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimePanel.NativeMethodInfoPtr_Create_Public_Static_RuntimePanel_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimePanel>(intPtr3) : null;
			}
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0008B828 File Offset: 0x00089A28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652850, RefRangeEnd = 652851, XrefRangeStart = 652811, XrefRangeEnd = 652850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimePanel(ScriptableObject ownerObject)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimePanel.NativeMethodInfoPtr__ctor_Private_Void_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0008B88C File Offset: 0x00089A8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652851, XrefRangeEnd = 652863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RuntimePanel.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0008B8DC File Offset: 0x00089ADC
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimePanel()
		{
			Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RuntimePanel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr);
			RuntimePanel.NativeFieldInfoPtr_s_EventDispatcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr, "s_EventDispatcher");
			RuntimePanel.NativeFieldInfoPtr_m_PanelSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr, "m_PanelSettings");
			RuntimePanel.NativeMethodInfoPtr_get_panelSettings_Public_Virtual_Final_New_get_PanelSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr, 100666741);
			RuntimePanel.NativeMethodInfoPtr_Create_Public_Static_RuntimePanel_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr, 100666742);
			RuntimePanel.NativeMethodInfoPtr__ctor_Private_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr, 100666743);
			RuntimePanel.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimePanel>.NativeClassPtr, 100666744);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0008B984 File Offset: 0x00089B84
		public RuntimePanel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x0008B990 File Offset: 0x00089B90
		// (set) Token: 0x06001D93 RID: 7571 RVA: 0x0008B9BB File Offset: 0x00089BBB
		public unsafe static EventDispatcher s_EventDispatcher
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RuntimePanel.NativeFieldInfoPtr_s_EventDispatcher, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RuntimePanel.NativeFieldInfoPtr_s_EventDispatcher, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x0008B9D0 File Offset: 0x00089BD0
		// (set) Token: 0x06001D95 RID: 7573 RVA: 0x0008BA04 File Offset: 0x00089C04
		public unsafe PanelSettings m_PanelSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimePanel.NativeFieldInfoPtr_m_PanelSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimePanel.NativeFieldInfoPtr_m_PanelSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400144A RID: 5194
		private static readonly IntPtr NativeFieldInfoPtr_s_EventDispatcher;

		// Token: 0x0400144B RID: 5195
		private static readonly IntPtr NativeFieldInfoPtr_m_PanelSettings;

		// Token: 0x0400144C RID: 5196
		private static readonly IntPtr NativeMethodInfoPtr_get_panelSettings_Public_Virtual_Final_New_get_PanelSettings_0;

		// Token: 0x0400144D RID: 5197
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_RuntimePanel_ScriptableObject_0;

		// Token: 0x0400144E RID: 5198
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_ScriptableObject_0;

		// Token: 0x0400144F RID: 5199
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;
	}
}
