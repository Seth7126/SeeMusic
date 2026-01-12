using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000090 RID: 144
	public class DebugDisplaySettingsPanel : Object
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00028904 File Offset: 0x00026B04
		public unsafe virtual string PanelName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugDisplaySettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0002895C File Offset: 0x00026B5C
		public unsafe virtual Il2CppReferenceArray<DebugUI.Widget> Widgets
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727895, XrefRangeEnd = 727899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsPanel.NativeMethodInfoPtr_get_Widgets_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugUI.Widget>>(intPtr3) : null;
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000289B4 File Offset: 0x00026BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727899, XrefRangeEnd = 727903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddWidget(DebugUI.Widget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsPanel.NativeMethodInfoPtr_AddWidget_Protected_Void_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00028A10 File Offset: 0x00026C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 727903, XrefRangeEnd = 727905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsPanel.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00028A54 File Offset: 0x00026C54
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 727914, RefRangeEnd = 727919, XrefRangeStart = 727905, XrefRangeEnd = 727914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettingsPanel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsPanel.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00028AA0 File Offset: 0x00026CA0
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettingsPanel()
		{
			Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettingsPanel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr);
			DebugDisplaySettingsPanel.NativeFieldInfoPtr_m_Widgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr, "m_Widgets");
			DebugDisplaySettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr, 100664185);
			DebugDisplaySettingsPanel.NativeMethodInfoPtr_get_Widgets_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr, 100664186);
			DebugDisplaySettingsPanel.NativeMethodInfoPtr_AddWidget_Protected_Void_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr, 100664187);
			DebugDisplaySettingsPanel.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr, 100664188);
			DebugDisplaySettingsPanel.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsPanel>.NativeClassPtr, 100664189);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettingsPanel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00028B48 File Offset: 0x00026D48
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00028B7C File Offset: 0x00026D7C
		public unsafe List<DebugUI.Widget> m_Widgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsPanel.NativeFieldInfoPtr_m_Widgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugUI.Widget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsPanel.NativeFieldInfoPtr_m_Widgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeFieldInfoPtr_m_Widgets;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_get_PanelName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_get_Widgets_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Widget_0;

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_AddWidget_Protected_Void_Widget_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400068C RID: 1676
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
