using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000009 RID: 9
	public class MediaPlayer : MonoBehaviour
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005DC0 File Offset: 0x00003FC0
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005E10 File Offset: 0x00004010
		public unsafe MediaSource MediaSource
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_MediaSource_Public_get_MediaSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_MediaSource_Internal_set_Void_MediaSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005E64 File Offset: 0x00004064
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005EBC File Offset: 0x000040BC
		public unsafe MediaReference MediaReference
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_MediaReference_Public_get_MediaReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_MediaReference_Internal_set_Void_MediaReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005F18 File Offset: 0x00004118
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00005F70 File Offset: 0x00004170
		public unsafe MediaPath MediaPath
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_MediaPath_Public_get_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_MediaPath_Internal_set_Void_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005FCC File Offset: 0x000041CC
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000601C File Offset: 0x0000421C
		public unsafe MediaHints FallbackMediaHints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_FallbackMediaHints_Public_get_MediaHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_FallbackMediaHints_Public_set_Void_MediaHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00006070 File Offset: 0x00004270
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000060C0 File Offset: 0x000042C0
		public unsafe bool AutoOpen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AutoOpen_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AutoOpen_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00006114 File Offset: 0x00004314
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006164 File Offset: 0x00004364
		public unsafe bool AutoStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AutoStart_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AutoStart_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000061B8 File Offset: 0x000043B8
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00006208 File Offset: 0x00004408
		public unsafe bool Loop
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056050, XrefRangeEnd = 1056053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_Loop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056053, XrefRangeEnd = 1056056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_Loop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000625C File Offset: 0x0000445C
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000062B8 File Offset: 0x000044B8
		public unsafe virtual float AudioVolume
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056056, XrefRangeEnd = 1056059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_AudioVolume_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056059, XrefRangeEnd = 1056063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_set_AudioVolume_Public_Virtual_New_set_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006318 File Offset: 0x00004518
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006368 File Offset: 0x00004568
		public unsafe float AudioBalance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056063, XrefRangeEnd = 1056066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioBalance_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056066, XrefRangeEnd = 1056069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioBalance_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000063BC File Offset: 0x000045BC
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006418 File Offset: 0x00004618
		public unsafe virtual bool AudioMuted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056069, XrefRangeEnd = 1056072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_AudioMuted_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056072, XrefRangeEnd = 1056075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_set_AudioMuted_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006478 File Offset: 0x00004678
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000064D0 File Offset: 0x000046D0
		public unsafe AudioSource AudioSource
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioSource_Public_get_AudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioSource_Internal_set_Void_AudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000652C File Offset: 0x0000472C
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000657C File Offset: 0x0000477C
		public unsafe float PlaybackRate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056075, XrefRangeEnd = 1056078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlaybackRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056078, XrefRangeEnd = 1056081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_PlaybackRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000065D0 File Offset: 0x000047D0
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006620 File Offset: 0x00004820
		public unsafe bool UseResampler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_UseResampler_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_UseResampler_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006674 File Offset: 0x00004874
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000066C4 File Offset: 0x000048C4
		public unsafe Resampler.ResampleMode ResampleMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_ResampleMode_Public_get_ResampleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 54229, RefRangeEnd = 54245, XrefRangeStart = 54229, XrefRangeEnd = 54245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_ResampleMode_Public_set_Void_ResampleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006718 File Offset: 0x00004918
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00006768 File Offset: 0x00004968
		public unsafe int ResampleBufferSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_ResampleBufferSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 54245, RefRangeEnd = 54250, XrefRangeStart = 54245, XrefRangeEnd = 54250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_ResampleBufferSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000067BC File Offset: 0x000049BC
		public unsafe Resampler FrameResampler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_FrameResampler_Public_get_Resampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Resampler>(intPtr3) : null;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006814 File Offset: 0x00004A14
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00006864 File Offset: 0x00004A64
		public unsafe VideoMapping VideoLayoutMapping
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_VideoLayoutMapping_Public_get_VideoMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_VideoLayoutMapping_Public_set_Void_VideoMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000068B8 File Offset: 0x00004AB8
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00006908 File Offset: 0x00004B08
		public unsafe FilterMode TextureFilterMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056081, XrefRangeEnd = 1056082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_TextureFilterMode_Public_get_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056082, XrefRangeEnd = 1056085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_TextureFilterMode_Public_set_Void_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000695C File Offset: 0x00004B5C
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x000069AC File Offset: 0x00004BAC
		public unsafe TextureWrapMode TextureWrapMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056085, XrefRangeEnd = 1056086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_TextureWrapMode_Public_get_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056086, XrefRangeEnd = 1056089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_TextureWrapMode_Public_set_Void_TextureWrapMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00006A00 File Offset: 0x00004C00
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00006A50 File Offset: 0x00004C50
		public unsafe int TextureAnisoLevel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056089, XrefRangeEnd = 1056090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_TextureAnisoLevel_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056090, XrefRangeEnd = 1056093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_TextureAnisoLevel_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00006AA4 File Offset: 0x00004CA4
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00006AF4 File Offset: 0x00004CF4
		public unsafe bool SideloadSubtitles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_SideloadSubtitles_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_SideloadSubtitles_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00006B48 File Offset: 0x00004D48
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public unsafe MediaPath SubtitlePath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_SubtitlePath_Public_get_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_SubtitlePath_Public_set_Void_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006C58 File Offset: 0x00004E58
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006BFC File Offset: 0x00004DFC
		public unsafe Transform AudioHeadTransform
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioHeadTransform_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioHeadTransform_Public_set_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00006CB0 File Offset: 0x00004EB0
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00006D00 File Offset: 0x00004F00
		public unsafe bool AudioFocusEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioFocusEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioFocusEnabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00006D54 File Offset: 0x00004F54
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00006DAC File Offset: 0x00004FAC
		public unsafe Transform AudioFocusTransform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioFocusTransform_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioFocusTransform_Public_set_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006E08 File Offset: 0x00005008
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00006E58 File Offset: 0x00005058
		public unsafe float AudioFocusWidthDegrees
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioFocusWidthDegrees_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioFocusWidthDegrees_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00006EAC File Offset: 0x000050AC
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00006EFC File Offset: 0x000050FC
		public unsafe float AudioFocusOffLevelDB
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_AudioFocusOffLevelDB_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_AudioFocusOffLevelDB_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00006F50 File Offset: 0x00005150
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006FA8 File Offset: 0x000051A8
		public unsafe HttpHeaderData HttpHeaders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_HttpHeaders_Public_get_HttpHeaderData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HttpHeaderData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_HttpHeaders_Public_set_Void_HttpHeaderData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00007004 File Offset: 0x00005204
		// (set) Token: 0x0600010B RID: 267 RVA: 0x0000705C File Offset: 0x0000525C
		public unsafe KeyAuthData KeyAuth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_KeyAuth_Public_get_KeyAuthData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<KeyAuthData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_KeyAuth_Public_set_Void_KeyAuthData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000070B8 File Offset: 0x000052B8
		public unsafe MediaPlayerEvent Events
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 1056107, RefRangeEnd = 1056127, XrefRangeStart = 1056093, XrefRangeEnd = 1056107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_Events_Public_get_MediaPlayerEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayerEvent>(intPtr3) : null;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00007110 File Offset: 0x00005310
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00007160 File Offset: 0x00005360
		public unsafe int EventMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_EventMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_EventMask_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000071B4 File Offset: 0x000053B4
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00007204 File Offset: 0x00005404
		public unsafe bool PauseMediaOnAppPause
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PauseMediaOnAppPause_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_PauseMediaOnAppPause_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00007258 File Offset: 0x00005458
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000072A8 File Offset: 0x000054A8
		public unsafe bool PlayMediaOnAppUnpause
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlayMediaOnAppUnpause_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_PlayMediaOnAppUnpause_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000072FC File Offset: 0x000054FC
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000734C File Offset: 0x0000554C
		public unsafe bool Persistent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_Persistent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_Persistent_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000073A0 File Offset: 0x000055A0
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000073F0 File Offset: 0x000055F0
		public unsafe FileFormat ForceFileFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_ForceFileFormat_Public_get_FileFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_set_ForceFileFormat_Public_set_Void_FileFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00007444 File Offset: 0x00005644
		public unsafe virtual IMediaInfo Info
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_Info_Public_Virtual_New_get_IMediaInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaInfo>(intPtr3) : null;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000074A8 File Offset: 0x000056A8
		public unsafe virtual IMediaControl Control
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_Control_Public_Virtual_New_get_IMediaControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaControl>(intPtr3) : null;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000750C File Offset: 0x0000570C
		public unsafe virtual IMediaPlayer Player
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_Player_Public_Virtual_New_get_IMediaPlayer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaPlayer>(intPtr3) : null;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007570 File Offset: 0x00005770
		public unsafe virtual ITextureProducer TextureProducer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_TextureProducer_Public_Virtual_New_get_ITextureProducer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextureProducer>(intPtr3) : null;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000075D4 File Offset: 0x000057D4
		public unsafe virtual IMediaSubtitles Subtitles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_Subtitles_Public_Virtual_New_get_IMediaSubtitles_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaSubtitles>(intPtr3) : null;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00007638 File Offset: 0x00005838
		public unsafe virtual IVideoTracks VideoTracks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_VideoTracks_Public_Virtual_New_get_IVideoTracks_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVideoTracks>(intPtr3) : null;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000769C File Offset: 0x0000589C
		public unsafe virtual IAudioTracks AudioTracks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_AudioTracks_Public_Virtual_New_get_IAudioTracks_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioTracks>(intPtr3) : null;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00007700 File Offset: 0x00005900
		public unsafe virtual ITextTracks TextTracks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_TextTracks_Public_Virtual_New_get_ITextTracks_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextTracks>(intPtr3) : null;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00007764 File Offset: 0x00005964
		public unsafe virtual IMediaCache Cache
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_Cache_Public_Virtual_New_get_IMediaCache_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaCache>(intPtr3) : null;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000120 RID: 288 RVA: 0x000077C8 File Offset: 0x000059C8
		public unsafe virtual IBufferedDisplay BufferedDisplay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_get_BufferedDisplay_Public_Virtual_New_get_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IBufferedDisplay>(intPtr3) : null;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000782C File Offset: 0x00005A2C
		public unsafe bool MediaOpened
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_MediaOpened_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000787C File Offset: 0x00005A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056127, XrefRangeEnd = 1056132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000078C0 File Offset: 0x00005AC0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1056214, RefRangeEnd = 1056220, XrefRangeStart = 1056132, XrefRangeEnd = 1056214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialise()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_Initialise_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007904 File Offset: 0x00005B04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056220, XrefRangeEnd = 1056227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007948 File Offset: 0x00005B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056227, XrefRangeEnd = 1056228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenMedia(MediaPath path, bool autoPlay = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoPlay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaPath_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000079C4 File Offset: 0x00005BC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1056232, RefRangeEnd = 1056234, XrefRangeStart = 1056228, XrefRangeEnd = 1056232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenMedia(MediaPathType pathType, string path, bool autoPlay = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pathType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoPlay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaPathType_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007A54 File Offset: 0x00005C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056234, XrefRangeEnd = 1056237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenMedia(MediaReference mediaReference, bool autoPlay = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaReference);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoPlay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaReference_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00007AD0 File Offset: 0x00005CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056237, XrefRangeEnd = 1056239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenMedia(bool autoPlay = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref autoPlay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007B34 File Offset: 0x00005D34
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1056274, RefRangeEnd = 1056278, XrefRangeStart = 1056239, XrefRangeEnd = 1056274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InternalOpenMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_InternalOpenMedia_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007B84 File Offset: 0x00005D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056278, XrefRangeEnd = 1056283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLoadOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_SetLoadOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00007BC8 File Offset: 0x00005DC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1056296, RefRangeEnd = 1056298, XrefRangeStart = 1056283, XrefRangeEnd = 1056296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPlaybackOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_SetPlaybackOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00007C0C File Offset: 0x00005E0C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1056310, RefRangeEnd = 1056320, XrefRangeStart = 1056298, XrefRangeEnd = 1056310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007C50 File Offset: 0x00005E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056320, XrefRangeEnd = 1056327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RewindPrerollPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_RewindPrerollPause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00007C94 File Offset: 0x00005E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056327, XrefRangeEnd = 1056332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007CE4 File Offset: 0x00005EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056332, XrefRangeEnd = 1056337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007D34 File Offset: 0x00005F34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1056340, RefRangeEnd = 1056345, XrefRangeStart = 1056337, XrefRangeEnd = 1056340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007D78 File Offset: 0x00005F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056345, XrefRangeEnd = 1056348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rewind(bool pause)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pause;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_Rewind_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007DCC File Offset: 0x00005FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056348, XrefRangeEnd = 1056353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SeekToLiveTime(double offset = 0.0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_SeekToLiveTime_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007E20 File Offset: 0x00006020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056390, RefRangeEnd = 1056391, XrefRangeStart = 1056353, XrefRangeEnd = 1056390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_Update_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007E70 File Offset: 0x00006070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056391, XrefRangeEnd = 1056403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00007EB4 File Offset: 0x000060B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056403, XrefRangeEnd = 1056412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateResampler()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UpdateResampler_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007EF8 File Offset: 0x000060F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056412, XrefRangeEnd = 1056416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007F3C File Offset: 0x0000613C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056416, XrefRangeEnd = 1056421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007F80 File Offset: 0x00006180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056421, XrefRangeEnd = 1056439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007FD0 File Offset: 0x000061D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056439, XrefRangeEnd = 1056444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceDispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ForceDispose_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008014 File Offset: 0x00006214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056444, XrefRangeEnd = 1056453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AllPlayersDispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_AllPlayersDispose_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008048 File Offset: 0x00006248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056453, XrefRangeEnd = 1056479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000808C File Offset: 0x0000628C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1056486, RefRangeEnd = 1056491, XrefRangeStart = 1056479, XrefRangeEnd = 1056486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRenderCoroutine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_StartRenderCoroutine_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000080D0 File Offset: 0x000062D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056491, XrefRangeEnd = 1056493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRenderCoroutine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_StopRenderCoroutine_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00008114 File Offset: 0x00006314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056493, XrefRangeEnd = 1056498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator FinalRenderCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000816C File Offset: 0x0000636C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Platform GetPlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetPlatform_Public_Static_Platform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000081B0 File Offset: 0x000063B0
		[CallerCount(0)]
		public unsafe MediaPlayer.PlatformOptions GetCurrentPlatformOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetCurrentPlatformOptions_Public_PlatformOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.PlatformOptions>(intPtr3) : null;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00008208 File Offset: 0x00006408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056498, XrefRangeEnd = 1056502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPlatformVideoApiString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetPlatformVideoApiString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00008254 File Offset: 0x00006454
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetPlatformFileOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetPlatformFileOffset_Private_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000082A4 File Offset: 0x000064A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056502, XrefRangeEnd = 1056509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetPlatformHttpHeadersAsString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetPlatformHttpHeadersAsString_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000082F0 File Offset: 0x000064F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056509, XrefRangeEnd = 1056575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetResolvedFilePath(string filePath, MediaPathType fileLocation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fileLocation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetResolvedFilePath_Private_String_String_MediaPathType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00008368 File Offset: 0x00006568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056575, XrefRangeEnd = 1056594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BaseMediaPlayer CreateMediaPlayer(MediaPlayer.OptionsWindows options)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_CreateMediaPlayer_Private_Static_BaseMediaPlayer_OptionsWindows_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseMediaPlayer>(intPtr3) : null;
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000083C8 File Offset: 0x000065C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056594, XrefRangeEnd = 1056598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BaseMediaPlayer CreateMediaPlayerNull()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_CreateMediaPlayerNull_Private_Static_BaseMediaPlayer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseMediaPlayer>(intPtr3) : null;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00008410 File Offset: 0x00006610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056598, XrefRangeEnd = 1056621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual BaseMediaPlayer CreateMediaPlayer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.NativeMethodInfoPtr_CreateMediaPlayer_Public_Virtual_New_BaseMediaPlayer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseMediaPlayer>(intPtr3) : null;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008474 File Offset: 0x00006674
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056637, RefRangeEnd = 1056638, XrefRangeStart = 1056621, XrefRangeEnd = 1056637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAudioFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UpdateAudioFocus_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000084B8 File Offset: 0x000066B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056638, XrefRangeEnd = 1056648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAudioHeadTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UpdateAudioHeadTransform_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000084FC File Offset: 0x000066FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056685, RefRangeEnd = 1056686, XrefRangeStart = 1056648, XrefRangeEnd = 1056685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateErrors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UpdateErrors_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00008540 File Offset: 0x00006740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056687, RefRangeEnd = 1056688, XrefRangeStart = 1056686, XrefRangeEnd = 1056687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsUsingAndroidOESPath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_IsUsingAndroidOESPath_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008590 File Offset: 0x00006790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056688, XrefRangeEnd = 1056728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFrameToPng()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_SaveFrameToPng_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000085D4 File Offset: 0x000067D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056728, XrefRangeEnd = 1056775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveFrameToExr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_SaveFrameToExr_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00008618 File Offset: 0x00006818
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationFocus(bool focusStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focusStatus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000866C File Offset: 0x0000686C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationPause(bool pauseStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseStatus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000086C0 File Offset: 0x000068C0
		[CallerCount(0)]
		public unsafe void ResetEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ResetEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00008704 File Offset: 0x00006904
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1056797, RefRangeEnd = 1056799, XrefRangeStart = 1056775, XrefRangeEnd = 1056797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAndClearStartedAndFinishedEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_CheckAndClearStartedAndFinishedEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00008748 File Offset: 0x00006948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056799, XrefRangeEnd = 1056803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleOneShotEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_HandleOneShotEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000878C File Offset: 0x0000698C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1056826, RefRangeEnd = 1056828, XrefRangeStart = 1056803, XrefRangeEnd = 1056826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleRecurringEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_HandleRecurringEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000087D0 File Offset: 0x000069D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056828, XrefRangeEnd = 1056836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UpdateEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00008814 File Offset: 0x00006A14
		[CallerCount(0)]
		public unsafe bool IsHandleEvent(MediaPlayerEvent.EventType eventType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_IsHandleEvent_Protected_Boolean_EventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00008878 File Offset: 0x00006A78
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1056840, RefRangeEnd = 1056859, XrefRangeStart = 1056836, XrefRangeEnd = 1056840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FireEventIfPossible(MediaPlayerEvent.EventType eventType, bool hasFired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasFired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_FireEventIfPossible_Private_Boolean_EventType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000088F0 File Offset: 0x00006AF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056867, RefRangeEnd = 1056868, XrefRangeStart = 1056859, XrefRangeEnd = 1056867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanFireEvent(MediaPlayerEvent.EventType et, bool hasFired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref et;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasFired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_CanFireEvent_Private_Boolean_EventType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00008968 File Offset: 0x00006B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056868, XrefRangeEnd = 1056889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ForceWaitForNewFrame(int lastFrameCount, float timeoutMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lastFrameCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeoutMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ForceWaitForNewFrame_Private_Boolean_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000089E0 File Offset: 0x00006BE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056910, RefRangeEnd = 1056911, XrefRangeStart = 1056889, XrefRangeEnd = 1056910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Camera GetDummyCamera()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_GetDummyCamera_Private_Static_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00008A28 File Offset: 0x00006C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056911, XrefRangeEnd = 1056918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator ExtractFrameCoroutine(Texture2D target, MediaPlayer.ProcessExtractedFrame callback, double timeSeconds = -1.0, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeSeconds;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accurateSeek;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeoutMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeThresholdMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ExtractFrameCoroutine_Private_IEnumerator_Texture2D_ProcessExtractedFrame_Double_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00008AFC File Offset: 0x00006CFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056918, XrefRangeEnd = 1056927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExtractFrameAsync(Texture2D target, MediaPlayer.ProcessExtractedFrame callback, double timeSeconds = -1.0, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeSeconds;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accurateSeek;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeoutMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeThresholdMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ExtractFrameAsync_Public_Void_Texture2D_ProcessExtractedFrame_Double_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00008BBC File Offset: 0x00006DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056927, XrefRangeEnd = 1056943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture2D ExtractFrame(Texture2D target, double timeSeconds = -1.0, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeSeconds;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accurateSeek;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeoutMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeThresholdMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ExtractFrame_Public_Texture2D_Texture2D_Double_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00008C78 File Offset: 0x00006E78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1056949, RefRangeEnd = 1056951, XrefRangeStart = 1056943, XrefRangeEnd = 1056949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture ExtractFrame(double timeSeconds = -1.0, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSeconds;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accurateSeek;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeoutMs;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeThresholdMs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_ExtractFrame_Private_Texture_Double_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00008D1C File Offset: 0x00006F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056951, XrefRangeEnd = 1056961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenMediaFromBuffer(Il2CppStructArray<byte> buffer, bool autoPlay = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoPlay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Boolean_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00008D98 File Offset: 0x00006F98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056961, XrefRangeEnd = 1056971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartOpenChunkedMediaFromBuffer(ulong length, bool autoPlay = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoPlay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_StartOpenChunkedMediaFromBuffer_Public_Boolean_UInt64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00008E10 File Offset: 0x00007010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056971, XrefRangeEnd = 1056972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddChunkToVideoBuffer(Il2CppStructArray<byte> chunk, ulong offset, ulong chunkSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chunkSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_AddChunkToVideoBuffer_Public_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00008EA0 File Offset: 0x000070A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056972, XrefRangeEnd = 1056973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EndOpenChunkedVideoFromBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_EndOpenChunkedVideoFromBuffer_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00008EF0 File Offset: 0x000070F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1056990, RefRangeEnd = 1056991, XrefRangeStart = 1056973, XrefRangeEnd = 1056990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenMediaFromBufferInternal(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_OpenMediaFromBufferInternal_Private_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00008F58 File Offset: 0x00007158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057008, RefRangeEnd = 1057009, XrefRangeStart = 1056991, XrefRangeEnd = 1057008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartOpenMediaFromBufferInternal(ulong length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_StartOpenMediaFromBufferInternal_Private_Boolean_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00008FBC File Offset: 0x000071BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddChunkToBufferInternal(Il2CppStructArray<byte> chunk, ulong offset, ulong chunkSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chunkSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_AddChunkToBufferInternal_Private_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000904C File Offset: 0x0000724C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EndOpenMediaFromBufferInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_EndOpenMediaFromBufferInternal_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000909C File Offset: 0x0000729C
		public unsafe MediaPlayer.OptionsWindows PlatformOptionsWindows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsWindows_Public_get_OptionsWindows_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsWindows>(intPtr3) : null;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000090F4 File Offset: 0x000072F4
		public unsafe MediaPlayer.OptionsApple PlatformOptionsMacOSX
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsMacOSX_Public_get_OptionsApple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsApple>(intPtr3) : null;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000914C File Offset: 0x0000734C
		public unsafe MediaPlayer.OptionsApple PlatformOptionsIOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsIOS_Public_get_OptionsApple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsApple>(intPtr3) : null;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000091A4 File Offset: 0x000073A4
		public unsafe MediaPlayer.OptionsApple PlatformOptionsTVOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsTVOS_Public_get_OptionsApple_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsApple>(intPtr3) : null;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000091FC File Offset: 0x000073FC
		public unsafe MediaPlayer.OptionsAndroid PlatformOptionsAndroid
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsAndroid_Public_get_OptionsAndroid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsAndroid>(intPtr3) : null;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00009254 File Offset: 0x00007454
		public unsafe MediaPlayer.OptionsWindowsUWP PlatformOptionsWindowsUWP
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsWindowsUWP_Public_get_OptionsWindowsUWP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsWindowsUWP>(intPtr3) : null;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000092AC File Offset: 0x000074AC
		public unsafe MediaPlayer.OptionsWebGL PlatformOptionsWebGL
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsWebGL_Public_get_OptionsWebGL_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsWebGL>(intPtr3) : null;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009304 File Offset: 0x00007504
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1057071, RefRangeEnd = 1057073, XrefRangeStart = 1057009, XrefRangeEnd = 1057071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EnableSubtitles(MediaPath mediaPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_EnableSubtitles_Public_Boolean_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000936C File Offset: 0x0000756C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057073, XrefRangeEnd = 1057080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator LoadSubtitlesCoroutine(string url, MediaPath mediaPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mediaPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_LoadSubtitlesCoroutine_Private_IEnumerator_String_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000093F4 File Offset: 0x000075F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057080, XrefRangeEnd = 1057088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableSubtitles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_DisableSubtitles_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00009438 File Offset: 0x00007638
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000947C File Offset: 0x0000767C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057088, XrefRangeEnd = 1057099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000094C0 File Offset: 0x000076C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057168, RefRangeEnd = 1057169, XrefRangeStart = 1057099, XrefRangeEnd = 1057168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000950C File Offset: 0x0000770C
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPlayer()
		{
			Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr);
			MediaPlayer.NativeFieldInfoPtr__mediaSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_mediaSource");
			MediaPlayer.NativeFieldInfoPtr__mediaReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_mediaReference");
			MediaPlayer.NativeFieldInfoPtr__mediaPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_mediaPath");
			MediaPlayer.NativeFieldInfoPtr__fallbackMediaHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_fallbackMediaHints");
			MediaPlayer.NativeFieldInfoPtr__autoOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_autoOpen");
			MediaPlayer.NativeFieldInfoPtr__autoPlayOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_autoPlayOnStart");
			MediaPlayer.NativeFieldInfoPtr__loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_loop");
			MediaPlayer.NativeFieldInfoPtr__audioVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioVolume");
			MediaPlayer.NativeFieldInfoPtr__audioBalance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioBalance");
			MediaPlayer.NativeFieldInfoPtr__audioMuted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioMuted");
			MediaPlayer.NativeFieldInfoPtr__audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioSource");
			MediaPlayer.NativeFieldInfoPtr__playbackRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_playbackRate");
			MediaPlayer.NativeFieldInfoPtr__useResampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_useResampler");
			MediaPlayer.NativeFieldInfoPtr__resampleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_resampleMode");
			MediaPlayer.NativeFieldInfoPtr__resampleBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_resampleBufferSize");
			MediaPlayer.NativeFieldInfoPtr__resampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_resampler");
			MediaPlayer.NativeFieldInfoPtr__videoMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_videoMapping");
			MediaPlayer.NativeFieldInfoPtr__textureFilterMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_textureFilterMode");
			MediaPlayer.NativeFieldInfoPtr__textureWrapMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_textureWrapMode");
			MediaPlayer.NativeFieldInfoPtr__textureAnisoLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_textureAnisoLevel");
			MediaPlayer.NativeFieldInfoPtr__sideloadSubtitles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_sideloadSubtitles");
			MediaPlayer.NativeFieldInfoPtr__subtitlePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_subtitlePath");
			MediaPlayer.NativeFieldInfoPtr__audioHeadTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioHeadTransform");
			MediaPlayer.NativeFieldInfoPtr__audioFocusEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioFocusEnabled");
			MediaPlayer.NativeFieldInfoPtr__audioFocusTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioFocusTransform");
			MediaPlayer.NativeFieldInfoPtr__audioFocusWidthDegrees = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioFocusWidthDegrees");
			MediaPlayer.NativeFieldInfoPtr__audioFocusOffLevelDB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioFocusOffLevelDB");
			MediaPlayer.NativeFieldInfoPtr__httpHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_httpHeaders");
			MediaPlayer.NativeFieldInfoPtr__keyAuth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_keyAuth");
			MediaPlayer.NativeFieldInfoPtr__events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_events");
			MediaPlayer.NativeFieldInfoPtr__eventMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventMask");
			MediaPlayer.NativeFieldInfoPtr__pauseMediaOnAppPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_pauseMediaOnAppPause");
			MediaPlayer.NativeFieldInfoPtr__playMediaOnAppUnpause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_playMediaOnAppUnpause");
			MediaPlayer.NativeFieldInfoPtr__persistent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_persistent");
			MediaPlayer.NativeFieldInfoPtr__forceFileFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_forceFileFormat");
			MediaPlayer.NativeFieldInfoPtr__baseMediaPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_baseMediaPlayer");
			MediaPlayer.NativeFieldInfoPtr__controlInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_controlInterface");
			MediaPlayer.NativeFieldInfoPtr__textureInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_textureInterface");
			MediaPlayer.NativeFieldInfoPtr__infoInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_infoInterface");
			MediaPlayer.NativeFieldInfoPtr__playerInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_playerInterface");
			MediaPlayer.NativeFieldInfoPtr__subtitlesInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_subtitlesInterface");
			MediaPlayer.NativeFieldInfoPtr__cacheInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_cacheInterface");
			MediaPlayer.NativeFieldInfoPtr__bufferedDisplayInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_bufferedDisplayInterface");
			MediaPlayer.NativeFieldInfoPtr__videoTracksInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_videoTracksInterface");
			MediaPlayer.NativeFieldInfoPtr__audioTracksInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_audioTracksInterface");
			MediaPlayer.NativeFieldInfoPtr__textTracksInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_textTracksInterface");
			MediaPlayer.NativeFieldInfoPtr__disposeInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_disposeInterface");
			MediaPlayer.NativeFieldInfoPtr__isMediaOpened = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_isMediaOpened");
			MediaPlayer.NativeFieldInfoPtr__autoPlayOnStartTriggered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_autoPlayOnStartTriggered");
			MediaPlayer.NativeFieldInfoPtr__wasPlayingOnPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_wasPlayingOnPause");
			MediaPlayer.NativeFieldInfoPtr__renderingCoroutine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_renderingCoroutine");
			MediaPlayer.NativeFieldInfoPtr_s_GlobalStartup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "s_GlobalStartup");
			MediaPlayer.NativeFieldInfoPtr_s_TrialVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "s_TrialVersion");
			MediaPlayer.NativeFieldInfoPtr__queueSubtitlePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_queueSubtitlePath");
			MediaPlayer.NativeFieldInfoPtr__loadSubtitlesRoutine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_loadSubtitlesRoutine");
			MediaPlayer.NativeFieldInfoPtr__dummyCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_dummyCamera");
			MediaPlayer.NativeFieldInfoPtr__eventFired_MetaDataReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventFired_MetaDataReady");
			MediaPlayer.NativeFieldInfoPtr__eventFired_ReadyToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventFired_ReadyToPlay");
			MediaPlayer.NativeFieldInfoPtr__eventFired_Started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventFired_Started");
			MediaPlayer.NativeFieldInfoPtr__eventFired_FirstFrameReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventFired_FirstFrameReady");
			MediaPlayer.NativeFieldInfoPtr__eventFired_FinishedPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventFired_FinishedPlaying");
			MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackBuffering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventState_PlaybackBuffering");
			MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackSeeking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventState_PlaybackSeeking");
			MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackStalled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventState_PlaybackStalled");
			MediaPlayer.NativeFieldInfoPtr__eventState_PreviousWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventState_PreviousWidth");
			MediaPlayer.NativeFieldInfoPtr__eventState_PreviousHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventState_PreviousHeight");
			MediaPlayer.NativeFieldInfoPtr__previousSubtitleIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_previousSubtitleIndex");
			MediaPlayer.NativeFieldInfoPtr__finishedFrameOpenCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_finishedFrameOpenCheck");
			MediaPlayer.NativeFieldInfoPtr__eventState_Paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_eventState_Paused");
			MediaPlayer.NativeFieldInfoPtr__optionsWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsWindows");
			MediaPlayer.NativeFieldInfoPtr__optionsMacOSX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsMacOSX");
			MediaPlayer.NativeFieldInfoPtr__optionsIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsIOS");
			MediaPlayer.NativeFieldInfoPtr__optionsTVOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsTVOS");
			MediaPlayer.NativeFieldInfoPtr__optionsAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsAndroid");
			MediaPlayer.NativeFieldInfoPtr__optionsWindowsUWP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsWindowsUWP");
			MediaPlayer.NativeFieldInfoPtr__optionsWebGL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "_optionsWebGL");
			MediaPlayer.NativeFieldInfoPtr_m_VideoPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "m_VideoPath");
			MediaPlayer.NativeFieldInfoPtr_m_VideoLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "m_VideoLocation");
			MediaPlayer.NativeMethodInfoPtr_get_MediaSource_Public_get_MediaSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663397);
			MediaPlayer.NativeMethodInfoPtr_set_MediaSource_Internal_set_Void_MediaSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663398);
			MediaPlayer.NativeMethodInfoPtr_get_MediaReference_Public_get_MediaReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663399);
			MediaPlayer.NativeMethodInfoPtr_set_MediaReference_Internal_set_Void_MediaReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663400);
			MediaPlayer.NativeMethodInfoPtr_get_MediaPath_Public_get_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663401);
			MediaPlayer.NativeMethodInfoPtr_set_MediaPath_Internal_set_Void_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663402);
			MediaPlayer.NativeMethodInfoPtr_get_FallbackMediaHints_Public_get_MediaHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663403);
			MediaPlayer.NativeMethodInfoPtr_set_FallbackMediaHints_Public_set_Void_MediaHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663404);
			MediaPlayer.NativeMethodInfoPtr_get_AutoOpen_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663405);
			MediaPlayer.NativeMethodInfoPtr_set_AutoOpen_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663406);
			MediaPlayer.NativeMethodInfoPtr_get_AutoStart_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663407);
			MediaPlayer.NativeMethodInfoPtr_set_AutoStart_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663408);
			MediaPlayer.NativeMethodInfoPtr_get_Loop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663409);
			MediaPlayer.NativeMethodInfoPtr_set_Loop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663410);
			MediaPlayer.NativeMethodInfoPtr_get_AudioVolume_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663411);
			MediaPlayer.NativeMethodInfoPtr_set_AudioVolume_Public_Virtual_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663412);
			MediaPlayer.NativeMethodInfoPtr_get_AudioBalance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663413);
			MediaPlayer.NativeMethodInfoPtr_set_AudioBalance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663414);
			MediaPlayer.NativeMethodInfoPtr_get_AudioMuted_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663415);
			MediaPlayer.NativeMethodInfoPtr_set_AudioMuted_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663416);
			MediaPlayer.NativeMethodInfoPtr_get_AudioSource_Public_get_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663417);
			MediaPlayer.NativeMethodInfoPtr_set_AudioSource_Internal_set_Void_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663418);
			MediaPlayer.NativeMethodInfoPtr_get_PlaybackRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663419);
			MediaPlayer.NativeMethodInfoPtr_set_PlaybackRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663420);
			MediaPlayer.NativeMethodInfoPtr_get_UseResampler_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663421);
			MediaPlayer.NativeMethodInfoPtr_set_UseResampler_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663422);
			MediaPlayer.NativeMethodInfoPtr_get_ResampleMode_Public_get_ResampleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663423);
			MediaPlayer.NativeMethodInfoPtr_set_ResampleMode_Public_set_Void_ResampleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663424);
			MediaPlayer.NativeMethodInfoPtr_get_ResampleBufferSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663425);
			MediaPlayer.NativeMethodInfoPtr_set_ResampleBufferSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663426);
			MediaPlayer.NativeMethodInfoPtr_get_FrameResampler_Public_get_Resampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663427);
			MediaPlayer.NativeMethodInfoPtr_get_VideoLayoutMapping_Public_get_VideoMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663428);
			MediaPlayer.NativeMethodInfoPtr_set_VideoLayoutMapping_Public_set_Void_VideoMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663429);
			MediaPlayer.NativeMethodInfoPtr_get_TextureFilterMode_Public_get_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663430);
			MediaPlayer.NativeMethodInfoPtr_set_TextureFilterMode_Public_set_Void_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663431);
			MediaPlayer.NativeMethodInfoPtr_get_TextureWrapMode_Public_get_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663432);
			MediaPlayer.NativeMethodInfoPtr_set_TextureWrapMode_Public_set_Void_TextureWrapMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663433);
			MediaPlayer.NativeMethodInfoPtr_get_TextureAnisoLevel_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663434);
			MediaPlayer.NativeMethodInfoPtr_set_TextureAnisoLevel_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663435);
			MediaPlayer.NativeMethodInfoPtr_get_SideloadSubtitles_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663436);
			MediaPlayer.NativeMethodInfoPtr_set_SideloadSubtitles_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663437);
			MediaPlayer.NativeMethodInfoPtr_get_SubtitlePath_Public_get_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663438);
			MediaPlayer.NativeMethodInfoPtr_set_SubtitlePath_Public_set_Void_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663439);
			MediaPlayer.NativeMethodInfoPtr_set_AudioHeadTransform_Public_set_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663440);
			MediaPlayer.NativeMethodInfoPtr_get_AudioHeadTransform_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663441);
			MediaPlayer.NativeMethodInfoPtr_get_AudioFocusEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663442);
			MediaPlayer.NativeMethodInfoPtr_set_AudioFocusEnabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663443);
			MediaPlayer.NativeMethodInfoPtr_get_AudioFocusTransform_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663444);
			MediaPlayer.NativeMethodInfoPtr_set_AudioFocusTransform_Public_set_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663445);
			MediaPlayer.NativeMethodInfoPtr_get_AudioFocusWidthDegrees_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663446);
			MediaPlayer.NativeMethodInfoPtr_set_AudioFocusWidthDegrees_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663447);
			MediaPlayer.NativeMethodInfoPtr_get_AudioFocusOffLevelDB_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663448);
			MediaPlayer.NativeMethodInfoPtr_set_AudioFocusOffLevelDB_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663449);
			MediaPlayer.NativeMethodInfoPtr_get_HttpHeaders_Public_get_HttpHeaderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663450);
			MediaPlayer.NativeMethodInfoPtr_set_HttpHeaders_Public_set_Void_HttpHeaderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663451);
			MediaPlayer.NativeMethodInfoPtr_get_KeyAuth_Public_get_KeyAuthData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663452);
			MediaPlayer.NativeMethodInfoPtr_set_KeyAuth_Public_set_Void_KeyAuthData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663453);
			MediaPlayer.NativeMethodInfoPtr_get_Events_Public_get_MediaPlayerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663454);
			MediaPlayer.NativeMethodInfoPtr_get_EventMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663455);
			MediaPlayer.NativeMethodInfoPtr_set_EventMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663456);
			MediaPlayer.NativeMethodInfoPtr_get_PauseMediaOnAppPause_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663457);
			MediaPlayer.NativeMethodInfoPtr_set_PauseMediaOnAppPause_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663458);
			MediaPlayer.NativeMethodInfoPtr_get_PlayMediaOnAppUnpause_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663459);
			MediaPlayer.NativeMethodInfoPtr_set_PlayMediaOnAppUnpause_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663460);
			MediaPlayer.NativeMethodInfoPtr_get_Persistent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663461);
			MediaPlayer.NativeMethodInfoPtr_set_Persistent_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663462);
			MediaPlayer.NativeMethodInfoPtr_get_ForceFileFormat_Public_get_FileFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663463);
			MediaPlayer.NativeMethodInfoPtr_set_ForceFileFormat_Public_set_Void_FileFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663464);
			MediaPlayer.NativeMethodInfoPtr_get_Info_Public_Virtual_New_get_IMediaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663465);
			MediaPlayer.NativeMethodInfoPtr_get_Control_Public_Virtual_New_get_IMediaControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663466);
			MediaPlayer.NativeMethodInfoPtr_get_Player_Public_Virtual_New_get_IMediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663467);
			MediaPlayer.NativeMethodInfoPtr_get_TextureProducer_Public_Virtual_New_get_ITextureProducer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663468);
			MediaPlayer.NativeMethodInfoPtr_get_Subtitles_Public_Virtual_New_get_IMediaSubtitles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663469);
			MediaPlayer.NativeMethodInfoPtr_get_VideoTracks_Public_Virtual_New_get_IVideoTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663470);
			MediaPlayer.NativeMethodInfoPtr_get_AudioTracks_Public_Virtual_New_get_IAudioTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663471);
			MediaPlayer.NativeMethodInfoPtr_get_TextTracks_Public_Virtual_New_get_ITextTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663472);
			MediaPlayer.NativeMethodInfoPtr_get_Cache_Public_Virtual_New_get_IMediaCache_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663473);
			MediaPlayer.NativeMethodInfoPtr_get_BufferedDisplay_Public_Virtual_New_get_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663474);
			MediaPlayer.NativeMethodInfoPtr_get_MediaOpened_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663475);
			MediaPlayer.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663476);
			MediaPlayer.NativeMethodInfoPtr_Initialise_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663477);
			MediaPlayer.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663478);
			MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaPath_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663479);
			MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaPathType_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663480);
			MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaReference_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663481);
			MediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663482);
			MediaPlayer.NativeMethodInfoPtr_InternalOpenMedia_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663483);
			MediaPlayer.NativeMethodInfoPtr_SetLoadOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663484);
			MediaPlayer.NativeMethodInfoPtr_SetPlaybackOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663485);
			MediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663486);
			MediaPlayer.NativeMethodInfoPtr_RewindPrerollPause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663487);
			MediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663488);
			MediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663489);
			MediaPlayer.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663490);
			MediaPlayer.NativeMethodInfoPtr_Rewind_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663491);
			MediaPlayer.NativeMethodInfoPtr_SeekToLiveTime_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663492);
			MediaPlayer.NativeMethodInfoPtr_Update_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663493);
			MediaPlayer.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663494);
			MediaPlayer.NativeMethodInfoPtr_UpdateResampler_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663495);
			MediaPlayer.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663496);
			MediaPlayer.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663497);
			MediaPlayer.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663498);
			MediaPlayer.NativeMethodInfoPtr_ForceDispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663499);
			MediaPlayer.NativeMethodInfoPtr_AllPlayersDispose_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663500);
			MediaPlayer.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663501);
			MediaPlayer.NativeMethodInfoPtr_StartRenderCoroutine_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663502);
			MediaPlayer.NativeMethodInfoPtr_StopRenderCoroutine_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663503);
			MediaPlayer.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663504);
			MediaPlayer.NativeMethodInfoPtr_GetPlatform_Public_Static_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663505);
			MediaPlayer.NativeMethodInfoPtr_GetCurrentPlatformOptions_Public_PlatformOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663506);
			MediaPlayer.NativeMethodInfoPtr_GetPlatformVideoApiString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663507);
			MediaPlayer.NativeMethodInfoPtr_GetPlatformFileOffset_Private_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663508);
			MediaPlayer.NativeMethodInfoPtr_GetPlatformHttpHeadersAsString_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663509);
			MediaPlayer.NativeMethodInfoPtr_GetResolvedFilePath_Private_String_String_MediaPathType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663510);
			MediaPlayer.NativeMethodInfoPtr_CreateMediaPlayer_Private_Static_BaseMediaPlayer_OptionsWindows_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663511);
			MediaPlayer.NativeMethodInfoPtr_CreateMediaPlayerNull_Private_Static_BaseMediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663512);
			MediaPlayer.NativeMethodInfoPtr_CreateMediaPlayer_Public_Virtual_New_BaseMediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663513);
			MediaPlayer.NativeMethodInfoPtr_UpdateAudioFocus_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663514);
			MediaPlayer.NativeMethodInfoPtr_UpdateAudioHeadTransform_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663515);
			MediaPlayer.NativeMethodInfoPtr_UpdateErrors_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663516);
			MediaPlayer.NativeMethodInfoPtr_IsUsingAndroidOESPath_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663517);
			MediaPlayer.NativeMethodInfoPtr_SaveFrameToPng_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663518);
			MediaPlayer.NativeMethodInfoPtr_SaveFrameToExr_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663519);
			MediaPlayer.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663520);
			MediaPlayer.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663521);
			MediaPlayer.NativeMethodInfoPtr_ResetEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663522);
			MediaPlayer.NativeMethodInfoPtr_CheckAndClearStartedAndFinishedEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663523);
			MediaPlayer.NativeMethodInfoPtr_HandleOneShotEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663524);
			MediaPlayer.NativeMethodInfoPtr_HandleRecurringEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663525);
			MediaPlayer.NativeMethodInfoPtr_UpdateEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663526);
			MediaPlayer.NativeMethodInfoPtr_IsHandleEvent_Protected_Boolean_EventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663527);
			MediaPlayer.NativeMethodInfoPtr_FireEventIfPossible_Private_Boolean_EventType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663528);
			MediaPlayer.NativeMethodInfoPtr_CanFireEvent_Private_Boolean_EventType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663529);
			MediaPlayer.NativeMethodInfoPtr_ForceWaitForNewFrame_Private_Boolean_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663530);
			MediaPlayer.NativeMethodInfoPtr_GetDummyCamera_Private_Static_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663531);
			MediaPlayer.NativeMethodInfoPtr_ExtractFrameCoroutine_Private_IEnumerator_Texture2D_ProcessExtractedFrame_Double_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663532);
			MediaPlayer.NativeMethodInfoPtr_ExtractFrameAsync_Public_Void_Texture2D_ProcessExtractedFrame_Double_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663533);
			MediaPlayer.NativeMethodInfoPtr_ExtractFrame_Public_Texture2D_Texture2D_Double_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663534);
			MediaPlayer.NativeMethodInfoPtr_ExtractFrame_Private_Texture_Double_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663535);
			MediaPlayer.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Boolean_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663536);
			MediaPlayer.NativeMethodInfoPtr_StartOpenChunkedMediaFromBuffer_Public_Boolean_UInt64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663537);
			MediaPlayer.NativeMethodInfoPtr_AddChunkToVideoBuffer_Public_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663538);
			MediaPlayer.NativeMethodInfoPtr_EndOpenChunkedVideoFromBuffer_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663539);
			MediaPlayer.NativeMethodInfoPtr_OpenMediaFromBufferInternal_Private_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663540);
			MediaPlayer.NativeMethodInfoPtr_StartOpenMediaFromBufferInternal_Private_Boolean_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663541);
			MediaPlayer.NativeMethodInfoPtr_AddChunkToBufferInternal_Private_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663542);
			MediaPlayer.NativeMethodInfoPtr_EndOpenMediaFromBufferInternal_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663543);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsWindows_Public_get_OptionsWindows_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663544);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsMacOSX_Public_get_OptionsApple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663545);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsIOS_Public_get_OptionsApple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663546);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsTVOS_Public_get_OptionsApple_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663547);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsAndroid_Public_get_OptionsAndroid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663548);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsWindowsUWP_Public_get_OptionsWindowsUWP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663549);
			MediaPlayer.NativeMethodInfoPtr_get_PlatformOptionsWebGL_Public_get_OptionsWebGL_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663550);
			MediaPlayer.NativeMethodInfoPtr_EnableSubtitles_Public_Boolean_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663551);
			MediaPlayer.NativeMethodInfoPtr_LoadSubtitlesCoroutine_Private_IEnumerator_String_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663552);
			MediaPlayer.NativeMethodInfoPtr_DisableSubtitles_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663553);
			MediaPlayer.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663554);
			MediaPlayer.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663555);
			MediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, 100663556);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000041E8 File Offset: 0x000023E8
		public MediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000A7D4 File Offset: 0x000089D4
		// (set) Token: 0x06000176 RID: 374 RVA: 0x0000A7FC File Offset: 0x000089FC
		public unsafe MediaSource _mediaSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__mediaSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__mediaSource)) = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000A820 File Offset: 0x00008A20
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000A854 File Offset: 0x00008A54
		public unsafe MediaReference _mediaReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__mediaReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__mediaReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000A87C File Offset: 0x00008A7C
		// (set) Token: 0x0600017A RID: 378 RVA: 0x0000A8B0 File Offset: 0x00008AB0
		public unsafe MediaPath _mediaPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__mediaPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__mediaPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		// (set) Token: 0x0600017C RID: 380 RVA: 0x0000A900 File Offset: 0x00008B00
		public unsafe MediaHints _fallbackMediaHints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__fallbackMediaHints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__fallbackMediaHints)) = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000A924 File Offset: 0x00008B24
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000A94C File Offset: 0x00008B4C
		public unsafe bool _autoOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__autoOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__autoOpen)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000A970 File Offset: 0x00008B70
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000A998 File Offset: 0x00008B98
		public unsafe bool _autoPlayOnStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__autoPlayOnStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__autoPlayOnStart)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000A9BC File Offset: 0x00008BBC
		// (set) Token: 0x06000182 RID: 386 RVA: 0x0000A9E4 File Offset: 0x00008BE4
		public unsafe bool _loop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__loop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__loop)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000AA08 File Offset: 0x00008C08
		// (set) Token: 0x06000184 RID: 388 RVA: 0x0000AA30 File Offset: 0x00008C30
		public unsafe float _audioVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioVolume)) = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000AA54 File Offset: 0x00008C54
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000AA7C File Offset: 0x00008C7C
		public unsafe float _audioBalance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioBalance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioBalance)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000AAA0 File Offset: 0x00008CA0
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0000AAC8 File Offset: 0x00008CC8
		public unsafe bool _audioMuted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioMuted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioMuted)) = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000AAEC File Offset: 0x00008CEC
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000AB20 File Offset: 0x00008D20
		public unsafe AudioSource _audioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000AB48 File Offset: 0x00008D48
		// (set) Token: 0x0600018C RID: 396 RVA: 0x0000AB70 File Offset: 0x00008D70
		public unsafe float _playbackRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__playbackRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__playbackRate)) = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000AB94 File Offset: 0x00008D94
		// (set) Token: 0x0600018E RID: 398 RVA: 0x0000ABBC File Offset: 0x00008DBC
		public unsafe bool _useResampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__useResampler);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__useResampler)) = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000ABE0 File Offset: 0x00008DE0
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000AC08 File Offset: 0x00008E08
		public unsafe Resampler.ResampleMode _resampleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__resampleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__resampleMode)) = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000191 RID: 401 RVA: 0x0000AC2C File Offset: 0x00008E2C
		// (set) Token: 0x06000192 RID: 402 RVA: 0x0000AC54 File Offset: 0x00008E54
		public unsafe int _resampleBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__resampleBufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__resampleBufferSize)) = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000AC78 File Offset: 0x00008E78
		// (set) Token: 0x06000194 RID: 404 RVA: 0x0000ACAC File Offset: 0x00008EAC
		public unsafe Resampler _resampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__resampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Resampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__resampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000ACD4 File Offset: 0x00008ED4
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000ACFC File Offset: 0x00008EFC
		public unsafe VideoMapping _videoMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__videoMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__videoMapping)) = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000AD20 File Offset: 0x00008F20
		// (set) Token: 0x06000198 RID: 408 RVA: 0x0000AD48 File Offset: 0x00008F48
		public unsafe FilterMode _textureFilterMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureFilterMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureFilterMode)) = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000AD6C File Offset: 0x00008F6C
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000AD94 File Offset: 0x00008F94
		public unsafe TextureWrapMode _textureWrapMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureWrapMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureWrapMode)) = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000ADE0 File Offset: 0x00008FE0
		public unsafe int _textureAnisoLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureAnisoLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureAnisoLevel)) = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000AE04 File Offset: 0x00009004
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000AE2C File Offset: 0x0000902C
		public unsafe bool _sideloadSubtitles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__sideloadSubtitles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__sideloadSubtitles)) = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600019F RID: 415 RVA: 0x0000AE50 File Offset: 0x00009050
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x0000AE84 File Offset: 0x00009084
		public unsafe MediaPath _subtitlePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__subtitlePath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__subtitlePath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000AEAC File Offset: 0x000090AC
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x0000AEE0 File Offset: 0x000090E0
		public unsafe Transform _audioHeadTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioHeadTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioHeadTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000AF08 File Offset: 0x00009108
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000AF30 File Offset: 0x00009130
		public unsafe bool _audioFocusEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusEnabled)) = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000AF54 File Offset: 0x00009154
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000AF88 File Offset: 0x00009188
		public unsafe Transform _audioFocusTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000AFB0 File Offset: 0x000091B0
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000AFD8 File Offset: 0x000091D8
		public unsafe float _audioFocusWidthDegrees
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusWidthDegrees);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusWidthDegrees)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000AFFC File Offset: 0x000091FC
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000B024 File Offset: 0x00009224
		public unsafe float _audioFocusOffLevelDB
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusOffLevelDB);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioFocusOffLevelDB)) = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000B048 File Offset: 0x00009248
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000B07C File Offset: 0x0000927C
		public unsafe HttpHeaderData _httpHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__httpHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpHeaderData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__httpHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000B0A4 File Offset: 0x000092A4
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000B0D8 File Offset: 0x000092D8
		public unsafe KeyAuthData _keyAuth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__keyAuth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyAuthData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__keyAuth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000B100 File Offset: 0x00009300
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000B134 File Offset: 0x00009334
		public unsafe MediaPlayerEvent _events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayerEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000B15C File Offset: 0x0000935C
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000B184 File Offset: 0x00009384
		public unsafe int _eventMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventMask)) = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000B1A8 File Offset: 0x000093A8
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000B1D0 File Offset: 0x000093D0
		public unsafe bool _pauseMediaOnAppPause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__pauseMediaOnAppPause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__pauseMediaOnAppPause)) = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000B1F4 File Offset: 0x000093F4
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000B21C File Offset: 0x0000941C
		public unsafe bool _playMediaOnAppUnpause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__playMediaOnAppUnpause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__playMediaOnAppUnpause)) = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000B240 File Offset: 0x00009440
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000B268 File Offset: 0x00009468
		public unsafe bool _persistent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__persistent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__persistent)) = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000B28C File Offset: 0x0000948C
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000B2B4 File Offset: 0x000094B4
		public unsafe FileFormat _forceFileFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__forceFileFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__forceFileFormat)) = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B2D8 File Offset: 0x000094D8
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000B30C File Offset: 0x0000950C
		public unsafe BaseMediaPlayer _baseMediaPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__baseMediaPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseMediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__baseMediaPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000B334 File Offset: 0x00009534
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000B368 File Offset: 0x00009568
		public unsafe IMediaControl _controlInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__controlInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMediaControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__controlInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000B390 File Offset: 0x00009590
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000B3C4 File Offset: 0x000095C4
		public unsafe ITextureProducer _textureInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextureProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textureInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000B3EC File Offset: 0x000095EC
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000B420 File Offset: 0x00009620
		public unsafe IMediaInfo _infoInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__infoInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMediaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__infoInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000B448 File Offset: 0x00009648
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000B47C File Offset: 0x0000967C
		public unsafe IMediaPlayer _playerInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__playerInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__playerInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000B4A4 File Offset: 0x000096A4
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000B4D8 File Offset: 0x000096D8
		public unsafe IMediaSubtitles _subtitlesInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__subtitlesInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMediaSubtitles>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__subtitlesInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000B500 File Offset: 0x00009700
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000B534 File Offset: 0x00009734
		public unsafe IMediaCache _cacheInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__cacheInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMediaCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__cacheInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000B55C File Offset: 0x0000975C
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000B590 File Offset: 0x00009790
		public unsafe IBufferedDisplay _bufferedDisplayInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__bufferedDisplayInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IBufferedDisplay>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__bufferedDisplayInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000B5B8 File Offset: 0x000097B8
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000B5EC File Offset: 0x000097EC
		public unsafe IVideoTracks _videoTracksInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__videoTracksInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVideoTracks>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__videoTracksInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000B614 File Offset: 0x00009814
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000B648 File Offset: 0x00009848
		public unsafe IAudioTracks _audioTracksInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioTracksInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioTracks>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__audioTracksInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000B670 File Offset: 0x00009870
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000B6A4 File Offset: 0x000098A4
		public unsafe ITextTracks _textTracksInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textTracksInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextTracks>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__textTracksInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000B6CC File Offset: 0x000098CC
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x0000B700 File Offset: 0x00009900
		public unsafe IDisposable _disposeInterface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__disposeInterface);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__disposeInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000B728 File Offset: 0x00009928
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x0000B750 File Offset: 0x00009950
		public unsafe bool _isMediaOpened
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__isMediaOpened);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__isMediaOpened)) = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000B774 File Offset: 0x00009974
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000B79C File Offset: 0x0000999C
		public unsafe bool _autoPlayOnStartTriggered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__autoPlayOnStartTriggered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__autoPlayOnStartTriggered)) = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000B7C0 File Offset: 0x000099C0
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000B7E8 File Offset: 0x000099E8
		public unsafe bool _wasPlayingOnPause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__wasPlayingOnPause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__wasPlayingOnPause)) = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000B80C File Offset: 0x00009A0C
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000B840 File Offset: 0x00009A40
		public unsafe Coroutine _renderingCoroutine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__renderingCoroutine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Coroutine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__renderingCoroutine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000B868 File Offset: 0x00009A68
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000B886 File Offset: 0x00009A86
		public unsafe static bool s_GlobalStartup
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MediaPlayer.NativeFieldInfoPtr_s_GlobalStartup, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MediaPlayer.NativeFieldInfoPtr_s_GlobalStartup, (void*)(&value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000B898 File Offset: 0x00009A98
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000B8B6 File Offset: 0x00009AB6
		public unsafe static bool s_TrialVersion
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MediaPlayer.NativeFieldInfoPtr_s_TrialVersion, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MediaPlayer.NativeFieldInfoPtr_s_TrialVersion, (void*)(&value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000B8C8 File Offset: 0x00009AC8
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000B8FC File Offset: 0x00009AFC
		public unsafe MediaPath _queueSubtitlePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__queueSubtitlePath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__queueSubtitlePath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000B924 File Offset: 0x00009B24
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000B958 File Offset: 0x00009B58
		public unsafe Coroutine _loadSubtitlesRoutine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__loadSubtitlesRoutine);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Coroutine>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__loadSubtitlesRoutine), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000B980 File Offset: 0x00009B80
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000B9AB File Offset: 0x00009BAB
		public unsafe static Camera _dummyCamera
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MediaPlayer.NativeFieldInfoPtr__dummyCamera, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MediaPlayer.NativeFieldInfoPtr__dummyCamera, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		public unsafe bool _eventFired_MetaDataReady
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_MetaDataReady);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_MetaDataReady)) = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000BA0C File Offset: 0x00009C0C
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000BA34 File Offset: 0x00009C34
		public unsafe bool _eventFired_ReadyToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_ReadyToPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_ReadyToPlay)) = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000BA58 File Offset: 0x00009C58
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000BA80 File Offset: 0x00009C80
		public unsafe bool _eventFired_Started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_Started);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_Started)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000BACC File Offset: 0x00009CCC
		public unsafe bool _eventFired_FirstFrameReady
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_FirstFrameReady);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_FirstFrameReady)) = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000BAF0 File Offset: 0x00009CF0
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000BB18 File Offset: 0x00009D18
		public unsafe bool _eventFired_FinishedPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_FinishedPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventFired_FinishedPlaying)) = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000BB3C File Offset: 0x00009D3C
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000BB64 File Offset: 0x00009D64
		public unsafe bool _eventState_PlaybackBuffering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackBuffering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackBuffering)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000BB88 File Offset: 0x00009D88
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000BBB0 File Offset: 0x00009DB0
		public unsafe bool _eventState_PlaybackSeeking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackSeeking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackSeeking)) = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000BBD4 File Offset: 0x00009DD4
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000BBFC File Offset: 0x00009DFC
		public unsafe bool _eventState_PlaybackStalled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackStalled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PlaybackStalled)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000BC20 File Offset: 0x00009E20
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000BC48 File Offset: 0x00009E48
		public unsafe int _eventState_PreviousWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PreviousWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PreviousWidth)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000BC6C File Offset: 0x00009E6C
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000BC94 File Offset: 0x00009E94
		public unsafe int _eventState_PreviousHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PreviousHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_PreviousHeight)) = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000BCB8 File Offset: 0x00009EB8
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000BCE0 File Offset: 0x00009EE0
		public unsafe int _previousSubtitleIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__previousSubtitleIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__previousSubtitleIndex)) = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000BD04 File Offset: 0x00009F04
		// (set) Token: 0x060001FC RID: 508 RVA: 0x0000BD2C File Offset: 0x00009F2C
		public unsafe bool _finishedFrameOpenCheck
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__finishedFrameOpenCheck);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__finishedFrameOpenCheck)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000BD50 File Offset: 0x00009F50
		// (set) Token: 0x060001FE RID: 510 RVA: 0x0000BD78 File Offset: 0x00009F78
		public unsafe bool _eventState_Paused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_Paused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__eventState_Paused)) = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000BD9C File Offset: 0x00009F9C
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		public unsafe MediaPlayer.OptionsWindows _optionsWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsWindows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsWindows>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000BDF8 File Offset: 0x00009FF8
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000BE2C File Offset: 0x0000A02C
		public unsafe MediaPlayer.OptionsApple _optionsMacOSX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsMacOSX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsApple>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsMacOSX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000BE54 File Offset: 0x0000A054
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000BE88 File Offset: 0x0000A088
		public unsafe MediaPlayer.OptionsApple _optionsIOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsIOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsApple>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsIOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000BEE4 File Offset: 0x0000A0E4
		public unsafe MediaPlayer.OptionsApple _optionsTVOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsTVOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsApple>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsTVOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000BF0C File Offset: 0x0000A10C
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000BF40 File Offset: 0x0000A140
		public unsafe MediaPlayer.OptionsAndroid _optionsAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsAndroid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsAndroid>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsAndroid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000BF68 File Offset: 0x0000A168
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000BF9C File Offset: 0x0000A19C
		public unsafe MediaPlayer.OptionsWindowsUWP _optionsWindowsUWP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsWindowsUWP);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsWindowsUWP>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsWindowsUWP), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		public unsafe MediaPlayer.OptionsWebGL _optionsWebGL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsWebGL);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.OptionsWebGL>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr__optionsWebGL), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000C020 File Offset: 0x0000A220
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000C049 File Offset: 0x0000A249
		public unsafe string m_VideoPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr_m_VideoPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr_m_VideoPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000C070 File Offset: 0x0000A270
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000C098 File Offset: 0x0000A298
		public unsafe MediaPlayer.FileLocation m_VideoLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr_m_VideoLocation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.NativeFieldInfoPtr_m_VideoLocation)) = value;
			}
		}

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr__mediaSource;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr__mediaReference;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr__mediaPath;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr__fallbackMediaHints;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr__autoOpen;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr__autoPlayOnStart;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr__loop;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr__audioVolume;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr__audioBalance;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr__audioMuted;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr__audioSource;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr__playbackRate;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr__useResampler;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr__resampleMode;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr__resampleBufferSize;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr__resampler;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr__videoMapping;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr__textureFilterMode;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr__textureWrapMode;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr__textureAnisoLevel;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr__sideloadSubtitles;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr__subtitlePath;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr__audioHeadTransform;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr__audioFocusEnabled;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr__audioFocusTransform;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr__audioFocusWidthDegrees;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr__audioFocusOffLevelDB;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr__httpHeaders;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr__keyAuth;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr__events;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr__eventMask;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr__pauseMediaOnAppPause;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr__playMediaOnAppUnpause;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr__persistent;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr__forceFileFormat;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr__baseMediaPlayer;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr__controlInterface;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr__textureInterface;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr__infoInterface;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr__playerInterface;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr__subtitlesInterface;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr__cacheInterface;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr__bufferedDisplayInterface;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr__videoTracksInterface;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr__audioTracksInterface;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr__textTracksInterface;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr__disposeInterface;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr__isMediaOpened;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr__autoPlayOnStartTriggered;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr__wasPlayingOnPause;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr__renderingCoroutine;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_s_GlobalStartup;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_s_TrialVersion;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr__queueSubtitlePath;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr__loadSubtitlesRoutine;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr__dummyCamera;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr__eventFired_MetaDataReady;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr__eventFired_ReadyToPlay;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr__eventFired_Started;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr__eventFired_FirstFrameReady;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr__eventFired_FinishedPlaying;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeFieldInfoPtr__eventState_PlaybackBuffering;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr__eventState_PlaybackSeeking;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr__eventState_PlaybackStalled;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr__eventState_PreviousWidth;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr__eventState_PreviousHeight;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr__previousSubtitleIndex;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr__finishedFrameOpenCheck;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr__eventState_Paused;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr__optionsWindows;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr__optionsMacOSX;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr__optionsIOS;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr__optionsTVOS;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr__optionsAndroid;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr__optionsWindowsUWP;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr__optionsWebGL;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_m_VideoPath;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr_m_VideoLocation;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaSource_Public_get_MediaSource_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_set_MediaSource_Internal_set_Void_MediaSource_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaReference_Public_get_MediaReference_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_set_MediaReference_Internal_set_Void_MediaReference_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaPath_Public_get_MediaPath_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_set_MediaPath_Internal_set_Void_MediaPath_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_get_FallbackMediaHints_Public_get_MediaHints_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_set_FallbackMediaHints_Public_set_Void_MediaHints_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoOpen_Public_get_Boolean_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoOpen_Public_set_Void_Boolean_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoStart_Public_get_Boolean_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoStart_Public_set_Void_Boolean_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_get_Loop_Public_get_Boolean_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_set_Loop_Public_set_Void_Boolean_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioVolume_Public_Virtual_New_get_Single_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioVolume_Public_Virtual_New_set_Void_Single_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioBalance_Public_get_Single_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioBalance_Public_set_Void_Single_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioMuted_Public_Virtual_New_get_Boolean_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioMuted_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioSource_Public_get_AudioSource_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioSource_Internal_set_Void_AudioSource_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_get_PlaybackRate_Public_get_Single_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_set_PlaybackRate_Public_set_Void_Single_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_get_UseResampler_Public_get_Boolean_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_set_UseResampler_Public_set_Void_Boolean_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_get_ResampleMode_Public_get_ResampleMode_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_set_ResampleMode_Public_set_Void_ResampleMode_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_get_ResampleBufferSize_Public_get_Int32_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_set_ResampleBufferSize_Public_set_Void_Int32_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_get_FrameResampler_Public_get_Resampler_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoLayoutMapping_Public_get_VideoMapping_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_set_VideoLayoutMapping_Public_set_Void_VideoMapping_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureFilterMode_Public_get_FilterMode_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_set_TextureFilterMode_Public_set_Void_FilterMode_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureWrapMode_Public_get_TextureWrapMode_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_set_TextureWrapMode_Public_set_Void_TextureWrapMode_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureAnisoLevel_Public_get_Int32_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_set_TextureAnisoLevel_Public_set_Void_Int32_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_get_SideloadSubtitles_Public_get_Boolean_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_set_SideloadSubtitles_Public_set_Void_Boolean_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_get_SubtitlePath_Public_get_MediaPath_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_set_SubtitlePath_Public_set_Void_MediaPath_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioHeadTransform_Public_set_Void_Transform_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioHeadTransform_Public_get_Transform_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioFocusEnabled_Public_get_Boolean_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioFocusEnabled_Public_set_Void_Boolean_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioFocusTransform_Public_get_Transform_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioFocusTransform_Public_set_Void_Transform_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioFocusWidthDegrees_Public_get_Single_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioFocusWidthDegrees_Public_set_Void_Single_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioFocusOffLevelDB_Public_get_Single_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioFocusOffLevelDB_Public_set_Void_Single_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_get_HttpHeaders_Public_get_HttpHeaderData_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_set_HttpHeaders_Public_set_Void_HttpHeaderData_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyAuth_Public_get_KeyAuthData_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_set_KeyAuth_Public_set_Void_KeyAuthData_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_get_Events_Public_get_MediaPlayerEvent_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_get_EventMask_Public_get_Int32_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_set_EventMask_Public_set_Void_Int32_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_get_PauseMediaOnAppPause_Public_get_Boolean_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_set_PauseMediaOnAppPause_Public_set_Void_Boolean_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_get_PlayMediaOnAppUnpause_Public_get_Boolean_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_set_PlayMediaOnAppUnpause_Public_set_Void_Boolean_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_get_Persistent_Public_get_Boolean_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_set_Persistent_Public_set_Void_Boolean_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_get_ForceFileFormat_Public_get_FileFormat_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_set_ForceFileFormat_Public_set_Void_FileFormat_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_get_Info_Public_Virtual_New_get_IMediaInfo_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_get_Control_Public_Virtual_New_get_IMediaControl_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_Virtual_New_get_IMediaPlayer_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureProducer_Public_Virtual_New_get_ITextureProducer_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_get_Subtitles_Public_Virtual_New_get_IMediaSubtitles_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoTracks_Public_Virtual_New_get_IVideoTracks_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioTracks_Public_Virtual_New_get_IAudioTracks_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_get_TextTracks_Public_Virtual_New_get_ITextTracks_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_get_Cache_Public_Virtual_New_get_IMediaCache_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_get_BufferedDisplay_Public_Virtual_New_get_IBufferedDisplay_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaOpened_Public_get_Boolean_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_Initialise_Protected_Void_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaPath_Boolean_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaPathType_String_Boolean_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Boolean_MediaReference_Boolean_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Boolean_Boolean_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_InternalOpenMedia_Private_Boolean_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_SetLoadOptions_Private_Void_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackOptions_Private_Void_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Void_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_RewindPrerollPause_Public_Void_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_New_Void_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_New_Void_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_Rewind_Public_Void_Boolean_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_SeekToLiveTime_Public_Void_Double_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_Update_Protected_Virtual_New_Void_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResampler_Private_Void_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_New_Void_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_ForceDispose_Public_Void_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_AllPlayersDispose_Private_Static_Void_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_StartRenderCoroutine_Private_Void_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_StopRenderCoroutine_Private_Void_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatform_Public_Static_Platform_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPlatformOptions_Public_PlatformOptions_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformVideoApiString_Private_String_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformFileOffset_Private_Int64_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformHttpHeadersAsString_Private_String_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_GetResolvedFilePath_Private_String_String_MediaPathType_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_CreateMediaPlayer_Private_Static_BaseMediaPlayer_OptionsWindows_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_CreateMediaPlayerNull_Private_Static_BaseMediaPlayer_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_CreateMediaPlayer_Public_Virtual_New_BaseMediaPlayer_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAudioFocus_Private_Void_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAudioHeadTransform_Private_Void_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_UpdateErrors_Private_Void_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr_IsUsingAndroidOESPath_Public_Boolean_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_SaveFrameToPng_Public_Void_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_SaveFrameToExr_Public_Void_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_ResetEvents_Private_Void_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_CheckAndClearStartedAndFinishedEvents_Private_Void_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_HandleOneShotEvents_Private_Void_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_HandleRecurringEvents_Private_Void_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEvents_Private_Void_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_IsHandleEvent_Protected_Boolean_EventType_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_FireEventIfPossible_Private_Boolean_EventType_Boolean_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_CanFireEvent_Private_Boolean_EventType_Boolean_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_ForceWaitForNewFrame_Private_Boolean_Int32_Single_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_GetDummyCamera_Private_Static_Camera_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_ExtractFrameCoroutine_Private_IEnumerator_Texture2D_ProcessExtractedFrame_Double_Boolean_Int32_Int32_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_ExtractFrameAsync_Public_Void_Texture2D_ProcessExtractedFrame_Double_Boolean_Int32_Int32_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_ExtractFrame_Public_Texture2D_Texture2D_Double_Boolean_Int32_Int32_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_ExtractFrame_Private_Texture_Double_Boolean_Int32_Int32_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Boolean_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_StartOpenChunkedMediaFromBuffer_Public_Boolean_UInt64_Boolean_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_AddChunkToVideoBuffer_Public_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_EndOpenChunkedVideoFromBuffer_Public_Boolean_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_OpenMediaFromBufferInternal_Private_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_StartOpenMediaFromBufferInternal_Private_Boolean_UInt64_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_AddChunkToBufferInternal_Private_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_EndOpenMediaFromBufferInternal_Private_Boolean_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsWindows_Public_get_OptionsWindows_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsMacOSX_Public_get_OptionsApple_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsIOS_Public_get_OptionsApple_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsTVOS_Public_get_OptionsApple_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsAndroid_Public_get_OptionsAndroid_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsWindowsUWP_Public_get_OptionsWindowsUWP_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_get_PlatformOptionsWebGL_Public_get_OptionsWebGL_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_EnableSubtitles_Public_Boolean_MediaPath_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_LoadSubtitlesCoroutine_Private_IEnumerator_String_MediaPath_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_DisableSubtitles_Public_Void_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000A RID: 10
		public sealed class ProcessExtractedFrame : MulticastDelegate
		{
			// Token: 0x06000211 RID: 529 RVA: 0x0000C0BC File Offset: 0x0000A2BC
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ProcessExtractedFrame(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.ProcessExtractedFrame>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000212 RID: 530 RVA: 0x0000C134 File Offset: 0x0000A334
			[CallerCount(0)]
			public unsafe void Invoke(Texture2D extractedFrame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(extractedFrame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000213 RID: 531 RVA: 0x0000C190 File Offset: 0x0000A390
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Texture2D extractedFrame, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(extractedFrame);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Texture2D_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0000C230 File Offset: 0x0000A430
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000215 RID: 533 RVA: 0x0000C28C File Offset: 0x0000A48C
			// Note: this type is marked as 'beforefieldinit'.
			static ProcessExtractedFrame()
			{
				Il2CppClassPointerStore<MediaPlayer.ProcessExtractedFrame>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "ProcessExtractedFrame");
				MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.ProcessExtractedFrame>.NativeClassPtr, 100663557);
				MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.ProcessExtractedFrame>.NativeClassPtr, 100663558);
				MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Texture2D_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.ProcessExtractedFrame>.NativeClassPtr, 100663559);
				MediaPlayer.ProcessExtractedFrame.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.ProcessExtractedFrame>.NativeClassPtr, 100663560);
			}

			// Token: 0x06000216 RID: 534 RVA: 0x0000C2FD File Offset: 0x0000A4FD
			public ProcessExtractedFrame(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000217 RID: 535 RVA: 0x0000C306 File Offset: 0x0000A506
			public static implicit operator MediaPlayer.ProcessExtractedFrame(Action<Texture2D> A_0)
			{
				return DelegateSupport.ConvertDelegate<MediaPlayer.ProcessExtractedFrame>(A_0);
			}

			// Token: 0x06000218 RID: 536 RVA: 0x0000C30E File Offset: 0x0000A50E
			public static MediaPlayer.ProcessExtractedFrame operator +(MediaPlayer.ProcessExtractedFrame A_0, MediaPlayer.ProcessExtractedFrame A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MediaPlayer.ProcessExtractedFrame>();
			}

			// Token: 0x06000219 RID: 537 RVA: 0x0000C31C File Offset: 0x0000A51C
			public static MediaPlayer.ProcessExtractedFrame operator -(MediaPlayer.ProcessExtractedFrame A_0, MediaPlayer.ProcessExtractedFrame A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MediaPlayer.ProcessExtractedFrame>();
				}
				return delegate2;
			}

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Texture2D_0;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Texture2D_AsyncCallback_Object_0;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200000B RID: 11
		[Serializable]
		public class PlatformOptions : global::Il2CppSystem.Object
		{
			// Token: 0x0600021A RID: 538 RVA: 0x0000C330 File Offset: 0x0000A530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055921, XrefRangeEnd = 1055922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool IsModified()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.PlatformOptions.NativeMethodInfoPtr_IsModified_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021B RID: 539 RVA: 0x0000C38C File Offset: 0x0000A58C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 345234, RefRangeEnd = 345240, XrefRangeStart = 345234, XrefRangeEnd = 345240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string GetKeyServerAuthToken()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.PlatformOptions.NativeMethodInfoPtr_GetKeyServerAuthToken_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 503573, RefRangeEnd = 503575, XrefRangeStart = 503573, XrefRangeEnd = 503575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Il2CppStructArray<byte> GetOverrideDecryptionKey()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.PlatformOptions.NativeMethodInfoPtr_GetOverrideDecryptionKey_Public_Virtual_New_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}

			// Token: 0x0600021D RID: 541 RVA: 0x0000C448 File Offset: 0x0000A648
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool StartWithHighestBandwidth()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.PlatformOptions.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021E RID: 542 RVA: 0x0000C4A4 File Offset: 0x0000A6A4
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1055934, RefRangeEnd = 1055943, XrefRangeStart = 1055922, XrefRangeEnd = 1055934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlatformOptions()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.PlatformOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021F RID: 543 RVA: 0x0000C4F0 File Offset: 0x0000A6F0
			// Note: this type is marked as 'beforefieldinit'.
			static PlatformOptions()
			{
				Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "PlatformOptions");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr);
				MediaPlayer.PlatformOptions.NativeFieldInfoPtr_httpHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, "httpHeaders");
				MediaPlayer.PlatformOptions.NativeFieldInfoPtr_keyAuth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, "keyAuth");
				MediaPlayer.PlatformOptions.NativeMethodInfoPtr_IsModified_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, 100663561);
				MediaPlayer.PlatformOptions.NativeMethodInfoPtr_GetKeyServerAuthToken_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, 100663562);
				MediaPlayer.PlatformOptions.NativeMethodInfoPtr_GetOverrideDecryptionKey_Public_Virtual_New_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, 100663563);
				MediaPlayer.PlatformOptions.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, 100663564);
				MediaPlayer.PlatformOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.PlatformOptions>.NativeClassPtr, 100663565);
			}

			// Token: 0x06000220 RID: 544 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public PlatformOptions(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000221 RID: 545 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
			// (set) Token: 0x06000222 RID: 546 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
			public unsafe HttpHeaderData httpHeaders
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.PlatformOptions.NativeFieldInfoPtr_httpHeaders);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpHeaderData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.PlatformOptions.NativeFieldInfoPtr_httpHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000223 RID: 547 RVA: 0x0000C60C File Offset: 0x0000A80C
			// (set) Token: 0x06000224 RID: 548 RVA: 0x0000C640 File Offset: 0x0000A840
			public unsafe KeyAuthData keyAuth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.PlatformOptions.NativeFieldInfoPtr_keyAuth);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyAuthData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.PlatformOptions.NativeFieldInfoPtr_keyAuth), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeFieldInfoPtr_httpHeaders;

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeFieldInfoPtr_keyAuth;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Virtual_New_Boolean_0;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeMethodInfoPtr_GetKeyServerAuthToken_Public_Virtual_New_String_0;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeMethodInfoPtr_GetOverrideDecryptionKey_Public_Virtual_New_Il2CppStructArray_1_Byte_0;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_New_Boolean_0;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000C RID: 12
		[Serializable]
		public class OptionsWindows : MediaPlayer.PlatformOptions
		{
			// Token: 0x06000225 RID: 549 RVA: 0x0000C668 File Offset: 0x0000A868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055943, XrefRangeEnd = 1055947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool IsModified()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWindows.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000226 RID: 550 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
			[CallerCount(0)]
			public unsafe override bool StartWithHighestBandwidth()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWindows.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000227 RID: 551 RVA: 0x0000C720 File Offset: 0x0000A920
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsWindows.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000228 RID: 552 RVA: 0x0000C764 File Offset: 0x0000A964
			[CallerCount(0)]
			public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsWindows.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000229 RID: 553 RVA: 0x0000C7A8 File Offset: 0x0000A9A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055947, XrefRangeEnd = 1055959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsWindows()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsWindows.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600022A RID: 554 RVA: 0x0000C7F4 File Offset: 0x0000A9F4
			// Note: this type is marked as 'beforefieldinit'.
			static OptionsWindows()
			{
				Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "OptionsWindows");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr);
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_videoApi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "videoApi");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useHardwareDecoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useHardwareDecoding");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useTextureMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useTextureMips");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_use10BitTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "use10BitTextures");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_hintAlphaChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "hintAlphaChannel");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useLowLatency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useLowLatency");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useCustomMovParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useCustomMovParser");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useHapNotchLC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useHapNotchLC");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useStereoDetection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useStereoDetection");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useTextTrackSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useTextTrackSupport");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useFacebookAudio360Support = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useFacebookAudio360Support");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useAudioDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useAudioDelay");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_bufferedFrameSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "bufferedFrameSelection");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_pauseOnPrerollComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "pauseOnPrerollComplete");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_forceAudioOutputDeviceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "forceAudioOutputDeviceName");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_preferredFilters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "preferredFilters");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_audioOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "audioOutput");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_audio360ChannelMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "audio360ChannelMode");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_startWithHighestBitrate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "startWithHighestBitrate");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useLowLiveLatency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useLowLiveLatency");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_parallelFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "parallelFrameCount");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_prerollFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "prerollFrameCount");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useUnityAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "useUnityAudio");
				MediaPlayer.OptionsWindows.NativeFieldInfoPtr_enableAudio360 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, "enableAudio360");
				MediaPlayer.OptionsWindows.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, 100663566);
				MediaPlayer.OptionsWindows.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, 100663567);
				MediaPlayer.OptionsWindows.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, 100663568);
				MediaPlayer.OptionsWindows.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, 100663569);
				MediaPlayer.OptionsWindows.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindows>.NativeClassPtr, 100663570);
			}

			// Token: 0x0600022B RID: 555 RVA: 0x0000CA63 File Offset: 0x0000AC63
			public OptionsWindows(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x0600022C RID: 556 RVA: 0x0000CA6C File Offset: 0x0000AC6C
			// (set) Token: 0x0600022D RID: 557 RVA: 0x0000CA94 File Offset: 0x0000AC94
			public unsafe Windows.VideoApi videoApi
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_videoApi);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_videoApi)) = value;
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x0600022E RID: 558 RVA: 0x0000CAB8 File Offset: 0x0000ACB8
			// (set) Token: 0x0600022F RID: 559 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
			public unsafe bool useHardwareDecoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useHardwareDecoding);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useHardwareDecoding)) = value;
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000230 RID: 560 RVA: 0x0000CB04 File Offset: 0x0000AD04
			// (set) Token: 0x06000231 RID: 561 RVA: 0x0000CB2C File Offset: 0x0000AD2C
			public unsafe bool useTextureMips
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useTextureMips);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useTextureMips)) = value;
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000232 RID: 562 RVA: 0x0000CB50 File Offset: 0x0000AD50
			// (set) Token: 0x06000233 RID: 563 RVA: 0x0000CB78 File Offset: 0x0000AD78
			public unsafe bool use10BitTextures
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_use10BitTextures);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_use10BitTextures)) = value;
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000234 RID: 564 RVA: 0x0000CB9C File Offset: 0x0000AD9C
			// (set) Token: 0x06000235 RID: 565 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
			public unsafe bool hintAlphaChannel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_hintAlphaChannel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_hintAlphaChannel)) = value;
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000236 RID: 566 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
			// (set) Token: 0x06000237 RID: 567 RVA: 0x0000CC10 File Offset: 0x0000AE10
			public unsafe bool useLowLatency
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useLowLatency);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useLowLatency)) = value;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000238 RID: 568 RVA: 0x0000CC34 File Offset: 0x0000AE34
			// (set) Token: 0x06000239 RID: 569 RVA: 0x0000CC5C File Offset: 0x0000AE5C
			public unsafe bool useCustomMovParser
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useCustomMovParser);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useCustomMovParser)) = value;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x0600023A RID: 570 RVA: 0x0000CC80 File Offset: 0x0000AE80
			// (set) Token: 0x0600023B RID: 571 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
			public unsafe bool useHapNotchLC
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useHapNotchLC);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useHapNotchLC)) = value;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x0600023C RID: 572 RVA: 0x0000CCCC File Offset: 0x0000AECC
			// (set) Token: 0x0600023D RID: 573 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
			public unsafe bool useStereoDetection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useStereoDetection);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useStereoDetection)) = value;
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x0600023E RID: 574 RVA: 0x0000CD18 File Offset: 0x0000AF18
			// (set) Token: 0x0600023F RID: 575 RVA: 0x0000CD40 File Offset: 0x0000AF40
			public unsafe bool useTextTrackSupport
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useTextTrackSupport);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useTextTrackSupport)) = value;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06000240 RID: 576 RVA: 0x0000CD64 File Offset: 0x0000AF64
			// (set) Token: 0x06000241 RID: 577 RVA: 0x0000CD8C File Offset: 0x0000AF8C
			public unsafe bool useFacebookAudio360Support
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useFacebookAudio360Support);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useFacebookAudio360Support)) = value;
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CDB0 File Offset: 0x0000AFB0
			// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CDD8 File Offset: 0x0000AFD8
			public unsafe bool useAudioDelay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useAudioDelay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useAudioDelay)) = value;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000244 RID: 580 RVA: 0x0000CDFC File Offset: 0x0000AFFC
			// (set) Token: 0x06000245 RID: 581 RVA: 0x0000CE24 File Offset: 0x0000B024
			public unsafe BufferedFrameSelectionMode bufferedFrameSelection
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_bufferedFrameSelection);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_bufferedFrameSelection)) = value;
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000246 RID: 582 RVA: 0x0000CE48 File Offset: 0x0000B048
			// (set) Token: 0x06000247 RID: 583 RVA: 0x0000CE70 File Offset: 0x0000B070
			public unsafe bool pauseOnPrerollComplete
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_pauseOnPrerollComplete);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_pauseOnPrerollComplete)) = value;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000248 RID: 584 RVA: 0x0000CE94 File Offset: 0x0000B094
			// (set) Token: 0x06000249 RID: 585 RVA: 0x0000CEBD File Offset: 0x0000B0BD
			public unsafe string forceAudioOutputDeviceName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_forceAudioOutputDeviceName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_forceAudioOutputDeviceName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
			// (set) Token: 0x0600024B RID: 587 RVA: 0x0000CF18 File Offset: 0x0000B118
			public unsafe List<string> preferredFilters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_preferredFilters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_preferredFilters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x0600024C RID: 588 RVA: 0x0000CF40 File Offset: 0x0000B140
			// (set) Token: 0x0600024D RID: 589 RVA: 0x0000CF68 File Offset: 0x0000B168
			public unsafe Windows.AudioOutput audioOutput
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_audioOutput);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_audioOutput)) = value;
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x0600024E RID: 590 RVA: 0x0000CF8C File Offset: 0x0000B18C
			// (set) Token: 0x0600024F RID: 591 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
			public unsafe Audio360ChannelMode audio360ChannelMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_audio360ChannelMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_audio360ChannelMode)) = value;
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x06000250 RID: 592 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
			// (set) Token: 0x06000251 RID: 593 RVA: 0x0000D000 File Offset: 0x0000B200
			public unsafe bool startWithHighestBitrate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_startWithHighestBitrate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_startWithHighestBitrate)) = value;
				}
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000252 RID: 594 RVA: 0x0000D024 File Offset: 0x0000B224
			// (set) Token: 0x06000253 RID: 595 RVA: 0x0000D04C File Offset: 0x0000B24C
			public unsafe bool useLowLiveLatency
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useLowLiveLatency);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useLowLiveLatency)) = value;
				}
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000254 RID: 596 RVA: 0x0000D070 File Offset: 0x0000B270
			// (set) Token: 0x06000255 RID: 597 RVA: 0x0000D098 File Offset: 0x0000B298
			public unsafe int parallelFrameCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_parallelFrameCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_parallelFrameCount)) = value;
				}
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000256 RID: 598 RVA: 0x0000D0BC File Offset: 0x0000B2BC
			// (set) Token: 0x06000257 RID: 599 RVA: 0x0000D0E4 File Offset: 0x0000B2E4
			public unsafe int prerollFrameCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_prerollFrameCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_prerollFrameCount)) = value;
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000258 RID: 600 RVA: 0x0000D108 File Offset: 0x0000B308
			// (set) Token: 0x06000259 RID: 601 RVA: 0x0000D130 File Offset: 0x0000B330
			public unsafe bool useUnityAudio
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useUnityAudio);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_useUnityAudio)) = value;
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x0600025A RID: 602 RVA: 0x0000D154 File Offset: 0x0000B354
			// (set) Token: 0x0600025B RID: 603 RVA: 0x0000D17C File Offset: 0x0000B37C
			public unsafe bool enableAudio360
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_enableAudio360);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindows.NativeFieldInfoPtr_enableAudio360)) = value;
				}
			}

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeFieldInfoPtr_videoApi;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeFieldInfoPtr_useHardwareDecoding;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr_useTextureMips;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr_use10BitTextures;

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr_hintAlphaChannel;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeFieldInfoPtr_useLowLatency;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeFieldInfoPtr_useCustomMovParser;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeFieldInfoPtr_useHapNotchLC;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeFieldInfoPtr_useStereoDetection;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeFieldInfoPtr_useTextTrackSupport;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeFieldInfoPtr_useFacebookAudio360Support;

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeFieldInfoPtr_useAudioDelay;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeFieldInfoPtr_bufferedFrameSelection;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeFieldInfoPtr_pauseOnPrerollComplete;

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeFieldInfoPtr_forceAudioOutputDeviceName;

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeFieldInfoPtr_preferredFilters;

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeFieldInfoPtr_audioOutput;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeFieldInfoPtr_audio360ChannelMode;

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeFieldInfoPtr_startWithHighestBitrate;

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeFieldInfoPtr_useLowLiveLatency;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeFieldInfoPtr_parallelFrameCount;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeFieldInfoPtr_prerollFrameCount;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeFieldInfoPtr_useUnityAudio;

			// Token: 0x040001A9 RID: 425
			private static readonly IntPtr NativeFieldInfoPtr_enableAudio360;

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0;

			// Token: 0x040001AB RID: 427
			private static readonly IntPtr NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0;

			// Token: 0x040001AC RID: 428
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001AD RID: 429
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001AE RID: 430
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000D RID: 13
		[Serializable]
		public class OptionsWindowsUWP : MediaPlayer.PlatformOptions
		{
			// Token: 0x0600025C RID: 604 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055959, XrefRangeEnd = 1055961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool IsModified()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWindowsUWP.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600025D RID: 605 RVA: 0x0000D1FC File Offset: 0x0000B3FC
			[CallerCount(0)]
			public unsafe override bool StartWithHighestBandwidth()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWindowsUWP.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600025E RID: 606 RVA: 0x0000D258 File Offset: 0x0000B458
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055961, XrefRangeEnd = 1055962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsWindowsUWP()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsWindowsUWP.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600025F RID: 607 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
			// Note: this type is marked as 'beforefieldinit'.
			static OptionsWindowsUWP()
			{
				Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "OptionsWindowsUWP");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr);
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useHardwareDecoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "useHardwareDecoding");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useTextureMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "useTextureMips");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_use10BitTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "use10BitTextures");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_hintOutput10Bit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "hintOutput10Bit");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useLowLatency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "useLowLatency");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_videoApi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "videoApi");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_audioOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "audioOutput");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_audio360ChannelMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "audio360ChannelMode");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_startWithHighestBitrate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "startWithHighestBitrate");
				MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useLowLiveLatency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, "useLowLiveLatency");
				MediaPlayer.OptionsWindowsUWP.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, 100663571);
				MediaPlayer.OptionsWindowsUWP.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, 100663572);
				MediaPlayer.OptionsWindowsUWP.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWindowsUWP>.NativeClassPtr, 100663573);
			}

			// Token: 0x06000260 RID: 608 RVA: 0x0000CA63 File Offset: 0x0000AC63
			public OptionsWindowsUWP(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x06000261 RID: 609 RVA: 0x0000D3D4 File Offset: 0x0000B5D4
			// (set) Token: 0x06000262 RID: 610 RVA: 0x0000D3FC File Offset: 0x0000B5FC
			public unsafe bool useHardwareDecoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useHardwareDecoding);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useHardwareDecoding)) = value;
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x06000263 RID: 611 RVA: 0x0000D420 File Offset: 0x0000B620
			// (set) Token: 0x06000264 RID: 612 RVA: 0x0000D448 File Offset: 0x0000B648
			public unsafe bool useTextureMips
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useTextureMips);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useTextureMips)) = value;
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000265 RID: 613 RVA: 0x0000D46C File Offset: 0x0000B66C
			// (set) Token: 0x06000266 RID: 614 RVA: 0x0000D494 File Offset: 0x0000B694
			public unsafe bool use10BitTextures
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_use10BitTextures);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_use10BitTextures)) = value;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000267 RID: 615 RVA: 0x0000D4B8 File Offset: 0x0000B6B8
			// (set) Token: 0x06000268 RID: 616 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
			public unsafe bool hintOutput10Bit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_hintOutput10Bit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_hintOutput10Bit)) = value;
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000269 RID: 617 RVA: 0x0000D504 File Offset: 0x0000B704
			// (set) Token: 0x0600026A RID: 618 RVA: 0x0000D52C File Offset: 0x0000B72C
			public unsafe bool useLowLatency
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useLowLatency);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useLowLatency)) = value;
				}
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x0600026B RID: 619 RVA: 0x0000D550 File Offset: 0x0000B750
			// (set) Token: 0x0600026C RID: 620 RVA: 0x0000D578 File Offset: 0x0000B778
			public unsafe WindowsUWP.VideoApi videoApi
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_videoApi);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_videoApi)) = value;
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x0600026D RID: 621 RVA: 0x0000D59C File Offset: 0x0000B79C
			// (set) Token: 0x0600026E RID: 622 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
			public unsafe WindowsUWP.AudioOutput audioOutput
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_audioOutput);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_audioOutput)) = value;
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x0600026F RID: 623 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
			// (set) Token: 0x06000270 RID: 624 RVA: 0x0000D610 File Offset: 0x0000B810
			public unsafe Audio360ChannelMode audio360ChannelMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_audio360ChannelMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_audio360ChannelMode)) = value;
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x06000271 RID: 625 RVA: 0x0000D634 File Offset: 0x0000B834
			// (set) Token: 0x06000272 RID: 626 RVA: 0x0000D65C File Offset: 0x0000B85C
			public unsafe bool startWithHighestBitrate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_startWithHighestBitrate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_startWithHighestBitrate)) = value;
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x06000273 RID: 627 RVA: 0x0000D680 File Offset: 0x0000B880
			// (set) Token: 0x06000274 RID: 628 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
			public unsafe bool useLowLiveLatency
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useLowLiveLatency);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWindowsUWP.NativeFieldInfoPtr_useLowLiveLatency)) = value;
				}
			}

			// Token: 0x040001AF RID: 431
			private static readonly IntPtr NativeFieldInfoPtr_useHardwareDecoding;

			// Token: 0x040001B0 RID: 432
			private static readonly IntPtr NativeFieldInfoPtr_useTextureMips;

			// Token: 0x040001B1 RID: 433
			private static readonly IntPtr NativeFieldInfoPtr_use10BitTextures;

			// Token: 0x040001B2 RID: 434
			private static readonly IntPtr NativeFieldInfoPtr_hintOutput10Bit;

			// Token: 0x040001B3 RID: 435
			private static readonly IntPtr NativeFieldInfoPtr_useLowLatency;

			// Token: 0x040001B4 RID: 436
			private static readonly IntPtr NativeFieldInfoPtr_videoApi;

			// Token: 0x040001B5 RID: 437
			private static readonly IntPtr NativeFieldInfoPtr_audioOutput;

			// Token: 0x040001B6 RID: 438
			private static readonly IntPtr NativeFieldInfoPtr_audio360ChannelMode;

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeFieldInfoPtr_startWithHighestBitrate;

			// Token: 0x040001B8 RID: 440
			private static readonly IntPtr NativeFieldInfoPtr_useLowLiveLatency;

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0;

			// Token: 0x040001BA RID: 442
			private static readonly IntPtr NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0;

			// Token: 0x040001BB RID: 443
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200000E RID: 14
		[Serializable]
		public class OptionsApple : MediaPlayer.PlatformOptions
		{
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x06000275 RID: 629 RVA: 0x0000D6CC File Offset: 0x0000B8CC
			public unsafe MediaPlayer.OptionsApple.AudioMode previousAudioMode
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_previousAudioMode_Public_get_AudioMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x06000276 RID: 630 RVA: 0x0000D71C File Offset: 0x0000B91C
			// (set) Token: 0x06000277 RID: 631 RVA: 0x0000D76C File Offset: 0x0000B96C
			public unsafe MediaPlayer.OptionsApple.AudioMode audioMode
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_audioMode_Public_get_AudioMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_audioMode_Public_set_Void_AudioMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x06000278 RID: 632 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
			// (set) Token: 0x06000279 RID: 633 RVA: 0x0000D810 File Offset: 0x0000BA10
			public unsafe MediaPlayer.OptionsApple.Flags flags
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_flags_Public_get_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x0600027A RID: 634 RVA: 0x0000D864 File Offset: 0x0000BA64
			// (set) Token: 0x0600027B RID: 635 RVA: 0x0000D8B4 File Offset: 0x0000BAB4
			public unsafe float preferredPeakBitRate
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredPeakBitRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredPeakBitRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000108 RID: 264
			// (get) Token: 0x0600027C RID: 636 RVA: 0x0000D908 File Offset: 0x0000BB08
			// (set) Token: 0x0600027D RID: 637 RVA: 0x0000D958 File Offset: 0x0000BB58
			public unsafe MediaPlayer.OptionsApple.BitRateUnits preferredPeakBitRateUnits
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredPeakBitRateUnits_Public_get_BitRateUnits_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredPeakBitRateUnits_Public_set_Void_BitRateUnits_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x0600027E RID: 638 RVA: 0x0000D9AC File Offset: 0x0000BBAC
			// (set) Token: 0x0600027F RID: 639 RVA: 0x0000D9FC File Offset: 0x0000BBFC
			public unsafe double preferredForwardBufferDuration
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredForwardBufferDuration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredForwardBufferDuration_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x06000280 RID: 640 RVA: 0x0000DA50 File Offset: 0x0000BC50
			// (set) Token: 0x06000281 RID: 641 RVA: 0x0000DAA0 File Offset: 0x0000BCA0
			public unsafe MediaPlayer.OptionsApple.Resolution preferredMaximumResolution
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredMaximumResolution_Public_get_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredMaximumResolution_Public_set_Void_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x06000282 RID: 642 RVA: 0x0000DAF4 File Offset: 0x0000BCF4
			// (set) Token: 0x06000283 RID: 643 RVA: 0x0000DB44 File Offset: 0x0000BD44
			public unsafe Vector2Int customPreferredMaximumResolution
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_customPreferredMaximumResolution_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_customPreferredMaximumResolution_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000284 RID: 644 RVA: 0x0000DB98 File Offset: 0x0000BD98
			[CallerCount(0)]
			public unsafe static double BitRateInBitsPerSecond(float value, MediaPlayer.OptionsApple.BitRateUnits units)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref units;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_BitRateInBitsPerSecond_Private_Static_Double_Single_BitRateUnits_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000285 RID: 645 RVA: 0x0000DC00 File Offset: 0x0000BE00
			[CallerCount(0)]
			public unsafe double GetPreferredPeakBitRateInBitsPerSecond()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_GetPreferredPeakBitRateInBitsPerSecond_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000286 RID: 646 RVA: 0x0000DC50 File Offset: 0x0000BE50
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1055965, RefRangeEnd = 1055968, XrefRangeStart = 1055962, XrefRangeEnd = 1055965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsApple(MediaPlayer.OptionsApple.TextureFormat defaultTextureFormat, MediaPlayer.OptionsApple.Flags defaultFlags)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref defaultTextureFormat;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultFlags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr__ctor_Public_Void_TextureFormat_Flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000287 RID: 647 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055968, XrefRangeEnd = 1055970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool IsModified()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsApple.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000288 RID: 648 RVA: 0x0000DD1C File Offset: 0x0000BF1C
			[CallerCount(0)]
			public unsafe bool HasChanged(MediaPlayer.OptionsApple.ChangeFlags flags = MediaPlayer.OptionsApple.ChangeFlags.All)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref flags;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_HasChanged_Public_Boolean_ChangeFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000289 RID: 649 RVA: 0x0000DD80 File Offset: 0x0000BF80
			[CallerCount(0)]
			public unsafe void ClearChanges()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsApple.NativeMethodInfoPtr_ClearChanges_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028A RID: 650 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
			// Note: this type is marked as 'beforefieldinit'.
			static OptionsApple()
			{
				Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "OptionsApple");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr);
				MediaPlayer.OptionsApple.NativeFieldInfoPtr_DefaultTextureFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "DefaultTextureFormat");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr_DefaultFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "DefaultFlags");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr_textureFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "textureFormat");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__previousAudioMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_previousAudioMode");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__audioMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_audioMode");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_flags");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr_maximumPlaybackRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "maximumPlaybackRate");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_changed");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredPeakBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_preferredPeakBitRate");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredPeakBitRateUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_preferredPeakBitRateUnits");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredForwardBufferDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_preferredForwardBufferDuration");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredMaximumResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_preferredMaximumResolution");
				MediaPlayer.OptionsApple.NativeFieldInfoPtr__customPreferredMaximumResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, "_customPreferredMaximumResolution");
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_previousAudioMode_Public_get_AudioMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663574);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_audioMode_Public_get_AudioMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663575);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_audioMode_Public_set_Void_AudioMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663576);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_flags_Public_get_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663577);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663578);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredPeakBitRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663579);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredPeakBitRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663580);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredPeakBitRateUnits_Public_get_BitRateUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663581);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredPeakBitRateUnits_Public_set_Void_BitRateUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663582);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredForwardBufferDuration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663583);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredForwardBufferDuration_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663584);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_preferredMaximumResolution_Public_get_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663585);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_preferredMaximumResolution_Public_set_Void_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663586);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_get_customPreferredMaximumResolution_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663587);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_set_customPreferredMaximumResolution_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663588);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_BitRateInBitsPerSecond_Private_Static_Double_Single_BitRateUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663589);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_GetPreferredPeakBitRateInBitsPerSecond_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663590);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr__ctor_Public_Void_TextureFormat_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663591);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663592);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_HasChanged_Public_Boolean_ChangeFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663593);
				MediaPlayer.OptionsApple.NativeMethodInfoPtr_ClearChanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsApple>.NativeClassPtr, 100663594);
			}

			// Token: 0x0600028B RID: 651 RVA: 0x0000CA63 File Offset: 0x0000AC63
			public OptionsApple(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x0600028C RID: 652 RVA: 0x0000E098 File Offset: 0x0000C298
			// (set) Token: 0x0600028D RID: 653 RVA: 0x0000E0C0 File Offset: 0x0000C2C0
			public unsafe MediaPlayer.OptionsApple.TextureFormat DefaultTextureFormat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_DefaultTextureFormat);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_DefaultTextureFormat)) = value;
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x0600028E RID: 654 RVA: 0x0000E0E4 File Offset: 0x0000C2E4
			// (set) Token: 0x0600028F RID: 655 RVA: 0x0000E10C File Offset: 0x0000C30C
			public unsafe MediaPlayer.OptionsApple.Flags DefaultFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_DefaultFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_DefaultFlags)) = value;
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06000290 RID: 656 RVA: 0x0000E130 File Offset: 0x0000C330
			// (set) Token: 0x06000291 RID: 657 RVA: 0x0000E158 File Offset: 0x0000C358
			public unsafe MediaPlayer.OptionsApple.TextureFormat textureFormat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_textureFormat);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_textureFormat)) = value;
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000292 RID: 658 RVA: 0x0000E17C File Offset: 0x0000C37C
			// (set) Token: 0x06000293 RID: 659 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
			public unsafe MediaPlayer.OptionsApple.AudioMode _previousAudioMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__previousAudioMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__previousAudioMode)) = value;
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000294 RID: 660 RVA: 0x0000E1C8 File Offset: 0x0000C3C8
			// (set) Token: 0x06000295 RID: 661 RVA: 0x0000E1F0 File Offset: 0x0000C3F0
			public unsafe MediaPlayer.OptionsApple.AudioMode _audioMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__audioMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__audioMode)) = value;
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000296 RID: 662 RVA: 0x0000E214 File Offset: 0x0000C414
			// (set) Token: 0x06000297 RID: 663 RVA: 0x0000E23C File Offset: 0x0000C43C
			public unsafe MediaPlayer.OptionsApple.Flags _flags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__flags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__flags)) = value;
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x06000298 RID: 664 RVA: 0x0000E260 File Offset: 0x0000C460
			// (set) Token: 0x06000299 RID: 665 RVA: 0x0000E288 File Offset: 0x0000C488
			public unsafe float maximumPlaybackRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_maximumPlaybackRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr_maximumPlaybackRate)) = value;
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600029A RID: 666 RVA: 0x0000E2AC File Offset: 0x0000C4AC
			// (set) Token: 0x0600029B RID: 667 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
			public unsafe MediaPlayer.OptionsApple.ChangeFlags _changed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__changed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__changed)) = value;
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600029C RID: 668 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
			// (set) Token: 0x0600029D RID: 669 RVA: 0x0000E320 File Offset: 0x0000C520
			public unsafe float _preferredPeakBitRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredPeakBitRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredPeakBitRate)) = value;
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x0600029E RID: 670 RVA: 0x0000E344 File Offset: 0x0000C544
			// (set) Token: 0x0600029F RID: 671 RVA: 0x0000E36C File Offset: 0x0000C56C
			public unsafe MediaPlayer.OptionsApple.BitRateUnits _preferredPeakBitRateUnits
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredPeakBitRateUnits);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredPeakBitRateUnits)) = value;
				}
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000E390 File Offset: 0x0000C590
			// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000E3B8 File Offset: 0x0000C5B8
			public unsafe double _preferredForwardBufferDuration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredForwardBufferDuration);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredForwardBufferDuration)) = value;
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000E3DC File Offset: 0x0000C5DC
			// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000E404 File Offset: 0x0000C604
			public unsafe MediaPlayer.OptionsApple.Resolution _preferredMaximumResolution
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredMaximumResolution);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__preferredMaximumResolution)) = value;
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000E428 File Offset: 0x0000C628
			// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000E450 File Offset: 0x0000C650
			public unsafe Vector2Int _customPreferredMaximumResolution
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__customPreferredMaximumResolution);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsApple.NativeFieldInfoPtr__customPreferredMaximumResolution)) = value;
				}
			}

			// Token: 0x040001BC RID: 444
			private static readonly IntPtr NativeFieldInfoPtr_DefaultTextureFormat;

			// Token: 0x040001BD RID: 445
			private static readonly IntPtr NativeFieldInfoPtr_DefaultFlags;

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeFieldInfoPtr_textureFormat;

			// Token: 0x040001BF RID: 447
			private static readonly IntPtr NativeFieldInfoPtr__previousAudioMode;

			// Token: 0x040001C0 RID: 448
			private static readonly IntPtr NativeFieldInfoPtr__audioMode;

			// Token: 0x040001C1 RID: 449
			private static readonly IntPtr NativeFieldInfoPtr__flags;

			// Token: 0x040001C2 RID: 450
			private static readonly IntPtr NativeFieldInfoPtr_maximumPlaybackRate;

			// Token: 0x040001C3 RID: 451
			private static readonly IntPtr NativeFieldInfoPtr__changed;

			// Token: 0x040001C4 RID: 452
			private static readonly IntPtr NativeFieldInfoPtr__preferredPeakBitRate;

			// Token: 0x040001C5 RID: 453
			private static readonly IntPtr NativeFieldInfoPtr__preferredPeakBitRateUnits;

			// Token: 0x040001C6 RID: 454
			private static readonly IntPtr NativeFieldInfoPtr__preferredForwardBufferDuration;

			// Token: 0x040001C7 RID: 455
			private static readonly IntPtr NativeFieldInfoPtr__preferredMaximumResolution;

			// Token: 0x040001C8 RID: 456
			private static readonly IntPtr NativeFieldInfoPtr__customPreferredMaximumResolution;

			// Token: 0x040001C9 RID: 457
			private static readonly IntPtr NativeMethodInfoPtr_get_previousAudioMode_Public_get_AudioMode_0;

			// Token: 0x040001CA RID: 458
			private static readonly IntPtr NativeMethodInfoPtr_get_audioMode_Public_get_AudioMode_0;

			// Token: 0x040001CB RID: 459
			private static readonly IntPtr NativeMethodInfoPtr_set_audioMode_Public_set_Void_AudioMode_0;

			// Token: 0x040001CC RID: 460
			private static readonly IntPtr NativeMethodInfoPtr_get_flags_Public_get_Flags_0;

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeMethodInfoPtr_set_flags_Public_set_Void_Flags_0;

			// Token: 0x040001CE RID: 462
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredPeakBitRate_Public_get_Single_0;

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredPeakBitRate_Public_set_Void_Single_0;

			// Token: 0x040001D0 RID: 464
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredPeakBitRateUnits_Public_get_BitRateUnits_0;

			// Token: 0x040001D1 RID: 465
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredPeakBitRateUnits_Public_set_Void_BitRateUnits_0;

			// Token: 0x040001D2 RID: 466
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredForwardBufferDuration_Public_get_Double_0;

			// Token: 0x040001D3 RID: 467
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredForwardBufferDuration_Public_set_Void_Double_0;

			// Token: 0x040001D4 RID: 468
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredMaximumResolution_Public_get_Resolution_0;

			// Token: 0x040001D5 RID: 469
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredMaximumResolution_Public_set_Void_Resolution_0;

			// Token: 0x040001D6 RID: 470
			private static readonly IntPtr NativeMethodInfoPtr_get_customPreferredMaximumResolution_Public_get_Vector2Int_0;

			// Token: 0x040001D7 RID: 471
			private static readonly IntPtr NativeMethodInfoPtr_set_customPreferredMaximumResolution_Public_set_Void_Vector2Int_0;

			// Token: 0x040001D8 RID: 472
			private static readonly IntPtr NativeMethodInfoPtr_BitRateInBitsPerSecond_Private_Static_Double_Single_BitRateUnits_0;

			// Token: 0x040001D9 RID: 473
			private static readonly IntPtr NativeMethodInfoPtr_GetPreferredPeakBitRateInBitsPerSecond_Public_Double_0;

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureFormat_Flags_0;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0;

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeMethodInfoPtr_HasChanged_Public_Boolean_ChangeFlags_0;

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeMethodInfoPtr_ClearChanges_Public_Void_0;

			// Token: 0x0200000F RID: 15
			public enum TextureFormat
			{
				// Token: 0x040001DF RID: 479
				EnumValue0,
				// Token: 0x040001E0 RID: 480
				YCbCr420
			}

			// Token: 0x02000010 RID: 16
			public enum AudioMode
			{
				// Token: 0x040001E2 RID: 482
				SystemDirect,
				// Token: 0x040001E3 RID: 483
				Unity,
				// Token: 0x040001E4 RID: 484
				SystemDirectWithCapture
			}

			// Token: 0x02000011 RID: 17
			[Flags]
			public enum Flags
			{
				// Token: 0x040001E6 RID: 486
				None = 0,
				// Token: 0x040001E7 RID: 487
				GenerateMipMaps = 1,
				// Token: 0x040001E8 RID: 488
				AllowExternalPlayback = 256,
				// Token: 0x040001E9 RID: 489
				PlayWithoutBuffering = 512,
				// Token: 0x040001EA RID: 490
				UseSinglePlayerItem = 1024,
				// Token: 0x040001EB RID: 491
				ResumeMediaPlaybackAfterAudioSessionRouteChange = 65536
			}

			// Token: 0x02000012 RID: 18
			public enum Resolution
			{
				// Token: 0x040001ED RID: 493
				NoPreference,
				// Token: 0x040001EE RID: 494
				_480p,
				// Token: 0x040001EF RID: 495
				_720p,
				// Token: 0x040001F0 RID: 496
				_1080p,
				// Token: 0x040001F1 RID: 497
				_1440p,
				// Token: 0x040001F2 RID: 498
				_2160p,
				// Token: 0x040001F3 RID: 499
				Custom
			}

			// Token: 0x02000013 RID: 19
			public enum BitRateUnits
			{
				// Token: 0x040001F5 RID: 501
				bps,
				// Token: 0x040001F6 RID: 502
				Kbps,
				// Token: 0x040001F7 RID: 503
				Mbps
			}

			// Token: 0x02000014 RID: 20
			[Flags]
			public enum ChangeFlags
			{
				// Token: 0x040001F9 RID: 505
				None = 0,
				// Token: 0x040001FA RID: 506
				PreferredPeakBitRate = 2,
				// Token: 0x040001FB RID: 507
				PreferredForwardBufferDuration = 4,
				// Token: 0x040001FC RID: 508
				PlayWithoutBuffering = 8,
				// Token: 0x040001FD RID: 509
				PreferredMaximumResolution = 16,
				// Token: 0x040001FE RID: 510
				AudioMode = 32,
				// Token: 0x040001FF RID: 511
				ResumeMediaPlaybackAfterAudioSessionRouteChange = 64,
				// Token: 0x04000200 RID: 512
				All = -1
			}
		}

		// Token: 0x02000015 RID: 21
		[Serializable]
		public class OptionsAndroid : MediaPlayer.PlatformOptions
		{
			// Token: 0x17000122 RID: 290
			// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000E474 File Offset: 0x0000C674
			// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000E4C4 File Offset: 0x0000C6C4
			public unsafe MediaPlayer.OptionsAndroid.Resolution preferredMaximumResolution
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_preferredMaximumResolution_Public_get_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_preferredMaximumResolution_Public_set_Void_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000E518 File Offset: 0x0000C718
			// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000E568 File Offset: 0x0000C768
			public unsafe Vector2Int customPreferredMaximumResolution
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_customPreferredMaximumResolution_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_customPreferredMaximumResolution_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x060002AA RID: 682 RVA: 0x0000E5BC File Offset: 0x0000C7BC
			// (set) Token: 0x060002AB RID: 683 RVA: 0x0000E60C File Offset: 0x0000C80C
			public unsafe float preferredPeakBitRate
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_preferredPeakBitRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_preferredPeakBitRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x060002AC RID: 684 RVA: 0x0000E660 File Offset: 0x0000C860
			// (set) Token: 0x060002AD RID: 685 RVA: 0x0000E6B0 File Offset: 0x0000C8B0
			public unsafe MediaPlayer.OptionsAndroid.BitRateUnits preferredPeakBitRateUnits
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_preferredPeakBitRateUnits_Public_get_BitRateUnits_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_preferredPeakBitRateUnits_Public_set_Void_BitRateUnits_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060002AE RID: 686 RVA: 0x0000E704 File Offset: 0x0000C904
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055970, XrefRangeEnd = 1055972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool IsModified()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002AF RID: 687 RVA: 0x0000E760 File Offset: 0x0000C960
			[CallerCount(0)]
			public unsafe static double BitRateInBitsPerSecond(float value, MediaPlayer.OptionsAndroid.BitRateUnits units)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref units;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_BitRateInBitsPerSecond_Private_Static_Double_Single_BitRateUnits_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x0000E7C8 File Offset: 0x0000C9C8
			[CallerCount(0)]
			public unsafe double GetPreferredPeakBitRateInBitsPerSecond()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_GetPreferredPeakBitRateInBitsPerSecond_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002B1 RID: 689 RVA: 0x0000E818 File Offset: 0x0000CA18
			[CallerCount(0)]
			public unsafe override bool StartWithHighestBandwidth()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x0000E874 File Offset: 0x0000CA74
			[CallerCount(0)]
			public unsafe bool HasChanged(MediaPlayer.OptionsAndroid.ChangeFlags flags = MediaPlayer.OptionsAndroid.ChangeFlags.All, bool bClearFlags = false)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref flags;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bClearFlags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_HasChanged_Public_Boolean_ChangeFlags_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x0000E8EC File Offset: 0x0000CAEC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000E930 File Offset: 0x0000CB30
			[CallerCount(0)]
			public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x0000E974 File Offset: 0x0000CB74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055972, XrefRangeEnd = 1055975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsAndroid()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsAndroid.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x0000E9C0 File Offset: 0x0000CBC0
			// Note: this type is marked as 'beforefieldinit'.
			static OptionsAndroid()
			{
				Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "OptionsAndroid");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr);
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "_changed");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredMaximumResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "_preferredMaximumResolution");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__customPreferredMaximumResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "_customPreferredMaximumResolution");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredPeakBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "_preferredPeakBitRate");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredPeakBitRateUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "_preferredPeakBitRateUnits");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_videoApi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "videoApi");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_useFastOesPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "useFastOesPath");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_showPosterFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "showPosterFrame");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audioOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "audioOutput");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audio360ChannelMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "audio360ChannelMode");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audio360LatencyMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "audio360LatencyMS");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_preferSoftwareDecoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "preferSoftwareDecoder");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_forceRtpTCP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "forceRtpTCP");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_forceEnableMediaCodecAsyncQueueing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "forceEnableMediaCodecAsyncQueueing");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_blitTextureFiltering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "blitTextureFiltering");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_fileOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "fileOffset");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_startWithHighestBitrate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "startWithHighestBitrate");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_minBufferMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "minBufferMs");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_maxBufferMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "maxBufferMs");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_bufferForPlaybackMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "bufferForPlaybackMs");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_bufferForPlaybackAfterRebufferMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "bufferForPlaybackAfterRebufferMs");
				MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_enableAudio360 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, "enableAudio360");
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_preferredMaximumResolution_Public_get_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663595);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_preferredMaximumResolution_Public_set_Void_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663596);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_customPreferredMaximumResolution_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663597);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_customPreferredMaximumResolution_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663598);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_preferredPeakBitRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663599);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_preferredPeakBitRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663600);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_get_preferredPeakBitRateUnits_Public_get_BitRateUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663601);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_set_preferredPeakBitRateUnits_Public_set_Void_BitRateUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663602);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663603);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_BitRateInBitsPerSecond_Private_Static_Double_Single_BitRateUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663604);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_GetPreferredPeakBitRateInBitsPerSecond_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663605);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663606);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_HasChanged_Public_Boolean_ChangeFlags_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663607);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663608);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663609);
				MediaPlayer.OptionsAndroid.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsAndroid>.NativeClassPtr, 100663610);
			}

			// Token: 0x060002B7 RID: 695 RVA: 0x0000CA63 File Offset: 0x0000AC63
			public OptionsAndroid(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000ECE4 File Offset: 0x0000CEE4
			// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000ED0C File Offset: 0x0000CF0C
			public unsafe MediaPlayer.OptionsAndroid.ChangeFlags _changed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__changed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__changed)) = value;
				}
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x060002BA RID: 698 RVA: 0x0000ED30 File Offset: 0x0000CF30
			// (set) Token: 0x060002BB RID: 699 RVA: 0x0000ED58 File Offset: 0x0000CF58
			public unsafe MediaPlayer.OptionsAndroid.Resolution _preferredMaximumResolution
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredMaximumResolution);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredMaximumResolution)) = value;
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x060002BC RID: 700 RVA: 0x0000ED7C File Offset: 0x0000CF7C
			// (set) Token: 0x060002BD RID: 701 RVA: 0x0000EDA4 File Offset: 0x0000CFA4
			public unsafe Vector2Int _customPreferredMaximumResolution
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__customPreferredMaximumResolution);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__customPreferredMaximumResolution)) = value;
				}
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x060002BE RID: 702 RVA: 0x0000EDC8 File Offset: 0x0000CFC8
			// (set) Token: 0x060002BF RID: 703 RVA: 0x0000EDF0 File Offset: 0x0000CFF0
			public unsafe float _preferredPeakBitRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredPeakBitRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredPeakBitRate)) = value;
				}
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000EE14 File Offset: 0x0000D014
			// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000EE3C File Offset: 0x0000D03C
			public unsafe MediaPlayer.OptionsAndroid.BitRateUnits _preferredPeakBitRateUnits
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredPeakBitRateUnits);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr__preferredPeakBitRateUnits)) = value;
				}
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000EE60 File Offset: 0x0000D060
			// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000EE88 File Offset: 0x0000D088
			public unsafe Android.VideoApi videoApi
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_videoApi);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_videoApi)) = value;
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000EEAC File Offset: 0x0000D0AC
			// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000EED4 File Offset: 0x0000D0D4
			public unsafe bool useFastOesPath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_useFastOesPath);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_useFastOesPath)) = value;
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000EEF8 File Offset: 0x0000D0F8
			// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000EF20 File Offset: 0x0000D120
			public unsafe bool showPosterFrame
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_showPosterFrame);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_showPosterFrame)) = value;
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000EF44 File Offset: 0x0000D144
			// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000EF6C File Offset: 0x0000D16C
			public unsafe Android.AudioOutput audioOutput
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audioOutput);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audioOutput)) = value;
				}
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060002CA RID: 714 RVA: 0x0000EF90 File Offset: 0x0000D190
			// (set) Token: 0x060002CB RID: 715 RVA: 0x0000EFB8 File Offset: 0x0000D1B8
			public unsafe Audio360ChannelMode audio360ChannelMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audio360ChannelMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audio360ChannelMode)) = value;
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x060002CC RID: 716 RVA: 0x0000EFDC File Offset: 0x0000D1DC
			// (set) Token: 0x060002CD RID: 717 RVA: 0x0000F004 File Offset: 0x0000D204
			public unsafe int audio360LatencyMS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audio360LatencyMS);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_audio360LatencyMS)) = value;
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x060002CE RID: 718 RVA: 0x0000F028 File Offset: 0x0000D228
			// (set) Token: 0x060002CF RID: 719 RVA: 0x0000F050 File Offset: 0x0000D250
			public unsafe bool preferSoftwareDecoder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_preferSoftwareDecoder);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_preferSoftwareDecoder)) = value;
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000F074 File Offset: 0x0000D274
			// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000F09C File Offset: 0x0000D29C
			public unsafe bool forceRtpTCP
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_forceRtpTCP);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_forceRtpTCP)) = value;
				}
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000F0C0 File Offset: 0x0000D2C0
			// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000F0E8 File Offset: 0x0000D2E8
			public unsafe bool forceEnableMediaCodecAsyncQueueing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_forceEnableMediaCodecAsyncQueueing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_forceEnableMediaCodecAsyncQueueing)) = value;
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000F10C File Offset: 0x0000D30C
			// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000F134 File Offset: 0x0000D334
			public unsafe Android.TextureFiltering blitTextureFiltering
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_blitTextureFiltering);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_blitTextureFiltering)) = value;
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000F158 File Offset: 0x0000D358
			// (set) Token: 0x060002D7 RID: 727 RVA: 0x0000F180 File Offset: 0x0000D380
			public unsafe int fileOffset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_fileOffset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_fileOffset)) = value;
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000F1A4 File Offset: 0x0000D3A4
			// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000F1CC File Offset: 0x0000D3CC
			public unsafe bool startWithHighestBitrate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_startWithHighestBitrate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_startWithHighestBitrate)) = value;
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x060002DA RID: 730 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
			// (set) Token: 0x060002DB RID: 731 RVA: 0x0000F218 File Offset: 0x0000D418
			public unsafe int minBufferMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_minBufferMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_minBufferMs)) = value;
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x060002DC RID: 732 RVA: 0x0000F23C File Offset: 0x0000D43C
			// (set) Token: 0x060002DD RID: 733 RVA: 0x0000F264 File Offset: 0x0000D464
			public unsafe int maxBufferMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_maxBufferMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_maxBufferMs)) = value;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x060002DE RID: 734 RVA: 0x0000F288 File Offset: 0x0000D488
			// (set) Token: 0x060002DF RID: 735 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
			public unsafe int bufferForPlaybackMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_bufferForPlaybackMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_bufferForPlaybackMs)) = value;
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000F2D4 File Offset: 0x0000D4D4
			// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000F2FC File Offset: 0x0000D4FC
			public unsafe int bufferForPlaybackAfterRebufferMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_bufferForPlaybackAfterRebufferMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_bufferForPlaybackAfterRebufferMs)) = value;
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000F320 File Offset: 0x0000D520
			// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000F348 File Offset: 0x0000D548
			public unsafe bool enableAudio360
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_enableAudio360);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsAndroid.NativeFieldInfoPtr_enableAudio360)) = value;
				}
			}

			// Token: 0x04000201 RID: 513
			private static readonly IntPtr NativeFieldInfoPtr__changed;

			// Token: 0x04000202 RID: 514
			private static readonly IntPtr NativeFieldInfoPtr__preferredMaximumResolution;

			// Token: 0x04000203 RID: 515
			private static readonly IntPtr NativeFieldInfoPtr__customPreferredMaximumResolution;

			// Token: 0x04000204 RID: 516
			private static readonly IntPtr NativeFieldInfoPtr__preferredPeakBitRate;

			// Token: 0x04000205 RID: 517
			private static readonly IntPtr NativeFieldInfoPtr__preferredPeakBitRateUnits;

			// Token: 0x04000206 RID: 518
			private static readonly IntPtr NativeFieldInfoPtr_videoApi;

			// Token: 0x04000207 RID: 519
			private static readonly IntPtr NativeFieldInfoPtr_useFastOesPath;

			// Token: 0x04000208 RID: 520
			private static readonly IntPtr NativeFieldInfoPtr_showPosterFrame;

			// Token: 0x04000209 RID: 521
			private static readonly IntPtr NativeFieldInfoPtr_audioOutput;

			// Token: 0x0400020A RID: 522
			private static readonly IntPtr NativeFieldInfoPtr_audio360ChannelMode;

			// Token: 0x0400020B RID: 523
			private static readonly IntPtr NativeFieldInfoPtr_audio360LatencyMS;

			// Token: 0x0400020C RID: 524
			private static readonly IntPtr NativeFieldInfoPtr_preferSoftwareDecoder;

			// Token: 0x0400020D RID: 525
			private static readonly IntPtr NativeFieldInfoPtr_forceRtpTCP;

			// Token: 0x0400020E RID: 526
			private static readonly IntPtr NativeFieldInfoPtr_forceEnableMediaCodecAsyncQueueing;

			// Token: 0x0400020F RID: 527
			private static readonly IntPtr NativeFieldInfoPtr_blitTextureFiltering;

			// Token: 0x04000210 RID: 528
			private static readonly IntPtr NativeFieldInfoPtr_fileOffset;

			// Token: 0x04000211 RID: 529
			private static readonly IntPtr NativeFieldInfoPtr_startWithHighestBitrate;

			// Token: 0x04000212 RID: 530
			private static readonly IntPtr NativeFieldInfoPtr_minBufferMs;

			// Token: 0x04000213 RID: 531
			private static readonly IntPtr NativeFieldInfoPtr_maxBufferMs;

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeFieldInfoPtr_bufferForPlaybackMs;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeFieldInfoPtr_bufferForPlaybackAfterRebufferMs;

			// Token: 0x04000216 RID: 534
			private static readonly IntPtr NativeFieldInfoPtr_enableAudio360;

			// Token: 0x04000217 RID: 535
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredMaximumResolution_Public_get_Resolution_0;

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredMaximumResolution_Public_set_Void_Resolution_0;

			// Token: 0x04000219 RID: 537
			private static readonly IntPtr NativeMethodInfoPtr_get_customPreferredMaximumResolution_Public_get_Vector2Int_0;

			// Token: 0x0400021A RID: 538
			private static readonly IntPtr NativeMethodInfoPtr_set_customPreferredMaximumResolution_Public_set_Void_Vector2Int_0;

			// Token: 0x0400021B RID: 539
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredPeakBitRate_Public_get_Single_0;

			// Token: 0x0400021C RID: 540
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredPeakBitRate_Public_set_Void_Single_0;

			// Token: 0x0400021D RID: 541
			private static readonly IntPtr NativeMethodInfoPtr_get_preferredPeakBitRateUnits_Public_get_BitRateUnits_0;

			// Token: 0x0400021E RID: 542
			private static readonly IntPtr NativeMethodInfoPtr_set_preferredPeakBitRateUnits_Public_set_Void_BitRateUnits_0;

			// Token: 0x0400021F RID: 543
			private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0;

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeMethodInfoPtr_BitRateInBitsPerSecond_Private_Static_Double_Single_BitRateUnits_0;

			// Token: 0x04000221 RID: 545
			private static readonly IntPtr NativeMethodInfoPtr_GetPreferredPeakBitRateInBitsPerSecond_Public_Double_0;

			// Token: 0x04000222 RID: 546
			private static readonly IntPtr NativeMethodInfoPtr_StartWithHighestBandwidth_Public_Virtual_Boolean_0;

			// Token: 0x04000223 RID: 547
			private static readonly IntPtr NativeMethodInfoPtr_HasChanged_Public_Boolean_ChangeFlags_Boolean_0;

			// Token: 0x04000224 RID: 548
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000225 RID: 549
			private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000226 RID: 550
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000016 RID: 22
			public enum Resolution
			{
				// Token: 0x04000228 RID: 552
				NoPreference,
				// Token: 0x04000229 RID: 553
				_480p,
				// Token: 0x0400022A RID: 554
				_720p,
				// Token: 0x0400022B RID: 555
				_1080p,
				// Token: 0x0400022C RID: 556
				_2160p,
				// Token: 0x0400022D RID: 557
				Custom
			}

			// Token: 0x02000017 RID: 23
			public enum BitRateUnits
			{
				// Token: 0x0400022F RID: 559
				bps,
				// Token: 0x04000230 RID: 560
				Kbps,
				// Token: 0x04000231 RID: 561
				Mbps
			}

			// Token: 0x02000018 RID: 24
			[Flags]
			public enum ChangeFlags
			{
				// Token: 0x04000233 RID: 563
				None = 0,
				// Token: 0x04000234 RID: 564
				PreferredPeakBitRate = 2,
				// Token: 0x04000235 RID: 565
				PreferredMaximumResolution = 4,
				// Token: 0x04000236 RID: 566
				PreferredCustomResolution = 8,
				// Token: 0x04000237 RID: 567
				All = -1
			}
		}

		// Token: 0x02000019 RID: 25
		[Serializable]
		public class OptionsWebGL : MediaPlayer.PlatformOptions
		{
			// Token: 0x060002E4 RID: 740 RVA: 0x0000F36C File Offset: 0x0000D56C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055975, XrefRangeEnd = 1055977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool IsModified()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWebGL.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002E5 RID: 741 RVA: 0x0000F3C8 File Offset: 0x0000D5C8
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string GetKeyServerAuthToken()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWebGL.NativeMethodInfoPtr_GetKeyServerAuthToken_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060002E6 RID: 742 RVA: 0x0000F420 File Offset: 0x0000D620
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Il2CppStructArray<byte> GetOverrideDecryptionKey()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MediaPlayer.OptionsWebGL.NativeMethodInfoPtr_GetOverrideDecryptionKey_Public_Virtual_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x0000F484 File Offset: 0x0000D684
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055977, XrefRangeEnd = 1055978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionsWebGL()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer.OptionsWebGL.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E8 RID: 744 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
			// Note: this type is marked as 'beforefieldinit'.
			static OptionsWebGL()
			{
				Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "OptionsWebGL");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr);
				MediaPlayer.OptionsWebGL.NativeFieldInfoPtr_externalLibrary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr, "externalLibrary");
				MediaPlayer.OptionsWebGL.NativeFieldInfoPtr_useTextureMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr, "useTextureMips");
				MediaPlayer.OptionsWebGL.NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr, 100663611);
				MediaPlayer.OptionsWebGL.NativeMethodInfoPtr_GetKeyServerAuthToken_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr, 100663612);
				MediaPlayer.OptionsWebGL.NativeMethodInfoPtr_GetOverrideDecryptionKey_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr, 100663613);
				MediaPlayer.OptionsWebGL.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer.OptionsWebGL>.NativeClassPtr, 100663614);
			}

			// Token: 0x060002E9 RID: 745 RVA: 0x0000CA63 File Offset: 0x0000AC63
			public OptionsWebGL(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x060002EA RID: 746 RVA: 0x0000F574 File Offset: 0x0000D774
			// (set) Token: 0x060002EB RID: 747 RVA: 0x0000F59C File Offset: 0x0000D79C
			public unsafe WebGL.ExternalLibrary externalLibrary
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWebGL.NativeFieldInfoPtr_externalLibrary);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWebGL.NativeFieldInfoPtr_externalLibrary)) = value;
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x060002EC RID: 748 RVA: 0x0000F5C0 File Offset: 0x0000D7C0
			// (set) Token: 0x060002ED RID: 749 RVA: 0x0000F5E8 File Offset: 0x0000D7E8
			public unsafe bool useTextureMips
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWebGL.NativeFieldInfoPtr_useTextureMips);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer.OptionsWebGL.NativeFieldInfoPtr_useTextureMips)) = value;
				}
			}

			// Token: 0x04000238 RID: 568
			private static readonly IntPtr NativeFieldInfoPtr_externalLibrary;

			// Token: 0x04000239 RID: 569
			private static readonly IntPtr NativeFieldInfoPtr_useTextureMips;

			// Token: 0x0400023A RID: 570
			private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Virtual_Boolean_0;

			// Token: 0x0400023B RID: 571
			private static readonly IntPtr NativeMethodInfoPtr_GetKeyServerAuthToken_Public_Virtual_String_0;

			// Token: 0x0400023C RID: 572
			private static readonly IntPtr NativeMethodInfoPtr_GetOverrideDecryptionKey_Public_Virtual_Il2CppStructArray_1_Byte_0;

			// Token: 0x0400023D RID: 573
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001A RID: 26
		public enum FileLocation
		{
			// Token: 0x0400023F RID: 575
			AbsolutePathOrURL,
			// Token: 0x04000240 RID: 576
			RelativeToProjectFolder,
			// Token: 0x04000241 RID: 577
			RelativeToStreamingAssetsFolder,
			// Token: 0x04000242 RID: 578
			RelativeToDataFolder,
			// Token: 0x04000243 RID: 579
			RelativeToPersistentDataFolder
		}

		// Token: 0x0200001B RID: 27
		[ObfuscatedName("RenderHeads.Media.AVProVideo.MediaPlayer/<FinalRenderCapture>d__210")]
		public sealed class _FinalRenderCapture_d__210 : global::Il2CppSystem.Object
		{
			// Token: 0x060002EE RID: 750 RVA: 0x0000F60C File Offset: 0x0000D80C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FinalRenderCapture_d__210(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002EF RID: 751 RVA: 0x0000F66C File Offset: 0x0000D86C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F0 RID: 752 RVA: 0x0000F6B0 File Offset: 0x0000D8B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055978, XrefRangeEnd = 1055990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000F700 File Offset: 0x0000D900
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002F2 RID: 754 RVA: 0x0000F758 File Offset: 0x0000D958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055990, XrefRangeEnd = 1055996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000F79C File Offset: 0x0000D99C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x0000F7F4 File Offset: 0x0000D9F4
			// Note: this type is marked as 'beforefieldinit'.
			static _FinalRenderCapture_d__210()
			{
				Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "<FinalRenderCapture>d__210");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr);
				MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, "<>1__state");
				MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, "<>2__current");
				MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Public_MediaPlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, "<>4__this");
				MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr__wait_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, "<wait>5__2");
				MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, 100663615);
				MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, 100663616);
				MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, 100663617);
				MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, 100663618);
				MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, 100663619);
				MediaPlayer._FinalRenderCapture_d__210.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._FinalRenderCapture_d__210>.NativeClassPtr, 100663620);
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public _FinalRenderCapture_d__210(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
			// (set) Token: 0x060002F7 RID: 759 RVA: 0x0000F910 File Offset: 0x0000DB10
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000F934 File Offset: 0x0000DB34
			// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000F968 File Offset: 0x0000DB68
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x060002FA RID: 762 RVA: 0x0000F990 File Offset: 0x0000DB90
			// (set) Token: 0x060002FB RID: 763 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
			public unsafe MediaPlayer field_Public_MediaPlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Public_MediaPlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr_field_Public_MediaPlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x060002FC RID: 764 RVA: 0x0000F9EC File Offset: 0x0000DBEC
			// (set) Token: 0x060002FD RID: 765 RVA: 0x0000FA20 File Offset: 0x0000DC20
			public unsafe YieldInstruction _wait_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr__wait_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<YieldInstruction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._FinalRenderCapture_d__210.NativeFieldInfoPtr__wait_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000244 RID: 580
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000245 RID: 581
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000246 RID: 582
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MediaPlayer_0;

			// Token: 0x04000247 RID: 583
			private static readonly IntPtr NativeFieldInfoPtr__wait_5__2;

			// Token: 0x04000248 RID: 584
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000249 RID: 585
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400024A RID: 586
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400024B RID: 587
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400024C RID: 588
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400024D RID: 589
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200001C RID: 28
		[ObfuscatedName("RenderHeads.Media.AVProVideo.MediaPlayer/<ExtractFrameCoroutine>d__251")]
		public sealed class _ExtractFrameCoroutine_d__251 : global::Il2CppSystem.Object
		{
			// Token: 0x060002FE RID: 766 RVA: 0x0000FA48 File Offset: 0x0000DC48
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ExtractFrameCoroutine_d__251(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002FF RID: 767 RVA: 0x0000FAA8 File Offset: 0x0000DCA8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000300 RID: 768 RVA: 0x0000FAEC File Offset: 0x0000DCEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055996, XrefRangeEnd = 1056028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x06000301 RID: 769 RVA: 0x0000FB3C File Offset: 0x0000DD3C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000302 RID: 770 RVA: 0x0000FB94 File Offset: 0x0000DD94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056028, XrefRangeEnd = 1056034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700013B RID: 315
			// (get) Token: 0x06000303 RID: 771 RVA: 0x0000FBD8 File Offset: 0x0000DDD8
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000304 RID: 772 RVA: 0x0000FC30 File Offset: 0x0000DE30
			// Note: this type is marked as 'beforefieldinit'.
			static _ExtractFrameCoroutine_d__251()
			{
				Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "<ExtractFrameCoroutine>d__251");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr);
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<>1__state");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<>2__current");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "target");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Public_MediaPlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<>4__this");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_timeSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "timeSeconds");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_timeThresholdMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "timeThresholdMs");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_accurateSeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "accurateSeek");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "callback");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__result_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<result>5__2");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__currFc_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<currFc>5__3");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__iterations_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<iterations>5__4");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__maxIterations_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, "<maxIterations>5__5");
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, 100663621);
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, 100663622);
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, 100663623);
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, 100663624);
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, 100663625);
				MediaPlayer._ExtractFrameCoroutine_d__251.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._ExtractFrameCoroutine_d__251>.NativeClassPtr, 100663626);
			}

			// Token: 0x06000305 RID: 773 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public _ExtractFrameCoroutine_d__251(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x06000306 RID: 774 RVA: 0x0000FDC4 File Offset: 0x0000DFC4
			// (set) Token: 0x06000307 RID: 775 RVA: 0x0000FDEC File Offset: 0x0000DFEC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x06000308 RID: 776 RVA: 0x0000FE10 File Offset: 0x0000E010
			// (set) Token: 0x06000309 RID: 777 RVA: 0x0000FE44 File Offset: 0x0000E044
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x0600030A RID: 778 RVA: 0x0000FE6C File Offset: 0x0000E06C
			// (set) Token: 0x0600030B RID: 779 RVA: 0x0000FEA0 File Offset: 0x0000E0A0
			public unsafe Texture2D target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x0600030C RID: 780 RVA: 0x0000FEC8 File Offset: 0x0000E0C8
			// (set) Token: 0x0600030D RID: 781 RVA: 0x0000FEFC File Offset: 0x0000E0FC
			public unsafe MediaPlayer field_Public_MediaPlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Public_MediaPlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_field_Public_MediaPlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x0600030E RID: 782 RVA: 0x0000FF24 File Offset: 0x0000E124
			// (set) Token: 0x0600030F RID: 783 RVA: 0x0000FF4C File Offset: 0x0000E14C
			public unsafe double timeSeconds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_timeSeconds);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_timeSeconds)) = value;
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000310 RID: 784 RVA: 0x0000FF70 File Offset: 0x0000E170
			// (set) Token: 0x06000311 RID: 785 RVA: 0x0000FF98 File Offset: 0x0000E198
			public unsafe int timeThresholdMs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_timeThresholdMs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_timeThresholdMs)) = value;
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000312 RID: 786 RVA: 0x0000FFBC File Offset: 0x0000E1BC
			// (set) Token: 0x06000313 RID: 787 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
			public unsafe bool accurateSeek
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_accurateSeek);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_accurateSeek)) = value;
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000314 RID: 788 RVA: 0x00010008 File Offset: 0x0000E208
			// (set) Token: 0x06000315 RID: 789 RVA: 0x0001003C File Offset: 0x0000E23C
			public unsafe MediaPlayer.ProcessExtractedFrame callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer.ProcessExtractedFrame>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000316 RID: 790 RVA: 0x00010064 File Offset: 0x0000E264
			// (set) Token: 0x06000317 RID: 791 RVA: 0x00010098 File Offset: 0x0000E298
			public unsafe Texture2D _result_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__result_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__result_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x06000318 RID: 792 RVA: 0x000100C0 File Offset: 0x0000E2C0
			// (set) Token: 0x06000319 RID: 793 RVA: 0x000100E8 File Offset: 0x0000E2E8
			public unsafe int _currFc_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__currFc_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__currFc_5__3)) = value;
				}
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x0600031A RID: 794 RVA: 0x0001010C File Offset: 0x0000E30C
			// (set) Token: 0x0600031B RID: 795 RVA: 0x00010134 File Offset: 0x0000E334
			public unsafe int _iterations_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__iterations_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__iterations_5__4)) = value;
				}
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x0600031C RID: 796 RVA: 0x00010158 File Offset: 0x0000E358
			// (set) Token: 0x0600031D RID: 797 RVA: 0x00010180 File Offset: 0x0000E380
			public unsafe int _maxIterations_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__maxIterations_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._ExtractFrameCoroutine_d__251.NativeFieldInfoPtr__maxIterations_5__5)) = value;
				}
			}

			// Token: 0x0400024E RID: 590
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400024F RID: 591
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000250 RID: 592
			private static readonly IntPtr NativeFieldInfoPtr_target;

			// Token: 0x04000251 RID: 593
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MediaPlayer_0;

			// Token: 0x04000252 RID: 594
			private static readonly IntPtr NativeFieldInfoPtr_timeSeconds;

			// Token: 0x04000253 RID: 595
			private static readonly IntPtr NativeFieldInfoPtr_timeThresholdMs;

			// Token: 0x04000254 RID: 596
			private static readonly IntPtr NativeFieldInfoPtr_accurateSeek;

			// Token: 0x04000255 RID: 597
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04000256 RID: 598
			private static readonly IntPtr NativeFieldInfoPtr__result_5__2;

			// Token: 0x04000257 RID: 599
			private static readonly IntPtr NativeFieldInfoPtr__currFc_5__3;

			// Token: 0x04000258 RID: 600
			private static readonly IntPtr NativeFieldInfoPtr__iterations_5__4;

			// Token: 0x04000259 RID: 601
			private static readonly IntPtr NativeFieldInfoPtr__maxIterations_5__5;

			// Token: 0x0400025A RID: 602
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400025B RID: 603
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400025C RID: 604
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400025D RID: 605
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400025E RID: 606
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400025F RID: 607
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200001D RID: 29
		[ObfuscatedName("RenderHeads.Media.AVProVideo.MediaPlayer/<LoadSubtitlesCoroutine>d__291")]
		public sealed class _LoadSubtitlesCoroutine_d__291 : global::Il2CppSystem.Object
		{
			// Token: 0x0600031E RID: 798 RVA: 0x000101A4 File Offset: 0x0000E3A4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _LoadSubtitlesCoroutine_d__291(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600031F RID: 799 RVA: 0x00010204 File Offset: 0x0000E404
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000320 RID: 800 RVA: 0x00010248 File Offset: 0x0000E448
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056034, XrefRangeEnd = 1056044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000142 RID: 322
			// (get) Token: 0x06000321 RID: 801 RVA: 0x00010298 File Offset: 0x0000E498
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000322 RID: 802 RVA: 0x000102F0 File Offset: 0x0000E4F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1056044, XrefRangeEnd = 1056050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000143 RID: 323
			// (get) Token: 0x06000323 RID: 803 RVA: 0x00010334 File Offset: 0x0000E534
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000324 RID: 804 RVA: 0x0001038C File Offset: 0x0000E58C
			// Note: this type is marked as 'beforefieldinit'.
			static _LoadSubtitlesCoroutine_d__291()
			{
				Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaPlayer>.NativeClassPtr, "<LoadSubtitlesCoroutine>d__291");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr);
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, "<>1__state");
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, "<>2__current");
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, "url");
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Public_MediaPlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, "<>4__this");
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_mediaPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, "mediaPath");
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr__www_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, "<www>5__2");
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, 100663627);
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, 100663628);
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, 100663629);
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, 100663630);
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, 100663631);
				MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayer._LoadSubtitlesCoroutine_d__291>.NativeClassPtr, 100663632);
			}

			// Token: 0x06000325 RID: 805 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public _LoadSubtitlesCoroutine_d__291(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700013C RID: 316
			// (get) Token: 0x06000326 RID: 806 RVA: 0x000104A8 File Offset: 0x0000E6A8
			// (set) Token: 0x06000327 RID: 807 RVA: 0x000104D0 File Offset: 0x0000E6D0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x06000328 RID: 808 RVA: 0x000104F4 File Offset: 0x0000E6F4
			// (set) Token: 0x06000329 RID: 809 RVA: 0x00010528 File Offset: 0x0000E728
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x0600032A RID: 810 RVA: 0x00010550 File Offset: 0x0000E750
			// (set) Token: 0x0600032B RID: 811 RVA: 0x00010579 File Offset: 0x0000E779
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x0600032C RID: 812 RVA: 0x000105A0 File Offset: 0x0000E7A0
			// (set) Token: 0x0600032D RID: 813 RVA: 0x000105D4 File Offset: 0x0000E7D4
			public unsafe MediaPlayer field_Public_MediaPlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Public_MediaPlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_field_Public_MediaPlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000140 RID: 320
			// (get) Token: 0x0600032E RID: 814 RVA: 0x000105FC File Offset: 0x0000E7FC
			// (set) Token: 0x0600032F RID: 815 RVA: 0x00010630 File Offset: 0x0000E830
			public unsafe MediaPath mediaPath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_mediaPath);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr_mediaPath), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000141 RID: 321
			// (get) Token: 0x06000330 RID: 816 RVA: 0x00010658 File Offset: 0x0000E858
			// (set) Token: 0x06000331 RID: 817 RVA: 0x0001068C File Offset: 0x0000E88C
			public unsafe UnityWebRequest _www_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr__www_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayer._LoadSubtitlesCoroutine_d__291.NativeFieldInfoPtr__www_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000260 RID: 608
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000261 RID: 609
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000262 RID: 610
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000263 RID: 611
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MediaPlayer_0;

			// Token: 0x04000264 RID: 612
			private static readonly IntPtr NativeFieldInfoPtr_mediaPath;

			// Token: 0x04000265 RID: 613
			private static readonly IntPtr NativeFieldInfoPtr__www_5__2;

			// Token: 0x04000266 RID: 614
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000267 RID: 615
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000268 RID: 616
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000269 RID: 617
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400026A RID: 618
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400026B RID: 619
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
