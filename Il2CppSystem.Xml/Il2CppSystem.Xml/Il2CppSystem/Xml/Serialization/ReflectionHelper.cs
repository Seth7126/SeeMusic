using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000FD RID: 253
	public class ReflectionHelper : Object
	{
		// Token: 0x06001519 RID: 5401 RVA: 0x000773A4 File Offset: 0x000755A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514359, RefRangeEnd = 514360, XrefRangeStart = 514356, XrefRangeEnd = 514359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSchemaType(XmlTypeMapping map, string xmlType, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelper.NativeMethodInfoPtr_RegisterSchemaType_Public_Void_XmlTypeMapping_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x00077430 File Offset: 0x00075630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514364, RefRangeEnd = 514365, XrefRangeStart = 514360, XrefRangeEnd = 514364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping GetRegisteredSchemaType(string xmlType, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelper.NativeMethodInfoPtr_GetRegisteredSchemaType_Public_XmlTypeMapping_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x000774B8 File Offset: 0x000756B8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 514377, RefRangeEnd = 514383, XrefRangeStart = 514365, XrefRangeEnd = 514377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterClrType(XmlTypeMapping map, Type type, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(map);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelper.NativeMethodInfoPtr_RegisterClrType_Public_Void_XmlTypeMapping_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00077544 File Offset: 0x00075744
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 514396, RefRangeEnd = 514403, XrefRangeStart = 514383, XrefRangeEnd = 514396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapping GetRegisteredClrType(Type type, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelper.NativeMethodInfoPtr_GetRegisteredClrType_Public_XmlTypeMapping_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapping>(intPtr3) : null;
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x000775CC File Offset: 0x000757CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 514435, RefRangeEnd = 514440, XrefRangeStart = 514403, XrefRangeEnd = 514435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckSerializableType(Type type, bool allowPrivateConstructors)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowPrivateConstructors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelper.NativeMethodInfoPtr_CheckSerializableType_Public_Static_Void_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0007762C File Offset: 0x0007582C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 514451, RefRangeEnd = 514452, XrefRangeStart = 514440, XrefRangeEnd = 514451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionHelper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00077678 File Offset: 0x00075878
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionHelper()
		{
			Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "ReflectionHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr);
			ReflectionHelper.NativeFieldInfoPtr__clrTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, "_clrTypes");
			ReflectionHelper.NativeFieldInfoPtr__schemaTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, "_schemaTypes");
			ReflectionHelper.NativeFieldInfoPtr_empty_modifiers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, "empty_modifiers");
			ReflectionHelper.NativeMethodInfoPtr_RegisterSchemaType_Public_Void_XmlTypeMapping_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, 100666367);
			ReflectionHelper.NativeMethodInfoPtr_GetRegisteredSchemaType_Public_XmlTypeMapping_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, 100666368);
			ReflectionHelper.NativeMethodInfoPtr_RegisterClrType_Public_Void_XmlTypeMapping_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, 100666369);
			ReflectionHelper.NativeMethodInfoPtr_GetRegisteredClrType_Public_XmlTypeMapping_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, 100666370);
			ReflectionHelper.NativeMethodInfoPtr_CheckSerializableType_Public_Static_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, 100666371);
			ReflectionHelper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionHelper>.NativeClassPtr, 100666372);
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x000021EC File Offset: 0x000003EC
		public ReflectionHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0007775C File Offset: 0x0007595C
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x00077790 File Offset: 0x00075990
		public unsafe Hashtable _clrTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionHelper.NativeFieldInfoPtr__clrTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionHelper.NativeFieldInfoPtr__clrTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x000777B8 File Offset: 0x000759B8
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x000777EC File Offset: 0x000759EC
		public unsafe Hashtable _schemaTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionHelper.NativeFieldInfoPtr__schemaTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionHelper.NativeFieldInfoPtr__schemaTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x00077814 File Offset: 0x00075A14
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x0007783F File Offset: 0x00075A3F
		public unsafe static Il2CppReferenceArray<ParameterModifier> empty_modifiers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ReflectionHelper.NativeFieldInfoPtr_empty_modifiers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterModifier>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReflectionHelper.NativeFieldInfoPtr_empty_modifiers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011DB RID: 4571
		private static readonly IntPtr NativeFieldInfoPtr__clrTypes;

		// Token: 0x040011DC RID: 4572
		private static readonly IntPtr NativeFieldInfoPtr__schemaTypes;

		// Token: 0x040011DD RID: 4573
		private static readonly IntPtr NativeFieldInfoPtr_empty_modifiers;

		// Token: 0x040011DE RID: 4574
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSchemaType_Public_Void_XmlTypeMapping_String_String_0;

		// Token: 0x040011DF RID: 4575
		private static readonly IntPtr NativeMethodInfoPtr_GetRegisteredSchemaType_Public_XmlTypeMapping_String_String_0;

		// Token: 0x040011E0 RID: 4576
		private static readonly IntPtr NativeMethodInfoPtr_RegisterClrType_Public_Void_XmlTypeMapping_Type_String_0;

		// Token: 0x040011E1 RID: 4577
		private static readonly IntPtr NativeMethodInfoPtr_GetRegisteredClrType_Public_XmlTypeMapping_Type_String_0;

		// Token: 0x040011E2 RID: 4578
		private static readonly IntPtr NativeMethodInfoPtr_CheckSerializableType_Public_Static_Void_Type_Boolean_0;

		// Token: 0x040011E3 RID: 4579
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
