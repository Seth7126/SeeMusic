using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000065 RID: 101
	public class WavWriter : Object
	{
		// Token: 0x060006F7 RID: 1783 RVA: 0x000213DC File Offset: 0x0001F5DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1055317, RefRangeEnd = 1055319, XrefRangeStart = 1055305, XrefRangeEnd = 1055317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WavWriter(string path, int channelCount, int sampleRate, WavWriter.SampleFormat sampleFormat = WavWriter.SampleFormat.Float32)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WavWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SampleFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00021478 File Offset: 0x0001F678
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1055323, RefRangeEnd = 1055325, XrefRangeStart = 1055319, XrefRangeEnd = 1055323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavWriter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000214BC File Offset: 0x0001F6BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1055327, RefRangeEnd = 1055330, XrefRangeStart = 1055325, XrefRangeEnd = 1055327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteInterleaved(Il2CppStructArray<float> data, int dataLength = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavWriter.NativeMethodInfoPtr_WriteInterleaved_Public_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00021528 File Offset: 0x0001F728
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1055364, RefRangeEnd = 1055366, XrefRangeStart = 1055330, XrefRangeEnd = 1055364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteHeader(int byteStreamSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref byteStreamSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavWriter.NativeMethodInfoPtr_WriteHeader_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002157C File Offset: 0x0001F77C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1055369, RefRangeEnd = 1055381, XrefRangeStart = 1055366, XrefRangeEnd = 1055369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> PackageInt(int source, int length = 2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WavWriter.NativeMethodInfoPtr_PackageInt_Private_Static_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000215E8 File Offset: 0x0001F7E8
		// Note: this type is marked as 'beforefieldinit'.
		static WavWriter()
		{
			Il2CppClassPointerStore<WavWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "WavWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WavWriter>.NativeClassPtr);
			WavWriter.NativeFieldInfoPtr_RIFF_HEADER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "RIFF_HEADER");
			WavWriter.NativeFieldInfoPtr_FORMAT_WAVE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "FORMAT_WAVE");
			WavWriter.NativeFieldInfoPtr_FORMAT_TAG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "FORMAT_TAG");
			WavWriter.NativeFieldInfoPtr_AUDIO_FORMAT_PCM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "AUDIO_FORMAT_PCM");
			WavWriter.NativeFieldInfoPtr_AUDIO_FORMAT_FLOAT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "AUDIO_FORMAT_FLOAT");
			WavWriter.NativeFieldInfoPtr_SUBCHUNK_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "SUBCHUNK_ID");
			WavWriter.NativeFieldInfoPtr_FACTCHUNK_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "FACTCHUNK_ID");
			WavWriter.NativeFieldInfoPtr_BufferDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "BufferDuration");
			WavWriter.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_stream");
			WavWriter.NativeFieldInfoPtr__outBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_outBytes");
			WavWriter.NativeFieldInfoPtr__byteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_byteCount");
			WavWriter.NativeFieldInfoPtr__byteCountTotal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_byteCountTotal");
			WavWriter.NativeFieldInfoPtr__channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_channelCount");
			WavWriter.NativeFieldInfoPtr__sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_sampleRate");
			WavWriter.NativeFieldInfoPtr__sampleFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_sampleFormat");
			WavWriter.NativeFieldInfoPtr__headerSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, "_headerSize");
			WavWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SampleFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, 100664060);
			WavWriter.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, 100664061);
			WavWriter.NativeMethodInfoPtr_WriteInterleaved_Public_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, 100664062);
			WavWriter.NativeMethodInfoPtr_WriteHeader_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, 100664063);
			WavWriter.NativeMethodInfoPtr_PackageInt_Private_Static_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WavWriter>.NativeClassPtr, 100664064);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0000714F File Offset: 0x0000534F
		public WavWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x000217BC File Offset: 0x0001F9BC
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x000217E7 File Offset: 0x0001F9E7
		public unsafe static Il2CppStructArray<byte> RIFF_HEADER
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_RIFF_HEADER, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_RIFF_HEADER, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000217FC File Offset: 0x0001F9FC
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x00021827 File Offset: 0x0001FA27
		public unsafe static Il2CppStructArray<byte> FORMAT_WAVE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_FORMAT_WAVE, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_FORMAT_WAVE, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0002183C File Offset: 0x0001FA3C
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x00021867 File Offset: 0x0001FA67
		public unsafe static Il2CppStructArray<byte> FORMAT_TAG
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_FORMAT_TAG, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_FORMAT_TAG, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0002187C File Offset: 0x0001FA7C
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x000218A7 File Offset: 0x0001FAA7
		public unsafe static Il2CppStructArray<byte> AUDIO_FORMAT_PCM
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_AUDIO_FORMAT_PCM, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_AUDIO_FORMAT_PCM, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000218BC File Offset: 0x0001FABC
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x000218E7 File Offset: 0x0001FAE7
		public unsafe static Il2CppStructArray<byte> AUDIO_FORMAT_FLOAT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_AUDIO_FORMAT_FLOAT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_AUDIO_FORMAT_FLOAT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000218FC File Offset: 0x0001FAFC
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x00021927 File Offset: 0x0001FB27
		public unsafe static Il2CppStructArray<byte> SUBCHUNK_ID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_SUBCHUNK_ID, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_SUBCHUNK_ID, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0002193C File Offset: 0x0001FB3C
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x00021967 File Offset: 0x0001FB67
		public unsafe static Il2CppStructArray<byte> FACTCHUNK_ID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_FACTCHUNK_ID, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_FACTCHUNK_ID, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0002197C File Offset: 0x0001FB7C
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x0002199A File Offset: 0x0001FB9A
		public unsafe static int BufferDuration
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WavWriter.NativeFieldInfoPtr_BufferDuration, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WavWriter.NativeFieldInfoPtr_BufferDuration, (void*)(&value));
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000219AC File Offset: 0x0001FBAC
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x000219E0 File Offset: 0x0001FBE0
		public unsafe FileStream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00021A08 File Offset: 0x0001FC08
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00021A3C File Offset: 0x0001FC3C
		public unsafe Il2CppStructArray<byte> _outBytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__outBytes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__outBytes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00021A64 File Offset: 0x0001FC64
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00021A8C File Offset: 0x0001FC8C
		public unsafe int _byteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__byteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__byteCount)) = value;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00021AB0 File Offset: 0x0001FCB0
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		public unsafe int _byteCountTotal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__byteCountTotal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__byteCountTotal)) = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00021AFC File Offset: 0x0001FCFC
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00021B24 File Offset: 0x0001FD24
		public unsafe int _channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__channelCount)) = value;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00021B48 File Offset: 0x0001FD48
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00021B70 File Offset: 0x0001FD70
		public unsafe int _sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__sampleRate)) = value;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00021B94 File Offset: 0x0001FD94
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00021BBC File Offset: 0x0001FDBC
		public unsafe WavWriter.SampleFormat _sampleFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__sampleFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__sampleFormat)) = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00021BE0 File Offset: 0x0001FDE0
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00021C08 File Offset: 0x0001FE08
		public unsafe int _headerSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__headerSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WavWriter.NativeFieldInfoPtr__headerSize)) = value;
			}
		}

		// Token: 0x040005AD RID: 1453
		private static readonly IntPtr NativeFieldInfoPtr_RIFF_HEADER;

		// Token: 0x040005AE RID: 1454
		private static readonly IntPtr NativeFieldInfoPtr_FORMAT_WAVE;

		// Token: 0x040005AF RID: 1455
		private static readonly IntPtr NativeFieldInfoPtr_FORMAT_TAG;

		// Token: 0x040005B0 RID: 1456
		private static readonly IntPtr NativeFieldInfoPtr_AUDIO_FORMAT_PCM;

		// Token: 0x040005B1 RID: 1457
		private static readonly IntPtr NativeFieldInfoPtr_AUDIO_FORMAT_FLOAT;

		// Token: 0x040005B2 RID: 1458
		private static readonly IntPtr NativeFieldInfoPtr_SUBCHUNK_ID;

		// Token: 0x040005B3 RID: 1459
		private static readonly IntPtr NativeFieldInfoPtr_FACTCHUNK_ID;

		// Token: 0x040005B4 RID: 1460
		private static readonly IntPtr NativeFieldInfoPtr_BufferDuration;

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeFieldInfoPtr__outBytes;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeFieldInfoPtr__byteCount;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeFieldInfoPtr__byteCountTotal;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeFieldInfoPtr__channelCount;

		// Token: 0x040005BA RID: 1466
		private static readonly IntPtr NativeFieldInfoPtr__sampleRate;

		// Token: 0x040005BB RID: 1467
		private static readonly IntPtr NativeFieldInfoPtr__sampleFormat;

		// Token: 0x040005BC RID: 1468
		private static readonly IntPtr NativeFieldInfoPtr__headerSize;

		// Token: 0x040005BD RID: 1469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_Int32_SampleFormat_0;

		// Token: 0x040005BE RID: 1470
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeMethodInfoPtr_WriteInterleaved_Public_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeMethodInfoPtr_WriteHeader_Public_Void_Int32_0;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr_PackageInt_Private_Static_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x02000066 RID: 102
		public enum SampleFormat
		{
			// Token: 0x040005C3 RID: 1475
			PCM16 = 2,
			// Token: 0x040005C4 RID: 1476
			Float32 = 4
		}
	}
}
