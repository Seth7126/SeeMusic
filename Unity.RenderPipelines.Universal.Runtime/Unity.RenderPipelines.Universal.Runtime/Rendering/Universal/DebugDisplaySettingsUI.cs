using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000A4 RID: 164
	public class DebugDisplaySettingsUI : Object
	{
		// Token: 0x06000971 RID: 2417 RVA: 0x0002CA08 File Offset: 0x0002AC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728662, XrefRangeEnd = 728695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002CA4C File Offset: 0x0002AC4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 728722, RefRangeEnd = 728723, XrefRangeStart = 728695, XrefRangeEnd = 728722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDebug(DebugDisplaySettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.NativeMethodInfoPtr_RegisterDebug_Public_Void_DebugDisplaySettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0002CAA8 File Offset: 0x0002ACA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 728760, RefRangeEnd = 728762, XrefRangeStart = 728723, XrefRangeEnd = 728760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterDebug()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.NativeMethodInfoPtr_UnregisterDebug_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0002CAEC File Offset: 0x0002ACEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728762, XrefRangeEnd = 728768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Action GetReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.NativeMethodInfoPtr_GetReset_Public_Virtual_Final_New_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0002CB44 File Offset: 0x0002AD44
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugDisplaySettingsUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002CB90 File Offset: 0x0002AD90
		// Note: this type is marked as 'beforefieldinit'.
		static DebugDisplaySettingsUI()
		{
			Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugDisplaySettingsUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr);
			DebugDisplaySettingsUI.NativeFieldInfoPtr_m_DisposablePanels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, "m_DisposablePanels");
			DebugDisplaySettingsUI.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, "m_Settings");
			DebugDisplaySettingsUI.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, 100664291);
			DebugDisplaySettingsUI.NativeMethodInfoPtr_RegisterDebug_Public_Void_DebugDisplaySettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, 100664292);
			DebugDisplaySettingsUI.NativeMethodInfoPtr_UnregisterDebug_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, 100664293);
			DebugDisplaySettingsUI.NativeMethodInfoPtr_GetReset_Public_Virtual_Final_New_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, 100664294);
			DebugDisplaySettingsUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, 100664295);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugDisplaySettingsUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0002CC4C File Offset: 0x0002AE4C
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0002CC80 File Offset: 0x0002AE80
		public unsafe IEnumerable<IDebugDisplaySettingsPanelDisposable> m_DisposablePanels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.NativeFieldInfoPtr_m_DisposablePanels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<IDebugDisplaySettingsPanelDisposable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.NativeFieldInfoPtr_m_DisposablePanels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0002CCA8 File Offset: 0x0002AEA8
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0002CCDC File Offset: 0x0002AEDC
		public unsafe DebugDisplaySettings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeFieldInfoPtr_m_DisposablePanels;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDebug_Public_Void_DebugDisplaySettings_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterDebug_Public_Void_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr_GetReset_Public_Virtual_Final_New_Action_0;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000A5 RID: 165
		[ObfuscatedName("UnityEngine.Rendering.Universal.DebugDisplaySettingsUI/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique : Object
		{
			// Token: 0x0600097C RID: 2428 RVA: 0x0002CD04 File Offset: 0x0002AF04
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600097D RID: 2429 RVA: 0x0002CD50 File Offset: 0x0002AF50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 728646, XrefRangeEnd = 728662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RegisterDebug_b__0(IDebugDisplaySettingsData data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeMethodInfoPtr__RegisterDebug_b__0_Internal_Void_IDebugDisplaySettingsData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600097E RID: 2430 RVA: 0x0002CDAC File Offset: 0x0002AFAC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique()
			{
				Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugDisplaySettingsUI>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr);
				DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeFieldInfoPtr_debugManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr, "debugManager");
				DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeFieldInfoPtr_panels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr, "panels");
				DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr, 100664296);
				DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeMethodInfoPtr__RegisterDebug_b__0_Internal_Void_IDebugDisplaySettingsData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique>.NativeClassPtr, 100664297);
			}

			// Token: 0x0600097F RID: 2431 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700034F RID: 847
			// (get) Token: 0x06000980 RID: 2432 RVA: 0x0002CE28 File Offset: 0x0002B028
			// (set) Token: 0x06000981 RID: 2433 RVA: 0x0002CE5C File Offset: 0x0002B05C
			public unsafe DebugManager debugManager
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeFieldInfoPtr_debugManager);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeFieldInfoPtr_debugManager), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000350 RID: 848
			// (get) Token: 0x06000982 RID: 2434 RVA: 0x0002CE84 File Offset: 0x0002B084
			// (set) Token: 0x06000983 RID: 2435 RVA: 0x0002CEB8 File Offset: 0x0002B0B8
			public unsafe List<IDebugDisplaySettingsPanelDisposable> panels
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeFieldInfoPtr_panels);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IDebugDisplaySettingsPanelDisposable>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugDisplaySettingsUI.ObjectCompilerGeneratedNPrivateSealedDedeLi1IDpaUnique.NativeFieldInfoPtr_panels), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400072C RID: 1836
			private static readonly IntPtr NativeFieldInfoPtr_debugManager;

			// Token: 0x0400072D RID: 1837
			private static readonly IntPtr NativeFieldInfoPtr_panels;

			// Token: 0x0400072E RID: 1838
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400072F RID: 1839
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__0_Internal_Void_IDebugDisplaySettingsData_0;
		}
	}
}
