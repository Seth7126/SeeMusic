using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000002 RID: 2
	public class DisplayUGUI : MaskableGraphic
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
		public unsafe MediaPlayer Player
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182154, XrefRangeEnd = 1182155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
		// (set) Token: 0x06000004 RID: 4 RVA: 0x0000215C File Offset: 0x0000035C
		public unsafe Texture DefaultTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_DefaultTexture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182155, XrefRangeEnd = 1182160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_DefaultTexture_Public_set_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002208 File Offset: 0x00000408
		public unsafe Rect UVRect
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_UVRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_UVRect_Public_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000225C File Offset: 0x0000045C
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000022AC File Offset: 0x000004AC
		public unsafe bool ApplyNativeSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_ApplyNativeSize_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_ApplyNativeSize_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002300 File Offset: 0x00000500
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002350 File Offset: 0x00000550
		public unsafe ScaleMode ScaleMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_ScaleMode_Public_get_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_ScaleMode_Public_set_Void_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000023A4 File Offset: 0x000005A4
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000023F4 File Offset: 0x000005F4
		public unsafe bool NoDefaultDisplay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_NoDefaultDisplay_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_NoDefaultDisplay_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002448 File Offset: 0x00000648
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002498 File Offset: 0x00000698
		public unsafe bool DisplayInEditor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_DisplayInEditor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_DisplayInEditor_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024EC File Offset: 0x000006EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182160, XrefRangeEnd = 1182174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DisplayUGUI.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000253C File Offset: 0x0000073C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182174, XrefRangeEnd = 1182189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMediaPlayerEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref et;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_OnMediaPlayerEvent_Private_Void_MediaPlayer_EventType_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025BC File Offset: 0x000007BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1182215, RefRangeEnd = 1182217, XrefRangeStart = 1182189, XrefRangeEnd = 1182215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeMediaPlayer(MediaPlayer player)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002618 File Offset: 0x00000818
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1182232, RefRangeEnd = 1182238, XrefRangeStart = 1182217, XrefRangeEnd = 1182232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Shader EnsureShader(Shader shader, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_EnsureShader_Private_Static_Shader_Shader_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002690 File Offset: 0x00000890
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1182249, RefRangeEnd = 1182253, XrefRangeStart = 1182238, XrefRangeEnd = 1182249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Shader EnsureAlphaPackingShader()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_EnsureAlphaPackingShader_Private_Static_Shader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026D8 File Offset: 0x000008D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182253, XrefRangeEnd = 1182264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Shader EnsureStereoPackingShader()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_EnsureStereoPackingShader_Private_Static_Shader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002720 File Offset: 0x00000920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182264, XrefRangeEnd = 1182275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Shader EnsureAndroidOESShader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_EnsureAndroidOESShader_Private_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002778 File Offset: 0x00000978
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1182286, RefRangeEnd = 1182288, XrefRangeStart = 1182275, XrefRangeEnd = 1182286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Shader EnsureAndroidOESAlphaPackingShader()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_EnsureAndroidOESAlphaPackingShader_Private_Static_Shader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027C0 File Offset: 0x000009C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182288, XrefRangeEnd = 1182299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DisplayUGUI.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002810 File Offset: 0x00000A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182299, XrefRangeEnd = 1182309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DisplayUGUI.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002860 File Offset: 0x00000A60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1182380, RefRangeEnd = 1182382, XrefRangeStart = 1182309, XrefRangeEnd = 1182380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Shader GetRequiredShader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_GetRequiredShader_Private_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028B8 File Offset: 0x00000AB8
		public unsafe override Texture mainTexture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182382, XrefRangeEnd = 1182389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DisplayUGUI.NativeMethodInfoPtr_get_mainTexture_Public_Virtual_get_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000291C File Offset: 0x00000B1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1182400, RefRangeEnd = 1182404, XrefRangeStart = 1182389, XrefRangeEnd = 1182400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasValidTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_HasValidTexture_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000296C File Offset: 0x00000B6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1182431, RefRangeEnd = 1182432, XrefRangeStart = 1182404, XrefRangeEnd = 1182431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateInternalMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_UpdateInternalMaterial_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029B0 File Offset: 0x00000BB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1182460, RefRangeEnd = 1182463, XrefRangeStart = 1182432, XrefRangeEnd = 1182460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000029F4 File Offset: 0x00000BF4
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002A4C File Offset: 0x00000C4C
		public unsafe MediaPlayer CurrentMediaPlayer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_CurrentMediaPlayer_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182463, XrefRangeEnd = 1182468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_CurrentMediaPlayer_Public_set_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002AA8 File Offset: 0x00000CA8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002AF8 File Offset: 0x00000CF8
		public unsafe Rect uvRect
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_get_uvRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182468, XrefRangeEnd = 1182469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_set_uvRect_Public_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B4C File Offset: 0x00000D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182469, XrefRangeEnd = 1182496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetNativeSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DisplayUGUI.NativeMethodInfoPtr_SetNativeSize_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B9C File Offset: 0x00000D9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182496, XrefRangeEnd = 1182504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPopulateMesh(VertexHelper vh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vh);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DisplayUGUI.NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C00 File Offset: 0x00000E00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1182540, RefRangeEnd = 1182541, XrefRangeStart = 1182504, XrefRangeEnd = 1182540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _OnFillVBO(List<UIVertex> vbo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vbo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr__OnFillVBO_Private_Void_List_1_UIVertex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002C5C File Offset: 0x00000E5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1182610, RefRangeEnd = 1182611, XrefRangeStart = 1182541, XrefRangeEnd = 1182610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector4 GetDrawingDimensions(ScaleMode scaleMode, ref Rect uvRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scaleMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &uvRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr_GetDrawingDimensions_Private_Vector4_ScaleMode_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002CD4 File Offset: 0x00000ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182611, XrefRangeEnd = 1182620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisplayUGUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayUGUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002D20 File Offset: 0x00000F20
		// Note: this type is marked as 'beforefieldinit'.
		static DisplayUGUI()
		{
			Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Extensions.UnityUI.dll", "RenderHeads.Media.AVProVideo", "DisplayUGUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr);
			DisplayUGUI.NativeFieldInfoPtr__mediaPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_mediaPlayer");
			DisplayUGUI.NativeFieldInfoPtr__defaultTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_defaultTexture");
			DisplayUGUI.NativeFieldInfoPtr__uvRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_uvRect");
			DisplayUGUI.NativeFieldInfoPtr__setNativeSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_setNativeSize");
			DisplayUGUI.NativeFieldInfoPtr__scaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_scaleMode");
			DisplayUGUI.NativeFieldInfoPtr__noDefaultDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_noDefaultDisplay");
			DisplayUGUI.NativeFieldInfoPtr__displayInEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_displayInEditor");
			DisplayUGUI.NativeFieldInfoPtr__lastWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_lastWidth");
			DisplayUGUI.NativeFieldInfoPtr__lastHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_lastHeight");
			DisplayUGUI.NativeFieldInfoPtr__lastOrientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_lastOrientation");
			DisplayUGUI.NativeFieldInfoPtr__flipY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_flipY");
			DisplayUGUI.NativeFieldInfoPtr__lastTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_lastTexture");
			DisplayUGUI.NativeFieldInfoPtr__shaderStereoPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_shaderStereoPacking");
			DisplayUGUI.NativeFieldInfoPtr__shaderAlphaPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_shaderAlphaPacking");
			DisplayUGUI.NativeFieldInfoPtr__shaderAndroidOES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_shaderAndroidOES");
			DisplayUGUI.NativeFieldInfoPtr__shaderAndroidOESAlphaPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_shaderAndroidOESAlphaPacking");
			DisplayUGUI.NativeFieldInfoPtr__isUserMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_isUserMaterial");
			DisplayUGUI.NativeFieldInfoPtr__material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_material");
			DisplayUGUI.NativeFieldInfoPtr__vertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "_vertices");
			DisplayUGUI.NativeFieldInfoPtr_QuadIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, "QuadIndices");
			DisplayUGUI.NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663297);
			DisplayUGUI.NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663298);
			DisplayUGUI.NativeMethodInfoPtr_get_DefaultTexture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663299);
			DisplayUGUI.NativeMethodInfoPtr_set_DefaultTexture_Public_set_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663300);
			DisplayUGUI.NativeMethodInfoPtr_get_UVRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663301);
			DisplayUGUI.NativeMethodInfoPtr_set_UVRect_Public_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663302);
			DisplayUGUI.NativeMethodInfoPtr_get_ApplyNativeSize_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663303);
			DisplayUGUI.NativeMethodInfoPtr_set_ApplyNativeSize_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663304);
			DisplayUGUI.NativeMethodInfoPtr_get_ScaleMode_Public_get_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663305);
			DisplayUGUI.NativeMethodInfoPtr_set_ScaleMode_Public_set_Void_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663306);
			DisplayUGUI.NativeMethodInfoPtr_get_NoDefaultDisplay_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663307);
			DisplayUGUI.NativeMethodInfoPtr_set_NoDefaultDisplay_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663308);
			DisplayUGUI.NativeMethodInfoPtr_get_DisplayInEditor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663309);
			DisplayUGUI.NativeMethodInfoPtr_set_DisplayInEditor_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663310);
			DisplayUGUI.NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663311);
			DisplayUGUI.NativeMethodInfoPtr_OnMediaPlayerEvent_Private_Void_MediaPlayer_EventType_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663312);
			DisplayUGUI.NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663313);
			DisplayUGUI.NativeMethodInfoPtr_EnsureShader_Private_Static_Shader_Shader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663314);
			DisplayUGUI.NativeMethodInfoPtr_EnsureAlphaPackingShader_Private_Static_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663315);
			DisplayUGUI.NativeMethodInfoPtr_EnsureStereoPackingShader_Private_Static_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663316);
			DisplayUGUI.NativeMethodInfoPtr_EnsureAndroidOESShader_Private_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663317);
			DisplayUGUI.NativeMethodInfoPtr_EnsureAndroidOESAlphaPackingShader_Private_Static_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663318);
			DisplayUGUI.NativeMethodInfoPtr_Start_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663319);
			DisplayUGUI.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663320);
			DisplayUGUI.NativeMethodInfoPtr_GetRequiredShader_Private_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663321);
			DisplayUGUI.NativeMethodInfoPtr_get_mainTexture_Public_Virtual_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663322);
			DisplayUGUI.NativeMethodInfoPtr_HasValidTexture_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663323);
			DisplayUGUI.NativeMethodInfoPtr_UpdateInternalMaterial_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663324);
			DisplayUGUI.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663325);
			DisplayUGUI.NativeMethodInfoPtr_get_CurrentMediaPlayer_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663326);
			DisplayUGUI.NativeMethodInfoPtr_set_CurrentMediaPlayer_Public_set_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663327);
			DisplayUGUI.NativeMethodInfoPtr_get_uvRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663328);
			DisplayUGUI.NativeMethodInfoPtr_set_uvRect_Public_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663329);
			DisplayUGUI.NativeMethodInfoPtr_SetNativeSize_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663330);
			DisplayUGUI.NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663331);
			DisplayUGUI.NativeMethodInfoPtr__OnFillVBO_Private_Void_List_1_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663332);
			DisplayUGUI.NativeMethodInfoPtr_GetDrawingDimensions_Private_Vector4_ScaleMode_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663333);
			DisplayUGUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayUGUI>.NativeClassPtr, 100663334);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000031D8 File Offset: 0x000013D8
		public DisplayUGUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000031E4 File Offset: 0x000013E4
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00003218 File Offset: 0x00001418
		public unsafe MediaPlayer _mediaPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__mediaPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__mediaPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00003240 File Offset: 0x00001440
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00003274 File Offset: 0x00001474
		public unsafe Texture _defaultTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__defaultTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__defaultTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002D RID: 45 RVA: 0x0000329C File Offset: 0x0000149C
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000032C4 File Offset: 0x000014C4
		public unsafe Rect _uvRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__uvRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__uvRect)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000032E8 File Offset: 0x000014E8
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00003310 File Offset: 0x00001510
		public unsafe bool _setNativeSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__setNativeSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__setNativeSize)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003334 File Offset: 0x00001534
		// (set) Token: 0x06000032 RID: 50 RVA: 0x0000335C File Offset: 0x0000155C
		public unsafe ScaleMode _scaleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__scaleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__scaleMode)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00003380 File Offset: 0x00001580
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000033A8 File Offset: 0x000015A8
		public unsafe bool _noDefaultDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__noDefaultDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__noDefaultDisplay)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000033CC File Offset: 0x000015CC
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000033F4 File Offset: 0x000015F4
		public unsafe bool _displayInEditor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__displayInEditor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__displayInEditor)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00003418 File Offset: 0x00001618
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00003440 File Offset: 0x00001640
		public unsafe int _lastWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastWidth)) = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003464 File Offset: 0x00001664
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000348C File Offset: 0x0000168C
		public unsafe int _lastHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastHeight)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000034B0 File Offset: 0x000016B0
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000034D8 File Offset: 0x000016D8
		public unsafe Orientation _lastOrientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastOrientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastOrientation)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000034FC File Offset: 0x000016FC
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003524 File Offset: 0x00001724
		public unsafe bool _flipY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__flipY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__flipY)) = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00003548 File Offset: 0x00001748
		// (set) Token: 0x06000040 RID: 64 RVA: 0x0000357C File Offset: 0x0000177C
		public unsafe Texture _lastTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__lastTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000035A4 File Offset: 0x000017A4
		// (set) Token: 0x06000042 RID: 66 RVA: 0x000035CF File Offset: 0x000017CF
		public unsafe static Shader _shaderStereoPacking
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DisplayUGUI.NativeFieldInfoPtr__shaderStereoPacking, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisplayUGUI.NativeFieldInfoPtr__shaderStereoPacking, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000035E4 File Offset: 0x000017E4
		// (set) Token: 0x06000044 RID: 68 RVA: 0x0000360F File Offset: 0x0000180F
		public unsafe static Shader _shaderAlphaPacking
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DisplayUGUI.NativeFieldInfoPtr__shaderAlphaPacking, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisplayUGUI.NativeFieldInfoPtr__shaderAlphaPacking, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003624 File Offset: 0x00001824
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000364F File Offset: 0x0000184F
		public unsafe static Shader _shaderAndroidOES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DisplayUGUI.NativeFieldInfoPtr__shaderAndroidOES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisplayUGUI.NativeFieldInfoPtr__shaderAndroidOES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003664 File Offset: 0x00001864
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000368F File Offset: 0x0000188F
		public unsafe static Shader _shaderAndroidOESAlphaPacking
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DisplayUGUI.NativeFieldInfoPtr__shaderAndroidOESAlphaPacking, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisplayUGUI.NativeFieldInfoPtr__shaderAndroidOESAlphaPacking, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000036A4 File Offset: 0x000018A4
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000036CC File Offset: 0x000018CC
		public unsafe bool _isUserMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__isUserMaterial);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__isUserMaterial)) = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000036F0 File Offset: 0x000018F0
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00003724 File Offset: 0x00001924
		public unsafe Material _material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000374C File Offset: 0x0000194C
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003780 File Offset: 0x00001980
		public unsafe List<UIVertex> _vertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__vertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UIVertex>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayUGUI.NativeFieldInfoPtr__vertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000037A8 File Offset: 0x000019A8
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000037D3 File Offset: 0x000019D3
		public unsafe static List<int> QuadIndices
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DisplayUGUI.NativeFieldInfoPtr_QuadIndices, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisplayUGUI.NativeFieldInfoPtr_QuadIndices, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr__mediaPlayer;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr__defaultTexture;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr__uvRect;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr__setNativeSize;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr__scaleMode;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr__noDefaultDisplay;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr__displayInEditor;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr__lastWidth;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr__lastHeight;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr__lastOrientation;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr__flipY;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr__lastTexture;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr__shaderStereoPacking;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr__shaderAlphaPacking;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr__shaderAndroidOES;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr__shaderAndroidOESAlphaPacking;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr__isUserMaterial;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr__material;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr__vertices;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_QuadIndices;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultTexture_Public_get_Texture_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultTexture_Public_set_Void_Texture_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_UVRect_Public_get_Rect_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_set_UVRect_Public_set_Void_Rect_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplyNativeSize_Public_get_Boolean_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_set_ApplyNativeSize_Public_set_Void_Boolean_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_get_ScaleMode_Public_get_ScaleMode_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_set_ScaleMode_Public_set_Void_ScaleMode_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_get_NoDefaultDisplay_Public_get_Boolean_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_set_NoDefaultDisplay_Public_set_Void_Boolean_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayInEditor_Public_get_Boolean_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_set_DisplayInEditor_Public_set_Void_Boolean_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_Void_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_OnMediaPlayerEvent_Private_Void_MediaPlayer_EventType_ErrorCode_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_EnsureShader_Private_Static_Shader_Shader_String_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAlphaPackingShader_Private_Static_Shader_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_EnsureStereoPackingShader_Private_Static_Shader_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAndroidOESShader_Private_Shader_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAndroidOESAlphaPackingShader_Private_Static_Shader_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_Start_Protected_Virtual_Void_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_GetRequiredShader_Private_Shader_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_get_mainTexture_Public_Virtual_get_Texture_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_HasValidTexture_Public_Boolean_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_UpdateInternalMaterial_Private_Void_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentMediaPlayer_Public_get_MediaPlayer_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentMediaPlayer_Public_set_Void_MediaPlayer_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_get_uvRect_Public_get_Rect_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_set_uvRect_Public_set_Void_Rect_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeSize_Public_Virtual_Void_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr__OnFillVBO_Private_Void_List_1_UIVertex_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_GetDrawingDimensions_Private_Vector4_ScaleMode_byref_Rect_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
