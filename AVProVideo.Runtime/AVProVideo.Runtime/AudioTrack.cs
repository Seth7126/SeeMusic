using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200007D RID: 125
	public class AudioTrack : TrackBase
	{
		// Token: 0x060008C8 RID: 2248 RVA: 0x0002E9F0 File Offset: 0x0002CBF0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioTrack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTrack.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0002EA3C File Offset: 0x0002CC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060607, XrefRangeEnd = 1060608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioTrack(int uid, string name, string language, bool isDefault)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(language);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDefault;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTrack.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x0002EADC File Offset: 0x0002CCDC
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0002EB2C File Offset: 0x0002CD2C
		public unsafe int Bitrate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTrack.NativeMethodInfoPtr_get_Bitrate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTrack.NativeMethodInfoPtr_set_Bitrate_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0002EB80 File Offset: 0x0002CD80
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0002EBD0 File Offset: 0x0002CDD0
		public unsafe int ChannelCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTrack.NativeMethodInfoPtr_get_ChannelCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioTrack.NativeMethodInfoPtr_set_ChannelCount_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0002EC24 File Offset: 0x0002CE24
		// Note: this type is marked as 'beforefieldinit'.
		static AudioTrack()
		{
			Il2CppClassPointerStore<AudioTrack>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "AudioTrack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr);
			AudioTrack.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, "<Bitrate>k__BackingField");
			AudioTrack.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, "<ChannelCount>k__BackingField");
			AudioTrack.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, 100664502);
			AudioTrack.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, 100664503);
			AudioTrack.NativeMethodInfoPtr_get_Bitrate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, 100664504);
			AudioTrack.NativeMethodInfoPtr_set_Bitrate_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, 100664505);
			AudioTrack.NativeMethodInfoPtr_get_ChannelCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, 100664506);
			AudioTrack.NativeMethodInfoPtr_set_ChannelCount_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioTrack>.NativeClassPtr, 100664507);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0002E998 File Offset: 0x0002CB98
		public AudioTrack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0002ECF4 File Offset: 0x0002CEF4
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x0002ED1C File Offset: 0x0002CF1C
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioTrack.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioTrack.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0002ED40 File Offset: 0x0002CF40
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0002ED68 File Offset: 0x0002CF68
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioTrack.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioTrack.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeMethodInfoPtr_get_Bitrate_Public_get_Int32_0;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr_set_Bitrate_Private_set_Void_Int32_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelCount_Public_get_Int32_0;

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeMethodInfoPtr_set_ChannelCount_Private_set_Void_Int32_0;
	}
}
