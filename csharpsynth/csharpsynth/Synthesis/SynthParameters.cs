using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000016 RID: 22
	public class SynthParameters : Object
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x000051D4 File Offset: 0x000033D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124346, XrefRangeEnd = 1124349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SynthParameters(Synthesizer synth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(synth);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthParameters.NativeMethodInfoPtr__ctor_Public_Void_Synthesizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005238 File Offset: 0x00003438
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1124358, RefRangeEnd = 1124361, XrefRangeStart = 1124349, XrefRangeEnd = 1124358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetControllers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthParameters.NativeMethodInfoPtr_ResetControllers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000527C File Offset: 0x0000347C
		[CallerCount(0)]
		public unsafe void UpdateCurrentVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthParameters.NativeMethodInfoPtr_UpdateCurrentVolume_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000052C0 File Offset: 0x000034C0
		[CallerCount(0)]
		public unsafe void UpdateCurrentPitch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthParameters.NativeMethodInfoPtr_UpdateCurrentPitch_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005304 File Offset: 0x00003504
		[CallerCount(0)]
		public unsafe void UpdateCurrentMod()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthParameters.NativeMethodInfoPtr_UpdateCurrentMod_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005348 File Offset: 0x00003548
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124366, RefRangeEnd = 1124367, XrefRangeStart = 1124361, XrefRangeEnd = 1124366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCurrentPan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthParameters.NativeMethodInfoPtr_UpdateCurrentPan_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000538C File Offset: 0x0000358C
		// Note: this type is marked as 'beforefieldinit'.
		static SynthParameters()
		{
			Il2CppClassPointerStore<SynthParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "SynthParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr);
			SynthParameters.NativeFieldInfoPtr_program = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "program");
			SynthParameters.NativeFieldInfoPtr_bankSelect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "bankSelect");
			SynthParameters.NativeFieldInfoPtr_channelAfterTouch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "channelAfterTouch");
			SynthParameters.NativeFieldInfoPtr_pan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "pan");
			SynthParameters.NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "volume");
			SynthParameters.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "expression");
			SynthParameters.NativeFieldInfoPtr_modRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "modRange");
			SynthParameters.NativeFieldInfoPtr_pitchBend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "pitchBend");
			SynthParameters.NativeFieldInfoPtr_pitchBendRangeCoarse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "pitchBendRangeCoarse");
			SynthParameters.NativeFieldInfoPtr_pitchBendRangeFine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "pitchBendRangeFine");
			SynthParameters.NativeFieldInfoPtr_masterCoarseTune = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "masterCoarseTune");
			SynthParameters.NativeFieldInfoPtr_masterFineTune = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "masterFineTune");
			SynthParameters.NativeFieldInfoPtr_holdPedal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "holdPedal");
			SynthParameters.NativeFieldInfoPtr_legatoPedal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "legatoPedal");
			SynthParameters.NativeFieldInfoPtr_rpn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "rpn");
			SynthParameters.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "synth");
			SynthParameters.NativeFieldInfoPtr_currentVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "currentVolume");
			SynthParameters.NativeFieldInfoPtr_currentPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "currentPitch");
			SynthParameters.NativeFieldInfoPtr_currentMod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "currentMod");
			SynthParameters.NativeFieldInfoPtr_currentPan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, "currentPan");
			SynthParameters.NativeMethodInfoPtr__ctor_Public_Void_Synthesizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, 100663368);
			SynthParameters.NativeMethodInfoPtr_ResetControllers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, 100663369);
			SynthParameters.NativeMethodInfoPtr_UpdateCurrentVolume_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, 100663370);
			SynthParameters.NativeMethodInfoPtr_UpdateCurrentPitch_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, 100663371);
			SynthParameters.NativeMethodInfoPtr_UpdateCurrentMod_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, 100663372);
			SynthParameters.NativeMethodInfoPtr_UpdateCurrentPan_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthParameters>.NativeClassPtr, 100663373);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000245C File Offset: 0x0000065C
		public SynthParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000055C4 File Offset: 0x000037C4
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000055EC File Offset: 0x000037EC
		public unsafe byte program
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_program);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_program)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005610 File Offset: 0x00003810
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00005638 File Offset: 0x00003838
		public unsafe byte bankSelect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_bankSelect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_bankSelect)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000565C File Offset: 0x0000385C
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00005684 File Offset: 0x00003884
		public unsafe byte channelAfterTouch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_channelAfterTouch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_channelAfterTouch)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000056A8 File Offset: 0x000038A8
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x000056D0 File Offset: 0x000038D0
		public unsafe CCValue pan
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pan);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pan)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000056F4 File Offset: 0x000038F4
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000571C File Offset: 0x0000391C
		public unsafe CCValue volume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_volume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_volume)) = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00005740 File Offset: 0x00003940
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00005768 File Offset: 0x00003968
		public unsafe CCValue expression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_expression);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_expression)) = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000578C File Offset: 0x0000398C
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000057B4 File Offset: 0x000039B4
		public unsafe CCValue modRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_modRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_modRange)) = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000057D8 File Offset: 0x000039D8
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00005800 File Offset: 0x00003A00
		public unsafe CCValue pitchBend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pitchBend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pitchBend)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005824 File Offset: 0x00003A24
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x0000584C File Offset: 0x00003A4C
		public unsafe byte pitchBendRangeCoarse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pitchBendRangeCoarse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pitchBendRangeCoarse)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005870 File Offset: 0x00003A70
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00005898 File Offset: 0x00003A98
		public unsafe byte pitchBendRangeFine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pitchBendRangeFine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_pitchBendRangeFine)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000058BC File Offset: 0x00003ABC
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x000058E4 File Offset: 0x00003AE4
		public unsafe short masterCoarseTune
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_masterCoarseTune);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_masterCoarseTune)) = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005908 File Offset: 0x00003B08
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005930 File Offset: 0x00003B30
		public unsafe CCValue masterFineTune
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_masterFineTune);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_masterFineTune)) = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005954 File Offset: 0x00003B54
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000597C File Offset: 0x00003B7C
		public unsafe bool holdPedal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_holdPedal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_holdPedal)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000059A0 File Offset: 0x00003BA0
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000059C8 File Offset: 0x00003BC8
		public unsafe bool legatoPedal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_legatoPedal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_legatoPedal)) = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000059EC File Offset: 0x00003BEC
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00005A14 File Offset: 0x00003C14
		public unsafe CCValue rpn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_rpn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_rpn)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005A38 File Offset: 0x00003C38
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00005A6C File Offset: 0x00003C6C
		public unsafe Synthesizer synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_synth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synthesizer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_synth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005A94 File Offset: 0x00003C94
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00005ABC File Offset: 0x00003CBC
		public unsafe float currentVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentVolume)) = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00005AE0 File Offset: 0x00003CE0
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00005B08 File Offset: 0x00003D08
		public unsafe int currentPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentPitch)) = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00005B2C File Offset: 0x00003D2C
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00005B54 File Offset: 0x00003D54
		public unsafe int currentMod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentMod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentMod)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00005B78 File Offset: 0x00003D78
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00005BA0 File Offset: 0x00003DA0
		public unsafe PanComponent currentPan
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentPan);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthParameters.NativeFieldInfoPtr_currentPan)) = value;
			}
		}

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeFieldInfoPtr_program;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr_bankSelect;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr_channelAfterTouch;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr_pan;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr_volume;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr_expression;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_modRange;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr_pitchBend;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr_pitchBendRangeCoarse;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr_pitchBendRangeFine;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr_masterCoarseTune;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr_masterFineTune;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr_holdPedal;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_legatoPedal;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_rpn;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_currentVolume;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_currentPitch;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr_currentMod;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr_currentPan;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Synthesizer_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_ResetControllers_Public_Void_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCurrentVolume_Internal_Void_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCurrentPitch_Internal_Void_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCurrentMod_Internal_Void_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCurrentPan_Internal_Void_0;
	}
}
