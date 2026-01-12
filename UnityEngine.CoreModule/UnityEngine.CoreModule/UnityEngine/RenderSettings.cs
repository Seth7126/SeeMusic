using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020002C7 RID: 711
	public sealed class RenderSettings : Object
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00028968 File Offset: 0x00026B68
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x000289AC File Offset: 0x00026BAC
		public unsafe static bool fog
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764704, RefRangeEnd = 764705, XrefRangeStart = 764702, XrefRangeEnd = 764704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_fog_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764705, XrefRangeEnd = 764707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_set_fog_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x000289F4 File Offset: 0x00026BF4
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x000291F2 File Offset: 0x000273F2
		public unsafe static Color ambientSkyColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764709, RefRangeEnd = 764710, XrefRangeStart = 764707, XrefRangeEnd = 764709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientSkyColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				RenderSettings.set_ambientSkyColor_Injected(ref value);
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00028A38 File Offset: 0x00026C38
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x000291FB File Offset: 0x000273FB
		public unsafe static Color ambientEquatorColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764712, RefRangeEnd = 764713, XrefRangeStart = 764710, XrefRangeEnd = 764712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientEquatorColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				RenderSettings.set_ambientEquatorColor_Injected(ref value);
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x00028A7C File Offset: 0x00026C7C
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00029204 File Offset: 0x00027404
		public unsafe static Color ambientGroundColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764715, RefRangeEnd = 764716, XrefRangeStart = 764713, XrefRangeEnd = 764715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientGroundColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				RenderSettings.set_ambientGroundColor_Injected(ref value);
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x00028AC0 File Offset: 0x00026CC0
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x0002924A File Offset: 0x0002744A
		public unsafe static Color subtractiveShadowColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764718, RefRangeEnd = 764719, XrefRangeStart = 764716, XrefRangeEnd = 764718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_subtractiveShadowColor_Public_Static_get_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				RenderSettings.set_subtractiveShadowColor_Injected(ref value);
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00028B04 File Offset: 0x00026D04
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x00029253 File Offset: 0x00027453
		public unsafe static Material skybox
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 764721, RefRangeEnd = 764724, XrefRangeStart = 764719, XrefRangeEnd = 764721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_skybox_Public_Static_get_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
			set
			{
				RenderSettings.set_skyboxDelegateField(IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00028B4C File Offset: 0x00026D4C
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x00029268 File Offset: 0x00027468
		public unsafe static Light sun
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 764726, RefRangeEnd = 764729, XrefRangeStart = 764724, XrefRangeEnd = 764726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_sun_Public_Static_get_Light_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Light>(intPtr3) : null;
			}
			set
			{
				RenderSettings.set_sunDelegateField(IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00028B94 File Offset: 0x00026D94
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x0002927D File Offset: 0x0002747D
		public unsafe static UnityEngine.Rendering.SphericalHarmonicsL2 ambientProbe
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764731, RefRangeEnd = 764732, XrefRangeStart = 764729, XrefRangeEnd = 764731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientProbe_Public_Static_get_SphericalHarmonicsL2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				RenderSettings.set_ambientProbe_Injected(ref value);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x00028BD8 File Offset: 0x00026DD8
		// (set) Token: 0x06000E38 RID: 3640 RVA: 0x000292CC File Offset: 0x000274CC
		public unsafe static float reflectionIntensity
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 764734, RefRangeEnd = 764735, XrefRangeStart = 764732, XrefRangeEnd = 764734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_reflectionIntensity_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				RenderSettings.set_reflectionIntensityDelegateField(value);
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x00028C1C File Offset: 0x00026E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764735, XrefRangeEnd = 764737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_ambientSkyColor_Injected(out Color ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientSkyColor_Injected_Private_Static_Void_byref_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00028C64 File Offset: 0x00026E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764737, XrefRangeEnd = 764739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_ambientEquatorColor_Injected(out Color ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientEquatorColor_Injected_Private_Static_Void_byref_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x00028CAC File Offset: 0x00026EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764739, XrefRangeEnd = 764741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_ambientGroundColor_Injected(out Color ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientGroundColor_Injected_Private_Static_Void_byref_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x00028CF4 File Offset: 0x00026EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764741, XrefRangeEnd = 764743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_subtractiveShadowColor_Injected(out Color ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_subtractiveShadowColor_Injected_Private_Static_Void_byref_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x00028D3C File Offset: 0x00026F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 764743, XrefRangeEnd = 764745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_ambientProbe_Injected(out UnityEngine.Rendering.SphericalHarmonicsL2 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderSettings.NativeMethodInfoPtr_get_ambientProbe_Injected_Private_Static_Void_byref_SphericalHarmonicsL2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x00028D84 File Offset: 0x00026F84
		// Note: this type is marked as 'beforefieldinit'.
		static RenderSettings()
		{
			Il2CppClassPointerStore<RenderSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "RenderSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr);
			RenderSettings.NativeMethodInfoPtr_get_fog_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664144);
			RenderSettings.NativeMethodInfoPtr_set_fog_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664145);
			RenderSettings.NativeMethodInfoPtr_get_ambientSkyColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664146);
			RenderSettings.NativeMethodInfoPtr_get_ambientEquatorColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664147);
			RenderSettings.NativeMethodInfoPtr_get_ambientGroundColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664148);
			RenderSettings.NativeMethodInfoPtr_get_subtractiveShadowColor_Public_Static_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664149);
			RenderSettings.NativeMethodInfoPtr_get_skybox_Public_Static_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664150);
			RenderSettings.NativeMethodInfoPtr_get_sun_Public_Static_get_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664151);
			RenderSettings.NativeMethodInfoPtr_get_ambientProbe_Public_Static_get_SphericalHarmonicsL2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664152);
			RenderSettings.NativeMethodInfoPtr_get_reflectionIntensity_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664153);
			RenderSettings.NativeMethodInfoPtr_get_ambientSkyColor_Injected_Private_Static_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664154);
			RenderSettings.NativeMethodInfoPtr_get_ambientEquatorColor_Injected_Private_Static_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664155);
			RenderSettings.NativeMethodInfoPtr_get_ambientGroundColor_Injected_Private_Static_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664156);
			RenderSettings.NativeMethodInfoPtr_get_subtractiveShadowColor_Injected_Private_Static_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664157);
			RenderSettings.NativeMethodInfoPtr_get_ambientProbe_Injected_Private_Static_Void_byref_SphericalHarmonicsL2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderSettings>.NativeClassPtr, 100664158);
			RenderSettings.get_fogStartDistanceDelegateField = IL2CPP.ResolveICall<RenderSettings.get_fogStartDistanceDelegate>("UnityEngine.RenderSettings::get_fogStartDistance");
			RenderSettings.set_fogStartDistanceDelegateField = IL2CPP.ResolveICall<RenderSettings.set_fogStartDistanceDelegate>("UnityEngine.RenderSettings::set_fogStartDistance");
			RenderSettings.get_fogEndDistanceDelegateField = IL2CPP.ResolveICall<RenderSettings.get_fogEndDistanceDelegate>("UnityEngine.RenderSettings::get_fogEndDistance");
			RenderSettings.set_fogEndDistanceDelegateField = IL2CPP.ResolveICall<RenderSettings.set_fogEndDistanceDelegate>("UnityEngine.RenderSettings::set_fogEndDistance");
			RenderSettings.get_fogModeDelegateField = IL2CPP.ResolveICall<RenderSettings.get_fogModeDelegate>("UnityEngine.RenderSettings::get_fogMode");
			RenderSettings.set_fogModeDelegateField = IL2CPP.ResolveICall<RenderSettings.set_fogModeDelegate>("UnityEngine.RenderSettings::set_fogMode");
			RenderSettings.get_fogDensityDelegateField = IL2CPP.ResolveICall<RenderSettings.get_fogDensityDelegate>("UnityEngine.RenderSettings::get_fogDensity");
			RenderSettings.set_fogDensityDelegateField = IL2CPP.ResolveICall<RenderSettings.set_fogDensityDelegate>("UnityEngine.RenderSettings::set_fogDensity");
			RenderSettings.get_ambientModeDelegateField = IL2CPP.ResolveICall<RenderSettings.get_ambientModeDelegate>("UnityEngine.RenderSettings::get_ambientMode");
			RenderSettings.set_ambientModeDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientModeDelegate>("UnityEngine.RenderSettings::set_ambientMode");
			RenderSettings.get_ambientIntensityDelegateField = IL2CPP.ResolveICall<RenderSettings.get_ambientIntensityDelegate>("UnityEngine.RenderSettings::get_ambientIntensity");
			RenderSettings.set_ambientIntensityDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientIntensityDelegate>("UnityEngine.RenderSettings::set_ambientIntensity");
			RenderSettings.set_skyboxDelegateField = IL2CPP.ResolveICall<RenderSettings.set_skyboxDelegate>("UnityEngine.RenderSettings::set_skybox");
			RenderSettings.set_sunDelegateField = IL2CPP.ResolveICall<RenderSettings.set_sunDelegate>("UnityEngine.RenderSettings::set_sun");
			RenderSettings.get_customReflectionDelegateField = IL2CPP.ResolveICall<RenderSettings.get_customReflectionDelegate>("UnityEngine.RenderSettings::get_customReflection");
			RenderSettings.set_customReflectionDelegateField = IL2CPP.ResolveICall<RenderSettings.set_customReflectionDelegate>("UnityEngine.RenderSettings::set_customReflection");
			RenderSettings.set_reflectionIntensityDelegateField = IL2CPP.ResolveICall<RenderSettings.set_reflectionIntensityDelegate>("UnityEngine.RenderSettings::set_reflectionIntensity");
			RenderSettings.get_reflectionBouncesDelegateField = IL2CPP.ResolveICall<RenderSettings.get_reflectionBouncesDelegate>("UnityEngine.RenderSettings::get_reflectionBounces");
			RenderSettings.set_reflectionBouncesDelegateField = IL2CPP.ResolveICall<RenderSettings.set_reflectionBouncesDelegate>("UnityEngine.RenderSettings::set_reflectionBounces");
			RenderSettings.get_defaultReflectionDelegateField = IL2CPP.ResolveICall<RenderSettings.get_defaultReflectionDelegate>("UnityEngine.RenderSettings::get_defaultReflection");
			RenderSettings.get_defaultReflectionModeDelegateField = IL2CPP.ResolveICall<RenderSettings.get_defaultReflectionModeDelegate>("UnityEngine.RenderSettings::get_defaultReflectionMode");
			RenderSettings.set_defaultReflectionModeDelegateField = IL2CPP.ResolveICall<RenderSettings.set_defaultReflectionModeDelegate>("UnityEngine.RenderSettings::set_defaultReflectionMode");
			RenderSettings.get_defaultReflectionResolutionDelegateField = IL2CPP.ResolveICall<RenderSettings.get_defaultReflectionResolutionDelegate>("UnityEngine.RenderSettings::get_defaultReflectionResolution");
			RenderSettings.set_defaultReflectionResolutionDelegateField = IL2CPP.ResolveICall<RenderSettings.set_defaultReflectionResolutionDelegate>("UnityEngine.RenderSettings::set_defaultReflectionResolution");
			RenderSettings.get_haloStrengthDelegateField = IL2CPP.ResolveICall<RenderSettings.get_haloStrengthDelegate>("UnityEngine.RenderSettings::get_haloStrength");
			RenderSettings.set_haloStrengthDelegateField = IL2CPP.ResolveICall<RenderSettings.set_haloStrengthDelegate>("UnityEngine.RenderSettings::set_haloStrength");
			RenderSettings.get_flareStrengthDelegateField = IL2CPP.ResolveICall<RenderSettings.get_flareStrengthDelegate>("UnityEngine.RenderSettings::get_flareStrength");
			RenderSettings.set_flareStrengthDelegateField = IL2CPP.ResolveICall<RenderSettings.set_flareStrengthDelegate>("UnityEngine.RenderSettings::set_flareStrength");
			RenderSettings.get_flareFadeSpeedDelegateField = IL2CPP.ResolveICall<RenderSettings.get_flareFadeSpeedDelegate>("UnityEngine.RenderSettings::get_flareFadeSpeed");
			RenderSettings.set_flareFadeSpeedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_flareFadeSpeedDelegate>("UnityEngine.RenderSettings::set_flareFadeSpeed");
			RenderSettings.GetRenderSettingsDelegateField = IL2CPP.ResolveICall<RenderSettings.GetRenderSettingsDelegate>("UnityEngine.RenderSettings::GetRenderSettings");
			RenderSettings.ResetDelegateField = IL2CPP.ResolveICall<RenderSettings.ResetDelegate>("UnityEngine.RenderSettings::Reset");
			RenderSettings.get_fogColor_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.get_fogColor_InjectedDelegate>("UnityEngine.RenderSettings::get_fogColor_Injected");
			RenderSettings.set_fogColor_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_fogColor_InjectedDelegate>("UnityEngine.RenderSettings::set_fogColor_Injected");
			RenderSettings.set_ambientSkyColor_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientSkyColor_InjectedDelegate>("UnityEngine.RenderSettings::set_ambientSkyColor_Injected");
			RenderSettings.set_ambientEquatorColor_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientEquatorColor_InjectedDelegate>("UnityEngine.RenderSettings::set_ambientEquatorColor_Injected");
			RenderSettings.set_ambientGroundColor_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientGroundColor_InjectedDelegate>("UnityEngine.RenderSettings::set_ambientGroundColor_Injected");
			RenderSettings.get_ambientLight_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.get_ambientLight_InjectedDelegate>("UnityEngine.RenderSettings::get_ambientLight_Injected");
			RenderSettings.set_ambientLight_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientLight_InjectedDelegate>("UnityEngine.RenderSettings::set_ambientLight_Injected");
			RenderSettings.set_subtractiveShadowColor_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_subtractiveShadowColor_InjectedDelegate>("UnityEngine.RenderSettings::set_subtractiveShadowColor_Injected");
			RenderSettings.set_ambientProbe_InjectedDelegateField = IL2CPP.ResolveICall<RenderSettings.set_ambientProbe_InjectedDelegate>("UnityEngine.RenderSettings::set_ambientProbe_Injected");
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public RenderSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00029147 File Offset: 0x00027347
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00029153 File Offset: 0x00027353
		public static float fogStartDistance
		{
			get
			{
				return RenderSettings.get_fogStartDistanceDelegateField();
			}
			set
			{
				RenderSettings.set_fogStartDistanceDelegateField(value);
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00029163 File Offset: 0x00027363
		// (set) Token: 0x06000E22 RID: 3618 RVA: 0x0002916F File Offset: 0x0002736F
		public static float fogEndDistance
		{
			get
			{
				return RenderSettings.get_fogEndDistanceDelegateField();
			}
			set
			{
				RenderSettings.set_fogEndDistanceDelegateField(value);
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0002917F File Offset: 0x0002737F
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x0002918B File Offset: 0x0002738B
		public static FogMode fogMode
		{
			get
			{
				return RenderSettings.get_fogModeDelegateField();
			}
			set
			{
				RenderSettings.set_fogModeDelegateField(value);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0002919C File Offset: 0x0002739C
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x000291B1 File Offset: 0x000273B1
		public static Color fogColor
		{
			get
			{
				Color color;
				RenderSettings.get_fogColor_Injected(out color);
				return color;
			}
			set
			{
				RenderSettings.set_fogColor_Injected(ref value);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x000291BA File Offset: 0x000273BA
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x000291C6 File Offset: 0x000273C6
		public static float fogDensity
		{
			get
			{
				return RenderSettings.get_fogDensityDelegateField();
			}
			set
			{
				RenderSettings.set_fogDensityDelegateField(value);
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x000291D6 File Offset: 0x000273D6
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x000291E2 File Offset: 0x000273E2
		public static UnityEngine.Rendering.AmbientMode ambientMode
		{
			get
			{
				return RenderSettings.get_ambientModeDelegateField();
			}
			set
			{
				RenderSettings.set_ambientModeDelegateField(value);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x0002920D File Offset: 0x0002740D
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x00029219 File Offset: 0x00027419
		public static float ambientIntensity
		{
			get
			{
				return RenderSettings.get_ambientIntensityDelegateField();
			}
			set
			{
				RenderSettings.set_ambientIntensityDelegateField(value);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x0002922C File Offset: 0x0002742C
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x00029241 File Offset: 0x00027441
		public static Color ambientLight
		{
			get
			{
				Color color;
				RenderSettings.get_ambientLight_Injected(out color);
				return color;
			}
			set
			{
				RenderSettings.set_ambientLight_Injected(ref value);
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00029288 File Offset: 0x00027488
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x000292B7 File Offset: 0x000274B7
		public static Texture customReflection
		{
			get
			{
				IntPtr intPtr = RenderSettings.get_customReflectionDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				RenderSettings.set_customReflectionDelegateField(IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x000292DC File Offset: 0x000274DC
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x000292E8 File Offset: 0x000274E8
		public static int reflectionBounces
		{
			get
			{
				return RenderSettings.get_reflectionBouncesDelegateField();
			}
			set
			{
				RenderSettings.set_reflectionBouncesDelegateField(value);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x000292F8 File Offset: 0x000274F8
		public static Cubemap defaultReflection
		{
			get
			{
				IntPtr intPtr = RenderSettings.get_defaultReflectionDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr2) : null;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00029327 File Offset: 0x00027527
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x00029333 File Offset: 0x00027533
		public static UnityEngine.Rendering.DefaultReflectionMode defaultReflectionMode
		{
			get
			{
				return RenderSettings.get_defaultReflectionModeDelegateField();
			}
			set
			{
				RenderSettings.set_defaultReflectionModeDelegateField(value);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00029343 File Offset: 0x00027543
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x0002934F File Offset: 0x0002754F
		public static int defaultReflectionResolution
		{
			get
			{
				return RenderSettings.get_defaultReflectionResolutionDelegateField();
			}
			set
			{
				RenderSettings.set_defaultReflectionResolutionDelegateField(value);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0002935F File Offset: 0x0002755F
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x0002936B File Offset: 0x0002756B
		public static float haloStrength
		{
			get
			{
				return RenderSettings.get_haloStrengthDelegateField();
			}
			set
			{
				RenderSettings.set_haloStrengthDelegateField(value);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0002937B File Offset: 0x0002757B
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x00029387 File Offset: 0x00027587
		public static float flareStrength
		{
			get
			{
				return RenderSettings.get_flareStrengthDelegateField();
			}
			set
			{
				RenderSettings.set_flareStrengthDelegateField(value);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x00029397 File Offset: 0x00027597
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x000293A3 File Offset: 0x000275A3
		public static float flareFadeSpeed
		{
			get
			{
				return RenderSettings.get_flareFadeSpeedDelegateField();
			}
			set
			{
				RenderSettings.set_flareFadeSpeedDelegateField(value);
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000293B4 File Offset: 0x000275B4
		public static Object GetRenderSettings()
		{
			IntPtr intPtr = RenderSettings.GetRenderSettingsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000293E3 File Offset: 0x000275E3
		public static void Reset()
		{
			RenderSettings.ResetDelegateField();
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x000293F0 File Offset: 0x000275F0
		// (set) Token: 0x06000E49 RID: 3657 RVA: 0x00029407 File Offset: 0x00027607
		public static float ambientSkyboxAmount
		{
			get
			{
				return RenderSettings.ambientIntensity;
			}
			set
			{
				RenderSettings.ambientIntensity = value;
			}
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x00029411 File Offset: 0x00027611
		public static void get_fogColor_Injected(out Color ret)
		{
			RenderSettings.get_fogColor_InjectedDelegateField(out ret);
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00029421 File Offset: 0x00027621
		public static void set_fogColor_Injected(ref Color value)
		{
			RenderSettings.set_fogColor_InjectedDelegateField(ref value);
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00029431 File Offset: 0x00027631
		public static void set_ambientSkyColor_Injected(ref Color value)
		{
			RenderSettings.set_ambientSkyColor_InjectedDelegateField(ref value);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00029441 File Offset: 0x00027641
		public static void set_ambientEquatorColor_Injected(ref Color value)
		{
			RenderSettings.set_ambientEquatorColor_InjectedDelegateField(ref value);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00029451 File Offset: 0x00027651
		public static void set_ambientGroundColor_Injected(ref Color value)
		{
			RenderSettings.set_ambientGroundColor_InjectedDelegateField(ref value);
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00029461 File Offset: 0x00027661
		public static void get_ambientLight_Injected(out Color ret)
		{
			RenderSettings.get_ambientLight_InjectedDelegateField(out ret);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00029471 File Offset: 0x00027671
		public static void set_ambientLight_Injected(ref Color value)
		{
			RenderSettings.set_ambientLight_InjectedDelegateField(ref value);
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00029481 File Offset: 0x00027681
		public static void set_subtractiveShadowColor_Injected(ref Color value)
		{
			RenderSettings.set_subtractiveShadowColor_InjectedDelegateField(ref value);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00029491 File Offset: 0x00027691
		public static void set_ambientProbe_Injected(ref UnityEngine.Rendering.SphericalHarmonicsL2 value)
		{
			RenderSettings.set_ambientProbe_InjectedDelegateField(ref value);
		}

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeMethodInfoPtr_get_fog_Public_Static_get_Boolean_0;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeMethodInfoPtr_set_fog_Public_Static_set_Void_Boolean_0;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientSkyColor_Public_Static_get_Color_0;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientEquatorColor_Public_Static_get_Color_0;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientGroundColor_Public_Static_get_Color_0;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeMethodInfoPtr_get_subtractiveShadowColor_Public_Static_get_Color_0;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeMethodInfoPtr_get_skybox_Public_Static_get_Material_0;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeMethodInfoPtr_get_sun_Public_Static_get_Light_0;

		// Token: 0x040007A1 RID: 1953
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientProbe_Public_Static_get_SphericalHarmonicsL2_0;

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeMethodInfoPtr_get_reflectionIntensity_Public_Static_get_Single_0;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientSkyColor_Injected_Private_Static_Void_byref_Color_0;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientEquatorColor_Injected_Private_Static_Void_byref_Color_0;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientGroundColor_Injected_Private_Static_Void_byref_Color_0;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeMethodInfoPtr_get_subtractiveShadowColor_Injected_Private_Static_Void_byref_Color_0;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeMethodInfoPtr_get_ambientProbe_Injected_Private_Static_Void_byref_SphericalHarmonicsL2_0;

		// Token: 0x040007A8 RID: 1960
		private static readonly RenderSettings.get_fogStartDistanceDelegate get_fogStartDistanceDelegateField;

		// Token: 0x040007A9 RID: 1961
		private static readonly RenderSettings.set_fogStartDistanceDelegate set_fogStartDistanceDelegateField;

		// Token: 0x040007AA RID: 1962
		private static readonly RenderSettings.get_fogEndDistanceDelegate get_fogEndDistanceDelegateField;

		// Token: 0x040007AB RID: 1963
		private static readonly RenderSettings.set_fogEndDistanceDelegate set_fogEndDistanceDelegateField;

		// Token: 0x040007AC RID: 1964
		private static readonly RenderSettings.get_fogModeDelegate get_fogModeDelegateField;

		// Token: 0x040007AD RID: 1965
		private static readonly RenderSettings.set_fogModeDelegate set_fogModeDelegateField;

		// Token: 0x040007AE RID: 1966
		private static readonly RenderSettings.get_fogDensityDelegate get_fogDensityDelegateField;

		// Token: 0x040007AF RID: 1967
		private static readonly RenderSettings.set_fogDensityDelegate set_fogDensityDelegateField;

		// Token: 0x040007B0 RID: 1968
		private static readonly RenderSettings.get_ambientModeDelegate get_ambientModeDelegateField;

		// Token: 0x040007B1 RID: 1969
		private static readonly RenderSettings.set_ambientModeDelegate set_ambientModeDelegateField;

		// Token: 0x040007B2 RID: 1970
		private static readonly RenderSettings.get_ambientIntensityDelegate get_ambientIntensityDelegateField;

		// Token: 0x040007B3 RID: 1971
		private static readonly RenderSettings.set_ambientIntensityDelegate set_ambientIntensityDelegateField;

		// Token: 0x040007B4 RID: 1972
		private static readonly RenderSettings.set_skyboxDelegate set_skyboxDelegateField;

		// Token: 0x040007B5 RID: 1973
		private static readonly RenderSettings.set_sunDelegate set_sunDelegateField;

		// Token: 0x040007B6 RID: 1974
		private static readonly RenderSettings.get_customReflectionDelegate get_customReflectionDelegateField;

		// Token: 0x040007B7 RID: 1975
		private static readonly RenderSettings.set_customReflectionDelegate set_customReflectionDelegateField;

		// Token: 0x040007B8 RID: 1976
		private static readonly RenderSettings.set_reflectionIntensityDelegate set_reflectionIntensityDelegateField;

		// Token: 0x040007B9 RID: 1977
		private static readonly RenderSettings.get_reflectionBouncesDelegate get_reflectionBouncesDelegateField;

		// Token: 0x040007BA RID: 1978
		private static readonly RenderSettings.set_reflectionBouncesDelegate set_reflectionBouncesDelegateField;

		// Token: 0x040007BB RID: 1979
		private static readonly RenderSettings.get_defaultReflectionDelegate get_defaultReflectionDelegateField;

		// Token: 0x040007BC RID: 1980
		private static readonly RenderSettings.get_defaultReflectionModeDelegate get_defaultReflectionModeDelegateField;

		// Token: 0x040007BD RID: 1981
		private static readonly RenderSettings.set_defaultReflectionModeDelegate set_defaultReflectionModeDelegateField;

		// Token: 0x040007BE RID: 1982
		private static readonly RenderSettings.get_defaultReflectionResolutionDelegate get_defaultReflectionResolutionDelegateField;

		// Token: 0x040007BF RID: 1983
		private static readonly RenderSettings.set_defaultReflectionResolutionDelegate set_defaultReflectionResolutionDelegateField;

		// Token: 0x040007C0 RID: 1984
		private static readonly RenderSettings.get_haloStrengthDelegate get_haloStrengthDelegateField;

		// Token: 0x040007C1 RID: 1985
		private static readonly RenderSettings.set_haloStrengthDelegate set_haloStrengthDelegateField;

		// Token: 0x040007C2 RID: 1986
		private static readonly RenderSettings.get_flareStrengthDelegate get_flareStrengthDelegateField;

		// Token: 0x040007C3 RID: 1987
		private static readonly RenderSettings.set_flareStrengthDelegate set_flareStrengthDelegateField;

		// Token: 0x040007C4 RID: 1988
		private static readonly RenderSettings.get_flareFadeSpeedDelegate get_flareFadeSpeedDelegateField;

		// Token: 0x040007C5 RID: 1989
		private static readonly RenderSettings.set_flareFadeSpeedDelegate set_flareFadeSpeedDelegateField;

		// Token: 0x040007C6 RID: 1990
		private static readonly RenderSettings.GetRenderSettingsDelegate GetRenderSettingsDelegateField;

		// Token: 0x040007C7 RID: 1991
		private static readonly RenderSettings.ResetDelegate ResetDelegateField;

		// Token: 0x040007C8 RID: 1992
		private static readonly RenderSettings.get_fogColor_InjectedDelegate get_fogColor_InjectedDelegateField;

		// Token: 0x040007C9 RID: 1993
		private static readonly RenderSettings.set_fogColor_InjectedDelegate set_fogColor_InjectedDelegateField;

		// Token: 0x040007CA RID: 1994
		private static readonly RenderSettings.set_ambientSkyColor_InjectedDelegate set_ambientSkyColor_InjectedDelegateField;

		// Token: 0x040007CB RID: 1995
		private static readonly RenderSettings.set_ambientEquatorColor_InjectedDelegate set_ambientEquatorColor_InjectedDelegateField;

		// Token: 0x040007CC RID: 1996
		private static readonly RenderSettings.set_ambientGroundColor_InjectedDelegate set_ambientGroundColor_InjectedDelegateField;

		// Token: 0x040007CD RID: 1997
		private static readonly RenderSettings.get_ambientLight_InjectedDelegate get_ambientLight_InjectedDelegateField;

		// Token: 0x040007CE RID: 1998
		private static readonly RenderSettings.set_ambientLight_InjectedDelegate set_ambientLight_InjectedDelegateField;

		// Token: 0x040007CF RID: 1999
		private static readonly RenderSettings.set_subtractiveShadowColor_InjectedDelegate set_subtractiveShadowColor_InjectedDelegateField;

		// Token: 0x040007D0 RID: 2000
		private static readonly RenderSettings.set_ambientProbe_InjectedDelegate set_ambientProbe_InjectedDelegateField;

		// Token: 0x020002C8 RID: 712
		// (Invoke) Token: 0x06000E54 RID: 3668
		private delegate float get_fogStartDistanceDelegate();

		// Token: 0x020002C9 RID: 713
		// (Invoke) Token: 0x06000E56 RID: 3670
		private delegate void set_fogStartDistanceDelegate(float value);

		// Token: 0x020002CA RID: 714
		// (Invoke) Token: 0x06000E58 RID: 3672
		private delegate float get_fogEndDistanceDelegate();

		// Token: 0x020002CB RID: 715
		// (Invoke) Token: 0x06000E5A RID: 3674
		private delegate void set_fogEndDistanceDelegate(float value);

		// Token: 0x020002CC RID: 716
		// (Invoke) Token: 0x06000E5C RID: 3676
		private delegate FogMode get_fogModeDelegate();

		// Token: 0x020002CD RID: 717
		// (Invoke) Token: 0x06000E5E RID: 3678
		private delegate void set_fogModeDelegate(FogMode value);

		// Token: 0x020002CE RID: 718
		// (Invoke) Token: 0x06000E60 RID: 3680
		private delegate float get_fogDensityDelegate();

		// Token: 0x020002CF RID: 719
		// (Invoke) Token: 0x06000E62 RID: 3682
		private delegate void set_fogDensityDelegate(float value);

		// Token: 0x020002D0 RID: 720
		// (Invoke) Token: 0x06000E64 RID: 3684
		private delegate UnityEngine.Rendering.AmbientMode get_ambientModeDelegate();

		// Token: 0x020002D1 RID: 721
		// (Invoke) Token: 0x06000E66 RID: 3686
		private delegate void set_ambientModeDelegate(UnityEngine.Rendering.AmbientMode value);

		// Token: 0x020002D2 RID: 722
		// (Invoke) Token: 0x06000E68 RID: 3688
		private delegate float get_ambientIntensityDelegate();

		// Token: 0x020002D3 RID: 723
		// (Invoke) Token: 0x06000E6A RID: 3690
		private delegate void set_ambientIntensityDelegate(float value);

		// Token: 0x020002D4 RID: 724
		// (Invoke) Token: 0x06000E6C RID: 3692
		private delegate void set_skyboxDelegate(IntPtr value);

		// Token: 0x020002D5 RID: 725
		// (Invoke) Token: 0x06000E6E RID: 3694
		private delegate void set_sunDelegate(IntPtr value);

		// Token: 0x020002D6 RID: 726
		// (Invoke) Token: 0x06000E70 RID: 3696
		private delegate IntPtr get_customReflectionDelegate();

		// Token: 0x020002D7 RID: 727
		// (Invoke) Token: 0x06000E72 RID: 3698
		private delegate void set_customReflectionDelegate(IntPtr value);

		// Token: 0x020002D8 RID: 728
		// (Invoke) Token: 0x06000E74 RID: 3700
		private delegate void set_reflectionIntensityDelegate(float value);

		// Token: 0x020002D9 RID: 729
		// (Invoke) Token: 0x06000E76 RID: 3702
		private delegate int get_reflectionBouncesDelegate();

		// Token: 0x020002DA RID: 730
		// (Invoke) Token: 0x06000E78 RID: 3704
		private delegate void set_reflectionBouncesDelegate(int value);

		// Token: 0x020002DB RID: 731
		// (Invoke) Token: 0x06000E7A RID: 3706
		private delegate IntPtr get_defaultReflectionDelegate();

		// Token: 0x020002DC RID: 732
		// (Invoke) Token: 0x06000E7C RID: 3708
		private delegate UnityEngine.Rendering.DefaultReflectionMode get_defaultReflectionModeDelegate();

		// Token: 0x020002DD RID: 733
		// (Invoke) Token: 0x06000E7E RID: 3710
		private delegate void set_defaultReflectionModeDelegate(UnityEngine.Rendering.DefaultReflectionMode value);

		// Token: 0x020002DE RID: 734
		// (Invoke) Token: 0x06000E80 RID: 3712
		private delegate int get_defaultReflectionResolutionDelegate();

		// Token: 0x020002DF RID: 735
		// (Invoke) Token: 0x06000E82 RID: 3714
		private delegate void set_defaultReflectionResolutionDelegate(int value);

		// Token: 0x020002E0 RID: 736
		// (Invoke) Token: 0x06000E84 RID: 3716
		private delegate float get_haloStrengthDelegate();

		// Token: 0x020002E1 RID: 737
		// (Invoke) Token: 0x06000E86 RID: 3718
		private delegate void set_haloStrengthDelegate(float value);

		// Token: 0x020002E2 RID: 738
		// (Invoke) Token: 0x06000E88 RID: 3720
		private delegate float get_flareStrengthDelegate();

		// Token: 0x020002E3 RID: 739
		// (Invoke) Token: 0x06000E8A RID: 3722
		private delegate void set_flareStrengthDelegate(float value);

		// Token: 0x020002E4 RID: 740
		// (Invoke) Token: 0x06000E8C RID: 3724
		private delegate float get_flareFadeSpeedDelegate();

		// Token: 0x020002E5 RID: 741
		// (Invoke) Token: 0x06000E8E RID: 3726
		private delegate void set_flareFadeSpeedDelegate(float value);

		// Token: 0x020002E6 RID: 742
		// (Invoke) Token: 0x06000E90 RID: 3728
		private delegate IntPtr GetRenderSettingsDelegate();

		// Token: 0x020002E7 RID: 743
		// (Invoke) Token: 0x06000E92 RID: 3730
		private delegate void ResetDelegate();

		// Token: 0x020002E8 RID: 744
		// (Invoke) Token: 0x06000E94 RID: 3732
		private delegate void get_fogColor_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x020002E9 RID: 745
		// (Invoke) Token: 0x06000E96 RID: 3734
		private delegate void set_fogColor_InjectedDelegate(IntPtr value);

		// Token: 0x020002EA RID: 746
		// (Invoke) Token: 0x06000E98 RID: 3736
		private delegate void set_ambientSkyColor_InjectedDelegate(IntPtr value);

		// Token: 0x020002EB RID: 747
		// (Invoke) Token: 0x06000E9A RID: 3738
		private delegate void set_ambientEquatorColor_InjectedDelegate(IntPtr value);

		// Token: 0x020002EC RID: 748
		// (Invoke) Token: 0x06000E9C RID: 3740
		private delegate void set_ambientGroundColor_InjectedDelegate(IntPtr value);

		// Token: 0x020002ED RID: 749
		// (Invoke) Token: 0x06000E9E RID: 3742
		private delegate void get_ambientLight_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x020002EE RID: 750
		// (Invoke) Token: 0x06000EA0 RID: 3744
		private delegate void set_ambientLight_InjectedDelegate(IntPtr value);

		// Token: 0x020002EF RID: 751
		// (Invoke) Token: 0x06000EA2 RID: 3746
		private delegate void set_subtractiveShadowColor_InjectedDelegate(IntPtr value);

		// Token: 0x020002F0 RID: 752
		// (Invoke) Token: 0x06000EA4 RID: 3748
		private delegate void set_ambientProbe_InjectedDelegate(IntPtr value);
	}
}
