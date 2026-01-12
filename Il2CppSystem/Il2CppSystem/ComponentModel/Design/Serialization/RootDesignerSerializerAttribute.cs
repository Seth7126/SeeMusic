using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel.Design.Serialization
{
	// Token: 0x0200030C RID: 780
	public sealed class RootDesignerSerializerAttribute : Attribute
	{
		// Token: 0x06002CC5 RID: 11461 RVA: 0x000E0D3C File Offset: 0x000DEF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615488, XrefRangeEnd = 615491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RootDesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName, bool reloadable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(serializerTypeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(baseSerializerTypeName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reloadable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RootDesignerSerializerAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06002CC6 RID: 11462 RVA: 0x000E0DCC File Offset: 0x000DEFCC
		public unsafe string SerializerBaseTypeName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RootDesignerSerializerAttribute.NativeMethodInfoPtr_get_SerializerBaseTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x000E0E18 File Offset: 0x000DF018
		public unsafe override Object TypeId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615491, XrefRangeEnd = 615496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RootDesignerSerializerAttribute.NativeMethodInfoPtr_get_TypeId_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000E0E70 File Offset: 0x000DF070
		// Note: this type is marked as 'beforefieldinit'.
		static RootDesignerSerializerAttribute()
		{
			Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel.Design.Serialization", "RootDesignerSerializerAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr);
			RootDesignerSerializerAttribute.NativeFieldInfoPtr__typeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, "_typeId");
			RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, "<Reloadable>k__BackingField");
			RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, "<SerializerTypeName>k__BackingField");
			RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, "<SerializerBaseTypeName>k__BackingField");
			RootDesignerSerializerAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, 100668692);
			RootDesignerSerializerAttribute.NativeMethodInfoPtr_get_SerializerBaseTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, 100668693);
			RootDesignerSerializerAttribute.NativeMethodInfoPtr_get_TypeId_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RootDesignerSerializerAttribute>.NativeClassPtr, 100668694);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x00003353 File Offset: 0x00001553
		public RootDesignerSerializerAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06002CCA RID: 11466 RVA: 0x000E0F2C File Offset: 0x000DF12C
		// (set) Token: 0x06002CCB RID: 11467 RVA: 0x000E0F55 File Offset: 0x000DF155
		public unsafe string _typeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr__typeId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr__typeId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06002CCC RID: 11468 RVA: 0x000E0F7C File Offset: 0x000DF17C
		// (set) Token: 0x06002CCD RID: 11469 RVA: 0x000E0FA4 File Offset: 0x000DF1A4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06002CCE RID: 11470 RVA: 0x000E0FC8 File Offset: 0x000DF1C8
		// (set) Token: 0x06002CCF RID: 11471 RVA: 0x000E0FF1 File Offset: 0x000DF1F1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06002CD0 RID: 11472 RVA: 0x000E1018 File Offset: 0x000DF218
		// (set) Token: 0x06002CD1 RID: 11473 RVA: 0x000E1041 File Offset: 0x000DF241
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RootDesignerSerializerAttribute.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040022EE RID: 8942
		private static readonly IntPtr NativeFieldInfoPtr__typeId;

		// Token: 0x040022EF RID: 8943
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040022F0 RID: 8944
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040022F1 RID: 8945
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x040022F2 RID: 8946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Boolean_0;

		// Token: 0x040022F3 RID: 8947
		private static readonly IntPtr NativeMethodInfoPtr_get_SerializerBaseTypeName_Public_get_String_0;

		// Token: 0x040022F4 RID: 8948
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeId_Public_Virtual_get_Object_0;
	}
}
