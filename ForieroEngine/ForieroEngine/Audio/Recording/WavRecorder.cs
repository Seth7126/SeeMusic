using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using UnityEngine;

namespace ForieroEngine.Audio.Recording
{
	// Token: 0x020000E7 RID: 231
	public static class WavRecorder : global::Il2CppSystem.Object
	{
		// Token: 0x0600071E RID: 1822 RVA: 0x000246F8 File Offset: 0x000228F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1119021, RefRangeEnd = 1119024, XrefRangeStart = 1119007, XrefRangeEnd = 1119021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConverAndWrite(this FileStream fileStream, Il2CppStructArray<float> samples)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(samples);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_ConverAndWrite_Public_Static_Void_FileStream_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0002475C File Offset: 0x0002295C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1119024, RefRangeEnd = 1119026, XrefRangeStart = 1119024, XrefRangeEnd = 1119024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareHeader(this FileStream fileStream, int headerSize = 44)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_PrepareHeader_Public_Static_Void_FileStream_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000247BC File Offset: 0x000229BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1119051, RefRangeEnd = 1119054, XrefRangeStart = 1119026, XrefRangeEnd = 1119051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteHeader(this FileStream fileStream, int outputRate = 44100, int headerSize = 44)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_WriteHeader_Public_Static_Void_FileStream_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0002482C File Offset: 0x00022A2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119082, RefRangeEnd = 1119083, XrefRangeStart = 1119054, XrefRangeEnd = 1119082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteHeader(this FileStream fileStream, AudioClip clip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_WriteHeader_Public_Static_Void_FileStream_AudioClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00024890 File Offset: 0x00022A90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119115, RefRangeEnd = 1119116, XrefRangeStart = 1119083, XrefRangeEnd = 1119115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip TrimSilence(this AudioClip clip, float min)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_AudioClip_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00024904 File Offset: 0x00022B04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119116, XrefRangeEnd = 1119135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hz;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002499C File Offset: 0x00022B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119135, XrefRangeEnd = 1119154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz, bool _3D, bool stream)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hz;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _3D;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavRecorder.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00024A5C File Offset: 0x00022C5C
		// Note: this type is marked as 'beforefieldinit'.
		static WavRecorder()
		{
			Il2CppClassPointerStore<WavRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Audio.Recording", "WavRecorder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr);
			WavRecorder.NativeMethodInfoPtr_ConverAndWrite_Public_Static_Void_FileStream_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664113);
			WavRecorder.NativeMethodInfoPtr_PrepareHeader_Public_Static_Void_FileStream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664114);
			WavRecorder.NativeMethodInfoPtr_WriteHeader_Public_Static_Void_FileStream_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664115);
			WavRecorder.NativeMethodInfoPtr_WriteHeader_Public_Static_Void_FileStream_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664116);
			WavRecorder.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664117);
			WavRecorder.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664118);
			WavRecorder.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavRecorder>.NativeClassPtr, 100664119);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00004557 File Offset: 0x00002757
		public WavRecorder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_ConverAndWrite_Public_Static_Void_FileStream_Il2CppStructArray_1_Single_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_PrepareHeader_Public_Static_Void_FileStream_Int32_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_WriteHeader_Public_Static_Void_FileStream_Int32_Int32_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_WriteHeader_Public_Static_Void_FileStream_AudioClip_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_AudioClip_Single_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_Boolean_Boolean_0;
	}
}
