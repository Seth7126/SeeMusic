using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Audio
{
	// Token: 0x020000AA RID: 170
	[StructLayout(2)]
	public struct AudioPlayableOutput
	{
		// Token: 0x060002AB RID: 683 RVA: 0x00007E5C File Offset: 0x0000605C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172047, XrefRangeEnd = 1172056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioPlayableOutput(PlayableOutputHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioPlayableOutput.NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00007EA4 File Offset: 0x000060A4
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableOutputHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00007EE8 File Offset: 0x000060E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172069, RefRangeEnd = 1172070, XrefRangeStart = 1172056, XrefRangeEnd = 1172069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator AudioPlayableOutput(PlayableOutput output)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref output;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioPlayableOutput.NativeMethodInfoPtr_op_Explicit_Public_Static_AudioPlayableOutput_PlayableOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00007F3C File Offset: 0x0000613C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172072, RefRangeEnd = 1172073, XrefRangeStart = 1172070, XrefRangeEnd = 1172072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEvaluateOnSeek(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioPlayableOutput.NativeMethodInfoPtr_SetEvaluateOnSeek_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00007F84 File Offset: 0x00006184
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172072, RefRangeEnd = 1172073, XrefRangeStart = 1172072, XrefRangeEnd = 1172073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InternalSetEvaluateOnSeek(ref PlayableOutputHandle output, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &output;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioPlayableOutput.NativeMethodInfoPtr_InternalSetEvaluateOnSeek_Private_Static_Void_byref_PlayableOutputHandle_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00007FE0 File Offset: 0x000061E0
		// Note: this type is marked as 'beforefieldinit'.
		static AudioPlayableOutput()
		{
			Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Audio", "AudioPlayableOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr);
			AudioPlayableOutput.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, "m_Handle");
			AudioPlayableOutput.NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, 100663428);
			AudioPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, 100663429);
			AudioPlayableOutput.NativeMethodInfoPtr_op_Explicit_Public_Static_AudioPlayableOutput_PlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, 100663430);
			AudioPlayableOutput.NativeMethodInfoPtr_SetEvaluateOnSeek_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, 100663431);
			AudioPlayableOutput.NativeMethodInfoPtr_InternalSetEvaluateOnSeek_Private_Static_Void_byref_PlayableOutputHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, 100663432);
			AudioPlayableOutput.InternalGetTargetDelegateField = IL2CPP.ResolveICall<AudioPlayableOutput.InternalGetTargetDelegate>("UnityEngine.Audio.AudioPlayableOutput::InternalGetTarget");
			AudioPlayableOutput.InternalSetTargetDelegateField = IL2CPP.ResolveICall<AudioPlayableOutput.InternalSetTargetDelegate>("UnityEngine.Audio.AudioPlayableOutput::InternalSetTarget");
			AudioPlayableOutput.InternalGetEvaluateOnSeekDelegateField = IL2CPP.ResolveICall<AudioPlayableOutput.InternalGetEvaluateOnSeekDelegate>("UnityEngine.Audio.AudioPlayableOutput::InternalGetEvaluateOnSeek");
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000080B5 File Offset: 0x000062B5
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AudioPlayableOutput>.NativeClassPtr, ref this));
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000080C8 File Offset: 0x000062C8
		public static AudioPlayableOutput Create(PlayableGraph graph, string name, AudioSource target)
		{
			PlayableOutputHandle playableOutputHandle;
			bool flag = !AudioPlayableGraphExtensions.InternalCreateAudioOutput(ref graph, name, out playableOutputHandle);
			AudioPlayableOutput audioPlayableOutput;
			if (flag)
			{
				audioPlayableOutput = AudioPlayableOutput.Null;
			}
			else
			{
				AudioPlayableOutput audioPlayableOutput2 = new AudioPlayableOutput(playableOutputHandle);
				audioPlayableOutput2.SetTarget(target);
				audioPlayableOutput = audioPlayableOutput2;
			}
			return audioPlayableOutput;
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00008108 File Offset: 0x00006308
		public static AudioPlayableOutput Null
		{
			get
			{
				return new AudioPlayableOutput(PlayableOutputHandle.Null);
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00008124 File Offset: 0x00006324
		public static implicit operator PlayableOutput(AudioPlayableOutput output)
		{
			return new PlayableOutput(output.GetHandle());
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00008144 File Offset: 0x00006344
		public AudioSource GetTarget()
		{
			return AudioPlayableOutput.InternalGetTarget(ref this.m_Handle);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00008161 File Offset: 0x00006361
		public void SetTarget(AudioSource value)
		{
			AudioPlayableOutput.InternalSetTarget(ref this.m_Handle, value);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00008174 File Offset: 0x00006374
		public bool GetEvaluateOnSeek()
		{
			return AudioPlayableOutput.InternalGetEvaluateOnSeek(ref this.m_Handle);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00008194 File Offset: 0x00006394
		public static AudioSource InternalGetTarget(ref PlayableOutputHandle output)
		{
			IntPtr intPtr = AudioPlayableOutput.InternalGetTargetDelegateField(ref output);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000081C7 File Offset: 0x000063C7
		public static void InternalSetTarget(ref PlayableOutputHandle output, AudioSource target)
		{
			AudioPlayableOutput.InternalSetTargetDelegateField(ref output, IL2CPP.Il2CppObjectBaseToPtr(target));
		}

		// Token: 0x060002BA RID: 698 RVA: 0x000081E0 File Offset: 0x000063E0
		public static bool InternalGetEvaluateOnSeek(ref PlayableOutputHandle output)
		{
			return AudioPlayableOutput.InternalGetEvaluateOnSeekDelegateField(ref output);
		}

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_AudioPlayableOutput_PlayableOutput_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_SetEvaluateOnSeek_Public_Void_Boolean_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetEvaluateOnSeek_Private_Static_Void_byref_PlayableOutputHandle_Boolean_0;

		// Token: 0x04000161 RID: 353
		[FieldOffset(0)]
		public PlayableOutputHandle m_Handle;

		// Token: 0x04000162 RID: 354
		private static readonly AudioPlayableOutput.InternalGetTargetDelegate InternalGetTargetDelegateField;

		// Token: 0x04000163 RID: 355
		private static readonly AudioPlayableOutput.InternalSetTargetDelegate InternalSetTargetDelegateField;

		// Token: 0x04000164 RID: 356
		private static readonly AudioPlayableOutput.InternalGetEvaluateOnSeekDelegate InternalGetEvaluateOnSeekDelegateField;

		// Token: 0x020000AB RID: 171
		// (Invoke) Token: 0x060002BC RID: 700
		private delegate IntPtr InternalGetTargetDelegate(IntPtr output);

		// Token: 0x020000AC RID: 172
		// (Invoke) Token: 0x060002BE RID: 702
		private delegate void InternalSetTargetDelegate(IntPtr output, IntPtr target);

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x060002C0 RID: 704
		private delegate bool InternalGetEvaluateOnSeekDelegate(IntPtr output);
	}
}
