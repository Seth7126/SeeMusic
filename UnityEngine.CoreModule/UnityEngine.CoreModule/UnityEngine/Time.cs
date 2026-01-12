using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000623 RID: 1571
	public class Time : Object
	{
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x00068848 File Offset: 0x00066A48
		public unsafe static float time
		{
			[CallerCount(64)]
			[CachedScanResults(RefRangeStart = 823202, RefRangeEnd = 823266, XrefRangeStart = 823200, XrefRangeEnd = 823202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_time_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x0006888C File Offset: 0x00066A8C
		public unsafe static float timeSinceLevelLoad
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823268, RefRangeEnd = 823269, XrefRangeStart = 823266, XrefRangeEnd = 823268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_timeSinceLevelLoad_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x000688D0 File Offset: 0x00066AD0
		public unsafe static float deltaTime
		{
			[CallerCount(466)]
			[CachedScanResults(RefRangeStart = 823271, RefRangeEnd = 823737, XrefRangeStart = 823269, XrefRangeEnd = 823271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_deltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x00068914 File Offset: 0x00066B14
		public unsafe static float fixedTime
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 823739, RefRangeEnd = 823746, XrefRangeStart = 823737, XrefRangeEnd = 823739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_fixedTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x00068958 File Offset: 0x00066B58
		public unsafe static float unscaledTime
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 823748, RefRangeEnd = 823766, XrefRangeStart = 823746, XrefRangeEnd = 823748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_unscaledTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x0006899C File Offset: 0x00066B9C
		public unsafe static float fixedUnscaledTime
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823768, RefRangeEnd = 823770, XrefRangeStart = 823766, XrefRangeEnd = 823768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_fixedUnscaledTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000689E0 File Offset: 0x00066BE0
		public unsafe static float unscaledDeltaTime
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 823772, RefRangeEnd = 823791, XrefRangeStart = 823770, XrefRangeEnd = 823772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_unscaledDeltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x00068A24 File Offset: 0x00066C24
		// (set) Token: 0x060020A8 RID: 8360 RVA: 0x00068A68 File Offset: 0x00066C68
		public unsafe static float fixedDeltaTime
		{
			[CallerCount(76)]
			[CachedScanResults(RefRangeStart = 823793, RefRangeEnd = 823869, XrefRangeStart = 823791, XrefRangeEnd = 823793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_fixedDeltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823871, RefRangeEnd = 823872, XrefRangeStart = 823869, XrefRangeEnd = 823871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_set_fixedDeltaTime_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x00068AB0 File Offset: 0x00066CB0
		// (set) Token: 0x060020BC RID: 8380 RVA: 0x00069046 File Offset: 0x00067246
		public unsafe static float maximumDeltaTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 823872, XrefRangeEnd = 823874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_maximumDeltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Time.set_maximumDeltaTimeDelegateField(value);
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060020AA RID: 8362 RVA: 0x00068AF4 File Offset: 0x00066CF4
		public unsafe static float smoothDeltaTime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 823876, RefRangeEnd = 823877, XrefRangeStart = 823874, XrefRangeEnd = 823876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_smoothDeltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x00068B38 File Offset: 0x00066D38
		// (set) Token: 0x060020AC RID: 8364 RVA: 0x00068B7C File Offset: 0x00066D7C
		public unsafe static float timeScale
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 823879, RefRangeEnd = 823881, XrefRangeStart = 823877, XrefRangeEnd = 823879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_timeScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 823883, RefRangeEnd = 823887, XrefRangeStart = 823881, XrefRangeEnd = 823883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_set_timeScale_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00068BC4 File Offset: 0x00066DC4
		public unsafe static int frameCount
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 823889, RefRangeEnd = 823956, XrefRangeStart = 823887, XrefRangeEnd = 823889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_frameCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x00068C08 File Offset: 0x00066E08
		public unsafe static int renderedFrameCount
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 823958, RefRangeEnd = 823961, XrefRangeStart = 823956, XrefRangeEnd = 823958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_renderedFrameCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x00068C4C File Offset: 0x00066E4C
		public unsafe static float realtimeSinceStartup
		{
			[CallerCount(371)]
			[CachedScanResults(RefRangeStart = 823963, RefRangeEnd = 824334, XrefRangeStart = 823961, XrefRangeEnd = 823963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_realtimeSinceStartup_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x00068C90 File Offset: 0x00066E90
		public unsafe static double realtimeSinceStartupAsDouble
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 824336, RefRangeEnd = 824338, XrefRangeStart = 824334, XrefRangeEnd = 824336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_realtimeSinceStartupAsDouble_Public_Static_get_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x00068CD4 File Offset: 0x00066ED4
		// (set) Token: 0x060020B2 RID: 8370 RVA: 0x00068D18 File Offset: 0x00066F18
		public unsafe static float captureDeltaTime
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 824338, XrefRangeEnd = 824340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_get_captureDeltaTime_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 824340, XrefRangeEnd = 824342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_set_captureDeltaTime_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x00069074 File Offset: 0x00067274
		// (set) Token: 0x060020B3 RID: 8371 RVA: 0x00068D60 File Offset: 0x00066F60
		public unsafe static int captureFramerate
		{
			get
			{
				return (Time.captureDeltaTime == 0f) ? 0 : ((int)Mathf.Round(1f / Time.captureDeltaTime));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 824345, RefRangeEnd = 824346, XrefRangeStart = 824342, XrefRangeEnd = 824345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Time.NativeMethodInfoPtr_set_captureFramerate_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00068DA8 File Offset: 0x00066FA8
		// Note: this type is marked as 'beforefieldinit'.
		static Time()
		{
			Il2CppClassPointerStore<Time>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Time");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Time>.NativeClassPtr);
			Time.NativeMethodInfoPtr_get_time_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665719);
			Time.NativeMethodInfoPtr_get_timeSinceLevelLoad_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665720);
			Time.NativeMethodInfoPtr_get_deltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665721);
			Time.NativeMethodInfoPtr_get_fixedTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665722);
			Time.NativeMethodInfoPtr_get_unscaledTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665723);
			Time.NativeMethodInfoPtr_get_fixedUnscaledTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665724);
			Time.NativeMethodInfoPtr_get_unscaledDeltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665725);
			Time.NativeMethodInfoPtr_get_fixedDeltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665726);
			Time.NativeMethodInfoPtr_set_fixedDeltaTime_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665727);
			Time.NativeMethodInfoPtr_get_maximumDeltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665728);
			Time.NativeMethodInfoPtr_get_smoothDeltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665729);
			Time.NativeMethodInfoPtr_get_timeScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665730);
			Time.NativeMethodInfoPtr_set_timeScale_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665731);
			Time.NativeMethodInfoPtr_get_frameCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665732);
			Time.NativeMethodInfoPtr_get_renderedFrameCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665733);
			Time.NativeMethodInfoPtr_get_realtimeSinceStartup_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665734);
			Time.NativeMethodInfoPtr_get_realtimeSinceStartupAsDouble_Public_Static_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665735);
			Time.NativeMethodInfoPtr_get_captureDeltaTime_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665736);
			Time.NativeMethodInfoPtr_set_captureDeltaTime_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665737);
			Time.NativeMethodInfoPtr_set_captureFramerate_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Time>.NativeClassPtr, 100665738);
			Time.get_timeAsDoubleDelegateField = IL2CPP.ResolveICall<Time.get_timeAsDoubleDelegate>("UnityEngine.Time::get_timeAsDouble");
			Time.get_timeSinceLevelLoadAsDoubleDelegateField = IL2CPP.ResolveICall<Time.get_timeSinceLevelLoadAsDoubleDelegate>("UnityEngine.Time::get_timeSinceLevelLoadAsDouble");
			Time.get_fixedTimeAsDoubleDelegateField = IL2CPP.ResolveICall<Time.get_fixedTimeAsDoubleDelegate>("UnityEngine.Time::get_fixedTimeAsDouble");
			Time.get_unscaledTimeAsDoubleDelegateField = IL2CPP.ResolveICall<Time.get_unscaledTimeAsDoubleDelegate>("UnityEngine.Time::get_unscaledTimeAsDouble");
			Time.get_fixedUnscaledTimeAsDoubleDelegateField = IL2CPP.ResolveICall<Time.get_fixedUnscaledTimeAsDoubleDelegate>("UnityEngine.Time::get_fixedUnscaledTimeAsDouble");
			Time.get_fixedUnscaledDeltaTimeDelegateField = IL2CPP.ResolveICall<Time.get_fixedUnscaledDeltaTimeDelegate>("UnityEngine.Time::get_fixedUnscaledDeltaTime");
			Time.set_maximumDeltaTimeDelegateField = IL2CPP.ResolveICall<Time.set_maximumDeltaTimeDelegate>("UnityEngine.Time::set_maximumDeltaTime");
			Time.get_maximumParticleDeltaTimeDelegateField = IL2CPP.ResolveICall<Time.get_maximumParticleDeltaTimeDelegate>("UnityEngine.Time::get_maximumParticleDeltaTime");
			Time.set_maximumParticleDeltaTimeDelegateField = IL2CPP.ResolveICall<Time.set_maximumParticleDeltaTimeDelegate>("UnityEngine.Time::set_maximumParticleDeltaTime");
			Time.get_inFixedTimeStepDelegateField = IL2CPP.ResolveICall<Time.get_inFixedTimeStepDelegate>("UnityEngine.Time::get_inFixedTimeStep");
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Time(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x00068FFE File Offset: 0x000671FE
		public static double timeAsDouble
		{
			get
			{
				return Time.get_timeAsDoubleDelegateField();
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x0006900A File Offset: 0x0006720A
		public static double timeSinceLevelLoadAsDouble
		{
			get
			{
				return Time.get_timeSinceLevelLoadAsDoubleDelegateField();
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060020B8 RID: 8376 RVA: 0x00069016 File Offset: 0x00067216
		public static double fixedTimeAsDouble
		{
			get
			{
				return Time.get_fixedTimeAsDoubleDelegateField();
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060020B9 RID: 8377 RVA: 0x00069022 File Offset: 0x00067222
		public static double unscaledTimeAsDouble
		{
			get
			{
				return Time.get_unscaledTimeAsDoubleDelegateField();
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x0006902E File Offset: 0x0006722E
		public static double fixedUnscaledTimeAsDouble
		{
			get
			{
				return Time.get_fixedUnscaledTimeAsDoubleDelegateField();
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x0006903A File Offset: 0x0006723A
		public static float fixedUnscaledDeltaTime
		{
			get
			{
				return Time.get_fixedUnscaledDeltaTimeDelegateField();
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060020BD RID: 8381 RVA: 0x00069056 File Offset: 0x00067256
		// (set) Token: 0x060020BE RID: 8382 RVA: 0x00069062 File Offset: 0x00067262
		public static float maximumParticleDeltaTime
		{
			get
			{
				return Time.get_maximumParticleDeltaTimeDelegateField();
			}
			set
			{
				Time.set_maximumParticleDeltaTimeDelegateField(value);
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000690A6 File Offset: 0x000672A6
		public static bool inFixedTimeStep
		{
			get
			{
				return Time.get_inFixedTimeStepDelegateField();
			}
		}

		// Token: 0x04001422 RID: 5154
		private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_Static_get_Single_0;

		// Token: 0x04001423 RID: 5155
		private static readonly IntPtr NativeMethodInfoPtr_get_timeSinceLevelLoad_Public_Static_get_Single_0;

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_Static_get_Single_0;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedTime_Public_Static_get_Single_0;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeMethodInfoPtr_get_unscaledTime_Public_Static_get_Single_0;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedUnscaledTime_Public_Static_get_Single_0;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeMethodInfoPtr_get_unscaledDeltaTime_Public_Static_get_Single_0;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeMethodInfoPtr_get_fixedDeltaTime_Public_Static_get_Single_0;

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeMethodInfoPtr_set_fixedDeltaTime_Public_Static_set_Void_Single_0;

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeMethodInfoPtr_get_maximumDeltaTime_Public_Static_get_Single_0;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeMethodInfoPtr_get_smoothDeltaTime_Public_Static_get_Single_0;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeMethodInfoPtr_get_timeScale_Public_Static_get_Single_0;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeMethodInfoPtr_set_timeScale_Public_Static_set_Void_Single_0;

		// Token: 0x0400142F RID: 5167
		private static readonly IntPtr NativeMethodInfoPtr_get_frameCount_Public_Static_get_Int32_0;

		// Token: 0x04001430 RID: 5168
		private static readonly IntPtr NativeMethodInfoPtr_get_renderedFrameCount_Public_Static_get_Int32_0;

		// Token: 0x04001431 RID: 5169
		private static readonly IntPtr NativeMethodInfoPtr_get_realtimeSinceStartup_Public_Static_get_Single_0;

		// Token: 0x04001432 RID: 5170
		private static readonly IntPtr NativeMethodInfoPtr_get_realtimeSinceStartupAsDouble_Public_Static_get_Double_0;

		// Token: 0x04001433 RID: 5171
		private static readonly IntPtr NativeMethodInfoPtr_get_captureDeltaTime_Public_Static_get_Single_0;

		// Token: 0x04001434 RID: 5172
		private static readonly IntPtr NativeMethodInfoPtr_set_captureDeltaTime_Public_Static_set_Void_Single_0;

		// Token: 0x04001435 RID: 5173
		private static readonly IntPtr NativeMethodInfoPtr_set_captureFramerate_Public_Static_set_Void_Int32_0;

		// Token: 0x04001436 RID: 5174
		private static readonly Time.get_timeAsDoubleDelegate get_timeAsDoubleDelegateField;

		// Token: 0x04001437 RID: 5175
		private static readonly Time.get_timeSinceLevelLoadAsDoubleDelegate get_timeSinceLevelLoadAsDoubleDelegateField;

		// Token: 0x04001438 RID: 5176
		private static readonly Time.get_fixedTimeAsDoubleDelegate get_fixedTimeAsDoubleDelegateField;

		// Token: 0x04001439 RID: 5177
		private static readonly Time.get_unscaledTimeAsDoubleDelegate get_unscaledTimeAsDoubleDelegateField;

		// Token: 0x0400143A RID: 5178
		private static readonly Time.get_fixedUnscaledTimeAsDoubleDelegate get_fixedUnscaledTimeAsDoubleDelegateField;

		// Token: 0x0400143B RID: 5179
		private static readonly Time.get_fixedUnscaledDeltaTimeDelegate get_fixedUnscaledDeltaTimeDelegateField;

		// Token: 0x0400143C RID: 5180
		private static readonly Time.set_maximumDeltaTimeDelegate set_maximumDeltaTimeDelegateField;

		// Token: 0x0400143D RID: 5181
		private static readonly Time.get_maximumParticleDeltaTimeDelegate get_maximumParticleDeltaTimeDelegateField;

		// Token: 0x0400143E RID: 5182
		private static readonly Time.set_maximumParticleDeltaTimeDelegate set_maximumParticleDeltaTimeDelegateField;

		// Token: 0x0400143F RID: 5183
		private static readonly Time.get_inFixedTimeStepDelegate get_inFixedTimeStepDelegateField;

		// Token: 0x02000624 RID: 1572
		// (Invoke) Token: 0x060020C2 RID: 8386
		private delegate double get_timeAsDoubleDelegate();

		// Token: 0x02000625 RID: 1573
		// (Invoke) Token: 0x060020C4 RID: 8388
		private delegate double get_timeSinceLevelLoadAsDoubleDelegate();

		// Token: 0x02000626 RID: 1574
		// (Invoke) Token: 0x060020C6 RID: 8390
		private delegate double get_fixedTimeAsDoubleDelegate();

		// Token: 0x02000627 RID: 1575
		// (Invoke) Token: 0x060020C8 RID: 8392
		private delegate double get_unscaledTimeAsDoubleDelegate();

		// Token: 0x02000628 RID: 1576
		// (Invoke) Token: 0x060020CA RID: 8394
		private delegate double get_fixedUnscaledTimeAsDoubleDelegate();

		// Token: 0x02000629 RID: 1577
		// (Invoke) Token: 0x060020CC RID: 8396
		private delegate float get_fixedUnscaledDeltaTimeDelegate();

		// Token: 0x0200062A RID: 1578
		// (Invoke) Token: 0x060020CE RID: 8398
		private delegate void set_maximumDeltaTimeDelegate(float value);

		// Token: 0x0200062B RID: 1579
		// (Invoke) Token: 0x060020D0 RID: 8400
		private delegate float get_maximumParticleDeltaTimeDelegate();

		// Token: 0x0200062C RID: 1580
		// (Invoke) Token: 0x060020D2 RID: 8402
		private delegate void set_maximumParticleDeltaTimeDelegate(float value);

		// Token: 0x0200062D RID: 1581
		// (Invoke) Token: 0x060020D4 RID: 8404
		private delegate bool get_inFixedTimeStepDelegate();
	}
}
