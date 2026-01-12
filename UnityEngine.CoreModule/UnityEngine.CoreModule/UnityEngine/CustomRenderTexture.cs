using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x020004C7 RID: 1223
	public sealed class CustomRenderTexture : RenderTexture
	{
		// Token: 0x0600172B RID: 5931 RVA: 0x000422C0 File Offset: 0x000404C0
		// Note: this type is marked as 'beforefieldinit'.
		static CustomRenderTexture()
		{
			Il2CppClassPointerStore<CustomRenderTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "CustomRenderTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomRenderTexture>.NativeClassPtr);
			CustomRenderTexture.Internal_CreateCustomRenderTextureDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.Internal_CreateCustomRenderTextureDelegate>("UnityEngine.CustomRenderTexture::Internal_CreateCustomRenderTexture");
			CustomRenderTexture.TriggerUpdateDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.TriggerUpdateDelegate>("UnityEngine.CustomRenderTexture::TriggerUpdate");
			CustomRenderTexture.TriggerInitializationDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.TriggerInitializationDelegate>("UnityEngine.CustomRenderTexture::TriggerInitialization");
			CustomRenderTexture.ClearUpdateZonesDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.ClearUpdateZonesDelegate>("UnityEngine.CustomRenderTexture::ClearUpdateZones");
			CustomRenderTexture.get_materialDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_materialDelegate>("UnityEngine.CustomRenderTexture::get_material");
			CustomRenderTexture.set_materialDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_materialDelegate>("UnityEngine.CustomRenderTexture::set_material");
			CustomRenderTexture.get_initializationMaterialDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_initializationMaterialDelegate>("UnityEngine.CustomRenderTexture::get_initializationMaterial");
			CustomRenderTexture.set_initializationMaterialDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_initializationMaterialDelegate>("UnityEngine.CustomRenderTexture::set_initializationMaterial");
			CustomRenderTexture.get_initializationTextureDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_initializationTextureDelegate>("UnityEngine.CustomRenderTexture::get_initializationTexture");
			CustomRenderTexture.set_initializationTextureDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_initializationTextureDelegate>("UnityEngine.CustomRenderTexture::set_initializationTexture");
			CustomRenderTexture.GetUpdateZonesInternalDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.GetUpdateZonesInternalDelegate>("UnityEngine.CustomRenderTexture::GetUpdateZonesInternal");
			CustomRenderTexture.SetUpdateZonesInternalDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.SetUpdateZonesInternalDelegate>("UnityEngine.CustomRenderTexture::SetUpdateZonesInternal");
			CustomRenderTexture.GetDoubleBufferRenderTextureDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.GetDoubleBufferRenderTextureDelegate>("UnityEngine.CustomRenderTexture::GetDoubleBufferRenderTexture");
			CustomRenderTexture.EnsureDoubleBufferConsistencyDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.EnsureDoubleBufferConsistencyDelegate>("UnityEngine.CustomRenderTexture::EnsureDoubleBufferConsistency");
			CustomRenderTexture.get_initializationSourceDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_initializationSourceDelegate>("UnityEngine.CustomRenderTexture::get_initializationSource");
			CustomRenderTexture.set_initializationSourceDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_initializationSourceDelegate>("UnityEngine.CustomRenderTexture::set_initializationSource");
			CustomRenderTexture.get_updateModeDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_updateModeDelegate>("UnityEngine.CustomRenderTexture::get_updateMode");
			CustomRenderTexture.set_updateModeDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_updateModeDelegate>("UnityEngine.CustomRenderTexture::set_updateMode");
			CustomRenderTexture.get_initializationModeDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_initializationModeDelegate>("UnityEngine.CustomRenderTexture::get_initializationMode");
			CustomRenderTexture.set_initializationModeDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_initializationModeDelegate>("UnityEngine.CustomRenderTexture::set_initializationMode");
			CustomRenderTexture.get_updateZoneSpaceDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_updateZoneSpaceDelegate>("UnityEngine.CustomRenderTexture::get_updateZoneSpace");
			CustomRenderTexture.set_updateZoneSpaceDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_updateZoneSpaceDelegate>("UnityEngine.CustomRenderTexture::set_updateZoneSpace");
			CustomRenderTexture.get_shaderPassDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_shaderPassDelegate>("UnityEngine.CustomRenderTexture::get_shaderPass");
			CustomRenderTexture.set_shaderPassDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_shaderPassDelegate>("UnityEngine.CustomRenderTexture::set_shaderPass");
			CustomRenderTexture.get_cubemapFaceMaskDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_cubemapFaceMaskDelegate>("UnityEngine.CustomRenderTexture::get_cubemapFaceMask");
			CustomRenderTexture.set_cubemapFaceMaskDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_cubemapFaceMaskDelegate>("UnityEngine.CustomRenderTexture::set_cubemapFaceMask");
			CustomRenderTexture.get_doubleBufferedDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_doubleBufferedDelegate>("UnityEngine.CustomRenderTexture::get_doubleBuffered");
			CustomRenderTexture.set_doubleBufferedDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_doubleBufferedDelegate>("UnityEngine.CustomRenderTexture::set_doubleBuffered");
			CustomRenderTexture.get_wrapUpdateZonesDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_wrapUpdateZonesDelegate>("UnityEngine.CustomRenderTexture::get_wrapUpdateZones");
			CustomRenderTexture.set_wrapUpdateZonesDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_wrapUpdateZonesDelegate>("UnityEngine.CustomRenderTexture::set_wrapUpdateZones");
			CustomRenderTexture.get_updatePeriodDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_updatePeriodDelegate>("UnityEngine.CustomRenderTexture::get_updatePeriod");
			CustomRenderTexture.set_updatePeriodDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_updatePeriodDelegate>("UnityEngine.CustomRenderTexture::set_updatePeriod");
			CustomRenderTexture.get_initializationColor_InjectedDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.get_initializationColor_InjectedDelegate>("UnityEngine.CustomRenderTexture::get_initializationColor_Injected");
			CustomRenderTexture.set_initializationColor_InjectedDelegateField = IL2CPP.ResolveICall<CustomRenderTexture.set_initializationColor_InjectedDelegate>("UnityEngine.CustomRenderTexture::set_initializationColor_Injected");
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x000424EE File Offset: 0x000406EE
		public CustomRenderTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x000424F7 File Offset: 0x000406F7
		public static void Internal_CreateCustomRenderTexture(CustomRenderTexture rt)
		{
			CustomRenderTexture.Internal_CreateCustomRenderTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtr(rt));
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x0004250C File Offset: 0x0004070C
		public void TriggerUpdate(int count)
		{
			CustomRenderTexture.TriggerUpdateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), count);
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00042522 File Offset: 0x00040722
		public void Update(int count)
		{
			CustomRenderTextureManager.InvokeTriggerUpdate(this, count);
			this.TriggerUpdate(count);
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00042535 File Offset: 0x00040735
		public void Update()
		{
			this.Update(1);
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00042540 File Offset: 0x00040740
		public void TriggerInitialization()
		{
			CustomRenderTexture.TriggerInitializationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00042552 File Offset: 0x00040752
		public void Initialize()
		{
			this.TriggerInitialization();
			CustomRenderTextureManager.InvokeTriggerInitialize(this);
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00042563 File Offset: 0x00040763
		public void ClearUpdateZones()
		{
			CustomRenderTexture.ClearUpdateZonesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x00042578 File Offset: 0x00040778
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x000425AD File Offset: 0x000407AD
		public Material material
		{
			get
			{
				IntPtr intPtr = CustomRenderTexture.get_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				CustomRenderTexture.set_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x000425C8 File Offset: 0x000407C8
		// (set) Token: 0x06001737 RID: 5943 RVA: 0x000425FD File Offset: 0x000407FD
		public Material initializationMaterial
		{
			get
			{
				IntPtr intPtr = CustomRenderTexture.get_initializationMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				CustomRenderTexture.set_initializationMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x00042618 File Offset: 0x00040818
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x0004264D File Offset: 0x0004084D
		public Texture initializationTexture
		{
			get
			{
				IntPtr intPtr = CustomRenderTexture.get_initializationTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				CustomRenderTexture.set_initializationTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x00042668 File Offset: 0x00040868
		public void GetUpdateZonesInternal(Object updateZones)
		{
			CustomRenderTexture.GetUpdateZonesInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(updateZones));
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x00042683 File Offset: 0x00040883
		public void GetUpdateZones(List<CustomRenderTextureUpdateZone> updateZones)
		{
			this.GetUpdateZonesInternal(updateZones);
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x0004268E File Offset: 0x0004088E
		public void SetUpdateZonesInternal(Il2CppStructArray<CustomRenderTextureUpdateZone> updateZones)
		{
			CustomRenderTexture.SetUpdateZonesInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(updateZones));
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x000426AC File Offset: 0x000408AC
		public RenderTexture GetDoubleBufferRenderTexture()
		{
			IntPtr intPtr = CustomRenderTexture.GetDoubleBufferRenderTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x000426E1 File Offset: 0x000408E1
		public void EnsureDoubleBufferConsistency()
		{
			CustomRenderTexture.EnsureDoubleBufferConsistencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x000426F4 File Offset: 0x000408F4
		public void SetUpdateZones(Il2CppStructArray<CustomRenderTextureUpdateZone> updateZones)
		{
			bool flag = updateZones == null;
			if (flag)
			{
				throw new ArgumentNullException("updateZones");
			}
			this.SetUpdateZonesInternal(updateZones);
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x0004271D File Offset: 0x0004091D
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x0004272F File Offset: 0x0004092F
		public CustomRenderTextureInitializationSource initializationSource
		{
			get
			{
				return CustomRenderTexture.get_initializationSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_initializationSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001742 RID: 5954 RVA: 0x00042748 File Offset: 0x00040948
		// (set) Token: 0x06001743 RID: 5955 RVA: 0x0004275E File Offset: 0x0004095E
		public Color initializationColor
		{
			get
			{
				Color color;
				this.get_initializationColor_Injected(out color);
				return color;
			}
			set
			{
				this.set_initializationColor_Injected(ref value);
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001744 RID: 5956 RVA: 0x00042768 File Offset: 0x00040968
		// (set) Token: 0x06001745 RID: 5957 RVA: 0x0004277A File Offset: 0x0004097A
		public CustomRenderTextureUpdateMode updateMode
		{
			get
			{
				return CustomRenderTexture.get_updateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_updateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00042790 File Offset: 0x00040990
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x000427A2 File Offset: 0x000409A2
		public CustomRenderTextureUpdateMode initializationMode
		{
			get
			{
				return CustomRenderTexture.get_initializationModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_initializationModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x000427B8 File Offset: 0x000409B8
		// (set) Token: 0x06001749 RID: 5961 RVA: 0x000427CA File Offset: 0x000409CA
		public CustomRenderTextureUpdateZoneSpace updateZoneSpace
		{
			get
			{
				return CustomRenderTexture.get_updateZoneSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_updateZoneSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x000427E0 File Offset: 0x000409E0
		// (set) Token: 0x0600174B RID: 5963 RVA: 0x000427F2 File Offset: 0x000409F2
		public int shaderPass
		{
			get
			{
				return CustomRenderTexture.get_shaderPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_shaderPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x00042808 File Offset: 0x00040A08
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x0004281A File Offset: 0x00040A1A
		public uint cubemapFaceMask
		{
			get
			{
				return CustomRenderTexture.get_cubemapFaceMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_cubemapFaceMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600174E RID: 5966 RVA: 0x00042830 File Offset: 0x00040A30
		// (set) Token: 0x0600174F RID: 5967 RVA: 0x00042842 File Offset: 0x00040A42
		public bool doubleBuffered
		{
			get
			{
				return CustomRenderTexture.get_doubleBufferedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_doubleBufferedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x00042858 File Offset: 0x00040A58
		// (set) Token: 0x06001751 RID: 5969 RVA: 0x0004286A File Offset: 0x00040A6A
		public bool wrapUpdateZones
		{
			get
			{
				return CustomRenderTexture.get_wrapUpdateZonesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_wrapUpdateZonesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001752 RID: 5970 RVA: 0x00042880 File Offset: 0x00040A80
		// (set) Token: 0x06001753 RID: 5971 RVA: 0x00042892 File Offset: 0x00040A92
		public float updatePeriod
		{
			get
			{
				return CustomRenderTexture.get_updatePeriodDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CustomRenderTexture.set_updatePeriodDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000428A8 File Offset: 0x00040AA8
		public void get_initializationColor_Injected(out Color ret)
		{
			CustomRenderTexture.get_initializationColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000428BE File Offset: 0x00040ABE
		public void set_initializationColor_Injected(ref Color value)
		{
			CustomRenderTexture.set_initializationColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000CD9 RID: 3289
		private static readonly CustomRenderTexture.Internal_CreateCustomRenderTextureDelegate Internal_CreateCustomRenderTextureDelegateField;

		// Token: 0x04000CDA RID: 3290
		private static readonly CustomRenderTexture.TriggerUpdateDelegate TriggerUpdateDelegateField;

		// Token: 0x04000CDB RID: 3291
		private static readonly CustomRenderTexture.TriggerInitializationDelegate TriggerInitializationDelegateField;

		// Token: 0x04000CDC RID: 3292
		private static readonly CustomRenderTexture.ClearUpdateZonesDelegate ClearUpdateZonesDelegateField;

		// Token: 0x04000CDD RID: 3293
		private static readonly CustomRenderTexture.get_materialDelegate get_materialDelegateField;

		// Token: 0x04000CDE RID: 3294
		private static readonly CustomRenderTexture.set_materialDelegate set_materialDelegateField;

		// Token: 0x04000CDF RID: 3295
		private static readonly CustomRenderTexture.get_initializationMaterialDelegate get_initializationMaterialDelegateField;

		// Token: 0x04000CE0 RID: 3296
		private static readonly CustomRenderTexture.set_initializationMaterialDelegate set_initializationMaterialDelegateField;

		// Token: 0x04000CE1 RID: 3297
		private static readonly CustomRenderTexture.get_initializationTextureDelegate get_initializationTextureDelegateField;

		// Token: 0x04000CE2 RID: 3298
		private static readonly CustomRenderTexture.set_initializationTextureDelegate set_initializationTextureDelegateField;

		// Token: 0x04000CE3 RID: 3299
		private static readonly CustomRenderTexture.GetUpdateZonesInternalDelegate GetUpdateZonesInternalDelegateField;

		// Token: 0x04000CE4 RID: 3300
		private static readonly CustomRenderTexture.SetUpdateZonesInternalDelegate SetUpdateZonesInternalDelegateField;

		// Token: 0x04000CE5 RID: 3301
		private static readonly CustomRenderTexture.GetDoubleBufferRenderTextureDelegate GetDoubleBufferRenderTextureDelegateField;

		// Token: 0x04000CE6 RID: 3302
		private static readonly CustomRenderTexture.EnsureDoubleBufferConsistencyDelegate EnsureDoubleBufferConsistencyDelegateField;

		// Token: 0x04000CE7 RID: 3303
		private static readonly CustomRenderTexture.get_initializationSourceDelegate get_initializationSourceDelegateField;

		// Token: 0x04000CE8 RID: 3304
		private static readonly CustomRenderTexture.set_initializationSourceDelegate set_initializationSourceDelegateField;

		// Token: 0x04000CE9 RID: 3305
		private static readonly CustomRenderTexture.get_updateModeDelegate get_updateModeDelegateField;

		// Token: 0x04000CEA RID: 3306
		private static readonly CustomRenderTexture.set_updateModeDelegate set_updateModeDelegateField;

		// Token: 0x04000CEB RID: 3307
		private static readonly CustomRenderTexture.get_initializationModeDelegate get_initializationModeDelegateField;

		// Token: 0x04000CEC RID: 3308
		private static readonly CustomRenderTexture.set_initializationModeDelegate set_initializationModeDelegateField;

		// Token: 0x04000CED RID: 3309
		private static readonly CustomRenderTexture.get_updateZoneSpaceDelegate get_updateZoneSpaceDelegateField;

		// Token: 0x04000CEE RID: 3310
		private static readonly CustomRenderTexture.set_updateZoneSpaceDelegate set_updateZoneSpaceDelegateField;

		// Token: 0x04000CEF RID: 3311
		private static readonly CustomRenderTexture.get_shaderPassDelegate get_shaderPassDelegateField;

		// Token: 0x04000CF0 RID: 3312
		private static readonly CustomRenderTexture.set_shaderPassDelegate set_shaderPassDelegateField;

		// Token: 0x04000CF1 RID: 3313
		private static readonly CustomRenderTexture.get_cubemapFaceMaskDelegate get_cubemapFaceMaskDelegateField;

		// Token: 0x04000CF2 RID: 3314
		private static readonly CustomRenderTexture.set_cubemapFaceMaskDelegate set_cubemapFaceMaskDelegateField;

		// Token: 0x04000CF3 RID: 3315
		private static readonly CustomRenderTexture.get_doubleBufferedDelegate get_doubleBufferedDelegateField;

		// Token: 0x04000CF4 RID: 3316
		private static readonly CustomRenderTexture.set_doubleBufferedDelegate set_doubleBufferedDelegateField;

		// Token: 0x04000CF5 RID: 3317
		private static readonly CustomRenderTexture.get_wrapUpdateZonesDelegate get_wrapUpdateZonesDelegateField;

		// Token: 0x04000CF6 RID: 3318
		private static readonly CustomRenderTexture.set_wrapUpdateZonesDelegate set_wrapUpdateZonesDelegateField;

		// Token: 0x04000CF7 RID: 3319
		private static readonly CustomRenderTexture.get_updatePeriodDelegate get_updatePeriodDelegateField;

		// Token: 0x04000CF8 RID: 3320
		private static readonly CustomRenderTexture.set_updatePeriodDelegate set_updatePeriodDelegateField;

		// Token: 0x04000CF9 RID: 3321
		private static readonly CustomRenderTexture.get_initializationColor_InjectedDelegate get_initializationColor_InjectedDelegateField;

		// Token: 0x04000CFA RID: 3322
		private static readonly CustomRenderTexture.set_initializationColor_InjectedDelegate set_initializationColor_InjectedDelegateField;

		// Token: 0x020004C8 RID: 1224
		// (Invoke) Token: 0x06001757 RID: 5975
		private delegate void Internal_CreateCustomRenderTextureDelegate(IntPtr rt);

		// Token: 0x020004C9 RID: 1225
		// (Invoke) Token: 0x06001759 RID: 5977
		private delegate void TriggerUpdateDelegate(IntPtr @this, int count);

		// Token: 0x020004CA RID: 1226
		// (Invoke) Token: 0x0600175B RID: 5979
		private delegate void TriggerInitializationDelegate(IntPtr @this);

		// Token: 0x020004CB RID: 1227
		// (Invoke) Token: 0x0600175D RID: 5981
		private delegate void ClearUpdateZonesDelegate(IntPtr @this);

		// Token: 0x020004CC RID: 1228
		// (Invoke) Token: 0x0600175F RID: 5983
		private delegate IntPtr get_materialDelegate(IntPtr @this);

		// Token: 0x020004CD RID: 1229
		// (Invoke) Token: 0x06001761 RID: 5985
		private delegate void set_materialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020004CE RID: 1230
		// (Invoke) Token: 0x06001763 RID: 5987
		private delegate IntPtr get_initializationMaterialDelegate(IntPtr @this);

		// Token: 0x020004CF RID: 1231
		// (Invoke) Token: 0x06001765 RID: 5989
		private delegate void set_initializationMaterialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020004D0 RID: 1232
		// (Invoke) Token: 0x06001767 RID: 5991
		private delegate IntPtr get_initializationTextureDelegate(IntPtr @this);

		// Token: 0x020004D1 RID: 1233
		// (Invoke) Token: 0x06001769 RID: 5993
		private delegate void set_initializationTextureDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020004D2 RID: 1234
		// (Invoke) Token: 0x0600176B RID: 5995
		private delegate void GetUpdateZonesInternalDelegate(IntPtr @this, IntPtr updateZones);

		// Token: 0x020004D3 RID: 1235
		// (Invoke) Token: 0x0600176D RID: 5997
		private delegate void SetUpdateZonesInternalDelegate(IntPtr @this, IntPtr updateZones);

		// Token: 0x020004D4 RID: 1236
		// (Invoke) Token: 0x0600176F RID: 5999
		private delegate IntPtr GetDoubleBufferRenderTextureDelegate(IntPtr @this);

		// Token: 0x020004D5 RID: 1237
		// (Invoke) Token: 0x06001771 RID: 6001
		private delegate void EnsureDoubleBufferConsistencyDelegate(IntPtr @this);

		// Token: 0x020004D6 RID: 1238
		// (Invoke) Token: 0x06001773 RID: 6003
		private delegate CustomRenderTextureInitializationSource get_initializationSourceDelegate(IntPtr @this);

		// Token: 0x020004D7 RID: 1239
		// (Invoke) Token: 0x06001775 RID: 6005
		private delegate void set_initializationSourceDelegate(IntPtr @this, CustomRenderTextureInitializationSource value);

		// Token: 0x020004D8 RID: 1240
		// (Invoke) Token: 0x06001777 RID: 6007
		private delegate CustomRenderTextureUpdateMode get_updateModeDelegate(IntPtr @this);

		// Token: 0x020004D9 RID: 1241
		// (Invoke) Token: 0x06001779 RID: 6009
		private delegate void set_updateModeDelegate(IntPtr @this, CustomRenderTextureUpdateMode value);

		// Token: 0x020004DA RID: 1242
		// (Invoke) Token: 0x0600177B RID: 6011
		private delegate CustomRenderTextureUpdateMode get_initializationModeDelegate(IntPtr @this);

		// Token: 0x020004DB RID: 1243
		// (Invoke) Token: 0x0600177D RID: 6013
		private delegate void set_initializationModeDelegate(IntPtr @this, CustomRenderTextureUpdateMode value);

		// Token: 0x020004DC RID: 1244
		// (Invoke) Token: 0x0600177F RID: 6015
		private delegate CustomRenderTextureUpdateZoneSpace get_updateZoneSpaceDelegate(IntPtr @this);

		// Token: 0x020004DD RID: 1245
		// (Invoke) Token: 0x06001781 RID: 6017
		private delegate void set_updateZoneSpaceDelegate(IntPtr @this, CustomRenderTextureUpdateZoneSpace value);

		// Token: 0x020004DE RID: 1246
		// (Invoke) Token: 0x06001783 RID: 6019
		private delegate int get_shaderPassDelegate(IntPtr @this);

		// Token: 0x020004DF RID: 1247
		// (Invoke) Token: 0x06001785 RID: 6021
		private delegate void set_shaderPassDelegate(IntPtr @this, int value);

		// Token: 0x020004E0 RID: 1248
		// (Invoke) Token: 0x06001787 RID: 6023
		private delegate uint get_cubemapFaceMaskDelegate(IntPtr @this);

		// Token: 0x020004E1 RID: 1249
		// (Invoke) Token: 0x06001789 RID: 6025
		private delegate void set_cubemapFaceMaskDelegate(IntPtr @this, uint value);

		// Token: 0x020004E2 RID: 1250
		// (Invoke) Token: 0x0600178B RID: 6027
		private delegate bool get_doubleBufferedDelegate(IntPtr @this);

		// Token: 0x020004E3 RID: 1251
		// (Invoke) Token: 0x0600178D RID: 6029
		private delegate void set_doubleBufferedDelegate(IntPtr @this, bool value);

		// Token: 0x020004E4 RID: 1252
		// (Invoke) Token: 0x0600178F RID: 6031
		private delegate bool get_wrapUpdateZonesDelegate(IntPtr @this);

		// Token: 0x020004E5 RID: 1253
		// (Invoke) Token: 0x06001791 RID: 6033
		private delegate void set_wrapUpdateZonesDelegate(IntPtr @this, bool value);

		// Token: 0x020004E6 RID: 1254
		// (Invoke) Token: 0x06001793 RID: 6035
		private delegate float get_updatePeriodDelegate(IntPtr @this);

		// Token: 0x020004E7 RID: 1255
		// (Invoke) Token: 0x06001795 RID: 6037
		private delegate void set_updatePeriodDelegate(IntPtr @this, float value);

		// Token: 0x020004E8 RID: 1256
		// (Invoke) Token: 0x06001797 RID: 6039
		private delegate void get_initializationColor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020004E9 RID: 1257
		// (Invoke) Token: 0x06001799 RID: 6041
		private delegate void set_initializationColor_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
