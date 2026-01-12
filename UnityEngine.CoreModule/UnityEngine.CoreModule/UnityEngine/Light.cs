using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000366 RID: 870
	public sealed class Light : Behaviour
	{
		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x0002FA74 File Offset: 0x0002DC74
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x0002FAC4 File Offset: 0x0002DCC4
		public unsafe LightType type
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 767652, RefRangeEnd = 767665, XrefRangeStart = 767650, XrefRangeEnd = 767652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_type_Public_get_LightType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767667, RefRangeEnd = 767668, XrefRangeStart = 767665, XrefRangeEnd = 767667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_type_Public_set_Void_LightType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0002FB18 File Offset: 0x0002DD18
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x0002FB68 File Offset: 0x0002DD68
		public unsafe float spotAngle
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 767670, RefRangeEnd = 767678, XrefRangeStart = 767668, XrefRangeEnd = 767670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_spotAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767680, RefRangeEnd = 767681, XrefRangeStart = 767678, XrefRangeEnd = 767680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_spotAngle_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x0002FBBC File Offset: 0x0002DDBC
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x00030C07 File Offset: 0x0002EE07
		public unsafe float innerSpotAngle
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 767683, RefRangeEnd = 767685, XrefRangeStart = 767681, XrefRangeEnd = 767683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_innerSpotAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_innerSpotAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x0002FC0C File Offset: 0x0002DE0C
		// (set) Token: 0x06001124 RID: 4388 RVA: 0x0002FC5C File Offset: 0x0002DE5C
		public unsafe Color color
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 767687, RefRangeEnd = 767703, XrefRangeStart = 767685, XrefRangeEnd = 767687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_color_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 767705, RefRangeEnd = 767716, XrefRangeStart = 767703, XrefRangeEnd = 767705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x0002FCB0 File Offset: 0x0002DEB0
		// (set) Token: 0x06001163 RID: 4451 RVA: 0x00030C1D File Offset: 0x0002EE1D
		public unsafe float colorTemperature
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 767718, RefRangeEnd = 767725, XrefRangeStart = 767716, XrefRangeEnd = 767718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_colorTemperature_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_colorTemperatureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0002FD00 File Offset: 0x0002DF00
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x00030C33 File Offset: 0x0002EE33
		public unsafe bool useColorTemperature
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 767727, RefRangeEnd = 767734, XrefRangeStart = 767725, XrefRangeEnd = 767727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_useColorTemperature_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_useColorTemperatureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x0002FD50 File Offset: 0x0002DF50
		// (set) Token: 0x06001128 RID: 4392 RVA: 0x0002FDA0 File Offset: 0x0002DFA0
		public unsafe float intensity
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 767736, RefRangeEnd = 767752, XrefRangeStart = 767734, XrefRangeEnd = 767736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_intensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(26)]
			[CachedScanResults(RefRangeStart = 767754, RefRangeEnd = 767780, XrefRangeStart = 767752, XrefRangeEnd = 767754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_intensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0002FDF4 File Offset: 0x0002DFF4
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x00030C49 File Offset: 0x0002EE49
		public unsafe float bounceIntensity
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 767782, RefRangeEnd = 767788, XrefRangeStart = 767780, XrefRangeEnd = 767782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_bounceIntensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_bounceIntensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x0002FE44 File Offset: 0x0002E044
		// (set) Token: 0x0600116E RID: 4462 RVA: 0x00030CF8 File Offset: 0x0002EEF8
		public unsafe float shadowBias
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767790, RefRangeEnd = 767791, XrefRangeStart = 767788, XrefRangeEnd = 767790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_shadowBias_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0002FE94 File Offset: 0x0002E094
		// (set) Token: 0x0600116F RID: 4463 RVA: 0x00030D0E File Offset: 0x0002EF0E
		public unsafe float shadowNormalBias
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767793, RefRangeEnd = 767794, XrefRangeStart = 767791, XrefRangeEnd = 767793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_shadowNormalBias_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_shadowNormalBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x0002FEE4 File Offset: 0x0002E0E4
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x00030D24 File Offset: 0x0002EF24
		public unsafe float shadowNearPlane
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767796, RefRangeEnd = 767797, XrefRangeStart = 767794, XrefRangeEnd = 767796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_shadowNearPlane_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_shadowNearPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0002FF34 File Offset: 0x0002E134
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0002FF84 File Offset: 0x0002E184
		public unsafe float range
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 767799, RefRangeEnd = 767819, XrefRangeStart = 767797, XrefRangeEnd = 767799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_range_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 767821, RefRangeEnd = 767823, XrefRangeStart = 767819, XrefRangeEnd = 767821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_range_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x0002FFD8 File Offset: 0x0002E1D8
		// (set) Token: 0x06001177 RID: 4471 RVA: 0x00030DD4 File Offset: 0x0002EFD4
		public unsafe LightBakingOutput bakingOutput
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 767825, RefRangeEnd = 767844, XrefRangeStart = 767823, XrefRangeEnd = 767825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_bakingOutput_Public_get_LightBakingOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_bakingOutput_Injected(ref value);
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x00030DDE File Offset: 0x0002EFDE
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x00030028 File Offset: 0x0002E228
		public unsafe int cullingMask
		{
			get
			{
				return Light.get_cullingMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767846, RefRangeEnd = 767847, XrefRangeStart = 767844, XrefRangeEnd = 767846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_cullingMask_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0003007C File Offset: 0x0002E27C
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x000308FB File Offset: 0x0002EAFB
		public unsafe LightShadows shadows
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 767849, RefRangeEnd = 767883, XrefRangeStart = 767847, XrefRangeEnd = 767849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_shadows_Public_get_LightShadows_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_shadowsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x000300CC File Offset: 0x0002E2CC
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x00030911 File Offset: 0x0002EB11
		public unsafe float shadowStrength
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 767885, RefRangeEnd = 767889, XrefRangeStart = 767883, XrefRangeEnd = 767885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_shadowStrength_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_shadowStrengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x0003011C File Offset: 0x0002E31C
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x00030927 File Offset: 0x0002EB27
		public unsafe UnityEngine.Rendering.LightShadowResolution shadowResolution
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 767891, RefRangeEnd = 767892, XrefRangeStart = 767889, XrefRangeEnd = 767891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_shadowResolution_Public_get_LightShadowResolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_shadowResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x0003016C File Offset: 0x0002E36C
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x000309C0 File Offset: 0x0002EBC0
		public unsafe float cookieSize
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 767894, RefRangeEnd = 767896, XrefRangeStart = 767892, XrefRangeEnd = 767894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_cookieSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Light.set_cookieSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x000301BC File Offset: 0x0002E3BC
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x000309D6 File Offset: 0x0002EBD6
		public unsafe Texture cookie
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 767898, RefRangeEnd = 767908, XrefRangeStart = 767896, XrefRangeEnd = 767898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_cookie_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
			set
			{
				Light.set_cookieDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00030214 File Offset: 0x0002E414
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Light()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Light>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00030260 File Offset: 0x0002E460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767908, XrefRangeEnd = 767910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_color_Injected(out Color ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_color_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x000302B8 File Offset: 0x0002E4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767910, XrefRangeEnd = 767912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_color_Injected(ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_set_color_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00030310 File Offset: 0x0002E510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 767912, XrefRangeEnd = 767914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_bakingOutput_Injected(out LightBakingOutput ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light.NativeMethodInfoPtr_get_bakingOutput_Injected_Private_Void_byref_LightBakingOutput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00030368 File Offset: 0x0002E568
		// Note: this type is marked as 'beforefieldinit'.
		static Light()
		{
			Il2CppClassPointerStore<Light>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Light");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light>.NativeClassPtr);
			Light.NativeFieldInfoPtr_m_BakedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light>.NativeClassPtr, "m_BakedIndex");
			Light.NativeMethodInfoPtr_get_type_Public_get_LightType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664295);
			Light.NativeMethodInfoPtr_set_type_Public_set_Void_LightType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664296);
			Light.NativeMethodInfoPtr_get_spotAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664297);
			Light.NativeMethodInfoPtr_set_spotAngle_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664298);
			Light.NativeMethodInfoPtr_get_innerSpotAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664299);
			Light.NativeMethodInfoPtr_get_color_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664300);
			Light.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664301);
			Light.NativeMethodInfoPtr_get_colorTemperature_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664302);
			Light.NativeMethodInfoPtr_get_useColorTemperature_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664303);
			Light.NativeMethodInfoPtr_get_intensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664304);
			Light.NativeMethodInfoPtr_set_intensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664305);
			Light.NativeMethodInfoPtr_get_bounceIntensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664306);
			Light.NativeMethodInfoPtr_get_shadowBias_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664307);
			Light.NativeMethodInfoPtr_get_shadowNormalBias_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664308);
			Light.NativeMethodInfoPtr_get_shadowNearPlane_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664309);
			Light.NativeMethodInfoPtr_get_range_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664310);
			Light.NativeMethodInfoPtr_set_range_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664311);
			Light.NativeMethodInfoPtr_get_bakingOutput_Public_get_LightBakingOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664312);
			Light.NativeMethodInfoPtr_set_cullingMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664313);
			Light.NativeMethodInfoPtr_get_shadows_Public_get_LightShadows_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664314);
			Light.NativeMethodInfoPtr_get_shadowStrength_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664315);
			Light.NativeMethodInfoPtr_get_shadowResolution_Public_get_LightShadowResolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664316);
			Light.NativeMethodInfoPtr_get_cookieSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664317);
			Light.NativeMethodInfoPtr_get_cookie_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664318);
			Light.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664319);
			Light.NativeMethodInfoPtr_get_color_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664320);
			Light.NativeMethodInfoPtr_set_color_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664321);
			Light.NativeMethodInfoPtr_get_bakingOutput_Injected_Private_Void_byref_LightBakingOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light>.NativeClassPtr, 100664322);
			Light.ResetDelegateField = IL2CPP.ResolveICall<Light.ResetDelegate>("UnityEngine.Light::Reset");
			Light.set_shadowsDelegateField = IL2CPP.ResolveICall<Light.set_shadowsDelegate>("UnityEngine.Light::set_shadows");
			Light.set_shadowStrengthDelegateField = IL2CPP.ResolveICall<Light.set_shadowStrengthDelegate>("UnityEngine.Light::set_shadowStrength");
			Light.set_shadowResolutionDelegateField = IL2CPP.ResolveICall<Light.set_shadowResolutionDelegate>("UnityEngine.Light::set_shadowResolution");
			Light.get_layerShadowCullDistancesDelegateField = IL2CPP.ResolveICall<Light.get_layerShadowCullDistancesDelegate>("UnityEngine.Light::get_layerShadowCullDistances");
			Light.set_layerShadowCullDistancesDelegateField = IL2CPP.ResolveICall<Light.set_layerShadowCullDistancesDelegate>("UnityEngine.Light::set_layerShadowCullDistances");
			Light.set_cookieSizeDelegateField = IL2CPP.ResolveICall<Light.set_cookieSizeDelegate>("UnityEngine.Light::set_cookieSize");
			Light.set_cookieDelegateField = IL2CPP.ResolveICall<Light.set_cookieDelegate>("UnityEngine.Light::set_cookie");
			Light.get_renderModeDelegateField = IL2CPP.ResolveICall<Light.get_renderModeDelegate>("UnityEngine.Light::get_renderMode");
			Light.set_renderModeDelegateField = IL2CPP.ResolveICall<Light.set_renderModeDelegate>("UnityEngine.Light::set_renderMode");
			Light.AddCommandBufferDelegateField = IL2CPP.ResolveICall<Light.AddCommandBufferDelegate>("UnityEngine.Light::AddCommandBuffer");
			Light.AddCommandBufferAsyncDelegateField = IL2CPP.ResolveICall<Light.AddCommandBufferAsyncDelegate>("UnityEngine.Light::AddCommandBufferAsync");
			Light.RemoveCommandBufferDelegateField = IL2CPP.ResolveICall<Light.RemoveCommandBufferDelegate>("UnityEngine.Light::RemoveCommandBuffer");
			Light.RemoveCommandBuffersDelegateField = IL2CPP.ResolveICall<Light.RemoveCommandBuffersDelegate>("UnityEngine.Light::RemoveCommandBuffers");
			Light.RemoveAllCommandBuffersDelegateField = IL2CPP.ResolveICall<Light.RemoveAllCommandBuffersDelegate>("UnityEngine.Light::RemoveAllCommandBuffers");
			Light.GetCommandBuffersDelegateField = IL2CPP.ResolveICall<Light.GetCommandBuffersDelegate>("UnityEngine.Light::GetCommandBuffers");
			Light.get_commandBufferCountDelegateField = IL2CPP.ResolveICall<Light.get_commandBufferCountDelegate>("UnityEngine.Light::get_commandBufferCount");
			Light.GetLightsDelegateField = IL2CPP.ResolveICall<Light.GetLightsDelegate>("UnityEngine.Light::GetLights");
			Light.get_shapeDelegateField = IL2CPP.ResolveICall<Light.get_shapeDelegate>("UnityEngine.Light::get_shape");
			Light.set_shapeDelegateField = IL2CPP.ResolveICall<Light.set_shapeDelegate>("UnityEngine.Light::set_shape");
			Light.set_innerSpotAngleDelegateField = IL2CPP.ResolveICall<Light.set_innerSpotAngleDelegate>("UnityEngine.Light::set_innerSpotAngle");
			Light.set_colorTemperatureDelegateField = IL2CPP.ResolveICall<Light.set_colorTemperatureDelegate>("UnityEngine.Light::set_colorTemperature");
			Light.set_useColorTemperatureDelegateField = IL2CPP.ResolveICall<Light.set_useColorTemperatureDelegate>("UnityEngine.Light::set_useColorTemperature");
			Light.set_bounceIntensityDelegateField = IL2CPP.ResolveICall<Light.set_bounceIntensityDelegate>("UnityEngine.Light::set_bounceIntensity");
			Light.get_useBoundingSphereOverrideDelegateField = IL2CPP.ResolveICall<Light.get_useBoundingSphereOverrideDelegate>("UnityEngine.Light::get_useBoundingSphereOverride");
			Light.set_useBoundingSphereOverrideDelegateField = IL2CPP.ResolveICall<Light.set_useBoundingSphereOverrideDelegate>("UnityEngine.Light::set_useBoundingSphereOverride");
			Light.get_useViewFrustumForShadowCasterCullDelegateField = IL2CPP.ResolveICall<Light.get_useViewFrustumForShadowCasterCullDelegate>("UnityEngine.Light::get_useViewFrustumForShadowCasterCull");
			Light.set_useViewFrustumForShadowCasterCullDelegateField = IL2CPP.ResolveICall<Light.set_useViewFrustumForShadowCasterCullDelegate>("UnityEngine.Light::set_useViewFrustumForShadowCasterCull");
			Light.get_shadowCustomResolutionDelegateField = IL2CPP.ResolveICall<Light.get_shadowCustomResolutionDelegate>("UnityEngine.Light::get_shadowCustomResolution");
			Light.set_shadowCustomResolutionDelegateField = IL2CPP.ResolveICall<Light.set_shadowCustomResolutionDelegate>("UnityEngine.Light::set_shadowCustomResolution");
			Light.set_shadowBiasDelegateField = IL2CPP.ResolveICall<Light.set_shadowBiasDelegate>("UnityEngine.Light::set_shadowBias");
			Light.set_shadowNormalBiasDelegateField = IL2CPP.ResolveICall<Light.set_shadowNormalBiasDelegate>("UnityEngine.Light::set_shadowNormalBias");
			Light.set_shadowNearPlaneDelegateField = IL2CPP.ResolveICall<Light.set_shadowNearPlaneDelegate>("UnityEngine.Light::set_shadowNearPlane");
			Light.get_useShadowMatrixOverrideDelegateField = IL2CPP.ResolveICall<Light.get_useShadowMatrixOverrideDelegate>("UnityEngine.Light::get_useShadowMatrixOverride");
			Light.set_useShadowMatrixOverrideDelegateField = IL2CPP.ResolveICall<Light.set_useShadowMatrixOverrideDelegate>("UnityEngine.Light::set_useShadowMatrixOverride");
			Light.get_flareDelegateField = IL2CPP.ResolveICall<Light.get_flareDelegate>("UnityEngine.Light::get_flare");
			Light.set_flareDelegateField = IL2CPP.ResolveICall<Light.set_flareDelegate>("UnityEngine.Light::set_flare");
			Light.get_cullingMaskDelegateField = IL2CPP.ResolveICall<Light.get_cullingMaskDelegate>("UnityEngine.Light::get_cullingMask");
			Light.get_renderingLayerMaskDelegateField = IL2CPP.ResolveICall<Light.get_renderingLayerMaskDelegate>("UnityEngine.Light::get_renderingLayerMask");
			Light.set_renderingLayerMaskDelegateField = IL2CPP.ResolveICall<Light.set_renderingLayerMaskDelegate>("UnityEngine.Light::set_renderingLayerMask");
			Light.get_lightShadowCasterModeDelegateField = IL2CPP.ResolveICall<Light.get_lightShadowCasterModeDelegate>("UnityEngine.Light::get_lightShadowCasterMode");
			Light.set_lightShadowCasterModeDelegateField = IL2CPP.ResolveICall<Light.set_lightShadowCasterModeDelegate>("UnityEngine.Light::set_lightShadowCasterMode");
			Light.get_boundingSphereOverride_InjectedDelegateField = IL2CPP.ResolveICall<Light.get_boundingSphereOverride_InjectedDelegate>("UnityEngine.Light::get_boundingSphereOverride_Injected");
			Light.set_boundingSphereOverride_InjectedDelegateField = IL2CPP.ResolveICall<Light.set_boundingSphereOverride_InjectedDelegate>("UnityEngine.Light::set_boundingSphereOverride_Injected");
			Light.get_shadowMatrixOverride_InjectedDelegateField = IL2CPP.ResolveICall<Light.get_shadowMatrixOverride_InjectedDelegate>("UnityEngine.Light::get_shadowMatrixOverride_Injected");
			Light.set_shadowMatrixOverride_InjectedDelegateField = IL2CPP.ResolveICall<Light.set_shadowMatrixOverride_InjectedDelegate>("UnityEngine.Light::set_shadowMatrixOverride_Injected");
			Light.set_bakingOutput_InjectedDelegateField = IL2CPP.ResolveICall<Light.set_bakingOutput_InjectedDelegate>("UnityEngine.Light::set_bakingOutput_Injected");
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000133D1 File Offset: 0x000115D1
		public Light(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x000308A0 File Offset: 0x0002EAA0
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x000308C8 File Offset: 0x0002EAC8
		public unsafe int m_BakedIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light.NativeFieldInfoPtr_m_BakedIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light.NativeFieldInfoPtr_m_BakedIndex)) = value;
			}
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x000308E9 File Offset: 0x0002EAE9
		public void Reset()
		{
			Light.ResetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x00030940 File Offset: 0x0002EB40
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x0000854F File Offset: 0x0000674F
		public float shadowSoftness
		{
			get
			{
				return 4f;
			}
			set
			{
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x00030958 File Offset: 0x0002EB58
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x0000854F File Offset: 0x0000674F
		public float shadowSoftnessFade
		{
			get
			{
				return 1f;
			}
			set
			{
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x00030970 File Offset: 0x0002EB70
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x000309A5 File Offset: 0x0002EBA5
		public Il2CppStructArray<float> layerShadowCullDistances
		{
			get
			{
				IntPtr intPtr = Light.get_layerShadowCullDistancesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				Light.set_layerShadowCullDistancesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x000309F1 File Offset: 0x0002EBF1
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x00030A03 File Offset: 0x0002EC03
		public LightRenderMode renderMode
		{
			get
			{
				return Light.get_renderModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_renderModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x00030A1C File Offset: 0x0002EC1C
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x00030A34 File Offset: 0x0002EC34
		public int bakedIndex
		{
			get
			{
				return this.m_BakedIndex;
			}
			set
			{
				this.m_BakedIndex = value;
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00030A3E File Offset: 0x0002EC3E
		public void AddCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer)
		{
			this.AddCommandBuffer(evt, buffer, UnityEngine.Rendering.ShadowMapPass.All);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00030A4F File Offset: 0x0002EC4F
		public void AddCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask)
		{
			Light.AddCommandBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt, IL2CPP.Il2CppObjectBaseToPtr(buffer), shadowPassMask);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00030A72 File Offset: 0x0002EC72
		public void AddCommandBufferAsync(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType)
		{
			this.AddCommandBufferAsync(evt, buffer, UnityEngine.Rendering.ShadowMapPass.All, queueType);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00030A84 File Offset: 0x0002EC84
		public void AddCommandBufferAsync(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask, UnityEngine.Rendering.ComputeQueueType queueType)
		{
			Light.AddCommandBufferAsyncDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt, IL2CPP.Il2CppObjectBaseToPtr(buffer), shadowPassMask, queueType);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00030AAB File Offset: 0x0002ECAB
		public void RemoveCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer)
		{
			Light.RemoveCommandBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00030ACA File Offset: 0x0002ECCA
		public void RemoveCommandBuffers(UnityEngine.Rendering.LightEvent evt)
		{
			Light.RemoveCommandBuffersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00030AE0 File Offset: 0x0002ECE0
		public void RemoveAllCommandBuffers()
		{
			Light.RemoveAllCommandBuffersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00030AF4 File Offset: 0x0002ECF4
		public Il2CppReferenceArray<UnityEngine.Rendering.CommandBuffer> GetCommandBuffers(UnityEngine.Rendering.LightEvent evt)
		{
			IntPtr intPtr = Light.GetCommandBuffersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), evt);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UnityEngine.Rendering.CommandBuffer>>(intPtr2) : null;
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x00030B2D File Offset: 0x0002ED2D
		public int commandBufferCount
		{
			get
			{
				return Light.get_commandBufferCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x00030B40 File Offset: 0x0002ED40
		// (set) Token: 0x06001158 RID: 4440 RVA: 0x00030B57 File Offset: 0x0002ED57
		public static int pixelLightCount
		{
			get
			{
				return QualitySettings.pixelLightCount;
			}
			set
			{
				QualitySettings.pixelLightCount = value;
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00030B64 File Offset: 0x0002ED64
		public static Il2CppReferenceArray<Light> GetLights(LightType type, int layer)
		{
			IntPtr intPtr = Light.GetLightsDelegateField(type, layer);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Light>>(intPtr2) : null;
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00030B9C File Offset: 0x0002ED9C
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x0000854F File Offset: 0x0000674F
		public float shadowConstantBias
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x00030BB4 File Offset: 0x0002EDB4
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x0000854F File Offset: 0x0000674F
		public float shadowObjectSizeBias
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00030BCC File Offset: 0x0002EDCC
		// (set) Token: 0x0600115F RID: 4447 RVA: 0x0000854F File Offset: 0x0000674F
		public bool attenuate
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x00030BDF File Offset: 0x0002EDDF
		// (set) Token: 0x06001161 RID: 4449 RVA: 0x00030BF1 File Offset: 0x0002EDF1
		public LightShape shape
		{
			get
			{
				return Light.get_shapeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_shapeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x00030C5F File Offset: 0x0002EE5F
		// (set) Token: 0x06001167 RID: 4455 RVA: 0x00030C71 File Offset: 0x0002EE71
		public bool useBoundingSphereOverride
		{
			get
			{
				return Light.get_useBoundingSphereOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_useBoundingSphereOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x00030C88 File Offset: 0x0002EE88
		// (set) Token: 0x06001169 RID: 4457 RVA: 0x00030C9E File Offset: 0x0002EE9E
		public Vector4 boundingSphereOverride
		{
			get
			{
				Vector4 vector;
				this.get_boundingSphereOverride_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_boundingSphereOverride_Injected(ref value);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x00030CA8 File Offset: 0x0002EEA8
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x00030CBA File Offset: 0x0002EEBA
		public bool useViewFrustumForShadowCasterCull
		{
			get
			{
				return Light.get_useViewFrustumForShadowCasterCullDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_useViewFrustumForShadowCasterCullDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x00030CD0 File Offset: 0x0002EED0
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x00030CE2 File Offset: 0x0002EEE2
		public int shadowCustomResolution
		{
			get
			{
				return Light.get_shadowCustomResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_shadowCustomResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x00030D3A File Offset: 0x0002EF3A
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x00030D4C File Offset: 0x0002EF4C
		public bool useShadowMatrixOverride
		{
			get
			{
				return Light.get_useShadowMatrixOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_useShadowMatrixOverrideDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x00030D64 File Offset: 0x0002EF64
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x00030D7A File Offset: 0x0002EF7A
		public Matrix4x4 shadowMatrixOverride
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_shadowMatrixOverride_Injected(out matrix4x);
				return matrix4x;
			}
			set
			{
				this.set_shadowMatrixOverride_Injected(ref value);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x00030D84 File Offset: 0x0002EF84
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x00030DB9 File Offset: 0x0002EFB9
		public Flare flare
		{
			get
			{
				IntPtr intPtr = Light.get_flareDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Flare>(intPtr2) : null;
			}
			set
			{
				Light.set_flareDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x00030DF0 File Offset: 0x0002EFF0
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x00030E02 File Offset: 0x0002F002
		public int renderingLayerMask
		{
			get
			{
				return Light.get_renderingLayerMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_renderingLayerMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x00030E18 File Offset: 0x0002F018
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x00030E2A File Offset: 0x0002F02A
		public LightShadowCasterMode lightShadowCasterMode
		{
			get
			{
				return Light.get_lightShadowCasterModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Light.set_lightShadowCasterModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00030E40 File Offset: 0x0002F040
		public void get_boundingSphereOverride_Injected(out Vector4 ret)
		{
			Light.get_boundingSphereOverride_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00030E56 File Offset: 0x0002F056
		public void set_boundingSphereOverride_Injected(ref Vector4 value)
		{
			Light.set_boundingSphereOverride_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00030E6C File Offset: 0x0002F06C
		public void get_shadowMatrixOverride_Injected(out Matrix4x4 ret)
		{
			Light.get_shadowMatrixOverride_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00030E82 File Offset: 0x0002F082
		public void set_shadowMatrixOverride_Injected(ref Matrix4x4 value)
		{
			Light.set_shadowMatrixOverride_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x00030E98 File Offset: 0x0002F098
		public void set_bakingOutput_Injected(ref LightBakingOutput value)
		{
			Light.set_bakingOutput_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeFieldInfoPtr_m_BakedIndex;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_get_type_Public_get_LightType_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_set_type_Public_set_Void_LightType_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_get_spotAngle_Public_get_Single_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_set_spotAngle_Public_set_Void_Single_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr_get_innerSpotAngle_Public_get_Single_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_get_color_Public_get_Color_0;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_Color_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_get_colorTemperature_Public_get_Single_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_get_useColorTemperature_Public_get_Boolean_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_get_intensity_Public_get_Single_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_set_intensity_Public_set_Void_Single_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_get_bounceIntensity_Public_get_Single_0;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowBias_Public_get_Single_0;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowNormalBias_Public_get_Single_0;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowNearPlane_Public_get_Single_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_get_range_Public_get_Single_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_set_range_Public_set_Void_Single_0;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeMethodInfoPtr_get_bakingOutput_Public_get_LightBakingOutput_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeMethodInfoPtr_set_cullingMask_Public_set_Void_Int32_0;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr_get_shadows_Public_get_LightShadows_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowStrength_Public_get_Single_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowResolution_Public_get_LightShadowResolution_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_get_cookieSize_Public_get_Single_0;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr_get_cookie_Public_get_Texture_0;

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr_get_color_Injected_Private_Void_byref_Color_0;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Injected_Private_Void_byref_Color_0;

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeMethodInfoPtr_get_bakingOutput_Injected_Private_Void_byref_LightBakingOutput_0;

		// Token: 0x040008FA RID: 2298
		private static readonly Light.ResetDelegate ResetDelegateField;

		// Token: 0x040008FB RID: 2299
		private static readonly Light.set_shadowsDelegate set_shadowsDelegateField;

		// Token: 0x040008FC RID: 2300
		private static readonly Light.set_shadowStrengthDelegate set_shadowStrengthDelegateField;

		// Token: 0x040008FD RID: 2301
		private static readonly Light.set_shadowResolutionDelegate set_shadowResolutionDelegateField;

		// Token: 0x040008FE RID: 2302
		private static readonly Light.get_layerShadowCullDistancesDelegate get_layerShadowCullDistancesDelegateField;

		// Token: 0x040008FF RID: 2303
		private static readonly Light.set_layerShadowCullDistancesDelegate set_layerShadowCullDistancesDelegateField;

		// Token: 0x04000900 RID: 2304
		private static readonly Light.set_cookieSizeDelegate set_cookieSizeDelegateField;

		// Token: 0x04000901 RID: 2305
		private static readonly Light.set_cookieDelegate set_cookieDelegateField;

		// Token: 0x04000902 RID: 2306
		private static readonly Light.get_renderModeDelegate get_renderModeDelegateField;

		// Token: 0x04000903 RID: 2307
		private static readonly Light.set_renderModeDelegate set_renderModeDelegateField;

		// Token: 0x04000904 RID: 2308
		private static readonly Light.AddCommandBufferDelegate AddCommandBufferDelegateField;

		// Token: 0x04000905 RID: 2309
		private static readonly Light.AddCommandBufferAsyncDelegate AddCommandBufferAsyncDelegateField;

		// Token: 0x04000906 RID: 2310
		private static readonly Light.RemoveCommandBufferDelegate RemoveCommandBufferDelegateField;

		// Token: 0x04000907 RID: 2311
		private static readonly Light.RemoveCommandBuffersDelegate RemoveCommandBuffersDelegateField;

		// Token: 0x04000908 RID: 2312
		private static readonly Light.RemoveAllCommandBuffersDelegate RemoveAllCommandBuffersDelegateField;

		// Token: 0x04000909 RID: 2313
		private static readonly Light.GetCommandBuffersDelegate GetCommandBuffersDelegateField;

		// Token: 0x0400090A RID: 2314
		private static readonly Light.get_commandBufferCountDelegate get_commandBufferCountDelegateField;

		// Token: 0x0400090B RID: 2315
		private static readonly Light.GetLightsDelegate GetLightsDelegateField;

		// Token: 0x0400090C RID: 2316
		private static readonly Light.get_shapeDelegate get_shapeDelegateField;

		// Token: 0x0400090D RID: 2317
		private static readonly Light.set_shapeDelegate set_shapeDelegateField;

		// Token: 0x0400090E RID: 2318
		private static readonly Light.set_innerSpotAngleDelegate set_innerSpotAngleDelegateField;

		// Token: 0x0400090F RID: 2319
		private static readonly Light.set_colorTemperatureDelegate set_colorTemperatureDelegateField;

		// Token: 0x04000910 RID: 2320
		private static readonly Light.set_useColorTemperatureDelegate set_useColorTemperatureDelegateField;

		// Token: 0x04000911 RID: 2321
		private static readonly Light.set_bounceIntensityDelegate set_bounceIntensityDelegateField;

		// Token: 0x04000912 RID: 2322
		private static readonly Light.get_useBoundingSphereOverrideDelegate get_useBoundingSphereOverrideDelegateField;

		// Token: 0x04000913 RID: 2323
		private static readonly Light.set_useBoundingSphereOverrideDelegate set_useBoundingSphereOverrideDelegateField;

		// Token: 0x04000914 RID: 2324
		private static readonly Light.get_useViewFrustumForShadowCasterCullDelegate get_useViewFrustumForShadowCasterCullDelegateField;

		// Token: 0x04000915 RID: 2325
		private static readonly Light.set_useViewFrustumForShadowCasterCullDelegate set_useViewFrustumForShadowCasterCullDelegateField;

		// Token: 0x04000916 RID: 2326
		private static readonly Light.get_shadowCustomResolutionDelegate get_shadowCustomResolutionDelegateField;

		// Token: 0x04000917 RID: 2327
		private static readonly Light.set_shadowCustomResolutionDelegate set_shadowCustomResolutionDelegateField;

		// Token: 0x04000918 RID: 2328
		private static readonly Light.set_shadowBiasDelegate set_shadowBiasDelegateField;

		// Token: 0x04000919 RID: 2329
		private static readonly Light.set_shadowNormalBiasDelegate set_shadowNormalBiasDelegateField;

		// Token: 0x0400091A RID: 2330
		private static readonly Light.set_shadowNearPlaneDelegate set_shadowNearPlaneDelegateField;

		// Token: 0x0400091B RID: 2331
		private static readonly Light.get_useShadowMatrixOverrideDelegate get_useShadowMatrixOverrideDelegateField;

		// Token: 0x0400091C RID: 2332
		private static readonly Light.set_useShadowMatrixOverrideDelegate set_useShadowMatrixOverrideDelegateField;

		// Token: 0x0400091D RID: 2333
		private static readonly Light.get_flareDelegate get_flareDelegateField;

		// Token: 0x0400091E RID: 2334
		private static readonly Light.set_flareDelegate set_flareDelegateField;

		// Token: 0x0400091F RID: 2335
		private static readonly Light.get_cullingMaskDelegate get_cullingMaskDelegateField;

		// Token: 0x04000920 RID: 2336
		private static readonly Light.get_renderingLayerMaskDelegate get_renderingLayerMaskDelegateField;

		// Token: 0x04000921 RID: 2337
		private static readonly Light.set_renderingLayerMaskDelegate set_renderingLayerMaskDelegateField;

		// Token: 0x04000922 RID: 2338
		private static readonly Light.get_lightShadowCasterModeDelegate get_lightShadowCasterModeDelegateField;

		// Token: 0x04000923 RID: 2339
		private static readonly Light.set_lightShadowCasterModeDelegate set_lightShadowCasterModeDelegateField;

		// Token: 0x04000924 RID: 2340
		private static readonly Light.get_boundingSphereOverride_InjectedDelegate get_boundingSphereOverride_InjectedDelegateField;

		// Token: 0x04000925 RID: 2341
		private static readonly Light.set_boundingSphereOverride_InjectedDelegate set_boundingSphereOverride_InjectedDelegateField;

		// Token: 0x04000926 RID: 2342
		private static readonly Light.get_shadowMatrixOverride_InjectedDelegate get_shadowMatrixOverride_InjectedDelegateField;

		// Token: 0x04000927 RID: 2343
		private static readonly Light.set_shadowMatrixOverride_InjectedDelegate set_shadowMatrixOverride_InjectedDelegateField;

		// Token: 0x04000928 RID: 2344
		private static readonly Light.set_bakingOutput_InjectedDelegate set_bakingOutput_InjectedDelegateField;

		// Token: 0x02000367 RID: 871
		// (Invoke) Token: 0x06001183 RID: 4483
		private delegate void ResetDelegate(IntPtr @this);

		// Token: 0x02000368 RID: 872
		// (Invoke) Token: 0x06001185 RID: 4485
		private delegate void set_shadowsDelegate(IntPtr @this, LightShadows value);

		// Token: 0x02000369 RID: 873
		// (Invoke) Token: 0x06001187 RID: 4487
		private delegate void set_shadowStrengthDelegate(IntPtr @this, float value);

		// Token: 0x0200036A RID: 874
		// (Invoke) Token: 0x06001189 RID: 4489
		private delegate void set_shadowResolutionDelegate(IntPtr @this, UnityEngine.Rendering.LightShadowResolution value);

		// Token: 0x0200036B RID: 875
		// (Invoke) Token: 0x0600118B RID: 4491
		private delegate IntPtr get_layerShadowCullDistancesDelegate(IntPtr @this);

		// Token: 0x0200036C RID: 876
		// (Invoke) Token: 0x0600118D RID: 4493
		private delegate void set_layerShadowCullDistancesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200036D RID: 877
		// (Invoke) Token: 0x0600118F RID: 4495
		private delegate void set_cookieSizeDelegate(IntPtr @this, float value);

		// Token: 0x0200036E RID: 878
		// (Invoke) Token: 0x06001191 RID: 4497
		private delegate void set_cookieDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200036F RID: 879
		// (Invoke) Token: 0x06001193 RID: 4499
		private delegate LightRenderMode get_renderModeDelegate(IntPtr @this);

		// Token: 0x02000370 RID: 880
		// (Invoke) Token: 0x06001195 RID: 4501
		private delegate void set_renderModeDelegate(IntPtr @this, LightRenderMode value);

		// Token: 0x02000371 RID: 881
		// (Invoke) Token: 0x06001197 RID: 4503
		private delegate void AddCommandBufferDelegate(IntPtr @this, UnityEngine.Rendering.LightEvent evt, IntPtr buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask);

		// Token: 0x02000372 RID: 882
		// (Invoke) Token: 0x06001199 RID: 4505
		private delegate void AddCommandBufferAsyncDelegate(IntPtr @this, UnityEngine.Rendering.LightEvent evt, IntPtr buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask, UnityEngine.Rendering.ComputeQueueType queueType);

		// Token: 0x02000373 RID: 883
		// (Invoke) Token: 0x0600119B RID: 4507
		private delegate void RemoveCommandBufferDelegate(IntPtr @this, UnityEngine.Rendering.LightEvent evt, IntPtr buffer);

		// Token: 0x02000374 RID: 884
		// (Invoke) Token: 0x0600119D RID: 4509
		private delegate void RemoveCommandBuffersDelegate(IntPtr @this, UnityEngine.Rendering.LightEvent evt);

		// Token: 0x02000375 RID: 885
		// (Invoke) Token: 0x0600119F RID: 4511
		private delegate void RemoveAllCommandBuffersDelegate(IntPtr @this);

		// Token: 0x02000376 RID: 886
		// (Invoke) Token: 0x060011A1 RID: 4513
		private delegate IntPtr GetCommandBuffersDelegate(IntPtr @this, UnityEngine.Rendering.LightEvent evt);

		// Token: 0x02000377 RID: 887
		// (Invoke) Token: 0x060011A3 RID: 4515
		private delegate int get_commandBufferCountDelegate(IntPtr @this);

		// Token: 0x02000378 RID: 888
		// (Invoke) Token: 0x060011A5 RID: 4517
		private delegate IntPtr GetLightsDelegate(LightType type, int layer);

		// Token: 0x02000379 RID: 889
		// (Invoke) Token: 0x060011A7 RID: 4519
		private delegate LightShape get_shapeDelegate(IntPtr @this);

		// Token: 0x0200037A RID: 890
		// (Invoke) Token: 0x060011A9 RID: 4521
		private delegate void set_shapeDelegate(IntPtr @this, LightShape value);

		// Token: 0x0200037B RID: 891
		// (Invoke) Token: 0x060011AB RID: 4523
		private delegate void set_innerSpotAngleDelegate(IntPtr @this, float value);

		// Token: 0x0200037C RID: 892
		// (Invoke) Token: 0x060011AD RID: 4525
		private delegate void set_colorTemperatureDelegate(IntPtr @this, float value);

		// Token: 0x0200037D RID: 893
		// (Invoke) Token: 0x060011AF RID: 4527
		private delegate void set_useColorTemperatureDelegate(IntPtr @this, bool value);

		// Token: 0x0200037E RID: 894
		// (Invoke) Token: 0x060011B1 RID: 4529
		private delegate void set_bounceIntensityDelegate(IntPtr @this, float value);

		// Token: 0x0200037F RID: 895
		// (Invoke) Token: 0x060011B3 RID: 4531
		private delegate bool get_useBoundingSphereOverrideDelegate(IntPtr @this);

		// Token: 0x02000380 RID: 896
		// (Invoke) Token: 0x060011B5 RID: 4533
		private delegate void set_useBoundingSphereOverrideDelegate(IntPtr @this, bool value);

		// Token: 0x02000381 RID: 897
		// (Invoke) Token: 0x060011B7 RID: 4535
		private delegate bool get_useViewFrustumForShadowCasterCullDelegate(IntPtr @this);

		// Token: 0x02000382 RID: 898
		// (Invoke) Token: 0x060011B9 RID: 4537
		private delegate void set_useViewFrustumForShadowCasterCullDelegate(IntPtr @this, bool value);

		// Token: 0x02000383 RID: 899
		// (Invoke) Token: 0x060011BB RID: 4539
		private delegate int get_shadowCustomResolutionDelegate(IntPtr @this);

		// Token: 0x02000384 RID: 900
		// (Invoke) Token: 0x060011BD RID: 4541
		private delegate void set_shadowCustomResolutionDelegate(IntPtr @this, int value);

		// Token: 0x02000385 RID: 901
		// (Invoke) Token: 0x060011BF RID: 4543
		private delegate void set_shadowBiasDelegate(IntPtr @this, float value);

		// Token: 0x02000386 RID: 902
		// (Invoke) Token: 0x060011C1 RID: 4545
		private delegate void set_shadowNormalBiasDelegate(IntPtr @this, float value);

		// Token: 0x02000387 RID: 903
		// (Invoke) Token: 0x060011C3 RID: 4547
		private delegate void set_shadowNearPlaneDelegate(IntPtr @this, float value);

		// Token: 0x02000388 RID: 904
		// (Invoke) Token: 0x060011C5 RID: 4549
		private delegate bool get_useShadowMatrixOverrideDelegate(IntPtr @this);

		// Token: 0x02000389 RID: 905
		// (Invoke) Token: 0x060011C7 RID: 4551
		private delegate void set_useShadowMatrixOverrideDelegate(IntPtr @this, bool value);

		// Token: 0x0200038A RID: 906
		// (Invoke) Token: 0x060011C9 RID: 4553
		private delegate IntPtr get_flareDelegate(IntPtr @this);

		// Token: 0x0200038B RID: 907
		// (Invoke) Token: 0x060011CB RID: 4555
		private delegate void set_flareDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200038C RID: 908
		// (Invoke) Token: 0x060011CD RID: 4557
		private delegate int get_cullingMaskDelegate(IntPtr @this);

		// Token: 0x0200038D RID: 909
		// (Invoke) Token: 0x060011CF RID: 4559
		private delegate int get_renderingLayerMaskDelegate(IntPtr @this);

		// Token: 0x0200038E RID: 910
		// (Invoke) Token: 0x060011D1 RID: 4561
		private delegate void set_renderingLayerMaskDelegate(IntPtr @this, int value);

		// Token: 0x0200038F RID: 911
		// (Invoke) Token: 0x060011D3 RID: 4563
		private delegate LightShadowCasterMode get_lightShadowCasterModeDelegate(IntPtr @this);

		// Token: 0x02000390 RID: 912
		// (Invoke) Token: 0x060011D5 RID: 4565
		private delegate void set_lightShadowCasterModeDelegate(IntPtr @this, LightShadowCasterMode value);

		// Token: 0x02000391 RID: 913
		// (Invoke) Token: 0x060011D7 RID: 4567
		private delegate void get_boundingSphereOverride_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000392 RID: 914
		// (Invoke) Token: 0x060011D9 RID: 4569
		private delegate void set_boundingSphereOverride_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000393 RID: 915
		// (Invoke) Token: 0x060011DB RID: 4571
		private delegate void get_shadowMatrixOverride_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000394 RID: 916
		// (Invoke) Token: 0x060011DD RID: 4573
		private delegate void set_shadowMatrixOverride_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000395 RID: 917
		// (Invoke) Token: 0x060011DF RID: 4575
		private delegate void set_bakingOutput_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
