using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200040A RID: 1034
	public class GenericAce : Object
	{
		// Token: 0x0600326F RID: 12911 RVA: 0x0011B300 File Offset: 0x00119500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318004, XrefRangeEnd = 1318005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericAce(AceType type, AceFlags flags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x0011B370 File Offset: 0x00119570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318005, XrefRangeEnd = 1318006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericAce(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x0011B3E8 File Offset: 0x001195E8
		public unsafe AceFlags AceFlags
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_get_AceFlags_Public_get_AceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x0011B438 File Offset: 0x00119638
		public unsafe AceType AceType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_get_AceType_Public_get_AceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x0011B488 File Offset: 0x00119688
		public unsafe AuditFlags AuditFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_get_AuditFlags_Public_get_AuditFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x0011B4D8 File Offset: 0x001196D8
		public unsafe virtual int BinaryLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAce.NativeMethodInfoPtr_get_BinaryLength_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06003275 RID: 12917 RVA: 0x0011B534 File Offset: 0x00119734
		public unsafe InheritanceFlags InheritanceFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_get_InheritanceFlags_Public_get_InheritanceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x0011B584 File Offset: 0x00119784
		public unsafe bool IsInherited
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_get_IsInherited_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x0011B5D4 File Offset: 0x001197D4
		public unsafe PropagationFlags PropagationFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_get_PropagationFlags_Public_get_PropagationFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x0011B624 File Offset: 0x00119824
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1318011, RefRangeEnd = 1318015, XrefRangeStart = 1318006, XrefRangeEnd = 1318011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GenericAce CreateFromBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_CreateFromBinaryForm_Public_Static_GenericAce_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x0011B698 File Offset: 0x00119898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318015, XrefRangeEnd = 1318020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_Equals_Public_Virtual_Final_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x0011B700 File Offset: 0x00119900
		[CallerCount(0)]
		public unsafe virtual void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAce.NativeMethodInfoPtr_GetBinaryForm_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x0011B778 File Offset: 0x00119978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318020, XrefRangeEnd = 1318024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x0011B7C8 File Offset: 0x001199C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318029, RefRangeEnd = 1318030, XrefRangeStart = 1318024, XrefRangeEnd = 1318029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(GenericAce left, GenericAce right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_GenericAce_GenericAce_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x0011B838 File Offset: 0x00119A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318030, XrefRangeEnd = 1318035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(GenericAce left, GenericAce right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_GenericAce_GenericAce_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x0011B8A8 File Offset: 0x00119AA8
		[CallerCount(0)]
		public unsafe static bool IsObjectType(AceType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_IsObjectType_Private_Static_Boolean_AceType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x0011B8FC File Offset: 0x00119AFC
		[CallerCount(0)]
		public unsafe static ushort ReadUShort(Il2CppStructArray<byte> buffer, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_ReadUShort_Internal_Static_UInt16_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x0011B968 File Offset: 0x00119B68
		[CallerCount(0)]
		public unsafe static int ReadInt(Il2CppStructArray<byte> buffer, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_ReadInt_Internal_Static_Int32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x0011B9D4 File Offset: 0x00119BD4
		[CallerCount(0)]
		public unsafe static void WriteInt(int val, Il2CppStructArray<byte> buffer, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_WriteInt_Internal_Static_Void_Int32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x0011BA44 File Offset: 0x00119C44
		[CallerCount(0)]
		public unsafe static void WriteUShort(ushort val, Il2CppStructArray<byte> buffer, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAce.NativeMethodInfoPtr_WriteUShort_Internal_Static_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x0011BAB4 File Offset: 0x00119CB4
		// Note: this type is marked as 'beforefieldinit'.
		static GenericAce()
		{
			Il2CppClassPointerStore<GenericAce>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "GenericAce");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericAce>.NativeClassPtr);
			GenericAce.NativeFieldInfoPtr_ace_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, "ace_flags");
			GenericAce.NativeFieldInfoPtr_ace_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, "ace_type");
			GenericAce.NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670393);
			GenericAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670394);
			GenericAce.NativeMethodInfoPtr_get_AceFlags_Public_get_AceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670395);
			GenericAce.NativeMethodInfoPtr_get_AceType_Public_get_AceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670396);
			GenericAce.NativeMethodInfoPtr_get_AuditFlags_Public_get_AuditFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670397);
			GenericAce.NativeMethodInfoPtr_get_BinaryLength_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670398);
			GenericAce.NativeMethodInfoPtr_get_InheritanceFlags_Public_get_InheritanceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670399);
			GenericAce.NativeMethodInfoPtr_get_IsInherited_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670400);
			GenericAce.NativeMethodInfoPtr_get_PropagationFlags_Public_get_PropagationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670401);
			GenericAce.NativeMethodInfoPtr_CreateFromBinaryForm_Public_Static_GenericAce_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670402);
			GenericAce.NativeMethodInfoPtr_Equals_Public_Virtual_Final_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670403);
			GenericAce.NativeMethodInfoPtr_GetBinaryForm_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670404);
			GenericAce.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670405);
			GenericAce.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_GenericAce_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670406);
			GenericAce.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_GenericAce_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670407);
			GenericAce.NativeMethodInfoPtr_IsObjectType_Private_Static_Boolean_AceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670408);
			GenericAce.NativeMethodInfoPtr_ReadUShort_Internal_Static_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670409);
			GenericAce.NativeMethodInfoPtr_ReadInt_Internal_Static_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670410);
			GenericAce.NativeMethodInfoPtr_WriteInt_Internal_Static_Void_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670411);
			GenericAce.NativeMethodInfoPtr_WriteUShort_Internal_Static_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAce>.NativeClassPtr, 100670412);
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x0000215C File Offset: 0x0000035C
		public GenericAce(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x0011BC9C File Offset: 0x00119E9C
		// (set) Token: 0x06003286 RID: 12934 RVA: 0x0011BCC4 File Offset: 0x00119EC4
		public unsafe AceFlags ace_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAce.NativeFieldInfoPtr_ace_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAce.NativeFieldInfoPtr_ace_flags)) = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x0011BCE8 File Offset: 0x00119EE8
		// (set) Token: 0x06003288 RID: 12936 RVA: 0x0011BD10 File Offset: 0x00119F10
		public unsafe AceType ace_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAce.NativeFieldInfoPtr_ace_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenericAce.NativeFieldInfoPtr_ace_type)) = value;
			}
		}

		// Token: 0x04002C50 RID: 11344
		private static readonly IntPtr NativeFieldInfoPtr_ace_flags;

		// Token: 0x04002C51 RID: 11345
		private static readonly IntPtr NativeFieldInfoPtr_ace_type;

		// Token: 0x04002C52 RID: 11346
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AceType_AceFlags_0;

		// Token: 0x04002C53 RID: 11347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C54 RID: 11348
		private static readonly IntPtr NativeMethodInfoPtr_get_AceFlags_Public_get_AceFlags_0;

		// Token: 0x04002C55 RID: 11349
		private static readonly IntPtr NativeMethodInfoPtr_get_AceType_Public_get_AceType_0;

		// Token: 0x04002C56 RID: 11350
		private static readonly IntPtr NativeMethodInfoPtr_get_AuditFlags_Public_get_AuditFlags_0;

		// Token: 0x04002C57 RID: 11351
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04002C58 RID: 11352
		private static readonly IntPtr NativeMethodInfoPtr_get_InheritanceFlags_Public_get_InheritanceFlags_0;

		// Token: 0x04002C59 RID: 11353
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInherited_Public_get_Boolean_0;

		// Token: 0x04002C5A RID: 11354
		private static readonly IntPtr NativeMethodInfoPtr_get_PropagationFlags_Public_get_PropagationFlags_0;

		// Token: 0x04002C5B RID: 11355
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromBinaryForm_Public_Static_GenericAce_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C5C RID: 11356
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_Boolean_Object_0;

		// Token: 0x04002C5D RID: 11357
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C5E RID: 11358
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_Int32_0;

		// Token: 0x04002C5F RID: 11359
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_GenericAce_GenericAce_0;

		// Token: 0x04002C60 RID: 11360
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_GenericAce_GenericAce_0;

		// Token: 0x04002C61 RID: 11361
		private static readonly IntPtr NativeMethodInfoPtr_IsObjectType_Private_Static_Boolean_AceType_0;

		// Token: 0x04002C62 RID: 11362
		private static readonly IntPtr NativeMethodInfoPtr_ReadUShort_Internal_Static_UInt16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C63 RID: 11363
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt_Internal_Static_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C64 RID: 11364
		private static readonly IntPtr NativeMethodInfoPtr_WriteInt_Internal_Static_Void_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C65 RID: 11365
		private static readonly IntPtr NativeMethodInfoPtr_WriteUShort_Internal_Static_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0;
	}
}
