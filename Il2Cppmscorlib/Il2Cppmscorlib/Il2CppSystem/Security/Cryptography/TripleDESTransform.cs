using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Cryptography;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003DE RID: 990
	public class TripleDESTransform : SymmetricTransform
	{
		// Token: 0x06003056 RID: 12374 RVA: 0x0010FFA4 File Offset: 0x0010E1A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1315664, RefRangeEnd = 1315666, XrefRangeStart = 1315602, XrefRangeEnd = 1315664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TripleDESTransform(TripleDES algo, bool encryption, Il2CppStructArray<byte> key, Il2CppStructArray<byte> iv)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(algo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref encryption;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(iv);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TripleDESTransform.NativeMethodInfoPtr__ctor_Public_Void_TripleDES_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x0011004C File Offset: 0x0010E24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315666, XrefRangeEnd = 1315681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0(Il2CppStructArray<byte> input, Il2CppStructArray<byte> output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(output);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TripleDESTransform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x001100C8 File Offset: 0x0010E2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315681, XrefRangeEnd = 1315690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetStrongKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TripleDESTransform.NativeMethodInfoPtr_GetStrongKey_Internal_Static_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x00110110 File Offset: 0x0010E310
		// Note: this type is marked as 'beforefieldinit'.
		static TripleDESTransform()
		{
			Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "TripleDESTransform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr);
			TripleDESTransform.NativeFieldInfoPtr_E1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, "E1");
			TripleDESTransform.NativeFieldInfoPtr_D2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, "D2");
			TripleDESTransform.NativeFieldInfoPtr_E3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, "E3");
			TripleDESTransform.NativeFieldInfoPtr_D1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, "D1");
			TripleDESTransform.NativeFieldInfoPtr_E2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, "E2");
			TripleDESTransform.NativeFieldInfoPtr_D3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, "D3");
			TripleDESTransform.NativeMethodInfoPtr__ctor_Public_Void_TripleDES_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, 100670102);
			TripleDESTransform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, 100670103);
			TripleDESTransform.NativeMethodInfoPtr_GetStrongKey_Internal_Static_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TripleDESTransform>.NativeClassPtr, 100670104);
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x0010D78C File Offset: 0x0010B98C
		public TripleDESTransform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x001101F4 File Offset: 0x0010E3F4
		// (set) Token: 0x0600305C RID: 12380 RVA: 0x00110228 File Offset: 0x0010E428
		public unsafe DESTransform E1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_E1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DESTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_E1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x00110250 File Offset: 0x0010E450
		// (set) Token: 0x0600305E RID: 12382 RVA: 0x00110284 File Offset: 0x0010E484
		public unsafe DESTransform D2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_D2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DESTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_D2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x0600305F RID: 12383 RVA: 0x001102AC File Offset: 0x0010E4AC
		// (set) Token: 0x06003060 RID: 12384 RVA: 0x001102E0 File Offset: 0x0010E4E0
		public unsafe DESTransform E3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_E3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DESTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_E3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x00110308 File Offset: 0x0010E508
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x0011033C File Offset: 0x0010E53C
		public unsafe DESTransform D1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_D1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DESTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_D1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x00110364 File Offset: 0x0010E564
		// (set) Token: 0x06003064 RID: 12388 RVA: 0x00110398 File Offset: 0x0010E598
		public unsafe DESTransform E2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_E2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DESTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_E2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x001103C0 File Offset: 0x0010E5C0
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x001103F4 File Offset: 0x0010E5F4
		public unsafe DESTransform D3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_D3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DESTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TripleDESTransform.NativeFieldInfoPtr_D3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002A0C RID: 10764
		private static readonly IntPtr NativeFieldInfoPtr_E1;

		// Token: 0x04002A0D RID: 10765
		private static readonly IntPtr NativeFieldInfoPtr_D2;

		// Token: 0x04002A0E RID: 10766
		private static readonly IntPtr NativeFieldInfoPtr_E3;

		// Token: 0x04002A0F RID: 10767
		private static readonly IntPtr NativeFieldInfoPtr_D1;

		// Token: 0x04002A10 RID: 10768
		private static readonly IntPtr NativeFieldInfoPtr_E2;

		// Token: 0x04002A11 RID: 10769
		private static readonly IntPtr NativeFieldInfoPtr_D3;

		// Token: 0x04002A12 RID: 10770
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TripleDES_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002A13 RID: 10771
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002A14 RID: 10772
		private static readonly IntPtr NativeMethodInfoPtr_GetStrongKey_Internal_Static_Il2CppStructArray_1_Byte_0;
	}
}
