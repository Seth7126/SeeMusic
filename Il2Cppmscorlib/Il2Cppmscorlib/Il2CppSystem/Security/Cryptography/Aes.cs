using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x02000398 RID: 920
	public class Aes : SymmetricAlgorithm
	{
		// Token: 0x06002CE7 RID: 11495 RVA: 0x000FF938 File Offset: 0x000FDB38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1312109, RefRangeEnd = 1312111, XrefRangeStart = 1312101, XrefRangeEnd = 1312109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Aes()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Aes>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Aes.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000FF984 File Offset: 0x000FDB84
		// Note: this type is marked as 'beforefieldinit'.
		static Aes()
		{
			Il2CppClassPointerStore<Aes>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "Aes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Aes>.NativeClassPtr);
			Aes.NativeFieldInfoPtr_s_legalBlockSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Aes>.NativeClassPtr, "s_legalBlockSizes");
			Aes.NativeFieldInfoPtr_s_legalKeySizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Aes>.NativeClassPtr, "s_legalKeySizes");
			Aes.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Aes>.NativeClassPtr, 100669693);
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000FF9F0 File Offset: 0x000FDBF0
		public Aes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06002CEA RID: 11498 RVA: 0x000FF9FC File Offset: 0x000FDBFC
		// (set) Token: 0x06002CEB RID: 11499 RVA: 0x000FFA27 File Offset: 0x000FDC27
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalBlockSizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Aes.NativeFieldInfoPtr_s_legalBlockSizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Aes.NativeFieldInfoPtr_s_legalBlockSizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06002CEC RID: 11500 RVA: 0x000FFA3C File Offset: 0x000FDC3C
		// (set) Token: 0x06002CED RID: 11501 RVA: 0x000FFA67 File Offset: 0x000FDC67
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalKeySizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Aes.NativeFieldInfoPtr_s_legalKeySizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Aes.NativeFieldInfoPtr_s_legalKeySizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040027BA RID: 10170
		private static readonly IntPtr NativeFieldInfoPtr_s_legalBlockSizes;

		// Token: 0x040027BB RID: 10171
		private static readonly IntPtr NativeFieldInfoPtr_s_legalKeySizes;

		// Token: 0x040027BC RID: 10172
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
