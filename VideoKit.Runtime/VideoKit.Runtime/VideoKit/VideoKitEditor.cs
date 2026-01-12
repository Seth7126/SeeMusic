using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VideoKit
{
	// Token: 0x02000018 RID: 24
	public sealed class VideoKitEditor : MonoBehaviour
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00005DB0 File Offset: 0x00003FB0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitEditor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitEditor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitEditor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005DFC File Offset: 0x00003FFC
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitEditor()
		{
			Il2CppClassPointerStore<VideoKitEditor>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit", "VideoKitEditor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitEditor>.NativeClassPtr);
			VideoKitEditor.NativeFieldInfoPtr_autoPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitEditor>.NativeClassPtr, "autoPlay");
			VideoKitEditor.NativeFieldInfoPtr_mute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitEditor>.NativeClassPtr, "mute");
			VideoKitEditor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitEditor>.NativeClassPtr, 100663373);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005DA7 File Offset: 0x00003FA7
		public VideoKitEditor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005E68 File Offset: 0x00004068
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005E90 File Offset: 0x00004090
		public unsafe bool autoPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitEditor.NativeFieldInfoPtr_autoPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitEditor.NativeFieldInfoPtr_autoPlay)) = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005EB4 File Offset: 0x000040B4
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00005EDC File Offset: 0x000040DC
		public unsafe bool mute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitEditor.NativeFieldInfoPtr_mute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitEditor.NativeFieldInfoPtr_mute)) = value;
			}
		}

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr_autoPlay;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_mute;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000019 RID: 25
		[Flags]
		public enum Capabilities
		{
			// Token: 0x040000B8 RID: 184
			Captions = 1
		}
	}
}
