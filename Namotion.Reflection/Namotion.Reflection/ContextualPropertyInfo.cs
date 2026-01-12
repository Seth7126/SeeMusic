using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000011 RID: 17
	public class ContextualPropertyInfo : ContextualAccessorInfo
	{
		// Token: 0x0600007B RID: 123 RVA: 0x000044C4 File Offset: 0x000026C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1143625, RefRangeEnd = 1143627, XrefRangeStart = 1143592, XrefRangeEnd = 1143625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualPropertyInfo(PropertyInfo propertyInfo, ref int nullableFlagsIndex, Il2CppStructArray<byte> nullableFlags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nullableFlagsIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullableFlags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualPropertyInfo.NativeMethodInfoPtr__ctor_Internal_Void_PropertyInfo_byref_Int32_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004554 File Offset: 0x00002754
		public unsafe PropertyInfo PropertyInfo
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualPropertyInfo.NativeMethodInfoPtr_get_PropertyInfo_Public_get_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000045AC File Offset: 0x000027AC
		public unsafe override ContextualType AccessorType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualPropertyInfo.NativeMethodInfoPtr_get_AccessorType_Public_Virtual_get_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004610 File Offset: 0x00002810
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00004668 File Offset: 0x00002868
		public unsafe ContextualType PropertyType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualPropertyInfo.NativeMethodInfoPtr_get_PropertyType_Public_get_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualPropertyInfo.NativeMethodInfoPtr_set_PropertyType_Private_set_Void_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000046C4 File Offset: 0x000028C4
		public unsafe override string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualPropertyInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000471C File Offset: 0x0000291C
		public unsafe override MemberInfo MemberInfo
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualPropertyInfo.NativeMethodInfoPtr_get_MemberInfo_Public_Virtual_get_MemberInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004780 File Offset: 0x00002980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143627, XrefRangeEnd = 1143639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object GetValue(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualPropertyInfo.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000047F8 File Offset: 0x000029F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143639, XrefRangeEnd = 1143651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetValue(Object obj, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualPropertyInfo.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004874 File Offset: 0x00002A74
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualPropertyInfo()
		{
			Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ContextualPropertyInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr);
			ContextualPropertyInfo.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, "_name");
			ContextualPropertyInfo.NativeFieldInfoPtr_field_Private_PropertyInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, "<PropertyInfo>k__BackingField");
			ContextualPropertyInfo.NativeFieldInfoPtr_field_Private_ContextualType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, "<PropertyType>k__BackingField");
			ContextualPropertyInfo.NativeFieldInfoPtr__propertyReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, "_propertyReader");
			ContextualPropertyInfo.NativeFieldInfoPtr__propertyWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, "_propertyWriter");
			ContextualPropertyInfo.NativeMethodInfoPtr__ctor_Internal_Void_PropertyInfo_byref_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663352);
			ContextualPropertyInfo.NativeMethodInfoPtr_get_PropertyInfo_Public_get_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663353);
			ContextualPropertyInfo.NativeMethodInfoPtr_get_AccessorType_Public_Virtual_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663354);
			ContextualPropertyInfo.NativeMethodInfoPtr_get_PropertyType_Public_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663355);
			ContextualPropertyInfo.NativeMethodInfoPtr_set_PropertyType_Private_set_Void_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663356);
			ContextualPropertyInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663357);
			ContextualPropertyInfo.NativeMethodInfoPtr_get_MemberInfo_Public_Virtual_get_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663358);
			ContextualPropertyInfo.NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663359);
			ContextualPropertyInfo.NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualPropertyInfo>.NativeClassPtr, 100663360);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003A20 File Offset: 0x00001C20
		public ContextualPropertyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000049BC File Offset: 0x00002BBC
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000049E5 File Offset: 0x00002BE5
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004A0C File Offset: 0x00002C0C
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004A40 File Offset: 0x00002C40
		public unsafe PropertyInfo field_Private_PropertyInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr_field_Private_PropertyInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr_field_Private_PropertyInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004A68 File Offset: 0x00002C68
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004A9C File Offset: 0x00002C9C
		public unsafe ContextualType field_Private_ContextualType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr_field_Private_ContextualType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr_field_Private_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004AC4 File Offset: 0x00002CC4
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004AF8 File Offset: 0x00002CF8
		public unsafe IPropertyReader _propertyReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr__propertyReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPropertyReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr__propertyReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004B20 File Offset: 0x00002D20
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004B54 File Offset: 0x00002D54
		public unsafe IPropertyWriter _propertyWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr__propertyWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPropertyWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualPropertyInfo.NativeFieldInfoPtr__propertyWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropertyInfo_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextualType_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr__propertyReader;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr__propertyWriter;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PropertyInfo_byref_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyInfo_Public_get_PropertyInfo_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_get_AccessorType_Public_Virtual_get_ContextualType_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyType_Public_get_ContextualType_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyType_Private_set_Void_ContextualType_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberInfo_Public_Virtual_get_MemberInfo_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Object_Object_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Virtual_Void_Object_Object_0;
	}
}
