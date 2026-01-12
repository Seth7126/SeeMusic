using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200001E RID: 30
	public static class OptionsAppleExtensions : Object
	{
		// Token: 0x06000332 RID: 818 RVA: 0x000106B4 File Offset: 0x0000E8B4
		[CallerCount(0)]
		public unsafe static bool GenerateMipmaps(this MediaPlayer.OptionsApple.Flags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_GenerateMipmaps_Public_Static_Boolean_Flags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00010708 File Offset: 0x0000E908
		[CallerCount(0)]
		public unsafe static MediaPlayer.OptionsApple.Flags SetGenerateMipMaps(this MediaPlayer.OptionsApple.Flags flags, bool b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_SetGenerateMipMaps_Public_Static_Flags_Flags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00010770 File Offset: 0x0000E970
		[CallerCount(0)]
		public unsafe static bool AllowExternalPlayback(this MediaPlayer.OptionsApple.Flags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_AllowExternalPlayback_Public_Static_Boolean_Flags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000107C4 File Offset: 0x0000E9C4
		[CallerCount(0)]
		public unsafe static MediaPlayer.OptionsApple.Flags SetAllowExternalPlayback(this MediaPlayer.OptionsApple.Flags flags, bool b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_SetAllowExternalPlayback_Public_Static_Flags_Flags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0001082C File Offset: 0x0000EA2C
		[CallerCount(0)]
		public unsafe static bool PlayWithoutBuffering(this MediaPlayer.OptionsApple.Flags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_PlayWithoutBuffering_Public_Static_Boolean_Flags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00010880 File Offset: 0x0000EA80
		[CallerCount(0)]
		public unsafe static MediaPlayer.OptionsApple.Flags SetPlayWithoutBuffering(this MediaPlayer.OptionsApple.Flags flags, bool b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Static_Flags_Flags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000108E8 File Offset: 0x0000EAE8
		[CallerCount(0)]
		public unsafe static bool UseSinglePlayerItem(this MediaPlayer.OptionsApple.Flags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_UseSinglePlayerItem_Public_Static_Boolean_Flags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0001093C File Offset: 0x0000EB3C
		[CallerCount(0)]
		public unsafe static MediaPlayer.OptionsApple.Flags SetUseSinglePlayerItem(this MediaPlayer.OptionsApple.Flags flags, bool b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_SetUseSinglePlayerItem_Public_Static_Flags_Flags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x000109A4 File Offset: 0x0000EBA4
		[CallerCount(0)]
		public unsafe static bool ResumePlaybackAfterAudioSessionRouteChange(this MediaPlayer.OptionsApple.Flags flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_ResumePlaybackAfterAudioSessionRouteChange_Public_Static_Boolean_Flags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x000109F8 File Offset: 0x0000EBF8
		[CallerCount(0)]
		public unsafe static MediaPlayer.OptionsApple.Flags SetResumePlaybackAfterAudioSessionRouteChange(this MediaPlayer.OptionsApple.Flags flags, bool b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAppleExtensions.NativeMethodInfoPtr_SetResumePlaybackAfterAudioSessionRouteChange_Public_Static_Flags_Flags_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00010A60 File Offset: 0x0000EC60
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsAppleExtensions()
		{
			Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "OptionsAppleExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr);
			OptionsAppleExtensions.NativeMethodInfoPtr_GenerateMipmaps_Public_Static_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663633);
			OptionsAppleExtensions.NativeMethodInfoPtr_SetGenerateMipMaps_Public_Static_Flags_Flags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663634);
			OptionsAppleExtensions.NativeMethodInfoPtr_AllowExternalPlayback_Public_Static_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663635);
			OptionsAppleExtensions.NativeMethodInfoPtr_SetAllowExternalPlayback_Public_Static_Flags_Flags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663636);
			OptionsAppleExtensions.NativeMethodInfoPtr_PlayWithoutBuffering_Public_Static_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663637);
			OptionsAppleExtensions.NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Static_Flags_Flags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663638);
			OptionsAppleExtensions.NativeMethodInfoPtr_UseSinglePlayerItem_Public_Static_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663639);
			OptionsAppleExtensions.NativeMethodInfoPtr_SetUseSinglePlayerItem_Public_Static_Flags_Flags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663640);
			OptionsAppleExtensions.NativeMethodInfoPtr_ResumePlaybackAfterAudioSessionRouteChange_Public_Static_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663641);
			OptionsAppleExtensions.NativeMethodInfoPtr_SetResumePlaybackAfterAudioSessionRouteChange_Public_Static_Flags_Flags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAppleExtensions>.NativeClassPtr, 100663642);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public OptionsAppleExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_GenerateMipmaps_Public_Static_Boolean_Flags_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_SetGenerateMipMaps_Public_Static_Flags_Flags_Boolean_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_AllowExternalPlayback_Public_Static_Boolean_Flags_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeMethodInfoPtr_SetAllowExternalPlayback_Public_Static_Flags_Flags_Boolean_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeMethodInfoPtr_PlayWithoutBuffering_Public_Static_Boolean_Flags_0;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Static_Flags_Flags_Boolean_0;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeMethodInfoPtr_UseSinglePlayerItem_Public_Static_Boolean_Flags_0;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeMethodInfoPtr_SetUseSinglePlayerItem_Public_Static_Flags_Flags_Boolean_0;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_ResumePlaybackAfterAudioSessionRouteChange_Public_Static_Boolean_Flags_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_SetResumePlaybackAfterAudioSessionRouteChange_Public_Static_Flags_Flags_Boolean_0;
	}
}
