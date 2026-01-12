using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000084 RID: 132
	[Serializable]
	public class KeyAuthData : Object
	{
		// Token: 0x06000900 RID: 2304 RVA: 0x0002FB30 File Offset: 0x0002DD30
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1060698, RefRangeEnd = 1060703, XrefRangeStart = 1060698, XrefRangeEnd = 1060698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsModified()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyAuthData.NativeMethodInfoPtr_IsModified_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0002FB80 File Offset: 0x0002DD80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060703, XrefRangeEnd = 1060705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyAuthData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0002FBC4 File Offset: 0x0002DDC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060705, XrefRangeEnd = 1060721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyAuthData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0002FC08 File Offset: 0x0002DE08
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyAuthData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyAuthData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0002FC54 File Offset: 0x0002DE54
		// Note: this type is marked as 'beforefieldinit'.
		static KeyAuthData()
		{
			Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "KeyAuthData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr);
			KeyAuthData.NativeFieldInfoPtr_keyServerToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, "keyServerToken");
			KeyAuthData.NativeFieldInfoPtr_overrideDecryptionKeyBase64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, "overrideDecryptionKeyBase64");
			KeyAuthData.NativeFieldInfoPtr_overrideDecryptionKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, "overrideDecryptionKey");
			KeyAuthData.NativeMethodInfoPtr_IsModified_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, 100664533);
			KeyAuthData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, 100664534);
			KeyAuthData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, 100664535);
			KeyAuthData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyAuthData>.NativeClassPtr, 100664536);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public KeyAuthData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002FD10 File Offset: 0x0002DF10
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0002FD39 File Offset: 0x0002DF39
		public unsafe string keyServerToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyAuthData.NativeFieldInfoPtr_keyServerToken);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyAuthData.NativeFieldInfoPtr_keyServerToken), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0002FD60 File Offset: 0x0002DF60
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0002FD89 File Offset: 0x0002DF89
		public unsafe string overrideDecryptionKeyBase64
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyAuthData.NativeFieldInfoPtr_overrideDecryptionKeyBase64);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyAuthData.NativeFieldInfoPtr_overrideDecryptionKeyBase64), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x0002FDB0 File Offset: 0x0002DFB0
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x0002FDE4 File Offset: 0x0002DFE4
		public unsafe Il2CppStructArray<byte> overrideDecryptionKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyAuthData.NativeFieldInfoPtr_overrideDecryptionKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyAuthData.NativeFieldInfoPtr_overrideDecryptionKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeFieldInfoPtr_keyServerToken;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeFieldInfoPtr_overrideDecryptionKeyBase64;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeFieldInfoPtr_overrideDecryptionKey;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_IsModified_Public_Boolean_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
