using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Cryptography;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003D8 RID: 984
	public class RC2Transform : SymmetricTransform
	{
		// Token: 0x06003008 RID: 12296 RVA: 0x0010E95C File Offset: 0x0010CB5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1315445, RefRangeEnd = 1315447, XrefRangeStart = 1315417, XrefRangeEnd = 1315445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RC2Transform(RC2 rc2Algo, bool encryption, Il2CppStructArray<byte> key, Il2CppStructArray<byte> iv)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rc2Algo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref encryption;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(iv);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RC2Transform.NativeMethodInfoPtr__ctor_Public_Void_RC2_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x0010EA04 File Offset: 0x0010CC04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315447, XrefRangeEnd = 1315449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RC2Transform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x0010EA80 File Offset: 0x0010CC80
		// Note: this type is marked as 'beforefieldinit'.
		static RC2Transform()
		{
			Il2CppClassPointerStore<RC2Transform>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RC2Transform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr);
			RC2Transform.NativeFieldInfoPtr_R0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "R0");
			RC2Transform.NativeFieldInfoPtr_R1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "R1");
			RC2Transform.NativeFieldInfoPtr_R2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "R2");
			RC2Transform.NativeFieldInfoPtr_R3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "R3");
			RC2Transform.NativeFieldInfoPtr_K = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "K");
			RC2Transform.NativeFieldInfoPtr_j = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "j");
			RC2Transform.NativeFieldInfoPtr_pitable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, "pitable");
			RC2Transform.NativeMethodInfoPtr__ctor_Public_Void_RC2_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, 100670068);
			RC2Transform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RC2Transform>.NativeClassPtr, 100670069);
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x0010D78C File Offset: 0x0010B98C
		public RC2Transform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600300C RID: 12300 RVA: 0x0010EB64 File Offset: 0x0010CD64
		// (set) Token: 0x0600300D RID: 12301 RVA: 0x0010EB8C File Offset: 0x0010CD8C
		public unsafe ushort R0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R0)) = value;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x0010EBB0 File Offset: 0x0010CDB0
		// (set) Token: 0x0600300F RID: 12303 RVA: 0x0010EBD8 File Offset: 0x0010CDD8
		public unsafe ushort R1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R1)) = value;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x0010EBFC File Offset: 0x0010CDFC
		// (set) Token: 0x06003011 RID: 12305 RVA: 0x0010EC24 File Offset: 0x0010CE24
		public unsafe ushort R2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R2)) = value;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x0010EC48 File Offset: 0x0010CE48
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x0010EC70 File Offset: 0x0010CE70
		public unsafe ushort R3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_R3)) = value;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x0010EC94 File Offset: 0x0010CE94
		// (set) Token: 0x06003015 RID: 12309 RVA: 0x0010ECC8 File Offset: 0x0010CEC8
		public unsafe Il2CppStructArray<ushort> K
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_K);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_K), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06003016 RID: 12310 RVA: 0x0010ECF0 File Offset: 0x0010CEF0
		// (set) Token: 0x06003017 RID: 12311 RVA: 0x0010ED18 File Offset: 0x0010CF18
		public unsafe int j
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_j);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RC2Transform.NativeFieldInfoPtr_j)) = value;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x0010ED3C File Offset: 0x0010CF3C
		// (set) Token: 0x06003019 RID: 12313 RVA: 0x0010ED67 File Offset: 0x0010CF67
		public unsafe static Il2CppStructArray<byte> pitable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RC2Transform.NativeFieldInfoPtr_pitable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RC2Transform.NativeFieldInfoPtr_pitable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040029DB RID: 10715
		private static readonly IntPtr NativeFieldInfoPtr_R0;

		// Token: 0x040029DC RID: 10716
		private static readonly IntPtr NativeFieldInfoPtr_R1;

		// Token: 0x040029DD RID: 10717
		private static readonly IntPtr NativeFieldInfoPtr_R2;

		// Token: 0x040029DE RID: 10718
		private static readonly IntPtr NativeFieldInfoPtr_R3;

		// Token: 0x040029DF RID: 10719
		private static readonly IntPtr NativeFieldInfoPtr_K;

		// Token: 0x040029E0 RID: 10720
		private static readonly IntPtr NativeFieldInfoPtr_j;

		// Token: 0x040029E1 RID: 10721
		private static readonly IntPtr NativeFieldInfoPtr_pitable;

		// Token: 0x040029E2 RID: 10722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RC2_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029E3 RID: 10723
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;
	}
}
