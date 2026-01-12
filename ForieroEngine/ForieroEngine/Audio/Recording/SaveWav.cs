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
	// Token: 0x020000E6 RID: 230
	public static class SaveWav : global::Il2CppSystem.Object
	{
		// Token: 0x06000713 RID: 1811 RVA: 0x000242D0 File Offset: 0x000224D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118850, XrefRangeEnd = 1118878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetWavBytes(AudioClip clip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_GetWavBytes_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00024330 File Offset: 0x00022530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118878, XrefRangeEnd = 1118910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip TrimSilence(AudioClip clip, float min)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_AudioClip_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000243A4 File Offset: 0x000225A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118910, XrefRangeEnd = 1118929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0002443C File Offset: 0x0002263C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118929, XrefRangeEnd = 1118948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip TrimSilence(List<float> samples, float min, int channels, int hz, bool stream)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hz;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000244E8 File Offset: 0x000226E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118948, XrefRangeEnd = 1118952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemoryStream CreateEmpty()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_CreateEmpty_Private_Static_MemoryStream_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr3) : null;
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00024530 File Offset: 0x00022730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118952, XrefRangeEnd = 1118968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertAndWrite(MemoryStream memStream, AudioClip clip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_ConvertAndWrite_Private_Static_Void_MemoryStream_AudioClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00024594 File Offset: 0x00022794
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119006, RefRangeEnd = 1119007, XrefRangeStart = 1118968, XrefRangeEnd = 1119006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteHeader(MemoryStream memStream, AudioClip clip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SaveWav.NativeMethodInfoPtr_WriteHeader_Private_Static_Void_MemoryStream_AudioClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000245F8 File Offset: 0x000227F8
		// Note: this type is marked as 'beforefieldinit'.
		static SaveWav()
		{
			Il2CppClassPointerStore<SaveWav>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Audio.Recording", "SaveWav");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SaveWav>.NativeClassPtr);
			SaveWav.NativeFieldInfoPtr_HEADER_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, "HEADER_SIZE");
			SaveWav.NativeMethodInfoPtr_GetWavBytes_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664106);
			SaveWav.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664107);
			SaveWav.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664108);
			SaveWav.NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664109);
			SaveWav.NativeMethodInfoPtr_CreateEmpty_Private_Static_MemoryStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664110);
			SaveWav.NativeMethodInfoPtr_ConvertAndWrite_Private_Static_Void_MemoryStream_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664111);
			SaveWav.NativeMethodInfoPtr_WriteHeader_Private_Static_Void_MemoryStream_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SaveWav>.NativeClassPtr, 100664112);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00004557 File Offset: 0x00002757
		public SaveWav(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x000246C8 File Offset: 0x000228C8
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x000246E6 File Offset: 0x000228E6
		public unsafe static int HEADER_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SaveWav.NativeFieldInfoPtr_HEADER_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SaveWav.NativeFieldInfoPtr_HEADER_SIZE, (void*)(&value));
			}
		}

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr_HEADER_SIZE;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_GetWavBytes_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_AudioClip_Single_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_TrimSilence_Public_Static_AudioClip_List_1_Single_Single_Int32_Int32_Boolean_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_CreateEmpty_Private_Static_MemoryStream_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_ConvertAndWrite_Private_Static_Void_MemoryStream_AudioClip_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_WriteHeader_Private_Static_Void_MemoryStream_AudioClip_0;
	}
}
