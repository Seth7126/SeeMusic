using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000FF RID: 255
	public class SerializationSource : Object
	{
		// Token: 0x06001527 RID: 5415 RVA: 0x00077854 File Offset: 0x00075A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514452, XrefRangeEnd = 514455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationSource(string namspace, Il2CppReferenceArray<Type> includedTypes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namspace);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(includedTypes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationSource.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x000778D0 File Offset: 0x00075AD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 514455, XrefRangeEnd = 514457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BaseEquals(SerializationSource other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationSource.NativeMethodInfoPtr_BaseEquals_Protected_Boolean_SerializationSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x00077938 File Offset: 0x00075B38
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationSource()
		{
			Il2CppClassPointerStore<SerializationSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "SerializationSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr);
			SerializationSource.NativeFieldInfoPtr_includedTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr, "includedTypes");
			SerializationSource.NativeFieldInfoPtr_namspace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr, "namspace");
			SerializationSource.NativeFieldInfoPtr_canBeGenerated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr, "canBeGenerated");
			SerializationSource.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr, 100666374);
			SerializationSource.NativeMethodInfoPtr_BaseEquals_Protected_Boolean_SerializationSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationSource>.NativeClassPtr, 100666375);
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x000021EC File Offset: 0x000003EC
		public SerializationSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x000779CC File Offset: 0x00075BCC
		// (set) Token: 0x0600152C RID: 5420 RVA: 0x00077A00 File Offset: 0x00075C00
		public unsafe Il2CppReferenceArray<Type> includedTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationSource.NativeFieldInfoPtr_includedTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationSource.NativeFieldInfoPtr_includedTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x00077A28 File Offset: 0x00075C28
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x00077A51 File Offset: 0x00075C51
		public unsafe string namspace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationSource.NativeFieldInfoPtr_namspace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationSource.NativeFieldInfoPtr_namspace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x00077A78 File Offset: 0x00075C78
		// (set) Token: 0x06001530 RID: 5424 RVA: 0x00077AA0 File Offset: 0x00075CA0
		public unsafe bool canBeGenerated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationSource.NativeFieldInfoPtr_canBeGenerated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationSource.NativeFieldInfoPtr_canBeGenerated)) = value;
			}
		}

		// Token: 0x040011ED RID: 4589
		private static readonly IntPtr NativeFieldInfoPtr_includedTypes;

		// Token: 0x040011EE RID: 4590
		private static readonly IntPtr NativeFieldInfoPtr_namspace;

		// Token: 0x040011EF RID: 4591
		private static readonly IntPtr NativeFieldInfoPtr_canBeGenerated;

		// Token: 0x040011F0 RID: 4592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040011F1 RID: 4593
		private static readonly IntPtr NativeMethodInfoPtr_BaseEquals_Protected_Boolean_SerializationSource_0;
	}
}
