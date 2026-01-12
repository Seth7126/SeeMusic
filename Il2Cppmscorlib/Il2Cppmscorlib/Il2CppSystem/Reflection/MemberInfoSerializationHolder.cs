using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000627 RID: 1575
	[Serializable]
	public class MemberInfoSerializationHolder : Object
	{
		// Token: 0x060048CD RID: 18637 RVA: 0x001894A0 File Offset: 0x001876A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1342465, RefRangeEnd = 1342467, XrefRangeStart = 1342464, XrefRangeEnd = 1342465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, MemberTypes type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reflectedClass);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberInfoSerializationHolder.NativeMethodInfoPtr_GetSerializationInfo_Public_Static_Void_SerializationInfo_String_RuntimeType_String_MemberTypes_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048CE RID: 18638 RVA: 0x00189548 File Offset: 0x00187748
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1342517, RefRangeEnd = 1342521, XrefRangeStart = 1342467, XrefRangeEnd = 1342517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, string signature2, MemberTypes type, Il2CppReferenceArray<Type> genericArguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reflectedClass);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(signature2);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(genericArguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberInfoSerializationHolder.NativeMethodInfoPtr_GetSerializationInfo_Public_Static_Void_SerializationInfo_String_RuntimeType_String_String_MemberTypes_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x00189620 File Offset: 0x00187820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342521, XrefRangeEnd = 1342583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberInfoSerializationHolder(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberInfoSerializationHolder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048D0 RID: 18640 RVA: 0x001896A0 File Offset: 0x001878A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342583, XrefRangeEnd = 1342591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberInfoSerializationHolder.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060048D1 RID: 18641 RVA: 0x00189724 File Offset: 0x00187924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342591, XrefRangeEnd = 1342631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MemberInfoSerializationHolder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060048D2 RID: 18642 RVA: 0x001897A4 File Offset: 0x001879A4
		// Note: this type is marked as 'beforefieldinit'.
		static MemberInfoSerializationHolder()
		{
			Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "MemberInfoSerializationHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr);
			MemberInfoSerializationHolder.NativeFieldInfoPtr_m_memberName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, "m_memberName");
			MemberInfoSerializationHolder.NativeFieldInfoPtr_m_reflectedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, "m_reflectedType");
			MemberInfoSerializationHolder.NativeFieldInfoPtr_m_signature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, "m_signature");
			MemberInfoSerializationHolder.NativeFieldInfoPtr_m_signature2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, "m_signature2");
			MemberInfoSerializationHolder.NativeFieldInfoPtr_m_memberType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, "m_memberType");
			MemberInfoSerializationHolder.NativeFieldInfoPtr_m_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, "m_info");
			MemberInfoSerializationHolder.NativeMethodInfoPtr_GetSerializationInfo_Public_Static_Void_SerializationInfo_String_RuntimeType_String_MemberTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, 100673018);
			MemberInfoSerializationHolder.NativeMethodInfoPtr_GetSerializationInfo_Public_Static_Void_SerializationInfo_String_RuntimeType_String_String_MemberTypes_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, 100673019);
			MemberInfoSerializationHolder.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, 100673020);
			MemberInfoSerializationHolder.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, 100673021);
			MemberInfoSerializationHolder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberInfoSerializationHolder>.NativeClassPtr, 100673022);
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x0000215C File Offset: 0x0000035C
		public MemberInfoSerializationHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x060048D4 RID: 18644 RVA: 0x001898B0 File Offset: 0x00187AB0
		// (set) Token: 0x060048D5 RID: 18645 RVA: 0x001898D9 File Offset: 0x00187AD9
		public unsafe string m_memberName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_memberName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_memberName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x060048D6 RID: 18646 RVA: 0x00189900 File Offset: 0x00187B00
		// (set) Token: 0x060048D7 RID: 18647 RVA: 0x00189934 File Offset: 0x00187B34
		public unsafe RuntimeType m_reflectedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_reflectedType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_reflectedType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x060048D8 RID: 18648 RVA: 0x0018995C File Offset: 0x00187B5C
		// (set) Token: 0x060048D9 RID: 18649 RVA: 0x00189985 File Offset: 0x00187B85
		public unsafe string m_signature
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_signature);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_signature), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x060048DA RID: 18650 RVA: 0x001899AC File Offset: 0x00187BAC
		// (set) Token: 0x060048DB RID: 18651 RVA: 0x001899D5 File Offset: 0x00187BD5
		public unsafe string m_signature2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_signature2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_signature2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x060048DC RID: 18652 RVA: 0x001899FC File Offset: 0x00187BFC
		// (set) Token: 0x060048DD RID: 18653 RVA: 0x00189A24 File Offset: 0x00187C24
		public unsafe MemberTypes m_memberType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_memberType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_memberType)) = value;
			}
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x060048DE RID: 18654 RVA: 0x00189A48 File Offset: 0x00187C48
		// (set) Token: 0x060048DF RID: 18655 RVA: 0x00189A7C File Offset: 0x00187C7C
		public unsafe SerializationInfo m_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberInfoSerializationHolder.NativeFieldInfoPtr_m_info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003D56 RID: 15702
		private static readonly IntPtr NativeFieldInfoPtr_m_memberName;

		// Token: 0x04003D57 RID: 15703
		private static readonly IntPtr NativeFieldInfoPtr_m_reflectedType;

		// Token: 0x04003D58 RID: 15704
		private static readonly IntPtr NativeFieldInfoPtr_m_signature;

		// Token: 0x04003D59 RID: 15705
		private static readonly IntPtr NativeFieldInfoPtr_m_signature2;

		// Token: 0x04003D5A RID: 15706
		private static readonly IntPtr NativeFieldInfoPtr_m_memberType;

		// Token: 0x04003D5B RID: 15707
		private static readonly IntPtr NativeFieldInfoPtr_m_info;

		// Token: 0x04003D5C RID: 15708
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializationInfo_Public_Static_Void_SerializationInfo_String_RuntimeType_String_MemberTypes_0;

		// Token: 0x04003D5D RID: 15709
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializationInfo_Public_Static_Void_SerializationInfo_String_RuntimeType_String_String_MemberTypes_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04003D5E RID: 15710
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003D5F RID: 15711
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003D60 RID: 15712
		private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0;
	}
}
