using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine
{
	// Token: 0x02000BD4 RID: 3028
	public sealed class DynamicGI
	{
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06003A88 RID: 14984 RVA: 0x000B2EDE File Offset: 0x000B10DE
		// (set) Token: 0x06003A8A RID: 14986 RVA: 0x000B2FDA File Offset: 0x000B11DA
		public static float indirectScale
		{
			get
			{
				return DynamicGI.get_indirectScaleDelegateField();
			}
			set
			{
				DynamicGI.set_indirectScaleDelegateField(value);
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06003A8B RID: 14987 RVA: 0x000B2FEA File Offset: 0x000B11EA
		// (set) Token: 0x06003A8C RID: 14988 RVA: 0x000B2FF6 File Offset: 0x000B11F6
		public static float updateThreshold
		{
			get
			{
				return DynamicGI.get_updateThresholdDelegateField();
			}
			set
			{
				DynamicGI.set_updateThresholdDelegateField(value);
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06003A8D RID: 14989 RVA: 0x000B3006 File Offset: 0x000B1206
		// (set) Token: 0x06003A8E RID: 14990 RVA: 0x000B3012 File Offset: 0x000B1212
		public static int materialUpdateTimeSlice
		{
			get
			{
				return DynamicGI.get_materialUpdateTimeSliceDelegateField();
			}
			set
			{
				DynamicGI.set_materialUpdateTimeSliceDelegateField(value);
			}
		}

		// Token: 0x06003A8F RID: 14991 RVA: 0x000B3022 File Offset: 0x000B1222
		public static void SetEmissive(Renderer renderer, Color color)
		{
			DynamicGI.SetEmissive_Injected(renderer, ref color);
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x000B302C File Offset: 0x000B122C
		public static void SetEnvironmentData(Il2CppStructArray<float> input)
		{
			DynamicGI.SetEnvironmentDataDelegateField(IL2CPP.Il2CppObjectBaseToPtr(input));
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06003A91 RID: 14993 RVA: 0x000B3041 File Offset: 0x000B1241
		// (set) Token: 0x06003A92 RID: 14994 RVA: 0x000B304D File Offset: 0x000B124D
		public static bool synchronousMode
		{
			get
			{
				return DynamicGI.get_synchronousModeDelegateField();
			}
			set
			{
				DynamicGI.set_synchronousModeDelegateField(value);
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06003A93 RID: 14995 RVA: 0x000B305D File Offset: 0x000B125D
		public static bool isConverged
		{
			get
			{
				return DynamicGI.get_isConvergedDelegateField();
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06003A94 RID: 14996 RVA: 0x000B3069 File Offset: 0x000B1269
		public static int scheduledMaterialUpdatesCount
		{
			get
			{
				return DynamicGI.get_scheduledMaterialUpdatesCountDelegateField();
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06003A95 RID: 14997 RVA: 0x000B3075 File Offset: 0x000B1275
		// (set) Token: 0x06003A96 RID: 14998 RVA: 0x000B3081 File Offset: 0x000B1281
		public static bool asyncMaterialUpdates
		{
			get
			{
				return DynamicGI.get_asyncMaterialUpdatesDelegateField();
			}
			set
			{
				DynamicGI.set_asyncMaterialUpdatesDelegateField(value);
			}
		}

		// Token: 0x06003A97 RID: 14999 RVA: 0x000B3091 File Offset: 0x000B1291
		public static void UpdateEnvironment()
		{
			DynamicGI.UpdateEnvironmentDelegateField();
		}

		// Token: 0x06003A98 RID: 15000 RVA: 0x0000854F File Offset: 0x0000674F
		public static void UpdateMaterials(Renderer renderer)
		{
		}

		// Token: 0x06003A99 RID: 15001 RVA: 0x0000854F File Offset: 0x0000674F
		public static void UpdateMaterials(Object renderer)
		{
		}

		// Token: 0x06003A9A RID: 15002 RVA: 0x0000854F File Offset: 0x0000674F
		public static void UpdateMaterials(Object renderer, int x, int y, int width, int height)
		{
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x000B309D File Offset: 0x000B129D
		public static void SetEmissive_Injected(Renderer renderer, ref Color color)
		{
			DynamicGI.SetEmissive_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(renderer), ref color);
		}

		// Token: 0x040025F1 RID: 9713
		private static readonly DynamicGI.get_indirectScaleDelegate get_indirectScaleDelegateField = IL2CPP.ResolveICall<DynamicGI.get_indirectScaleDelegate>("UnityEngine.DynamicGI::get_indirectScale");

		// Token: 0x040025F2 RID: 9714
		private static readonly DynamicGI.set_indirectScaleDelegate set_indirectScaleDelegateField = IL2CPP.ResolveICall<DynamicGI.set_indirectScaleDelegate>("UnityEngine.DynamicGI::set_indirectScale");

		// Token: 0x040025F3 RID: 9715
		private static readonly DynamicGI.get_updateThresholdDelegate get_updateThresholdDelegateField = IL2CPP.ResolveICall<DynamicGI.get_updateThresholdDelegate>("UnityEngine.DynamicGI::get_updateThreshold");

		// Token: 0x040025F4 RID: 9716
		private static readonly DynamicGI.set_updateThresholdDelegate set_updateThresholdDelegateField = IL2CPP.ResolveICall<DynamicGI.set_updateThresholdDelegate>("UnityEngine.DynamicGI::set_updateThreshold");

		// Token: 0x040025F5 RID: 9717
		private static readonly DynamicGI.get_materialUpdateTimeSliceDelegate get_materialUpdateTimeSliceDelegateField = IL2CPP.ResolveICall<DynamicGI.get_materialUpdateTimeSliceDelegate>("UnityEngine.DynamicGI::get_materialUpdateTimeSlice");

		// Token: 0x040025F6 RID: 9718
		private static readonly DynamicGI.set_materialUpdateTimeSliceDelegate set_materialUpdateTimeSliceDelegateField = IL2CPP.ResolveICall<DynamicGI.set_materialUpdateTimeSliceDelegate>("UnityEngine.DynamicGI::set_materialUpdateTimeSlice");

		// Token: 0x040025F7 RID: 9719
		private static readonly DynamicGI.SetEnvironmentDataDelegate SetEnvironmentDataDelegateField = IL2CPP.ResolveICall<DynamicGI.SetEnvironmentDataDelegate>("UnityEngine.DynamicGI::SetEnvironmentData");

		// Token: 0x040025F8 RID: 9720
		private static readonly DynamicGI.get_synchronousModeDelegate get_synchronousModeDelegateField = IL2CPP.ResolveICall<DynamicGI.get_synchronousModeDelegate>("UnityEngine.DynamicGI::get_synchronousMode");

		// Token: 0x040025F9 RID: 9721
		private static readonly DynamicGI.set_synchronousModeDelegate set_synchronousModeDelegateField = IL2CPP.ResolveICall<DynamicGI.set_synchronousModeDelegate>("UnityEngine.DynamicGI::set_synchronousMode");

		// Token: 0x040025FA RID: 9722
		private static readonly DynamicGI.get_isConvergedDelegate get_isConvergedDelegateField = IL2CPP.ResolveICall<DynamicGI.get_isConvergedDelegate>("UnityEngine.DynamicGI::get_isConverged");

		// Token: 0x040025FB RID: 9723
		private static readonly DynamicGI.get_scheduledMaterialUpdatesCountDelegate get_scheduledMaterialUpdatesCountDelegateField = IL2CPP.ResolveICall<DynamicGI.get_scheduledMaterialUpdatesCountDelegate>("UnityEngine.DynamicGI::get_scheduledMaterialUpdatesCount");

		// Token: 0x040025FC RID: 9724
		private static readonly DynamicGI.get_asyncMaterialUpdatesDelegate get_asyncMaterialUpdatesDelegateField = IL2CPP.ResolveICall<DynamicGI.get_asyncMaterialUpdatesDelegate>("UnityEngine.DynamicGI::get_asyncMaterialUpdates");

		// Token: 0x040025FD RID: 9725
		private static readonly DynamicGI.set_asyncMaterialUpdatesDelegate set_asyncMaterialUpdatesDelegateField = IL2CPP.ResolveICall<DynamicGI.set_asyncMaterialUpdatesDelegate>("UnityEngine.DynamicGI::set_asyncMaterialUpdates");

		// Token: 0x040025FE RID: 9726
		private static readonly DynamicGI.UpdateEnvironmentDelegate UpdateEnvironmentDelegateField = IL2CPP.ResolveICall<DynamicGI.UpdateEnvironmentDelegate>("UnityEngine.DynamicGI::UpdateEnvironment");

		// Token: 0x040025FF RID: 9727
		private static readonly DynamicGI.SetEmissive_InjectedDelegate SetEmissive_InjectedDelegateField = IL2CPP.ResolveICall<DynamicGI.SetEmissive_InjectedDelegate>("UnityEngine.DynamicGI::SetEmissive_Injected");

		// Token: 0x02000BD5 RID: 3029
		// (Invoke) Token: 0x06003A9D RID: 15005
		private delegate float get_indirectScaleDelegate();

		// Token: 0x02000BD6 RID: 3030
		// (Invoke) Token: 0x06003A9F RID: 15007
		private delegate void set_indirectScaleDelegate(float value);

		// Token: 0x02000BD7 RID: 3031
		// (Invoke) Token: 0x06003AA1 RID: 15009
		private delegate float get_updateThresholdDelegate();

		// Token: 0x02000BD8 RID: 3032
		// (Invoke) Token: 0x06003AA3 RID: 15011
		private delegate void set_updateThresholdDelegate(float value);

		// Token: 0x02000BD9 RID: 3033
		// (Invoke) Token: 0x06003AA5 RID: 15013
		private delegate int get_materialUpdateTimeSliceDelegate();

		// Token: 0x02000BDA RID: 3034
		// (Invoke) Token: 0x06003AA7 RID: 15015
		private delegate void set_materialUpdateTimeSliceDelegate(int value);

		// Token: 0x02000BDB RID: 3035
		// (Invoke) Token: 0x06003AA9 RID: 15017
		private delegate void SetEnvironmentDataDelegate(IntPtr input);

		// Token: 0x02000BDC RID: 3036
		// (Invoke) Token: 0x06003AAB RID: 15019
		private delegate bool get_synchronousModeDelegate();

		// Token: 0x02000BDD RID: 3037
		// (Invoke) Token: 0x06003AAD RID: 15021
		private delegate void set_synchronousModeDelegate(bool value);

		// Token: 0x02000BDE RID: 3038
		// (Invoke) Token: 0x06003AAF RID: 15023
		private delegate bool get_isConvergedDelegate();

		// Token: 0x02000BDF RID: 3039
		// (Invoke) Token: 0x06003AB1 RID: 15025
		private delegate int get_scheduledMaterialUpdatesCountDelegate();

		// Token: 0x02000BE0 RID: 3040
		// (Invoke) Token: 0x06003AB3 RID: 15027
		private delegate bool get_asyncMaterialUpdatesDelegate();

		// Token: 0x02000BE1 RID: 3041
		// (Invoke) Token: 0x06003AB5 RID: 15029
		private delegate void set_asyncMaterialUpdatesDelegate(bool value);

		// Token: 0x02000BE2 RID: 3042
		// (Invoke) Token: 0x06003AB7 RID: 15031
		private delegate void UpdateEnvironmentDelegate();

		// Token: 0x02000BE3 RID: 3043
		// (Invoke) Token: 0x06003AB9 RID: 15033
		private delegate void SetEmissive_InjectedDelegate(IntPtr renderer, IntPtr color);
	}
}
