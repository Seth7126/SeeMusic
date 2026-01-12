using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.PlayerLoop
{
	// Token: 0x0200076F RID: 1903
	[StructLayout(2)]
	public struct EarlyUpdate
	{
		// Token: 0x0600284A RID: 10314 RVA: 0x00080C31 File Offset: 0x0007EE31
		// Note: this type is marked as 'beforefieldinit'.
		static EarlyUpdate()
		{
			Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.PlayerLoop", "EarlyUpdate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr);
		}

		// Token: 0x0600284B RID: 10315 RVA: 0x00080C56 File Offset: 0x0007EE56
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, ref this));
		}

		// Token: 0x02000770 RID: 1904
		[StructLayout(2)]
		public struct PollPlayerConnection
		{
			// Token: 0x0600284C RID: 10316 RVA: 0x00080C68 File Offset: 0x0007EE68
			// Note: this type is marked as 'beforefieldinit'.
			static PollPlayerConnection()
			{
				Il2CppClassPointerStore<EarlyUpdate.PollPlayerConnection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "PollPlayerConnection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.PollPlayerConnection>.NativeClassPtr);
			}

			// Token: 0x0600284D RID: 10317 RVA: 0x00080C88 File Offset: 0x0007EE88
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.PollPlayerConnection>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000771 RID: 1905
		[StructLayout(2)]
		public struct PollHtcsPlayerConnection
		{
			// Token: 0x0600284E RID: 10318 RVA: 0x00080C9A File Offset: 0x0007EE9A
			// Note: this type is marked as 'beforefieldinit'.
			static PollHtcsPlayerConnection()
			{
				Il2CppClassPointerStore<EarlyUpdate.PollHtcsPlayerConnection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "PollHtcsPlayerConnection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.PollHtcsPlayerConnection>.NativeClassPtr);
			}

			// Token: 0x0600284F RID: 10319 RVA: 0x00080CBA File Offset: 0x0007EEBA
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.PollHtcsPlayerConnection>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000772 RID: 1906
		[StructLayout(2)]
		public struct GpuTimestamp
		{
			// Token: 0x06002850 RID: 10320 RVA: 0x00080CCC File Offset: 0x0007EECC
			// Note: this type is marked as 'beforefieldinit'.
			static GpuTimestamp()
			{
				Il2CppClassPointerStore<EarlyUpdate.GpuTimestamp>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "GpuTimestamp");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.GpuTimestamp>.NativeClassPtr);
			}

			// Token: 0x06002851 RID: 10321 RVA: 0x00080CEC File Offset: 0x0007EEEC
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.GpuTimestamp>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000773 RID: 1907
		[StructLayout(2)]
		public struct AnalyticsCoreStatsUpdate
		{
			// Token: 0x06002852 RID: 10322 RVA: 0x00080CFE File Offset: 0x0007EEFE
			// Note: this type is marked as 'beforefieldinit'.
			static AnalyticsCoreStatsUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.AnalyticsCoreStatsUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "AnalyticsCoreStatsUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.AnalyticsCoreStatsUpdate>.NativeClassPtr);
			}

			// Token: 0x06002853 RID: 10323 RVA: 0x00080D1E File Offset: 0x0007EF1E
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.AnalyticsCoreStatsUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000774 RID: 1908
		[StructLayout(2)]
		public struct UnityWebRequestUpdate
		{
			// Token: 0x06002854 RID: 10324 RVA: 0x00080D30 File Offset: 0x0007EF30
			// Note: this type is marked as 'beforefieldinit'.
			static UnityWebRequestUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.UnityWebRequestUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UnityWebRequestUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UnityWebRequestUpdate>.NativeClassPtr);
			}

			// Token: 0x06002855 RID: 10325 RVA: 0x00080D50 File Offset: 0x0007EF50
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UnityWebRequestUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000775 RID: 1909
		[StructLayout(2)]
		public struct UpdateStreamingManager
		{
			// Token: 0x06002856 RID: 10326 RVA: 0x00080D62 File Offset: 0x0007EF62
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateStreamingManager()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateStreamingManager>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateStreamingManager");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateStreamingManager>.NativeClassPtr);
			}

			// Token: 0x06002857 RID: 10327 RVA: 0x00080D82 File Offset: 0x0007EF82
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateStreamingManager>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000776 RID: 1910
		[StructLayout(2)]
		public struct ExecuteMainThreadJobs
		{
			// Token: 0x06002858 RID: 10328 RVA: 0x00080D94 File Offset: 0x0007EF94
			// Note: this type is marked as 'beforefieldinit'.
			static ExecuteMainThreadJobs()
			{
				Il2CppClassPointerStore<EarlyUpdate.ExecuteMainThreadJobs>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ExecuteMainThreadJobs");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ExecuteMainThreadJobs>.NativeClassPtr);
			}

			// Token: 0x06002859 RID: 10329 RVA: 0x00080DB4 File Offset: 0x0007EFB4
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ExecuteMainThreadJobs>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000777 RID: 1911
		[StructLayout(2)]
		public struct ProcessMouseInWindow
		{
			// Token: 0x0600285A RID: 10330 RVA: 0x00080DC6 File Offset: 0x0007EFC6
			// Note: this type is marked as 'beforefieldinit'.
			static ProcessMouseInWindow()
			{
				Il2CppClassPointerStore<EarlyUpdate.ProcessMouseInWindow>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ProcessMouseInWindow");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ProcessMouseInWindow>.NativeClassPtr);
			}

			// Token: 0x0600285B RID: 10331 RVA: 0x00080DE6 File Offset: 0x0007EFE6
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ProcessMouseInWindow>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000778 RID: 1912
		[StructLayout(2)]
		public struct ClearIntermediateRenderers
		{
			// Token: 0x0600285C RID: 10332 RVA: 0x00080DF8 File Offset: 0x0007EFF8
			// Note: this type is marked as 'beforefieldinit'.
			static ClearIntermediateRenderers()
			{
				Il2CppClassPointerStore<EarlyUpdate.ClearIntermediateRenderers>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ClearIntermediateRenderers");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ClearIntermediateRenderers>.NativeClassPtr);
			}

			// Token: 0x0600285D RID: 10333 RVA: 0x00080E18 File Offset: 0x0007F018
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ClearIntermediateRenderers>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000779 RID: 1913
		[StructLayout(2)]
		public struct ClearLines
		{
			// Token: 0x0600285E RID: 10334 RVA: 0x00080E2A File Offset: 0x0007F02A
			// Note: this type is marked as 'beforefieldinit'.
			static ClearLines()
			{
				Il2CppClassPointerStore<EarlyUpdate.ClearLines>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ClearLines");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ClearLines>.NativeClassPtr);
			}

			// Token: 0x0600285F RID: 10335 RVA: 0x00080E4A File Offset: 0x0007F04A
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ClearLines>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200077A RID: 1914
		[StructLayout(2)]
		public struct PresentBeforeUpdate
		{
			// Token: 0x06002860 RID: 10336 RVA: 0x00080E5C File Offset: 0x0007F05C
			// Note: this type is marked as 'beforefieldinit'.
			static PresentBeforeUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.PresentBeforeUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "PresentBeforeUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.PresentBeforeUpdate>.NativeClassPtr);
			}

			// Token: 0x06002861 RID: 10337 RVA: 0x00080E7C File Offset: 0x0007F07C
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.PresentBeforeUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200077B RID: 1915
		[StructLayout(2)]
		public struct ResetFrameStatsAfterPresent
		{
			// Token: 0x06002862 RID: 10338 RVA: 0x00080E8E File Offset: 0x0007F08E
			// Note: this type is marked as 'beforefieldinit'.
			static ResetFrameStatsAfterPresent()
			{
				Il2CppClassPointerStore<EarlyUpdate.ResetFrameStatsAfterPresent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ResetFrameStatsAfterPresent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ResetFrameStatsAfterPresent>.NativeClassPtr);
			}

			// Token: 0x06002863 RID: 10339 RVA: 0x00080EAE File Offset: 0x0007F0AE
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ResetFrameStatsAfterPresent>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200077C RID: 1916
		[StructLayout(2)]
		public struct UpdateAsyncReadbackManager
		{
			// Token: 0x06002864 RID: 10340 RVA: 0x00080EC0 File Offset: 0x0007F0C0
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateAsyncReadbackManager()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateAsyncReadbackManager>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateAsyncReadbackManager");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateAsyncReadbackManager>.NativeClassPtr);
			}

			// Token: 0x06002865 RID: 10341 RVA: 0x00080EE0 File Offset: 0x0007F0E0
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateAsyncReadbackManager>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200077D RID: 1917
		[StructLayout(2)]
		public struct UpdateTextureStreamingManager
		{
			// Token: 0x06002866 RID: 10342 RVA: 0x00080EF2 File Offset: 0x0007F0F2
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateTextureStreamingManager()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateTextureStreamingManager>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateTextureStreamingManager");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateTextureStreamingManager>.NativeClassPtr);
			}

			// Token: 0x06002867 RID: 10343 RVA: 0x00080F12 File Offset: 0x0007F112
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateTextureStreamingManager>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200077E RID: 1918
		[StructLayout(2)]
		public struct UpdatePreloading
		{
			// Token: 0x06002868 RID: 10344 RVA: 0x00080F24 File Offset: 0x0007F124
			// Note: this type is marked as 'beforefieldinit'.
			static UpdatePreloading()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdatePreloading>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdatePreloading");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdatePreloading>.NativeClassPtr);
			}

			// Token: 0x06002869 RID: 10345 RVA: 0x00080F44 File Offset: 0x0007F144
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdatePreloading>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200077F RID: 1919
		[StructLayout(2)]
		public struct RendererNotifyInvisible
		{
			// Token: 0x0600286A RID: 10346 RVA: 0x00080F56 File Offset: 0x0007F156
			// Note: this type is marked as 'beforefieldinit'.
			static RendererNotifyInvisible()
			{
				Il2CppClassPointerStore<EarlyUpdate.RendererNotifyInvisible>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "RendererNotifyInvisible");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.RendererNotifyInvisible>.NativeClassPtr);
			}

			// Token: 0x0600286B RID: 10347 RVA: 0x00080F76 File Offset: 0x0007F176
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.RendererNotifyInvisible>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000780 RID: 1920
		[StructLayout(2)]
		public struct PlayerCleanupCachedData
		{
			// Token: 0x0600286C RID: 10348 RVA: 0x00080F88 File Offset: 0x0007F188
			// Note: this type is marked as 'beforefieldinit'.
			static PlayerCleanupCachedData()
			{
				Il2CppClassPointerStore<EarlyUpdate.PlayerCleanupCachedData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "PlayerCleanupCachedData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.PlayerCleanupCachedData>.NativeClassPtr);
			}

			// Token: 0x0600286D RID: 10349 RVA: 0x00080FA8 File Offset: 0x0007F1A8
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.PlayerCleanupCachedData>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000781 RID: 1921
		[StructLayout(2)]
		public struct UpdateMainGameViewRect
		{
			// Token: 0x0600286E RID: 10350 RVA: 0x00080FBA File Offset: 0x0007F1BA
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateMainGameViewRect()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateMainGameViewRect>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateMainGameViewRect");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateMainGameViewRect>.NativeClassPtr);
			}

			// Token: 0x0600286F RID: 10351 RVA: 0x00080FDA File Offset: 0x0007F1DA
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateMainGameViewRect>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000782 RID: 1922
		[StructLayout(2)]
		public struct UpdateCanvasRectTransform
		{
			// Token: 0x06002870 RID: 10352 RVA: 0x00080FEC File Offset: 0x0007F1EC
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateCanvasRectTransform()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateCanvasRectTransform>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateCanvasRectTransform");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateCanvasRectTransform>.NativeClassPtr);
			}

			// Token: 0x06002871 RID: 10353 RVA: 0x0008100C File Offset: 0x0007F20C
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateCanvasRectTransform>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000783 RID: 1923
		[StructLayout(2)]
		public struct UpdateInputManager
		{
			// Token: 0x06002872 RID: 10354 RVA: 0x0008101E File Offset: 0x0007F21E
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateInputManager()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateInputManager>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateInputManager");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateInputManager>.NativeClassPtr);
			}

			// Token: 0x06002873 RID: 10355 RVA: 0x0008103E File Offset: 0x0007F23E
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateInputManager>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000784 RID: 1924
		[StructLayout(2)]
		public struct ProcessRemoteInput
		{
			// Token: 0x06002874 RID: 10356 RVA: 0x00081050 File Offset: 0x0007F250
			// Note: this type is marked as 'beforefieldinit'.
			static ProcessRemoteInput()
			{
				Il2CppClassPointerStore<EarlyUpdate.ProcessRemoteInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ProcessRemoteInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ProcessRemoteInput>.NativeClassPtr);
			}

			// Token: 0x06002875 RID: 10357 RVA: 0x00081070 File Offset: 0x0007F270
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ProcessRemoteInput>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000785 RID: 1925
		[StructLayout(2)]
		public struct XRUpdate
		{
			// Token: 0x06002876 RID: 10358 RVA: 0x00081082 File Offset: 0x0007F282
			// Note: this type is marked as 'beforefieldinit'.
			static XRUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.XRUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "XRUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.XRUpdate>.NativeClassPtr);
			}

			// Token: 0x06002877 RID: 10359 RVA: 0x000810A2 File Offset: 0x0007F2A2
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.XRUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000786 RID: 1926
		[StructLayout(2)]
		public struct ScriptRunDelayedStartupFrame
		{
			// Token: 0x06002878 RID: 10360 RVA: 0x000810B4 File Offset: 0x0007F2B4
			// Note: this type is marked as 'beforefieldinit'.
			static ScriptRunDelayedStartupFrame()
			{
				Il2CppClassPointerStore<EarlyUpdate.ScriptRunDelayedStartupFrame>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ScriptRunDelayedStartupFrame");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ScriptRunDelayedStartupFrame>.NativeClassPtr);
			}

			// Token: 0x06002879 RID: 10361 RVA: 0x000810D4 File Offset: 0x0007F2D4
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ScriptRunDelayedStartupFrame>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000787 RID: 1927
		[StructLayout(2)]
		public struct UpdateKinect
		{
			// Token: 0x0600287A RID: 10362 RVA: 0x000810E6 File Offset: 0x0007F2E6
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateKinect()
			{
				Il2CppClassPointerStore<EarlyUpdate.UpdateKinect>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "UpdateKinect");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.UpdateKinect>.NativeClassPtr);
			}

			// Token: 0x0600287B RID: 10363 RVA: 0x00081106 File Offset: 0x0007F306
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.UpdateKinect>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000788 RID: 1928
		[StructLayout(2)]
		public struct DeliverIosPlatformEvents
		{
			// Token: 0x0600287C RID: 10364 RVA: 0x00081118 File Offset: 0x0007F318
			// Note: this type is marked as 'beforefieldinit'.
			static DeliverIosPlatformEvents()
			{
				Il2CppClassPointerStore<EarlyUpdate.DeliverIosPlatformEvents>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "DeliverIosPlatformEvents");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.DeliverIosPlatformEvents>.NativeClassPtr);
			}

			// Token: 0x0600287D RID: 10365 RVA: 0x00081138 File Offset: 0x0007F338
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.DeliverIosPlatformEvents>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000789 RID: 1929
		[StructLayout(2)]
		public struct DispatchEventQueueEvents
		{
			// Token: 0x0600287E RID: 10366 RVA: 0x0008114A File Offset: 0x0007F34A
			// Note: this type is marked as 'beforefieldinit'.
			static DispatchEventQueueEvents()
			{
				Il2CppClassPointerStore<EarlyUpdate.DispatchEventQueueEvents>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "DispatchEventQueueEvents");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.DispatchEventQueueEvents>.NativeClassPtr);
			}

			// Token: 0x0600287F RID: 10367 RVA: 0x0008116A File Offset: 0x0007F36A
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.DispatchEventQueueEvents>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200078A RID: 1930
		[StructLayout(2)]
		public struct PhysicsResetInterpolatedTransformPosition
		{
			// Token: 0x06002880 RID: 10368 RVA: 0x0008117C File Offset: 0x0007F37C
			// Note: this type is marked as 'beforefieldinit'.
			static PhysicsResetInterpolatedTransformPosition()
			{
				Il2CppClassPointerStore<EarlyUpdate.PhysicsResetInterpolatedTransformPosition>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "PhysicsResetInterpolatedTransformPosition");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.PhysicsResetInterpolatedTransformPosition>.NativeClassPtr);
			}

			// Token: 0x06002881 RID: 10369 RVA: 0x0008119C File Offset: 0x0007F39C
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.PhysicsResetInterpolatedTransformPosition>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200078B RID: 1931
		[StructLayout(2)]
		public struct SpriteAtlasManagerUpdate
		{
			// Token: 0x06002882 RID: 10370 RVA: 0x000811AE File Offset: 0x0007F3AE
			// Note: this type is marked as 'beforefieldinit'.
			static SpriteAtlasManagerUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.SpriteAtlasManagerUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "SpriteAtlasManagerUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.SpriteAtlasManagerUpdate>.NativeClassPtr);
			}

			// Token: 0x06002883 RID: 10371 RVA: 0x000811CE File Offset: 0x0007F3CE
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.SpriteAtlasManagerUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200078C RID: 1932
		[StructLayout(2)]
		public struct TangoUpdate
		{
			// Token: 0x06002884 RID: 10372 RVA: 0x000811E0 File Offset: 0x0007F3E0
			// Note: this type is marked as 'beforefieldinit'.
			static TangoUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.TangoUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "TangoUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.TangoUpdate>.NativeClassPtr);
			}

			// Token: 0x06002885 RID: 10373 RVA: 0x00081200 File Offset: 0x0007F400
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.TangoUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200078D RID: 1933
		[StructLayout(2)]
		public struct ARCoreUpdate
		{
			// Token: 0x06002886 RID: 10374 RVA: 0x00081212 File Offset: 0x0007F412
			// Note: this type is marked as 'beforefieldinit'.
			static ARCoreUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.ARCoreUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "ARCoreUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.ARCoreUpdate>.NativeClassPtr);
			}

			// Token: 0x06002887 RID: 10375 RVA: 0x00081232 File Offset: 0x0007F432
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.ARCoreUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200078E RID: 1934
		[StructLayout(2)]
		public struct PerformanceAnalyticsUpdate
		{
			// Token: 0x06002888 RID: 10376 RVA: 0x00081244 File Offset: 0x0007F444
			// Note: this type is marked as 'beforefieldinit'.
			static PerformanceAnalyticsUpdate()
			{
				Il2CppClassPointerStore<EarlyUpdate.PerformanceAnalyticsUpdate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EarlyUpdate>.NativeClassPtr, "PerformanceAnalyticsUpdate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EarlyUpdate.PerformanceAnalyticsUpdate>.NativeClassPtr);
			}

			// Token: 0x06002889 RID: 10377 RVA: 0x00081264 File Offset: 0x0007F464
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<EarlyUpdate.PerformanceAnalyticsUpdate>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x0200078F RID: 1935
		public struct ProfilerStartFrame
		{
		}
	}
}
