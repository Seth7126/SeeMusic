using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Playables
{
	// Token: 0x02000002 RID: 2
	public class PlayableDirector : Behaviour
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public unsafe PlayState state
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1183950, RefRangeEnd = 1183956, XrefRangeStart = 1183948, XrefRangeEnd = 1183950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_get_state_Public_get_PlayState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000028BD File Offset: 0x00000ABD
		public unsafe DirectorWrapMode extrapolationMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1183958, RefRangeEnd = 1183959, XrefRangeStart = 1183956, XrefRangeEnd = 1183958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_get_extrapolationMode_Public_get_DirectorWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.SetWrapMode(value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000028C8 File Offset: 0x00000AC8
		public unsafe PlayableAsset playableAsset
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1183962, RefRangeEnd = 1183963, XrefRangeStart = 1183959, XrefRangeEnd = 1183962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_get_playableAsset_Public_get_PlayableAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayableAsset>(intPtr3) : null;
			}
			set
			{
				this.SetPlayableAsset(value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000219C File Offset: 0x0000039C
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002148 File Offset: 0x00000348
		public unsafe DirectorUpdateMode timeUpdateMode
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1183971, RefRangeEnd = 1183975, XrefRangeStart = 1183969, XrefRangeEnd = 1183971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_get_timeUpdateMode_Public_get_DirectorUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1183965, RefRangeEnd = 1183969, XrefRangeStart = 1183963, XrefRangeEnd = 1183965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_set_timeUpdateMode_Public_set_Void_DirectorUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021EC File Offset: 0x000003EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1183977, RefRangeEnd = 1183979, XrefRangeStart = 1183975, XrefRangeEnd = 1183977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002230 File Offset: 0x00000430
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1183981, RefRangeEnd = 1183985, XrefRangeStart = 1183979, XrefRangeEnd = 1183981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Resume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_Resume_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002274 File Offset: 0x00000474
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1183987, RefRangeEnd = 1183990, XrefRangeStart = 1183985, XrefRangeEnd = 1183987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetGenericBinding(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_GetGenericBinding_Public_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022E4 File Offset: 0x000004E4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1183950, RefRangeEnd = 1183956, XrefRangeStart = 1183950, XrefRangeEnd = 1183956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayState GetPlayState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_GetPlayState_Private_PlayState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002334 File Offset: 0x00000534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183958, RefRangeEnd = 1183959, XrefRangeStart = 1183958, XrefRangeEnd = 1183959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectorWrapMode GetWrapMode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_GetWrapMode_Private_DirectorWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002384 File Offset: 0x00000584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183990, XrefRangeEnd = 1183992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptableObject Internal_GetPlayableAsset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_Internal_GetPlayableAsset_Private_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023DC File Offset: 0x000005DC
		[CallerCount(0)]
		public unsafe void SendOnPlayableDirectorPlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_SendOnPlayableDirectorPlay_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002420 File Offset: 0x00000620
		[CallerCount(0)]
		public unsafe void SendOnPlayableDirectorPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_SendOnPlayableDirectorPause_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002464 File Offset: 0x00000664
		[CallerCount(0)]
		public unsafe void SendOnPlayableDirectorStop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableDirector.NativeMethodInfoPtr_SendOnPlayableDirectorStop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024A8 File Offset: 0x000006A8
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableDirector()
		{
			Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.DirectorModule.dll", "UnityEngine.Playables", "PlayableDirector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr);
			PlayableDirector.NativeFieldInfoPtr_played = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, "played");
			PlayableDirector.NativeFieldInfoPtr_paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, "paused");
			PlayableDirector.NativeFieldInfoPtr_stopped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, "stopped");
			PlayableDirector.NativeMethodInfoPtr_get_state_Public_get_PlayState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663297);
			PlayableDirector.NativeMethodInfoPtr_get_extrapolationMode_Public_get_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663298);
			PlayableDirector.NativeMethodInfoPtr_get_playableAsset_Public_get_PlayableAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663299);
			PlayableDirector.NativeMethodInfoPtr_set_timeUpdateMode_Public_set_Void_DirectorUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663300);
			PlayableDirector.NativeMethodInfoPtr_get_timeUpdateMode_Public_get_DirectorUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663301);
			PlayableDirector.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663302);
			PlayableDirector.NativeMethodInfoPtr_Resume_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663303);
			PlayableDirector.NativeMethodInfoPtr_GetGenericBinding_Public_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663304);
			PlayableDirector.NativeMethodInfoPtr_GetPlayState_Private_PlayState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663305);
			PlayableDirector.NativeMethodInfoPtr_GetWrapMode_Private_DirectorWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663306);
			PlayableDirector.NativeMethodInfoPtr_Internal_GetPlayableAsset_Private_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663307);
			PlayableDirector.NativeMethodInfoPtr_SendOnPlayableDirectorPlay_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663308);
			PlayableDirector.NativeMethodInfoPtr_SendOnPlayableDirectorPause_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663309);
			PlayableDirector.NativeMethodInfoPtr_SendOnPlayableDirectorStop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableDirector>.NativeClassPtr, 100663310);
			PlayableDirector.set_timeDelegateField = IL2CPP.ResolveICall<PlayableDirector.set_timeDelegate>("UnityEngine.Playables.PlayableDirector::set_time");
			PlayableDirector.get_timeDelegateField = IL2CPP.ResolveICall<PlayableDirector.get_timeDelegate>("UnityEngine.Playables.PlayableDirector::get_time");
			PlayableDirector.set_initialTimeDelegateField = IL2CPP.ResolveICall<PlayableDirector.set_initialTimeDelegate>("UnityEngine.Playables.PlayableDirector::set_initialTime");
			PlayableDirector.get_initialTimeDelegateField = IL2CPP.ResolveICall<PlayableDirector.get_initialTimeDelegate>("UnityEngine.Playables.PlayableDirector::get_initialTime");
			PlayableDirector.get_durationDelegateField = IL2CPP.ResolveICall<PlayableDirector.get_durationDelegate>("UnityEngine.Playables.PlayableDirector::get_duration");
			PlayableDirector.EvaluateDelegateField = IL2CPP.ResolveICall<PlayableDirector.EvaluateDelegate>("UnityEngine.Playables.PlayableDirector::Evaluate");
			PlayableDirector.PlayDelegateField = IL2CPP.ResolveICall<PlayableDirector.PlayDelegate>("UnityEngine.Playables.PlayableDirector::Play");
			PlayableDirector.StopDelegateField = IL2CPP.ResolveICall<PlayableDirector.StopDelegate>("UnityEngine.Playables.PlayableDirector::Stop");
			PlayableDirector.RebuildGraphDelegateField = IL2CPP.ResolveICall<PlayableDirector.RebuildGraphDelegate>("UnityEngine.Playables.PlayableDirector::RebuildGraph");
			PlayableDirector.ClearGenericBindingDelegateField = IL2CPP.ResolveICall<PlayableDirector.ClearGenericBindingDelegate>("UnityEngine.Playables.PlayableDirector::ClearGenericBinding");
			PlayableDirector.RebindPlayableGraphOutputsDelegateField = IL2CPP.ResolveICall<PlayableDirector.RebindPlayableGraphOutputsDelegate>("UnityEngine.Playables.PlayableDirector::RebindPlayableGraphOutputs");
			PlayableDirector.ProcessPendingGraphChangesDelegateField = IL2CPP.ResolveICall<PlayableDirector.ProcessPendingGraphChangesDelegate>("UnityEngine.Playables.PlayableDirector::ProcessPendingGraphChanges");
			PlayableDirector.HasGenericBindingDelegateField = IL2CPP.ResolveICall<PlayableDirector.HasGenericBindingDelegate>("UnityEngine.Playables.PlayableDirector::HasGenericBinding");
			PlayableDirector.SetWrapModeDelegateField = IL2CPP.ResolveICall<PlayableDirector.SetWrapModeDelegate>("UnityEngine.Playables.PlayableDirector::SetWrapMode");
			PlayableDirector.EvaluateNextFrameDelegateField = IL2CPP.ResolveICall<PlayableDirector.EvaluateNextFrameDelegate>("UnityEngine.Playables.PlayableDirector::EvaluateNextFrame");
			PlayableDirector.SetPlayOnAwakeDelegateField = IL2CPP.ResolveICall<PlayableDirector.SetPlayOnAwakeDelegate>("UnityEngine.Playables.PlayableDirector::SetPlayOnAwake");
			PlayableDirector.GetPlayOnAwakeDelegateField = IL2CPP.ResolveICall<PlayableDirector.GetPlayOnAwakeDelegate>("UnityEngine.Playables.PlayableDirector::GetPlayOnAwake");
			PlayableDirector.Internal_SetGenericBindingDelegateField = IL2CPP.ResolveICall<PlayableDirector.Internal_SetGenericBindingDelegate>("UnityEngine.Playables.PlayableDirector::Internal_SetGenericBinding");
			PlayableDirector.SetPlayableAssetDelegateField = IL2CPP.ResolveICall<PlayableDirector.SetPlayableAssetDelegate>("UnityEngine.Playables.PlayableDirector::SetPlayableAsset");
			PlayableDirector.ResetFrameTimingDelegateField = IL2CPP.ResolveICall<PlayableDirector.ResetFrameTimingDelegate>("UnityEngine.Playables.PlayableDirector::ResetFrameTiming");
			PlayableDirector.PlayOnFrame_InjectedDelegateField = IL2CPP.ResolveICall<PlayableDirector.PlayOnFrame_InjectedDelegate>("UnityEngine.Playables.PlayableDirector::PlayOnFrame_Injected");
			PlayableDirector.ClearReferenceValue_InjectedDelegateField = IL2CPP.ResolveICall<PlayableDirector.ClearReferenceValue_InjectedDelegate>("UnityEngine.Playables.PlayableDirector::ClearReferenceValue_Injected");
			PlayableDirector.SetReferenceValue_InjectedDelegateField = IL2CPP.ResolveICall<PlayableDirector.SetReferenceValue_InjectedDelegate>("UnityEngine.Playables.PlayableDirector::SetReferenceValue_Injected");
			PlayableDirector.GetReferenceValue_InjectedDelegateField = IL2CPP.ResolveICall<PlayableDirector.GetReferenceValue_InjectedDelegate>("UnityEngine.Playables.PlayableDirector::GetReferenceValue_Injected");
			PlayableDirector.GetGraphHandle_InjectedDelegateField = IL2CPP.ResolveICall<PlayableDirector.GetGraphHandle_InjectedDelegate>("UnityEngine.Playables.PlayableDirector::GetGraphHandle_Injected");
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000027A3 File Offset: 0x000009A3
		public PlayableDirector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000027AC File Offset: 0x000009AC
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000027E0 File Offset: 0x000009E0
		public unsafe Action<PlayableDirector> played
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableDirector.NativeFieldInfoPtr_played);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlayableDirector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableDirector.NativeFieldInfoPtr_played), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002808 File Offset: 0x00000A08
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000283C File Offset: 0x00000A3C
		public unsafe Action<PlayableDirector> paused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableDirector.NativeFieldInfoPtr_paused);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlayableDirector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableDirector.NativeFieldInfoPtr_paused), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002864 File Offset: 0x00000A64
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002898 File Offset: 0x00000A98
		public unsafe Action<PlayableDirector> stopped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableDirector.NativeFieldInfoPtr_stopped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlayableDirector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayableDirector.NativeFieldInfoPtr_stopped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000028D4 File Offset: 0x00000AD4
		public PlayableGraph playableGraph
		{
			get
			{
				return this.GetGraphHandle();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028EC File Offset: 0x00000AEC
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002904 File Offset: 0x00000B04
		public bool playOnAwake
		{
			get
			{
				return this.GetPlayOnAwake();
			}
			set
			{
				this.SetPlayOnAwake(value);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000290F File Offset: 0x00000B0F
		public void DeferredEvaluate()
		{
			this.EvaluateNextFrame();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002919 File Offset: 0x00000B19
		public void Play(FrameRate frameRate)
		{
			this.PlayOnFrame(frameRate);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002924 File Offset: 0x00000B24
		public void Play(PlayableAsset asset)
		{
			bool flag = asset == null;
			if (flag)
			{
				throw new ArgumentNullException("asset");
			}
			this.Play(asset, this.extrapolationMode);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002958 File Offset: 0x00000B58
		public void Play(PlayableAsset asset, DirectorWrapMode mode)
		{
			bool flag = asset == null;
			if (flag)
			{
				throw new ArgumentNullException("asset");
			}
			this.playableAsset = asset;
			this.extrapolationMode = mode;
			this.Play();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002993 File Offset: 0x00000B93
		public void SetGenericBinding(Object key, Object value)
		{
			this.Internal_SetGenericBinding(key, value);
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000029B5 File Offset: 0x00000BB5
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000299F File Offset: 0x00000B9F
		public double time
		{
			get
			{
				return PlayableDirector.get_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlayableDirector.set_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000029DD File Offset: 0x00000BDD
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000029C7 File Offset: 0x00000BC7
		public double initialTime
		{
			get
			{
				return PlayableDirector.get_initialTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlayableDirector.set_initialTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000029EF File Offset: 0x00000BEF
		public double duration
		{
			get
			{
				return PlayableDirector.get_durationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002A01 File Offset: 0x00000C01
		public void Evaluate()
		{
			PlayableDirector.EvaluateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002A13 File Offset: 0x00000C13
		public void PlayOnFrame(FrameRate frameRate)
		{
			this.PlayOnFrame_Injected(ref frameRate);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002A1D File Offset: 0x00000C1D
		public void Play()
		{
			PlayableDirector.PlayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002A2F File Offset: 0x00000C2F
		public void Stop()
		{
			PlayableDirector.StopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002A41 File Offset: 0x00000C41
		public void RebuildGraph()
		{
			PlayableDirector.RebuildGraphDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002A53 File Offset: 0x00000C53
		public void ClearReferenceValue(PropertyName id)
		{
			this.ClearReferenceValue_Injected(ref id);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002A5D File Offset: 0x00000C5D
		public void SetReferenceValue(PropertyName id, Object value)
		{
			this.SetReferenceValue_Injected(ref id, value);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002A68 File Offset: 0x00000C68
		public Object GetReferenceValue(PropertyName id, out bool idValid)
		{
			return this.GetReferenceValue_Injected(ref id, out idValid);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002A73 File Offset: 0x00000C73
		public void ClearGenericBinding(Object key)
		{
			PlayableDirector.ClearGenericBindingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(key));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002A8E File Offset: 0x00000C8E
		public void RebindPlayableGraphOutputs()
		{
			PlayableDirector.RebindPlayableGraphOutputsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002AA0 File Offset: 0x00000CA0
		public void ProcessPendingGraphChanges()
		{
			PlayableDirector.ProcessPendingGraphChangesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002AB2 File Offset: 0x00000CB2
		public bool HasGenericBinding(Object key)
		{
			return PlayableDirector.HasGenericBindingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(key));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002ACD File Offset: 0x00000CCD
		public void SetWrapMode(DirectorWrapMode mode)
		{
			PlayableDirector.SetWrapModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), mode);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002AE3 File Offset: 0x00000CE3
		public void EvaluateNextFrame()
		{
			PlayableDirector.EvaluateNextFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002AF8 File Offset: 0x00000CF8
		public PlayableGraph GetGraphHandle()
		{
			PlayableGraph playableGraph;
			this.GetGraphHandle_Injected(out playableGraph);
			return playableGraph;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002B0E File Offset: 0x00000D0E
		public void SetPlayOnAwake(bool on)
		{
			PlayableDirector.SetPlayOnAwakeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), on);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002B24 File Offset: 0x00000D24
		public bool GetPlayOnAwake()
		{
			return PlayableDirector.GetPlayOnAwakeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002B36 File Offset: 0x00000D36
		public void Internal_SetGenericBinding(Object key, Object value)
		{
			PlayableDirector.Internal_SetGenericBindingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(key), IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002B5A File Offset: 0x00000D5A
		public void SetPlayableAsset(ScriptableObject asset)
		{
			PlayableDirector.SetPlayableAssetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(asset));
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002B75 File Offset: 0x00000D75
		public void add_played(Action<PlayableDirector> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002B75 File Offset: 0x00000D75
		public void remove_played(Action<PlayableDirector> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002B75 File Offset: 0x00000D75
		public void add_paused(Action<PlayableDirector> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002B75 File Offset: 0x00000D75
		public void remove_paused(Action<PlayableDirector> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002B75 File Offset: 0x00000D75
		public void add_stopped(Action<PlayableDirector> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002B75 File Offset: 0x00000D75
		public void remove_stopped(Action<PlayableDirector> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002B82 File Offset: 0x00000D82
		public static void ResetFrameTiming()
		{
			PlayableDirector.ResetFrameTimingDelegateField();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002B8E File Offset: 0x00000D8E
		public void PlayOnFrame_Injected(ref FrameRate frameRate)
		{
			PlayableDirector.PlayOnFrame_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref frameRate);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002BA4 File Offset: 0x00000DA4
		public void ClearReferenceValue_Injected(ref PropertyName id)
		{
			PlayableDirector.ClearReferenceValue_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref id);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002BBA File Offset: 0x00000DBA
		public void SetReferenceValue_Injected(ref PropertyName id, Object value)
		{
			PlayableDirector.SetReferenceValue_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref id, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002BDC File Offset: 0x00000DDC
		public Object GetReferenceValue_Injected(ref PropertyName id, out bool idValid)
		{
			IntPtr intPtr = PlayableDirector.GetReferenceValue_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref id, out idValid);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002C19 File Offset: 0x00000E19
		public void GetGraphHandle_Injected(out PlayableGraph ret)
		{
			PlayableDirector.GetGraphHandle_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_played;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_paused;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_stopped;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_PlayState_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_extrapolationMode_Public_get_DirectorWrapMode_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_get_playableAsset_Public_get_PlayableAsset_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_set_timeUpdateMode_Public_set_Void_DirectorUpdateMode_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_get_timeUpdateMode_Public_get_DirectorUpdateMode_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_Resume_Public_Void_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericBinding_Public_Object_Object_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayState_Private_PlayState_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_GetWrapMode_Private_DirectorWrapMode_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetPlayableAsset_Private_ScriptableObject_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_SendOnPlayableDirectorPlay_Private_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_SendOnPlayableDirectorPause_Private_Void_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_SendOnPlayableDirectorStop_Private_Void_0;

		// Token: 0x04000012 RID: 18
		private static readonly PlayableDirector.set_timeDelegate set_timeDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly PlayableDirector.get_timeDelegate get_timeDelegateField;

		// Token: 0x04000014 RID: 20
		private static readonly PlayableDirector.set_initialTimeDelegate set_initialTimeDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly PlayableDirector.get_initialTimeDelegate get_initialTimeDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly PlayableDirector.get_durationDelegate get_durationDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly PlayableDirector.EvaluateDelegate EvaluateDelegateField;

		// Token: 0x04000018 RID: 24
		private static readonly PlayableDirector.PlayDelegate PlayDelegateField;

		// Token: 0x04000019 RID: 25
		private static readonly PlayableDirector.StopDelegate StopDelegateField;

		// Token: 0x0400001A RID: 26
		private static readonly PlayableDirector.RebuildGraphDelegate RebuildGraphDelegateField;

		// Token: 0x0400001B RID: 27
		private static readonly PlayableDirector.ClearGenericBindingDelegate ClearGenericBindingDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly PlayableDirector.RebindPlayableGraphOutputsDelegate RebindPlayableGraphOutputsDelegateField;

		// Token: 0x0400001D RID: 29
		private static readonly PlayableDirector.ProcessPendingGraphChangesDelegate ProcessPendingGraphChangesDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly PlayableDirector.HasGenericBindingDelegate HasGenericBindingDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly PlayableDirector.SetWrapModeDelegate SetWrapModeDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly PlayableDirector.EvaluateNextFrameDelegate EvaluateNextFrameDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly PlayableDirector.SetPlayOnAwakeDelegate SetPlayOnAwakeDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly PlayableDirector.GetPlayOnAwakeDelegate GetPlayOnAwakeDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly PlayableDirector.Internal_SetGenericBindingDelegate Internal_SetGenericBindingDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly PlayableDirector.SetPlayableAssetDelegate SetPlayableAssetDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly PlayableDirector.ResetFrameTimingDelegate ResetFrameTimingDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly PlayableDirector.PlayOnFrame_InjectedDelegate PlayOnFrame_InjectedDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly PlayableDirector.ClearReferenceValue_InjectedDelegate ClearReferenceValue_InjectedDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly PlayableDirector.SetReferenceValue_InjectedDelegate SetReferenceValue_InjectedDelegateField;

		// Token: 0x04000029 RID: 41
		private static readonly PlayableDirector.GetReferenceValue_InjectedDelegate GetReferenceValue_InjectedDelegateField;

		// Token: 0x0400002A RID: 42
		private static readonly PlayableDirector.GetGraphHandle_InjectedDelegate GetGraphHandle_InjectedDelegateField;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000046 RID: 70
		private delegate void set_timeDelegate(IntPtr @this, double value);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000048 RID: 72
		private delegate double get_timeDelegate(IntPtr @this);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600004A RID: 74
		private delegate void set_initialTimeDelegate(IntPtr @this, double value);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600004C RID: 76
		private delegate double get_initialTimeDelegate(IntPtr @this);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600004E RID: 78
		private delegate double get_durationDelegate(IntPtr @this);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000050 RID: 80
		private delegate void EvaluateDelegate(IntPtr @this);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000052 RID: 82
		private delegate void PlayDelegate(IntPtr @this);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000054 RID: 84
		private delegate void StopDelegate(IntPtr @this);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000056 RID: 86
		private delegate void RebuildGraphDelegate(IntPtr @this);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000058 RID: 88
		private delegate void ClearGenericBindingDelegate(IntPtr @this, IntPtr key);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600005A RID: 90
		private delegate void RebindPlayableGraphOutputsDelegate(IntPtr @this);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600005C RID: 92
		private delegate void ProcessPendingGraphChangesDelegate(IntPtr @this);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600005E RID: 94
		private delegate bool HasGenericBindingDelegate(IntPtr @this, IntPtr key);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000060 RID: 96
		private delegate void SetWrapModeDelegate(IntPtr @this, DirectorWrapMode mode);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000062 RID: 98
		private delegate void EvaluateNextFrameDelegate(IntPtr @this);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000064 RID: 100
		private delegate void SetPlayOnAwakeDelegate(IntPtr @this, bool on);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000066 RID: 102
		private delegate bool GetPlayOnAwakeDelegate(IntPtr @this);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000068 RID: 104
		private delegate void Internal_SetGenericBindingDelegate(IntPtr @this, IntPtr key, IntPtr value);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600006A RID: 106
		private delegate void SetPlayableAssetDelegate(IntPtr @this, IntPtr asset);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600006C RID: 108
		private delegate void ResetFrameTimingDelegate();

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600006E RID: 110
		private delegate void PlayOnFrame_InjectedDelegate(IntPtr @this, IntPtr frameRate);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000070 RID: 112
		private delegate void ClearReferenceValue_InjectedDelegate(IntPtr @this, IntPtr id);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000072 RID: 114
		private delegate void SetReferenceValue_InjectedDelegate(IntPtr @this, IntPtr id, IntPtr value);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000074 RID: 116
		private delegate IntPtr GetReferenceValue_InjectedDelegate(IntPtr @this, IntPtr id, [Out] IntPtr idValid);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000076 RID: 118
		private delegate void GetGraphHandle_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
