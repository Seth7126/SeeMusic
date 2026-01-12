using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class MediaReference : ScriptableObject
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
		public unsafe string Alias
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_get_Alias_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_set_Alias_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002150 File Offset: 0x00000350
		public unsafe MediaPath MediaPath
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_get_MediaPath_Public_get_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_set_MediaPath_Public_set_Void_MediaPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021AC File Offset: 0x000003AC
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000021FC File Offset: 0x000003FC
		public unsafe MediaHints Hints
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_get_Hints_Public_get_MediaHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_set_Hints_Public_set_Void_MediaHints_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002250 File Offset: 0x00000450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1055386, RefRangeEnd = 1055388, XrefRangeStart = 1055382, XrefRangeEnd = 1055386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaReference GetCurrentPlatformMediaReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_GetCurrentPlatformMediaReference_Public_MediaReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr3) : null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022A8 File Offset: 0x000004A8
		[CallerCount(0)]
		public unsafe MediaReference GetPlatformMediaReference(Platform platform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr_GetPlatformMediaReference_Public_MediaReference_Platform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr3) : null;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002310 File Offset: 0x00000510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055388, XrefRangeEnd = 1055405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaReference()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaReference>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaReference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000235C File Offset: 0x0000055C
		// Note: this type is marked as 'beforefieldinit'.
		static MediaReference()
		{
			Il2CppClassPointerStore<MediaReference>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaReference");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaReference>.NativeClassPtr);
			MediaReference.NativeFieldInfoPtr__alias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_alias");
			MediaReference.NativeFieldInfoPtr__mediaPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_mediaPath");
			MediaReference.NativeFieldInfoPtr__hints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_hints");
			MediaReference.NativeFieldInfoPtr__macOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_macOS");
			MediaReference.NativeFieldInfoPtr__windows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_windows");
			MediaReference.NativeFieldInfoPtr__android = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_android");
			MediaReference.NativeFieldInfoPtr__iOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_iOS");
			MediaReference.NativeFieldInfoPtr__tvOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_tvOS");
			MediaReference.NativeFieldInfoPtr__windowsUWP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_windowsUWP");
			MediaReference.NativeFieldInfoPtr__webGL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, "_webGL");
			MediaReference.NativeMethodInfoPtr_get_Alias_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663297);
			MediaReference.NativeMethodInfoPtr_set_Alias_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663298);
			MediaReference.NativeMethodInfoPtr_get_MediaPath_Public_get_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663299);
			MediaReference.NativeMethodInfoPtr_set_MediaPath_Public_set_Void_MediaPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663300);
			MediaReference.NativeMethodInfoPtr_get_Hints_Public_get_MediaHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663301);
			MediaReference.NativeMethodInfoPtr_set_Hints_Public_set_Void_MediaHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663302);
			MediaReference.NativeMethodInfoPtr_GetCurrentPlatformMediaReference_Public_MediaReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663303);
			MediaReference.NativeMethodInfoPtr_GetPlatformMediaReference_Public_MediaReference_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663304);
			MediaReference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaReference>.NativeClassPtr, 100663305);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002508 File Offset: 0x00000708
		public MediaReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002514 File Offset: 0x00000714
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000253D File Offset: 0x0000073D
		public unsafe string _alias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__alias);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__alias), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002564 File Offset: 0x00000764
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002598 File Offset: 0x00000798
		public unsafe MediaPath _mediaPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__mediaPath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPath>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__mediaPath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000025C0 File Offset: 0x000007C0
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000025E8 File Offset: 0x000007E8
		public unsafe MediaHints _hints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__hints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__hints)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000260C File Offset: 0x0000080C
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002640 File Offset: 0x00000840
		public unsafe MediaReference _macOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__macOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__macOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002668 File Offset: 0x00000868
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000269C File Offset: 0x0000089C
		public unsafe MediaReference _windows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__windows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__windows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000026C4 File Offset: 0x000008C4
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000026F8 File Offset: 0x000008F8
		public unsafe MediaReference _android
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__android);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__android), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002754 File Offset: 0x00000954
		public unsafe MediaReference _iOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__iOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__iOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000277C File Offset: 0x0000097C
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000027B0 File Offset: 0x000009B0
		public unsafe MediaReference _tvOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__tvOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__tvOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000027D8 File Offset: 0x000009D8
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000280C File Offset: 0x00000A0C
		public unsafe MediaReference _windowsUWP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__windowsUWP);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__windowsUWP), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002834 File Offset: 0x00000A34
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002868 File Offset: 0x00000A68
		public unsafe MediaReference _webGL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__webGL);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaReference.NativeFieldInfoPtr__webGL), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr__alias;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr__mediaPath;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr__hints;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr__macOS;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr__windows;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr__android;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr__iOS;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr__tvOS;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr__windowsUWP;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr__webGL;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_get_Alias_Public_get_String_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_set_Alias_Public_set_Void_String_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaPath_Public_get_MediaPath_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_set_MediaPath_Public_set_Void_MediaPath_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_get_Hints_Public_get_MediaHints_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_set_Hints_Public_set_Void_MediaHints_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPlatformMediaReference_Public_MediaReference_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformMediaReference_Public_MediaReference_Platform_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
