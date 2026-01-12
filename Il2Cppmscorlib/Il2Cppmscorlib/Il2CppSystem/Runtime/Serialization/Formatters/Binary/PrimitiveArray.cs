using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000514 RID: 1300
	public sealed class PrimitiveArray : Object
	{
		// Token: 0x060040FA RID: 16634 RVA: 0x0016152C File Offset: 0x0015F72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333958, XrefRangeEnd = 1333960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrimitiveArray(InternalPrimitiveTypeE code, Array array)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrimitiveArray.NativeMethodInfoPtr__ctor_Internal_Void_InternalPrimitiveTypeE_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040FB RID: 16635 RVA: 0x001615A4 File Offset: 0x0015F7A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1334037, RefRangeEnd = 1334038, XrefRangeStart = 1333960, XrefRangeEnd = 1334037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(InternalPrimitiveTypeE code, Array array)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrimitiveArray.NativeMethodInfoPtr_Init_Internal_Void_InternalPrimitiveTypeE_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x00161610 File Offset: 0x0015F810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1334045, RefRangeEnd = 1334046, XrefRangeStart = 1334038, XrefRangeEnd = 1334045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(string value, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrimitiveArray.NativeMethodInfoPtr_SetValue_Internal_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x0016167C File Offset: 0x0015F87C
		// Note: this type is marked as 'beforefieldinit'.
		static PrimitiveArray()
		{
			Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "PrimitiveArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr);
			PrimitiveArray.NativeFieldInfoPtr_code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "code");
			PrimitiveArray.NativeFieldInfoPtr_booleanA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "booleanA");
			PrimitiveArray.NativeFieldInfoPtr_charA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "charA");
			PrimitiveArray.NativeFieldInfoPtr_doubleA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "doubleA");
			PrimitiveArray.NativeFieldInfoPtr_int16A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "int16A");
			PrimitiveArray.NativeFieldInfoPtr_int32A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "int32A");
			PrimitiveArray.NativeFieldInfoPtr_int64A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "int64A");
			PrimitiveArray.NativeFieldInfoPtr_sbyteA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "sbyteA");
			PrimitiveArray.NativeFieldInfoPtr_singleA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "singleA");
			PrimitiveArray.NativeFieldInfoPtr_uint16A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "uint16A");
			PrimitiveArray.NativeFieldInfoPtr_uint32A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "uint32A");
			PrimitiveArray.NativeFieldInfoPtr_uint64A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, "uint64A");
			PrimitiveArray.NativeMethodInfoPtr__ctor_Internal_Void_InternalPrimitiveTypeE_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, 100671985);
			PrimitiveArray.NativeMethodInfoPtr_Init_Internal_Void_InternalPrimitiveTypeE_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, 100671986);
			PrimitiveArray.NativeMethodInfoPtr_SetValue_Internal_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrimitiveArray>.NativeClassPtr, 100671987);
		}

		// Token: 0x060040FE RID: 16638 RVA: 0x0000215C File Offset: 0x0000035C
		public PrimitiveArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x060040FF RID: 16639 RVA: 0x001617D8 File Offset: 0x0015F9D8
		// (set) Token: 0x06004100 RID: 16640 RVA: 0x00161800 File Offset: 0x0015FA00
		public unsafe InternalPrimitiveTypeE code
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_code);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_code)) = value;
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06004101 RID: 16641 RVA: 0x00161824 File Offset: 0x0015FA24
		// (set) Token: 0x06004102 RID: 16642 RVA: 0x00161858 File Offset: 0x0015FA58
		public unsafe Il2CppStructArray<bool> booleanA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_booleanA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_booleanA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06004103 RID: 16643 RVA: 0x00161880 File Offset: 0x0015FA80
		// (set) Token: 0x06004104 RID: 16644 RVA: 0x001618B4 File Offset: 0x0015FAB4
		public unsafe Il2CppStructArray<char> charA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_charA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_charA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06004105 RID: 16645 RVA: 0x001618DC File Offset: 0x0015FADC
		// (set) Token: 0x06004106 RID: 16646 RVA: 0x00161910 File Offset: 0x0015FB10
		public unsafe Il2CppStructArray<double> doubleA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_doubleA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_doubleA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06004107 RID: 16647 RVA: 0x00161938 File Offset: 0x0015FB38
		// (set) Token: 0x06004108 RID: 16648 RVA: 0x0016196C File Offset: 0x0015FB6C
		public unsafe Il2CppStructArray<short> int16A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_int16A);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_int16A), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06004109 RID: 16649 RVA: 0x00161994 File Offset: 0x0015FB94
		// (set) Token: 0x0600410A RID: 16650 RVA: 0x001619C8 File Offset: 0x0015FBC8
		public unsafe Il2CppStructArray<int> int32A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_int32A);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_int32A), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x0600410B RID: 16651 RVA: 0x001619F0 File Offset: 0x0015FBF0
		// (set) Token: 0x0600410C RID: 16652 RVA: 0x00161A24 File Offset: 0x0015FC24
		public unsafe Il2CppStructArray<long> int64A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_int64A);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_int64A), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x0600410D RID: 16653 RVA: 0x00161A4C File Offset: 0x0015FC4C
		// (set) Token: 0x0600410E RID: 16654 RVA: 0x00161A80 File Offset: 0x0015FC80
		public unsafe Il2CppStructArray<sbyte> sbyteA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_sbyteA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<sbyte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_sbyteA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x0600410F RID: 16655 RVA: 0x00161AA8 File Offset: 0x0015FCA8
		// (set) Token: 0x06004110 RID: 16656 RVA: 0x00161ADC File Offset: 0x0015FCDC
		public unsafe Il2CppStructArray<float> singleA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_singleA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_singleA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06004111 RID: 16657 RVA: 0x00161B04 File Offset: 0x0015FD04
		// (set) Token: 0x06004112 RID: 16658 RVA: 0x00161B38 File Offset: 0x0015FD38
		public unsafe Il2CppStructArray<ushort> uint16A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_uint16A);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_uint16A), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06004113 RID: 16659 RVA: 0x00161B60 File Offset: 0x0015FD60
		// (set) Token: 0x06004114 RID: 16660 RVA: 0x00161B94 File Offset: 0x0015FD94
		public unsafe Il2CppStructArray<uint> uint32A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_uint32A);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_uint32A), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06004115 RID: 16661 RVA: 0x00161BBC File Offset: 0x0015FDBC
		// (set) Token: 0x06004116 RID: 16662 RVA: 0x00161BF0 File Offset: 0x0015FDF0
		public unsafe Il2CppStructArray<ulong> uint64A
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_uint64A);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrimitiveArray.NativeFieldInfoPtr_uint64A), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400365A RID: 13914
		private static readonly IntPtr NativeFieldInfoPtr_code;

		// Token: 0x0400365B RID: 13915
		private static readonly IntPtr NativeFieldInfoPtr_booleanA;

		// Token: 0x0400365C RID: 13916
		private static readonly IntPtr NativeFieldInfoPtr_charA;

		// Token: 0x0400365D RID: 13917
		private static readonly IntPtr NativeFieldInfoPtr_doubleA;

		// Token: 0x0400365E RID: 13918
		private static readonly IntPtr NativeFieldInfoPtr_int16A;

		// Token: 0x0400365F RID: 13919
		private static readonly IntPtr NativeFieldInfoPtr_int32A;

		// Token: 0x04003660 RID: 13920
		private static readonly IntPtr NativeFieldInfoPtr_int64A;

		// Token: 0x04003661 RID: 13921
		private static readonly IntPtr NativeFieldInfoPtr_sbyteA;

		// Token: 0x04003662 RID: 13922
		private static readonly IntPtr NativeFieldInfoPtr_singleA;

		// Token: 0x04003663 RID: 13923
		private static readonly IntPtr NativeFieldInfoPtr_uint16A;

		// Token: 0x04003664 RID: 13924
		private static readonly IntPtr NativeFieldInfoPtr_uint32A;

		// Token: 0x04003665 RID: 13925
		private static readonly IntPtr NativeFieldInfoPtr_uint64A;

		// Token: 0x04003666 RID: 13926
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_InternalPrimitiveTypeE_Array_0;

		// Token: 0x04003667 RID: 13927
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_InternalPrimitiveTypeE_Array_0;

		// Token: 0x04003668 RID: 13928
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_String_Int32_0;
	}
}
