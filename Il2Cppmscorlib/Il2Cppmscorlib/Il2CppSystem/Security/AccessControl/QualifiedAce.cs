using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000417 RID: 1047
	public class QualifiedAce : KnownAce
	{
		// Token: 0x0600331A RID: 13082 RVA: 0x0011F26C File Offset: 0x0011D46C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1318466, RefRangeEnd = 1318470, XrefRangeStart = 1318457, XrefRangeEnd = 1318466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QualifiedAce(AceType type, AceFlags flags, Il2CppStructArray<byte> opaque)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(opaque);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x0011F2F4 File Offset: 0x0011D4F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318076, RefRangeEnd = 1318078, XrefRangeStart = 1318076, XrefRangeEnd = 1318078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QualifiedAce(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x0600331C RID: 13084 RVA: 0x0011F36C File Offset: 0x0011D56C
		public unsafe AceQualifier AceQualifier
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1318470, RefRangeEnd = 1318483, XrefRangeStart = 1318470, XrefRangeEnd = 1318470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr_get_AceQualifier_Public_get_AceQualifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x0600331D RID: 13085 RVA: 0x0011F3BC File Offset: 0x0011D5BC
		public unsafe bool IsCallback
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr_get_IsCallback_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x0600331E RID: 13086 RVA: 0x0011F40C File Offset: 0x0011D60C
		public unsafe int OpaqueLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr_get_OpaqueLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x0011F45C File Offset: 0x0011D65C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1318486, RefRangeEnd = 1318490, XrefRangeStart = 1318483, XrefRangeEnd = 1318486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetOpaque()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr_GetOpaque_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x0011F4B4 File Offset: 0x0011D6B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1318501, RefRangeEnd = 1318504, XrefRangeStart = 1318490, XrefRangeEnd = 1318501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOpaque(Il2CppStructArray<byte> opaque)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(opaque);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualifiedAce.NativeMethodInfoPtr_SetOpaque_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x0011F510 File Offset: 0x0011D710
		// Note: this type is marked as 'beforefieldinit'.
		static QualifiedAce()
		{
			Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "QualifiedAce");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr);
			QualifiedAce.NativeFieldInfoPtr_opaque = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, "opaque");
			QualifiedAce.NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670508);
			QualifiedAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670509);
			QualifiedAce.NativeMethodInfoPtr_get_AceQualifier_Public_get_AceQualifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670510);
			QualifiedAce.NativeMethodInfoPtr_get_IsCallback_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670511);
			QualifiedAce.NativeMethodInfoPtr_get_OpaqueLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670512);
			QualifiedAce.NativeMethodInfoPtr_GetOpaque_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670513);
			QualifiedAce.NativeMethodInfoPtr_SetOpaque_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualifiedAce>.NativeClassPtr, 100670514);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x0011F5E0 File Offset: 0x0011D7E0
		public QualifiedAce(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06003323 RID: 13091 RVA: 0x0011F5EC File Offset: 0x0011D7EC
		// (set) Token: 0x06003324 RID: 13092 RVA: 0x0011F620 File Offset: 0x0011D820
		public unsafe Il2CppStructArray<byte> opaque
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualifiedAce.NativeFieldInfoPtr_opaque);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QualifiedAce.NativeFieldInfoPtr_opaque), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002CDF RID: 11487
		private static readonly IntPtr NativeFieldInfoPtr_opaque;

		// Token: 0x04002CE0 RID: 11488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002CE1 RID: 11489
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CE2 RID: 11490
		private static readonly IntPtr NativeMethodInfoPtr_get_AceQualifier_Public_get_AceQualifier_0;

		// Token: 0x04002CE3 RID: 11491
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCallback_Public_get_Boolean_0;

		// Token: 0x04002CE4 RID: 11492
		private static readonly IntPtr NativeMethodInfoPtr_get_OpaqueLength_Public_get_Int32_0;

		// Token: 0x04002CE5 RID: 11493
		private static readonly IntPtr NativeMethodInfoPtr_GetOpaque_Public_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002CE6 RID: 11494
		private static readonly IntPtr NativeMethodInfoPtr_SetOpaque_Public_Void_Il2CppStructArray_1_Byte_0;
	}
}
