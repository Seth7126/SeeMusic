using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200007C RID: 124
	public class VideoTrack : TrackBase
	{
		// Token: 0x060008C0 RID: 2240 RVA: 0x0002E774 File Offset: 0x0002C974
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoTrack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoTrack.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002E7C0 File Offset: 0x0002C9C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060606, XrefRangeEnd = 1060607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoTrack(int uid, string name, string language, bool isDefault)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoTrack.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x0002E860 File Offset: 0x0002CA60
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x0002E8B0 File Offset: 0x0002CAB0
		public unsafe int Bitrate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoTrack.NativeMethodInfoPtr_get_Bitrate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoTrack.NativeMethodInfoPtr_set_Bitrate_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002E904 File Offset: 0x0002CB04
		// Note: this type is marked as 'beforefieldinit'.
		static VideoTrack()
		{
			Il2CppClassPointerStore<VideoTrack>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "VideoTrack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr);
			VideoTrack.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr, "<Bitrate>k__BackingField");
			VideoTrack.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr, 100664498);
			VideoTrack.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr, 100664499);
			VideoTrack.NativeMethodInfoPtr_get_Bitrate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr, 100664500);
			VideoTrack.NativeMethodInfoPtr_set_Bitrate_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoTrack>.NativeClassPtr, 100664501);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002E998 File Offset: 0x0002CB98
		public VideoTrack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0002E9A4 File Offset: 0x0002CBA4
		// (set) Token: 0x060008C7 RID: 2247 RVA: 0x0002E9CC File Offset: 0x0002CBCC
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoTrack.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoTrack.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_Boolean_0;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeMethodInfoPtr_get_Bitrate_Public_get_Int32_0;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeMethodInfoPtr_set_Bitrate_Public_set_Void_Int32_0;
	}
}
