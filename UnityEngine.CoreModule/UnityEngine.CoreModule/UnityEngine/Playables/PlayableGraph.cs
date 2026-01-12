using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Playables
{
	// Token: 0x02000942 RID: 2370
	[StructLayout(2)]
	public struct PlayableGraph
	{
		// Token: 0x06003272 RID: 12914 RVA: 0x000A44D4 File Offset: 0x000A26D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845630, RefRangeEnd = 845631, XrefRangeStart = 845621, XrefRangeEnd = 845630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Connect<U, V>(U source, int sourceOutputPort, V destination, int destinationInputPort) where U : new() where V : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(U).IsValueType)
				{
					U u = source;
					intPtr = ((u is string) ? IL2CPP.ManagedStringToIl2Cpp(u as string) : IL2CPP.Il2CppObjectBaseToPtr(u as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref source;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceOutputPort;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(V).IsValueType)
			{
				V v = destination;
				intPtr2 = ((v is string) ? IL2CPP.ManagedStringToIl2Cpp(v as string) : IL2CPP.Il2CppObjectBaseToPtr(v as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref destination;
			}
			ptr3 = intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationInputPort;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.MethodInfoStoreGeneric_Connect_Public_Boolean_U_Int32_V_Int32_0<U, V>.Pointer, ref this, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x000A45E8 File Offset: 0x000A27E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845633, RefRangeEnd = 845634, XrefRangeStart = 845631, XrefRangeEnd = 845633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x000A462C File Offset: 0x000A282C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845636, RefRangeEnd = 845637, XrefRangeStart = 845634, XrefRangeEnd = 845636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPlayableCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_GetPlayableCount_Public_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x000A4670 File Offset: 0x000A2870
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845639, RefRangeEnd = 845640, XrefRangeStart = 845637, XrefRangeEnd = 845639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle CreatePlayableHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_CreatePlayableHandle_Internal_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x000A46B4 File Offset: 0x000A28B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845640, XrefRangeEnd = 845642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CreateScriptOutputInternal(string name, out PlayableOutputHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_CreateScriptOutputInternal_Internal_Boolean_String_byref_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x000A4720 File Offset: 0x000A2920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845644, RefRangeEnd = 845645, XrefRangeStart = 845642, XrefRangeEnd = 845644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ConnectInternal(PlayableHandle source, int sourceOutputPort, PlayableHandle destination, int destinationInputPort)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceOutputPort;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destination;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationInputPort;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_ConnectInternal_Private_Boolean_PlayableHandle_Int32_PlayableHandle_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000A47AC File Offset: 0x000A29AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845633, RefRangeEnd = 845634, XrefRangeStart = 845633, XrefRangeEnd = 845634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid_Injected(ref PlayableGraph _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableGraph_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x000A4800 File Offset: 0x000A2A00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845636, RefRangeEnd = 845637, XrefRangeStart = 845636, XrefRangeEnd = 845637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetPlayableCount_Injected(ref PlayableGraph _unity_self)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_GetPlayableCount_Injected_Private_Static_Int32_byref_PlayableGraph_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x000A4854 File Offset: 0x000A2A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845645, XrefRangeEnd = 845647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreatePlayableHandle_Injected(ref PlayableGraph _unity_self, out PlayableHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_CreatePlayableHandle_Injected_Private_Static_Void_byref_PlayableGraph_byref_PlayableHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x000A48B0 File Offset: 0x000A2AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateScriptOutputInternal_Injected(ref PlayableGraph _unity_self, string name, out PlayableOutputHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_CreateScriptOutputInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_String_byref_PlayableOutputHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x000A4930 File Offset: 0x000A2B30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845647, XrefRangeEnd = 845649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ConnectInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle source, int sourceOutputPort, ref PlayableHandle destination, int destinationInputPort)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &_unity_self;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &source;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceOutputPort;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destination;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destinationInputPort;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayableGraph.NativeMethodInfoPtr_ConnectInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_Int32_byref_PlayableHandle_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x000A49D4 File Offset: 0x000A2BD4
		// Note: this type is marked as 'beforefieldinit'.
		static PlayableGraph()
		{
			Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "PlayableGraph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr);
			PlayableGraph.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, "m_Handle");
			PlayableGraph.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, "m_Version");
			PlayableGraph.NativeMethodInfoPtr_Connect_Public_Boolean_U_Int32_V_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667047);
			PlayableGraph.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667048);
			PlayableGraph.NativeMethodInfoPtr_GetPlayableCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667049);
			PlayableGraph.NativeMethodInfoPtr_CreatePlayableHandle_Internal_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667050);
			PlayableGraph.NativeMethodInfoPtr_CreateScriptOutputInternal_Internal_Boolean_String_byref_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667051);
			PlayableGraph.NativeMethodInfoPtr_ConnectInternal_Private_Boolean_PlayableHandle_Int32_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667052);
			PlayableGraph.NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667053);
			PlayableGraph.NativeMethodInfoPtr_GetPlayableCount_Injected_Private_Static_Int32_byref_PlayableGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667054);
			PlayableGraph.NativeMethodInfoPtr_CreatePlayableHandle_Injected_Private_Static_Void_byref_PlayableGraph_byref_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667055);
			PlayableGraph.NativeMethodInfoPtr_CreateScriptOutputInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_String_byref_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667056);
			PlayableGraph.NativeMethodInfoPtr_ConnectInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_Int32_byref_PlayableHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, 100667057);
			PlayableGraph.Create_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.Create_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::Create_Injected");
			PlayableGraph.Destroy_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.Destroy_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::Destroy_Injected");
			PlayableGraph.IsPlaying_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.IsPlaying_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::IsPlaying_Injected");
			PlayableGraph.IsDone_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.IsDone_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::IsDone_Injected");
			PlayableGraph.Play_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.Play_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::Play_Injected");
			PlayableGraph.Stop_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.Stop_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::Stop_Injected");
			PlayableGraph.Evaluate_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.Evaluate_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::Evaluate_Injected");
			PlayableGraph.GetTimeUpdateMode_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetTimeUpdateMode_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetTimeUpdateMode_Injected");
			PlayableGraph.SetTimeUpdateMode_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.SetTimeUpdateMode_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::SetTimeUpdateMode_Injected");
			PlayableGraph.GetResolver_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetResolver_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetResolver_Injected");
			PlayableGraph.SetResolver_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.SetResolver_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::SetResolver_Injected");
			PlayableGraph.GetRootPlayableCount_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetRootPlayableCount_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetRootPlayableCount_Injected");
			PlayableGraph.SynchronizeEvaluation_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.SynchronizeEvaluation_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::SynchronizeEvaluation_Injected");
			PlayableGraph.GetOutputCount_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetOutputCount_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetOutputCount_Injected");
			PlayableGraph.GetRootPlayableInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetRootPlayableInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetRootPlayableInternal_Injected");
			PlayableGraph.DestroyOutputInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.DestroyOutputInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::DestroyOutputInternal_Injected");
			PlayableGraph.IsMatchFrameRateEnabled_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.IsMatchFrameRateEnabled_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::IsMatchFrameRateEnabled_Injected");
			PlayableGraph.EnableMatchFrameRate_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.EnableMatchFrameRate_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::EnableMatchFrameRate_Injected");
			PlayableGraph.DisableMatchFrameRate_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.DisableMatchFrameRate_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::DisableMatchFrameRate_Injected");
			PlayableGraph.GetFrameRate_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetFrameRate_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetFrameRate_Injected");
			PlayableGraph.GetOutputInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetOutputInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetOutputInternal_Injected");
			PlayableGraph.GetOutputCountByTypeInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetOutputCountByTypeInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetOutputCountByTypeInternal_Injected");
			PlayableGraph.GetOutputByTypeInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.GetOutputByTypeInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::GetOutputByTypeInternal_Injected");
			PlayableGraph.DisconnectInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.DisconnectInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::DisconnectInternal_Injected");
			PlayableGraph.DestroyPlayableInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.DestroyPlayableInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::DestroyPlayableInternal_Injected");
			PlayableGraph.DestroySubgraphInternal_InjectedDelegateField = IL2CPP.ResolveICall<PlayableGraph.DestroySubgraphInternal_InjectedDelegate>("UnityEngine.Playables.PlayableGraph::DestroySubgraphInternal_Injected");
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x000A4C8E File Offset: 0x000A2E8E
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr, ref this));
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x000A4CA0 File Offset: 0x000A2EA0
		public Playable GetRootPlayable(int index)
		{
			PlayableHandle rootPlayableInternal = this.GetRootPlayableInternal(index);
			return new Playable(rootPlayableInternal);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x000A4CC0 File Offset: 0x000A2EC0
		public int GetOutputCountByType<T>() where T : struct
		{
			return this.GetOutputCountByTypeInternal(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()));
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x000A4CE4 File Offset: 0x000A2EE4
		public PlayableOutput GetOutput(int index)
		{
			PlayableOutputHandle playableOutputHandle;
			bool flag = !this.GetOutputInternal(index, out playableOutputHandle);
			PlayableOutput playableOutput;
			if (flag)
			{
				playableOutput = PlayableOutput.Null;
			}
			else
			{
				playableOutput = new PlayableOutput(playableOutputHandle);
			}
			return playableOutput;
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x000A4D14 File Offset: 0x000A2F14
		public PlayableOutput GetOutputByType<T>(int index) where T : struct
		{
			PlayableOutputHandle playableOutputHandle;
			bool flag = !this.GetOutputByTypeInternal(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<T>()), index, out playableOutputHandle);
			PlayableOutput playableOutput;
			if (flag)
			{
				playableOutput = PlayableOutput.Null;
			}
			else
			{
				playableOutput = new PlayableOutput(playableOutputHandle);
			}
			return playableOutput;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x000A4D4E File Offset: 0x000A2F4E
		public void Evaluate()
		{
			this.Evaluate(0f);
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x000A4D60 File Offset: 0x000A2F60
		public static PlayableGraph Create()
		{
			return PlayableGraph.Create(null);
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x000A4D78 File Offset: 0x000A2F78
		public static PlayableGraph Create(string name)
		{
			PlayableGraph playableGraph;
			PlayableGraph.Create_Injected(name, out playableGraph);
			return playableGraph;
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x000A4D8E File Offset: 0x000A2F8E
		public void Destroy()
		{
			PlayableGraph.Destroy_Injected(ref this);
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x000A4D96 File Offset: 0x000A2F96
		public bool IsPlaying()
		{
			return PlayableGraph.IsPlaying_Injected(ref this);
		}

		// Token: 0x06003288 RID: 12936 RVA: 0x000A4D9E File Offset: 0x000A2F9E
		public bool IsDone()
		{
			return PlayableGraph.IsDone_Injected(ref this);
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x000A4DA6 File Offset: 0x000A2FA6
		public void Play()
		{
			PlayableGraph.Play_Injected(ref this);
		}

		// Token: 0x0600328A RID: 12938 RVA: 0x000A4DAE File Offset: 0x000A2FAE
		public void Stop()
		{
			PlayableGraph.Stop_Injected(ref this);
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x000A4DB6 File Offset: 0x000A2FB6
		public void Evaluate(float deltaTime)
		{
			PlayableGraph.Evaluate_Injected(ref this, deltaTime);
		}

		// Token: 0x0600328C RID: 12940 RVA: 0x000A4DBF File Offset: 0x000A2FBF
		public DirectorUpdateMode GetTimeUpdateMode()
		{
			return PlayableGraph.GetTimeUpdateMode_Injected(ref this);
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x000A4DC7 File Offset: 0x000A2FC7
		public void SetTimeUpdateMode(DirectorUpdateMode value)
		{
			PlayableGraph.SetTimeUpdateMode_Injected(ref this, value);
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x000A4DD0 File Offset: 0x000A2FD0
		public IExposedPropertyTable GetResolver()
		{
			return PlayableGraph.GetResolver_Injected(ref this);
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x000A4DD8 File Offset: 0x000A2FD8
		public void SetResolver(IExposedPropertyTable value)
		{
			PlayableGraph.SetResolver_Injected(ref this, value);
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x000A4DE1 File Offset: 0x000A2FE1
		public int GetRootPlayableCount()
		{
			return PlayableGraph.GetRootPlayableCount_Injected(ref this);
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x000A4DE9 File Offset: 0x000A2FE9
		public void SynchronizeEvaluation(PlayableGraph playable)
		{
			PlayableGraph.SynchronizeEvaluation_Injected(ref this, ref playable);
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x000A4DF3 File Offset: 0x000A2FF3
		public int GetOutputCount()
		{
			return PlayableGraph.GetOutputCount_Injected(ref this);
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x000A4DFC File Offset: 0x000A2FFC
		public PlayableHandle GetRootPlayableInternal(int index)
		{
			PlayableHandle playableHandle;
			PlayableGraph.GetRootPlayableInternal_Injected(ref this, index, out playableHandle);
			return playableHandle;
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x000A4E13 File Offset: 0x000A3013
		public void DestroyOutputInternal(PlayableOutputHandle handle)
		{
			PlayableGraph.DestroyOutputInternal_Injected(ref this, ref handle);
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x000A4E1D File Offset: 0x000A301D
		public bool IsMatchFrameRateEnabled()
		{
			return PlayableGraph.IsMatchFrameRateEnabled_Injected(ref this);
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x000A4E25 File Offset: 0x000A3025
		public void EnableMatchFrameRate(FrameRate frameRate)
		{
			PlayableGraph.EnableMatchFrameRate_Injected(ref this, ref frameRate);
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x000A4E2F File Offset: 0x000A302F
		public void DisableMatchFrameRate()
		{
			PlayableGraph.DisableMatchFrameRate_Injected(ref this);
		}

		// Token: 0x06003298 RID: 12952 RVA: 0x000A4E38 File Offset: 0x000A3038
		public FrameRate GetFrameRate()
		{
			FrameRate frameRate;
			PlayableGraph.GetFrameRate_Injected(ref this, out frameRate);
			return frameRate;
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x000A4E4E File Offset: 0x000A304E
		public bool GetOutputInternal(int index, out PlayableOutputHandle handle)
		{
			return PlayableGraph.GetOutputInternal_Injected(ref this, index, out handle);
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x000A4E58 File Offset: 0x000A3058
		public int GetOutputCountByTypeInternal(Type outputType)
		{
			return PlayableGraph.GetOutputCountByTypeInternal_Injected(ref this, outputType);
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x000A4E61 File Offset: 0x000A3061
		public bool GetOutputByTypeInternal(Type outputType, int index, out PlayableOutputHandle handle)
		{
			return PlayableGraph.GetOutputByTypeInternal_Injected(ref this, outputType, index, out handle);
		}

		// Token: 0x0600329C RID: 12956 RVA: 0x000A4E6C File Offset: 0x000A306C
		public void DisconnectInternal(PlayableHandle playable, int inputPort)
		{
			PlayableGraph.DisconnectInternal_Injected(ref this, ref playable, inputPort);
		}

		// Token: 0x0600329D RID: 12957 RVA: 0x000A4E77 File Offset: 0x000A3077
		public void DestroyPlayableInternal(PlayableHandle playable)
		{
			PlayableGraph.DestroyPlayableInternal_Injected(ref this, ref playable);
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x000A4E81 File Offset: 0x000A3081
		public void DestroySubgraphInternal(PlayableHandle playable)
		{
			PlayableGraph.DestroySubgraphInternal_Injected(ref this, ref playable);
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x000A4E8B File Offset: 0x000A308B
		public static void Create_Injected(string name, out PlayableGraph ret)
		{
			PlayableGraph.Create_InjectedDelegateField(IL2CPP.ManagedStringToIl2Cpp(name), out ret);
		}

		// Token: 0x060032A0 RID: 12960 RVA: 0x000A4EA4 File Offset: 0x000A30A4
		public static void Destroy_Injected(ref PlayableGraph _unity_self)
		{
			PlayableGraph.Destroy_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032A1 RID: 12961 RVA: 0x000A4EB4 File Offset: 0x000A30B4
		public static bool IsPlaying_Injected(ref PlayableGraph _unity_self)
		{
			return PlayableGraph.IsPlaying_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032A2 RID: 12962 RVA: 0x000A4EC4 File Offset: 0x000A30C4
		public static bool IsDone_Injected(ref PlayableGraph _unity_self)
		{
			return PlayableGraph.IsDone_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032A3 RID: 12963 RVA: 0x000A4ED4 File Offset: 0x000A30D4
		public static void Play_Injected(ref PlayableGraph _unity_self)
		{
			PlayableGraph.Play_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032A4 RID: 12964 RVA: 0x000A4EE4 File Offset: 0x000A30E4
		public static void Stop_Injected(ref PlayableGraph _unity_self)
		{
			PlayableGraph.Stop_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032A5 RID: 12965 RVA: 0x000A4EF4 File Offset: 0x000A30F4
		public static void Evaluate_Injected(ref PlayableGraph _unity_self, float deltaTime)
		{
			PlayableGraph.Evaluate_InjectedDelegateField(ref _unity_self, deltaTime);
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x000A4F08 File Offset: 0x000A3108
		public static DirectorUpdateMode GetTimeUpdateMode_Injected(ref PlayableGraph _unity_self)
		{
			return PlayableGraph.GetTimeUpdateMode_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x000A4F18 File Offset: 0x000A3118
		public static void SetTimeUpdateMode_Injected(ref PlayableGraph _unity_self, DirectorUpdateMode value)
		{
			PlayableGraph.SetTimeUpdateMode_InjectedDelegateField(ref _unity_self, value);
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x000A4F2C File Offset: 0x000A312C
		public static IExposedPropertyTable GetResolver_Injected(ref PlayableGraph _unity_self)
		{
			IntPtr intPtr = PlayableGraph.GetResolver_InjectedDelegateField(ref _unity_self);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IExposedPropertyTable>(intPtr2) : null;
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x000A4F5F File Offset: 0x000A315F
		public static void SetResolver_Injected(ref PlayableGraph _unity_self, IExposedPropertyTable value)
		{
			PlayableGraph.SetResolver_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x000A4F78 File Offset: 0x000A3178
		public static int GetRootPlayableCount_Injected(ref PlayableGraph _unity_self)
		{
			return PlayableGraph.GetRootPlayableCount_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x000A4F88 File Offset: 0x000A3188
		public static void SynchronizeEvaluation_Injected(ref PlayableGraph _unity_self, ref PlayableGraph playable)
		{
			PlayableGraph.SynchronizeEvaluation_InjectedDelegateField(ref _unity_self, ref playable);
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x000A4F9C File Offset: 0x000A319C
		public static int GetOutputCount_Injected(ref PlayableGraph _unity_self)
		{
			return PlayableGraph.GetOutputCount_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x000A4FAC File Offset: 0x000A31AC
		public static void GetRootPlayableInternal_Injected(ref PlayableGraph _unity_self, int index, out PlayableHandle ret)
		{
			PlayableGraph.GetRootPlayableInternal_InjectedDelegateField(ref _unity_self, index, out ret);
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x000A4FC4 File Offset: 0x000A31C4
		public static void DestroyOutputInternal_Injected(ref PlayableGraph _unity_self, ref PlayableOutputHandle handle)
		{
			PlayableGraph.DestroyOutputInternal_InjectedDelegateField(ref _unity_self, ref handle);
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x000A4FD8 File Offset: 0x000A31D8
		public static bool IsMatchFrameRateEnabled_Injected(ref PlayableGraph _unity_self)
		{
			return PlayableGraph.IsMatchFrameRateEnabled_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x000A4FE8 File Offset: 0x000A31E8
		public static void EnableMatchFrameRate_Injected(ref PlayableGraph _unity_self, ref FrameRate frameRate)
		{
			PlayableGraph.EnableMatchFrameRate_InjectedDelegateField(ref _unity_self, ref frameRate);
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x000A4FFC File Offset: 0x000A31FC
		public static void DisableMatchFrameRate_Injected(ref PlayableGraph _unity_self)
		{
			PlayableGraph.DisableMatchFrameRate_InjectedDelegateField(ref _unity_self);
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x000A500C File Offset: 0x000A320C
		public static void GetFrameRate_Injected(ref PlayableGraph _unity_self, out FrameRate ret)
		{
			PlayableGraph.GetFrameRate_InjectedDelegateField(ref _unity_self, out ret);
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x000A5020 File Offset: 0x000A3220
		public static bool GetOutputInternal_Injected(ref PlayableGraph _unity_self, int index, out PlayableOutputHandle handle)
		{
			return PlayableGraph.GetOutputInternal_InjectedDelegateField(ref _unity_self, index, out handle);
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x000A5038 File Offset: 0x000A3238
		public static int GetOutputCountByTypeInternal_Injected(ref PlayableGraph _unity_self, Type outputType)
		{
			return PlayableGraph.GetOutputCountByTypeInternal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(outputType));
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x000A5051 File Offset: 0x000A3251
		public static bool GetOutputByTypeInternal_Injected(ref PlayableGraph _unity_self, Type outputType, int index, out PlayableOutputHandle handle)
		{
			return PlayableGraph.GetOutputByTypeInternal_InjectedDelegateField(ref _unity_self, IL2CPP.Il2CppObjectBaseToPtr(outputType), index, out handle);
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x000A5072 File Offset: 0x000A3272
		public static void DisconnectInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle playable, int inputPort)
		{
			PlayableGraph.DisconnectInternal_InjectedDelegateField(ref _unity_self, ref playable, inputPort);
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x000A508A File Offset: 0x000A328A
		public static void DestroyPlayableInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle playable)
		{
			PlayableGraph.DestroyPlayableInternal_InjectedDelegateField(ref _unity_self, ref playable);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x000A509E File Offset: 0x000A329E
		public static void DestroySubgraphInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle playable)
		{
			PlayableGraph.DestroySubgraphInternal_InjectedDelegateField(ref _unity_self, ref playable);
		}

		// Token: 0x04002026 RID: 8230
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04002027 RID: 8231
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04002028 RID: 8232
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Boolean_U_Int32_V_Int32_0;

		// Token: 0x04002029 RID: 8233
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x0400202A RID: 8234
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayableCount_Public_Int32_0;

		// Token: 0x0400202B RID: 8235
		private static readonly IntPtr NativeMethodInfoPtr_CreatePlayableHandle_Internal_PlayableHandle_0;

		// Token: 0x0400202C RID: 8236
		private static readonly IntPtr NativeMethodInfoPtr_CreateScriptOutputInternal_Internal_Boolean_String_byref_PlayableOutputHandle_0;

		// Token: 0x0400202D RID: 8237
		private static readonly IntPtr NativeMethodInfoPtr_ConnectInternal_Private_Boolean_PlayableHandle_Int32_PlayableHandle_Int32_0;

		// Token: 0x0400202E RID: 8238
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Injected_Private_Static_Boolean_byref_PlayableGraph_0;

		// Token: 0x0400202F RID: 8239
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayableCount_Injected_Private_Static_Int32_byref_PlayableGraph_0;

		// Token: 0x04002030 RID: 8240
		private static readonly IntPtr NativeMethodInfoPtr_CreatePlayableHandle_Injected_Private_Static_Void_byref_PlayableGraph_byref_PlayableHandle_0;

		// Token: 0x04002031 RID: 8241
		private static readonly IntPtr NativeMethodInfoPtr_CreateScriptOutputInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_String_byref_PlayableOutputHandle_0;

		// Token: 0x04002032 RID: 8242
		private static readonly IntPtr NativeMethodInfoPtr_ConnectInternal_Injected_Private_Static_Boolean_byref_PlayableGraph_byref_PlayableHandle_Int32_byref_PlayableHandle_Int32_0;

		// Token: 0x04002033 RID: 8243
		[FieldOffset(0)]
		public IntPtr m_Handle;

		// Token: 0x04002034 RID: 8244
		[FieldOffset(8)]
		public uint m_Version;

		// Token: 0x04002035 RID: 8245
		private static readonly PlayableGraph.Create_InjectedDelegate Create_InjectedDelegateField;

		// Token: 0x04002036 RID: 8246
		private static readonly PlayableGraph.Destroy_InjectedDelegate Destroy_InjectedDelegateField;

		// Token: 0x04002037 RID: 8247
		private static readonly PlayableGraph.IsPlaying_InjectedDelegate IsPlaying_InjectedDelegateField;

		// Token: 0x04002038 RID: 8248
		private static readonly PlayableGraph.IsDone_InjectedDelegate IsDone_InjectedDelegateField;

		// Token: 0x04002039 RID: 8249
		private static readonly PlayableGraph.Play_InjectedDelegate Play_InjectedDelegateField;

		// Token: 0x0400203A RID: 8250
		private static readonly PlayableGraph.Stop_InjectedDelegate Stop_InjectedDelegateField;

		// Token: 0x0400203B RID: 8251
		private static readonly PlayableGraph.Evaluate_InjectedDelegate Evaluate_InjectedDelegateField;

		// Token: 0x0400203C RID: 8252
		private static readonly PlayableGraph.GetTimeUpdateMode_InjectedDelegate GetTimeUpdateMode_InjectedDelegateField;

		// Token: 0x0400203D RID: 8253
		private static readonly PlayableGraph.SetTimeUpdateMode_InjectedDelegate SetTimeUpdateMode_InjectedDelegateField;

		// Token: 0x0400203E RID: 8254
		private static readonly PlayableGraph.GetResolver_InjectedDelegate GetResolver_InjectedDelegateField;

		// Token: 0x0400203F RID: 8255
		private static readonly PlayableGraph.SetResolver_InjectedDelegate SetResolver_InjectedDelegateField;

		// Token: 0x04002040 RID: 8256
		private static readonly PlayableGraph.GetRootPlayableCount_InjectedDelegate GetRootPlayableCount_InjectedDelegateField;

		// Token: 0x04002041 RID: 8257
		private static readonly PlayableGraph.SynchronizeEvaluation_InjectedDelegate SynchronizeEvaluation_InjectedDelegateField;

		// Token: 0x04002042 RID: 8258
		private static readonly PlayableGraph.GetOutputCount_InjectedDelegate GetOutputCount_InjectedDelegateField;

		// Token: 0x04002043 RID: 8259
		private static readonly PlayableGraph.GetRootPlayableInternal_InjectedDelegate GetRootPlayableInternal_InjectedDelegateField;

		// Token: 0x04002044 RID: 8260
		private static readonly PlayableGraph.DestroyOutputInternal_InjectedDelegate DestroyOutputInternal_InjectedDelegateField;

		// Token: 0x04002045 RID: 8261
		private static readonly PlayableGraph.IsMatchFrameRateEnabled_InjectedDelegate IsMatchFrameRateEnabled_InjectedDelegateField;

		// Token: 0x04002046 RID: 8262
		private static readonly PlayableGraph.EnableMatchFrameRate_InjectedDelegate EnableMatchFrameRate_InjectedDelegateField;

		// Token: 0x04002047 RID: 8263
		private static readonly PlayableGraph.DisableMatchFrameRate_InjectedDelegate DisableMatchFrameRate_InjectedDelegateField;

		// Token: 0x04002048 RID: 8264
		private static readonly PlayableGraph.GetFrameRate_InjectedDelegate GetFrameRate_InjectedDelegateField;

		// Token: 0x04002049 RID: 8265
		private static readonly PlayableGraph.GetOutputInternal_InjectedDelegate GetOutputInternal_InjectedDelegateField;

		// Token: 0x0400204A RID: 8266
		private static readonly PlayableGraph.GetOutputCountByTypeInternal_InjectedDelegate GetOutputCountByTypeInternal_InjectedDelegateField;

		// Token: 0x0400204B RID: 8267
		private static readonly PlayableGraph.GetOutputByTypeInternal_InjectedDelegate GetOutputByTypeInternal_InjectedDelegateField;

		// Token: 0x0400204C RID: 8268
		private static readonly PlayableGraph.DisconnectInternal_InjectedDelegate DisconnectInternal_InjectedDelegateField;

		// Token: 0x0400204D RID: 8269
		private static readonly PlayableGraph.DestroyPlayableInternal_InjectedDelegate DestroyPlayableInternal_InjectedDelegateField;

		// Token: 0x0400204E RID: 8270
		private static readonly PlayableGraph.DestroySubgraphInternal_InjectedDelegate DestroySubgraphInternal_InjectedDelegateField;

		// Token: 0x02000943 RID: 2371
		private sealed class MethodInfoStoreGeneric_Connect_Public_Boolean_U_Int32_V_Int32_0<U, V>
		{
			// Token: 0x0400204F RID: 8271
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(PlayableGraph.NativeMethodInfoPtr_Connect_Public_Boolean_U_Int32_V_Int32_0, Il2CppClassPointerStore<PlayableGraph>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<U>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<V>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000944 RID: 2372
		// (Invoke) Token: 0x060032BB RID: 12987
		private delegate void Create_InjectedDelegate(IntPtr name, [Out] IntPtr ret);

		// Token: 0x02000945 RID: 2373
		// (Invoke) Token: 0x060032BD RID: 12989
		private delegate void Destroy_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000946 RID: 2374
		// (Invoke) Token: 0x060032BF RID: 12991
		private delegate bool IsPlaying_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000947 RID: 2375
		// (Invoke) Token: 0x060032C1 RID: 12993
		private delegate bool IsDone_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000948 RID: 2376
		// (Invoke) Token: 0x060032C3 RID: 12995
		private delegate void Play_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000949 RID: 2377
		// (Invoke) Token: 0x060032C5 RID: 12997
		private delegate void Stop_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200094A RID: 2378
		// (Invoke) Token: 0x060032C7 RID: 12999
		private delegate void Evaluate_InjectedDelegate(IntPtr _unity_self, float deltaTime);

		// Token: 0x0200094B RID: 2379
		// (Invoke) Token: 0x060032C9 RID: 13001
		private delegate DirectorUpdateMode GetTimeUpdateMode_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200094C RID: 2380
		// (Invoke) Token: 0x060032CB RID: 13003
		private delegate void SetTimeUpdateMode_InjectedDelegate(IntPtr _unity_self, DirectorUpdateMode value);

		// Token: 0x0200094D RID: 2381
		// (Invoke) Token: 0x060032CD RID: 13005
		private delegate IntPtr GetResolver_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x0200094E RID: 2382
		// (Invoke) Token: 0x060032CF RID: 13007
		private delegate void SetResolver_InjectedDelegate(IntPtr _unity_self, IntPtr value);

		// Token: 0x0200094F RID: 2383
		// (Invoke) Token: 0x060032D1 RID: 13009
		private delegate int GetRootPlayableCount_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000950 RID: 2384
		// (Invoke) Token: 0x060032D3 RID: 13011
		private delegate void SynchronizeEvaluation_InjectedDelegate(IntPtr _unity_self, IntPtr playable);

		// Token: 0x02000951 RID: 2385
		// (Invoke) Token: 0x060032D5 RID: 13013
		private delegate int GetOutputCount_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000952 RID: 2386
		// (Invoke) Token: 0x060032D7 RID: 13015
		private delegate void GetRootPlayableInternal_InjectedDelegate(IntPtr _unity_self, int index, [Out] IntPtr ret);

		// Token: 0x02000953 RID: 2387
		// (Invoke) Token: 0x060032D9 RID: 13017
		private delegate void DestroyOutputInternal_InjectedDelegate(IntPtr _unity_self, IntPtr handle);

		// Token: 0x02000954 RID: 2388
		// (Invoke) Token: 0x060032DB RID: 13019
		private delegate bool IsMatchFrameRateEnabled_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000955 RID: 2389
		// (Invoke) Token: 0x060032DD RID: 13021
		private delegate void EnableMatchFrameRate_InjectedDelegate(IntPtr _unity_self, IntPtr frameRate);

		// Token: 0x02000956 RID: 2390
		// (Invoke) Token: 0x060032DF RID: 13023
		private delegate void DisableMatchFrameRate_InjectedDelegate(IntPtr _unity_self);

		// Token: 0x02000957 RID: 2391
		// (Invoke) Token: 0x060032E1 RID: 13025
		private delegate void GetFrameRate_InjectedDelegate(IntPtr _unity_self, [Out] IntPtr ret);

		// Token: 0x02000958 RID: 2392
		// (Invoke) Token: 0x060032E3 RID: 13027
		private delegate bool GetOutputInternal_InjectedDelegate(IntPtr _unity_self, int index, [Out] IntPtr handle);

		// Token: 0x02000959 RID: 2393
		// (Invoke) Token: 0x060032E5 RID: 13029
		private delegate int GetOutputCountByTypeInternal_InjectedDelegate(IntPtr _unity_self, IntPtr outputType);

		// Token: 0x0200095A RID: 2394
		// (Invoke) Token: 0x060032E7 RID: 13031
		private delegate bool GetOutputByTypeInternal_InjectedDelegate(IntPtr _unity_self, IntPtr outputType, int index, [Out] IntPtr handle);

		// Token: 0x0200095B RID: 2395
		// (Invoke) Token: 0x060032E9 RID: 13033
		private delegate void DisconnectInternal_InjectedDelegate(IntPtr _unity_self, IntPtr playable, int inputPort);

		// Token: 0x0200095C RID: 2396
		// (Invoke) Token: 0x060032EB RID: 13035
		private delegate void DestroyPlayableInternal_InjectedDelegate(IntPtr _unity_self, IntPtr playable);

		// Token: 0x0200095D RID: 2397
		// (Invoke) Token: 0x060032ED RID: 13037
		private delegate void DestroySubgraphInternal_InjectedDelegate(IntPtr _unity_self, IntPtr playable);
	}
}
