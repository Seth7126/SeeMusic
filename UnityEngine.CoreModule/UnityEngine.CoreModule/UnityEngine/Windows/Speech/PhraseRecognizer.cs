using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020006DB RID: 1755
	public class PhraseRecognizer : Object
	{
		// Token: 0x060024A1 RID: 9377 RVA: 0x000745AC File Offset: 0x000727AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837026, XrefRangeEnd = 837036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokePhraseRecognizedEvent(string text, ConfidenceLevel confidence, Il2CppReferenceArray<SemanticMeaning> semanticMeanings, long phraseStartFileTime, long phraseDurationTicks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref confidence;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(semanticMeanings);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref phraseStartFileTime;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref phraseDurationTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognizer.NativeMethodInfoPtr_InvokePhraseRecognizedEvent_Private_Void_String_ConfidenceLevel_Il2CppReferenceArray_1_SemanticMeaning_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x00074658 File Offset: 0x00072858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837036, XrefRangeEnd = 837053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<SemanticMeaning> MarshalSemanticMeaning(IntPtr keys, IntPtr values, IntPtr valueSizes, int valueCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keys;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref values;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueSizes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognizer.NativeMethodInfoPtr_MarshalSemanticMeaning_Private_Static_Il2CppReferenceArray_1_SemanticMeaning_IntPtr_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SemanticMeaning>>(intPtr3) : null;
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000746EC File Offset: 0x000728EC
		// Note: this type is marked as 'beforefieldinit'.
		static PhraseRecognizer()
		{
			Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Windows.Speech", "PhraseRecognizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr);
			PhraseRecognizer.NativeFieldInfoPtr_m_Recognizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr, "m_Recognizer");
			PhraseRecognizer.NativeFieldInfoPtr_OnPhraseRecognized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr, "OnPhraseRecognized");
			PhraseRecognizer.NativeMethodInfoPtr_InvokePhraseRecognizedEvent_Private_Void_String_ConfidenceLevel_Il2CppReferenceArray_1_SemanticMeaning_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr, 100666026);
			PhraseRecognizer.NativeMethodInfoPtr_MarshalSemanticMeaning_Private_Static_Il2CppReferenceArray_1_SemanticMeaning_IntPtr_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr, 100666027);
			PhraseRecognizer.CreateFromKeywordsDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.CreateFromKeywordsDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::CreateFromKeywords");
			PhraseRecognizer.CreateFromGrammarFileDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.CreateFromGrammarFileDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::CreateFromGrammarFile");
			PhraseRecognizer.Start_InternalDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.Start_InternalDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::Start_Internal");
			PhraseRecognizer.Stop_InternalDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.Stop_InternalDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::Stop_Internal");
			PhraseRecognizer.IsRunning_InternalDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.IsRunning_InternalDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::IsRunning_Internal");
			PhraseRecognizer.DestroyDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.DestroyDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::Destroy");
			PhraseRecognizer.DestroyThreadedDelegateField = IL2CPP.ResolveICall<PhraseRecognizer.DestroyThreadedDelegate>("UnityEngine.Windows.Speech.PhraseRecognizer::DestroyThreaded");
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PhraseRecognizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x000747D8 File Offset: 0x000729D8
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x00074800 File Offset: 0x00072A00
		public unsafe IntPtr m_Recognizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhraseRecognizer.NativeFieldInfoPtr_m_Recognizer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhraseRecognizer.NativeFieldInfoPtr_m_Recognizer)) = value;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x00074824 File Offset: 0x00072A24
		// (set) Token: 0x060024A8 RID: 9384 RVA: 0x00074858 File Offset: 0x00072A58
		public unsafe PhraseRecognizer.PhraseRecognizedDelegate OnPhraseRecognized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhraseRecognizer.NativeFieldInfoPtr_OnPhraseRecognized);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhraseRecognizer.PhraseRecognizedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhraseRecognizer.NativeFieldInfoPtr_OnPhraseRecognized), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x0000386C File Offset: 0x00001A6C
		public void add_OnPhraseRecognized(PhraseRecognizer.PhraseRecognizedDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x0000386C File Offset: 0x00001A6C
		public void remove_OnPhraseRecognized(PhraseRecognizer.PhraseRecognizedDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x00074880 File Offset: 0x00072A80
		public override void Finalize()
		{
			bool flag = this.m_Recognizer != IntPtr.Zero;
			if (flag)
			{
				PhraseRecognizer.DestroyThreaded(this.m_Recognizer);
				this.m_Recognizer = IntPtr.Zero;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000748D0 File Offset: 0x00072AD0
		public void Start()
		{
			bool flag = this.m_Recognizer == IntPtr.Zero;
			if (!flag)
			{
				PhraseRecognizer.Start_Internal(this.m_Recognizer);
			}
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x00074900 File Offset: 0x00072B00
		public void Stop()
		{
			bool flag = this.m_Recognizer == IntPtr.Zero;
			if (!flag)
			{
				PhraseRecognizer.Stop_Internal(this.m_Recognizer);
			}
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x00074930 File Offset: 0x00072B30
		public void Dispose()
		{
			bool flag = this.m_Recognizer != IntPtr.Zero;
			if (flag)
			{
				PhraseRecognizer.Destroy(this.m_Recognizer);
				this.m_Recognizer = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x00074974 File Offset: 0x00072B74
		public bool IsRunning
		{
			get
			{
				return this.m_Recognizer != IntPtr.Zero && PhraseRecognizer.IsRunning_Internal(this.m_Recognizer);
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000749A6 File Offset: 0x00072BA6
		public static IntPtr CreateFromKeywords(Object self, Il2CppStringArray keywords, ConfidenceLevel minimumConfidence)
		{
			return PhraseRecognizer.CreateFromKeywordsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.Il2CppObjectBaseToPtr(keywords), minimumConfidence);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000749C8 File Offset: 0x00072BC8
		public static IntPtr CreateFromGrammarFile(Object self, string grammarFilePath, ConfidenceLevel minimumConfidence)
		{
			return PhraseRecognizer.CreateFromGrammarFileDelegateField(IL2CPP.Il2CppObjectBaseToPtr(self), IL2CPP.ManagedStringToIl2Cpp(grammarFilePath), minimumConfidence);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000749EA File Offset: 0x00072BEA
		public static void Start_Internal(IntPtr recognizer)
		{
			PhraseRecognizer.Start_InternalDelegateField(recognizer);
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000749FA File Offset: 0x00072BFA
		public static void Stop_Internal(IntPtr recognizer)
		{
			PhraseRecognizer.Stop_InternalDelegateField(recognizer);
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x00074A0A File Offset: 0x00072C0A
		public static bool IsRunning_Internal(IntPtr recognizer)
		{
			return PhraseRecognizer.IsRunning_InternalDelegateField(recognizer);
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x00074A1A File Offset: 0x00072C1A
		public static void Destroy(IntPtr recognizer)
		{
			PhraseRecognizer.DestroyDelegateField(recognizer);
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x00074A2A File Offset: 0x00072C2A
		public static void DestroyThreaded(IntPtr recognizer)
		{
			PhraseRecognizer.DestroyThreadedDelegateField(recognizer);
		}

		// Token: 0x0400165D RID: 5725
		private static readonly IntPtr NativeFieldInfoPtr_m_Recognizer;

		// Token: 0x0400165E RID: 5726
		private static readonly IntPtr NativeFieldInfoPtr_OnPhraseRecognized;

		// Token: 0x0400165F RID: 5727
		private static readonly IntPtr NativeMethodInfoPtr_InvokePhraseRecognizedEvent_Private_Void_String_ConfidenceLevel_Il2CppReferenceArray_1_SemanticMeaning_Int64_Int64_0;

		// Token: 0x04001660 RID: 5728
		private static readonly IntPtr NativeMethodInfoPtr_MarshalSemanticMeaning_Private_Static_Il2CppReferenceArray_1_SemanticMeaning_IntPtr_IntPtr_IntPtr_Int32_0;

		// Token: 0x04001661 RID: 5729
		private static readonly PhraseRecognizer.CreateFromKeywordsDelegate CreateFromKeywordsDelegateField;

		// Token: 0x04001662 RID: 5730
		private static readonly PhraseRecognizer.CreateFromGrammarFileDelegate CreateFromGrammarFileDelegateField;

		// Token: 0x04001663 RID: 5731
		private static readonly PhraseRecognizer.Start_InternalDelegate Start_InternalDelegateField;

		// Token: 0x04001664 RID: 5732
		private static readonly PhraseRecognizer.Stop_InternalDelegate Stop_InternalDelegateField;

		// Token: 0x04001665 RID: 5733
		private static readonly PhraseRecognizer.IsRunning_InternalDelegate IsRunning_InternalDelegateField;

		// Token: 0x04001666 RID: 5734
		private static readonly PhraseRecognizer.DestroyDelegate DestroyDelegateField;

		// Token: 0x04001667 RID: 5735
		private static readonly PhraseRecognizer.DestroyThreadedDelegate DestroyThreadedDelegateField;

		// Token: 0x020006DC RID: 1756
		public sealed class PhraseRecognizedDelegate : MulticastDelegate
		{
			// Token: 0x060024B7 RID: 9399 RVA: 0x00074A3C File Offset: 0x00072C3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837020, XrefRangeEnd = 837026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PhraseRecognizedDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhraseRecognizer.PhraseRecognizedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognizer.PhraseRecognizedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060024B8 RID: 9400 RVA: 0x00074AB4 File Offset: 0x00072CB4
			[CallerCount(0)]
			public unsafe void Invoke(PhraseRecognizedEventArgs args)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognizer.PhraseRecognizedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhraseRecognizedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060024B9 RID: 9401 RVA: 0x00074B12 File Offset: 0x00072D12
			// Note: this type is marked as 'beforefieldinit'.
			static PhraseRecognizedDelegate()
			{
				Il2CppClassPointerStore<PhraseRecognizer.PhraseRecognizedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhraseRecognizer>.NativeClassPtr, "PhraseRecognizedDelegate");
				PhraseRecognizer.PhraseRecognizedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognizer.PhraseRecognizedDelegate>.NativeClassPtr, 100666028);
				PhraseRecognizer.PhraseRecognizedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhraseRecognizedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognizer.PhraseRecognizedDelegate>.NativeClassPtr, 100666029);
			}

			// Token: 0x060024BA RID: 9402 RVA: 0x00004D24 File Offset: 0x00002F24
			public PhraseRecognizedDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060024BB RID: 9403 RVA: 0x00074B50 File Offset: 0x00072D50
			public static implicit operator PhraseRecognizer.PhraseRecognizedDelegate(Action<PhraseRecognizedEventArgs> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhraseRecognizer.PhraseRecognizedDelegate>(A_0);
			}

			// Token: 0x060024BC RID: 9404 RVA: 0x00074B58 File Offset: 0x00072D58
			public static PhraseRecognizer.PhraseRecognizedDelegate operator +(PhraseRecognizer.PhraseRecognizedDelegate A_0, PhraseRecognizer.PhraseRecognizedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhraseRecognizer.PhraseRecognizedDelegate>();
			}

			// Token: 0x060024BD RID: 9405 RVA: 0x00074B66 File Offset: 0x00072D66
			public static PhraseRecognizer.PhraseRecognizedDelegate operator -(PhraseRecognizer.PhraseRecognizedDelegate A_0, PhraseRecognizer.PhraseRecognizedDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhraseRecognizer.PhraseRecognizedDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04001668 RID: 5736
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001669 RID: 5737
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhraseRecognizedEventArgs_0;
		}

		// Token: 0x020006DD RID: 1757
		// (Invoke) Token: 0x060024BF RID: 9407
		private delegate IntPtr CreateFromKeywordsDelegate(IntPtr self, IntPtr keywords, ConfidenceLevel minimumConfidence);

		// Token: 0x020006DE RID: 1758
		// (Invoke) Token: 0x060024C1 RID: 9409
		private delegate IntPtr CreateFromGrammarFileDelegate(IntPtr self, IntPtr grammarFilePath, ConfidenceLevel minimumConfidence);

		// Token: 0x020006DF RID: 1759
		// (Invoke) Token: 0x060024C3 RID: 9411
		private delegate void Start_InternalDelegate(IntPtr recognizer);

		// Token: 0x020006E0 RID: 1760
		// (Invoke) Token: 0x060024C5 RID: 9413
		private delegate void Stop_InternalDelegate(IntPtr recognizer);

		// Token: 0x020006E1 RID: 1761
		// (Invoke) Token: 0x060024C7 RID: 9415
		private delegate bool IsRunning_InternalDelegate(IntPtr recognizer);

		// Token: 0x020006E2 RID: 1762
		// (Invoke) Token: 0x060024C9 RID: 9417
		private delegate void DestroyDelegate(IntPtr recognizer);

		// Token: 0x020006E3 RID: 1763
		// (Invoke) Token: 0x060024CB RID: 9419
		private delegate void DestroyThreadedDelegate(IntPtr recognizer);
	}
}
