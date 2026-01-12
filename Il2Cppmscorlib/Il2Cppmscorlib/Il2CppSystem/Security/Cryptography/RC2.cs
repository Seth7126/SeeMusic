using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003B6 RID: 950
	public class RC2 : SymmetricAlgorithm
	{
		// Token: 0x06002DF2 RID: 11762 RVA: 0x001047E0 File Offset: 0x001029E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313097, XrefRangeEnd = 1313105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RC2()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RC2>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RC2.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x0010482C File Offset: 0x00102A2C
		public unsafe virtual int EffectiveKeySize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RC2.NativeMethodInfoPtr_get_EffectiveKeySize_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x00104888 File Offset: 0x00102A88
		// (set) Token: 0x06002DF5 RID: 11765 RVA: 0x001048E4 File Offset: 0x00102AE4
		public unsafe override int KeySize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RC2.NativeMethodInfoPtr_get_KeySize_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313105, XrefRangeEnd = 1313114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RC2.NativeMethodInfoPtr_set_KeySize_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x00104944 File Offset: 0x00102B44
		// Note: this type is marked as 'beforefieldinit'.
		static RC2()
		{
			Il2CppClassPointerStore<RC2>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RC2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RC2>.NativeClassPtr);
			RC2.NativeFieldInfoPtr_EffectiveKeySizeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2>.NativeClassPtr, "EffectiveKeySizeValue");
			RC2.NativeFieldInfoPtr_s_legalBlockSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2>.NativeClassPtr, "s_legalBlockSizes");
			RC2.NativeFieldInfoPtr_s_legalKeySizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2>.NativeClassPtr, "s_legalKeySizes");
			RC2.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RC2>.NativeClassPtr, 100669819);
			RC2.NativeMethodInfoPtr_get_EffectiveKeySize_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RC2>.NativeClassPtr, 100669820);
			RC2.NativeMethodInfoPtr_get_KeySize_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RC2>.NativeClassPtr, 100669821);
			RC2.NativeMethodInfoPtr_set_KeySize_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RC2>.NativeClassPtr, 100669822);
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000FF9F0 File Offset: 0x000FDBF0
		public RC2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x00104A00 File Offset: 0x00102C00
		// (set) Token: 0x06002DF9 RID: 11769 RVA: 0x00104A28 File Offset: 0x00102C28
		public unsafe int EffectiveKeySizeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2.NativeFieldInfoPtr_EffectiveKeySizeValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2.NativeFieldInfoPtr_EffectiveKeySizeValue)) = value;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x00104A4C File Offset: 0x00102C4C
		// (set) Token: 0x06002DFB RID: 11771 RVA: 0x00104A77 File Offset: 0x00102C77
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalBlockSizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RC2.NativeFieldInfoPtr_s_legalBlockSizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RC2.NativeFieldInfoPtr_s_legalBlockSizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x00104A8C File Offset: 0x00102C8C
		// (set) Token: 0x06002DFD RID: 11773 RVA: 0x00104AB7 File Offset: 0x00102CB7
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalKeySizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RC2.NativeFieldInfoPtr_s_legalKeySizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RC2.NativeFieldInfoPtr_s_legalKeySizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002878 RID: 10360
		private static readonly IntPtr NativeFieldInfoPtr_EffectiveKeySizeValue;

		// Token: 0x04002879 RID: 10361
		private static readonly IntPtr NativeFieldInfoPtr_s_legalBlockSizes;

		// Token: 0x0400287A RID: 10362
		private static readonly IntPtr NativeFieldInfoPtr_s_legalKeySizes;

		// Token: 0x0400287B RID: 10363
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400287C RID: 10364
		private static readonly IntPtr NativeMethodInfoPtr_get_EffectiveKeySize_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400287D RID: 10365
		private static readonly IntPtr NativeMethodInfoPtr_get_KeySize_Public_Virtual_get_Int32_0;

		// Token: 0x0400287E RID: 10366
		private static readonly IntPtr NativeMethodInfoPtr_set_KeySize_Public_Virtual_set_Void_Int32_0;
	}
}
