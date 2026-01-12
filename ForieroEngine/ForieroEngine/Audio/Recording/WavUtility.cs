using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using UnityEngine;

namespace ForieroEngine.Audio.Recording
{
	// Token: 0x020000E8 RID: 232
	public class WavUtility : global::Il2CppSystem.Object
	{
		// Token: 0x06000727 RID: 1831 RVA: 0x00024B18 File Offset: 0x00022D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119154, XrefRangeEnd = 1119165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip ToAudioClip(string filePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_ToAudioClip_Public_Static_AudioClip_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00024B78 File Offset: 0x00022D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119165, XrefRangeEnd = 1119204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip ToAudioClip(Il2CppStructArray<byte> fileBytes, int offsetSamples = 0, string name = "wav")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileBytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetSamples;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_ToAudioClip_Public_Static_AudioClip_Il2CppStructArray_1_Byte_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00024C04 File Offset: 0x00022E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119204, XrefRangeEnd = 1119211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Convert8BitByteArrayToAudioClipData(Il2CppStructArray<byte> source, int headerOffset, int dataSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_Convert8BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00024C88 File Offset: 0x00022E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119211, XrefRangeEnd = 1119221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Convert16BitByteArrayToAudioClipData(Il2CppStructArray<byte> source, int headerOffset, int dataSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_Convert16BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00024D0C File Offset: 0x00022F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119221, XrefRangeEnd = 1119235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Convert24BitByteArrayToAudioClipData(Il2CppStructArray<byte> source, int headerOffset, int dataSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_Convert24BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00024D90 File Offset: 0x00022F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119235, XrefRangeEnd = 1119245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Convert32BitByteArrayToAudioClipData(Il2CppStructArray<byte> source, int headerOffset, int dataSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_Convert32BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00024E14 File Offset: 0x00023014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119245, XrefRangeEnd = 1119248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromAudioClip(AudioClip audioClip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioClip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_FromAudioClip_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00024E74 File Offset: 0x00023074
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119293, RefRangeEnd = 1119294, XrefRangeStart = 1119248, XrefRangeEnd = 1119293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromAudioClip(AudioClip audioClip, out string filepath, bool saveAsFile = true, string dirname = "recordings")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioClip);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saveAsFile;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dirname);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_FromAudioClip_Public_Static_Il2CppStructArray_1_Byte_AudioClip_byref_String_Boolean_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			filepath = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr4) : null;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00024F24 File Offset: 0x00023124
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119307, RefRangeEnd = 1119308, XrefRangeStart = 1119294, XrefRangeEnd = 1119307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteFileHeader(ref MemoryStream stream, int fileSize)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fileSize;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_WriteFileHeader_Private_Static_Int32_byref_MemoryStream_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new MemoryStream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00024FB0 File Offset: 0x000231B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119334, RefRangeEnd = 1119335, XrefRangeStart = 1119308, XrefRangeEnd = 1119334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteFileFormat(ref MemoryStream stream, int channels, int sampleRate, ushort bitDepth)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitDepth;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_WriteFileFormat_Private_Static_Int32_byref_MemoryStream_Int32_Int32_UInt16_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new MemoryStream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00025064 File Offset: 0x00023264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1119370, RefRangeEnd = 1119371, XrefRangeStart = 1119335, XrefRangeEnd = 1119370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteFileData(ref MemoryStream stream, AudioClip audioClip, ushort bitDepth)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioClip);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitDepth;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_WriteFileData_Private_Static_Int32_byref_MemoryStream_AudioClip_UInt16_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new MemoryStream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00025108 File Offset: 0x00023308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119371, XrefRangeEnd = 1119385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ConvertAudioClipDataToInt16ByteArray(Il2CppStructArray<float> data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_ConvertAudioClipDataToInt16ByteArray_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00025168 File Offset: 0x00023368
		[CallerCount(0)]
		public unsafe static int WriteBytesToMemoryStream(ref MemoryStream stream, Il2CppStructArray<byte> bytes, string tag = "")
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(tag);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_WriteBytesToMemoryStream_Private_Static_Int32_byref_MemoryStream_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			stream = ((intPtr4 == 0) ? null : new MemoryStream(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00025210 File Offset: 0x00023410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119385, XrefRangeEnd = 1119394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort BitDepth(AudioClip audioClip)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioClip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_BitDepth_Public_Static_UInt16_AudioClip_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00025268 File Offset: 0x00023468
		[CallerCount(0)]
		public unsafe static int BytesPerSample(ushort bitDepth)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitDepth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_BytesPerSample_Private_Static_Int32_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000252BC File Offset: 0x000234BC
		[CallerCount(0)]
		public unsafe static int BlockSize(ushort bitDepth)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitDepth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_BlockSize_Private_Static_Int32_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00025310 File Offset: 0x00023510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1119394, XrefRangeEnd = 1119403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatCode(ushort code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr_FormatCode_Private_Static_String_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00025360 File Offset: 0x00023560
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WavUtility()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WavUtility>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavUtility.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000253AC File Offset: 0x000235AC
		// Note: this type is marked as 'beforefieldinit'.
		static WavUtility()
		{
			Il2CppClassPointerStore<WavUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Audio.Recording", "WavUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WavUtility>.NativeClassPtr);
			WavUtility.NativeFieldInfoPtr_BlockSize_16Bit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, "BlockSize_16Bit");
			WavUtility.NativeMethodInfoPtr_ToAudioClip_Public_Static_AudioClip_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664120);
			WavUtility.NativeMethodInfoPtr_ToAudioClip_Public_Static_AudioClip_Il2CppStructArray_1_Byte_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664121);
			WavUtility.NativeMethodInfoPtr_Convert8BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664122);
			WavUtility.NativeMethodInfoPtr_Convert16BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664123);
			WavUtility.NativeMethodInfoPtr_Convert24BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664124);
			WavUtility.NativeMethodInfoPtr_Convert32BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664125);
			WavUtility.NativeMethodInfoPtr_FromAudioClip_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664126);
			WavUtility.NativeMethodInfoPtr_FromAudioClip_Public_Static_Il2CppStructArray_1_Byte_AudioClip_byref_String_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664127);
			WavUtility.NativeMethodInfoPtr_WriteFileHeader_Private_Static_Int32_byref_MemoryStream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664128);
			WavUtility.NativeMethodInfoPtr_WriteFileFormat_Private_Static_Int32_byref_MemoryStream_Int32_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664129);
			WavUtility.NativeMethodInfoPtr_WriteFileData_Private_Static_Int32_byref_MemoryStream_AudioClip_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664130);
			WavUtility.NativeMethodInfoPtr_ConvertAudioClipDataToInt16ByteArray_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664131);
			WavUtility.NativeMethodInfoPtr_WriteBytesToMemoryStream_Private_Static_Int32_byref_MemoryStream_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664132);
			WavUtility.NativeMethodInfoPtr_BitDepth_Public_Static_UInt16_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664133);
			WavUtility.NativeMethodInfoPtr_BytesPerSample_Private_Static_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664134);
			WavUtility.NativeMethodInfoPtr_BlockSize_Private_Static_Int32_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664135);
			WavUtility.NativeMethodInfoPtr_FormatCode_Private_Static_String_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664136);
			WavUtility.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavUtility>.NativeClassPtr, 100664137);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00004557 File Offset: 0x00002757
		public WavUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x00025558 File Offset: 0x00023758
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x00025576 File Offset: 0x00023776
		public unsafe static int BlockSize_16Bit
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WavUtility.NativeFieldInfoPtr_BlockSize_16Bit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavUtility.NativeFieldInfoPtr_BlockSize_16Bit, (void*)(&value));
			}
		}

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeFieldInfoPtr_BlockSize_16Bit;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_ToAudioClip_Public_Static_AudioClip_String_0;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_ToAudioClip_Public_Static_AudioClip_Il2CppStructArray_1_Byte_Int32_String_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_Convert8BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_Convert16BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_Convert24BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_Convert32BitByteArrayToAudioClipData_Private_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_FromAudioClip_Public_Static_Il2CppStructArray_1_Byte_AudioClip_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_FromAudioClip_Public_Static_Il2CppStructArray_1_Byte_AudioClip_byref_String_Boolean_String_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_WriteFileHeader_Private_Static_Int32_byref_MemoryStream_Int32_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_WriteFileFormat_Private_Static_Int32_byref_MemoryStream_Int32_Int32_UInt16_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_WriteFileData_Private_Static_Int32_byref_MemoryStream_AudioClip_UInt16_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_ConvertAudioClipDataToInt16ByteArray_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Single_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_WriteBytesToMemoryStream_Private_Static_Int32_byref_MemoryStream_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_BitDepth_Public_Static_UInt16_AudioClip_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_BytesPerSample_Private_Static_Int32_UInt16_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_BlockSize_Private_Static_Int32_UInt16_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_FormatCode_Private_Static_String_UInt16_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
