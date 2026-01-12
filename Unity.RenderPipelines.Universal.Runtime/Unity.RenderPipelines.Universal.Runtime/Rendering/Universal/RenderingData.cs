using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000173 RID: 371
	public sealed class RenderingData : ValueType
	{
		// Token: 0x06001542 RID: 5442 RVA: 0x0005F114 File Offset: 0x0005D314
		// Note: this type is marked as 'beforefieldinit'.
		static RenderingData()
		{
			Il2CppClassPointerStore<RenderingData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "RenderingData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderingData>.NativeClassPtr);
			RenderingData.NativeFieldInfoPtr_cullResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "cullResults");
			RenderingData.NativeFieldInfoPtr_cameraData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "cameraData");
			RenderingData.NativeFieldInfoPtr_lightData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "lightData");
			RenderingData.NativeFieldInfoPtr_shadowData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "shadowData");
			RenderingData.NativeFieldInfoPtr_postProcessingData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "postProcessingData");
			RenderingData.NativeFieldInfoPtr_supportsDynamicBatching = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "supportsDynamicBatching");
			RenderingData.NativeFieldInfoPtr_perObjectData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "perObjectData");
			RenderingData.NativeFieldInfoPtr_postProcessingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderingData>.NativeClassPtr, "postProcessingEnabled");
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0001105C File Offset: 0x0000F25C
		public RenderingData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0005F1E4 File Offset: 0x0005D3E4
		public RenderingData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderingData>.NativeClassPtr))
		{
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x0005F1F8 File Offset: 0x0005D3F8
		// (set) Token: 0x06001546 RID: 5446 RVA: 0x0005F220 File Offset: 0x0005D420
		public unsafe CullingResults cullResults
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_cullResults);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_cullResults)) = value;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0005F244 File Offset: 0x0005D444
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x0005F276 File Offset: 0x0005D476
		public CameraData cameraData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_cameraData);
				return new CameraData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraData>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_cameraData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CameraData>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x0005F2AC File Offset: 0x0005D4AC
		// (set) Token: 0x0600154A RID: 5450 RVA: 0x0005F2DE File Offset: 0x0005D4DE
		public LightData lightData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_lightData);
				return new LightData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightData>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_lightData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LightData>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x0005F314 File Offset: 0x0005D514
		// (set) Token: 0x0600154C RID: 5452 RVA: 0x0005F346 File Offset: 0x0005D546
		public ShadowData shadowData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_shadowData);
				return new ShadowData(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_shadowData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x0600154D RID: 5453 RVA: 0x0005F37C File Offset: 0x0005D57C
		// (set) Token: 0x0600154E RID: 5454 RVA: 0x0005F3A4 File Offset: 0x0005D5A4
		public unsafe PostProcessingData postProcessingData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_postProcessingData);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_postProcessingData)) = value;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x0005F3C8 File Offset: 0x0005D5C8
		// (set) Token: 0x06001550 RID: 5456 RVA: 0x0005F3F0 File Offset: 0x0005D5F0
		public unsafe bool supportsDynamicBatching
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_supportsDynamicBatching);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_supportsDynamicBatching)) = value;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x0005F414 File Offset: 0x0005D614
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x0005F43C File Offset: 0x0005D63C
		public unsafe PerObjectData perObjectData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_perObjectData);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_perObjectData)) = value;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0005F460 File Offset: 0x0005D660
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x0005F488 File Offset: 0x0005D688
		public unsafe bool postProcessingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_postProcessingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderingData.NativeFieldInfoPtr_postProcessingEnabled)) = value;
			}
		}

		// Token: 0x04000F54 RID: 3924
		private static readonly IntPtr NativeFieldInfoPtr_cullResults;

		// Token: 0x04000F55 RID: 3925
		private static readonly IntPtr NativeFieldInfoPtr_cameraData;

		// Token: 0x04000F56 RID: 3926
		private static readonly IntPtr NativeFieldInfoPtr_lightData;

		// Token: 0x04000F57 RID: 3927
		private static readonly IntPtr NativeFieldInfoPtr_shadowData;

		// Token: 0x04000F58 RID: 3928
		private static readonly IntPtr NativeFieldInfoPtr_postProcessingData;

		// Token: 0x04000F59 RID: 3929
		private static readonly IntPtr NativeFieldInfoPtr_supportsDynamicBatching;

		// Token: 0x04000F5A RID: 3930
		private static readonly IntPtr NativeFieldInfoPtr_perObjectData;

		// Token: 0x04000F5B RID: 3931
		private static readonly IntPtr NativeFieldInfoPtr_postProcessingEnabled;
	}
}
