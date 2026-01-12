using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200040E RID: 1038
	public class KnownAce : GenericAce
	{
		// Token: 0x060032B1 RID: 12977 RVA: 0x0011CC08 File Offset: 0x0011AE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KnownAce(AceType type, AceFlags flags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KnownAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownAce.NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x0011CC78 File Offset: 0x0011AE78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318076, RefRangeEnd = 1318078, XrefRangeStart = 1318075, XrefRangeEnd = 1318076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KnownAce(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KnownAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060032B3 RID: 12979 RVA: 0x0011CCF0 File Offset: 0x0011AEF0
		// (set) Token: 0x060032B4 RID: 12980 RVA: 0x0011CD40 File Offset: 0x0011AF40
		public unsafe int AccessMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownAce.NativeMethodInfoPtr_get_AccessMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownAce.NativeMethodInfoPtr_set_AccessMask_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x0011CD94 File Offset: 0x0011AF94
		// (set) Token: 0x060032B6 RID: 12982 RVA: 0x0011CDEC File Offset: 0x0011AFEC
		public unsafe SecurityIdentifier SecurityIdentifier
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownAce.NativeMethodInfoPtr_get_SecurityIdentifier_Public_get_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownAce.NativeMethodInfoPtr_set_SecurityIdentifier_Public_set_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x0011CE48 File Offset: 0x0011B048
		// Note: this type is marked as 'beforefieldinit'.
		static KnownAce()
		{
			Il2CppClassPointerStore<KnownAce>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "KnownAce");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KnownAce>.NativeClassPtr);
			KnownAce.NativeFieldInfoPtr_access_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, "access_mask");
			KnownAce.NativeFieldInfoPtr_identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, "identifier");
			KnownAce.NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, 100670444);
			KnownAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, 100670445);
			KnownAce.NativeMethodInfoPtr_get_AccessMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, 100670446);
			KnownAce.NativeMethodInfoPtr_set_AccessMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, 100670447);
			KnownAce.NativeMethodInfoPtr_get_SecurityIdentifier_Public_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, 100670448);
			KnownAce.NativeMethodInfoPtr_set_SecurityIdentifier_Public_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownAce>.NativeClassPtr, 100670449);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x0011CF18 File Offset: 0x0011B118
		public KnownAce(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x0011CF24 File Offset: 0x0011B124
		// (set) Token: 0x060032BA RID: 12986 RVA: 0x0011CF4C File Offset: 0x0011B14C
		public unsafe int access_mask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownAce.NativeFieldInfoPtr_access_mask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownAce.NativeFieldInfoPtr_access_mask)) = value;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x0011CF70 File Offset: 0x0011B170
		// (set) Token: 0x060032BC RID: 12988 RVA: 0x0011CFA4 File Offset: 0x0011B1A4
		public unsafe SecurityIdentifier identifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownAce.NativeFieldInfoPtr_identifier);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownAce.NativeFieldInfoPtr_identifier), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002C8B RID: 11403
		private static readonly IntPtr NativeFieldInfoPtr_access_mask;

		// Token: 0x04002C8C RID: 11404
		private static readonly IntPtr NativeFieldInfoPtr_identifier;

		// Token: 0x04002C8D RID: 11405
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_0;

		// Token: 0x04002C8E RID: 11406
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C8F RID: 11407
		private static readonly IntPtr NativeMethodInfoPtr_get_AccessMask_Public_get_Int32_0;

		// Token: 0x04002C90 RID: 11408
		private static readonly IntPtr NativeMethodInfoPtr_set_AccessMask_Public_set_Void_Int32_0;

		// Token: 0x04002C91 RID: 11409
		private static readonly IntPtr NativeMethodInfoPtr_get_SecurityIdentifier_Public_get_SecurityIdentifier_0;

		// Token: 0x04002C92 RID: 11410
		private static readonly IntPtr NativeMethodInfoPtr_set_SecurityIdentifier_Public_set_Void_SecurityIdentifier_0;
	}
}
