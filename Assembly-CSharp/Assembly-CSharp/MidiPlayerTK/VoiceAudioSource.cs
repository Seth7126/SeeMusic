using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x02000128 RID: 296
	public class VoiceAudioSource : MonoBehaviour
	{
		// Token: 0x06003931 RID: 14641 RVA: 0x00133EF8 File Offset: 0x001320F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143012, XrefRangeEnd = 143022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x00133F3C File Offset: 0x0013213C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x00133F80 File Offset: 0x00132180
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143032, RefRangeEnd = 143033, XrefRangeStart = 143022, XrefRangeEnd = 143032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RunUnityThread()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_RunUnityThread_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x00133FC4 File Offset: 0x001321C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143033, XrefRangeEnd = 143038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> ThreadPlayNote()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_ThreadPlayNote_Protected_IEnumerator_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06003935 RID: 14645 RVA: 0x0013401C File Offset: 0x0013221C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143134, RefRangeEnd = 143135, XrefRangeStart = 143038, XrefRangeEnd = 143134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_audiosource_write(long ticks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_fluid_voice_audiosource_write_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x00134070 File Offset: 0x00132270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 143178, RefRangeEnd = 143179, XrefRangeStart = 143135, XrefRangeEnd = 143178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_weakvoice_write(long ticks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_fluid_weakvoice_write_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x001340C4 File Offset: 0x001322C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143179, XrefRangeEnd = 143184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr_Release_Public_IEnumerator_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x0013411C File Offset: 0x0013231C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VoiceAudioSource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x00134168 File Offset: 0x00132368
		// Note: this type is marked as 'beforefieldinit'.
		static VoiceAudioSource()
		{
			Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "VoiceAudioSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr);
			VoiceAudioSource.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "synth");
			VoiceAudioSource.NativeFieldInfoPtr_fluidvoice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "fluidvoice");
			VoiceAudioSource.NativeFieldInfoPtr_Audiosource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "Audiosource");
			VoiceAudioSource.NativeFieldInfoPtr_LowPassFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "LowPassFilter");
			VoiceAudioSource.NativeFieldInfoPtr_ReverbFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "ReverbFilter");
			VoiceAudioSource.NativeFieldInfoPtr_ChorusFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "ChorusFilter");
			VoiceAudioSource.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672495);
			VoiceAudioSource.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672496);
			VoiceAudioSource.NativeMethodInfoPtr_RunUnityThread_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672497);
			VoiceAudioSource.NativeMethodInfoPtr_ThreadPlayNote_Protected_IEnumerator_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672498);
			VoiceAudioSource.NativeMethodInfoPtr_fluid_voice_audiosource_write_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672499);
			VoiceAudioSource.NativeMethodInfoPtr_fluid_weakvoice_write_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672500);
			VoiceAudioSource.NativeMethodInfoPtr_Release_Public_IEnumerator_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672501);
			VoiceAudioSource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, 100672502);
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x000057FC File Offset: 0x000039FC
		public VoiceAudioSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x0600393B RID: 14651 RVA: 0x001342B0 File Offset: 0x001324B0
		// (set) Token: 0x0600393C RID: 14652 RVA: 0x001342E4 File Offset: 0x001324E4
		public unsafe MidiSynth synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_synth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_synth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x0013430C File Offset: 0x0013250C
		// (set) Token: 0x0600393E RID: 14654 RVA: 0x00134340 File Offset: 0x00132540
		public unsafe fluid_voice fluidvoice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_fluidvoice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_voice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_fluidvoice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600393F RID: 14655 RVA: 0x00134368 File Offset: 0x00132568
		// (set) Token: 0x06003940 RID: 14656 RVA: 0x0013439C File Offset: 0x0013259C
		public unsafe AudioSource Audiosource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_Audiosource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_Audiosource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06003941 RID: 14657 RVA: 0x001343C4 File Offset: 0x001325C4
		// (set) Token: 0x06003942 RID: 14658 RVA: 0x001343F8 File Offset: 0x001325F8
		public unsafe AudioLowPassFilter LowPassFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_LowPassFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioLowPassFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_LowPassFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06003943 RID: 14659 RVA: 0x00134420 File Offset: 0x00132620
		// (set) Token: 0x06003944 RID: 14660 RVA: 0x00134454 File Offset: 0x00132654
		public unsafe AudioReverbFilter ReverbFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_ReverbFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioReverbFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_ReverbFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06003945 RID: 14661 RVA: 0x0013447C File Offset: 0x0013267C
		// (set) Token: 0x06003946 RID: 14662 RVA: 0x001344B0 File Offset: 0x001326B0
		public unsafe AudioChorusFilter ChorusFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_ChorusFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioChorusFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource.NativeFieldInfoPtr_ChorusFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E97 RID: 11927
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x04002E98 RID: 11928
		private static readonly IntPtr NativeFieldInfoPtr_fluidvoice;

		// Token: 0x04002E99 RID: 11929
		private static readonly IntPtr NativeFieldInfoPtr_Audiosource;

		// Token: 0x04002E9A RID: 11930
		private static readonly IntPtr NativeFieldInfoPtr_LowPassFilter;

		// Token: 0x04002E9B RID: 11931
		private static readonly IntPtr NativeFieldInfoPtr_ReverbFilter;

		// Token: 0x04002E9C RID: 11932
		private static readonly IntPtr NativeFieldInfoPtr_ChorusFilter;

		// Token: 0x04002E9D RID: 11933
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04002E9E RID: 11934
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04002E9F RID: 11935
		private static readonly IntPtr NativeMethodInfoPtr_RunUnityThread_Public_Void_0;

		// Token: 0x04002EA0 RID: 11936
		private static readonly IntPtr NativeMethodInfoPtr_ThreadPlayNote_Protected_IEnumerator_1_Single_0;

		// Token: 0x04002EA1 RID: 11937
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_audiosource_write_Public_Void_Int64_0;

		// Token: 0x04002EA2 RID: 11938
		private static readonly IntPtr NativeMethodInfoPtr_fluid_weakvoice_write_Public_Void_Int64_0;

		// Token: 0x04002EA3 RID: 11939
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_IEnumerator_1_Single_0;

		// Token: 0x04002EA4 RID: 11940
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000129 RID: 297
		[ObfuscatedName("MidiPlayerTK.VoiceAudioSource/<ThreadPlayNote>d__9")]
		public sealed class _ThreadPlayNote_d__9 : global::Il2CppSystem.Object
		{
			// Token: 0x06003947 RID: 14663 RVA: 0x001344D8 File Offset: 0x001326D8
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ThreadPlayNote_d__9(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06003948 RID: 14664 RVA: 0x00134538 File Offset: 0x00132738
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003949 RID: 14665 RVA: 0x0013457C File Offset: 0x0013277C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142959, XrefRangeEnd = 142993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000B29 RID: 2857
			// (get) Token: 0x0600394A RID: 14666 RVA: 0x001345CC File Offset: 0x001327CC
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600394B RID: 14667 RVA: 0x0013461C File Offset: 0x0013281C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142993, XrefRangeEnd = 142999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000B2A RID: 2858
			// (get) Token: 0x0600394C RID: 14668 RVA: 0x00134660 File Offset: 0x00132860
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142999, XrefRangeEnd = 143002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600394D RID: 14669 RVA: 0x001346B8 File Offset: 0x001328B8
			// Note: this type is marked as 'beforefieldinit'.
			static _ThreadPlayNote_d__9()
			{
				Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "<ThreadPlayNote>d__9");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr);
				VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, "<>1__state");
				VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, "<>2__current");
				VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Public_VoiceAudioSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, "<>4__this");
				VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, 100672503);
				VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, 100672504);
				VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, 100672505);
				VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, 100672506);
				VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, 100672507);
				VoiceAudioSource._ThreadPlayNote_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._ThreadPlayNote_d__9>.NativeClassPtr, 100672508);
			}

			// Token: 0x0600394E RID: 14670 RVA: 0x00003C40 File Offset: 0x00001E40
			public _ThreadPlayNote_d__9(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B26 RID: 2854
			// (get) Token: 0x0600394F RID: 14671 RVA: 0x00134798 File Offset: 0x00132998
			// (set) Token: 0x06003950 RID: 14672 RVA: 0x001347C0 File Offset: 0x001329C0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000B27 RID: 2855
			// (get) Token: 0x06003951 RID: 14673 RVA: 0x001347E4 File Offset: 0x001329E4
			// (set) Token: 0x06003952 RID: 14674 RVA: 0x0013480C File Offset: 0x00132A0C
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000B28 RID: 2856
			// (get) Token: 0x06003953 RID: 14675 RVA: 0x00134830 File Offset: 0x00132A30
			// (set) Token: 0x06003954 RID: 14676 RVA: 0x00134864 File Offset: 0x00132A64
			public unsafe VoiceAudioSource field_Public_VoiceAudioSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Public_VoiceAudioSource_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoiceAudioSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._ThreadPlayNote_d__9.NativeFieldInfoPtr_field_Public_VoiceAudioSource_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002EA5 RID: 11941
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04002EA6 RID: 11942
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04002EA7 RID: 11943
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VoiceAudioSource_0;

			// Token: 0x04002EA8 RID: 11944
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04002EA9 RID: 11945
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002EAA RID: 11946
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04002EAB RID: 11947
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04002EAC RID: 11948
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002EAD RID: 11949
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200012A RID: 298
		[ObfuscatedName("MidiPlayerTK.VoiceAudioSource/<Release>d__12")]
		public sealed class _Release_d__12 : global::Il2CppSystem.Object
		{
			// Token: 0x06003955 RID: 14677 RVA: 0x0013488C File Offset: 0x00132A8C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Release_d__12(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._Release_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06003956 RID: 14678 RVA: 0x001348EC File Offset: 0x00132AEC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06003957 RID: 14679 RVA: 0x00134930 File Offset: 0x00132B30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143002, XrefRangeEnd = 143003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000B2E RID: 2862
			// (get) Token: 0x06003958 RID: 14680 RVA: 0x00134980 File Offset: 0x00132B80
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06003959 RID: 14681 RVA: 0x001349D0 File Offset: 0x00132BD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143003, XrefRangeEnd = 143009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000B2F RID: 2863
			// (get) Token: 0x0600395A RID: 14682 RVA: 0x00134A14 File Offset: 0x00132C14
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143009, XrefRangeEnd = 143012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600395B RID: 14683 RVA: 0x00134A6C File Offset: 0x00132C6C
			// Note: this type is marked as 'beforefieldinit'.
			static _Release_d__12()
			{
				Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VoiceAudioSource>.NativeClassPtr, "<Release>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr);
				VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, "<>1__state");
				VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, "<>2__current");
				VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Public_VoiceAudioSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, "<>4__this");
				VoiceAudioSource._Release_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, 100672509);
				VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, 100672510);
				VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, 100672511);
				VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, 100672512);
				VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, 100672513);
				VoiceAudioSource._Release_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceAudioSource._Release_d__12>.NativeClassPtr, 100672514);
			}

			// Token: 0x0600395C RID: 14684 RVA: 0x00003C40 File Offset: 0x00001E40
			public _Release_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B2B RID: 2859
			// (get) Token: 0x0600395D RID: 14685 RVA: 0x00134B4C File Offset: 0x00132D4C
			// (set) Token: 0x0600395E RID: 14686 RVA: 0x00134B74 File Offset: 0x00132D74
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000B2C RID: 2860
			// (get) Token: 0x0600395F RID: 14687 RVA: 0x00134B98 File Offset: 0x00132D98
			// (set) Token: 0x06003960 RID: 14688 RVA: 0x00134BC0 File Offset: 0x00132DC0
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17000B2D RID: 2861
			// (get) Token: 0x06003961 RID: 14689 RVA: 0x00134BE4 File Offset: 0x00132DE4
			// (set) Token: 0x06003962 RID: 14690 RVA: 0x00134C18 File Offset: 0x00132E18
			public unsafe VoiceAudioSource field_Public_VoiceAudioSource_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Public_VoiceAudioSource_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoiceAudioSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceAudioSource._Release_d__12.NativeFieldInfoPtr_field_Public_VoiceAudioSource_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002EAE RID: 11950
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04002EAF RID: 11951
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04002EB0 RID: 11952
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VoiceAudioSource_0;

			// Token: 0x04002EB1 RID: 11953
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04002EB2 RID: 11954
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002EB3 RID: 11955
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04002EB4 RID: 11956
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04002EB5 RID: 11957
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002EB6 RID: 11958
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
