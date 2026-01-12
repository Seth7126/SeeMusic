using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000045 RID: 69
	[Serializable]
	public sealed class GUISkin : ScriptableObject
	{
		// Token: 0x06000372 RID: 882 RVA: 0x0000FF9C File Offset: 0x0000E19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087207, XrefRangeEnd = 1087219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUISkin()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUISkin>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087219, XrefRangeEnd = 1087226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_OnEnable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0001002C File Offset: 0x0000E22C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087226, XrefRangeEnd = 1087233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CleanupRoots()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_CleanupRoots_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00010060 File Offset: 0x0000E260
		// (set) Token: 0x06000376 RID: 886 RVA: 0x000100B8 File Offset: 0x0000E2B8
		public unsafe Font font
		{
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 635087, RefRangeEnd = 635193, XrefRangeStart = 635087, XrefRangeEnd = 635193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_font_Public_get_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087233, XrefRangeEnd = 1087252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_font_Public_set_Void_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00010114 File Offset: 0x0000E314
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0001016C File Offset: 0x0000E36C
		public unsafe GUIStyle box
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_box_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087252, XrefRangeEnd = 1087260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_box_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000101C8 File Offset: 0x0000E3C8
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00010220 File Offset: 0x0000E420
		public unsafe GUIStyle label
		{
			[CallerCount(41)]
			[CachedScanResults(RefRangeStart = 628198, RefRangeEnd = 628239, XrefRangeStart = 628198, XrefRangeEnd = 628239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_label_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087260, XrefRangeEnd = 1087268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_label_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0001027C File Offset: 0x0000E47C
		// (set) Token: 0x0600037C RID: 892 RVA: 0x000102D4 File Offset: 0x0000E4D4
		public unsafe GUIStyle textField
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 663735, RefRangeEnd = 663753, XrefRangeStart = 663735, XrefRangeEnd = 663753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_textField_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087268, XrefRangeEnd = 1087276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_textField_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00010330 File Offset: 0x0000E530
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00010388 File Offset: 0x0000E588
		public unsafe GUIStyle textArea
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 649186, RefRangeEnd = 649213, XrefRangeStart = 649186, XrefRangeEnd = 649213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_textArea_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087276, XrefRangeEnd = 1087284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_textArea_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600037F RID: 895 RVA: 0x000103E4 File Offset: 0x0000E5E4
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0001043C File Offset: 0x0000E63C
		public unsafe GUIStyle button
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 661828, RefRangeEnd = 661850, XrefRangeStart = 661828, XrefRangeEnd = 661850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_button_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087284, XrefRangeEnd = 1087292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_button_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00010498 File Offset: 0x0000E698
		// (set) Token: 0x06000382 RID: 898 RVA: 0x000104F0 File Offset: 0x0000E6F0
		public unsafe GUIStyle toggle
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 627315, RefRangeEnd = 627322, XrefRangeStart = 627315, XrefRangeEnd = 627322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_toggle_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087292, XrefRangeEnd = 1087300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_toggle_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0001054C File Offset: 0x0000E74C
		// (set) Token: 0x06000384 RID: 900 RVA: 0x000105A4 File Offset: 0x0000E7A4
		public unsafe GUIStyle window
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 626443, RefRangeEnd = 626452, XrefRangeStart = 626443, XrefRangeEnd = 626452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_window_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087300, XrefRangeEnd = 1087308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_window_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00010600 File Offset: 0x0000E800
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00010658 File Offset: 0x0000E858
		public unsafe GUIStyle horizontalSlider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalSlider_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087308, XrefRangeEnd = 1087316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalSlider_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000387 RID: 903 RVA: 0x000106B4 File Offset: 0x0000E8B4
		// (set) Token: 0x06000388 RID: 904 RVA: 0x0001070C File Offset: 0x0000E90C
		public unsafe GUIStyle horizontalSliderThumb
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 649315, RefRangeEnd = 649320, XrefRangeStart = 649315, XrefRangeEnd = 649320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalSliderThumb_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087316, XrefRangeEnd = 1087324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalSliderThumb_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00010768 File Offset: 0x0000E968
		// (set) Token: 0x0600038A RID: 906 RVA: 0x000107C0 File Offset: 0x0000E9C0
		public unsafe GUIStyle horizontalSliderThumbExtent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalSliderThumbExtent_Internal_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087324, XrefRangeEnd = 1087332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalSliderThumbExtent_Internal_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0001081C File Offset: 0x0000EA1C
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00010874 File Offset: 0x0000EA74
		public unsafe GUIStyle sliderMixed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_sliderMixed_Internal_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087332, XrefRangeEnd = 1087340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_sliderMixed_Internal_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600038D RID: 909 RVA: 0x000108D0 File Offset: 0x0000EAD0
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00010928 File Offset: 0x0000EB28
		public unsafe GUIStyle verticalSlider
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalSlider_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087340, XrefRangeEnd = 1087348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalSlider_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00010984 File Offset: 0x0000EB84
		// (set) Token: 0x06000390 RID: 912 RVA: 0x000109DC File Offset: 0x0000EBDC
		public unsafe GUIStyle verticalSliderThumb
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalSliderThumb_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087348, XrefRangeEnd = 1087356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalSliderThumb_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00010A38 File Offset: 0x0000EC38
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00010A90 File Offset: 0x0000EC90
		public unsafe GUIStyle verticalSliderThumbExtent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalSliderThumbExtent_Internal_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087356, XrefRangeEnd = 1087364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalSliderThumbExtent_Internal_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00010AEC File Offset: 0x0000ECEC
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00010B44 File Offset: 0x0000ED44
		public unsafe GUIStyle horizontalScrollbar
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1087364, RefRangeEnd = 1087366, XrefRangeStart = 1087364, XrefRangeEnd = 1087364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalScrollbar_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087366, XrefRangeEnd = 1087374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalScrollbar_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00010BF8 File Offset: 0x0000EDF8
		public unsafe GUIStyle horizontalScrollbarThumb
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalScrollbarThumb_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087374, XrefRangeEnd = 1087382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalScrollbarThumb_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00010C54 File Offset: 0x0000EE54
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00010CAC File Offset: 0x0000EEAC
		public unsafe GUIStyle horizontalScrollbarLeftButton
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalScrollbarLeftButton_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087382, XrefRangeEnd = 1087390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalScrollbarLeftButton_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00010D08 File Offset: 0x0000EF08
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00010D60 File Offset: 0x0000EF60
		public unsafe GUIStyle horizontalScrollbarRightButton
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1043362, RefRangeEnd = 1043366, XrefRangeStart = 1043362, XrefRangeEnd = 1043366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_horizontalScrollbarRightButton_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087390, XrefRangeEnd = 1087398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_horizontalScrollbarRightButton_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00010DBC File Offset: 0x0000EFBC
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00010E14 File Offset: 0x0000F014
		public unsafe GUIStyle verticalScrollbar
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1087398, RefRangeEnd = 1087400, XrefRangeStart = 1087398, XrefRangeEnd = 1087398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalScrollbar_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087400, XrefRangeEnd = 1087408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalScrollbar_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00010E70 File Offset: 0x0000F070
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00010EC8 File Offset: 0x0000F0C8
		public unsafe GUIStyle verticalScrollbarThumb
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 624111, RefRangeEnd = 624113, XrefRangeStart = 624111, XrefRangeEnd = 624113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalScrollbarThumb_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087408, XrefRangeEnd = 1087416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalScrollbarThumb_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00010F24 File Offset: 0x0000F124
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00010F7C File Offset: 0x0000F17C
		public unsafe GUIStyle verticalScrollbarUpButton
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalScrollbarUpButton_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087416, XrefRangeEnd = 1087424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalScrollbarUpButton_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00010FD8 File Offset: 0x0000F1D8
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00011030 File Offset: 0x0000F230
		public unsafe GUIStyle verticalScrollbarDownButton
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_verticalScrollbarDownButton_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087424, XrefRangeEnd = 1087432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_verticalScrollbarDownButton_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0001108C File Offset: 0x0000F28C
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x000110E4 File Offset: 0x0000F2E4
		public unsafe GUIStyle scrollView
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_scrollView_Public_get_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087432, XrefRangeEnd = 1087440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_scrollView_Public_set_Void_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00011140 File Offset: 0x0000F340
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00011198 File Offset: 0x0000F398
		public unsafe Il2CppReferenceArray<GUIStyle> customStyles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_customStyles_Public_get_Il2CppReferenceArray_1_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIStyle>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087440, XrefRangeEnd = 1087448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_set_customStyles_Public_set_Void_Il2CppReferenceArray_1_GUIStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x000111F4 File Offset: 0x0000F3F4
		public unsafe GUISettings settings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_settings_Public_get_GUISettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUISettings>(intPtr3) : null;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0001124C File Offset: 0x0000F44C
		public unsafe static GUIStyle error
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1087464, RefRangeEnd = 1087469, XrefRangeStart = 1087448, XrefRangeEnd = 1087464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_get_error_Internal_Static_get_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00011294 File Offset: 0x0000F494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Apply()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_Apply_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x000112D8 File Offset: 0x0000F4D8
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 1087806, RefRangeEnd = 1087835, XrefRangeStart = 1087469, XrefRangeEnd = 1087806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildStyleCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_BuildStyleCache_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001131C File Offset: 0x0000F51C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1087879, RefRangeEnd = 1087886, XrefRangeStart = 1087835, XrefRangeEnd = 1087879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIStyle GetStyle(string styleName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(styleName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_GetStyle_Public_GUIStyle_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001138C File Offset: 0x0000F58C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1087890, RefRangeEnd = 1087900, XrefRangeStart = 1087886, XrefRangeEnd = 1087890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUIStyle FindStyle(string styleName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(styleName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_FindStyle_Public_GUIStyle_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000113FC File Offset: 0x0000F5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087900, XrefRangeEnd = 1087910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeCurrent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_MakeCurrent_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00011440 File Offset: 0x0000F640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087910, XrefRangeEnd = 1087920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00011498 File Offset: 0x0000F698
		// Note: this type is marked as 'beforefieldinit'.
		static GUISkin()
		{
			Il2CppClassPointerStore<GUISkin>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUISkin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUISkin>.NativeClassPtr);
			GUISkin.NativeFieldInfoPtr_m_Font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_Font");
			GUISkin.NativeFieldInfoPtr_m_box = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_box");
			GUISkin.NativeFieldInfoPtr_m_button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_button");
			GUISkin.NativeFieldInfoPtr_m_toggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_toggle");
			GUISkin.NativeFieldInfoPtr_m_label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_label");
			GUISkin.NativeFieldInfoPtr_m_textField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_textField");
			GUISkin.NativeFieldInfoPtr_m_textArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_textArea");
			GUISkin.NativeFieldInfoPtr_m_window = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_window");
			GUISkin.NativeFieldInfoPtr_m_horizontalSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalSlider");
			GUISkin.NativeFieldInfoPtr_m_horizontalSliderThumb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalSliderThumb");
			GUISkin.NativeFieldInfoPtr_m_horizontalSliderThumbExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalSliderThumbExtent");
			GUISkin.NativeFieldInfoPtr_m_verticalSlider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalSlider");
			GUISkin.NativeFieldInfoPtr_m_verticalSliderThumb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalSliderThumb");
			GUISkin.NativeFieldInfoPtr_m_verticalSliderThumbExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalSliderThumbExtent");
			GUISkin.NativeFieldInfoPtr_m_SliderMixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_SliderMixed");
			GUISkin.NativeFieldInfoPtr_m_horizontalScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalScrollbar");
			GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarThumb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalScrollbarThumb");
			GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarLeftButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalScrollbarLeftButton");
			GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarRightButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_horizontalScrollbarRightButton");
			GUISkin.NativeFieldInfoPtr_m_verticalScrollbar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalScrollbar");
			GUISkin.NativeFieldInfoPtr_m_verticalScrollbarThumb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalScrollbarThumb");
			GUISkin.NativeFieldInfoPtr_m_verticalScrollbarUpButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalScrollbarUpButton");
			GUISkin.NativeFieldInfoPtr_m_verticalScrollbarDownButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_verticalScrollbarDownButton");
			GUISkin.NativeFieldInfoPtr_m_ScrollView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_ScrollView");
			GUISkin.NativeFieldInfoPtr_m_CustomStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_CustomStyles");
			GUISkin.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_Settings");
			GUISkin.NativeFieldInfoPtr_ms_Error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "ms_Error");
			GUISkin.NativeFieldInfoPtr_m_Styles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_Styles");
			GUISkin.NativeFieldInfoPtr_m_SkinChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "m_SkinChanged");
			GUISkin.NativeFieldInfoPtr_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "current");
			GUISkin.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663606);
			GUISkin.NativeMethodInfoPtr_OnEnable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663607);
			GUISkin.NativeMethodInfoPtr_CleanupRoots_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663608);
			GUISkin.NativeMethodInfoPtr_get_font_Public_get_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663609);
			GUISkin.NativeMethodInfoPtr_set_font_Public_set_Void_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663610);
			GUISkin.NativeMethodInfoPtr_get_box_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663611);
			GUISkin.NativeMethodInfoPtr_set_box_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663612);
			GUISkin.NativeMethodInfoPtr_get_label_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663613);
			GUISkin.NativeMethodInfoPtr_set_label_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663614);
			GUISkin.NativeMethodInfoPtr_get_textField_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663615);
			GUISkin.NativeMethodInfoPtr_set_textField_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663616);
			GUISkin.NativeMethodInfoPtr_get_textArea_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663617);
			GUISkin.NativeMethodInfoPtr_set_textArea_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663618);
			GUISkin.NativeMethodInfoPtr_get_button_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663619);
			GUISkin.NativeMethodInfoPtr_set_button_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663620);
			GUISkin.NativeMethodInfoPtr_get_toggle_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663621);
			GUISkin.NativeMethodInfoPtr_set_toggle_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663622);
			GUISkin.NativeMethodInfoPtr_get_window_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663623);
			GUISkin.NativeMethodInfoPtr_set_window_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663624);
			GUISkin.NativeMethodInfoPtr_get_horizontalSlider_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663625);
			GUISkin.NativeMethodInfoPtr_set_horizontalSlider_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663626);
			GUISkin.NativeMethodInfoPtr_get_horizontalSliderThumb_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663627);
			GUISkin.NativeMethodInfoPtr_set_horizontalSliderThumb_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663628);
			GUISkin.NativeMethodInfoPtr_get_horizontalSliderThumbExtent_Internal_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663629);
			GUISkin.NativeMethodInfoPtr_set_horizontalSliderThumbExtent_Internal_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663630);
			GUISkin.NativeMethodInfoPtr_get_sliderMixed_Internal_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663631);
			GUISkin.NativeMethodInfoPtr_set_sliderMixed_Internal_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663632);
			GUISkin.NativeMethodInfoPtr_get_verticalSlider_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663633);
			GUISkin.NativeMethodInfoPtr_set_verticalSlider_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663634);
			GUISkin.NativeMethodInfoPtr_get_verticalSliderThumb_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663635);
			GUISkin.NativeMethodInfoPtr_set_verticalSliderThumb_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663636);
			GUISkin.NativeMethodInfoPtr_get_verticalSliderThumbExtent_Internal_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663637);
			GUISkin.NativeMethodInfoPtr_set_verticalSliderThumbExtent_Internal_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663638);
			GUISkin.NativeMethodInfoPtr_get_horizontalScrollbar_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663639);
			GUISkin.NativeMethodInfoPtr_set_horizontalScrollbar_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663640);
			GUISkin.NativeMethodInfoPtr_get_horizontalScrollbarThumb_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663641);
			GUISkin.NativeMethodInfoPtr_set_horizontalScrollbarThumb_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663642);
			GUISkin.NativeMethodInfoPtr_get_horizontalScrollbarLeftButton_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663643);
			GUISkin.NativeMethodInfoPtr_set_horizontalScrollbarLeftButton_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663644);
			GUISkin.NativeMethodInfoPtr_get_horizontalScrollbarRightButton_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663645);
			GUISkin.NativeMethodInfoPtr_set_horizontalScrollbarRightButton_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663646);
			GUISkin.NativeMethodInfoPtr_get_verticalScrollbar_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663647);
			GUISkin.NativeMethodInfoPtr_set_verticalScrollbar_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663648);
			GUISkin.NativeMethodInfoPtr_get_verticalScrollbarThumb_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663649);
			GUISkin.NativeMethodInfoPtr_set_verticalScrollbarThumb_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663650);
			GUISkin.NativeMethodInfoPtr_get_verticalScrollbarUpButton_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663651);
			GUISkin.NativeMethodInfoPtr_set_verticalScrollbarUpButton_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663652);
			GUISkin.NativeMethodInfoPtr_get_verticalScrollbarDownButton_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663653);
			GUISkin.NativeMethodInfoPtr_set_verticalScrollbarDownButton_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663654);
			GUISkin.NativeMethodInfoPtr_get_scrollView_Public_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663655);
			GUISkin.NativeMethodInfoPtr_set_scrollView_Public_set_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663656);
			GUISkin.NativeMethodInfoPtr_get_customStyles_Public_get_Il2CppReferenceArray_1_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663657);
			GUISkin.NativeMethodInfoPtr_set_customStyles_Public_set_Void_Il2CppReferenceArray_1_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663658);
			GUISkin.NativeMethodInfoPtr_get_settings_Public_get_GUISettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663659);
			GUISkin.NativeMethodInfoPtr_get_error_Internal_Static_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663660);
			GUISkin.NativeMethodInfoPtr_Apply_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663661);
			GUISkin.NativeMethodInfoPtr_BuildStyleCache_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663662);
			GUISkin.NativeMethodInfoPtr_GetStyle_Public_GUIStyle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663663);
			GUISkin.NativeMethodInfoPtr_FindStyle_Public_GUIStyle_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663664);
			GUISkin.NativeMethodInfoPtr_MakeCurrent_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663665);
			GUISkin.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, 100663666);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		public GUISkin(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00011BF0 File Offset: 0x0000FDF0
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00011C24 File Offset: 0x0000FE24
		public unsafe Font m_Font
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_Font);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_Font), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00011C4C File Offset: 0x0000FE4C
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00011C80 File Offset: 0x0000FE80
		public unsafe GUIStyle m_box
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_box);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_box), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00011CA8 File Offset: 0x0000FEA8
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00011CDC File Offset: 0x0000FEDC
		public unsafe GUIStyle m_button
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_button);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_button), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00011D04 File Offset: 0x0000FF04
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00011D38 File Offset: 0x0000FF38
		public unsafe GUIStyle m_toggle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_toggle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_toggle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00011D60 File Offset: 0x0000FF60
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00011D94 File Offset: 0x0000FF94
		public unsafe GUIStyle m_label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_label);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_label), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00011DBC File Offset: 0x0000FFBC
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00011DF0 File Offset: 0x0000FFF0
		public unsafe GUIStyle m_textField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_textField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_textField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00011E18 File Offset: 0x00010018
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00011E4C File Offset: 0x0001004C
		public unsafe GUIStyle m_textArea
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_textArea);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_textArea), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00011E74 File Offset: 0x00010074
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00011EA8 File Offset: 0x000100A8
		public unsafe GUIStyle m_window
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_window);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_window), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00011ED0 File Offset: 0x000100D0
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00011F04 File Offset: 0x00010104
		public unsafe GUIStyle m_horizontalSlider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalSlider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalSlider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00011F2C File Offset: 0x0001012C
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00011F60 File Offset: 0x00010160
		public unsafe GUIStyle m_horizontalSliderThumb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalSliderThumb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalSliderThumb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00011F88 File Offset: 0x00010188
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00011FBC File Offset: 0x000101BC
		public unsafe GUIStyle m_horizontalSliderThumbExtent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalSliderThumbExtent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalSliderThumbExtent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00011FE4 File Offset: 0x000101E4
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00012018 File Offset: 0x00010218
		public unsafe GUIStyle m_verticalSlider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalSlider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalSlider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00012040 File Offset: 0x00010240
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00012074 File Offset: 0x00010274
		public unsafe GUIStyle m_verticalSliderThumb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalSliderThumb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalSliderThumb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0001209C File Offset: 0x0001029C
		// (set) Token: 0x060003CC RID: 972 RVA: 0x000120D0 File Offset: 0x000102D0
		public unsafe GUIStyle m_verticalSliderThumbExtent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalSliderThumbExtent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalSliderThumbExtent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000120F8 File Offset: 0x000102F8
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0001212C File Offset: 0x0001032C
		public unsafe GUIStyle m_SliderMixed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_SliderMixed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_SliderMixed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00012154 File Offset: 0x00010354
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00012188 File Offset: 0x00010388
		public unsafe GUIStyle m_horizontalScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x000121B0 File Offset: 0x000103B0
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x000121E4 File Offset: 0x000103E4
		public unsafe GUIStyle m_horizontalScrollbarThumb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarThumb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarThumb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0001220C File Offset: 0x0001040C
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00012240 File Offset: 0x00010440
		public unsafe GUIStyle m_horizontalScrollbarLeftButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarLeftButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarLeftButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00012268 File Offset: 0x00010468
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x0001229C File Offset: 0x0001049C
		public unsafe GUIStyle m_horizontalScrollbarRightButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarRightButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_horizontalScrollbarRightButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x000122C4 File Offset: 0x000104C4
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x000122F8 File Offset: 0x000104F8
		public unsafe GUIStyle m_verticalScrollbar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00012320 File Offset: 0x00010520
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00012354 File Offset: 0x00010554
		public unsafe GUIStyle m_verticalScrollbarThumb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbarThumb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbarThumb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0001237C File Offset: 0x0001057C
		// (set) Token: 0x060003DC RID: 988 RVA: 0x000123B0 File Offset: 0x000105B0
		public unsafe GUIStyle m_verticalScrollbarUpButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbarUpButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbarUpButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003DD RID: 989 RVA: 0x000123D8 File Offset: 0x000105D8
		// (set) Token: 0x060003DE RID: 990 RVA: 0x0001240C File Offset: 0x0001060C
		public unsafe GUIStyle m_verticalScrollbarDownButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbarDownButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_verticalScrollbarDownButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00012434 File Offset: 0x00010634
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00012468 File Offset: 0x00010668
		public unsafe GUIStyle m_ScrollView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_ScrollView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_ScrollView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00012490 File Offset: 0x00010690
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x000124C4 File Offset: 0x000106C4
		public unsafe Il2CppReferenceArray<GUIStyle> m_CustomStyles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_CustomStyles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIStyle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_CustomStyles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x000124EC File Offset: 0x000106EC
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00012520 File Offset: 0x00010720
		public unsafe GUISettings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUISettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00012548 File Offset: 0x00010748
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00012573 File Offset: 0x00010773
		public unsafe static GUIStyle ms_Error
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUISkin.NativeFieldInfoPtr_ms_Error, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUISkin.NativeFieldInfoPtr_ms_Error, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00012588 File Offset: 0x00010788
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x000125BC File Offset: 0x000107BC
		public unsafe Dictionary<string, GUIStyle> m_Styles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_Styles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GUIStyle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUISkin.NativeFieldInfoPtr_m_Styles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000125E4 File Offset: 0x000107E4
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0001260F File Offset: 0x0001080F
		public unsafe static GUISkin.SkinChangedDelegate m_SkinChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUISkin.NativeFieldInfoPtr_m_SkinChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUISkin.SkinChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUISkin.NativeFieldInfoPtr_m_SkinChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00012624 File Offset: 0x00010824
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x0001264F File Offset: 0x0001084F
		public unsafe static GUISkin current
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUISkin.NativeFieldInfoPtr_current, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUISkin>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUISkin.NativeFieldInfoPtr_current, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeFieldInfoPtr_m_Font;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeFieldInfoPtr_m_box;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeFieldInfoPtr_m_button;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeFieldInfoPtr_m_toggle;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeFieldInfoPtr_m_label;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeFieldInfoPtr_m_textField;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeFieldInfoPtr_m_textArea;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeFieldInfoPtr_m_window;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalSlider;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalSliderThumb;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalSliderThumbExtent;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalSlider;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalSliderThumb;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalSliderThumbExtent;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeFieldInfoPtr_m_SliderMixed;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalScrollbar;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalScrollbarThumb;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalScrollbarLeftButton;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeFieldInfoPtr_m_horizontalScrollbarRightButton;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalScrollbar;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalScrollbarThumb;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalScrollbarUpButton;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeFieldInfoPtr_m_verticalScrollbarDownButton;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollView;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomStyles;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeFieldInfoPtr_ms_Error;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeFieldInfoPtr_m_Styles;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeFieldInfoPtr_m_SkinChanged;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeFieldInfoPtr_current;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Internal_Void_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_CleanupRoots_Internal_Static_Void_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_get_font_Public_get_Font_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_set_font_Public_set_Void_Font_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_get_box_Public_get_GUIStyle_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_set_box_Public_set_Void_GUIStyle_0;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeMethodInfoPtr_get_label_Public_get_GUIStyle_0;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr_set_label_Public_set_Void_GUIStyle_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_get_textField_Public_get_GUIStyle_0;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_set_textField_Public_set_Void_GUIStyle_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr_get_textArea_Public_get_GUIStyle_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_set_textArea_Public_set_Void_GUIStyle_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_get_button_Public_get_GUIStyle_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_set_button_Public_set_Void_GUIStyle_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_get_toggle_Public_get_GUIStyle_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_set_toggle_Public_set_Void_GUIStyle_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_get_window_Public_get_GUIStyle_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_set_window_Public_set_Void_GUIStyle_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalSlider_Public_get_GUIStyle_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalSlider_Public_set_Void_GUIStyle_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalSliderThumb_Public_get_GUIStyle_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalSliderThumb_Public_set_Void_GUIStyle_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalSliderThumbExtent_Internal_get_GUIStyle_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalSliderThumbExtent_Internal_set_Void_GUIStyle_0;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeMethodInfoPtr_get_sliderMixed_Internal_get_GUIStyle_0;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeMethodInfoPtr_set_sliderMixed_Internal_set_Void_GUIStyle_0;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalSlider_Public_get_GUIStyle_0;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalSlider_Public_set_Void_GUIStyle_0;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalSliderThumb_Public_get_GUIStyle_0;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalSliderThumb_Public_set_Void_GUIStyle_0;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalSliderThumbExtent_Internal_get_GUIStyle_0;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalSliderThumbExtent_Internal_set_Void_GUIStyle_0;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalScrollbar_Public_get_GUIStyle_0;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScrollbar_Public_set_Void_GUIStyle_0;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalScrollbarThumb_Public_get_GUIStyle_0;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScrollbarThumb_Public_set_Void_GUIStyle_0;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalScrollbarLeftButton_Public_get_GUIStyle_0;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScrollbarLeftButton_Public_set_Void_GUIStyle_0;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalScrollbarRightButton_Public_get_GUIStyle_0;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalScrollbarRightButton_Public_set_Void_GUIStyle_0;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalScrollbar_Public_get_GUIStyle_0;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalScrollbar_Public_set_Void_GUIStyle_0;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalScrollbarThumb_Public_get_GUIStyle_0;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalScrollbarThumb_Public_set_Void_GUIStyle_0;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalScrollbarUpButton_Public_get_GUIStyle_0;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalScrollbarUpButton_Public_set_Void_GUIStyle_0;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalScrollbarDownButton_Public_get_GUIStyle_0;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalScrollbarDownButton_Public_set_Void_GUIStyle_0;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollView_Public_get_GUIStyle_0;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeMethodInfoPtr_set_scrollView_Public_set_Void_GUIStyle_0;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_get_customStyles_Public_get_Il2CppReferenceArray_1_GUIStyle_0;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeMethodInfoPtr_set_customStyles_Public_set_Void_Il2CppReferenceArray_1_GUIStyle_0;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeMethodInfoPtr_get_settings_Public_get_GUISettings_0;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeMethodInfoPtr_get_error_Internal_Static_get_GUIStyle_0;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeMethodInfoPtr_Apply_Internal_Void_0;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_BuildStyleCache_Private_Void_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_GetStyle_Public_GUIStyle_String_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_FindStyle_Public_GUIStyle_String_0;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeMethodInfoPtr_MakeCurrent_Internal_Void_0;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0;

		// Token: 0x02000046 RID: 70
		public sealed class SkinChangedDelegate : MulticastDelegate
		{
			// Token: 0x060003ED RID: 1005 RVA: 0x00012664 File Offset: 0x00010864
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SkinChangedDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUISkin.SkinChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.SkinChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003EE RID: 1006 RVA: 0x000126DC File Offset: 0x000108DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUISkin.SkinChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x0001271E File Offset: 0x0001091E
			// Note: this type is marked as 'beforefieldinit'.
			static SkinChangedDelegate()
			{
				Il2CppClassPointerStore<GUISkin.SkinChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUISkin>.NativeClassPtr, "SkinChangedDelegate");
				GUISkin.SkinChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin.SkinChangedDelegate>.NativeClassPtr, 100663667);
				GUISkin.SkinChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUISkin.SkinChangedDelegate>.NativeClassPtr, 100663668);
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x00008F06 File Offset: 0x00007106
			public SkinChangedDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x0001275C File Offset: 0x0001095C
			public static implicit operator GUISkin.SkinChangedDelegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<GUISkin.SkinChangedDelegate>(A_0);
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x00012764 File Offset: 0x00010964
			public static GUISkin.SkinChangedDelegate operator +(GUISkin.SkinChangedDelegate A_0, GUISkin.SkinChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GUISkin.SkinChangedDelegate>();
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x00012772 File Offset: 0x00010972
			public static GUISkin.SkinChangedDelegate operator -(GUISkin.SkinChangedDelegate A_0, GUISkin.SkinChangedDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<GUISkin.SkinChangedDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04000238 RID: 568
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000239 RID: 569
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}
	}
}
