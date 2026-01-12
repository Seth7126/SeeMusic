using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004B2 RID: 1202
	public sealed class SerializationEntry : ValueType
	{
		// Token: 0x06003A2E RID: 14894 RVA: 0x00141728 File Offset: 0x0013F928
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 492950, RefRangeEnd = 492952, XrefRangeStart = 492950, XrefRangeEnd = 492952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationEntry(string entryName, Object entryValue, Type entryType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(entryName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entryValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entryType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_Object_Type_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06003A2F RID: 14895 RVA: 0x001417C0 File Offset: 0x0013F9C0
		public unsafe Object Value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEntry.NativeMethodInfoPtr_get_Value_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06003A30 RID: 14896 RVA: 0x0014181C File Offset: 0x0013FA1C
		public unsafe string Name
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEntry.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x0014186C File Offset: 0x0013FA6C
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationEntry()
		{
			Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr);
			SerializationEntry.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr, "_name");
			SerializationEntry.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr, "_value");
			SerializationEntry.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr, "_type");
			SerializationEntry.NativeMethodInfoPtr__ctor_Internal_Void_String_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr, 100671352);
			SerializationEntry.NativeMethodInfoPtr_get_Value_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr, 100671353);
			SerializationEntry.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr, 100671354);
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x00007B0B File Offset: 0x00005D0B
		public SerializationEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x00141914 File Offset: 0x0013FB14
		public SerializationEntry()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationEntry>.NativeClassPtr))
		{
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06003A34 RID: 14900 RVA: 0x00141928 File Offset: 0x0013FB28
		// (set) Token: 0x06003A35 RID: 14901 RVA: 0x00141951 File Offset: 0x0013FB51
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEntry.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEntry.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06003A36 RID: 14902 RVA: 0x00141978 File Offset: 0x0013FB78
		// (set) Token: 0x06003A37 RID: 14903 RVA: 0x001419AC File Offset: 0x0013FBAC
		public unsafe Object _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEntry.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEntry.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06003A38 RID: 14904 RVA: 0x001419D4 File Offset: 0x0013FBD4
		// (set) Token: 0x06003A39 RID: 14905 RVA: 0x00141A08 File Offset: 0x0013FC08
		public unsafe Type _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEntry.NativeFieldInfoPtr__type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationEntry.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003193 RID: 12691
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04003194 RID: 12692
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04003195 RID: 12693
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04003196 RID: 12694
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Object_Type_0;

		// Token: 0x04003197 RID: 12695
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Object_0;

		// Token: 0x04003198 RID: 12696
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;
	}
}
