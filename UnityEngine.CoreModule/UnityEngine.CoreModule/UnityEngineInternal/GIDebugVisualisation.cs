using System;
using Il2CppInterop.Runtime;

namespace UnityEngineInternal
{
	// Token: 0x020009F6 RID: 2550
	public static class GIDebugVisualisation
	{
		// Token: 0x060035B7 RID: 13751 RVA: 0x000AE8E5 File Offset: 0x000ACAE5
		public static void ResetRuntimeInputTextures()
		{
			GIDebugVisualisation.ResetRuntimeInputTexturesDelegateField();
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x000AE997 File Offset: 0x000ACB97
		public static void PlayCycleMode()
		{
			GIDebugVisualisation.PlayCycleModeDelegateField();
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x000AE9A3 File Offset: 0x000ACBA3
		public static void PauseCycleMode()
		{
			GIDebugVisualisation.PauseCycleModeDelegateField();
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x000AE9AF File Offset: 0x000ACBAF
		public static void StopCycleMode()
		{
			GIDebugVisualisation.StopCycleModeDelegateField();
		}

		// Token: 0x060035BC RID: 13756 RVA: 0x000AE9BB File Offset: 0x000ACBBB
		public static void CycleSkipSystems(int skip)
		{
			GIDebugVisualisation.CycleSkipSystemsDelegateField(skip);
		}

		// Token: 0x060035BD RID: 13757 RVA: 0x000AE9CB File Offset: 0x000ACBCB
		public static void CycleSkipInstances(int skip)
		{
			GIDebugVisualisation.CycleSkipInstancesDelegateField(skip);
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x000AE9DB File Offset: 0x000ACBDB
		public static bool cycleMode
		{
			get
			{
				return GIDebugVisualisation.get_cycleModeDelegateField();
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060035BF RID: 13759 RVA: 0x000AE9E7 File Offset: 0x000ACBE7
		public static bool pauseCycleMode
		{
			get
			{
				return GIDebugVisualisation.get_pauseCycleModeDelegateField();
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060035C0 RID: 13760 RVA: 0x000AE9F3 File Offset: 0x000ACBF3
		// (set) Token: 0x060035C1 RID: 13761 RVA: 0x000AE9FF File Offset: 0x000ACBFF
		public static GITextureType texType
		{
			get
			{
				return GIDebugVisualisation.get_texTypeDelegateField();
			}
			set
			{
				GIDebugVisualisation.set_texTypeDelegateField(value);
			}
		}

		// Token: 0x04002356 RID: 9046
		private static readonly GIDebugVisualisation.ResetRuntimeInputTexturesDelegate ResetRuntimeInputTexturesDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.ResetRuntimeInputTexturesDelegate>("UnityEngineInternal.GIDebugVisualisation::ResetRuntimeInputTextures");

		// Token: 0x04002357 RID: 9047
		private static readonly GIDebugVisualisation.PlayCycleModeDelegate PlayCycleModeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.PlayCycleModeDelegate>("UnityEngineInternal.GIDebugVisualisation::PlayCycleMode");

		// Token: 0x04002358 RID: 9048
		private static readonly GIDebugVisualisation.PauseCycleModeDelegate PauseCycleModeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.PauseCycleModeDelegate>("UnityEngineInternal.GIDebugVisualisation::PauseCycleMode");

		// Token: 0x04002359 RID: 9049
		private static readonly GIDebugVisualisation.StopCycleModeDelegate StopCycleModeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.StopCycleModeDelegate>("UnityEngineInternal.GIDebugVisualisation::StopCycleMode");

		// Token: 0x0400235A RID: 9050
		private static readonly GIDebugVisualisation.CycleSkipSystemsDelegate CycleSkipSystemsDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.CycleSkipSystemsDelegate>("UnityEngineInternal.GIDebugVisualisation::CycleSkipSystems");

		// Token: 0x0400235B RID: 9051
		private static readonly GIDebugVisualisation.CycleSkipInstancesDelegate CycleSkipInstancesDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.CycleSkipInstancesDelegate>("UnityEngineInternal.GIDebugVisualisation::CycleSkipInstances");

		// Token: 0x0400235C RID: 9052
		private static readonly GIDebugVisualisation.get_cycleModeDelegate get_cycleModeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.get_cycleModeDelegate>("UnityEngineInternal.GIDebugVisualisation::get_cycleMode");

		// Token: 0x0400235D RID: 9053
		private static readonly GIDebugVisualisation.get_pauseCycleModeDelegate get_pauseCycleModeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.get_pauseCycleModeDelegate>("UnityEngineInternal.GIDebugVisualisation::get_pauseCycleMode");

		// Token: 0x0400235E RID: 9054
		private static readonly GIDebugVisualisation.get_texTypeDelegate get_texTypeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.get_texTypeDelegate>("UnityEngineInternal.GIDebugVisualisation::get_texType");

		// Token: 0x0400235F RID: 9055
		private static readonly GIDebugVisualisation.set_texTypeDelegate set_texTypeDelegateField = IL2CPP.ResolveICall<GIDebugVisualisation.set_texTypeDelegate>("UnityEngineInternal.GIDebugVisualisation::set_texType");

		// Token: 0x020009F7 RID: 2551
		// (Invoke) Token: 0x060035C3 RID: 13763
		private delegate void ResetRuntimeInputTexturesDelegate();

		// Token: 0x020009F8 RID: 2552
		// (Invoke) Token: 0x060035C5 RID: 13765
		private delegate void PlayCycleModeDelegate();

		// Token: 0x020009F9 RID: 2553
		// (Invoke) Token: 0x060035C7 RID: 13767
		private delegate void PauseCycleModeDelegate();

		// Token: 0x020009FA RID: 2554
		// (Invoke) Token: 0x060035C9 RID: 13769
		private delegate void StopCycleModeDelegate();

		// Token: 0x020009FB RID: 2555
		// (Invoke) Token: 0x060035CB RID: 13771
		private delegate void CycleSkipSystemsDelegate(int skip);

		// Token: 0x020009FC RID: 2556
		// (Invoke) Token: 0x060035CD RID: 13773
		private delegate void CycleSkipInstancesDelegate(int skip);

		// Token: 0x020009FD RID: 2557
		// (Invoke) Token: 0x060035CF RID: 13775
		private delegate bool get_cycleModeDelegate();

		// Token: 0x020009FE RID: 2558
		// (Invoke) Token: 0x060035D1 RID: 13777
		private delegate bool get_pauseCycleModeDelegate();

		// Token: 0x020009FF RID: 2559
		// (Invoke) Token: 0x060035D3 RID: 13779
		private delegate GITextureType get_texTypeDelegate();

		// Token: 0x02000A00 RID: 2560
		// (Invoke) Token: 0x060035D5 RID: 13781
		private delegate void set_texTypeDelegate(GITextureType value);
	}
}
