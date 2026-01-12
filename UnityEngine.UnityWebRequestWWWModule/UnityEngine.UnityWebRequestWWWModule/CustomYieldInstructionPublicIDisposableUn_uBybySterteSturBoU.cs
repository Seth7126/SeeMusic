using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;
using UnityEngine.Networking;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[ObfuscatedName("UnityEngine.WWW")]
	public class CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique : CustomYieldInstruction
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1183612, RefRangeEnd = 1183615, XrefRangeStart = 1183607, XrefRangeEnd = 1183612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique(string url)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020B4 File Offset: 0x000002B4
		public unsafe Il2CppStructArray<byte> bytes
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1183622, RefRangeEnd = 1183623, XrefRangeStart = 1183615, XrefRangeEnd = 1183622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_bytes_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000210C File Offset: 0x0000030C
		public unsafe string error
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1183635, RefRangeEnd = 1183639, XrefRangeStart = 1183623, XrefRangeEnd = 1183635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_error_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002158 File Offset: 0x00000358
		public unsafe string text
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183639, XrefRangeEnd = 1183645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_text_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021A4 File Offset: 0x000003A4
		public unsafe string url
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183645, XrefRangeEnd = 1183647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_url_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021F0 File Offset: 0x000003F0
		public unsafe override bool keepWaiting
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_keepWaiting_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000224C File Offset: 0x0000044C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183647, XrefRangeEnd = 1183649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002290 File Offset: 0x00000490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183649, XrefRangeEnd = 1183654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetAudioClipInternal(bool threeD, bool stream, bool compressed, AudioType audioType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref threeD;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compressed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_GetAudioClipInternal_Internal_Object_Boolean_Boolean_Boolean_AudioType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002334 File Offset: 0x00000534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183654, XrefRangeEnd = 1183660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClip GetAudioClip(bool threeD, bool stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref threeD;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023B0 File Offset: 0x000005B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183660, XrefRangeEnd = 1183666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClip GetAudioClip(bool threeD, bool stream, AudioType audioType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref threeD;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_Boolean_Boolean_AudioType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002440 File Offset: 0x00000640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1183677, RefRangeEnd = 1183679, XrefRangeStart = 1183666, XrefRangeEnd = 1183677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitUntilDoneIfPossible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_WaitUntilDoneIfPossible_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002490 File Offset: 0x00000690
		// Note: this type is marked as 'beforefieldinit'.
		static CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique()
		{
			Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestWWWModule.dll", "UnityEngine", "WWW");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeFieldInfoPtr__uwr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, "_uwr");
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663297);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_bytes_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663298);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_error_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663299);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_text_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663300);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_url_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663301);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_get_keepWaiting_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663302);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663303);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_GetAudioClipInternal_Internal_Object_Boolean_Boolean_Boolean_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663304);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663305);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_Boolean_Boolean_AudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663306);
			CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeMethodInfoPtr_WaitUntilDoneIfPossible_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>.NativeClassPtr, 100663307);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000025B0 File Offset: 0x000007B0
		public CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000025F0 File Offset: 0x000007F0
		public unsafe UnityWebRequest _uwr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeFieldInfoPtr__uwr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.NativeFieldInfoPtr__uwr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002618 File Offset: 0x00000818
		public static string EscapeURL(string s)
		{
			return CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.EscapeURL(s, Encoding.UTF8);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002638 File Offset: 0x00000838
		public static string EscapeURL(string s, Encoding e)
		{
			return UnityWebRequest.EscapeURL(s, e);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002654 File Offset: 0x00000854
		public static string UnEscapeURL(string s)
		{
			return CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.UnEscapeURL(s, Encoding.UTF8);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002674 File Offset: 0x00000874
		public static string UnEscapeURL(string s, Encoding e)
		{
			return UnityWebRequest.UnEscapeURL(s, e);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002690 File Offset: 0x00000890
		public static CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique LoadFromCacheOrDownload(string url, int version)
		{
			return CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.LoadFromCacheOrDownload(url, version, 0U);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000026AC File Offset: 0x000008AC
		public static CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique LoadFromCacheOrDownload(string url, int version, uint crc)
		{
			Hash128 hash = new Hash128(0U, 0U, 0U, (uint)version);
			return CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.LoadFromCacheOrDownload(url, hash, crc);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000026D4 File Offset: 0x000008D4
		public static CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique LoadFromCacheOrDownload(string url, Hash128 hash)
		{
			return CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique.LoadFromCacheOrDownload(url, hash, 0U);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000026F0 File Offset: 0x000008F0
		public static CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique LoadFromCacheOrDownload(string url, Hash128 hash, uint crc)
		{
			return new CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique(url, "", hash, crc);
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000270F File Offset: 0x0000090F
		public AssetBundle assetBundle
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000271C File Offset: 0x0000091C
		public Object audioClip
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002730 File Offset: 0x00000930
		public Object movie
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002744 File Offset: 0x00000944
		public int size
		{
			get
			{
				return this.bytesDownloaded;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000275C File Offset: 0x0000095C
		public int bytesDownloaded
		{
			get
			{
				return (int)this._uwr.downloadedBytes;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000277C File Offset: 0x0000097C
		public bool isDone
		{
			get
			{
				return this._uwr.isDone;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000279C File Offset: 0x0000099C
		public float progress
		{
			get
			{
				float num = this._uwr.downloadProgress;
				bool flag = num < 0f;
				if (flag)
				{
					num = 0f;
				}
				return num;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000270F File Offset: 0x0000090F
		public Dictionary<string, string> responseHeaders
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000027D0 File Offset: 0x000009D0
		public string data
		{
			get
			{
				return this.text;
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000027E8 File Offset: 0x000009E8
		public Texture2D CreateTextureFromDownloadedData(bool markNonReadable)
		{
			bool flag = !this.WaitUntilDoneIfPossible();
			Texture2D texture2D;
			if (flag)
			{
				texture2D = new Texture2D(2, 2);
			}
			else
			{
				bool flag2 = this._uwr.result == UnityWebRequest.Result.ConnectionError;
				if (flag2)
				{
					texture2D = null;
				}
				else
				{
					DownloadHandler downloadHandler = this._uwr.downloadHandler;
					bool flag3 = downloadHandler == null;
					if (flag3)
					{
						texture2D = null;
					}
					else
					{
						Texture2D texture2D2 = new Texture2D(2, 2);
						texture2D2.LoadImage(downloadHandler.data, markNonReadable);
						texture2D = texture2D2;
					}
				}
			}
			return texture2D;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000285C File Offset: 0x00000A5C
		public Texture2D texture
		{
			get
			{
				return this.CreateTextureFromDownloadedData(false);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002878 File Offset: 0x00000A78
		public Texture2D textureNonReadable
		{
			get
			{
				return this.CreateTextureFromDownloadedData(true);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002894 File Offset: 0x00000A94
		public void LoadImageIntoTexture(Texture2D texture)
		{
			bool flag = !this.WaitUntilDoneIfPossible();
			if (!flag)
			{
				bool flag2 = this._uwr.result == UnityWebRequest.Result.ConnectionError;
				if (flag2)
				{
					Debug.LogError("Cannot load image: download failed");
				}
				else
				{
					DownloadHandler downloadHandler = this._uwr.downloadHandler;
					bool flag3 = downloadHandler == null;
					if (flag3)
					{
						Debug.LogError("Cannot load image: internal error");
					}
					else
					{
						texture.LoadImage(downloadHandler.data, false);
					}
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000025 RID: 37 RVA: 0x0000270F File Offset: 0x0000090F
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000270F File Offset: 0x0000090F
		public ThreadPriority threadPriority
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002904 File Offset: 0x00000B04
		public float uploadProgress
		{
			get
			{
				float num = this._uwr.uploadProgress;
				bool flag = num < 0f;
				if (flag)
				{
					num = 0f;
				}
				return num;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002938 File Offset: 0x00000B38
		public AudioClip GetAudioClip()
		{
			return this.GetAudioClip(true, false, AudioType.EnumValue0);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002954 File Offset: 0x00000B54
		public AudioClip GetAudioClip(bool threeD)
		{
			return this.GetAudioClip(threeD, false, AudioType.EnumValue0);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002970 File Offset: 0x00000B70
		public AudioClip GetAudioClipCompressed()
		{
			return this.GetAudioClipCompressed(false, AudioType.EnumValue0);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000298C File Offset: 0x00000B8C
		public AudioClip GetAudioClipCompressed(bool threeD)
		{
			return this.GetAudioClipCompressed(threeD, AudioType.EnumValue0);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000029A8 File Offset: 0x00000BA8
		public AudioClip GetAudioClipCompressed(bool threeD, AudioType audioType)
		{
			return this.GetAudioClipInternal(threeD, false, true, audioType).Cast<AudioClip>();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000029C9 File Offset: 0x00000BC9
		public MovieTexture GetMovieTexture()
		{
			throw new Exception("MovieTexture has been removed from Unity. Use VideoPlayer instead.");
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr__uwr;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_get_bytes_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_error_Public_get_String_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_get_String_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_get_url_Public_get_String_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_keepWaiting_Public_Virtual_get_Boolean_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioClipInternal_Internal_Object_Boolean_Boolean_Boolean_AudioType_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_Boolean_Boolean_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioClip_Public_AudioClip_Boolean_Boolean_AudioType_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_WaitUntilDoneIfPossible_Private_Boolean_0;
	}
}
