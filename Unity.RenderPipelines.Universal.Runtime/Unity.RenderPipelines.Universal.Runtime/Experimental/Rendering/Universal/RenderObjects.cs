using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal
{
	// Token: 0x02000009 RID: 9
	public class RenderObjects : ScriptableRendererFeature
	{
		// Token: 0x0600005D RID: 93 RVA: 0x00003D4C File Offset: 0x00001F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720244, XrefRangeEnd = 720265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderObjects.NativeMethodInfoPtr_Create_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003D9C File Offset: 0x00001F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720265, XrefRangeEnd = 720267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderObjects.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003E1C File Offset: 0x0000201C
		[CallerCount(0)]
		public unsafe override bool SupportsNativeRenderPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderObjects.NativeMethodInfoPtr_SupportsNativeRenderPass_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003E78 File Offset: 0x00002078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720267, XrefRangeEnd = 720294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderObjects()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjects.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003EC4 File Offset: 0x000020C4
		// Note: this type is marked as 'beforefieldinit'.
		static RenderObjects()
		{
			Il2CppClassPointerStore<RenderObjects>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Experimental.Rendering.Universal", "RenderObjects");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr);
			RenderObjects.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, "settings");
			RenderObjects.NativeFieldInfoPtr_renderObjectsPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, "renderObjectsPass");
			RenderObjects.NativeMethodInfoPtr_Create_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, 100663346);
			RenderObjects.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, 100663347);
			RenderObjects.NativeMethodInfoPtr_SupportsNativeRenderPass_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, 100663348);
			RenderObjects.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, 100663349);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003F6C File Offset: 0x0000216C
		public RenderObjects(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003F78 File Offset: 0x00002178
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00003FAC File Offset: 0x000021AC
		public unsafe RenderObjects.RenderObjectsSettings settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.NativeFieldInfoPtr_settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderObjects.RenderObjectsSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.NativeFieldInfoPtr_settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003FD4 File Offset: 0x000021D4
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00004008 File Offset: 0x00002208
		public unsafe RenderObjectsPass renderObjectsPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.NativeFieldInfoPtr_renderObjectsPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderObjectsPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.NativeFieldInfoPtr_renderObjectsPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_settings;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_renderObjectsPass;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Void_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_SupportsNativeRenderPass_Internal_Virtual_Boolean_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000A RID: 10
		[Serializable]
		public class RenderObjectsSettings : Object
		{
			// Token: 0x06000067 RID: 103 RVA: 0x00004030 File Offset: 0x00002230
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720219, XrefRangeEnd = 720241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenderObjectsSettings()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjects.RenderObjectsSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000068 RID: 104 RVA: 0x0000407C File Offset: 0x0000227C
			// Note: this type is marked as 'beforefieldinit'.
			static RenderObjectsSettings()
			{
				Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, "RenderObjectsSettings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr);
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_passTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "passTag");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "Event");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_filterSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "filterSettings");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "overrideMaterial");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideMaterialPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "overrideMaterialPassIndex");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideDepthState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "overrideDepthState");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_depthCompareFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "depthCompareFunction");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_enableWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "enableWrite");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_stencilSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "stencilSettings");
				RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_cameraSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, "cameraSettings");
				RenderObjects.RenderObjectsSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects.RenderObjectsSettings>.NativeClassPtr, 100663350);
			}

			// Token: 0x06000069 RID: 105 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public RenderObjectsSettings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600006A RID: 106 RVA: 0x00004184 File Offset: 0x00002384
			// (set) Token: 0x0600006B RID: 107 RVA: 0x000041AD File Offset: 0x000023AD
			public unsafe string passTag
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_passTag);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_passTag), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600006C RID: 108 RVA: 0x000041D4 File Offset: 0x000023D4
			// (set) Token: 0x0600006D RID: 109 RVA: 0x000041FC File Offset: 0x000023FC
			public unsafe RenderPassEvent Event
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_Event);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_Event)) = value;
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600006E RID: 110 RVA: 0x00004220 File Offset: 0x00002420
			// (set) Token: 0x0600006F RID: 111 RVA: 0x00004254 File Offset: 0x00002454
			public unsafe RenderObjects.FilterSettings filterSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_filterSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderObjects.FilterSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_filterSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x06000070 RID: 112 RVA: 0x0000427C File Offset: 0x0000247C
			// (set) Token: 0x06000071 RID: 113 RVA: 0x000042B0 File Offset: 0x000024B0
			public unsafe Material overrideMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000072 RID: 114 RVA: 0x000042D8 File Offset: 0x000024D8
			// (set) Token: 0x06000073 RID: 115 RVA: 0x00004300 File Offset: 0x00002500
			public unsafe int overrideMaterialPassIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideMaterialPassIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideMaterialPassIndex)) = value;
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00004324 File Offset: 0x00002524
			// (set) Token: 0x06000075 RID: 117 RVA: 0x0000434C File Offset: 0x0000254C
			public unsafe bool overrideDepthState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideDepthState);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_overrideDepthState)) = value;
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x06000076 RID: 118 RVA: 0x00004370 File Offset: 0x00002570
			// (set) Token: 0x06000077 RID: 119 RVA: 0x00004398 File Offset: 0x00002598
			public unsafe CompareFunction depthCompareFunction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_depthCompareFunction);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_depthCompareFunction)) = value;
				}
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000078 RID: 120 RVA: 0x000043BC File Offset: 0x000025BC
			// (set) Token: 0x06000079 RID: 121 RVA: 0x000043E4 File Offset: 0x000025E4
			public unsafe bool enableWrite
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_enableWrite);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_enableWrite)) = value;
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x0600007A RID: 122 RVA: 0x00004408 File Offset: 0x00002608
			// (set) Token: 0x0600007B RID: 123 RVA: 0x0000443C File Offset: 0x0000263C
			public unsafe StencilStateData stencilSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_stencilSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StencilStateData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_stencilSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x0600007C RID: 124 RVA: 0x00004464 File Offset: 0x00002664
			// (set) Token: 0x0600007D RID: 125 RVA: 0x00004498 File Offset: 0x00002698
			public unsafe RenderObjects.CustomCameraSettings cameraSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_cameraSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderObjects.CustomCameraSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.RenderObjectsSettings.NativeFieldInfoPtr_cameraSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeFieldInfoPtr_passTag;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeFieldInfoPtr_Event;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeFieldInfoPtr_filterSettings;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeFieldInfoPtr_overrideMaterial;

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeFieldInfoPtr_overrideMaterialPassIndex;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr_overrideDepthState;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeFieldInfoPtr_depthCompareFunction;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeFieldInfoPtr_enableWrite;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeFieldInfoPtr_stencilSettings;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeFieldInfoPtr_cameraSettings;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000B RID: 11
		[Serializable]
		public class FilterSettings : Object
		{
			// Token: 0x0600007E RID: 126 RVA: 0x000044C0 File Offset: 0x000026C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720241, XrefRangeEnd = 720243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FilterSettings()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjects.FilterSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600007F RID: 127 RVA: 0x0000450C File Offset: 0x0000270C
			// Note: this type is marked as 'beforefieldinit'.
			static FilterSettings()
			{
				Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, "FilterSettings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr);
				RenderObjects.FilterSettings.NativeFieldInfoPtr_RenderQueueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr, "RenderQueueType");
				RenderObjects.FilterSettings.NativeFieldInfoPtr_LayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr, "LayerMask");
				RenderObjects.FilterSettings.NativeFieldInfoPtr_PassNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr, "PassNames");
				RenderObjects.FilterSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects.FilterSettings>.NativeClassPtr, 100663351);
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public FilterSettings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x06000081 RID: 129 RVA: 0x00004588 File Offset: 0x00002788
			// (set) Token: 0x06000082 RID: 130 RVA: 0x000045B0 File Offset: 0x000027B0
			public unsafe RenderQueueType RenderQueueType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.FilterSettings.NativeFieldInfoPtr_RenderQueueType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.FilterSettings.NativeFieldInfoPtr_RenderQueueType)) = value;
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x06000083 RID: 131 RVA: 0x000045D4 File Offset: 0x000027D4
			// (set) Token: 0x06000084 RID: 132 RVA: 0x000045FC File Offset: 0x000027FC
			public unsafe LayerMask LayerMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.FilterSettings.NativeFieldInfoPtr_LayerMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.FilterSettings.NativeFieldInfoPtr_LayerMask)) = value;
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000085 RID: 133 RVA: 0x00004620 File Offset: 0x00002820
			// (set) Token: 0x06000086 RID: 134 RVA: 0x00004654 File Offset: 0x00002854
			public unsafe Il2CppStringArray PassNames
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.FilterSettings.NativeFieldInfoPtr_PassNames);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.FilterSettings.NativeFieldInfoPtr_PassNames), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeFieldInfoPtr_RenderQueueType;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeFieldInfoPtr_LayerMask;

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeFieldInfoPtr_PassNames;

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000C RID: 12
		[Serializable]
		public class CustomCameraSettings : Object
		{
			// Token: 0x06000087 RID: 135 RVA: 0x0000467C File Offset: 0x0000287C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 720243, XrefRangeEnd = 720244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CustomCameraSettings()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderObjects.CustomCameraSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000088 RID: 136 RVA: 0x000046C8 File Offset: 0x000028C8
			// Note: this type is marked as 'beforefieldinit'.
			static CustomCameraSettings()
			{
				Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderObjects>.NativeClassPtr, "CustomCameraSettings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr);
				RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_overrideCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr, "overrideCamera");
				RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_restoreCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr, "restoreCamera");
				RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr, "offset");
				RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_cameraFieldOfView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr, "cameraFieldOfView");
				RenderObjects.CustomCameraSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderObjects.CustomCameraSettings>.NativeClassPtr, 100663352);
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public CustomCameraSettings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x0600008A RID: 138 RVA: 0x00004758 File Offset: 0x00002958
			// (set) Token: 0x0600008B RID: 139 RVA: 0x00004780 File Offset: 0x00002980
			public unsafe bool overrideCamera
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_overrideCamera);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_overrideCamera)) = value;
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x0600008C RID: 140 RVA: 0x000047A4 File Offset: 0x000029A4
			// (set) Token: 0x0600008D RID: 141 RVA: 0x000047CC File Offset: 0x000029CC
			public unsafe bool restoreCamera
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_restoreCamera);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_restoreCamera)) = value;
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x0600008E RID: 142 RVA: 0x000047F0 File Offset: 0x000029F0
			// (set) Token: 0x0600008F RID: 143 RVA: 0x00004818 File Offset: 0x00002A18
			public unsafe Vector4 offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000090 RID: 144 RVA: 0x0000483C File Offset: 0x00002A3C
			// (set) Token: 0x06000091 RID: 145 RVA: 0x00004864 File Offset: 0x00002A64
			public unsafe float cameraFieldOfView
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_cameraFieldOfView);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderObjects.CustomCameraSettings.NativeFieldInfoPtr_cameraFieldOfView)) = value;
				}
			}

			// Token: 0x04000069 RID: 105
			private static readonly IntPtr NativeFieldInfoPtr_overrideCamera;

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeFieldInfoPtr_restoreCamera;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeFieldInfoPtr_cameraFieldOfView;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
