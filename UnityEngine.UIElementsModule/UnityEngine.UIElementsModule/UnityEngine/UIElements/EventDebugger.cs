using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000239 RID: 569
	public class EventDebugger : Object
	{
		// Token: 0x06001C99 RID: 7321 RVA: 0x00087B68 File Offset: 0x00085D68
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogPropagationPaths(EventBase evt, PropagationPaths paths)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(paths);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDebugger.NativeMethodInfoPtr_LogPropagationPaths_Public_Static_Void_EventBase_PropagationPaths_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x00087BCA File Offset: 0x00085DCA
		// Note: this type is marked as 'beforefieldinit'.
		static EventDebugger()
		{
			Il2CppClassPointerStore<EventDebugger>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventDebugger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDebugger>.NativeClassPtr);
			EventDebugger.NativeMethodInfoPtr_LogPropagationPaths_Public_Static_Void_EventBase_PropagationPaths_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDebugger>.NativeClassPtr, 100666650);
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventDebugger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x00003789 File Offset: 0x00001989
		public IPanel panel
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001C9F RID: 7327 RVA: 0x00003789 File Offset: 0x00001989
		public bool isReplaying
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x00003789 File Offset: 0x00001989
		public float playbackSpeed
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x00003789 File Offset: 0x00001989
		public bool isPlaybackPaused
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06001CA4 RID: 7332 RVA: 0x00003789 File Offset: 0x00001989
		public void UpdateModificationCount()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x00087C03 File Offset: 0x00085E03
		public void BeginProcessEvent(EventBase evt, IEventHandler mouseCapture)
		{
			this.AddBeginProcessEvent(evt, mouseCapture);
			this.UpdateModificationCount();
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x00087C16 File Offset: 0x00085E16
		public void EndProcessEvent(EventBase evt, long duration, IEventHandler mouseCapture)
		{
			this.AddEndProcessEvent(evt, duration, mouseCapture);
			this.UpdateModificationCount();
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x00087C2C File Offset: 0x00085E2C
		public void LogCall(int cbHashCode, string cbName, EventBase evt, bool propagationHasStopped, bool immediatePropagationHasStopped, bool defaultHasBeenPrevented, long duration, IEventHandler mouseCapture)
		{
			this.AddCallObject(cbHashCode, cbName, evt, propagationHasStopped, immediatePropagationHasStopped, defaultHasBeenPrevented, duration, mouseCapture);
			this.UpdateModificationCount();
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00087C55 File Offset: 0x00085E55
		public void LogIMGUICall(EventBase evt, long duration, IEventHandler mouseCapture)
		{
			this.AddIMGUICall(evt, duration, mouseCapture);
			this.UpdateModificationCount();
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x00087C69 File Offset: 0x00085E69
		public void LogExecuteDefaultAction(EventBase evt, PropagationPhase phase, long duration, IEventHandler mouseCapture)
		{
			this.AddExecuteDefaultAction(evt, phase, duration, mouseCapture);
			this.UpdateModificationCount();
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x00087C80 File Offset: 0x00085E80
		public void LogPropagationPathsInternal(EventBase evt, PropagationPaths paths)
		{
			PropagationPaths propagationPaths = ((paths == null) ? new PropagationPaths() : new PropagationPaths(paths));
			this.AddPropagationPaths(evt, propagationPaths);
			this.UpdateModificationCount();
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x00003789 File Offset: 0x00001989
		public List<EventDebuggerCallTrace> GetCalls(IPanel panel, [Optional] EventDebuggerEventRecord evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x00003789 File Offset: 0x00001989
		public List<EventDebuggerDefaultActionTrace> GetDefaultActions(IPanel panel, [Optional] EventDebuggerEventRecord evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x00003789 File Offset: 0x00001989
		public List<EventDebuggerPathTrace> GetPropagationPaths(IPanel panel, [Optional] EventDebuggerEventRecord evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x00003789 File Offset: 0x00001989
		public List<EventDebuggerTrace> GetBeginEndProcessedEvents(IPanel panel, [Optional] EventDebuggerEventRecord evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x00003789 File Offset: 0x00001989
		public long GetModificationCount(IPanel panel)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x00003789 File Offset: 0x00001989
		public void ClearLogs()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x00003789 File Offset: 0x00001989
		public void SaveReplaySessionFromSelection(string path, List<EventDebuggerEventRecord> eventList)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x00003789 File Offset: 0x00001989
		public EventDebuggerRecordList LoadReplaySession(string path)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x00087CAF File Offset: 0x00085EAF
		public void StopPlayback()
		{
			this.isReplaying = false;
			this.isPlaybackPaused = false;
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x00003789 File Offset: 0x00001989
		public Dictionary<string, EventDebugger.HistogramRecord> ComputeHistogram(List<EventDebuggerEventRecord> eventBases)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x00003789 File Offset: 0x00001989
		public Dictionary<long, int> eventTypeProcessedCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06001CB7 RID: 7351 RVA: 0x00003789 File Offset: 0x00001989
		public bool suspended
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x00003789 File Offset: 0x00001989
		public void AddCallObject(int cbHashCode, string cbName, EventBase evt, bool propagationHasStopped, bool immediatePropagationHasStopped, bool defaultHasBeenPrevented, long duration, IEventHandler mouseCapture)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00003789 File Offset: 0x00001989
		public void AddExecuteDefaultAction(EventBase evt, PropagationPhase phase, long duration, IEventHandler mouseCapture)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00003789 File Offset: 0x00001989
		public void AddPropagationPaths(EventBase evt, PropagationPaths paths)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x00003789 File Offset: 0x00001989
		public void AddIMGUICall(EventBase evt, long duration, IEventHandler mouseCapture)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x00003789 File Offset: 0x00001989
		public void AddBeginProcessEvent(EventBase evt, IEventHandler mouseCapture)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x00003789 File Offset: 0x00001989
		public void AddEndProcessEvent(EventBase evt, long duration, IEventHandler mouseCapture)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001CBE RID: 7358 RVA: 0x00087CC4 File Offset: 0x00085EC4
		public static string GetObjectDisplayName(Object obj, [Optional] bool withHashCode)
		{
			bool flag = obj == null;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				Type type = obj.GetType();
				string text2 = EventDebugger.GetTypeDisplayName(type);
				bool flag2 = obj.TryCast<VisualElement>() != null;
				if (flag2)
				{
					VisualElement visualElement = obj.TryCast<VisualElement>();
					bool flag3 = !string.IsNullOrEmpty(visualElement.name);
					if (flag3)
					{
						text2 = text2 + "#" + visualElement.name;
					}
				}
				if (withHashCode)
				{
					text2 = text2 + " (" + obj.GetHashCode().ToString("x8") + ")";
				}
				text = text2;
			}
			return text;
		}

		// Token: 0x06001CBF RID: 7359 RVA: 0x00087D6C File Offset: 0x00085F6C
		public static string GetTypeDisplayName(Type type)
		{
			return type.IsGenericType ? (type.Name.TrimEnd(new char[] { '`', '1' }) + "<" + type.GetGenericArguments()[0].Name + ">") : type.Name;
		}

		// Token: 0x040013AF RID: 5039
		private static readonly IntPtr NativeMethodInfoPtr_LogPropagationPaths_Public_Static_Void_EventBase_PropagationPaths_0;

		// Token: 0x0200023A RID: 570
		public struct HistogramRecord
		{
		}

		// Token: 0x0200023B RID: 571
		public sealed class <ReplayEvents>d__32
		{
		}

		// Token: 0x0200023C RID: 572
		public sealed class <>c__DisplayClass34_0
		{
			// Token: 0x0200023D RID: 573
			public sealed class <<DoReplayEvents>g__AwaitForNextEvent|1>d
			{
			}
		}

		// Token: 0x0200023E RID: 574
		[Serializable]
		public sealed class <>c
		{
		}

		// Token: 0x0200023F RID: 575
		public sealed class <DoReplayEvents>d__34
		{
		}
	}
}
