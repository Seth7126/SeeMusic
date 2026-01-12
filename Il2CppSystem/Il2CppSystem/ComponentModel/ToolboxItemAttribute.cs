using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002A9 RID: 681
	public class ToolboxItemAttribute : Attribute
	{
		// Token: 0x060027E2 RID: 10210 RVA: 0x000C6C64 File Offset: 0x000C4E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 608857, XrefRangeEnd = 608884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToolboxItemAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x000C6CC0 File Offset: 0x000C4EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 608884, XrefRangeEnd = 608889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ToolboxItemAttribute(bool defaultType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref defaultType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolboxItemAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x000C6D20 File Offset: 0x000C4F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 608889, XrefRangeEnd = 608897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ToolboxItemAttribute(string toolboxItemTypeName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(toolboxItemTypeName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolboxItemAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x060027E5 RID: 10213 RVA: 0x000C6D84 File Offset: 0x000C4F84
		public unsafe string ToolboxItemTypeName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 608897, XrefRangeEnd = 608899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ToolboxItemAttribute.NativeMethodInfoPtr_get_ToolboxItemTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x000C6DD0 File Offset: 0x000C4FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 608899, XrefRangeEnd = 608906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToolboxItemAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x000C6E44 File Offset: 0x000C5044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 608906, XrefRangeEnd = 608907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ToolboxItemAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x000C6EA0 File Offset: 0x000C50A0
		// Note: this type is marked as 'beforefieldinit'.
		static ToolboxItemAttribute()
		{
			Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ToolboxItemAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr);
			ToolboxItemAttribute.NativeFieldInfoPtr__toolboxItemTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, "_toolboxItemTypeName");
			ToolboxItemAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, "Default");
			ToolboxItemAttribute.NativeFieldInfoPtr_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, "None");
			ToolboxItemAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, 100668033);
			ToolboxItemAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, 100668034);
			ToolboxItemAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, 100668035);
			ToolboxItemAttribute.NativeMethodInfoPtr_get_ToolboxItemTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, 100668036);
			ToolboxItemAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, 100668037);
			ToolboxItemAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ToolboxItemAttribute>.NativeClassPtr, 100668038);
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x00003353 File Offset: 0x00001553
		public ToolboxItemAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x060027EA RID: 10218 RVA: 0x000C6F84 File Offset: 0x000C5184
		// (set) Token: 0x060027EB RID: 10219 RVA: 0x000C6FAD File Offset: 0x000C51AD
		public unsafe string _toolboxItemTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToolboxItemAttribute.NativeFieldInfoPtr__toolboxItemTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ToolboxItemAttribute.NativeFieldInfoPtr__toolboxItemTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x000C6FD4 File Offset: 0x000C51D4
		// (set) Token: 0x060027ED RID: 10221 RVA: 0x000C6FFF File Offset: 0x000C51FF
		public unsafe static ToolboxItemAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ToolboxItemAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ToolboxItemAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ToolboxItemAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x000C7014 File Offset: 0x000C5214
		// (set) Token: 0x060027EF RID: 10223 RVA: 0x000C703F File Offset: 0x000C523F
		public unsafe static ToolboxItemAttribute None
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ToolboxItemAttribute.NativeFieldInfoPtr_None, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ToolboxItemAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ToolboxItemAttribute.NativeFieldInfoPtr_None, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F97 RID: 8087
		private static readonly IntPtr NativeFieldInfoPtr__toolboxItemTypeName;

		// Token: 0x04001F98 RID: 8088
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04001F99 RID: 8089
		private static readonly IntPtr NativeFieldInfoPtr_None;

		// Token: 0x04001F9A RID: 8090
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;

		// Token: 0x04001F9B RID: 8091
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04001F9C RID: 8092
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001F9D RID: 8093
		private static readonly IntPtr NativeMethodInfoPtr_get_ToolboxItemTypeName_Public_get_String_0;

		// Token: 0x04001F9E RID: 8094
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001F9F RID: 8095
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
