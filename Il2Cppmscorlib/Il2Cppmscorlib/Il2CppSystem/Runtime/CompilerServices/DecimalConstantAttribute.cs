using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200056E RID: 1390
	[Serializable]
	public sealed class DecimalConstantAttribute : Attribute
	{
		// Token: 0x0600431C RID: 17180 RVA: 0x0016B0F4 File Offset: 0x001692F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336234, XrefRangeEnd = 1336236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecimalConstantAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scale;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sign;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mid;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref low;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecimalConstantAttribute.NativeMethodInfoPtr__ctor_Public_Void_Byte_Byte_UInt32_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x0600431D RID: 17181 RVA: 0x0016B1A0 File Offset: 0x001693A0
		public unsafe Decimal Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecimalConstantAttribute.NativeMethodInfoPtr_get_Value_Public_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x0016B1F0 File Offset: 0x001693F0
		// Note: this type is marked as 'beforefieldinit'.
		static DecimalConstantAttribute()
		{
			Il2CppClassPointerStore<DecimalConstantAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "DecimalConstantAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecimalConstantAttribute>.NativeClassPtr);
			DecimalConstantAttribute.NativeFieldInfoPtr__dec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecimalConstantAttribute>.NativeClassPtr, "_dec");
			DecimalConstantAttribute.NativeMethodInfoPtr__ctor_Public_Void_Byte_Byte_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecimalConstantAttribute>.NativeClassPtr, 100672218);
			DecimalConstantAttribute.NativeMethodInfoPtr_get_Value_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecimalConstantAttribute>.NativeClassPtr, 100672219);
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DecimalConstantAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06004320 RID: 17184 RVA: 0x0016B25C File Offset: 0x0016945C
		// (set) Token: 0x06004321 RID: 17185 RVA: 0x0016B284 File Offset: 0x00169484
		public unsafe Decimal _dec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecimalConstantAttribute.NativeFieldInfoPtr__dec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecimalConstantAttribute.NativeFieldInfoPtr__dec)) = value;
			}
		}

		// Token: 0x04003839 RID: 14393
		private static readonly IntPtr NativeFieldInfoPtr__dec;

		// Token: 0x0400383A RID: 14394
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Byte_Byte_UInt32_UInt32_UInt32_0;

		// Token: 0x0400383B RID: 14395
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Decimal_0;
	}
}
