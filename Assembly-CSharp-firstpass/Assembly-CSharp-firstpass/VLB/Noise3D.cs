using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VLB
{
	// Token: 0x02000028 RID: 40
	public static class Noise3D : global::Il2CppSystem.Object
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00009688 File Offset: 0x00007888
		public unsafe static bool isSupported
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1030995, RefRangeEnd = 1031000, XrefRangeStart = 1030983, XrefRangeEnd = 1030995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Noise3D.NativeMethodInfoPtr_get_isSupported_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x000096CC File Offset: 0x000078CC
		public unsafe static bool isProperlyLoaded
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031000, XrefRangeEnd = 1031006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Noise3D.NativeMethodInfoPtr_get_isProperlyLoaded_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00009710 File Offset: 0x00007910
		public unsafe static string isNotSupportedString
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1031015, RefRangeEnd = 1031017, XrefRangeStart = 1031006, XrefRangeEnd = 1031015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Noise3D.NativeMethodInfoPtr_get_isNotSupportedString_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000974C File Offset: 0x0000794C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031017, XrefRangeEnd = 1031018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnStartUp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Noise3D.NativeMethodInfoPtr_OnStartUp_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00009780 File Offset: 0x00007980
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1031045, RefRangeEnd = 1031047, XrefRangeStart = 1031018, XrefRangeEnd = 1031045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadIfNeeded()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Noise3D.NativeMethodInfoPtr_LoadIfNeeded_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000097B4 File Offset: 0x000079B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1031067, RefRangeEnd = 1031068, XrefRangeStart = 1031047, XrefRangeEnd = 1031067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture3D LoadTexture3D(TextAsset textData, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Noise3D.NativeMethodInfoPtr_LoadTexture3D_Private_Static_Texture3D_TextAsset_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr3) : null;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00009828 File Offset: 0x00007A28
		// Note: this type is marked as 'beforefieldinit'.
		static Noise3D()
		{
			Il2CppClassPointerStore<Noise3D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "Noise3D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Noise3D>.NativeClassPtr);
			Noise3D.NativeFieldInfoPtr_ms_IsSupportedChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, "ms_IsSupportedChecked");
			Noise3D.NativeFieldInfoPtr_ms_IsSupported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, "ms_IsSupported");
			Noise3D.NativeFieldInfoPtr_ms_NoiseTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, "ms_NoiseTexture");
			Noise3D.NativeFieldInfoPtr_kHideFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, "kHideFlags");
			Noise3D.NativeFieldInfoPtr_kMinShaderLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, "kMinShaderLevel");
			Noise3D.NativeMethodInfoPtr_get_isSupported_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, 100663452);
			Noise3D.NativeMethodInfoPtr_get_isProperlyLoaded_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, 100663453);
			Noise3D.NativeMethodInfoPtr_get_isNotSupportedString_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, 100663454);
			Noise3D.NativeMethodInfoPtr_OnStartUp_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, 100663455);
			Noise3D.NativeMethodInfoPtr_LoadIfNeeded_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, 100663456);
			Noise3D.NativeMethodInfoPtr_LoadTexture3D_Private_Static_Texture3D_TextAsset_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Noise3D>.NativeClassPtr, 100663457);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000027A0 File Offset: 0x000009A0
		public Noise3D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00009934 File Offset: 0x00007B34
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00009952 File Offset: 0x00007B52
		public unsafe static bool ms_IsSupportedChecked
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Noise3D.NativeFieldInfoPtr_ms_IsSupportedChecked, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Noise3D.NativeFieldInfoPtr_ms_IsSupportedChecked, (void*)(&value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00009964 File Offset: 0x00007B64
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00009982 File Offset: 0x00007B82
		public unsafe static bool ms_IsSupported
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Noise3D.NativeFieldInfoPtr_ms_IsSupported, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Noise3D.NativeFieldInfoPtr_ms_IsSupported, (void*)(&value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00009994 File Offset: 0x00007B94
		// (set) Token: 0x060001FF RID: 511 RVA: 0x000099BF File Offset: 0x00007BBF
		public unsafe static Texture3D ms_NoiseTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Noise3D.NativeFieldInfoPtr_ms_NoiseTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Noise3D.NativeFieldInfoPtr_ms_NoiseTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000200 RID: 512 RVA: 0x000099D4 File Offset: 0x00007BD4
		// (set) Token: 0x06000201 RID: 513 RVA: 0x000099F2 File Offset: 0x00007BF2
		public unsafe static HideFlags kHideFlags
		{
			get
			{
				HideFlags hideFlags;
				IL2CPP.il2cpp_field_static_get_value(Noise3D.NativeFieldInfoPtr_kHideFlags, (void*)(&hideFlags));
				return hideFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Noise3D.NativeFieldInfoPtr_kHideFlags, (void*)(&value));
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00009A04 File Offset: 0x00007C04
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00009A22 File Offset: 0x00007C22
		public unsafe static int kMinShaderLevel
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Noise3D.NativeFieldInfoPtr_kMinShaderLevel, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Noise3D.NativeFieldInfoPtr_kMinShaderLevel, (void*)(&value));
			}
		}

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeFieldInfoPtr_ms_IsSupportedChecked;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeFieldInfoPtr_ms_IsSupported;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeFieldInfoPtr_ms_NoiseTexture;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeFieldInfoPtr_kHideFlags;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeFieldInfoPtr_kMinShaderLevel;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_get_isSupported_Public_Static_get_Boolean_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_get_isProperlyLoaded_Public_Static_get_Boolean_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_get_isNotSupportedString_Public_Static_get_String_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_OnStartUp_Private_Static_Void_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_LoadIfNeeded_Public_Static_Void_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_LoadTexture3D_Private_Static_Texture3D_TextAsset_Int32_0;
	}
}
