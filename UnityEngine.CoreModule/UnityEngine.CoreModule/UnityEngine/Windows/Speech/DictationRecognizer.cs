using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020006E4 RID: 1764
	public sealed class DictationRecognizer : Object
	{
		// Token: 0x060024CC RID: 9420 RVA: 0x00074B78 File Offset: 0x00072D78
		[CallerCount(0)]
		public unsafe void DictationRecognizer_InvokeHypothesisGeneratedEvent(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeHypothesisGeneratedEvent_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x00074BD4 File Offset: 0x00072DD4
		[CallerCount(0)]
		public unsafe void DictationRecognizer_InvokeResultGeneratedEvent(string keyword, ConfidenceLevel minimumConfidence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimumConfidence;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeResultGeneratedEvent_Private_Void_String_ConfidenceLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x00074C40 File Offset: 0x00072E40
		[CallerCount(0)]
		public unsafe void DictationRecognizer_InvokeCompletedEvent(DictationCompletionCause cause)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cause;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeCompletedEvent_Private_Void_DictationCompletionCause_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x00074C94 File Offset: 0x00072E94
		[CallerCount(0)]
		public unsafe void DictationRecognizer_InvokeErrorEvent(string error, int hresult)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hresult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeErrorEvent_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x00074D00 File Offset: 0x00072F00
		// Note: this type is marked as 'beforefieldinit'.
		static DictationRecognizer()
		{
			Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Windows.Speech", "DictationRecognizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr);
			DictationRecognizer.NativeFieldInfoPtr_m_Recognizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "m_Recognizer");
			DictationRecognizer.NativeFieldInfoPtr_DictationHypothesis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationHypothesis");
			DictationRecognizer.NativeFieldInfoPtr_DictationResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationResult");
			DictationRecognizer.NativeFieldInfoPtr_DictationComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationComplete");
			DictationRecognizer.NativeFieldInfoPtr_DictationError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationError");
			DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeHypothesisGeneratedEvent_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, 100666030);
			DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeResultGeneratedEvent_Private_Void_String_ConfidenceLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, 100666031);
			DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeCompletedEvent_Private_Void_DictationCompletionCause_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, 100666032);
			DictationRecognizer.NativeMethodInfoPtr_DictationRecognizer_InvokeErrorEvent_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, 100666033);
			DictationRecognizer.CreateDelegateField = IL2CPP.ResolveICall<DictationRecognizer.CreateDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::Create");
			DictationRecognizer.StartDelegateField = IL2CPP.ResolveICall<DictationRecognizer.StartDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::Start");
			DictationRecognizer.StopDelegateField = IL2CPP.ResolveICall<DictationRecognizer.StopDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::Stop");
			DictationRecognizer.DestroyDelegateField = IL2CPP.ResolveICall<DictationRecognizer.DestroyDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::Destroy");
			DictationRecognizer.DestroyThreadedDelegateField = IL2CPP.ResolveICall<DictationRecognizer.DestroyThreadedDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::DestroyThreaded");
			DictationRecognizer.GetStatusDelegateField = IL2CPP.ResolveICall<DictationRecognizer.GetStatusDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::GetStatus");
			DictationRecognizer.GetAutoSilenceTimeoutSecondsDelegateField = IL2CPP.ResolveICall<DictationRecognizer.GetAutoSilenceTimeoutSecondsDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::GetAutoSilenceTimeoutSeconds");
			DictationRecognizer.SetAutoSilenceTimeoutSecondsDelegateField = IL2CPP.ResolveICall<DictationRecognizer.SetAutoSilenceTimeoutSecondsDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::SetAutoSilenceTimeoutSeconds");
			DictationRecognizer.GetInitialSilenceTimeoutSecondsDelegateField = IL2CPP.ResolveICall<DictationRecognizer.GetInitialSilenceTimeoutSecondsDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::GetInitialSilenceTimeoutSeconds");
			DictationRecognizer.SetInitialSilenceTimeoutSecondsDelegateField = IL2CPP.ResolveICall<DictationRecognizer.SetInitialSilenceTimeoutSecondsDelegate>("UnityEngine.Windows.Speech.DictationRecognizer::SetInitialSilenceTimeoutSeconds");
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x000039F2 File Offset: 0x00001BF2
		public DictationRecognizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060024D2 RID: 9426 RVA: 0x00074E7C File Offset: 0x0007307C
		// (set) Token: 0x060024D3 RID: 9427 RVA: 0x00074EA4 File Offset: 0x000730A4
		public unsafe IntPtr m_Recognizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_m_Recognizer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_m_Recognizer)) = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x00074EC8 File Offset: 0x000730C8
		// (set) Token: 0x060024D5 RID: 9429 RVA: 0x00074EFC File Offset: 0x000730FC
		public unsafe DictationRecognizer.DictationHypothesisDelegate DictationHypothesis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationHypothesis);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DictationRecognizer.DictationHypothesisDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationHypothesis), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x00074F24 File Offset: 0x00073124
		// (set) Token: 0x060024D7 RID: 9431 RVA: 0x00074F58 File Offset: 0x00073158
		public unsafe DictationRecognizer.DictationResultDelegate DictationResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DictationRecognizer.DictationResultDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060024D8 RID: 9432 RVA: 0x00074F80 File Offset: 0x00073180
		// (set) Token: 0x060024D9 RID: 9433 RVA: 0x00074FB4 File Offset: 0x000731B4
		public unsafe DictationRecognizer.DictationCompletedDelegate DictationComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationComplete);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DictationRecognizer.DictationCompletedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x00074FDC File Offset: 0x000731DC
		// (set) Token: 0x060024DB RID: 9435 RVA: 0x00075010 File Offset: 0x00073210
		public unsafe DictationRecognizer.DictationErrorHandler DictationError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DictationRecognizer.DictationErrorHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DictationRecognizer.NativeFieldInfoPtr_DictationError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x0000386C File Offset: 0x00001A6C
		public void add_DictationHypothesis(DictationRecognizer.DictationHypothesisDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024DD RID: 9437 RVA: 0x0000386C File Offset: 0x00001A6C
		public void remove_DictationHypothesis(DictationRecognizer.DictationHypothesisDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x0000386C File Offset: 0x00001A6C
		public void add_DictationResult(DictationRecognizer.DictationResultDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0000386C File Offset: 0x00001A6C
		public void remove_DictationResult(DictationRecognizer.DictationResultDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0000386C File Offset: 0x00001A6C
		public void add_DictationComplete(DictationRecognizer.DictationCompletedDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x0000386C File Offset: 0x00001A6C
		public void remove_DictationComplete(DictationRecognizer.DictationCompletedDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0000386C File Offset: 0x00001A6C
		public void add_DictationError(DictationRecognizer.DictationErrorHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x0000386C File Offset: 0x00001A6C
		public void remove_DictationError(DictationRecognizer.DictationErrorHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x00075038 File Offset: 0x00073238
		public SpeechSystemStatus Status
		{
			get
			{
				return (this.m_Recognizer != IntPtr.Zero) ? DictationRecognizer.GetStatus(this.m_Recognizer) : SpeechSystemStatus.Stopped;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x0007506C File Offset: 0x0007326C
		// (set) Token: 0x060024E6 RID: 9446 RVA: 0x000750A8 File Offset: 0x000732A8
		public float AutoSilenceTimeoutSeconds
		{
			get
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				float num;
				if (flag)
				{
					num = 0f;
				}
				else
				{
					num = DictationRecognizer.GetAutoSilenceTimeoutSeconds(this.m_Recognizer);
				}
				return num;
			}
			set
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				if (!flag)
				{
					DictationRecognizer.SetAutoSilenceTimeoutSeconds(this.m_Recognizer, value);
				}
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x000750DC File Offset: 0x000732DC
		// (set) Token: 0x060024E8 RID: 9448 RVA: 0x00075118 File Offset: 0x00073318
		public float InitialSilenceTimeoutSeconds
		{
			get
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				float num;
				if (flag)
				{
					num = 0f;
				}
				else
				{
					num = DictationRecognizer.GetInitialSilenceTimeoutSeconds(this.m_Recognizer);
				}
				return num;
			}
			set
			{
				bool flag = this.m_Recognizer == IntPtr.Zero;
				if (!flag)
				{
					DictationRecognizer.SetInitialSilenceTimeoutSeconds(this.m_Recognizer, value);
				}
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x0007514C File Offset: 0x0007334C
		public override void Finalize()
		{
			bool flag = this.m_Recognizer != IntPtr.Zero;
			if (flag)
			{
				DictationRecognizer.DestroyThreaded(this.m_Recognizer);
				this.m_Recognizer = IntPtr.Zero;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x0007519C File Offset: 0x0007339C
		public void Start()
		{
			bool flag = this.m_Recognizer == IntPtr.Zero;
			if (!flag)
			{
				DictationRecognizer.Start(this.m_Recognizer);
			}
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000751CC File Offset: 0x000733CC
		public void Stop()
		{
			bool flag = this.m_Recognizer == IntPtr.Zero;
			if (!flag)
			{
				DictationRecognizer.Stop(this.m_Recognizer);
			}
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000751FC File Offset: 0x000733FC
		public void Dispose()
		{
			bool flag = this.m_Recognizer != IntPtr.Zero;
			if (flag)
			{
				DictationRecognizer.Destroy(this.m_Recognizer);
				this.m_Recognizer = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0007523E File Offset: 0x0007343E
		public static IntPtr Create(Object self, ConfidenceLevel minimumConfidence, DictationTopicConstraint topicConstraint)
		{
			return DictationRecognizer.CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), minimumConfidence, topicConstraint);
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x0007525B File Offset: 0x0007345B
		public static void Start(IntPtr self)
		{
			DictationRecognizer.StartDelegateField(self);
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0007526B File Offset: 0x0007346B
		public static void Stop(IntPtr self)
		{
			DictationRecognizer.StopDelegateField(self);
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x0007527B File Offset: 0x0007347B
		public static void Destroy(IntPtr self)
		{
			DictationRecognizer.DestroyDelegateField(self);
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0007528B File Offset: 0x0007348B
		public static void DestroyThreaded(IntPtr self)
		{
			DictationRecognizer.DestroyThreadedDelegateField(self);
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x0007529B File Offset: 0x0007349B
		public static SpeechSystemStatus GetStatus(IntPtr self)
		{
			return DictationRecognizer.GetStatusDelegateField(self);
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000752AB File Offset: 0x000734AB
		public static float GetAutoSilenceTimeoutSeconds(IntPtr self)
		{
			return DictationRecognizer.GetAutoSilenceTimeoutSecondsDelegateField(self);
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000752BB File Offset: 0x000734BB
		public static void SetAutoSilenceTimeoutSeconds(IntPtr self, float value)
		{
			DictationRecognizer.SetAutoSilenceTimeoutSecondsDelegateField(self, value);
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000752CF File Offset: 0x000734CF
		public static float GetInitialSilenceTimeoutSeconds(IntPtr self)
		{
			return DictationRecognizer.GetInitialSilenceTimeoutSecondsDelegateField(self);
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000752DF File Offset: 0x000734DF
		public static void SetInitialSilenceTimeoutSeconds(IntPtr self, float value)
		{
			DictationRecognizer.SetInitialSilenceTimeoutSecondsDelegateField(self, value);
		}

		// Token: 0x0400166A RID: 5738
		private static readonly IntPtr NativeFieldInfoPtr_m_Recognizer;

		// Token: 0x0400166B RID: 5739
		private static readonly IntPtr NativeFieldInfoPtr_DictationHypothesis;

		// Token: 0x0400166C RID: 5740
		private static readonly IntPtr NativeFieldInfoPtr_DictationResult;

		// Token: 0x0400166D RID: 5741
		private static readonly IntPtr NativeFieldInfoPtr_DictationComplete;

		// Token: 0x0400166E RID: 5742
		private static readonly IntPtr NativeFieldInfoPtr_DictationError;

		// Token: 0x0400166F RID: 5743
		private static readonly IntPtr NativeMethodInfoPtr_DictationRecognizer_InvokeHypothesisGeneratedEvent_Private_Void_String_0;

		// Token: 0x04001670 RID: 5744
		private static readonly IntPtr NativeMethodInfoPtr_DictationRecognizer_InvokeResultGeneratedEvent_Private_Void_String_ConfidenceLevel_0;

		// Token: 0x04001671 RID: 5745
		private static readonly IntPtr NativeMethodInfoPtr_DictationRecognizer_InvokeCompletedEvent_Private_Void_DictationCompletionCause_0;

		// Token: 0x04001672 RID: 5746
		private static readonly IntPtr NativeMethodInfoPtr_DictationRecognizer_InvokeErrorEvent_Private_Void_String_Int32_0;

		// Token: 0x04001673 RID: 5747
		private static readonly DictationRecognizer.CreateDelegate CreateDelegateField;

		// Token: 0x04001674 RID: 5748
		private static readonly DictationRecognizer.StartDelegate StartDelegateField;

		// Token: 0x04001675 RID: 5749
		private static readonly DictationRecognizer.StopDelegate StopDelegateField;

		// Token: 0x04001676 RID: 5750
		private static readonly DictationRecognizer.DestroyDelegate DestroyDelegateField;

		// Token: 0x04001677 RID: 5751
		private static readonly DictationRecognizer.DestroyThreadedDelegate DestroyThreadedDelegateField;

		// Token: 0x04001678 RID: 5752
		private static readonly DictationRecognizer.GetStatusDelegate GetStatusDelegateField;

		// Token: 0x04001679 RID: 5753
		private static readonly DictationRecognizer.GetAutoSilenceTimeoutSecondsDelegate GetAutoSilenceTimeoutSecondsDelegateField;

		// Token: 0x0400167A RID: 5754
		private static readonly DictationRecognizer.SetAutoSilenceTimeoutSecondsDelegate SetAutoSilenceTimeoutSecondsDelegateField;

		// Token: 0x0400167B RID: 5755
		private static readonly DictationRecognizer.GetInitialSilenceTimeoutSecondsDelegate GetInitialSilenceTimeoutSecondsDelegateField;

		// Token: 0x0400167C RID: 5756
		private static readonly DictationRecognizer.SetInitialSilenceTimeoutSecondsDelegate SetInitialSilenceTimeoutSecondsDelegateField;

		// Token: 0x020006E5 RID: 1765
		public sealed class DictationHypothesisDelegate : MulticastDelegate
		{
			// Token: 0x060024F7 RID: 9463 RVA: 0x000752F4 File Offset: 0x000734F4
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DictationHypothesisDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictationRecognizer.DictationHypothesisDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationHypothesisDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060024F8 RID: 9464 RVA: 0x0007536C File Offset: 0x0007356C
			[CallerCount(0)]
			public unsafe void Invoke(string text)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationHypothesisDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060024F9 RID: 9465 RVA: 0x000753C5 File Offset: 0x000735C5
			// Note: this type is marked as 'beforefieldinit'.
			static DictationHypothesisDelegate()
			{
				Il2CppClassPointerStore<DictationRecognizer.DictationHypothesisDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationHypothesisDelegate");
				DictationRecognizer.DictationHypothesisDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationHypothesisDelegate>.NativeClassPtr, 100666034);
				DictationRecognizer.DictationHypothesisDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationHypothesisDelegate>.NativeClassPtr, 100666035);
			}

			// Token: 0x060024FA RID: 9466 RVA: 0x00004D24 File Offset: 0x00002F24
			public DictationHypothesisDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060024FB RID: 9467 RVA: 0x00075403 File Offset: 0x00073603
			public static implicit operator DictationRecognizer.DictationHypothesisDelegate(Action<string> A_0)
			{
				return DelegateSupport.ConvertDelegate<DictationRecognizer.DictationHypothesisDelegate>(A_0);
			}

			// Token: 0x060024FC RID: 9468 RVA: 0x0007540B File Offset: 0x0007360B
			public static DictationRecognizer.DictationHypothesisDelegate operator +(DictationRecognizer.DictationHypothesisDelegate A_0, DictationRecognizer.DictationHypothesisDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DictationRecognizer.DictationHypothesisDelegate>();
			}

			// Token: 0x060024FD RID: 9469 RVA: 0x00075419 File Offset: 0x00073619
			public static DictationRecognizer.DictationHypothesisDelegate operator -(DictationRecognizer.DictationHypothesisDelegate A_0, DictationRecognizer.DictationHypothesisDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DictationRecognizer.DictationHypothesisDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400167D RID: 5757
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400167E RID: 5758
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0;
		}

		// Token: 0x020006E6 RID: 1766
		public sealed class DictationResultDelegate : MulticastDelegate
		{
			// Token: 0x060024FE RID: 9470 RVA: 0x0007542C File Offset: 0x0007362C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560457, RefRangeEnd = 560460, XrefRangeStart = 560457, XrefRangeEnd = 560460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DictationResultDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictationRecognizer.DictationResultDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationResultDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060024FF RID: 9471 RVA: 0x000754A4 File Offset: 0x000736A4
			[CallerCount(0)]
			public unsafe void Invoke(string text, ConfidenceLevel confidence)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref confidence;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationResultDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_ConfidenceLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002500 RID: 9472 RVA: 0x00075510 File Offset: 0x00073710
			// Note: this type is marked as 'beforefieldinit'.
			static DictationResultDelegate()
			{
				Il2CppClassPointerStore<DictationRecognizer.DictationResultDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationResultDelegate");
				DictationRecognizer.DictationResultDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationResultDelegate>.NativeClassPtr, 100666036);
				DictationRecognizer.DictationResultDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_ConfidenceLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationResultDelegate>.NativeClassPtr, 100666037);
			}

			// Token: 0x06002501 RID: 9473 RVA: 0x00004D24 File Offset: 0x00002F24
			public DictationResultDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002502 RID: 9474 RVA: 0x0007554E File Offset: 0x0007374E
			public static implicit operator DictationRecognizer.DictationResultDelegate(Action<string, ConfidenceLevel> A_0)
			{
				return DelegateSupport.ConvertDelegate<DictationRecognizer.DictationResultDelegate>(A_0);
			}

			// Token: 0x06002503 RID: 9475 RVA: 0x00075556 File Offset: 0x00073756
			public static DictationRecognizer.DictationResultDelegate operator +(DictationRecognizer.DictationResultDelegate A_0, DictationRecognizer.DictationResultDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DictationRecognizer.DictationResultDelegate>();
			}

			// Token: 0x06002504 RID: 9476 RVA: 0x00075564 File Offset: 0x00073764
			public static DictationRecognizer.DictationResultDelegate operator -(DictationRecognizer.DictationResultDelegate A_0, DictationRecognizer.DictationResultDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DictationRecognizer.DictationResultDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400167F RID: 5759
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001680 RID: 5760
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_ConfidenceLevel_0;
		}

		// Token: 0x020006E7 RID: 1767
		public sealed class DictationCompletedDelegate : MulticastDelegate
		{
			// Token: 0x06002505 RID: 9477 RVA: 0x00075578 File Offset: 0x00073778
			[CallerCount(188)]
			[CachedScanResults(RefRangeStart = 343958, RefRangeEnd = 344146, XrefRangeStart = 343958, XrefRangeEnd = 344146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DictationCompletedDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictationRecognizer.DictationCompletedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationCompletedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002506 RID: 9478 RVA: 0x000755F0 File Offset: 0x000737F0
			[CallerCount(0)]
			public unsafe void Invoke(DictationCompletionCause cause)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref cause;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationCompletedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DictationCompletionCause_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002507 RID: 9479 RVA: 0x00075644 File Offset: 0x00073844
			// Note: this type is marked as 'beforefieldinit'.
			static DictationCompletedDelegate()
			{
				Il2CppClassPointerStore<DictationRecognizer.DictationCompletedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationCompletedDelegate");
				DictationRecognizer.DictationCompletedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationCompletedDelegate>.NativeClassPtr, 100666038);
				DictationRecognizer.DictationCompletedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DictationCompletionCause_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationCompletedDelegate>.NativeClassPtr, 100666039);
			}

			// Token: 0x06002508 RID: 9480 RVA: 0x00004D24 File Offset: 0x00002F24
			public DictationCompletedDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002509 RID: 9481 RVA: 0x00075682 File Offset: 0x00073882
			public static implicit operator DictationRecognizer.DictationCompletedDelegate(Action<DictationCompletionCause> A_0)
			{
				return DelegateSupport.ConvertDelegate<DictationRecognizer.DictationCompletedDelegate>(A_0);
			}

			// Token: 0x0600250A RID: 9482 RVA: 0x0007568A File Offset: 0x0007388A
			public static DictationRecognizer.DictationCompletedDelegate operator +(DictationRecognizer.DictationCompletedDelegate A_0, DictationRecognizer.DictationCompletedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DictationRecognizer.DictationCompletedDelegate>();
			}

			// Token: 0x0600250B RID: 9483 RVA: 0x00075698 File Offset: 0x00073898
			public static DictationRecognizer.DictationCompletedDelegate operator -(DictationRecognizer.DictationCompletedDelegate A_0, DictationRecognizer.DictationCompletedDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DictationRecognizer.DictationCompletedDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04001681 RID: 5761
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001682 RID: 5762
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_DictationCompletionCause_0;
		}

		// Token: 0x020006E8 RID: 1768
		public sealed class DictationErrorHandler : MulticastDelegate
		{
			// Token: 0x0600250C RID: 9484 RVA: 0x000756AC File Offset: 0x000738AC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560457, RefRangeEnd = 560460, XrefRangeStart = 560457, XrefRangeEnd = 560460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DictationErrorHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictationRecognizer.DictationErrorHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationErrorHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600250D RID: 9485 RVA: 0x00075724 File Offset: 0x00073924
			[CallerCount(0)]
			public unsafe void Invoke(string error, int hresult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hresult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictationRecognizer.DictationErrorHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600250E RID: 9486 RVA: 0x00075790 File Offset: 0x00073990
			// Note: this type is marked as 'beforefieldinit'.
			static DictationErrorHandler()
			{
				Il2CppClassPointerStore<DictationRecognizer.DictationErrorHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DictationRecognizer>.NativeClassPtr, "DictationErrorHandler");
				DictationRecognizer.DictationErrorHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationErrorHandler>.NativeClassPtr, 100666040);
				DictationRecognizer.DictationErrorHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictationRecognizer.DictationErrorHandler>.NativeClassPtr, 100666041);
			}

			// Token: 0x0600250F RID: 9487 RVA: 0x00004D24 File Offset: 0x00002F24
			public DictationErrorHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002510 RID: 9488 RVA: 0x000757CE File Offset: 0x000739CE
			public static implicit operator DictationRecognizer.DictationErrorHandler(Action<string, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<DictationRecognizer.DictationErrorHandler>(A_0);
			}

			// Token: 0x06002511 RID: 9489 RVA: 0x000757D6 File Offset: 0x000739D6
			public static DictationRecognizer.DictationErrorHandler operator +(DictationRecognizer.DictationErrorHandler A_0, DictationRecognizer.DictationErrorHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DictationRecognizer.DictationErrorHandler>();
			}

			// Token: 0x06002512 RID: 9490 RVA: 0x000757E4 File Offset: 0x000739E4
			public static DictationRecognizer.DictationErrorHandler operator -(DictationRecognizer.DictationErrorHandler A_0, DictationRecognizer.DictationErrorHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DictationRecognizer.DictationErrorHandler>();
				}
				return delegate2;
			}

			// Token: 0x04001683 RID: 5763
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001684 RID: 5764
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_Int32_0;
		}

		// Token: 0x020006E9 RID: 1769
		// (Invoke) Token: 0x06002514 RID: 9492
		private delegate IntPtr CreateDelegate(IntPtr self, ConfidenceLevel minimumConfidence, DictationTopicConstraint topicConstraint);

		// Token: 0x020006EA RID: 1770
		// (Invoke) Token: 0x06002516 RID: 9494
		private delegate void StartDelegate(IntPtr self);

		// Token: 0x020006EB RID: 1771
		// (Invoke) Token: 0x06002518 RID: 9496
		private delegate void StopDelegate(IntPtr self);

		// Token: 0x020006EC RID: 1772
		// (Invoke) Token: 0x0600251A RID: 9498
		private delegate void DestroyDelegate(IntPtr self);

		// Token: 0x020006ED RID: 1773
		// (Invoke) Token: 0x0600251C RID: 9500
		private delegate void DestroyThreadedDelegate(IntPtr self);

		// Token: 0x020006EE RID: 1774
		// (Invoke) Token: 0x0600251E RID: 9502
		private delegate SpeechSystemStatus GetStatusDelegate(IntPtr self);

		// Token: 0x020006EF RID: 1775
		// (Invoke) Token: 0x06002520 RID: 9504
		private delegate float GetAutoSilenceTimeoutSecondsDelegate(IntPtr self);

		// Token: 0x020006F0 RID: 1776
		// (Invoke) Token: 0x06002522 RID: 9506
		private delegate void SetAutoSilenceTimeoutSecondsDelegate(IntPtr self, float value);

		// Token: 0x020006F1 RID: 1777
		// (Invoke) Token: 0x06002524 RID: 9508
		private delegate float GetInitialSilenceTimeoutSecondsDelegate(IntPtr self);

		// Token: 0x020006F2 RID: 1778
		// (Invoke) Token: 0x06002526 RID: 9510
		private delegate void SetInitialSilenceTimeoutSecondsDelegate(IntPtr self, float value);
	}
}
