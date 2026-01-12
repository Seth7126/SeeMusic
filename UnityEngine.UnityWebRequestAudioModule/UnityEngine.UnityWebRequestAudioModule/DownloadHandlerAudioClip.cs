using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Unity.Collections;

namespace UnityEngine.Networking
{
	// Token: 0x02000003 RID: 3
	public sealed class DownloadHandlerAudioClip : DownloadHandler
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002154 File Offset: 0x00000354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184010, XrefRangeEnd = 1184012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Create(DownloadHandlerAudioClip obj, string url, AudioType audioType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_Create_Private_Static_IntPtr_DownloadHandlerAudioClip_String_AudioType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021D8 File Offset: 0x000003D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184012, XrefRangeEnd = 1184014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalCreateAudioClip(string url, AudioType audioType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_InternalCreateAudioClip_Private_Void_String_AudioType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002244 File Offset: 0x00000444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184014, XrefRangeEnd = 1184017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DownloadHandlerAudioClip(string url, AudioType audioType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr__ctor_Public_Void_String_AudioType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022BC File Offset: 0x000004BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override NativeArray<byte> GetNativeData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_GetNativeData_Protected_Virtual_NativeArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<byte>(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002308 File Offset: 0x00000508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000234C File Offset: 0x0000054C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184017, XrefRangeEnd = 1184024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_GetText_Protected_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002398 File Offset: 0x00000598
		public unsafe AudioClip audioClip
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184024, XrefRangeEnd = 1184026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_get_audioClip_Public_get_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023F0 File Offset: 0x000005F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1184032, RefRangeEnd = 1184038, XrefRangeStart = 1184026, XrefRangeEnd = 1184032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip GetContent(UnityWebRequest www)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(www);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DownloadHandlerAudioClip.NativeMethodInfoPtr_GetContent_Public_Static_AudioClip_UnityWebRequest_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002450 File Offset: 0x00000650
		// Note: this type is marked as 'beforefieldinit'.
		static DownloadHandlerAudioClip()
		{
			Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestAudioModule.dll", "UnityEngine.Networking", "DownloadHandlerAudioClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr);
			DownloadHandlerAudioClip.NativeFieldInfoPtr_m_NativeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, "m_NativeData");
			DownloadHandlerAudioClip.NativeMethodInfoPtr_Create_Private_Static_IntPtr_DownloadHandlerAudioClip_String_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663298);
			DownloadHandlerAudioClip.NativeMethodInfoPtr_InternalCreateAudioClip_Private_Void_String_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663299);
			DownloadHandlerAudioClip.NativeMethodInfoPtr__ctor_Public_Void_String_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663300);
			DownloadHandlerAudioClip.NativeMethodInfoPtr_GetNativeData_Protected_Virtual_NativeArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663301);
			DownloadHandlerAudioClip.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663302);
			DownloadHandlerAudioClip.NativeMethodInfoPtr_GetText_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663303);
			DownloadHandlerAudioClip.NativeMethodInfoPtr_get_audioClip_Public_get_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663304);
			DownloadHandlerAudioClip.NativeMethodInfoPtr_GetContent_Public_Static_AudioClip_UnityWebRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DownloadHandlerAudioClip>.NativeClassPtr, 100663305);
			DownloadHandlerAudioClip.get_streamAudioDelegateField = IL2CPP.ResolveICall<DownloadHandlerAudioClip.get_streamAudioDelegate>("UnityEngine.Networking.DownloadHandlerAudioClip::get_streamAudio");
			DownloadHandlerAudioClip.set_streamAudioDelegateField = IL2CPP.ResolveICall<DownloadHandlerAudioClip.set_streamAudioDelegate>("UnityEngine.Networking.DownloadHandlerAudioClip::set_streamAudio");
			DownloadHandlerAudioClip.get_compressedDelegateField = IL2CPP.ResolveICall<DownloadHandlerAudioClip.get_compressedDelegate>("UnityEngine.Networking.DownloadHandlerAudioClip::get_compressed");
			DownloadHandlerAudioClip.set_compressedDelegateField = IL2CPP.ResolveICall<DownloadHandlerAudioClip.set_compressedDelegate>("UnityEngine.Networking.DownloadHandlerAudioClip::set_compressed");
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002570 File Offset: 0x00000770
		public DownloadHandlerAudioClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000257C File Offset: 0x0000077C
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000025B0 File Offset: 0x000007B0
		public unsafe NativeArray<byte> m_NativeData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DownloadHandlerAudioClip.NativeFieldInfoPtr_m_NativeData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DownloadHandlerAudioClip.NativeFieldInfoPtr_m_NativeData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000025D5 File Offset: 0x000007D5
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000025E7 File Offset: 0x000007E7
		public bool streamAudio
		{
			get
			{
				return DownloadHandlerAudioClip.get_streamAudioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				DownloadHandlerAudioClip.set_streamAudioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000025FD File Offset: 0x000007FD
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000260F File Offset: 0x0000080F
		public bool compressed
		{
			get
			{
				return DownloadHandlerAudioClip.get_compressedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				DownloadHandlerAudioClip.set_compressedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_m_NativeData;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Static_IntPtr_DownloadHandlerAudioClip_String_AudioType_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_InternalCreateAudioClip_Private_Void_String_AudioType_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_AudioType_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeData_Protected_Virtual_NativeArray_1_Byte_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_GetText_Protected_Virtual_String_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_get_audioClip_Public_get_AudioClip_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_GetContent_Public_Static_AudioClip_UnityWebRequest_0;

		// Token: 0x0400000B RID: 11
		private static readonly DownloadHandlerAudioClip.get_streamAudioDelegate get_streamAudioDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly DownloadHandlerAudioClip.set_streamAudioDelegate set_streamAudioDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly DownloadHandlerAudioClip.get_compressedDelegate get_compressedDelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly DownloadHandlerAudioClip.set_compressedDelegate set_compressedDelegateField;

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000018 RID: 24
		private delegate bool get_streamAudioDelegate(IntPtr @this);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600001A RID: 26
		private delegate void set_streamAudioDelegate(IntPtr @this, bool value);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600001C RID: 28
		private delegate bool get_compressedDelegate(IntPtr @this);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600001E RID: 30
		private delegate void set_compressedDelegate(IntPtr @this, bool value);
	}
}
