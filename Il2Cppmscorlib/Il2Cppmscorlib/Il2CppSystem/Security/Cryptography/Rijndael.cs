using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003B8 RID: 952
	public class Rijndael : SymmetricAlgorithm
	{
		// Token: 0x06002E0A RID: 11786 RVA: 0x00104E68 File Offset: 0x00103068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313172, XrefRangeEnd = 1313180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rijndael()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Rijndael>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Rijndael.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x00104EB4 File Offset: 0x001030B4
		// Note: this type is marked as 'beforefieldinit'.
		static Rijndael()
		{
			Il2CppClassPointerStore<Rijndael>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "Rijndael");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Rijndael>.NativeClassPtr);
			Rijndael.NativeFieldInfoPtr_s_legalBlockSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rijndael>.NativeClassPtr, "s_legalBlockSizes");
			Rijndael.NativeFieldInfoPtr_s_legalKeySizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Rijndael>.NativeClassPtr, "s_legalKeySizes");
			Rijndael.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Rijndael>.NativeClassPtr, 100669831);
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x000FF9F0 File Offset: 0x000FDBF0
		public Rijndael(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x00104F20 File Offset: 0x00103120
		// (set) Token: 0x06002E0E RID: 11790 RVA: 0x00104F4B File Offset: 0x0010314B
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalBlockSizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Rijndael.NativeFieldInfoPtr_s_legalBlockSizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Rijndael.NativeFieldInfoPtr_s_legalBlockSizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x00104F60 File Offset: 0x00103160
		// (set) Token: 0x06002E10 RID: 11792 RVA: 0x00104F8B File Offset: 0x0010318B
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalKeySizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Rijndael.NativeFieldInfoPtr_s_legalKeySizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Rijndael.NativeFieldInfoPtr_s_legalKeySizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002887 RID: 10375
		private static readonly IntPtr NativeFieldInfoPtr_s_legalBlockSizes;

		// Token: 0x04002888 RID: 10376
		private static readonly IntPtr NativeFieldInfoPtr_s_legalKeySizes;

		// Token: 0x04002889 RID: 10377
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
