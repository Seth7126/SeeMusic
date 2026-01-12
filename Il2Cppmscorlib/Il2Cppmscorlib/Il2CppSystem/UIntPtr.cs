using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x0200022E RID: 558
	[Serializable]
	[StructLayout(2)]
	public struct UIntPtr
	{
		// Token: 0x06001BC1 RID: 7105 RVA: 0x000A69F4 File Offset: 0x000A4BF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287241, XrefRangeEnd = 1287244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIntPtr(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000A6A3C File Offset: 0x000A4C3C
		[CallerCount(0)]
		public unsafe UIntPtr(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000A6A84 File Offset: 0x000A4C84
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIntPtr(void* value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000A6AD0 File Offset: 0x000A4CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287244, XrefRangeEnd = 1287247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000A6B28 File Offset: 0x000A4D28
		[CallerCount(132)]
		[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000A6B6C File Offset: 0x000A4D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287247, XrefRangeEnd = 1287251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000A6BA8 File Offset: 0x000A4DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287251, XrefRangeEnd = 1287261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000A6C10 File Offset: 0x000A4E10
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(UIntPtr value1, UIntPtr value2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_UIntPtr_UIntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000A6C78 File Offset: 0x000A4E78
		[CallerCount(630)]
		[CachedScanResults(RefRangeStart = 934399, RefRangeEnd = 935029, XrefRangeStart = 934399, XrefRangeEnd = 935029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(UIntPtr value1, UIntPtr value2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_UIntPtr_UIntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000A6CE0 File Offset: 0x000A4EE0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator uint(UIntPtr value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt32_UIntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000A6D34 File Offset: 0x000A4F34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1287264, RefRangeEnd = 1287265, XrefRangeStart = 1287261, XrefRangeEnd = 1287264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator UIntPtr(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_op_Explicit_Public_Static_UIntPtr_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x000A6D88 File Offset: 0x000A4F88
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator UIntPtr(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_op_Explicit_Public_Static_UIntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x000A6DDC File Offset: 0x000A4FDC
		public unsafe static int Size
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 503867, RefRangeEnd = 503883, XrefRangeStart = 503867, XrefRangeEnd = 503883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_get_Size_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000A6E20 File Offset: 0x000A5020
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1135403, RefRangeEnd = 1135417, XrefRangeStart = 1135403, XrefRangeEnd = 1135417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_IEquatable_System_UIntPtr__Equals(UIntPtr other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIntPtr.NativeMethodInfoPtr_System_IEquatable_System_UIntPtr__Equals_Private_Virtual_Final_New_Boolean_UIntPtr_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000A6E74 File Offset: 0x000A5074
		// Note: this type is marked as 'beforefieldinit'.
		static UIntPtr()
		{
			Il2CppClassPointerStore<UIntPtr>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "UIntPtr");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr);
			UIntPtr.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, "Zero");
			UIntPtr.NativeFieldInfoPtr__pointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, "_pointer");
			UIntPtr.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667574);
			UIntPtr.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667575);
			UIntPtr.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667576);
			UIntPtr.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667577);
			UIntPtr.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667578);
			UIntPtr.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667579);
			UIntPtr.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667580);
			UIntPtr.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_UIntPtr_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667581);
			UIntPtr.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_UIntPtr_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667582);
			UIntPtr.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt32_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667583);
			UIntPtr.NativeMethodInfoPtr_op_Explicit_Public_Static_UIntPtr_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667584);
			UIntPtr.NativeMethodInfoPtr_op_Explicit_Public_Static_UIntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667585);
			UIntPtr.NativeMethodInfoPtr_get_Size_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667586);
			UIntPtr.NativeMethodInfoPtr_System_IEquatable_System_UIntPtr__Equals_Private_Virtual_Final_New_Boolean_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, 100667587);
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000A6FE4 File Offset: 0x000A51E4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIntPtr>.NativeClassPtr, ref this));
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001BD1 RID: 7121 RVA: 0x000A6FF8 File Offset: 0x000A51F8
		// (set) Token: 0x06001BD2 RID: 7122 RVA: 0x000A7016 File Offset: 0x000A5216
		public unsafe static UIntPtr Zero
		{
			get
			{
				UIntPtr uintPtr;
				IL2CPP.il2cpp_field_static_get_value(UIntPtr.NativeFieldInfoPtr_Zero, (void*)(&uintPtr));
				return uintPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIntPtr.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x04001AFB RID: 6907
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04001AFC RID: 6908
		private static readonly IntPtr NativeFieldInfoPtr__pointer;

		// Token: 0x04001AFD RID: 6909
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt64_0;

		// Token: 0x04001AFE RID: 6910
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_0;

		// Token: 0x04001AFF RID: 6911
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_0;

		// Token: 0x04001B00 RID: 6912
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001B01 RID: 6913
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001B02 RID: 6914
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001B03 RID: 6915
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04001B04 RID: 6916
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_UIntPtr_UIntPtr_0;

		// Token: 0x04001B05 RID: 6917
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_UIntPtr_UIntPtr_0;

		// Token: 0x04001B06 RID: 6918
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UInt32_UIntPtr_0;

		// Token: 0x04001B07 RID: 6919
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UIntPtr_UInt64_0;

		// Token: 0x04001B08 RID: 6920
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UIntPtr_UInt32_0;

		// Token: 0x04001B09 RID: 6921
		private static readonly IntPtr NativeMethodInfoPtr_get_Size_Public_Static_get_Int32_0;

		// Token: 0x04001B0A RID: 6922
		private static readonly IntPtr NativeMethodInfoPtr_System_IEquatable_System_UIntPtr__Equals_Private_Virtual_Final_New_Boolean_UIntPtr_0;

		// Token: 0x04001B0B RID: 6923
		[FieldOffset(0)]
		public readonly IntPtr _pointer;
	}
}
