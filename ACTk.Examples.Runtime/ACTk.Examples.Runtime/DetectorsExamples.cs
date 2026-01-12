using System;
using CodeStage.AntiCheat.Detectors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x0200000A RID: 10
	public class DetectorsExamples : MonoBehaviour
	{
		// Token: 0x06000091 RID: 145 RVA: 0x000041CC File Offset: 0x000023CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157319, XrefRangeEnd = 1157325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSpeedHackDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnSpeedHackDetected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004210 File Offset: 0x00002410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157325, XrefRangeEnd = 1157331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTimeCheatingDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnTimeCheatingDetected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004254 File Offset: 0x00002454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157331, XrefRangeEnd = 1157337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnInjectionDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnInjectionDetected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004298 File Offset: 0x00002498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157337, XrefRangeEnd = 1157344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnInjectionDetectedWithCause(string cause)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(cause);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnInjectionDetectedWithCause_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000042F4 File Offset: 0x000024F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157344, XrefRangeEnd = 1157350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnObscuredTypeCheatingDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnObscuredTypeCheatingDetected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004338 File Offset: 0x00002538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157350, XrefRangeEnd = 1157356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnWallHackDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnWallHackDetected_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000437C File Offset: 0x0000257C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157356, XrefRangeEnd = 1157375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTimeCheatChecked(TimeCheatingDetector.CheckResult checkResult, TimeCheatingDetector.ErrorKind errorKind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref checkResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorKind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_OnTimeCheatChecked_Public_Void_CheckResult_ErrorKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000043E4 File Offset: 0x000025E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157375, XrefRangeEnd = 1157387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004428 File Offset: 0x00002628
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpeedHackDetectorExample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_SpeedHackDetectorExample_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000446C File Offset: 0x0000266C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InjectionDetectorExample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_InjectionDetectorExample_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000044B0 File Offset: 0x000026B0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ObscuredCheatingDetectorExample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_ObscuredCheatingDetectorExample_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000044F4 File Offset: 0x000026F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TimeCheatingDetectorExample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_TimeCheatingDetectorExample_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004538 File Offset: 0x00002738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157387, XrefRangeEnd = 1157401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceTimeCheatingDetectorCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr_ForceTimeCheatingDetectorCheck_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000457C File Offset: 0x0000277C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DetectorsExamples()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DetectorsExamples.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000045C8 File Offset: 0x000027C8
		// Note: this type is marked as 'beforefieldinit'.
		static DetectorsExamples()
		{
			Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "DetectorsExamples");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr);
			DetectorsExamples.NativeFieldInfoPtr_injectionDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, "injectionDetected");
			DetectorsExamples.NativeFieldInfoPtr_speedHackDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, "speedHackDetected");
			DetectorsExamples.NativeFieldInfoPtr_wrongTimeDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, "wrongTimeDetected");
			DetectorsExamples.NativeFieldInfoPtr_timeCheatingDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, "timeCheatingDetected");
			DetectorsExamples.NativeFieldInfoPtr_obscuredTypeCheatDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, "obscuredTypeCheatDetected");
			DetectorsExamples.NativeFieldInfoPtr_wallHackCheatDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, "wallHackCheatDetected");
			DetectorsExamples.NativeMethodInfoPtr_OnSpeedHackDetected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663340);
			DetectorsExamples.NativeMethodInfoPtr_OnTimeCheatingDetected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663341);
			DetectorsExamples.NativeMethodInfoPtr_OnInjectionDetected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663342);
			DetectorsExamples.NativeMethodInfoPtr_OnInjectionDetectedWithCause_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663343);
			DetectorsExamples.NativeMethodInfoPtr_OnObscuredTypeCheatingDetected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663344);
			DetectorsExamples.NativeMethodInfoPtr_OnWallHackDetected_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663345);
			DetectorsExamples.NativeMethodInfoPtr_OnTimeCheatChecked_Public_Void_CheckResult_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663346);
			DetectorsExamples.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663347);
			DetectorsExamples.NativeMethodInfoPtr_SpeedHackDetectorExample_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663348);
			DetectorsExamples.NativeMethodInfoPtr_InjectionDetectorExample_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663349);
			DetectorsExamples.NativeMethodInfoPtr_ObscuredCheatingDetectorExample_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663350);
			DetectorsExamples.NativeMethodInfoPtr_TimeCheatingDetectorExample_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663351);
			DetectorsExamples.NativeMethodInfoPtr_ForceTimeCheatingDetectorCheck_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663352);
			DetectorsExamples.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DetectorsExamples>.NativeClassPtr, 100663353);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002448 File Offset: 0x00000648
		public DetectorsExamples(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004788 File Offset: 0x00002988
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000047B0 File Offset: 0x000029B0
		public unsafe bool injectionDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_injectionDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_injectionDetected)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000047D4 File Offset: 0x000029D4
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000047FC File Offset: 0x000029FC
		public unsafe bool speedHackDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_speedHackDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_speedHackDetected)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004820 File Offset: 0x00002A20
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004848 File Offset: 0x00002A48
		public unsafe bool wrongTimeDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_wrongTimeDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_wrongTimeDetected)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000486C File Offset: 0x00002A6C
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004894 File Offset: 0x00002A94
		public unsafe bool timeCheatingDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_timeCheatingDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_timeCheatingDetected)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000048B8 File Offset: 0x00002AB8
		// (set) Token: 0x060000AA RID: 170 RVA: 0x000048E0 File Offset: 0x00002AE0
		public unsafe bool obscuredTypeCheatDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_obscuredTypeCheatDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_obscuredTypeCheatDetected)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004904 File Offset: 0x00002B04
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000492C File Offset: 0x00002B2C
		public unsafe bool wallHackCheatDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_wallHackCheatDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DetectorsExamples.NativeFieldInfoPtr_wallHackCheatDetected)) = value;
			}
		}

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr_injectionDetected;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_speedHackDetected;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_wrongTimeDetected;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_timeCheatingDetected;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_obscuredTypeCheatDetected;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_wallHackCheatDetected;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_OnSpeedHackDetected_Public_Void_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_OnTimeCheatingDetected_Public_Void_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_OnInjectionDetected_Public_Void_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_OnInjectionDetectedWithCause_Public_Void_String_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_OnObscuredTypeCheatingDetected_Public_Void_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_OnWallHackDetected_Public_Void_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_OnTimeCheatChecked_Public_Void_CheckResult_ErrorKind_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_SpeedHackDetectorExample_Private_Void_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_InjectionDetectorExample_Private_Void_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_ObscuredCheatingDetectorExample_Private_Void_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_TimeCheatingDetectorExample_Private_Void_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_ForceTimeCheatingDetectorCheck_Internal_Void_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
