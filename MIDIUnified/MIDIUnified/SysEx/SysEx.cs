using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.SysEx
{
	// Token: 0x020000F1 RID: 241
	public static class SysEx : Object
	{
		// Token: 0x06001074 RID: 4212 RVA: 0x0004A8CC File Offset: 0x00048ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954560, XrefRangeEnd = 954577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.NativeMethodInfoPtr_Init_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0004A900 File Offset: 0x00048B00
		[CallerCount(0)]
		public unsafe static float ToMultiplier(this SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate frameRate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.NativeMethodInfoPtr_ToMultiplier_Public_Static_Single_FrameRate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x0004A954 File Offset: 0x00048B54
		[CallerCount(0)]
		public unsafe static float ToFPS(this SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate frameRate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.NativeMethodInfoPtr_ToFPS_Public_Static_Single_FrameRate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x0004A9A8 File Offset: 0x00048BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954577, XrefRangeEnd = 954581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate ToFrameRate(float fps)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fps;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.NativeMethodInfoPtr_ToFrameRate_Public_Static_FrameRate_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0004A9FC File Offset: 0x00048BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954581, XrefRangeEnd = 954584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FramesToMilliseconds(this SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate frameRate, int frames)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.NativeMethodInfoPtr_FramesToMilliseconds_Public_Static_Int32_FrameRate_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0004AA64 File Offset: 0x00048C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954584, XrefRangeEnd = 954587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MillisecondsToFrames(this SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate frameRate, int milliseconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref milliseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.NativeMethodInfoPtr_MillisecondsToFrames_Public_Static_Int32_FrameRate_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0004AACC File Offset: 0x00048CCC
		// Note: this type is marked as 'beforefieldinit'.
		static SysEx()
		{
			Il2CppClassPointerStore<SysEx>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.SysEx", "SysEx");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx>.NativeClassPtr);
			SysEx.NativeMethodInfoPtr_Init_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx>.NativeClassPtr, 100665015);
			SysEx.NativeMethodInfoPtr_ToMultiplier_Public_Static_Single_FrameRate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx>.NativeClassPtr, 100665016);
			SysEx.NativeMethodInfoPtr_ToFPS_Public_Static_Single_FrameRate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx>.NativeClassPtr, 100665017);
			SysEx.NativeMethodInfoPtr_ToFrameRate_Public_Static_FrameRate_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx>.NativeClassPtr, 100665018);
			SysEx.NativeMethodInfoPtr_FramesToMilliseconds_Public_Static_Int32_FrameRate_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx>.NativeClassPtr, 100665019);
			SysEx.NativeMethodInfoPtr_MillisecondsToFrames_Public_Static_Int32_FrameRate_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx>.NativeClassPtr, 100665020);
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x000024BB File Offset: 0x000006BB
		public SysEx(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D01 RID: 3329
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_0;

		// Token: 0x04000D02 RID: 3330
		private static readonly IntPtr NativeMethodInfoPtr_ToMultiplier_Public_Static_Single_FrameRate_0;

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeMethodInfoPtr_ToFPS_Public_Static_Single_FrameRate_0;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeMethodInfoPtr_ToFrameRate_Public_Static_FrameRate_Single_0;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeMethodInfoPtr_FramesToMilliseconds_Public_Static_Int32_FrameRate_Int32_0;

		// Token: 0x04000D06 RID: 3334
		private static readonly IntPtr NativeMethodInfoPtr_MillisecondsToFrames_Public_Static_Int32_FrameRate_Int32_0;

		// Token: 0x020000F2 RID: 242
		public static class MC : Object
		{
			// Token: 0x170004F6 RID: 1270
			// (get) Token: 0x0600107C RID: 4220 RVA: 0x0004AB74 File Offset: 0x00048D74
			// (set) Token: 0x0600107D RID: 4221 RVA: 0x0004ABB8 File Offset: 0x00048DB8
			public unsafe static int ticks
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954240, XrefRangeEnd = 954244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_ticks_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954244, XrefRangeEnd = 954248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_ticks_Private_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004F7 RID: 1271
			// (get) Token: 0x0600107E RID: 4222 RVA: 0x0004AC00 File Offset: 0x00048E00
			// (set) Token: 0x0600107F RID: 4223 RVA: 0x0004AC44 File Offset: 0x00048E44
			public unsafe static int bar
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954248, XrefRangeEnd = 954252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_bar_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954252, XrefRangeEnd = 954256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_bar_Private_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004F8 RID: 1272
			// (get) Token: 0x06001080 RID: 4224 RVA: 0x0004AC8C File Offset: 0x00048E8C
			// (set) Token: 0x06001081 RID: 4225 RVA: 0x0004ACD0 File Offset: 0x00048ED0
			public unsafe static int beat
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954256, XrefRangeEnd = 954260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_beat_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954260, XrefRangeEnd = 954264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_beat_Private_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004F9 RID: 1273
			// (get) Token: 0x06001082 RID: 4226 RVA: 0x0004AD18 File Offset: 0x00048F18
			// (set) Token: 0x06001083 RID: 4227 RVA: 0x0004AD5C File Offset: 0x00048F5C
			public unsafe static int timeNumerator
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954264, XrefRangeEnd = 954268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_timeNumerator_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954268, XrefRangeEnd = 954272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_timeNumerator_Private_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004FA RID: 1274
			// (get) Token: 0x06001084 RID: 4228 RVA: 0x0004ADA4 File Offset: 0x00048FA4
			// (set) Token: 0x06001085 RID: 4229 RVA: 0x0004ADE8 File Offset: 0x00048FE8
			public unsafe static int timeDenominator
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954272, XrefRangeEnd = 954276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_timeDenominator_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954276, XrefRangeEnd = 954280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_timeDenominator_Private_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004FB RID: 1275
			// (get) Token: 0x06001086 RID: 4230 RVA: 0x0004AE30 File Offset: 0x00049030
			// (set) Token: 0x06001087 RID: 4231 RVA: 0x0004AE74 File Offset: 0x00049074
			public unsafe static double seconds
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954280, XrefRangeEnd = 954291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_seconds_Private_Static_get_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954291, XrefRangeEnd = 954303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_seconds_Private_Static_set_Void_Double_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170004FC RID: 1276
			// (get) Token: 0x06001088 RID: 4232 RVA: 0x0004AEBC File Offset: 0x000490BC
			// (set) Token: 0x06001089 RID: 4233 RVA: 0x0004AF00 File Offset: 0x00049100
			public unsafe static double bpm
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954303, XrefRangeEnd = 954311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_get_bpm_Private_Static_get_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954311, XrefRangeEnd = 954317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_set_bpm_Private_Static_set_Void_Double_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600108A RID: 4234 RVA: 0x0004AF48 File Offset: 0x00049148
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954317, XrefRangeEnd = 954347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Reset()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_Reset_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600108B RID: 4235 RVA: 0x0004AF7C File Offset: 0x0004917C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954347, XrefRangeEnd = 954351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double BeatsToSeconds(int beats)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref beats;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_BeatsToSeconds_Private_Static_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600108C RID: 4236 RVA: 0x0004AFD0 File Offset: 0x000491D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954351, XrefRangeEnd = 954355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int SecondsToBeats(double seconds)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref seconds;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_SecondsToBeats_Private_Static_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600108D RID: 4237 RVA: 0x0004B024 File Offset: 0x00049224
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954355, XrefRangeEnd = 954359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double BpmToMs(double bpm)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bpm;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_BpmToMs_Private_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600108E RID: 4238 RVA: 0x0004B078 File Offset: 0x00049278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954359, XrefRangeEnd = 954363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double MsToBpm(double ms)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ms;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_MsToBpm_Private_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600108F RID: 4239 RVA: 0x0004B0CC File Offset: 0x000492CC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 954435, RefRangeEnd = 954440, XrefRangeStart = 954363, XrefRangeEnd = 954435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static string ToString()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.NativeMethodInfoPtr_ToString_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06001090 RID: 4240 RVA: 0x0004B108 File Offset: 0x00049308
			// Note: this type is marked as 'beforefieldinit'.
			static MC()
			{
				Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx>.NativeClassPtr, "MC");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr);
				SysEx.MC.NativeFieldInfoPtr_OnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnStart");
				SysEx.MC.NativeFieldInfoPtr_OnStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnStop");
				SysEx.MC.NativeFieldInfoPtr_OnContinue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnContinue");
				SysEx.MC.NativeFieldInfoPtr_OnTimeSignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnTimeSignature");
				SysEx.MC.NativeFieldInfoPtr_OnTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnTick");
				SysEx.MC.NativeFieldInfoPtr_OnBeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnBeat");
				SysEx.MC.NativeFieldInfoPtr_OnBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "OnBar");
				SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "<ticks>k__BackingField");
				SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "<bar>k__BackingField");
				SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "<beat>k__BackingField");
				SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "<timeNumerator>k__BackingField");
				SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "<timeDenominator>k__BackingField");
				SysEx.MC.NativeFieldInfoPtr_timestamps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "timestamps");
				SysEx.MC.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "length");
				SysEx.MC.NativeFieldInfoPtr_total24thTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "total24thTicks");
				SysEx.MC.NativeFieldInfoPtr_total16thTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "total16thTicks");
				SysEx.MC.NativeMethodInfoPtr_get_ticks_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665021);
				SysEx.MC.NativeMethodInfoPtr_set_ticks_Private_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665022);
				SysEx.MC.NativeMethodInfoPtr_get_bar_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665023);
				SysEx.MC.NativeMethodInfoPtr_set_bar_Private_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665024);
				SysEx.MC.NativeMethodInfoPtr_get_beat_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665025);
				SysEx.MC.NativeMethodInfoPtr_set_beat_Private_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665026);
				SysEx.MC.NativeMethodInfoPtr_get_timeNumerator_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665027);
				SysEx.MC.NativeMethodInfoPtr_set_timeNumerator_Private_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665028);
				SysEx.MC.NativeMethodInfoPtr_get_timeDenominator_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665029);
				SysEx.MC.NativeMethodInfoPtr_set_timeDenominator_Private_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665030);
				SysEx.MC.NativeMethodInfoPtr_get_seconds_Private_Static_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665031);
				SysEx.MC.NativeMethodInfoPtr_set_seconds_Private_Static_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665032);
				SysEx.MC.NativeMethodInfoPtr_get_bpm_Private_Static_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665033);
				SysEx.MC.NativeMethodInfoPtr_set_bpm_Private_Static_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665034);
				SysEx.MC.NativeMethodInfoPtr_Reset_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665035);
				SysEx.MC.NativeMethodInfoPtr_BeatsToSeconds_Private_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665036);
				SysEx.MC.NativeMethodInfoPtr_SecondsToBeats_Private_Static_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665037);
				SysEx.MC.NativeMethodInfoPtr_BpmToMs_Private_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665038);
				SysEx.MC.NativeMethodInfoPtr_MsToBpm_Private_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665039);
				SysEx.MC.NativeMethodInfoPtr_ToString_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, 100665040);
			}

			// Token: 0x06001091 RID: 4241 RVA: 0x000024BB File Offset: 0x000006BB
			public MC(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004E6 RID: 1254
			// (get) Token: 0x06001092 RID: 4242 RVA: 0x0004B404 File Offset: 0x00049604
			// (set) Token: 0x06001093 RID: 4243 RVA: 0x0004B42F File Offset: 0x0004962F
			public unsafe static Action OnStart
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnStart, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnStart, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E7 RID: 1255
			// (get) Token: 0x06001094 RID: 4244 RVA: 0x0004B444 File Offset: 0x00049644
			// (set) Token: 0x06001095 RID: 4245 RVA: 0x0004B46F File Offset: 0x0004966F
			public unsafe static Action OnStop
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnStop, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnStop, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E8 RID: 1256
			// (get) Token: 0x06001096 RID: 4246 RVA: 0x0004B484 File Offset: 0x00049684
			// (set) Token: 0x06001097 RID: 4247 RVA: 0x0004B4AF File Offset: 0x000496AF
			public unsafe static Action OnContinue
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnContinue, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnContinue, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004E9 RID: 1257
			// (get) Token: 0x06001098 RID: 4248 RVA: 0x0004B4C4 File Offset: 0x000496C4
			// (set) Token: 0x06001099 RID: 4249 RVA: 0x0004B4EF File Offset: 0x000496EF
			public unsafe static Action OnTimeSignature
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnTimeSignature, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnTimeSignature, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004EA RID: 1258
			// (get) Token: 0x0600109A RID: 4250 RVA: 0x0004B504 File Offset: 0x00049704
			// (set) Token: 0x0600109B RID: 4251 RVA: 0x0004B52F File Offset: 0x0004972F
			public unsafe static Action OnTick
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnTick, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnTick, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004EB RID: 1259
			// (get) Token: 0x0600109C RID: 4252 RVA: 0x0004B544 File Offset: 0x00049744
			// (set) Token: 0x0600109D RID: 4253 RVA: 0x0004B56F File Offset: 0x0004976F
			public unsafe static Action OnBeat
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnBeat, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnBeat, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004EC RID: 1260
			// (get) Token: 0x0600109E RID: 4254 RVA: 0x0004B584 File Offset: 0x00049784
			// (set) Token: 0x0600109F RID: 4255 RVA: 0x0004B5AF File Offset: 0x000497AF
			public unsafe static Action OnBar
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_OnBar, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_OnBar, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004ED RID: 1261
			// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0004B5C4 File Offset: 0x000497C4
			// (set) Token: 0x060010A1 RID: 4257 RVA: 0x0004B5E2 File Offset: 0x000497E2
			public unsafe static int field_Private_Static_Int32_0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&value));
				}
			}

			// Token: 0x170004EE RID: 1262
			// (get) Token: 0x060010A2 RID: 4258 RVA: 0x0004B5F4 File Offset: 0x000497F4
			// (set) Token: 0x060010A3 RID: 4259 RVA: 0x0004B612 File Offset: 0x00049812
			public unsafe static int field_Private_Static_Int32_1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_1, (void*)(&value));
				}
			}

			// Token: 0x170004EF RID: 1263
			// (get) Token: 0x060010A4 RID: 4260 RVA: 0x0004B624 File Offset: 0x00049824
			// (set) Token: 0x060010A5 RID: 4261 RVA: 0x0004B642 File Offset: 0x00049842
			public unsafe static int field_Private_Static_Int32_2
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_2, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_2, (void*)(&value));
				}
			}

			// Token: 0x170004F0 RID: 1264
			// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0004B654 File Offset: 0x00049854
			// (set) Token: 0x060010A7 RID: 4263 RVA: 0x0004B672 File Offset: 0x00049872
			public unsafe static int field_Private_Static_Int32_3
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_3, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_3, (void*)(&value));
				}
			}

			// Token: 0x170004F1 RID: 1265
			// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0004B684 File Offset: 0x00049884
			// (set) Token: 0x060010A9 RID: 4265 RVA: 0x0004B6A2 File Offset: 0x000498A2
			public unsafe static int field_Private_Static_Int32_4
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_4, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_field_Private_Static_Int32_4, (void*)(&value));
				}
			}

			// Token: 0x170004F2 RID: 1266
			// (get) Token: 0x060010AA RID: 4266 RVA: 0x0004B6B4 File Offset: 0x000498B4
			// (set) Token: 0x060010AB RID: 4267 RVA: 0x0004B6D2 File Offset: 0x000498D2
			public unsafe static long timestamps
			{
				get
				{
					long num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_timestamps, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_timestamps, (void*)(&value));
				}
			}

			// Token: 0x170004F3 RID: 1267
			// (get) Token: 0x060010AC RID: 4268 RVA: 0x0004B6E4 File Offset: 0x000498E4
			// (set) Token: 0x060010AD RID: 4269 RVA: 0x0004B702 File Offset: 0x00049902
			public unsafe static double length
			{
				get
				{
					double num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_length, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_length, (void*)(&value));
				}
			}

			// Token: 0x170004F4 RID: 1268
			// (get) Token: 0x060010AE RID: 4270 RVA: 0x0004B714 File Offset: 0x00049914
			// (set) Token: 0x060010AF RID: 4271 RVA: 0x0004B732 File Offset: 0x00049932
			public unsafe static int total24thTicks
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_total24thTicks, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_total24thTicks, (void*)(&value));
				}
			}

			// Token: 0x170004F5 RID: 1269
			// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0004B744 File Offset: 0x00049944
			// (set) Token: 0x060010B1 RID: 4273 RVA: 0x0004B762 File Offset: 0x00049962
			public unsafe static int total16thTicks
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(SysEx.MC.NativeFieldInfoPtr_total16thTicks, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.MC.NativeFieldInfoPtr_total16thTicks, (void*)(&value));
				}
			}

			// Token: 0x04000D07 RID: 3335
			private static readonly IntPtr NativeFieldInfoPtr_OnStart;

			// Token: 0x04000D08 RID: 3336
			private static readonly IntPtr NativeFieldInfoPtr_OnStop;

			// Token: 0x04000D09 RID: 3337
			private static readonly IntPtr NativeFieldInfoPtr_OnContinue;

			// Token: 0x04000D0A RID: 3338
			private static readonly IntPtr NativeFieldInfoPtr_OnTimeSignature;

			// Token: 0x04000D0B RID: 3339
			private static readonly IntPtr NativeFieldInfoPtr_OnTick;

			// Token: 0x04000D0C RID: 3340
			private static readonly IntPtr NativeFieldInfoPtr_OnBeat;

			// Token: 0x04000D0D RID: 3341
			private static readonly IntPtr NativeFieldInfoPtr_OnBar;

			// Token: 0x04000D0E RID: 3342
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_0;

			// Token: 0x04000D0F RID: 3343
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_1;

			// Token: 0x04000D10 RID: 3344
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_2;

			// Token: 0x04000D11 RID: 3345
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_3;

			// Token: 0x04000D12 RID: 3346
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_4;

			// Token: 0x04000D13 RID: 3347
			private static readonly IntPtr NativeFieldInfoPtr_timestamps;

			// Token: 0x04000D14 RID: 3348
			private static readonly IntPtr NativeFieldInfoPtr_length;

			// Token: 0x04000D15 RID: 3349
			private static readonly IntPtr NativeFieldInfoPtr_total24thTicks;

			// Token: 0x04000D16 RID: 3350
			private static readonly IntPtr NativeFieldInfoPtr_total16thTicks;

			// Token: 0x04000D17 RID: 3351
			private static readonly IntPtr NativeMethodInfoPtr_get_ticks_Public_Static_get_Int32_0;

			// Token: 0x04000D18 RID: 3352
			private static readonly IntPtr NativeMethodInfoPtr_set_ticks_Private_Static_set_Void_Int32_0;

			// Token: 0x04000D19 RID: 3353
			private static readonly IntPtr NativeMethodInfoPtr_get_bar_Public_Static_get_Int32_0;

			// Token: 0x04000D1A RID: 3354
			private static readonly IntPtr NativeMethodInfoPtr_set_bar_Private_Static_set_Void_Int32_0;

			// Token: 0x04000D1B RID: 3355
			private static readonly IntPtr NativeMethodInfoPtr_get_beat_Public_Static_get_Int32_0;

			// Token: 0x04000D1C RID: 3356
			private static readonly IntPtr NativeMethodInfoPtr_set_beat_Private_Static_set_Void_Int32_0;

			// Token: 0x04000D1D RID: 3357
			private static readonly IntPtr NativeMethodInfoPtr_get_timeNumerator_Public_Static_get_Int32_0;

			// Token: 0x04000D1E RID: 3358
			private static readonly IntPtr NativeMethodInfoPtr_set_timeNumerator_Private_Static_set_Void_Int32_0;

			// Token: 0x04000D1F RID: 3359
			private static readonly IntPtr NativeMethodInfoPtr_get_timeDenominator_Public_Static_get_Int32_0;

			// Token: 0x04000D20 RID: 3360
			private static readonly IntPtr NativeMethodInfoPtr_set_timeDenominator_Private_Static_set_Void_Int32_0;

			// Token: 0x04000D21 RID: 3361
			private static readonly IntPtr NativeMethodInfoPtr_get_seconds_Private_Static_get_Double_0;

			// Token: 0x04000D22 RID: 3362
			private static readonly IntPtr NativeMethodInfoPtr_set_seconds_Private_Static_set_Void_Double_0;

			// Token: 0x04000D23 RID: 3363
			private static readonly IntPtr NativeMethodInfoPtr_get_bpm_Private_Static_get_Double_0;

			// Token: 0x04000D24 RID: 3364
			private static readonly IntPtr NativeMethodInfoPtr_set_bpm_Private_Static_set_Void_Double_0;

			// Token: 0x04000D25 RID: 3365
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Static_Void_0;

			// Token: 0x04000D26 RID: 3366
			private static readonly IntPtr NativeMethodInfoPtr_BeatsToSeconds_Private_Static_Double_Int32_0;

			// Token: 0x04000D27 RID: 3367
			private static readonly IntPtr NativeMethodInfoPtr_SecondsToBeats_Private_Static_Int32_Double_0;

			// Token: 0x04000D28 RID: 3368
			private static readonly IntPtr NativeMethodInfoPtr_BpmToMs_Private_Static_Double_Double_0;

			// Token: 0x04000D29 RID: 3369
			private static readonly IntPtr NativeMethodInfoPtr_MsToBpm_Private_Static_Double_Double_0;

			// Token: 0x04000D2A RID: 3370
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_0;

			// Token: 0x020000F3 RID: 243
			public static class MCParser : Object
			{
				// Token: 0x060010B2 RID: 4274 RVA: 0x0004B774 File Offset: 0x00049974
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954116, XrefRangeEnd = 954125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static bool Parse(Il2CppStructArray<byte> bytes)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.MCParser.NativeMethodInfoPtr_Parse_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060010B3 RID: 4275 RVA: 0x0004B7CC File Offset: 0x000499CC
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 954181, RefRangeEnd = 954182, XrefRangeStart = 954125, XrefRangeEnd = 954181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static bool ParseSongPositionPointer(Il2CppStructArray<byte> bytes)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.MCParser.NativeMethodInfoPtr_ParseSongPositionPointer_Private_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060010B4 RID: 4276 RVA: 0x0004B824 File Offset: 0x00049A24
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954182, XrefRangeEnd = 954240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static void ParseTick()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.MC.MCParser.NativeMethodInfoPtr_ParseTick_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060010B5 RID: 4277 RVA: 0x0004B858 File Offset: 0x00049A58
				// Note: this type is marked as 'beforefieldinit'.
				static MCParser()
				{
					Il2CppClassPointerStore<SysEx.MC.MCParser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx.MC>.NativeClassPtr, "MCParser");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.MC.MCParser>.NativeClassPtr);
					SysEx.MC.MCParser.NativeMethodInfoPtr_Parse_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC.MCParser>.NativeClassPtr, 100665042);
					SysEx.MC.MCParser.NativeMethodInfoPtr_ParseSongPositionPointer_Private_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC.MCParser>.NativeClassPtr, 100665043);
					SysEx.MC.MCParser.NativeMethodInfoPtr_ParseTick_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.MC.MCParser>.NativeClassPtr, 100665044);
				}

				// Token: 0x060010B6 RID: 4278 RVA: 0x000024BB File Offset: 0x000006BB
				public MCParser(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000D2B RID: 3371
				private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;

				// Token: 0x04000D2C RID: 3372
				private static readonly IntPtr NativeMethodInfoPtr_ParseSongPositionPointer_Private_Static_Boolean_Il2CppStructArray_1_Byte_0;

				// Token: 0x04000D2D RID: 3373
				private static readonly IntPtr NativeMethodInfoPtr_ParseTick_Private_Static_Void_0;
			}
		}

		// Token: 0x020000F4 RID: 244
		[ObfuscatedName("ForieroEngine.MIDIUnified.SysEx.SysEx/MTC")]
		public static class ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique : Object
		{
			// Token: 0x060010B7 RID: 4279 RVA: 0x0004B8C0 File Offset: 0x00049AC0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique()
			{
				Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx>.NativeClassPtr, "MTC");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr);
				SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_OnMTCRealTimeFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "OnMTCRealTimeFrame");
				SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_mtcRealTimeFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "mtcRealTimeFrame");
				SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_OnMTCFullFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "OnMTCFullFrame");
				SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_mtcFullFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "mtcFullFrame");
			}

			// Token: 0x060010B8 RID: 4280 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004FD RID: 1277
			// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0004B93C File Offset: 0x00049B3C
			// (set) Token: 0x060010BA RID: 4282 RVA: 0x0004B967 File Offset: 0x00049B67
			public unsafe static Action OnMTCRealTimeFrame
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_OnMTCRealTimeFrame, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_OnMTCRealTimeFrame, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004FE RID: 1278
			// (get) Token: 0x060010BB RID: 4283 RVA: 0x0004B97C File Offset: 0x00049B7C
			// (set) Token: 0x060010BC RID: 4284 RVA: 0x0004B99A File Offset: 0x00049B9A
			public unsafe static SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame mtcRealTimeFrame
			{
				get
				{
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame timecodeFrame;
					IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_mtcRealTimeFrame, (void*)(&timecodeFrame));
					return timecodeFrame;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_mtcRealTimeFrame, (void*)(&value));
				}
			}

			// Token: 0x170004FF RID: 1279
			// (get) Token: 0x060010BD RID: 4285 RVA: 0x0004B9AC File Offset: 0x00049BAC
			// (set) Token: 0x060010BE RID: 4286 RVA: 0x0004B9D7 File Offset: 0x00049BD7
			public unsafe static Action OnMTCFullFrame
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_OnMTCFullFrame, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_OnMTCFullFrame, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000500 RID: 1280
			// (get) Token: 0x060010BF RID: 4287 RVA: 0x0004B9EC File Offset: 0x00049BEC
			// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0004BA0A File Offset: 0x00049C0A
			public unsafe static SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame mtcFullFrame
			{
				get
				{
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame timecodeFrame;
					IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_mtcFullFrame, (void*)(&timecodeFrame));
					return timecodeFrame;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.NativeFieldInfoPtr_mtcFullFrame, (void*)(&value));
				}
			}

			// Token: 0x04000D2E RID: 3374
			private static readonly IntPtr NativeFieldInfoPtr_OnMTCRealTimeFrame;

			// Token: 0x04000D2F RID: 3375
			private static readonly IntPtr NativeFieldInfoPtr_mtcRealTimeFrame;

			// Token: 0x04000D30 RID: 3376
			private static readonly IntPtr NativeFieldInfoPtr_OnMTCFullFrame;

			// Token: 0x04000D31 RID: 3377
			private static readonly IntPtr NativeFieldInfoPtr_mtcFullFrame;

			// Token: 0x020000F5 RID: 245
			public enum FrameRate
			{
				// Token: 0x04000D33 RID: 3379
				FRAMERATE_24,
				// Token: 0x04000D34 RID: 3380
				FRAMERATE_25,
				// Token: 0x04000D35 RID: 3381
				FRAMERATE_30_DROP,
				// Token: 0x04000D36 RID: 3382
				FRAMERATE_30
			}

			// Token: 0x020000F6 RID: 246
			public enum Direction
			{
				// Token: 0x04000D38 RID: 3384
				EnumValue-1 = -1,
				// Token: 0x04000D39 RID: 3385
				EnumValue0,
				// Token: 0x04000D3A RID: 3386
				EnumValue1
			}

			// Token: 0x020000F7 RID: 247
			[StructLayout(2)]
			public struct TimecodeFrame
			{
				// Token: 0x060010C1 RID: 4289 RVA: 0x0004BA1C File Offset: 0x00049C1C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954440, XrefRangeEnd = 954443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int FramesInMilliseconds()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_FramesInMilliseconds_Public_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060010C2 RID: 4290 RVA: 0x0004BA60 File Offset: 0x00049C60
				[CallerCount(0)]
				public unsafe float Method_Public_Single_PDM_0()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_Method_Public_Single_PDM_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060010C3 RID: 4291 RVA: 0x0004BAA4 File Offset: 0x00049CA4
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 954494, RefRangeEnd = 954495, XrefRangeStart = 954443, XrefRangeEnd = 954494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override string ToString()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}

				// Token: 0x060010C4 RID: 4292 RVA: 0x0004BAE0 File Offset: 0x00049CE0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954495, XrefRangeEnd = 954498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe float ToSeconds()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_ToSeconds_Public_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x060010C5 RID: 4293 RVA: 0x0004BB24 File Offset: 0x00049D24
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954498, XrefRangeEnd = 954503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void FromSeconds(float seconds, SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate frameRate = SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate.FRAMERATE_24)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref seconds;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_FromSeconds_Public_Void_Single_FrameRate_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060010C6 RID: 4294 RVA: 0x0004BB7C File Offset: 0x00049D7C
				[CallerCount(0)]
				public unsafe void Reset()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_Reset_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060010C7 RID: 4295 RVA: 0x0004BBB0 File Offset: 0x00049DB0
				// Note: this type is marked as 'beforefieldinit'.
				static TimecodeFrame()
				{
					Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "TimecodeFrame");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeFieldInfoPtr_hours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, "hours");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeFieldInfoPtr_minutes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, "minutes");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeFieldInfoPtr_seconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, "seconds");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeFieldInfoPtr_frames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, "frames");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, "frameRate");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_FramesInMilliseconds_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, 100665046);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, 100665047);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, 100665048);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_ToSeconds_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, 100665049);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_FromSeconds_Public_Void_Single_FrameRate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, 100665050);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, 100665051);
				}

				// Token: 0x060010C8 RID: 4296 RVA: 0x0004BCB7 File Offset: 0x00049EB7
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame>.NativeClassPtr, ref this));
				}

				// Token: 0x04000D3B RID: 3387
				private static readonly IntPtr NativeFieldInfoPtr_hours;

				// Token: 0x04000D3C RID: 3388
				private static readonly IntPtr NativeFieldInfoPtr_minutes;

				// Token: 0x04000D3D RID: 3389
				private static readonly IntPtr NativeFieldInfoPtr_seconds;

				// Token: 0x04000D3E RID: 3390
				private static readonly IntPtr NativeFieldInfoPtr_frames;

				// Token: 0x04000D3F RID: 3391
				private static readonly IntPtr NativeFieldInfoPtr_frameRate;

				// Token: 0x04000D40 RID: 3392
				private static readonly IntPtr NativeMethodInfoPtr_FramesInMilliseconds_Public_Int32_0;

				// Token: 0x04000D41 RID: 3393
				private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

				// Token: 0x04000D42 RID: 3394
				private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

				// Token: 0x04000D43 RID: 3395
				private static readonly IntPtr NativeMethodInfoPtr_ToSeconds_Public_Single_0;

				// Token: 0x04000D44 RID: 3396
				private static readonly IntPtr NativeMethodInfoPtr_FromSeconds_Public_Void_Single_FrameRate_0;

				// Token: 0x04000D45 RID: 3397
				private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

				// Token: 0x04000D46 RID: 3398
				[FieldOffset(0)]
				public int hours;

				// Token: 0x04000D47 RID: 3399
				[FieldOffset(4)]
				public int minutes;

				// Token: 0x04000D48 RID: 3400
				[FieldOffset(8)]
				public int seconds;

				// Token: 0x04000D49 RID: 3401
				[FieldOffset(12)]
				public int frames;

				// Token: 0x04000D4A RID: 3402
				[FieldOffset(16)]
				public SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.FrameRate frameRate;
			}

			// Token: 0x020000F8 RID: 248
			[StructLayout(2)]
			public struct QuarterFrame
			{
				// Token: 0x060010C9 RID: 4297 RVA: 0x0004BCCC File Offset: 0x00049ECC
				[CallerCount(0)]
				public unsafe void Reset()
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeMethodInfoPtr_Reset_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060010CA RID: 4298 RVA: 0x0004BD00 File Offset: 0x00049F00
				// Note: this type is marked as 'beforefieldinit'.
				static QuarterFrame()
				{
					Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "QuarterFrame");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeFieldInfoPtr_timecodeFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, "timecodeFrame");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, "count");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeFieldInfoPtr_receivedFirst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, "receivedFirst");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeFieldInfoPtr_receivedLast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, "receivedLast");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeFieldInfoPtr_lastDataByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, "lastDataByte");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, "direction");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, 100665052);
				}

				// Token: 0x060010CB RID: 4299 RVA: 0x0004BDB7 File Offset: 0x00049FB7
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame>.NativeClassPtr, ref this));
				}

				// Token: 0x04000D4B RID: 3403
				private static readonly IntPtr NativeFieldInfoPtr_timecodeFrame;

				// Token: 0x04000D4C RID: 3404
				private static readonly IntPtr NativeFieldInfoPtr_count;

				// Token: 0x04000D4D RID: 3405
				private static readonly IntPtr NativeFieldInfoPtr_receivedFirst;

				// Token: 0x04000D4E RID: 3406
				private static readonly IntPtr NativeFieldInfoPtr_receivedLast;

				// Token: 0x04000D4F RID: 3407
				private static readonly IntPtr NativeFieldInfoPtr_lastDataByte;

				// Token: 0x04000D50 RID: 3408
				private static readonly IntPtr NativeFieldInfoPtr_direction;

				// Token: 0x04000D51 RID: 3409
				private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

				// Token: 0x04000D52 RID: 3410
				[FieldOffset(0)]
				public SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.TimecodeFrame timecodeFrame;

				// Token: 0x04000D53 RID: 3411
				[FieldOffset(20)]
				public int count;

				// Token: 0x04000D54 RID: 3412
				[FieldOffset(24)]
				[MarshalAs(4)]
				public bool receivedFirst;

				// Token: 0x04000D55 RID: 3413
				[FieldOffset(25)]
				[MarshalAs(4)]
				public bool receivedLast;

				// Token: 0x04000D56 RID: 3414
				[FieldOffset(28)]
				public int lastDataByte;

				// Token: 0x04000D57 RID: 3415
				[FieldOffset(32)]
				public SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.Direction direction;
			}

			// Token: 0x020000F9 RID: 249
			public static class MTCParser : Object
			{
				// Token: 0x060010CC RID: 4300 RVA: 0x0004BDCC File Offset: 0x00049FCC
				[CallerCount(0)]
				public unsafe static bool IsFullFrameTimeCode(Il2CppStructArray<byte> bytes)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeMethodInfoPtr_IsFullFrameTimeCode_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060010CD RID: 4301 RVA: 0x0004BE24 File Offset: 0x0004A024
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954503, XrefRangeEnd = 954512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static bool ParseFullFrame(Il2CppStructArray<byte> bytes)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeMethodInfoPtr_ParseFullFrame_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060010CE RID: 4302 RVA: 0x0004BE7C File Offset: 0x0004A07C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954512, XrefRangeEnd = 954551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static bool ParseQuarterFrame(Il2CppStructArray<byte> bytes)
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeMethodInfoPtr_ParseQuarterFrame_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060010CF RID: 4303 RVA: 0x0004BED4 File Offset: 0x0004A0D4
				// Note: this type is marked as 'beforefieldinit'.
				static MTCParser()
				{
					Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique>.NativeClassPtr, "MTCParser");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_FULLFRAME_LEN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr, "FULLFRAME_LEN");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_QUARTERFRAME_LEN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr, "QUARTERFRAME_LEN");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_quarterFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr, "quarterFrame");
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeMethodInfoPtr_IsFullFrameTimeCode_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr, 100665053);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeMethodInfoPtr_ParseFullFrame_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr, 100665054);
					SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeMethodInfoPtr_ParseQuarterFrame_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser>.NativeClassPtr, 100665055);
				}

				// Token: 0x060010D0 RID: 4304 RVA: 0x000024BB File Offset: 0x000006BB
				public MTCParser(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000501 RID: 1281
				// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0004BF78 File Offset: 0x0004A178
				// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0004BF96 File Offset: 0x0004A196
				public unsafe static int FULLFRAME_LEN
				{
					get
					{
						int num;
						IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_FULLFRAME_LEN, (void*)(&num));
						return num;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_FULLFRAME_LEN, (void*)(&value));
					}
				}

				// Token: 0x17000502 RID: 1282
				// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0004BFA8 File Offset: 0x0004A1A8
				// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0004BFC6 File Offset: 0x0004A1C6
				public unsafe static int QUARTERFRAME_LEN
				{
					get
					{
						int num;
						IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_QUARTERFRAME_LEN, (void*)(&num));
						return num;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_QUARTERFRAME_LEN, (void*)(&value));
					}
				}

				// Token: 0x17000503 RID: 1283
				// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0004BFD8 File Offset: 0x0004A1D8
				// (set) Token: 0x060010D6 RID: 4310 RVA: 0x0004BFF6 File Offset: 0x0004A1F6
				public unsafe static SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame quarterFrame
				{
					get
					{
						SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.QuarterFrame quarterFrame;
						IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_quarterFrame, (void*)(&quarterFrame));
						return quarterFrame;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectNPublicAbstractSealedAcOnTimtAcOnTimtUnique.MTCParser.NativeFieldInfoPtr_quarterFrame, (void*)(&value));
					}
				}

				// Token: 0x04000D58 RID: 3416
				private static readonly IntPtr NativeFieldInfoPtr_FULLFRAME_LEN;

				// Token: 0x04000D59 RID: 3417
				private static readonly IntPtr NativeFieldInfoPtr_QUARTERFRAME_LEN;

				// Token: 0x04000D5A RID: 3418
				private static readonly IntPtr NativeFieldInfoPtr_quarterFrame;

				// Token: 0x04000D5B RID: 3419
				private static readonly IntPtr NativeMethodInfoPtr_IsFullFrameTimeCode_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;

				// Token: 0x04000D5C RID: 3420
				private static readonly IntPtr NativeMethodInfoPtr_ParseFullFrame_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;

				// Token: 0x04000D5D RID: 3421
				private static readonly IntPtr NativeMethodInfoPtr_ParseQuarterFrame_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;
			}
		}

		// Token: 0x020000FA RID: 250
		[ObfuscatedName("ForieroEngine.MIDIUnified.SysEx.SysEx/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObMiUnique : Object
		{
			// Token: 0x060010D7 RID: 4311 RVA: 0x0004C008 File Offset: 0x0004A208
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObMiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060010D8 RID: 4312 RVA: 0x0004C054 File Offset: 0x0004A254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954551, XrefRangeEnd = 954560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Init_b__0_0(Il2CppStructArray<byte> bytes, int deviceId)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeMethodInfoPtr__Init_b__0_0_Internal_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060010D9 RID: 4313 RVA: 0x0004C0C0 File Offset: 0x0004A2C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObMiUnique()
			{
				Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SysEx>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr);
				SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr, "<>9");
				SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr, "<>9__0_0");
				SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr, 100665057);
				SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeMethodInfoPtr__Init_b__0_0_Internal_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>.NativeClassPtr, 100665058);
			}

			// Token: 0x060010DA RID: 4314 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedObMiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000504 RID: 1284
			// (get) Token: 0x060010DB RID: 4315 RVA: 0x0004C13C File Offset: 0x0004A33C
			// (set) Token: 0x060010DC RID: 4316 RVA: 0x0004C167 File Offset: 0x0004A367
			public unsafe static SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000505 RID: 1285
			// (get) Token: 0x060010DD RID: 4317 RVA: 0x0004C17C File Offset: 0x0004A37C
			// (set) Token: 0x060010DE RID: 4318 RVA: 0x0004C1A7 File Offset: 0x0004A3A7
			public unsafe static MidiInput.MidiBytesEventHandler __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInput.MidiBytesEventHandler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SysEx.ObjectCompilerGeneratedNPrivateSealedObMiUnique.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D5E RID: 3422
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000D5F RID: 3423
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x04000D60 RID: 3424
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000D61 RID: 3425
			private static readonly IntPtr NativeMethodInfoPtr__Init_b__0_0_Internal_Void_Il2CppStructArray_1_Byte_Int32_0;
		}
	}
}
