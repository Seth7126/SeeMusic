using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020006D4 RID: 1748
	public static class PhraseRecognitionSystem : Object
	{
		// Token: 0x0600247B RID: 9339 RVA: 0x00074148 File Offset: 0x00072348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837016, XrefRangeEnd = 837018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PhraseRecognitionSystem_InvokeErrorEvent(SpeechError errorCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognitionSystem.NativeMethodInfoPtr_PhraseRecognitionSystem_InvokeErrorEvent_Private_Static_Void_SpeechError_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x00074190 File Offset: 0x00072390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837018, XrefRangeEnd = 837020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PhraseRecognitionSystem_InvokeStatusChangedEvent(SpeechSystemStatus status)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognitionSystem.NativeMethodInfoPtr_PhraseRecognitionSystem_InvokeStatusChangedEvent_Private_Static_Void_SpeechSystemStatus_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x000741D8 File Offset: 0x000723D8
		// Note: this type is marked as 'beforefieldinit'.
		static PhraseRecognitionSystem()
		{
			Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Windows.Speech", "PhraseRecognitionSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr);
			PhraseRecognitionSystem.NativeFieldInfoPtr_OnError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr, "OnError");
			PhraseRecognitionSystem.NativeFieldInfoPtr_OnStatusChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr, "OnStatusChanged");
			PhraseRecognitionSystem.NativeMethodInfoPtr_PhraseRecognitionSystem_InvokeErrorEvent_Private_Static_Void_SpeechError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr, 100666020);
			PhraseRecognitionSystem.NativeMethodInfoPtr_PhraseRecognitionSystem_InvokeStatusChangedEvent_Private_Static_Void_SpeechSystemStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr, 100666021);
			PhraseRecognitionSystem.get_isSupportedDelegateField = IL2CPP.ResolveICall<PhraseRecognitionSystem.get_isSupportedDelegate>("UnityEngine.Windows.Speech.PhraseRecognitionSystem::get_isSupported");
			PhraseRecognitionSystem.get_StatusDelegateField = IL2CPP.ResolveICall<PhraseRecognitionSystem.get_StatusDelegate>("UnityEngine.Windows.Speech.PhraseRecognitionSystem::get_Status");
			PhraseRecognitionSystem.RestartDelegateField = IL2CPP.ResolveICall<PhraseRecognitionSystem.RestartDelegate>("UnityEngine.Windows.Speech.PhraseRecognitionSystem::Restart");
			PhraseRecognitionSystem.ShutdownDelegateField = IL2CPP.ResolveICall<PhraseRecognitionSystem.ShutdownDelegate>("UnityEngine.Windows.Speech.PhraseRecognitionSystem::Shutdown");
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PhraseRecognitionSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x00074294 File Offset: 0x00072494
		// (set) Token: 0x06002480 RID: 9344 RVA: 0x000742BF File Offset: 0x000724BF
		public unsafe static PhraseRecognitionSystem.ErrorDelegate OnError
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PhraseRecognitionSystem.NativeFieldInfoPtr_OnError, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhraseRecognitionSystem.ErrorDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PhraseRecognitionSystem.NativeFieldInfoPtr_OnError, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x000742D4 File Offset: 0x000724D4
		// (set) Token: 0x06002482 RID: 9346 RVA: 0x000742FF File Offset: 0x000724FF
		public unsafe static PhraseRecognitionSystem.StatusDelegate OnStatusChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PhraseRecognitionSystem.NativeFieldInfoPtr_OnStatusChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhraseRecognitionSystem.StatusDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PhraseRecognitionSystem.NativeFieldInfoPtr_OnStatusChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_OnError(PhraseRecognitionSystem.ErrorDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_OnError(PhraseRecognitionSystem.ErrorDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void add_OnStatusChanged(PhraseRecognitionSystem.StatusDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void remove_OnStatusChanged(PhraseRecognitionSystem.StatusDelegate value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x00074314 File Offset: 0x00072514
		public static bool isSupported
		{
			get
			{
				return PhraseRecognitionSystem.get_isSupportedDelegateField();
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x00074320 File Offset: 0x00072520
		public static SpeechSystemStatus Status
		{
			get
			{
				return PhraseRecognitionSystem.get_StatusDelegateField();
			}
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x0007432C File Offset: 0x0007252C
		public static void Restart()
		{
			PhraseRecognitionSystem.RestartDelegateField();
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x00074338 File Offset: 0x00072538
		public static void Shutdown()
		{
			PhraseRecognitionSystem.ShutdownDelegateField();
		}

		// Token: 0x04001651 RID: 5713
		private static readonly IntPtr NativeFieldInfoPtr_OnError;

		// Token: 0x04001652 RID: 5714
		private static readonly IntPtr NativeFieldInfoPtr_OnStatusChanged;

		// Token: 0x04001653 RID: 5715
		private static readonly IntPtr NativeMethodInfoPtr_PhraseRecognitionSystem_InvokeErrorEvent_Private_Static_Void_SpeechError_0;

		// Token: 0x04001654 RID: 5716
		private static readonly IntPtr NativeMethodInfoPtr_PhraseRecognitionSystem_InvokeStatusChangedEvent_Private_Static_Void_SpeechSystemStatus_0;

		// Token: 0x04001655 RID: 5717
		private static readonly PhraseRecognitionSystem.get_isSupportedDelegate get_isSupportedDelegateField;

		// Token: 0x04001656 RID: 5718
		private static readonly PhraseRecognitionSystem.get_StatusDelegate get_StatusDelegateField;

		// Token: 0x04001657 RID: 5719
		private static readonly PhraseRecognitionSystem.RestartDelegate RestartDelegateField;

		// Token: 0x04001658 RID: 5720
		private static readonly PhraseRecognitionSystem.ShutdownDelegate ShutdownDelegateField;

		// Token: 0x020006D5 RID: 1749
		public sealed class ErrorDelegate : MulticastDelegate
		{
			// Token: 0x0600248B RID: 9355 RVA: 0x00074344 File Offset: 0x00072544
			[CallerCount(188)]
			[CachedScanResults(RefRangeStart = 343958, RefRangeEnd = 344146, XrefRangeStart = 343958, XrefRangeEnd = 344146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ErrorDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhraseRecognitionSystem.ErrorDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognitionSystem.ErrorDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600248C RID: 9356 RVA: 0x000743BC File Offset: 0x000725BC
			[CallerCount(0)]
			public unsafe void Invoke(SpeechError errorCode)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref errorCode;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognitionSystem.ErrorDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SpeechError_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600248D RID: 9357 RVA: 0x00074410 File Offset: 0x00072610
			// Note: this type is marked as 'beforefieldinit'.
			static ErrorDelegate()
			{
				Il2CppClassPointerStore<PhraseRecognitionSystem.ErrorDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr, "ErrorDelegate");
				PhraseRecognitionSystem.ErrorDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognitionSystem.ErrorDelegate>.NativeClassPtr, 100666022);
				PhraseRecognitionSystem.ErrorDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SpeechError_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognitionSystem.ErrorDelegate>.NativeClassPtr, 100666023);
			}

			// Token: 0x0600248E RID: 9358 RVA: 0x00004D24 File Offset: 0x00002F24
			public ErrorDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600248F RID: 9359 RVA: 0x0007444E File Offset: 0x0007264E
			public static implicit operator PhraseRecognitionSystem.ErrorDelegate(Action<SpeechError> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhraseRecognitionSystem.ErrorDelegate>(A_0);
			}

			// Token: 0x06002490 RID: 9360 RVA: 0x00074456 File Offset: 0x00072656
			public static PhraseRecognitionSystem.ErrorDelegate operator +(PhraseRecognitionSystem.ErrorDelegate A_0, PhraseRecognitionSystem.ErrorDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhraseRecognitionSystem.ErrorDelegate>();
			}

			// Token: 0x06002491 RID: 9361 RVA: 0x00074464 File Offset: 0x00072664
			public static PhraseRecognitionSystem.ErrorDelegate operator -(PhraseRecognitionSystem.ErrorDelegate A_0, PhraseRecognitionSystem.ErrorDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhraseRecognitionSystem.ErrorDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04001659 RID: 5721
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400165A RID: 5722
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SpeechError_0;
		}

		// Token: 0x020006D6 RID: 1750
		public sealed class StatusDelegate : MulticastDelegate
		{
			// Token: 0x06002492 RID: 9362 RVA: 0x00074478 File Offset: 0x00072678
			[CallerCount(188)]
			[CachedScanResults(RefRangeStart = 343958, RefRangeEnd = 344146, XrefRangeStart = 343958, XrefRangeEnd = 344146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StatusDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhraseRecognitionSystem.StatusDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognitionSystem.StatusDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002493 RID: 9363 RVA: 0x000744F0 File Offset: 0x000726F0
			[CallerCount(0)]
			public unsafe void Invoke(SpeechSystemStatus status)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref status;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhraseRecognitionSystem.StatusDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SpeechSystemStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002494 RID: 9364 RVA: 0x00074544 File Offset: 0x00072744
			// Note: this type is marked as 'beforefieldinit'.
			static StatusDelegate()
			{
				Il2CppClassPointerStore<PhraseRecognitionSystem.StatusDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhraseRecognitionSystem>.NativeClassPtr, "StatusDelegate");
				PhraseRecognitionSystem.StatusDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognitionSystem.StatusDelegate>.NativeClassPtr, 100666024);
				PhraseRecognitionSystem.StatusDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SpeechSystemStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhraseRecognitionSystem.StatusDelegate>.NativeClassPtr, 100666025);
			}

			// Token: 0x06002495 RID: 9365 RVA: 0x00004D24 File Offset: 0x00002F24
			public StatusDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002496 RID: 9366 RVA: 0x00074582 File Offset: 0x00072782
			public static implicit operator PhraseRecognitionSystem.StatusDelegate(Action<SpeechSystemStatus> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhraseRecognitionSystem.StatusDelegate>(A_0);
			}

			// Token: 0x06002497 RID: 9367 RVA: 0x0007458A File Offset: 0x0007278A
			public static PhraseRecognitionSystem.StatusDelegate operator +(PhraseRecognitionSystem.StatusDelegate A_0, PhraseRecognitionSystem.StatusDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhraseRecognitionSystem.StatusDelegate>();
			}

			// Token: 0x06002498 RID: 9368 RVA: 0x00074598 File Offset: 0x00072798
			public static PhraseRecognitionSystem.StatusDelegate operator -(PhraseRecognitionSystem.StatusDelegate A_0, PhraseRecognitionSystem.StatusDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhraseRecognitionSystem.StatusDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400165B RID: 5723
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400165C RID: 5724
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_SpeechSystemStatus_0;
		}

		// Token: 0x020006D7 RID: 1751
		// (Invoke) Token: 0x0600249A RID: 9370
		private delegate bool get_isSupportedDelegate();

		// Token: 0x020006D8 RID: 1752
		// (Invoke) Token: 0x0600249C RID: 9372
		private delegate SpeechSystemStatus get_StatusDelegate();

		// Token: 0x020006D9 RID: 1753
		// (Invoke) Token: 0x0600249E RID: 9374
		private delegate void RestartDelegate();

		// Token: 0x020006DA RID: 1754
		// (Invoke) Token: 0x060024A0 RID: 9376
		private delegate void ShutdownDelegate();
	}
}
