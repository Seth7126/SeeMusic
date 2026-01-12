using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000AA RID: 170
	public class DebugRenderSetup : Object
	{
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0002EFA8 File Offset: 0x0002D1A8
		public unsafe DebugDisplaySettingsMaterial MaterialSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_get_MaterialSettings_Private_get_DebugDisplaySettingsMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsMaterial>(intPtr3) : null;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0002F000 File Offset: 0x0002D200
		public unsafe DebugDisplaySettingsRendering RenderingSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_get_RenderingSettings_Private_get_DebugDisplaySettingsRendering_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsRendering>(intPtr3) : null;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0002F058 File Offset: 0x0002D258
		public unsafe DebugDisplaySettingsLighting LightingSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_get_LightingSettings_Private_get_DebugDisplaySettingsLighting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsLighting>(intPtr3) : null;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0002F0B0 File Offset: 0x0002D2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729051, XrefRangeEnd = 729060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Begin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_Begin_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0002F0F4 File Offset: 0x0002D2F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 729065, RefRangeEnd = 729068, XrefRangeStart = 729060, XrefRangeEnd = 729065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void End()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_End_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0002F138 File Offset: 0x0002D338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729068, XrefRangeEnd = 729080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugRenderSetup(DebugHandler debugHandler, ScriptableRenderContext context, CommandBuffer commandBuffer, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(debugHandler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commandBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr__ctor_Internal_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0002F1D8 File Offset: 0x0002D3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729080, XrefRangeEnd = 729081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DrawingSettings CreateDrawingSettings(DrawingSettings drawingSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref drawingSettings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_CreateDrawingSettings_Internal_DrawingSettings_DrawingSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0002F23C File Offset: 0x0002D43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729081, XrefRangeEnd = 729088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderStateBlock GetRenderStateBlock(RenderStateBlock renderStateBlock)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderStateBlock;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_GetRenderStateBlock_Internal_RenderStateBlock_RenderStateBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002F2A0 File Offset: 0x0002D4A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 729065, RefRangeEnd = 729068, XrefRangeStart = 729065, XrefRangeEnd = 729068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugRenderSetup.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0002F2E4 File Offset: 0x0002D4E4
		// Note: this type is marked as 'beforefieldinit'.
		static DebugRenderSetup()
		{
			Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DebugRenderSetup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr);
			DebugRenderSetup.NativeFieldInfoPtr_m_DebugHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, "m_DebugHandler");
			DebugRenderSetup.NativeFieldInfoPtr_m_Context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, "m_Context");
			DebugRenderSetup.NativeFieldInfoPtr_m_CommandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, "m_CommandBuffer");
			DebugRenderSetup.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, "m_Index");
			DebugRenderSetup.NativeMethodInfoPtr_get_MaterialSettings_Private_get_DebugDisplaySettingsMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664337);
			DebugRenderSetup.NativeMethodInfoPtr_get_RenderingSettings_Private_get_DebugDisplaySettingsRendering_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664338);
			DebugRenderSetup.NativeMethodInfoPtr_get_LightingSettings_Private_get_DebugDisplaySettingsLighting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664339);
			DebugRenderSetup.NativeMethodInfoPtr_Begin_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664340);
			DebugRenderSetup.NativeMethodInfoPtr_End_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664341);
			DebugRenderSetup.NativeMethodInfoPtr__ctor_Internal_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664342);
			DebugRenderSetup.NativeMethodInfoPtr_CreateDrawingSettings_Internal_DrawingSettings_DrawingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664343);
			DebugRenderSetup.NativeMethodInfoPtr_GetRenderStateBlock_Internal_RenderStateBlock_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664344);
			DebugRenderSetup.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugRenderSetup>.NativeClassPtr, 100664345);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DebugRenderSetup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0002F418 File Offset: 0x0002D618
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0002F44C File Offset: 0x0002D64C
		public unsafe DebugHandler m_DebugHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_DebugHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_DebugHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0002F474 File Offset: 0x0002D674
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0002F49C File Offset: 0x0002D69C
		public unsafe ScriptableRenderContext m_Context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_Context);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_Context)) = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0002F4C0 File Offset: 0x0002D6C0
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0002F4F4 File Offset: 0x0002D6F4
		public unsafe CommandBuffer m_CommandBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_CommandBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_CommandBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0002F51C File Offset: 0x0002D71C
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0002F544 File Offset: 0x0002D744
		public unsafe int m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugRenderSetup.NativeFieldInfoPtr_m_Index)) = value;
			}
		}

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugHandler;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeFieldInfoPtr_m_Context;

		// Token: 0x04000782 RID: 1922
		private static readonly IntPtr NativeFieldInfoPtr_m_CommandBuffer;

		// Token: 0x04000783 RID: 1923
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x04000784 RID: 1924
		private static readonly IntPtr NativeMethodInfoPtr_get_MaterialSettings_Private_get_DebugDisplaySettingsMaterial_0;

		// Token: 0x04000785 RID: 1925
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderingSettings_Private_get_DebugDisplaySettingsRendering_0;

		// Token: 0x04000786 RID: 1926
		private static readonly IntPtr NativeMethodInfoPtr_get_LightingSettings_Private_get_DebugDisplaySettingsLighting_0;

		// Token: 0x04000787 RID: 1927
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Private_Void_0;

		// Token: 0x04000788 RID: 1928
		private static readonly IntPtr NativeMethodInfoPtr_End_Private_Void_0;

		// Token: 0x04000789 RID: 1929
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DebugHandler_ScriptableRenderContext_CommandBuffer_Int32_0;

		// Token: 0x0400078A RID: 1930
		private static readonly IntPtr NativeMethodInfoPtr_CreateDrawingSettings_Internal_DrawingSettings_DrawingSettings_0;

		// Token: 0x0400078B RID: 1931
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderStateBlock_Internal_RenderStateBlock_RenderStateBlock_0;

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
