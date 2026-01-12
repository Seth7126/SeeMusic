using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000220 RID: 544
	public sealed class LightProbes : Object
	{
		// Token: 0x06000B0E RID: 2830 RVA: 0x0002354C File Offset: 0x0002174C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762955, XrefRangeEnd = 762957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_CallTetrahedralizationCompletedFunction()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightProbes.NativeMethodInfoPtr_Internal_CallTetrahedralizationCompletedFunction_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00023580 File Offset: 0x00021780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762957, XrefRangeEnd = 762959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_CallNeedsRetetrahedralizationFunction()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightProbes.NativeMethodInfoPtr_Internal_CallNeedsRetetrahedralizationFunction_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000235B4 File Offset: 0x000217B4
		// Note: this type is marked as 'beforefieldinit'.
		static LightProbes()
		{
			Il2CppClassPointerStore<LightProbes>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "LightProbes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightProbes>.NativeClassPtr);
			LightProbes.NativeFieldInfoPtr_tetrahedralizationCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightProbes>.NativeClassPtr, "tetrahedralizationCompleted");
			LightProbes.NativeFieldInfoPtr_needsRetetrahedralization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightProbes>.NativeClassPtr, "needsRetetrahedralization");
			LightProbes.NativeMethodInfoPtr_Internal_CallTetrahedralizationCompletedFunction_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightProbes>.NativeClassPtr, 100664054);
			LightProbes.NativeMethodInfoPtr_Internal_CallNeedsRetetrahedralizationFunction_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightProbes>.NativeClassPtr, 100664055);
			LightProbes.TetrahedralizeDelegateField = IL2CPP.ResolveICall<LightProbes.TetrahedralizeDelegate>("UnityEngine.LightProbes::Tetrahedralize");
			LightProbes.TetrahedralizeAsyncDelegateField = IL2CPP.ResolveICall<LightProbes.TetrahedralizeAsyncDelegate>("UnityEngine.LightProbes::TetrahedralizeAsync");
			LightProbes.AreLightProbesAllowedDelegateField = IL2CPP.ResolveICall<LightProbes.AreLightProbesAllowedDelegate>("UnityEngine.LightProbes::AreLightProbesAllowed");
			LightProbes.CalculateInterpolatedLightAndOcclusionProbes_InternalDelegateField = IL2CPP.ResolveICall<LightProbes.CalculateInterpolatedLightAndOcclusionProbes_InternalDelegate>("UnityEngine.LightProbes::CalculateInterpolatedLightAndOcclusionProbes_Internal");
			LightProbes.get_positionsDelegateField = IL2CPP.ResolveICall<LightProbes.get_positionsDelegate>("UnityEngine.LightProbes::get_positions");
			LightProbes.get_bakedProbesDelegateField = IL2CPP.ResolveICall<LightProbes.get_bakedProbesDelegate>("UnityEngine.LightProbes::get_bakedProbes");
			LightProbes.set_bakedProbesDelegateField = IL2CPP.ResolveICall<LightProbes.set_bakedProbesDelegate>("UnityEngine.LightProbes::set_bakedProbes");
			LightProbes.get_countDelegateField = IL2CPP.ResolveICall<LightProbes.get_countDelegate>("UnityEngine.LightProbes::get_count");
			LightProbes.get_cellCountDelegateField = IL2CPP.ResolveICall<LightProbes.get_cellCountDelegate>("UnityEngine.LightProbes::get_cellCount");
			LightProbes.GetCountDelegateField = IL2CPP.ResolveICall<LightProbes.GetCountDelegate>("UnityEngine.LightProbes::GetCount");
			LightProbes.GetInterpolatedProbe_InjectedDelegateField = IL2CPP.ResolveICall<LightProbes.GetInterpolatedProbe_InjectedDelegate>("UnityEngine.LightProbes::GetInterpolatedProbe_Injected");
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public LightProbes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000236DC File Offset: 0x000218DC
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00023707 File Offset: 0x00021907
		public unsafe static Action tetrahedralizationCompleted
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LightProbes.NativeFieldInfoPtr_tetrahedralizationCompleted, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LightProbes.NativeFieldInfoPtr_tetrahedralizationCompleted, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0002371C File Offset: 0x0002191C
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00023747 File Offset: 0x00021947
		public unsafe static Action needsRetetrahedralization
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LightProbes.NativeFieldInfoPtr_needsRetetrahedralization, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LightProbes.NativeFieldInfoPtr_needsRetetrahedralization, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0000854F File Offset: 0x0000674F
		public void GetInterpolatedLightProbe(Vector3 position, Renderer renderer, Il2CppStructArray<float> coefficients)
		{
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0002375C File Offset: 0x0002195C
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x0000854F File Offset: 0x0000674F
		public Il2CppStructArray<float> coefficients
		{
			get
			{
				return new float[0];
			}
			set
			{
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00023774 File Offset: 0x00021974
		public static void Tetrahedralize()
		{
			LightProbes.TetrahedralizeDelegateField();
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00023780 File Offset: 0x00021980
		public static void TetrahedralizeAsync()
		{
			LightProbes.TetrahedralizeAsyncDelegateField();
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0002378C File Offset: 0x0002198C
		public static void GetInterpolatedProbe(Vector3 position, Renderer renderer, out UnityEngine.Rendering.SphericalHarmonicsL2 probe)
		{
			LightProbes.GetInterpolatedProbe_Injected(ref position, renderer, out probe);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00023797 File Offset: 0x00021997
		public static bool AreLightProbesAllowed(Renderer renderer)
		{
			return LightProbes.AreLightProbesAllowedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(renderer));
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000237AC File Offset: 0x000219AC
		public static void CalculateInterpolatedLightAndOcclusionProbes(Il2CppStructArray<Vector3> positions, Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes, Il2CppStructArray<Vector4> occlusionProbes)
		{
			bool flag = positions == null;
			if (flag)
			{
				throw new ArgumentNullException("positions");
			}
			bool flag2 = lightProbes == null && occlusionProbes == null;
			if (flag2)
			{
				throw new ArgumentException("Argument lightProbes and occlusionProbes cannot both be null.");
			}
			bool flag3 = lightProbes != null && lightProbes.Length < positions.Length;
			if (flag3)
			{
				throw new ArgumentException("lightProbes", "Argument lightProbes has less elements than positions");
			}
			bool flag4 = occlusionProbes != null && occlusionProbes.Length < positions.Length;
			if (flag4)
			{
				throw new ArgumentException("occlusionProbes", "Argument occlusionProbes has less elements than positions");
			}
			LightProbes.CalculateInterpolatedLightAndOcclusionProbes_Internal(positions, positions.Length, lightProbes, occlusionProbes);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void CalculateInterpolatedLightAndOcclusionProbes(List<Vector3> positions, List<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes, List<Vector4> occlusionProbes)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00023836 File Offset: 0x00021A36
		public static void CalculateInterpolatedLightAndOcclusionProbes_Internal(Il2CppStructArray<Vector3> positions, int positionsCount, Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2> lightProbes, Il2CppStructArray<Vector4> occlusionProbes)
		{
			LightProbes.CalculateInterpolatedLightAndOcclusionProbes_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(positions), positionsCount, IL2CPP.Il2CppObjectBaseToPtr(lightProbes), IL2CPP.Il2CppObjectBaseToPtr(occlusionProbes));
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00023864 File Offset: 0x00021A64
		public Il2CppStructArray<Vector3> positions
		{
			get
			{
				IntPtr intPtr = LightProbes.get_positionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0002389C File Offset: 0x00021A9C
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x000238D1 File Offset: 0x00021AD1
		public Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2> bakedProbes
		{
			get
			{
				IntPtr intPtr = LightProbes.get_bakedProbesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<UnityEngine.Rendering.SphericalHarmonicsL2>>(intPtr2) : null;
			}
			set
			{
				LightProbes.set_bakedProbesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x000238EC File Offset: 0x00021AEC
		public int count
		{
			get
			{
				return LightProbes.get_countDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x000238FE File Offset: 0x00021AFE
		public int cellCount
		{
			get
			{
				return LightProbes.get_cellCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00023910 File Offset: 0x00021B10
		public static int GetCount()
		{
			return LightProbes.GetCountDelegateField();
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0002391C File Offset: 0x00021B1C
		public static void GetInterpolatedProbe_Injected(ref Vector3 position, Renderer renderer, out UnityEngine.Rendering.SphericalHarmonicsL2 probe)
		{
			LightProbes.GetInterpolatedProbe_InjectedDelegateField(ref position, IL2CPP.Il2CppObjectBaseToPtr(renderer), out probe);
		}

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeFieldInfoPtr_tetrahedralizationCompleted;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeFieldInfoPtr_needsRetetrahedralization;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CallTetrahedralizationCompletedFunction_Private_Static_Void_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_Internal_CallNeedsRetetrahedralizationFunction_Private_Static_Void_0;

		// Token: 0x04000682 RID: 1666
		private static readonly LightProbes.TetrahedralizeDelegate TetrahedralizeDelegateField;

		// Token: 0x04000683 RID: 1667
		private static readonly LightProbes.TetrahedralizeAsyncDelegate TetrahedralizeAsyncDelegateField;

		// Token: 0x04000684 RID: 1668
		private static readonly LightProbes.AreLightProbesAllowedDelegate AreLightProbesAllowedDelegateField;

		// Token: 0x04000685 RID: 1669
		private static readonly LightProbes.CalculateInterpolatedLightAndOcclusionProbes_InternalDelegate CalculateInterpolatedLightAndOcclusionProbes_InternalDelegateField;

		// Token: 0x04000686 RID: 1670
		private static readonly LightProbes.get_positionsDelegate get_positionsDelegateField;

		// Token: 0x04000687 RID: 1671
		private static readonly LightProbes.get_bakedProbesDelegate get_bakedProbesDelegateField;

		// Token: 0x04000688 RID: 1672
		private static readonly LightProbes.set_bakedProbesDelegate set_bakedProbesDelegateField;

		// Token: 0x04000689 RID: 1673
		private static readonly LightProbes.get_countDelegate get_countDelegateField;

		// Token: 0x0400068A RID: 1674
		private static readonly LightProbes.get_cellCountDelegate get_cellCountDelegateField;

		// Token: 0x0400068B RID: 1675
		private static readonly LightProbes.GetCountDelegate GetCountDelegateField;

		// Token: 0x0400068C RID: 1676
		private static readonly LightProbes.GetInterpolatedProbe_InjectedDelegate GetInterpolatedProbe_InjectedDelegateField;

		// Token: 0x02000221 RID: 545
		// (Invoke) Token: 0x06000B28 RID: 2856
		private delegate void TetrahedralizeDelegate();

		// Token: 0x02000222 RID: 546
		// (Invoke) Token: 0x06000B2A RID: 2858
		private delegate void TetrahedralizeAsyncDelegate();

		// Token: 0x02000223 RID: 547
		// (Invoke) Token: 0x06000B2C RID: 2860
		private delegate bool AreLightProbesAllowedDelegate(IntPtr renderer);

		// Token: 0x02000224 RID: 548
		// (Invoke) Token: 0x06000B2E RID: 2862
		private delegate void CalculateInterpolatedLightAndOcclusionProbes_InternalDelegate(IntPtr positions, int positionsCount, IntPtr lightProbes, IntPtr occlusionProbes);

		// Token: 0x02000225 RID: 549
		// (Invoke) Token: 0x06000B30 RID: 2864
		private delegate IntPtr get_positionsDelegate(IntPtr @this);

		// Token: 0x02000226 RID: 550
		// (Invoke) Token: 0x06000B32 RID: 2866
		private delegate IntPtr get_bakedProbesDelegate(IntPtr @this);

		// Token: 0x02000227 RID: 551
		// (Invoke) Token: 0x06000B34 RID: 2868
		private delegate void set_bakedProbesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000228 RID: 552
		// (Invoke) Token: 0x06000B36 RID: 2870
		private delegate int get_countDelegate(IntPtr @this);

		// Token: 0x02000229 RID: 553
		// (Invoke) Token: 0x06000B38 RID: 2872
		private delegate int get_cellCountDelegate(IntPtr @this);

		// Token: 0x0200022A RID: 554
		// (Invoke) Token: 0x06000B3A RID: 2874
		private delegate int GetCountDelegate();

		// Token: 0x0200022B RID: 555
		// (Invoke) Token: 0x06000B3C RID: 2876
		private delegate void GetInterpolatedProbe_InjectedDelegate(IntPtr position, IntPtr renderer, [Out] IntPtr probe);
	}
}
